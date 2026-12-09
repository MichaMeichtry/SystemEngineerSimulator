using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class PlaceOnPlane : MonoBehaviour
{
    // What a tap on the floor does.
    private enum PlacementMode { Rack, Wall, Locked }

    [SerializeField] private GameObject prefabToPlace;
    [SerializeField] private ARRaycastManager raycastManager;
    [SerializeField] private RectTransform[] blockedAreas;
    [SerializeField] private SelectedDevice selectedDevice;
    [SerializeField] private TMP_Text messageLabel;
    [SerializeField] private float longPressSeconds = 0.6f;
    [SerializeField] private float longPressMaxMovePixels = 40f;
    [SerializeField] private GameObject storageWallPrefab;
    [SerializeField] private Button modeButton;

    private static readonly List<ARRaycastHit> hits = new List<ARRaycastHit>();
    private GameObject placedObject;
    private GameObject placedWall;
    private PlacementMode mode = PlacementMode.Rack;
    private ConfirmDialog confirmDialog;

    private InstalledDevice holdDevice;
    private Rack holdRack;
    private float holdStartTime;
    private Vector2 holdStartPosition;

    private void Start()
    {
        modeButton.onClick.AddListener(NextMode);
        ShowMode();
    }

    // Rack -> Wall -> Locked -> Rack
    private void NextMode()
    {
        mode = (PlacementMode)(((int)mode + 1) % 3);
        ShowMode();
    }

    private void ShowMode()
    {
        modeButton.GetComponentInChildren<TMP_Text>().text =
            mode == PlacementMode.Locked ? "Locked" : "Placing: " + mode;
    }

    private void Update()
    {
        // While the title screen is open, the world does not react to taps.
        if (TitleScreen.IsOpen) return;

        Pointer pointer = Pointer.current;
        if (pointer == null) return;

        // While the dialog is open, the world does not react to taps.
        if (confirmDialog != null && confirmDialog.IsOpen)
        {
            holdDevice = null;
            return;
        }

        if (holdDevice != null)
        {
            UpdateHold(pointer);
            return;
        }

        if (!pointer.press.wasPressedThisFrame) return;

        Vector2 touchPosition = pointer.position.ReadValue();
        if (IsOverBlockedArea(touchPosition)) return;
        if (TryHandleRackTap(touchPosition)) return;

        if (mode == PlacementMode.Locked) return;

        TrackableType types = TrackableType.PlaneWithinPolygon | TrackableType.FeaturePoint;

        if (raycastManager.Raycast(touchPosition, hits, types))
        {
            Pose hitPose = ChooseHitPose();

            if (mode == PlacementMode.Rack)
            {
                bool created = PlaceOrMove(ref placedObject, prefabToPlace, hitPose.position);
                if (created) messageLabel.text = "Rack placed. Tap \"Placing: Rack\" to switch to the storage wall";
            }
            else
            {
                bool created = PlaceOrMove(ref placedWall, storageWallPrefab, hitPose.position);
                if (created) messageLabel.text = "Storage wall placed. Tap a box to take a device";
            }
        }
    }

    // Creates the object on the first tap, moves it on later taps. It always faces the camera.
    // Returns true when the object was newly created, false when it was only moved.
    private bool PlaceOrMove(ref GameObject placed, GameObject prefab, Vector3 position)
    {
        Quaternion rotation = GetRotationFacingCamera(position);

        if (placed == null)
        {
            placed = Instantiate(prefab, position, rotation);
            return true;
        }

        placed.transform.SetPositionAndRotation(position, rotation);
        return false;
    }

    private bool TryHandleRackTap(Vector2 screenPoint)
    {
        Ray ray = Camera.main.ScreenPointToRay(screenPoint);
        if (!TryGetGameHit(ray, out RaycastHit hit)) return false;

        // Storage wall: tapping a box selects that device.
        StorageBox box = hit.collider.GetComponent<StorageBox>();
        if (box != null)
        {
            selectedDevice.Select(box.Data);
            messageLabel.text = box.Data.model + " selected. Tap a free unit to install it";
            return true;
        }

        // A tap on a shelf must not move the rack.
        if (hit.collider.GetComponentInParent<StorageWall>() != null) return true;

        Rack rack = hit.collider.GetComponentInParent<Rack>();
        if (rack == null) return false;

        Screw screw = hit.collider.GetComponent<Screw>();
        if (screw != null)
        {
            rack.TryTighten(screw, out string message);
            messageLabel.text = message;
            return true;
        }

        RackUnit unit = hit.collider.GetComponent<RackUnit>();
        if (unit != null)
        {
            rack.TryInstall(unit.Index, selectedDevice.Current, out string message);
            messageLabel.text = message;
            return true;
        }

        InstalledDevice installed = hit.collider.GetComponent<InstalledDevice>();
        if (installed != null)
        {
            DeviceData data = installed.Data;
            int top = installed.BottomIndex + data.heightInUnits;
            string state = installed.IsSecured
                ? "Powered on"
                : "Screws " + installed.ScrewsTightened + " of " + installed.ScrewsTotal + " tight";

            messageLabel.text = data.model + " (" + data.heightInUnits + "U) at U" + (installed.BottomIndex + 1)
                + (data.heightInUnits > 1 ? " to U" + top : "") + "\n" + state + ". Hold to remove";

            holdDevice = installed;
            holdRack = rack;
            holdStartTime = Time.time;
            holdStartPosition = screenPoint;
        }

        return true;
    }

    // Finds the nearest part of the rack or storage wall under the finger.
    // Detected AR planes also have colliders: they are skipped so they cannot block a tap.
    private bool TryGetGameHit(Ray ray, out RaycastHit nearest)
    {
        nearest = default;
        float nearestDistance = float.MaxValue;

        foreach (RaycastHit hit in Physics.RaycastAll(ray))
        {
            bool isGamePart = hit.collider.GetComponentInParent<Rack>() != null
                || hit.collider.GetComponentInParent<StorageWall>() != null;

            if (isGamePart && hit.distance < nearestDistance)
            {
                nearest = hit;
                nearestDistance = hit.distance;
            }
        }

        return nearestDistance < float.MaxValue;
    }

    private void UpdateHold(Pointer pointer)
    {
        if (holdDevice == null || !pointer.press.isPressed)
        {
            holdDevice = null;   // released early: just a tap
            return;
        }

        if (Vector2.Distance(pointer.position.ReadValue(), holdStartPosition) > longPressMaxMovePixels)
        {
            holdDevice = null;   // finger moved: cancel
            return;
        }

        if (Time.time - holdStartTime < longPressSeconds) return;

        InstalledDevice device = holdDevice;
        Rack rack = holdRack;
        holdDevice = null;
        AskToRemove(rack, device);
    }

    private void AskToRemove(Rack rack, InstalledDevice device)
    {
        if (confirmDialog == null)
        {
            confirmDialog = ConfirmDialog.Create(messageLabel.canvas.rootCanvas);
        }

        DeviceData data = device.Data;
        int top = device.BottomIndex + data.heightInUnits;
        string question = "Remove <b>" + data.model + "</b> from U" + (device.BottomIndex + 1)
            + (data.heightInUnits > 1 ? " to U" + top : "") + "?";

        confirmDialog.Show(question, "Remove", () =>
        {
            if (device == null) return;
            rack.Remove(device, out string message);
            messageLabel.text = message;
        });
    }

    private bool IsOverBlockedArea(Vector2 screenPoint)
    {
        foreach (RectTransform area in blockedAreas)
        {
            // A hidden element must not block taps.
            if (area == null || !area.gameObject.activeInHierarchy) continue;

            if (RectTransformUtility.RectangleContainsScreenPoint(area, screenPoint, null))
            {
                return true;
            }
        }

        return false;
    }

    private Pose ChooseHitPose()
    {
        foreach (ARRaycastHit hit in hits)
        {
            if ((hit.hitType & TrackableType.PlaneWithinPolygon) != 0)
            {
                return hit.pose;
            }
        }

        return hits[0].pose;
    }

    private Quaternion GetRotationFacingCamera(Vector3 position)
    {
        Vector3 toCamera = Camera.main.transform.position - position;
        toCamera.y = 0f;

        if (toCamera.sqrMagnitude < 0.0001f) return Quaternion.identity;

        return Quaternion.LookRotation(toCamera, Vector3.up);
    }
}
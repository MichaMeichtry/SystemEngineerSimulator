using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class PlaceOnPlane : MonoBehaviour
{
    [SerializeField] private GameObject prefabToPlace;
    [SerializeField] private ARRaycastManager raycastManager;
    [SerializeField] private RectTransform[] blockedAreas;
    [SerializeField] private SelectedDevice selectedDevice;
    [SerializeField] private TMP_Text messageLabel;
    [SerializeField] private float longPressSeconds = 0.6f;
    [SerializeField] private float longPressMaxMovePixels = 40f;

    private static readonly List<ARRaycastHit> hits = new List<ARRaycastHit>();
    private GameObject placedObject;
    private ConfirmDialog confirmDialog;

    private InstalledDevice holdDevice;
    private Rack holdRack;
    private float holdStartTime;
    private Vector2 holdStartPosition;

    private void Update()
    {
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

        TrackableType types = TrackableType.PlaneWithinPolygon | TrackableType.FeaturePoint;

        if (raycastManager.Raycast(touchPosition, hits, types))
        {
            Pose hitPose = ChooseHitPose();
            Quaternion rotation = GetRotationFacingCamera(hitPose.position);

            if (placedObject == null)
            {
                placedObject = Instantiate(prefabToPlace, hitPose.position, rotation);
            }
            else
            {
                placedObject.transform.SetPositionAndRotation(hitPose.position, rotation);
            }
        }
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
            messageLabel.text = box.Data.model + " taken from storage. Tap a free unit";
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
                : "Screws " + installed.ScrewsTightened + "/" + installed.ScrewsTotal;

            messageLabel.text = data.model + " (" + data.deviceType + ") at U" + (installed.BottomIndex + 1)
                + (data.heightInUnits > 1 ? " to U" + top : "") + "\n" + state + " - hold to remove";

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
            if (area == null) continue;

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
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class PlaceOnPlane : MonoBehaviour
{
    [SerializeField] private GameObject prefabToPlace;
    [SerializeField] private ARRaycastManager raycastManager;

    private static readonly List<ARRaycastHit> hits = new List<ARRaycastHit>();
    private GameObject placedObject;

    private void Update()
    {
        Touchscreen touchscreen = Touchscreen.current;
        if (touchscreen == null) return;
        if (!touchscreen.primaryTouch.press.wasPressedThisFrame) return;

        Vector2 touchPosition = touchscreen.primaryTouch.position.ReadValue();

        if (raycastManager.Raycast(touchPosition, hits, TrackableType.PlaneWithinPolygon))
        {
            Pose hitPose = hits[0].pose;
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

    private Quaternion GetRotationFacingCamera(Vector3 position)
    {
        Vector3 toCamera = Camera.main.transform.position - position;
        toCamera.y = 0f;

        if (toCamera.sqrMagnitude < 0.0001f) return Quaternion.identity;

        return Quaternion.LookRotation(toCamera, Vector3.up);
    }
}
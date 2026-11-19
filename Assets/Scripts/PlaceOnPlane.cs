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

            if (placedObject == null)
            {
                placedObject = Instantiate(prefabToPlace, hitPose.position, hitPose.rotation);
            }
            else
            {
                placedObject.transform.SetPositionAndRotation(hitPose.position, hitPose.rotation);
            }
        }
    }
}
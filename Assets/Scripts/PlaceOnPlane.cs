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
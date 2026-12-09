using UnityEngine;
using UnityEngine.XR.ARFoundation;

// Hides the AR planes while a rack exists. Plane detection keeps running.
public class PlaneHider : MonoBehaviour
{
    [SerializeField] private ARPlaneManager planeManager;

    private bool hidePlanes;

    private void OnEnable()
    {
        planeManager.trackablesChanged.AddListener(OnPlanesChanged);
        Rack.Spawned += OnRackSpawned;
        Rack.Despawned += OnRackDespawned;
    }

    private void OnDisable()
    {
        if (planeManager != null) planeManager.trackablesChanged.RemoveListener(OnPlanesChanged);
        Rack.Spawned -= OnRackSpawned;
        Rack.Despawned -= OnRackDespawned;
    }

    private void OnRackSpawned()
    {
        hidePlanes = true;
        planeManager.SetTrackablesActive(false);   // hides every plane that exists now
    }

    private void OnRackDespawned()
    {
        hidePlanes = false;

        // Also called while the app closes, when the manager may already be gone.
        if (planeManager == null) return;
        planeManager.SetTrackablesActive(true);
    }

    // New planes appear later: hide them as well while the rack exists.
    private void OnPlanesChanged(ARTrackablesChangedEventArgs<ARPlane> changes)
    {
        if (!hidePlanes) return;

        foreach (ARPlane plane in changes.added)
        {
            plane.gameObject.SetActive(false);
        }
    }
}

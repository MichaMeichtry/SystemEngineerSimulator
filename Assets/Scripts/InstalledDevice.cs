using UnityEngine;

// Sits on a device that has been installed in the rack.
public class InstalledDevice : MonoBehaviour
{
    public DeviceData Data { get; set; }
    public int BottomIndex { get; set; }
    public GameObject Label { get; set; }
}
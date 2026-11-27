using UnityEngine;

// Sits on a device that has been installed in the rack.
public class InstalledDevice : MonoBehaviour
{
    public DeviceData Data { get; set; }
    public int BottomIndex { get; set; }

    // The front label is a child of the rack, not of the box, so it is tracked here
    // to be removed together with the device.
    public GameObject Label { get; set; }
}

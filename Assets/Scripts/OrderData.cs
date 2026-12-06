using UnityEngine;

// One order: which device has to be installed at which rack unit.
[CreateAssetMenu(fileName = "NewOrder", menuName = "Server Simulator/Order")]
public class OrderData : ScriptableObject
{
    public DeviceData device;
    [Range(1, 24)] public int bottomUnit = 1;

    // True if the whole device fits into a rack with this many units.
    public bool Fits(int rackUnits)
    {
        return device != null && bottomUnit + device.heightInUnits - 1 <= rackUnits;
    }
}
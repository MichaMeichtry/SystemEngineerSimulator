using UnityEngine;

// One order: which device has to be installed at which rack unit.
[CreateAssetMenu(fileName = "NewOrder", menuName = "Server Simulator/Order")]
public class OrderData : ScriptableObject
{
    public DeviceData device;
    [Range(1, 12)] public int bottomUnit = 1;
}

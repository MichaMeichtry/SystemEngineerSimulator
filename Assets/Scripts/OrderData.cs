using UnityEngine;

// One device of an order: which device has to be installed at which rack unit.
[System.Serializable]
public class OrderItem
{
    public DeviceData device;
    [Range(1, 24)] public int bottomUnit = 1;
}

// One order. The first device is stored in "device" and "bottomUnit" (so older orders keep working),
// more devices can be added in "extraItems". The order is complete when all devices are installed and secured.
[CreateAssetMenu(fileName = "NewOrder", menuName = "Server Simulator/Order")]
public class OrderData : ScriptableObject
{
    public DeviceData device;
    [Range(1, 24)] public int bottomUnit = 1;
    public OrderItem[] extraItems = new OrderItem[0];

    public int ItemCount => 1 + (extraItems != null ? extraItems.Length : 0);

    public DeviceData GetDevice(int index)
    {
        return index == 0 ? device : extraItems[index - 1].device;
    }

    public int GetBottomUnit(int index)
    {
        return index == 0 ? bottomUnit : extraItems[index - 1].bottomUnit;
    }

    // True if all devices fit into a rack with this many units.
    public bool Fits(int rackUnits)
    {
        for (int i = 0; i < ItemCount; i++)
        {
            DeviceData item = GetDevice(i);
            if (item == null || GetBottomUnit(i) + item.heightInUnits - 1 > rackUnits) return false;
        }

        return true;
    }

    // Shows a warning in the Console when two devices of this order overlap.
    private void OnValidate()
    {
        for (int i = 0; i < ItemCount; i++)
        {
            for (int j = i + 1; j < ItemCount; j++)
            {
                if (GetDevice(i) == null || GetDevice(j) == null) continue;

                int bottomI = GetBottomUnit(i);
                int topI = bottomI + GetDevice(i).heightInUnits - 1;
                int bottomJ = GetBottomUnit(j);
                int topJ = bottomJ + GetDevice(j).heightInUnits - 1;

                if (bottomI <= topJ && bottomJ <= topI)
                {
                    Debug.LogWarning(name + ": device " + (i + 1) + " and device " + (j + 1) + " overlap in the rack", this);
                }
            }
        }
    }
}
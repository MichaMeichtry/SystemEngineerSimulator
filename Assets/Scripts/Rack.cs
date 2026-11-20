using TMPro;
using UnityEngine;

public class Rack : MonoBehaviour
{
    private const int UnitCount = 12;
    private const float UnitHeight = 0.04445f;

    [SerializeField] private Material freeMaterial;
    [SerializeField] private Material occupiedMaterial;
    [SerializeField] private float baseHeight = 0.02f;
    [SerializeField] private float labelFontSize = 0.3f;
    [SerializeField]
    private bool[] occupiedUnits =
        { true, true, false, false, true, false, false, false, false, true, false, false };

    private bool[] occupied;
    private GameObject[] unitObjects;

    private void Awake()
    {
        occupied = new bool[UnitCount];
        unitObjects = new GameObject[UnitCount];

        for (int i = 0; i < UnitCount; i++)
        {
            occupied[i] = i < occupiedUnits.Length && occupiedUnits[i];

            GameObject unit = GameObject.CreatePrimitive(PrimitiveType.Cube);
            unit.name = "Unit_" + (i + 1);
            unit.transform.SetParent(transform, false);
            unit.AddComponent<RackUnit>().Index = i;
            unitObjects[i] = unit;

            UpdateUnitVisual(i);
            CreateLabel(i + 1, GetUnitCenterY(i));
        }
    }

    public bool TryInstall(int bottomIndex, DeviceData device, out string message)
    {
        if (device == null)
        {
            message = "Select a device first";
            return false;
        }

        int topIndex = bottomIndex + device.heightInUnits - 1;

        if (topIndex >= UnitCount)
        {
            message = "Does not fit: " + device.model + " needs " + device.heightInUnits
                + "U, but the rack ends at U" + UnitCount;
            return false;
        }

        for (int i = bottomIndex; i <= topIndex; i++)
        {
            if (occupied[i])
            {
                message = "Does not fit: U" + (i + 1) + " is already occupied";
                return false;
            }
        }

        for (int i = bottomIndex; i <= topIndex; i++)
        {
            occupied[i] = true;
            UpdateUnitVisual(i);
        }

        message = device.model + " installed at U" + (bottomIndex + 1)
            + (topIndex > bottomIndex ? " to U" + (topIndex + 1) : "");
        return true;
    }

    private float GetUnitCenterY(int index)
    {
        return baseHeight + (index + 0.5f) * UnitHeight;
    }

    private void UpdateUnitVisual(int index)
    {
        bool isOccupied = occupied[index];
        GameObject unit = unitObjects[index];

        float depth = isOccupied ? 0.25f : 0.02f;
        float z = isOccupied ? 0f : 0.12f;

        unit.transform.localPosition = new Vector3(0f, GetUnitCenterY(index), z);
        unit.transform.localScale = new Vector3(0.46f, UnitHeight * 0.9f, depth);
        unit.GetComponent<Renderer>().sharedMaterial = isOccupied ? occupiedMaterial : freeMaterial;
    }

    private void CreateLabel(int unitNumber, float y)
    {
        GameObject labelObject = new GameObject("Label_U" + unitNumber);
        labelObject.transform.SetParent(transform, false);
        labelObject.transform.localPosition = new Vector3(0.29f, y, 0f);
        labelObject.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);

        TextMeshPro label = labelObject.AddComponent<TextMeshPro>();
        label.text = "U" + unitNumber;
        label.fontSize = labelFontSize;
        label.alignment = TextAlignmentOptions.Center;
        label.textWrappingMode = TextWrappingModes.NoWrap;
        label.color = Color.white;
    }
}
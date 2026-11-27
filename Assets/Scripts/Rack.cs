using TMPro;
using UnityEngine;

public class Rack : MonoBehaviour
{
    private const int UnitCount = 12;
    private const float UnitHeight = 0.04445f;
    private const float DeviceWidth = 0.46f;
    private const float DeviceDepth = 0.25f;

    [SerializeField] private Material freeMaterial;
    [SerializeField] private Material occupiedMaterial;
    [SerializeField] private float baseHeight = 0.02f;
    [SerializeField] private float labelFontSize = 0.3f;
    [SerializeField] private float deviceLabelFontSize = 0.25f;

    private bool[] occupied;
    private GameObject[] unitObjects;

    private void Awake()
    {
        occupied = new bool[UnitCount];
        unitObjects = new GameObject[UnitCount];

        for (int i = 0; i < UnitCount; i++)
        {
            occupied[i] = false;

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
            // The free panel is replaced by one box for the whole device.
            unitObjects[i].SetActive(false);
        }

        CreateDevice(bottomIndex, device);

        message = device.model + " installed at U" + (bottomIndex + 1)
            + (topIndex > bottomIndex ? " to U" + (topIndex + 1) : "");
        return true;
    }

    public void Remove(InstalledDevice device, out string message)
    {
        DeviceData data = device.Data;
        int bottomIndex = device.BottomIndex;
        int topIndex = Mathf.Min(bottomIndex + data.heightInUnits - 1, UnitCount - 1);

        for (int i = bottomIndex; i <= topIndex; i++)
        {
            occupied[i] = false;
            unitObjects[i].SetActive(true);   // free panel comes back
            UpdateUnitVisual(i);
        }

        Destroy(device.transform.parent.gameObject);

        message = data.model + " removed from U" + (bottomIndex + 1)
            + (topIndex > bottomIndex ? " to U" + (topIndex + 1) : "");
    }

    private float GetUnitCenterY(int index)
    {
        return baseHeight + (index + 0.5f) * UnitHeight;
    }

    private void UpdateUnitVisual(int index)
    {
        bool isOccupied = occupied[index];
        GameObject unit = unitObjects[index];

        float depth = isOccupied ? DeviceDepth : 0.02f;
        float z = isOccupied ? 0f : 0.12f;

        unit.transform.localPosition = new Vector3(0f, GetUnitCenterY(index), z);
        unit.transform.localScale = new Vector3(DeviceWidth, UnitHeight * 0.9f, depth);
        unit.GetComponent<Renderer>().sharedMaterial = isOccupied ? occupiedMaterial : freeMaterial;
    }

    private void CreateDevice(int bottomIndex, DeviceData device)
    {
        int height = device.heightInUnits;
        float centerY = baseHeight + (bottomIndex + height * 0.5f) * UnitHeight;
        float boxHeight = height * UnitHeight - UnitHeight * 0.1f;

        // Container for box and label, so both are removed together
        GameObject container = new GameObject("Device_" + device.model);
        container.transform.SetParent(transform, false);

        // One colored box that spans all units of the device
        GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
        box.name = "Box";
        box.transform.SetParent(container.transform, false);
        box.transform.localPosition = new Vector3(0f, centerY, 0f);
        box.transform.localScale = new Vector3(DeviceWidth, boxHeight, DeviceDepth);

        Renderer boxRenderer = box.GetComponent<Renderer>();
        boxRenderer.sharedMaterial = occupiedMaterial;
        boxRenderer.material.color = device.color;

        InstalledDevice installed = box.AddComponent<InstalledDevice>();
        installed.Data = device;
        installed.BottomIndex = bottomIndex;

        // Label on the front of the box. It is a child of the rack, not of the box,
        // so the box scale does not stretch the text.
        GameObject labelObject = new GameObject("DeviceLabel_" + device.model);
        labelObject.transform.SetParent(transform, false);
        labelObject.transform.localPosition = new Vector3(0f, centerY, DeviceDepth * 0.5f + 0.002f);
        labelObject.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);

        TextMeshPro label = labelObject.AddComponent<TextMeshPro>();
        label.text = height > 1
            ? "<b>" + device.model + "</b>\n<size=70%>" + device.deviceType + " - " + height + "U</size>"
            : "<b>" + device.model + "</b>";
        label.rectTransform.sizeDelta = new Vector2(DeviceWidth * 0.9f, boxHeight * 0.9f);
        label.enableAutoSizing = true;
        label.fontSizeMin = 0.05f;
        label.fontSizeMax = deviceLabelFontSize;
        label.alignment = TextAlignmentOptions.Center;
        label.textWrappingMode = TextWrappingModes.NoWrap;
        label.color = GetLabelColor(device.color);
        installed.Label = labelObject;
    }

    private static Color GetLabelColor(Color background)
    {
        // Dark text on light colors, white text on dark colors
        float brightness = 0.299f * background.r + 0.587f * background.g + 0.114f * background.b;
        return brightness > 0.6f ? Color.black : Color.white;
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
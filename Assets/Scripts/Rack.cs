using TMPro;
using UnityEngine;

public class Rack : MonoBehaviour
{
    // The title screen sets this before the rack is placed. The rack reads it once, in Awake.
    public static int SelectedUnitCount = 12;

    public int UnitCount { get; private set; }

    private const float UnitHeight = 0.04445f;
    private const float DeviceWidth = 0.46f;
    private const float DeviceDepth = 0.25f;
    private const float FreeUnitFrontZ = 0.13f;   // free panel is at z 0.12 and 0.02 deep, so its front is at 0.13
    private const float ScrewDiameter = 0.016f;
    private const float ScrewOffsetX = 0.215f;   // distance from the middle to the left/right edge
    private const float ScrewInset = 0.01f;      // distance from the top/bottom edge of the device

    [SerializeField] private Material freeMaterial;
    [SerializeField] private Material occupiedMaterial;
    [SerializeField] private float baseHeight = 0.02f;
    [SerializeField] private float labelFontSize = 0.3f;
    [SerializeField] private float deviceLabelFontSize = 0.25f;
    [SerializeField] private Material looseScrewMaterial;
    [SerializeField] private Material tightScrewMaterial;
    [SerializeField] private Material powerLedMaterial;

    private bool[] occupied;
    private GameObject[] unitObjects;
    private GameObject[] freeUnitLabels;   // number on the green panel, only visible while the unit is free

    // Events: the rack only announces what happened. It does not know who listens.
    public static event System.Action<InstalledDevice> DeviceInstalled;
    public static event System.Action<InstalledDevice> DeviceSecured;
    public static event System.Action<InstalledDevice> DeviceRemoved;
    public static event System.Action InstallRejected;

    // A rack now exists / the rack is gone (used to hide and show the AR planes).
    public static event System.Action Spawned;
    public static event System.Action Despawned;

    private void Awake()
    {
        UnitCount = SelectedUnitCount;
        occupied = new bool[UnitCount];
        unitObjects = new GameObject[UnitCount];
        freeUnitLabels = new GameObject[UnitCount];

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
            freeUnitLabels[i] = CreateFreeUnitLabel(i + 1, GetUnitCenterY(i));
        }

        ResizeBackPlate();

        Spawned?.Invoke();
    }

    private void OnDestroy()
    {
        Despawned?.Invoke();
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
            InstallRejected?.Invoke();
            return false;
        }

        for (int i = bottomIndex; i <= topIndex; i++)
        {
            if (occupied[i])
            {
                message = "Does not fit: U" + (i + 1) + " is already occupied";
                InstallRejected?.Invoke();
                return false;
            }
        }

        for (int i = bottomIndex; i <= topIndex; i++)
        {
            occupied[i] = true;
            // The free panel is replaced by one box for the whole device.
            unitObjects[i].SetActive(false);
            freeUnitLabels[i].SetActive(false);
        }

        CreateDevice(bottomIndex, device);

        message = device.model + " installed at U" + (bottomIndex + 1)
            + (topIndex > bottomIndex ? " to U" + (topIndex + 1) : "");
        return true;
    }

    public void TryTighten(Screw screw, out string message)
    {
        if (screw.IsTightened)
        {
            message = "This screw is already tight";
            return;
        }

        screw.Tighten(tightScrewMaterial);

        InstalledDevice device = screw.Owner;
        message = device.IsSecured
            ? device.Data.model + " is secured and powered on"
            : "Screw " + device.ScrewsTightened + " of " + device.ScrewsTotal + " tightened";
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
            freeUnitLabels[i].SetActive(true);
            UpdateUnitVisual(i);
        }

        DeviceRemoved?.Invoke(device);
        Destroy(device.transform.parent.gameObject);

        message = data.model + " removed from U" + (bottomIndex + 1)
            + (topIndex > bottomIndex ? " to U" + (topIndex + 1) : "");
    }

    // Removes every installed device, so the rack is empty again for the next order.
    public void ClearAll()
    {
        foreach (InstalledDevice device in GetComponentsInChildren<InstalledDevice>())
        {
            Remove(device, out _);
        }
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
        installed.Secured += CreatePowerLed;

        CreateScrews(container.transform, installed, centerY, boxHeight);
        DeviceInstalled?.Invoke(installed);

        // Label is a child of the container (not the box), so the box scale does not stretch the text.
        GameObject labelObject = new GameObject("DeviceLabel_" + device.model);
        labelObject.transform.SetParent(container.transform, false);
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
    }

    private void CreateScrews(Transform container, InstalledDevice device, float centerY, float boxHeight)
    {
        float offsetY = boxHeight * 0.5f - ScrewInset;
        float z = DeviceDepth * 0.5f + 0.004f;   // slightly in front of the device

        Vector3[] positions =
        {
            new Vector3(-ScrewOffsetX, centerY - offsetY, z),
            new Vector3(-ScrewOffsetX, centerY + offsetY, z),
            new Vector3(ScrewOffsetX, centerY - offsetY, z),
            new Vector3(ScrewOffsetX, centerY + offsetY, z)
        };

        device.ScrewsTotal = positions.Length;

        foreach (Vector3 position in positions)
        {
            GameObject screwObject = CreateDisc("Screw", container, position, ScrewDiameter, looseScrewMaterial);
            screwObject.AddComponent<Screw>().Owner = device;

            // Naming CapsuleCollider here keeps Unity from stripping it from the build.
            // The radius is also raised (default 0.5) to give the finger a bigger target.
            CapsuleCollider hitArea = screwObject.GetComponent<CapsuleCollider>();
            hitArea.radius = 0.65f;
        }
    }

    private void CreatePowerLed(InstalledDevice device)
    {
        Vector3 position = new Vector3(0.18f, device.transform.localPosition.y, DeviceDepth * 0.5f + 0.003f);
        GameObject led = CreateDisc("PowerLed", device.transform.parent, position, 0.012f, powerLedMaterial);

        // The LED is only decoration, it must not catch taps.
        Destroy(led.GetComponent<Collider>());

        DeviceSecured?.Invoke(device);
    }

    // A flat cylinder that faces the front of the rack.
    private static GameObject CreateDisc(string name, Transform parent, Vector3 position, float diameter, Material material)
    {
        GameObject disc = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        disc.name = name;
        disc.transform.SetParent(parent, false);
        disc.transform.localPosition = position;
        disc.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        disc.transform.localScale = new Vector3(diameter, 0.003f, diameter);
        disc.GetComponent<Renderer>().sharedMaterial = material;
        return disc;
    }

    private static Color GetLabelColor(Color background)
    {
        // Dark text on light colors, white text on dark colors
        float brightness = 0.299f * background.r + 0.587f * background.g + 0.114f * background.b;
        return brightness > 0.6f ? Color.black : Color.white;
    }

    // The prefab back plate is made for 12 units. This sizes it for the chosen number of units:
    // height = space under the first unit + all units + a small margin on top.
    private void ResizeBackPlate()
    {
        Transform plate = transform.Find("BackPlate");
        if (plate == null) return;

        float height = baseHeight + UnitCount * UnitHeight + 0.02f;
        plate.localScale = new Vector3(plate.localScale.x, height, plate.localScale.z);
        plate.localPosition = new Vector3(plate.localPosition.x, height * 0.5f, plate.localPosition.z);
    }

    // The unit number on the front of the green panel, so units can be read from any angle without counting.
    private GameObject CreateFreeUnitLabel(int unitNumber, float y)
    {
        GameObject labelObject = new GameObject("FreeLabel_U" + unitNumber);
        labelObject.transform.SetParent(transform, false);
        labelObject.transform.localPosition = new Vector3(0f, y, FreeUnitFrontZ + 0.002f);
        labelObject.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);

        TextMeshPro label = labelObject.AddComponent<TextMeshPro>();
        label.text = "<b>U" + unitNumber + "</b>";
        label.rectTransform.sizeDelta = new Vector2(DeviceWidth * 0.9f, UnitHeight * 0.8f);
        label.enableAutoSizing = true;
        label.fontSizeMin = 0.05f;
        label.fontSizeMax = deviceLabelFontSize;
        label.alignment = TextAlignmentOptions.Center;
        label.textWrappingMode = TextWrappingModes.NoWrap;
        label.color = Color.black;
        return labelObject;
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
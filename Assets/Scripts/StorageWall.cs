using TMPro;
using UnityEngine;

// Builds a small shelf wall with one box per device.
public class StorageWall : MonoBehaviour
{
    private const int BoxesPerShelf = 3;
    private const float ColumnSpacing = 0.24f;
    private const float ShelfSpacing = 0.28f;
    private const float FirstShelfHeight = 0.04f;
    private const float BoxWidth = 0.2f;
    private const float BoxDepth = 0.12f;
    private const float HeightPerUnit = 0.05f;

    [SerializeField] private DeviceData[] devices;
    [SerializeField] private Material boxMaterial;
    [SerializeField] private Material shelfMaterial;
    [SerializeField] private float labelFontSize = 0.25f;

    private void Awake()
    {
        ContactShadow.Create(transform, new Vector2(1.0f, 0.5f));

        for (int i = 0; i < devices.Length; i++)
        {
            int shelf = i / BoxesPerShelf;
            int column = i % BoxesPerShelf;
            float shelfY = FirstShelfHeight + shelf * ShelfSpacing;

            if (column == 0) CreateShelf(shelfY);

            // The wall is turned towards the player, so positive x is on the player's left.
            float x = (1 - column) * ColumnSpacing;
            CreateBox(devices[i], x, shelfY);
        }
    }

    private void CreateShelf(float topY)
    {
        GameObject shelf = GameObject.CreatePrimitive(PrimitiveType.Cube);
        shelf.name = "Shelf";
        shelf.transform.SetParent(transform, false);
        shelf.transform.localPosition = new Vector3(0f, topY - 0.01f, 0f);
        shelf.transform.localScale = new Vector3(ColumnSpacing * BoxesPerShelf + 0.04f, 0.02f, BoxDepth + 0.04f);
        shelf.GetComponent<Renderer>().sharedMaterial = shelfMaterial;
    }

    private void CreateBox(DeviceData device, float x, float shelfY)
    {
        float height = device.heightInUnits * HeightPerUnit;
        float centerY = shelfY + height * 0.5f;

        GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
        box.name = "Box_" + device.model;
        box.transform.SetParent(transform, false);
        box.transform.localPosition = new Vector3(x, centerY, 0f);
        box.transform.localScale = new Vector3(BoxWidth, height, BoxDepth);
        box.AddComponent<StorageBox>().Data = device;

        Renderer boxRenderer = box.GetComponent<Renderer>();
        boxRenderer.sharedMaterial = boxMaterial;
        boxRenderer.material.color = device.color;

        // The label is not a child of the box, so the box scale does not stretch the text.
        GameObject labelObject = new GameObject("BoxLabel_" + device.model);
        labelObject.transform.SetParent(transform, false);
        labelObject.transform.localPosition = new Vector3(x, centerY, BoxDepth * 0.5f + 0.002f);
        labelObject.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);

        TextMeshPro label = labelObject.AddComponent<TextMeshPro>();
        label.text = "<b>" + device.model + "</b>\n" + device.heightInUnits + "U";
        label.rectTransform.sizeDelta = new Vector2(BoxWidth * 0.9f, height * 0.9f);
        label.enableAutoSizing = true;
        label.fontSizeMin = 0.05f;
        label.fontSizeMax = labelFontSize;
        label.alignment = TextAlignmentOptions.Center;
        label.textWrappingMode = TextWrappingModes.NoWrap;
        label.color = Color.white;
    }
}
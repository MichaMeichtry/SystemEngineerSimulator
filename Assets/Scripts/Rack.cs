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

    private void Awake()
    {
        for (int i = 0; i < UnitCount; i++)
        {
            bool occupied = i < occupiedUnits.Length && occupiedUnits[i];

            GameObject unit = GameObject.CreatePrimitive(PrimitiveType.Cube);
            unit.name = "Unit_" + (i + 1);
            unit.transform.SetParent(transform, false);

            float y = baseHeight + (i + 0.5f) * UnitHeight;
            float depth = occupied ? 0.25f : 0.02f;
            float z = occupied ? 0f : -0.13f;

            unit.transform.localPosition = new Vector3(0f, y, z);
            unit.transform.localScale = new Vector3(0.46f, UnitHeight * 0.9f, depth);
            unit.GetComponent<Renderer>().sharedMaterial = occupied ? occupiedMaterial : freeMaterial;

            CreateLabel(i + 1, y);
        }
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
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DeviceListUI : MonoBehaviour
{
    [SerializeField] private SelectedDevice selectedDevice;
    [SerializeField] private DeviceData[] devices;
    [SerializeField] private Button buttonPrefab;
    [SerializeField] private Transform listParent;
    [SerializeField] private TMP_Text selectedLabel;

    private void Start()
    {
        foreach (DeviceData device in devices)
        {
            Button button = Instantiate(buttonPrefab, listParent);
            button.GetComponentInChildren<TMP_Text>().text = device.model + "\n" + device.heightInUnits + "U";
            button.onClick.AddListener(() => selectedDevice.Select(device));
        }

        selectedDevice.Changed += OnSelectionChanged;
        OnSelectionChanged(selectedDevice.Current);
    }

    private void OnDestroy()
    {
        if (selectedDevice != null)
        {
            selectedDevice.Changed -= OnSelectionChanged;
        }
    }

    private void OnSelectionChanged(DeviceData device)
    {
        if (device == null)
        {
            selectedLabel.text = "Selected: none";
        }
        else
        {
            selectedLabel.text = "Selected: " + device.model + " (" + device.heightInUnits + "U)";
        }
    }
}
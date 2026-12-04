using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Sits on a button and shows or hides the device list (fallback for the storage wall).
[RequireComponent(typeof(Button))]
public class ListToggle : MonoBehaviour
{
    [SerializeField] private GameObject deviceList;

    private IEnumerator Start()
    {
        GetComponent<Button>().onClick.AddListener(Toggle);

        // Wait one frame so DeviceListUI has built its buttons before the list is hidden.
        yield return null;
        SetVisible(false);
    }

    private void Toggle()
    {
        SetVisible(!deviceList.activeSelf);
    }

    private void SetVisible(bool visible)
    {
        deviceList.SetActive(visible);
        GetComponentInChildren<TMP_Text>().text = visible ? "Hide list" : "Storage list";
    }
}

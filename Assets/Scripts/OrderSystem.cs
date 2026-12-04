using TMPro;
using UnityEngine;

// Shows the current order, checks what the player does and counts mistakes.
public class OrderSystem : MonoBehaviour
{
    [SerializeField] private OrderData order;
    [SerializeField] private TMP_Text orderLabel;

    private int mistakes;
    private bool completed;
    private string hint = "";

    private void OnEnable()
    {
        Rack.DeviceInstalled += OnDeviceInstalled;
        Rack.InstallRejected += OnInstallRejected;
        Rack.DeviceSecured += OnDeviceSecured;
        Rack.DeviceRemoved += OnDeviceRemoved;
    }

    private void OnDisable()
    {
        Rack.DeviceInstalled -= OnDeviceInstalled;
        Rack.InstallRejected -= OnInstallRejected;
        Rack.DeviceSecured -= OnDeviceSecured;
        Rack.DeviceRemoved -= OnDeviceRemoved;
    }

    private void Start()
    {
        Refresh();
    }

    private bool Matches(InstalledDevice installed)
    {
        return installed.Data == order.device && installed.BottomIndex == order.bottomUnit - 1;
    }

    private void OnDeviceInstalled(InstalledDevice installed)
    {
        if (completed) return;

        if (Matches(installed))
        {
            hint = "Correct! Now tighten all screws";
        }
        else
        {
            mistakes++;
            hint = "Wrong device or unit: hold it to remove";
        }

        Refresh();
    }

    private void OnInstallRejected()
    {
        if (completed) return;

        mistakes++;
        hint = "That does not fit";
        Refresh();
    }

    private void OnDeviceSecured(InstalledDevice installed)
    {
        if (completed || !Matches(installed)) return;

        completed = true;
        Refresh();
    }

    private void OnDeviceRemoved(InstalledDevice installed)
    {
        if (completed) return;

        hint = "";
        Refresh();
    }

    private void Refresh()
    {
        if (completed)
        {
            orderLabel.text = "<b>Order complete!</b>\nMistakes: " + mistakes;
            return;
        }

        orderLabel.text = "<b>Order:</b> " + order.device.model + " (" + order.device.heightInUnits
            + "U) at U" + order.bottomUnit
            + "\nMistakes: " + mistakes
            + (hint.Length > 0 ? "\n" + hint : "");
    }
}

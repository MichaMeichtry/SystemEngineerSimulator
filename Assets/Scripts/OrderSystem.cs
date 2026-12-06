using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Runs a round of orders one after the other: shows the current order,
// checks what the player does, counts mistakes and moves on to the next order.
public class OrderSystem : MonoBehaviour
{
    [SerializeField] private OrderData[] orders;
    [SerializeField] private TMP_Text orderLabel;
    [SerializeField] private Button nextButton;

    private int currentIndex;
    private int mistakes;
    private bool orderDone;
    private bool roundDone;
    private string hint = "";

    private OrderData Current => orders[currentIndex];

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
        if (orders == null || orders.Length == 0)
        {
            orderLabel.text = "No orders assigned";
            nextButton.gameObject.SetActive(false);
            enabled = false;   // also calls OnDisable, so no events arrive
            return;
        }

        nextButton.onClick.AddListener(OnNextClicked);
        Refresh();
    }

    private bool Matches(InstalledDevice installed)
    {
        return installed.Data == Current.device && installed.BottomIndex == Current.bottomUnit - 1;
    }

    private void OnDeviceInstalled(InstalledDevice installed)
    {
        if (orderDone) return;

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
        if (orderDone) return;

        mistakes++;
        hint = "That does not fit";
        Refresh();
    }

    private void OnDeviceSecured(InstalledDevice installed)
    {
        if (orderDone || !Matches(installed)) return;

        orderDone = true;
        roundDone = currentIndex == orders.Length - 1;
        Refresh();
    }

    private void OnDeviceRemoved(InstalledDevice installed)
    {
        if (orderDone) return;

        hint = "";
        Refresh();
    }

    // Called by the button after an order (or the whole round) is complete.
    private void OnNextClicked()
    {
        // Clear first: orderDone is still true, so the removal events are ignored.
        Rack rack = FindAnyObjectByType<Rack>();
        if (rack != null) rack.ClearAll();

        if (roundDone)
        {
            currentIndex = 0;
            mistakes = 0;
            roundDone = false;
        }
        else
        {
            currentIndex++;
        }

        orderDone = false;
        hint = "";
        Refresh();
    }

    private void Refresh()
    {
        nextButton.gameObject.SetActive(orderDone);
        string progress = "Order " + (currentIndex + 1) + " of " + orders.Length;

        if (roundDone)
        {
            orderLabel.text = "<b>Round complete!</b>\nOrders: " + orders.Length + "\nMistakes: " + mistakes;
            SetButtonText("Play again");
        }
        else if (orderDone)
        {
            orderLabel.text = "<b>" + progress + " complete!</b>\nMistakes: " + mistakes;
            SetButtonText("Next order");
        }
        else
        {
            orderLabel.text = "<b>" + progress + ":</b> " + Current.device.model + " ("
                + Current.device.heightInUnits + "U) at U" + Current.bottomUnit
                + "\nMistakes: " + mistakes
                + (hint.Length > 0 ? "\n" + hint : "");
        }
    }

    private void SetButtonText(string text)
    {
        nextButton.GetComponentInChildren<TMP_Text>().text = text;
    }
}
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

// Runs a round of orders one after the other: shows the current order,
// checks what the player does, counts mistakes, measures time and rates the round.
// In freestyle mode there are no orders: the player just builds.
// The title screen starts a game with StartGame, the Menu button opens the title screen again.
public class OrderSystem : MonoBehaviour
{
    [SerializeField] private OrderData[] orders;              // the pool of all orders
    [SerializeField] private int ordersPerRound = 3;          // how many orders of the pool make up one round
    [SerializeField] private TMP_Text orderLabel;
    [SerializeField] private GameObject orderPanel;
    [SerializeField] private Button nextButton;
    [FormerlySerializedAs("freestyleButton")]   // the old name, so the link in the scene is kept
    [SerializeField] private Button menuButton;
    [SerializeField] private float timeLimitPerOrder = 45f;   // seconds, used for the rating

    private const int MaxStars = 3;

    private int currentIndex;
    private int mistakes;
    private bool orderDone;
    private bool roundDone;
    private bool freestyle;
    private string technician = "";
    private string hint = "";

    private SelectedDevice selectedDevice;
    private TitleScreen titleScreen;
    private bool started;            // true after the first device is picked in the round
    private float elapsed;           // seconds of play time in this round
    private int shownSeconds = -1;   // last whole second shown, so the label is only rebuilt once per second

    private OrderData[] roundOrders = new OrderData[0];   // the orders of this round, chosen from the pool

    private OrderData Current => roundOrders[currentIndex];

    // True whenever the order logic must not react (freestyle, order finished, or no order available).
    private bool Idle => freestyle || orderDone || roundOrders.Length == 0;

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

        if (selectedDevice != null) selectedDevice.Changed -= OnDeviceSelected;
    }

    private void Start()
    {
        if (orders == null || orders.Length == 0)
        {
            orderLabel.text = "No orders assigned";
            nextButton.gameObject.SetActive(false);
            menuButton.gameObject.SetActive(false);
            enabled = false;   // also calls OnDisable, so no events arrive
            return;
        }

        BuildRound(Rack.SelectedUnitCount);
        nextButton.onClick.AddListener(OnNextClicked);
        menuButton.onClick.AddListener(OnMenuClicked);
        menuButton.GetComponentInChildren<TMP_Text>().text = "Menu";
        titleScreen = FindAnyObjectByType<TitleScreen>();

        // The selection holder lives in the scene (GameCore), so it can be found here.
        selectedDevice = FindAnyObjectByType<SelectedDevice>();
        if (selectedDevice != null) selectedDevice.Changed += OnDeviceSelected;

        Refresh();
    }

    // The clock only runs while an order is being worked on.
    private void Update()
    {
        if (!started || Idle) return;

        elapsed += Time.deltaTime;

        int seconds = (int)elapsed;
        if (seconds != shownSeconds)
        {
            Refresh();
        }
    }

    private bool Matches(InstalledDevice installed)
    {
        return installed.Data == Current.device && installed.BottomIndex == Current.bottomUnit - 1;
    }

    // Picking a device (from the shelf or the list) starts the clock of the round.
    private void OnDeviceSelected(DeviceData device)
    {
        if (Idle || started) return;

        started = true;
        Refresh();
    }

    private void OnDeviceInstalled(InstalledDevice installed)
    {
        if (Idle) return;

        started = true;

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
        if (Idle) return;

        started = true;
        mistakes++;
        hint = "That does not fit";
        Refresh();
    }

    private void OnDeviceSecured(InstalledDevice installed)
    {
        if (Idle || !Matches(installed)) return;

        orderDone = true;
        roundDone = currentIndex == roundOrders.Length - 1;
        Refresh();
    }

    private void OnDeviceRemoved(InstalledDevice installed)
    {
        if (Idle) return;

        hint = "";
        Refresh();
    }

    // Called by the button after an order (or the whole round) is complete.
    private void OnNextClicked()
    {
        // Clear first: orderDone is still true, so the removal events are ignored.
        ClearRack();

        if (roundDone)
        {
            ResetRound();
            BuildRound(Rack.SelectedUnitCount);   // "Play again" draws new orders
        }
        else
        {
            currentIndex++;
            orderDone = false;
            hint = "";
        }

        Refresh();
    }

    // Called by the title screen. Every start begins with a fresh round.
    // A rack of another size is removed, so the next tap on the floor places a new one.
    public void StartGame(string technicianName, bool freestyleMode, int rackUnits)
    {
        technician = technicianName;
        freestyle = freestyleMode;
        Rack.SelectedUnitCount = rackUnits;

        ResetRound();
        BuildRound(rackUnits);

        Rack rack = FindAnyObjectByType<Rack>();
        if (rack != null)
        {
            if (rack.UnitCount != rackUnits) Destroy(rack.gameObject);
            else rack.ClearAll();
        }

        Refresh();
    }

    // Picks the orders of one round: only orders that fit the rack, in random order.
    private void BuildRound(int rackUnits)
    {
        List<OrderData> pool = new List<OrderData>();
        foreach (OrderData order in orders)
        {
            if (order != null && order.Fits(rackUnits)) pool.Add(order);
        }

        // Shuffle (Fisher-Yates): swap each entry with a random entry at or before it.
        for (int i = pool.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (pool[i], pool[j]) = (pool[j], pool[i]);
        }

        roundOrders = pool.GetRange(0, Mathf.Min(ordersPerRound, pool.Count)).ToArray();
    }

    private void OnMenuClicked()
    {
        if (titleScreen != null) titleScreen.Open();
    }

    private void ResetRound()
    {
        currentIndex = 0;
        mistakes = 0;
        elapsed = 0f;
        started = false;
        orderDone = false;
        roundDone = false;
        hint = "";
    }

    private void ClearRack()
    {
        Rack rack = FindAnyObjectByType<Rack>();
        if (rack != null) rack.ClearAll();
    }

    private void Refresh()
    {
        shownSeconds = (int)elapsed;

        orderPanel.SetActive(!freestyle);
        nextButton.gameObject.SetActive(orderDone && !freestyle);

        if (freestyle) return;

        if (roundOrders.Length == 0)
        {
            orderLabel.text = "No order fits this rack size";
            return;
        }

        string progress = "Order " + (currentIndex + 1) + " of " + roundOrders.Length;
        string status = "Mistakes: " + mistakes + "   Time: " + FormatTime(elapsed);

        if (roundDone)
        {
            string who = technician.Length > 0 ? ", " + technician : "";
            orderLabel.text = "<b>Round complete" + who + "!</b>\n" + status
                + "\nRating: " + CalculateStars() + " of " + MaxStars + " stars";
            SetButtonText("Play again");
        }
        else if (orderDone)
        {
            orderLabel.text = "<b>" + progress + " complete!</b>\n" + status;
            SetButtonText("Next order");
        }
        else
        {
            orderLabel.text = "<b>" + progress + ":</b> " + Current.device.model + " ("
                + Current.device.heightInUnits + "U) at U" + Current.bottomUnit
                + "\n" + status
                + (hint.Length > 0 ? "\n" + hint : "");
        }
    }

    // 3 stars, minus one for many mistakes, minus one for very many, minus one for too slow.
    private int CalculateStars()
    {
        int stars = MaxStars;

        if (mistakes > roundOrders.Length) stars--;
        if (mistakes > roundOrders.Length * 3) stars--;
        if (elapsed > timeLimitPerOrder * roundOrders.Length) stars--;

        return Mathf.Max(stars, 1);
    }

    private static string FormatTime(float seconds)
    {
        int total = (int)seconds;
        return (total / 60) + ":" + (total % 60).ToString("00");
    }

    private void SetButtonText(string text)
    {
        nextButton.GetComponentInChildren<TMP_Text>().text = text;
    }
}
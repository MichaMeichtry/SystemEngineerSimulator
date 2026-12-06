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
    [SerializeField] private OrderData[] orders;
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
        if (!started || orderDone || freestyle) return;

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
        if (freestyle || orderDone || started) return;

        started = true;
        Refresh();
    }

    private void OnDeviceInstalled(InstalledDevice installed)
    {
        if (freestyle || orderDone) return;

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
        if (freestyle || orderDone) return;

        started = true;
        mistakes++;
        hint = "That does not fit";
        Refresh();
    }

    private void OnDeviceSecured(InstalledDevice installed)
    {
        if (freestyle || orderDone || !Matches(installed)) return;

        orderDone = true;
        roundDone = currentIndex == orders.Length - 1;
        Refresh();
    }

    private void OnDeviceRemoved(InstalledDevice installed)
    {
        if (freestyle || orderDone) return;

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
        }
        else
        {
            currentIndex++;
            orderDone = false;
            hint = "";
        }

        Refresh();
    }

    // Called by the title screen. Every start begins with an empty rack and a fresh round.
    public void StartGame(string technicianName, bool freestyleMode)
    {
        technician = technicianName;
        freestyle = freestyleMode;

        ResetRound();
        ClearRack();
        Refresh();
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

        string progress = "Order " + (currentIndex + 1) + " of " + orders.Length;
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

        if (mistakes > orders.Length) stars--;
        if (mistakes > orders.Length * 3) stars--;
        if (elapsed > timeLimitPerOrder * orders.Length) stars--;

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
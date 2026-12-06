using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Title screen: technician name and mode choice.
// It builds its own UI at runtime (like ConfirmDialog), so the scene only needs
// this script on an empty object and a link to the Canvas.
public class TitleScreen : MonoBehaviour
{
    // Colors in one place, so the look can be changed quickly in M8.
    private static readonly Color BackgroundColor = new Color(0.08f, 0.09f, 0.12f, 1f);
    private static readonly Color OrdersButtonColor = new Color(0.2f, 0.6f, 0.3f, 1f);
    private static readonly Color FreestyleButtonColor = new Color(0.3f, 0.4f, 0.7f, 1f);

    [SerializeField] private Canvas canvas;
    [SerializeField] private Sprite logo;   // optional: leave empty for no logo

    // The world (rack, wall) must not react to taps while this is true.
    public static bool IsOpen { get; private set; }

    private GameObject panel;
    private TMP_InputField nameField;
    private OrderSystem orderSystem;

    private void Awake()
    {
        if (canvas == null) canvas = FindAnyObjectByType<Canvas>();

        BuildPanel();
        Open();
    }

    private void Start()
    {
        orderSystem = FindAnyObjectByType<OrderSystem>();
    }

    private void OnDestroy()
    {
        IsOpen = false;
    }

    public void Open()
    {
        panel.transform.SetAsLastSibling();   // draw on top of everything else
        panel.SetActive(true);
        IsOpen = true;
    }

    private void Close()
    {
        panel.SetActive(false);
        IsOpen = false;
    }

    private void StartGame(bool freestyle)
    {
        string technician = nameField.text.Trim();

        Close();
        orderSystem.StartGame(technician, freestyle);
    }

    private void BuildPanel()
    {
        // Full screen background. It also catches taps so nothing behind it reacts.
        panel = new GameObject("TitleScreen", typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(canvas.transform, false);
        RectTransform rect = (RectTransform)panel.transform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        panel.GetComponent<Image>().color = BackgroundColor;

        if (logo != null)
        {
            CreateLogo(new Vector2(300f, 300f), new Vector2(0f, 790f));
        }

        CreateText("Title", "System Engineer\nSimulator", 90f, new Vector2(900f, 260f), new Vector2(0f, 500f));
        CreateText("NameLabel", "Technician name", 44f, new Vector2(700f, 70f), new Vector2(0f, 300f));
        nameField = CreateInputField(new Vector2(700f, 120f), new Vector2(0f, 210f));

        Button orders = CreateButton("Start orders", new Vector2(700f, 140f), new Vector2(0f, 20f), OrdersButtonColor);
        orders.onClick.AddListener(() => StartGame(false));

        Button freestyle = CreateButton("Start freestyle", new Vector2(700f, 140f), new Vector2(0f, -160f), FreestyleButtonColor);
        freestyle.onClick.AddListener(() => StartGame(true));

        CreateText("Info", "Orders: install the right devices quickly.\nFreestyle: just build, nothing is counted.",
            38f, new Vector2(900f, 140f), new Vector2(0f, -330f));
    }

    private void CreateLogo(Vector2 size, Vector2 position)
    {
        GameObject obj = new GameObject("Logo", typeof(RectTransform), typeof(Image));
        obj.transform.SetParent(panel.transform, false);
        RectTransform rect = (RectTransform)obj.transform;
        rect.sizeDelta = size;
        rect.anchoredPosition = position;

        Image image = obj.GetComponent<Image>();
        image.sprite = logo;
        image.preserveAspect = true;
        image.raycastTarget = false;
    }

    private void CreateText(string objectName, string text, float fontSize, Vector2 size, Vector2 position)
    {
        GameObject obj = new GameObject(objectName, typeof(RectTransform));
        obj.transform.SetParent(panel.transform, false);
        RectTransform rect = (RectTransform)obj.transform;
        rect.sizeDelta = size;
        rect.anchoredPosition = position;

        TextMeshProUGUI label = obj.AddComponent<TextMeshProUGUI>();
        label.text = text;
        label.fontSize = fontSize;
        label.alignment = TextAlignmentOptions.Center;
        label.color = Color.white;
        label.raycastTarget = false;
    }

    private TMP_InputField CreateInputField(Vector2 size, Vector2 position)
    {
        GameObject obj = TMP_DefaultControls.CreateInputField(new TMP_DefaultControls.Resources());
        obj.name = "NameField";
        obj.transform.SetParent(panel.transform, false);
        RectTransform rect = (RectTransform)obj.transform;
        rect.sizeDelta = size;
        rect.anchoredPosition = position;

        TMP_InputField input = obj.GetComponent<TMP_InputField>();
        input.characterLimit = 16;
        input.textComponent.fontSize = 48f;

        TMP_Text placeholder = (TMP_Text)input.placeholder;
        placeholder.text = "Your name";
        placeholder.fontSize = 48f;

        return input;
    }

    private Button CreateButton(string text, Vector2 size, Vector2 position, Color color)
    {
        GameObject obj = TMP_DefaultControls.CreateButton(new TMP_DefaultControls.Resources());
        obj.name = text;
        obj.transform.SetParent(panel.transform, false);
        RectTransform rect = (RectTransform)obj.transform;
        rect.sizeDelta = size;
        rect.anchoredPosition = position;
        obj.GetComponent<Image>().color = color;

        TMP_Text label = obj.GetComponentInChildren<TMP_Text>();
        label.text = text;
        label.fontSize = 52f;
        label.color = Color.white;

        return obj.GetComponent<Button>();
    }
}

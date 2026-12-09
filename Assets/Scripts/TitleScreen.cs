using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Title screen: technician name, rack size and mode choice.
// It builds its own UI at runtime (like ConfirmDialog), so the scene only needs
// this script on an empty object and a link to the Canvas.
public class TitleScreen : MonoBehaviour
{
    // Colors and font sizes come from UIStyle, so the look is changed in one place.

    // Moves the whole layout up or down (negative = down), so the block sits in the middle of the screen.
    private const float LayoutShiftY = -180f;

    // The rack sizes offered on the screen. Add or remove a number to change the buttons.
    private static readonly int[] RackSizes = { 8, 12, 16, 24 };

    [SerializeField] private Canvas canvas;
    [SerializeField] private Sprite logo;   // optional: leave empty for no logo

    // The world (rack, wall) must not react to taps while this is true.
    public static bool IsOpen { get; private set; }

    private GameObject panel;
    private TMP_InputField nameField;
    private Button[] sizeButtons;
    private int selectedSize = 12;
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
        orderSystem.StartGame(technician, freestyle, selectedSize);
    }

    private void SelectSize(int size)
    {
        selectedSize = size;

        for (int i = 0; i < RackSizes.Length; i++)
        {
            bool selected = RackSizes[i] == selectedSize;
            sizeButtons[i].GetComponent<Image>().color = selected ? UIStyle.Accent : UIStyle.Button;
            sizeButtons[i].GetComponentInChildren<TMP_Text>().color = selected ? UIStyle.TextOnAccent : UIStyle.TextMain;
        }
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
        panel.GetComponent<Image>().color = UIStyle.Background;

        if (logo != null)
        {
            CreateLogo(new Vector2(240f, 240f), new Vector2(0f, 820f));
        }

        // The second title line is orange: "Simulator".
        string title = "System Engineer\n<color=#" + ColorUtility.ToHtmlStringRGB(UIStyle.Accent) + ">Simulator</color>";
        CreateText("Title", title, UIStyle.Title, UIStyle.TextMain, new Vector2(900f, 260f), new Vector2(0f, 560f));

        CreateText("NameLabel", "Technician name", UIStyle.Small, UIStyle.TextMuted, new Vector2(700f, 60f), new Vector2(0f, 370f));
        nameField = CreateInputField(new Vector2(700f, 120f), new Vector2(0f, 265f));

        CreateText("SizeLabel", "Rack size", UIStyle.Small, UIStyle.TextMuted, new Vector2(700f, 60f), new Vector2(0f, 150f));
        CreateSizeButtons(40f);

        Button orders = CreateButton("Start orders", new Vector2(700f, 140f), new Vector2(0f, -150f), UIStyle.Accent, UIStyle.Heading);
        orders.onClick.AddListener(() => StartGame(false));

        Button freestyle = CreateButton("Start freestyle", new Vector2(700f, 140f), new Vector2(0f, -320f), UIStyle.Button, UIStyle.Heading);
        freestyle.onClick.AddListener(() => StartGame(true));

        CreateText("Info", "Orders: install the right devices quickly.\nFreestyle: just build, nothing is counted.",
            UIStyle.Small, UIStyle.TextMuted, new Vector2(900f, 140f), new Vector2(0f, -500f));
    }

    // One row of buttons, 700 wide in total, one button per entry of RackSizes.
    private void CreateSizeButtons(float y)
    {
        const float totalWidth = 700f;
        const float spacing = 20f;

        int count = RackSizes.Length;
        float width = (totalWidth - spacing * (count - 1)) / count;
        sizeButtons = new Button[count];

        for (int i = 0; i < count; i++)
        {
            int size = RackSizes[i];   // copy for the click action below
            float x = -totalWidth * 0.5f + width * 0.5f + i * (width + spacing);

            Button button = CreateButton(size + "U", new Vector2(width, 110f), new Vector2(x, y), UIStyle.Button, UIStyle.Body);
            button.onClick.AddListener(() => SelectSize(size));
            sizeButtons[i] = button;
        }

        SelectSize(selectedSize);
    }

    private void CreateLogo(Vector2 size, Vector2 position)
    {
        GameObject obj = new GameObject("Logo", typeof(RectTransform), typeof(Image));
        obj.transform.SetParent(panel.transform, false);
        RectTransform rect = (RectTransform)obj.transform;
        rect.sizeDelta = size;
        rect.anchoredPosition = position + new Vector2(0f, LayoutShiftY);

        Image image = obj.GetComponent<Image>();
        image.sprite = logo;
        image.preserveAspect = true;
        image.raycastTarget = false;
    }

    private void CreateText(string objectName, string text, float fontSize, Color color, Vector2 size, Vector2 position)
    {
        GameObject obj = new GameObject(objectName, typeof(RectTransform));
        obj.transform.SetParent(panel.transform, false);
        RectTransform rect = (RectTransform)obj.transform;
        rect.sizeDelta = size;
        rect.anchoredPosition = position + new Vector2(0f, LayoutShiftY);

        TextMeshProUGUI label = obj.AddComponent<TextMeshProUGUI>();
        label.text = text;
        label.fontSize = fontSize;
        label.alignment = TextAlignmentOptions.Center;
        label.color = color;
        label.raycastTarget = false;
    }

    private TMP_InputField CreateInputField(Vector2 size, Vector2 position)
    {
        GameObject obj = TMP_DefaultControls.CreateInputField(new TMP_DefaultControls.Resources());
        obj.name = "NameField";
        obj.transform.SetParent(panel.transform, false);
        RectTransform rect = (RectTransform)obj.transform;
        rect.sizeDelta = size;
        rect.anchoredPosition = position + new Vector2(0f, LayoutShiftY);
        UIStyle.ApplyBox(obj.GetComponent<Image>(), UIStyle.Field);

        TMP_InputField input = obj.GetComponent<TMP_InputField>();
        input.characterLimit = 16;

        // The blinking cursor must be visible on the dark field.
        input.customCaretColor = true;
        input.caretColor = UIStyle.Accent;

        // Typed text: white, big, centered both ways.
        TMP_Text text = input.textComponent;
        text.fontSize = UIStyle.Heading;
        text.alignment = TextAlignmentOptions.Center;
        text.color = UIStyle.TextMain;

        // Placeholder: same size and position as the typed text, but muted and not italic.
        TMP_Text placeholder = (TMP_Text)input.placeholder;
        placeholder.text = "Your name";
        placeholder.fontSize = UIStyle.Heading;
        placeholder.fontStyle = FontStyles.Normal;
        placeholder.alignment = TextAlignmentOptions.Center;
        placeholder.color = UIStyle.TextMuted;

        return input;
    }

    private Button CreateButton(string text, Vector2 size, Vector2 position, Color color, float fontSize)
    {
        GameObject obj = TMP_DefaultControls.CreateButton(new TMP_DefaultControls.Resources());
        obj.name = text;
        obj.transform.SetParent(panel.transform, false);
        RectTransform rect = (RectTransform)obj.transform;
        rect.sizeDelta = size;
        rect.anchoredPosition = position + new Vector2(0f, LayoutShiftY);
        UIStyle.ApplyBox(obj.GetComponent<Image>(), color);

        TMP_Text label = obj.GetComponentInChildren<TMP_Text>();
        label.text = text;
        label.fontSize = fontSize;
        label.color = color == UIStyle.Accent ? UIStyle.TextOnAccent : UIStyle.TextMain;

        return obj.GetComponent<Button>();
    }
}
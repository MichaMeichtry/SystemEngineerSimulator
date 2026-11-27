using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Simple yes/no dialog that builds its own UI at runtime on a screen space canvas,
// so it needs no setup in the scene.
public class ConfirmDialog : MonoBehaviour
{
    private TMP_Text questionLabel;
    private TMP_Text confirmLabel;
    private Action onConfirm;

    public bool IsOpen => gameObject.activeSelf;

    public static ConfirmDialog Create(Canvas canvas)
    {
        // Full screen dark background. It also catches taps so nothing behind it reacts.
        GameObject root = new GameObject("ConfirmDialog", typeof(RectTransform), typeof(Image));
        root.transform.SetParent(canvas.transform, false);
        RectTransform rootRect = (RectTransform)root.transform;
        rootRect.anchorMin = Vector2.zero;
        rootRect.anchorMax = Vector2.one;
        rootRect.offsetMin = Vector2.zero;
        rootRect.offsetMax = Vector2.zero;
        root.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.6f);

        ConfirmDialog dialog = root.AddComponent<ConfirmDialog>();

        GameObject panel = new GameObject("Panel", typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(root.transform, false);
        RectTransform panelRect = (RectTransform)panel.transform;
        panelRect.sizeDelta = new Vector2(860f, 480f);
        panel.GetComponent<Image>().color = new Color(0.15f, 0.15f, 0.18f, 0.97f);

        GameObject textObject = new GameObject("Question", typeof(RectTransform));
        textObject.transform.SetParent(panel.transform, false);
        RectTransform textRect = (RectTransform)textObject.transform;
        textRect.anchoredPosition = new Vector2(0f, 70f);
        textRect.sizeDelta = new Vector2(780f, 260f);
        TextMeshProUGUI question = textObject.AddComponent<TextMeshProUGUI>();
        question.fontSize = 48f;
        question.alignment = TextAlignmentOptions.Center;
        question.color = Color.white;
        dialog.questionLabel = question;

        Button confirm = CreateButton(panel.transform, "Remove", new Vector2(200f, -150f),
            new Color(0.8f, 0.2f, 0.2f, 1f));
        confirm.onClick.AddListener(dialog.Confirm);
        dialog.confirmLabel = confirm.GetComponentInChildren<TMP_Text>();

        Button cancel = CreateButton(panel.transform, "Cancel", new Vector2(-200f, -150f),
            new Color(0.4f, 0.4f, 0.45f, 1f));
        cancel.onClick.AddListener(dialog.Close);

        root.SetActive(false);
        return dialog;
    }

    public void Show(string question, string confirmText, Action confirmAction)
    {
        questionLabel.text = question;
        confirmLabel.text = confirmText;
        onConfirm = confirmAction;
        transform.SetAsLastSibling();
        gameObject.SetActive(true);
    }

    public void Close()
    {
        onConfirm = null;
        gameObject.SetActive(false);
    }

    private void Confirm()
    {
        Action action = onConfirm;
        Close();
        action?.Invoke();
    }

    private static Button CreateButton(Transform parent, string text, Vector2 position, Color color)
    {
        GameObject buttonObject = TMP_DefaultControls.CreateButton(new TMP_DefaultControls.Resources());
        buttonObject.transform.SetParent(parent, false);
        RectTransform rect = (RectTransform)buttonObject.transform;
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(360f, 120f);
        buttonObject.GetComponent<Image>().color = color;

        TMP_Text label = buttonObject.GetComponentInChildren<TMP_Text>();
        label.text = text;
        label.fontSize = 44f;
        label.color = Color.white;

        return buttonObject.GetComponent<Button>();
    }
}

using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Put this on a UI object of the scene that has an Image (a panel or a button).
// When the app starts it gives the object the shared look from UIStyle.
// The Inspector keeps showing the old look until you press Play.
[RequireComponent(typeof(Image))]
public class UIStyled : MonoBehaviour
{
    public enum Role { Overlay, Panel, Button, Accent, Danger }

    [SerializeField] private Role role = Role.Button;

    private void Awake()
    {
        Color color = UIStyle.Button;
        Color textColor = UIStyle.TextMain;

        switch (role)
        {
            case Role.Overlay: color = UIStyle.Overlay; break;
            case Role.Panel: color = UIStyle.Panel; break;
            case Role.Button: color = UIStyle.Button; break;
            case Role.Accent: color = UIStyle.Accent; textColor = UIStyle.TextOnAccent; break;
            case Role.Danger: color = UIStyle.Danger; break;
        }

        UIStyle.ApplyBox(GetComponent<Image>(), color);

        // Only buttons get their label color set. Panels keep their own text colors.
        if (role == Role.Button || role == Role.Accent || role == Role.Danger)
        {
            TMP_Text label = GetComponentInChildren<TMP_Text>();
            if (label != null) label.color = textColor;
        }
    }
}

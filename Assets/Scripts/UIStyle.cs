using UnityEngine;
using UnityEngine.UI;

// One place for the look of the whole app: colors, font sizes and the rounded box sprite.
// Change a value here and every screen follows.
public static class UIStyle
{
    // Colors
    public static readonly Color Background = Rgb(20, 23, 31);        // full screen backgrounds
    public static readonly Color Panel = Rgb(30, 35, 48);             // boxes and dialogs
    public static readonly Color Overlay = Rgb(30, 35, 48, 0.88f);    // boxes over the camera image
    public static readonly Color Button = Rgb(58, 65, 85);            // normal buttons
    public static readonly Color Accent = Rgb(242, 163, 43);          // main action and selection
    public static readonly Color Danger = Rgb(217, 69, 61);           // remove
    public static readonly Color Field = Rgb(42, 48, 66);             // text input background
    public static readonly Color TextMain = Color.white;
    public static readonly Color TextMuted = Rgb(154, 163, 181);
    public static readonly Color TextOnAccent = Rgb(20, 23, 31);      // dark text on the orange

    // Font sizes (canvas units)
    public const float Title = 96f;
    public const float Heading = 56f;
    public const float Body = 44f;
    public const float Small = 34f;

    // Corner radius of every box (canvas units)
    public const float CornerRadius = 24f;

    private static Sprite rounded;

    // A white rounded square, made once in code. It is "9-sliced": the corners stay
    // round at any box size and only the middle stretches.
    public static Sprite Rounded
    {
        get
        {
            if (rounded == null) rounded = CreateRoundedSprite();
            return rounded;
        }
    }

    // Gives an Image the rounded look and a color.
    public static void ApplyBox(Image image, Color color)
    {
        image.sprite = Rounded;
        image.type = Image.Type.Sliced;
        image.color = color;
    }

    private static Color Rgb(int r, int g, int b, float a = 1f)
    {
        return new Color(r / 255f, g / 255f, b / 255f, a);
    }

    private static Sprite CreateRoundedSprite()
    {
        const int size = 64;

        Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        texture.filterMode = FilterMode.Bilinear;
        texture.wrapMode = TextureWrapMode.Clamp;

        Color[] pixels = new Color[size * size];

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                // Distance from this pixel to the nearest point of the inner square.
                // Inside the straight parts it is 0 (solid), in a corner it grows.
                float px = x + 0.5f;
                float py = y + 0.5f;
                float dx = px - Mathf.Clamp(px, CornerRadius, size - CornerRadius);
                float dy = py - Mathf.Clamp(py, CornerRadius, size - CornerRadius);
                float distance = Mathf.Sqrt(dx * dx + dy * dy);

                float alpha = Mathf.Clamp01(CornerRadius - distance + 0.5f);   // soft 1 pixel edge
                pixels[y * size + x] = new Color(1f, 1f, 1f, alpha);
            }
        }

        texture.SetPixels(pixels);
        texture.Apply();

        Vector4 border = new Vector4(CornerRadius, CornerRadius, CornerRadius, CornerRadius);
        return Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), 100f, 0,
            SpriteMeshType.FullRect, border);
    }
}

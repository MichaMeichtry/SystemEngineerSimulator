using UnityEngine;

// A soft dark spot on the floor under an object, so it looks anchored instead of floating.
// It is only a flat picture (no real shadow), which is cheap on a phone.
public static class ContactShadow
{
    private const int TextureSize = 64;
    private const float MaxAlpha = 0.45f;

    private static Sprite sprite;

    // Adds a flat shadow as a child of "parent". "size" is width and depth in meters.
    public static void Create(Transform parent, Vector2 size)
    {
        GameObject shadow = new GameObject("ContactShadow");
        shadow.transform.SetParent(parent, false);
        shadow.transform.localPosition = new Vector3(0f, 0.003f, 0f);    // just above the floor
        shadow.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);  // lie flat, facing up
        shadow.transform.localScale = new Vector3(size.x, size.y, 1f);

        SpriteRenderer spriteRenderer = shadow.AddComponent<SpriteRenderer>();
        spriteRenderer.sprite = GetSprite();
    }

    // The picture is made once in code, so the project needs no image file.
    private static Sprite GetSprite()
    {
        if (sprite != null) return sprite;

        Texture2D texture = new Texture2D(TextureSize, TextureSize, TextureFormat.RGBA32, false);
        texture.wrapMode = TextureWrapMode.Clamp;
        texture.filterMode = FilterMode.Bilinear;

        for (int y = 0; y < TextureSize; y++)
        {
            for (int x = 0; x < TextureSize; x++)
            {
                // -1 to +1 from the middle of the picture
                float nx = (x + 0.5f) / TextureSize * 2f - 1f;
                float ny = (y + 0.5f) / TextureSize * 2f - 1f;

                // Rounded-square distance: the shadow fades out softly towards all edges.
                float distance = Mathf.Pow(Mathf.Pow(Mathf.Abs(nx), 4f) + Mathf.Pow(Mathf.Abs(ny), 4f), 0.25f);
                float fade = 1f - Mathf.SmoothStep(0.3f, 1f, distance);

                texture.SetPixel(x, y, new Color(0f, 0f, 0f, fade * MaxAlpha));
            }
        }

        texture.Apply();

        // pixelsPerUnit = TextureSize makes the picture exactly 1 x 1 meter, so the scale above is the size in meters.
        sprite = Sprite.Create(texture, new Rect(0, 0, TextureSize, TextureSize), new Vector2(0.5f, 0.5f), TextureSize);
        return sprite;
    }
}

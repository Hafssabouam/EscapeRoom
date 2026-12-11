using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Kaywerri swaret li jm3 la3eb, te7t l wa9t
[RequireComponent(typeof(Inventory))]
public class InventoryHUD : MonoBehaviour
{
    private const float SlotWidth = 130f;
    private const float SlotHeight = 150f;

    private static readonly Color Gold = new Color(0.9f, 0.7f, 0.32f);
    private static readonly Color Cream = new Color(0.97f, 0.91f, 0.76f);
    private static readonly Color Dark = new Color(0.09f, 0.055f, 0.03f, 0.85f);

    private readonly HashSet<string> shown = new HashSet<string>();

    private Inventory inventory;
    private Transform root;
    private Sprite keyIcon;

    private void Awake()
    {
        inventory = GetComponent<Inventory>();
        keyIcon = CreateKeyIcon();
        Build();
    }

    private void OnEnable()
    {
        inventory.ItemAdded += Add;
    }

    private void OnDisable()
    {
        inventory.ItemAdded -= Add;
    }

    private void Add(string itemId)
    {
        if (!shown.Add(itemId)) return;

        string label = itemId;
        Color tint = Gold;

        if (itemId == "SmallKey")
        {
            label = "Small key";
            tint = new Color(0.86f, 0.88f, 0.92f);
        }
        else if (itemId == "ExitKey")
        {
            label = "Exit key";
            tint = new Color(1f, 0.76f, 0.25f);
        }

        // Kol sarout jdid kayji 7da li qblou
        int index = shown.Count - 1;

        GameObject slot = new GameObject(itemId, typeof(RectTransform), typeof(Image));
        slot.transform.SetParent(root, false);

        Image background = slot.GetComponent<Image>();
        background.color = Dark;
        background.raycastTarget = false;

        Outline outline = slot.AddComponent<Outline>();
        outline.effectColor = Gold;
        outline.effectDistance = new Vector2(3f, 3f);

        RectTransform rect = slot.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = Vector2.one;
        rect.sizeDelta = new Vector2(SlotWidth, SlotHeight);
        rect.anchoredPosition = new Vector2(
            -50f - SlotWidth * 0.5f - index * (SlotWidth + 18f),
            -310f - SlotHeight * 0.5f);

        GameObject picture = new GameObject("Icon", typeof(RectTransform), typeof(Image));
        picture.transform.SetParent(slot.transform, false);

        Image icon = picture.GetComponent<Image>();
        icon.sprite = keyIcon;
        icon.color = tint;
        icon.raycastTarget = false;

        RectTransform iconRect = picture.GetComponent<RectTransform>();
        iconRect.anchoredPosition = new Vector2(0f, 18f);
        iconRect.sizeDelta = new Vector2(100f, 100f);

        GameObject textObject = new GameObject("Label", typeof(RectTransform));
        textObject.transform.SetParent(slot.transform, false);

        TextMeshProUGUI text = textObject.AddComponent<TextMeshProUGUI>();
        text.text = label;
        text.fontSize = 24f;
        text.fontStyle = FontStyles.Italic | FontStyles.Bold;
        text.color = Cream;
        text.alignment = TextAlignmentOptions.Center;
        text.raycastTarget = false;
        text.rectTransform.anchoredPosition = new Vector2(0f, -52f);
        text.rectTransform.sizeDelta = new Vector2(SlotWidth, 34f);

        StartCoroutine(PopIn(rect));
    }

    private IEnumerator PopIn(RectTransform rect)
    {
        for (float t = 0f; t < 0.5f; t += Time.unscaledDeltaTime)
        {
            float progress = t / 0.5f;
            float size = progress + Mathf.Sin(progress * Mathf.PI) * 0.35f;
            rect.localScale = new Vector3(size, size, 1f);
            yield return null;
        }

        rect.localScale = Vector3.one;
    }

    private void Build()
    {
        GameObject holder = new GameObject("InventorySlots");

        Canvas canvas = holder.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 45;

        CanvasScaler scaler = holder.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        root = holder.transform;
    }

    // Tswira dyal sarout mrsouma b code
    private Sprite CreateKeyIcon()
    {
        const int size = 128;

        Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        texture.wrapMode = TextureWrapMode.Clamp;

        // Kandorou sarout b 45 daraja
        float angle = 45f * Mathf.Deg2Rad;
        float cos = Mathf.Cos(angle);
        float sin = Mathf.Sin(angle);

        for (int x = 0; x < size; x++)
        {
            for (int y = 0; y < size; y++)
            {
                float px = x - 63.5f;
                float py = y - 63.5f;
                float u = px * cos + py * sin;
                float v = -px * sin + py * cos;

                float ring = Mathf.Sqrt((u + 34f) * (u + 34f) + v * v);

                bool inside =
                    (ring <= 27f && ring >= 13f) ||
                    (u > -10f && u < 56f && Mathf.Abs(v) <= 6f) ||
                    (u > 30f && u < 40f && v < 0f && v > -24f) ||
                    (u > 46f && u < 56f && v < 0f && v > -19f);

                texture.SetPixel(x, y, inside ? Color.white : Color.clear);
            }
        }

        texture.Apply();

        return Sprite.Create(texture, new Rect(0f, 0f, size, size),
            new Vector2(0.5f, 0.5f));
    }
}
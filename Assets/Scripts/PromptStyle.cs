using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PromptStyle : MonoBehaviour
{
    private static readonly Color Gold = new Color(0.90f, 0.70f, 0.32f);
    private static readonly Color Cream = new Color(0.97f, 0.91f, 0.76f);
    private static readonly Color Dark = new Color(0.09f, 0.055f, 0.03f, 0.90f);

    private TMP_Text source;
    private GameObject root;
    private CanvasGroup group;
    private RectTransform panel;
    private RectTransform badge;
    private TextMeshProUGUI label;
    private string lastText;
    private readonly System.Collections.Generic.List<GameObject> panels =
        new System.Collections.Generic.List<GameObject>();

    // Panels li fache kikono m7lolin, l ktaba khasha tkhteffa
    private static readonly string[] PanelNames =
    {
        "BookPuzzlePanel", "PoemPagePanel", "SecretCodePanel",
        "ChestCodePanel", "GameOverPanel"
    };

    private void Awake()
    {
        source = GetComponentInChildren<TMP_Text>(true);

        if (source == null)
        {
            Debug.LogError("PromptStyle: TextMeshPro text not found!", this);
            enabled = false;
            return;
        }

        // Kanqellbo 3la panels mra wa7da, machi f kol image
        if (transform.parent != null)
        {
            foreach (string panelName in PanelNames)
            {
                Transform found = transform.parent.Find(panelName);

                if (found != null)
                    panels.Add(found.gameObject);
            }
        }

        Build();
    }

    private void OnEnable()
    {
        lastText = null;
    }

    private void OnDisable()
    {
        if (group != null)
            group.alpha = 0f;
    }

    private void OnDestroy()
    {
        if (root != null)
            Destroy(root);
    }

    private void LateUpdate()
    {
        // Nkhbbiw l ktaba l 3adiya
        source.canvasRenderer.SetAlpha(0f);

        if (source.text != lastText)
        {
            lastText = source.text;
            Refresh(lastText);
        }

        if (IsPanelOpen())
        {
            group.alpha = 0f;
            return;
        }

        bool visible = !string.IsNullOrWhiteSpace(lastText);

        group.alpha = Mathf.MoveTowards(
            group.alpha, visible ? 1f : 0f, Time.unscaledDeltaTime * 6f);

        float pulse = 1f + Mathf.Sin(Time.unscaledTime * 4f) * 0.06f;
        badge.localScale = new Vector3(pulse, pulse, 1f);
    }

    private bool IsPanelOpen()
    {
        foreach (GameObject item in panels)
        {
            if (item != null && item.activeInHierarchy)
                return true;
        }

        return false;
    }

    private void Refresh(string value)
    {
        if (string.IsNullOrWhiteSpace(value)) return;

        string message = value.Trim();
        bool hasKey = false;

        if (message == "E")
        {
            hasKey = true;
            message = "";
        }
        else if (TryRemoveStart(ref message, "Press E to ") ||
                 TryRemoveStart(ref message, "Appuyez sur E pour "))
        {
            hasKey = true;

            if (message.Length > 0)
                message = char.ToUpper(message[0]) + message.Substring(1);
        }

        label.text = message;

        float textWidth = message.Length > 0
            ? label.GetPreferredValues(message).x
            : 0f;

        float badgeWidth = hasKey ? 58f : 0f;
        float gap = hasKey && textWidth > 0f ? 22f : 0f;
        float content = badgeWidth + gap + textWidth;
        float width = content + 64f;

        panel.sizeDelta = new Vector2(width, 88f);

        badge.gameObject.SetActive(hasKey);
        badge.anchoredPosition = new Vector2(-content / 2f + badgeWidth / 2f, 0f);

        label.rectTransform.sizeDelta = new Vector2(textWidth + 10f, 70f);
        label.rectTransform.anchoredPosition =
            new Vector2(content / 2f - textWidth / 2f, 0f);
    }

    private bool TryRemoveStart(ref string message, string start)
    {
        if (!message.StartsWith(start, System.StringComparison.OrdinalIgnoreCase))
            return false;

        message = message.Substring(start.Length);
        return true;
    }

    private void Build()
    {
        root = new GameObject("StyledPrompt");

        Canvas canvas = root.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 50;

        CanvasScaler scaler = root.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        group = root.AddComponent<CanvasGroup>();
        group.alpha = 0f;
        group.blocksRaycasts = false;

        panel = CreateBox("Panel", root.transform, Dark);
        panel.anchorMin = panel.anchorMax = new Vector2(0.5f, 0f);
        panel.anchoredPosition = new Vector2(0f, 120f);
        AddBorder(panel.gameObject, Gold, 3f);

        badge = CreateBox("Key", panel, Gold);
        badge.sizeDelta = new Vector2(58f, 58f);
        AddBorder(badge.gameObject, Cream, 2f);

        TextMeshProUGUI key = CreateText("E", badge, 38f, Dark);
        key.text = "E";
        key.fontStyle = FontStyles.Bold;
        key.rectTransform.sizeDelta = new Vector2(58f, 58f);

        label = CreateText("Label", panel, 36f, Cream);
        label.fontStyle = FontStyles.Italic;
    }

    private RectTransform CreateBox(string boxName, Transform parent, Color color)
    {
        GameObject box = new GameObject(boxName, typeof(RectTransform), typeof(Image));
        box.transform.SetParent(parent, false);

        Image image = box.GetComponent<Image>();
        image.color = color;
        image.raycastTarget = false;

        return box.GetComponent<RectTransform>();
    }

    private void AddBorder(GameObject target, Color color, float size)
    {
        Outline outline = target.AddComponent<Outline>();
        outline.effectColor = color;
        outline.effectDistance = new Vector2(size, size);
    }

    private TextMeshProUGUI CreateText(string textName, Transform parent, float size, Color color)
    {
        GameObject textObject = new GameObject(textName, typeof(RectTransform));
        textObject.transform.SetParent(parent, false);

        TextMeshProUGUI text = textObject.AddComponent<TextMeshProUGUI>();
        text.fontSize = size;
        text.color = color;
        text.alignment = TextAlignmentOptions.Center;
        text.textWrappingMode = TextWrappingModes.NoWrap;
        text.raycastTarget = false;

        return text;
    }
}

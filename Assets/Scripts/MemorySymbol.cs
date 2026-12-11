using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MemorySymbol : MonoBehaviour, IInteractable
{
    private int symbolIndex;
    private string symbolName;

    private MemoryPuzzleManager puzzleManager;

    private SpriteRenderer spriteRenderer;
    private Collider symbolCollider;

    private float solvedTime;

    // Message wa7ed l ga3 les symboles
    private static GameObject feedbackObject;

    public int SymbolIndex => symbolIndex;

    public string Prompt
    {
        get { return GameProgress.MemorySolved ? "" : "Press E to select " + symbolName; }
    }

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        symbolCollider = GetComponent<Collider>();
    }

    private void Update()
    {
        if (!GameProgress.MemorySolved) return;

        // E ma tb9ach tban
        if (symbolCollider != null)
            symbolCollider.enabled = false;

        // رموز kayb9aw taniya, mn be3d kaykhtafiw b chwiya
        solvedTime += Time.deltaTime;

        if (spriteRenderer != null)
        {
            Color color = spriteRenderer.color;
            color.a = 1f - Mathf.Clamp01(solvedTime - 1f);
            spriteRenderer.color = color;
        }

        if (solvedTime >= 2f)
            gameObject.SetActive(false);
    }

    public void Setup(int index, MemoryPuzzleManager manager)
    {
        symbolIndex = index;
        puzzleManager = manager;

        string[] names =
        {
            "Book", "Candle", "Hourglass", "Moon",
            "Skull", "Swords", "Key", "Crown"
        };

        symbolName = names[index];

        puzzleManager.RegisterSymbol(this);
    }

    public void Interact(Interactor who)
    {
        if (GameProgress.MemorySolved) return;

        if (puzzleManager != null)
            puzzleManager.SelectSymbol(this);
    }

    public void SetCorrect()
    {
        spriteRenderer.color = new Color(1f, 0.75f, 0.1f);
        symbolCollider.enabled = false;
    }

    public void SetWrong()
    {
        spriteRenderer.color = Color.red;
    }

    public void ResetVisual()
    {
        spriteRenderer.color = Color.white;
        symbolCollider.enabled = true;
    }

    public void ShowFeedback(string message)
    {
        if (feedbackObject != null)
            Destroy(feedbackObject);

        // Canvas f l'écran
        feedbackObject = new GameObject("CinematicFeedback");

        Canvas canvas = feedbackObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;

        CanvasScaler scaler = feedbackObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 1f;

        // Panel f limen, ta7t sa3a
        GameObject panel = new GameObject("Panel", typeof(RectTransform));
        panel.transform.SetParent(feedbackObject.transform, false);

        RectTransform panelRect = panel.GetComponent<RectTransform>();
        panelRect.anchorMin = Vector2.one;
        panelRect.anchorMax = Vector2.one;
        panelRect.pivot = Vector2.one;
        panelRect.sizeDelta = new Vector2(460f, 130f);
        panelRect.anchoredPosition = new Vector2(-30f, -380f);

        Image background = panel.AddComponent<Image>();
        background.color = new Color(0.09f, 0.065f, 0.035f, 0.9f);
        background.raycastTarget = false;

        Outline outline = panel.AddComponent<Outline>();
        outline.effectColor = new Color(0.83f, 0.65f, 0.28f, 1f);
        outline.effectDistance = new Vector2(3f, 3f);

        GameObject textObject = new GameObject("FeedbackText", typeof(RectTransform));
        textObject.transform.SetParent(panel.transform, false);

        RectTransform textRect = textObject.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = new Vector2(15f, 10f);
        textRect.offsetMax = new Vector2(-15f, -10f);

        TextMeshProUGUI text = textObject.AddComponent<TextMeshProUGUI>();

        if (message.Contains("Correct symbol"))
        {
            text.text =
                "<color=#E6BD66><b>WRONG ORDER</b></color>\n" +
                "<color=#F0E5CC>The memory must be followed in order.</color>";
        }
        else
        {
            text.text =
                "<color=#E6BD66><b>MEMORY REJECTED</b></color>\n" +
                "<color=#F0E5CC>This symbol does not belong.</color>";
        }

        text.fontSize = 28f;
        text.alignment = TextAlignmentOptions.Center;
        text.textWrappingMode = TextWrappingModes.Normal;
        text.raycastTarget = false;

        feedbackObject.AddComponent<FeedbackFade>();
    }
}

public class FeedbackFade : MonoBehaviour
{
    private IEnumerator Start()
    {
        CanvasGroup group = gameObject.AddComponent<CanvasGroup>();

        // Fade in
        for (float t = 0f; t < 0.25f; t += Time.unscaledDeltaTime)
        {
            group.alpha = t / 0.25f;
            yield return null;
        }

        group.alpha = 1f;

        // Ch7al kayb9a bayn
        yield return new WaitForSecondsRealtime(2f);

        // Fade out
        for (float t = 0f; t < 0.5f; t += Time.unscaledDeltaTime)
        {
            group.alpha = 1f - t / 0.5f;
            yield return null;
        }

        Destroy(gameObject);
    }
}
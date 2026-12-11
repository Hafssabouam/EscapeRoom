using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

public class VictoryScreen : MonoBehaviour
{
    private CanvasGroup group;
    private float shownAt;
    private RectTransform hourglass;

    private static VictoryScreen current;

    public static void Show()
    {
        // L ecran kayban mra wa7da
        if (current != null) return;

        current = new GameObject("VictoryScreen").AddComponent<VictoryScreen>();
    }

    private void Start()
    {
        GameTimer timer = FindAnyObjectByType<GameTimer>();
        if (timer != null) timer.enabled = false;

        MouseLook mouseLook = FindAnyObjectByType<MouseLook>();
        if (mouseLook != null) mouseLook.SetUIOpen(true);

        FPSInput movement = FindAnyObjectByType<FPSInput>();
        if (movement != null) movement.enabled = false;

        Interactor interactor = FindAnyObjectByType<Interactor>();
        if (interactor != null) interactor.enabled = false;

        Time.timeScale = 0f;
        shownAt = Time.unscaledTime;

        Canvas canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 200;

        group = gameObject.AddComponent<CanvasGroup>();
        group.alpha = 0f;

        GameObject background = new GameObject("Background", typeof(RectTransform), typeof(Image));
        background.transform.SetParent(transform, false);
        Stretch(background.GetComponent<RectTransform>());
        background.GetComponent<Image>().color = new Color(0.03f, 0.015f, 0.008f, 1f);

        float elapsed = timer != null ? timer.ElapsedTime : 0f;

        Texture2D picture = Resources.Load<Texture2D>("VictoryImage");

        if (picture == null)
        {
            Debug.LogError("VictoryImage not found in Assets/Resources!");
            CreateTimeText(transform, elapsed);
            return;
        }

        GameObject image = new GameObject("Picture",
            typeof(RectTransform), typeof(RawImage), typeof(AspectRatioFitter));
        image.transform.SetParent(transform, false);
        Stretch(image.GetComponent<RectTransform>());
        image.GetComponent<RawImage>().texture = picture;

        AspectRatioFitter fitter = image.GetComponent<AspectRatioFitter>();
        fitter.aspectRatio = 16f / 9f;
        fitter.aspectMode = AspectRatioFitter.AspectMode.FitInParent;

        CreateTimeText(image.transform, elapsed);
    }

    // L wa9t kayban west l bab li kaydwi, m3a sa3a ramlia
    private void CreateTimeText(Transform parent, float elapsed)
    {
        Color ink = new Color(0.27f, 0.13f, 0.04f);
        int total = Mathf.RoundToInt(elapsed);

        CreateHourglass(parent);

        CreateText(parent, "YOUR ESCAPE TIME", ink, FontStyles.Italic | FontStyles.Bold,
            new Vector2(0.37f, 0.39f), new Vector2(0.63f, 0.45f));

        CreateText(parent, $"{total / 60:00}:{total % 60:00}", ink, FontStyles.Bold,
            new Vector2(0.37f, 0.26f), new Vector2(0.63f, 0.39f));
    }

    private void CreateHourglass(Transform parent)
    {
        GameObject source = GameObject.Find("HourglassImage");
        Image original = source != null ? source.GetComponent<Image>() : null;

        if (original == null || original.sprite == null) return;

        GameObject icon = new GameObject("Hourglass", typeof(RectTransform), typeof(Image));
        icon.transform.SetParent(parent, false);

        Image image = icon.GetComponent<Image>();
        image.sprite = original.sprite;
        image.preserveAspect = true;
        image.raycastTarget = false;

        hourglass = icon.GetComponent<RectTransform>();
        hourglass.anchorMin = new Vector2(0.44f, 0.46f);
        hourglass.anchorMax = new Vector2(0.56f, 0.64f);
        hourglass.offsetMin = hourglass.offsetMax = Vector2.zero;
    }

    private void CreateText(Transform parent, string value, Color color,
        FontStyles style, Vector2 min, Vector2 max)
    {
        GameObject textObject = new GameObject("TimeText", typeof(RectTransform));
        textObject.transform.SetParent(parent, false);

        TextMeshProUGUI text = textObject.AddComponent<TextMeshProUGUI>();
        text.text = value;
        text.color = color;
        text.fontStyle = style;
        text.alignment = TextAlignmentOptions.Center;
        text.enableAutoSizing = true;
        text.fontSizeMin = 6f;
        text.fontSizeMax = 200f;
        text.raycastTarget = false;

        RectTransform rect = text.rectTransform;
        rect.anchorMin = min;
        rect.anchorMax = max;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
    }

    // Sa3a ramlia kat9leb kol 3 secondes
    private void TurnHourglass()
    {
        if (hourglass == null) return;

        float time = Time.unscaledTime - shownAt;
        float turns = Mathf.Floor(time / 3f);
        float progress = Mathf.Clamp01((time % 3f - 2.2f) / 0.8f);

        hourglass.localRotation = Quaternion.Euler(0f, 0f,
            (turns + Mathf.SmoothStep(0f, 1f, progress)) * 180f);
    }

    private void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
    }

    private void Update()
    {
        TurnHourglass();

        if (group != null)
            group.alpha = Mathf.Clamp01((Time.unscaledTime - shownAt) / 1.5f);

        if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}
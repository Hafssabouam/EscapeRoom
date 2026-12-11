using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class TimeDanger : MonoBehaviour
{
    private const float WarningTime = 20f;   // mn ina seconde kaybda lkhatar

    private static readonly Color DangerColor = new Color(1f, 0.08f, 0.03f);

    private GameTimer timer;
    private TMP_Text timerText;
    private Color textColor;

    private readonly List<Light> lights = new List<Light>();
    private readonly List<Color> originalColors = new List<Color>();
    private Color originalAmbient;

    private CanvasGroup redEdges;
    private float pulseTime;

    public void Init(GameTimer gameTimer, TMP_Text text)
    {
        timer = gameTimer;
        timerText = text;

        if (timerText != null)
            textColor = timerText.color;

        foreach (GameObject root in SceneManager.GetActiveScene().GetRootGameObjects())
        {
            foreach (Light found in root.GetComponentsInChildren<Light>(true))
            {
                lights.Add(found);
                originalColors.Add(found.color);
            }
        }

        originalAmbient = RenderSettings.ambientLight;

        CreateRedEdges();
    }

    private void Update()
    {
        if (timer == null) return;

        float remaining = timer.RemainingTime;

        // Mli ysali l wa9t wla tban Game Over, 7mer kaymchi
        if (remaining <= 0f || Time.timeScale == 0f)
        {
            RestoreColors();
            return;
        }

        if (remaining > WarningTime) return;

        // 0 = bdaya dyal lkhatar, 1 = salat l wa9t
        float danger = 1f - Mathf.Clamp01(remaining / WarningTime);

        // Mli l wa9t kay9rab, nabd kaywlli asra3
        pulseTime += Time.unscaledDeltaTime * Mathf.Lerp(3f, 9f, danger);
        float pulse = (Mathf.Sin(pulseTime) + 1f) * 0.5f;

        float amount = Mathf.Clamp01(0.35f + danger * 0.65f - (1f - pulse) * 0.25f);

        for (int i = 0; i < lights.Count; i++)
        {
            if (lights[i] != null)
                lights[i].color = Color.Lerp(originalColors[i], DangerColor, amount);
        }

        RenderSettings.ambientLight =
            Color.Lerp(originalAmbient, DangerColor * 0.35f, amount);

        redEdges.alpha = Mathf.Clamp01(0.25f + danger * 0.5f + pulse * 0.25f);

        if (timerText != null)
            timerText.color = Color.Lerp(textColor, DangerColor, pulse);
    }

    private void RestoreColors()
    {
        if (redEdges.alpha == 0f) return;

        for (int i = 0; i < lights.Count; i++)
        {
            if (lights[i] != null)
                lights[i].color = originalColors[i];
        }

        RenderSettings.ambientLight = originalAmbient;
        redEdges.alpha = 0f;

        if (timerText != null)
            timerText.color = textColor;
    }

    private void CreateRedEdges()
    {
        GameObject overlay = new GameObject("DangerOverlay");

        Canvas canvas = overlay.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 40;

        redEdges = overlay.AddComponent<CanvasGroup>();
        redEdges.alpha = 0f;
        redEdges.blocksRaycasts = false;

        const int size = 128;
        Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        texture.wrapMode = TextureWrapMode.Clamp;

        for (int x = 0; x < size; x++)
        {
            for (int y = 0; y < size; y++)
            {
                float dx = x / (size - 1f) * 2f - 1f;
                float dy = y / (size - 1f) * 2f - 1f;
                float distance = Mathf.Sqrt(dx * dx + dy * dy);
                float alpha = Mathf.SmoothStep(0f, 1f, (distance - 0.45f) / 0.8f);

                texture.SetPixel(x, y, new Color(0.7f, 0.02f, 0f, alpha * 0.9f));
            }
        }

        texture.Apply();

        GameObject picture = new GameObject("Edges", typeof(RectTransform), typeof(RawImage));
        picture.transform.SetParent(overlay.transform, false);

        RectTransform rect = picture.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;

        RawImage image = picture.GetComponent<RawImage>();
        image.texture = texture;
        image.raycastTarget = false;
    }
}
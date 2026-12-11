using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FeedbackPopup : MonoBehaviour
{
    [SerializeField] private TMP_Text messageText;
    [SerializeField] private Image background;
    [SerializeField] private CanvasGroup group;

    [SerializeField] private float displaySeconds = 1.8f;
    [SerializeField] private float fadeSeconds = 0.25f;

    [SerializeField] private Color successColor = new Color(0.18f, 0.49f, 0.20f, 0.92f);
    [SerializeField] private Color errorColor = new Color(0.55f, 0.10f, 0.10f, 0.92f);

    private Coroutine running;

    private void Awake()
    {
        group.alpha = 0f;
        group.blocksRaycasts = false;
        group.interactable = false;
    }

    public void ShowSuccess(string message)
    {
        Show(message, successColor);
    }

    public void ShowError(string message)
    {
        Show(message, errorColor);
    }

    private void Show(string message, Color color)
    {
        messageText.text = message;
        background.color = color;

        if (running != null)
            StopCoroutine(running);

        running = StartCoroutine(ShowRoutine());
    }

    private IEnumerator ShowRoutine()
    {
        yield return Fade(0f, 1f);
        yield return new WaitForSecondsRealtime(displaySeconds);
        yield return Fade(1f, 0f);

        running = null;
    }

    private IEnumerator Fade(float from, float to)
    {
        float time = 0f;

        while (time < fadeSeconds)
        {
            time += Time.unscaledDeltaTime;
            group.alpha = Mathf.Lerp(from, to, time / fadeSeconds);
            yield return null;
        }

        group.alpha = to;
    }
}
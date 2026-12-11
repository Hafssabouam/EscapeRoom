using UnityEngine;

public class HourglassFlip : MonoBehaviour
{
    [SerializeField] private float waitTime = 3f;     // ch7al katbqa wa9fa
    [SerializeField] private float flipTime = 0.8f;   // ch7al kaddom dora

    private RectTransform rect;
    private Quaternion startRotation;
    private float timer;
    private float angle;

    private void Awake()
    {
        rect = GetComponent<RectTransform>();

        // Nrddo l markaz f lwest bach tdor f blassetha
        Vector2 move = new Vector2(0.5f, 0.5f) - rect.pivot;
        Vector2 size = Vector2.Scale(rect.rect.size, rect.localScale);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition += Vector2.Scale(move, size);

        startRotation = rect.localRotation;
    }

    private void Update()
    {
        timer += Time.deltaTime;

        if (timer < waitTime) return;

        float progress = Mathf.Clamp01((timer - waitTime) / flipTime);
        float turn = Mathf.SmoothStep(0f, 180f, progress);

        rect.localRotation = startRotation * Quaternion.Euler(0f, 0f, angle + turn);

        if (progress >= 1f)
        {
            angle = (angle + 180f) % 360f;
            timer = 0f;
        }
    }
}

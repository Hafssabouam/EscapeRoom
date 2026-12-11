using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;

public class FallingBookReader : MonoBehaviour, IInteractable
{
    [SerializeField] private GameObject poemPagePanel;
    [SerializeField] private RoomDarknessManager roomDarknessManager;

    private bool isFinished = false;
    private bool voicePlayed = false;

    private GameObject glow;
    private CanvasGroup glowGroup;
    private GameObject closeHint;

    public string Prompt
    {
        get { return isFinished ? "" : "Press E to read the book"; }
    }

    public void Interact(Interactor who)
    {
        if (isFinished)
            return;

        if (poemPagePanel == null)
        {
            Debug.LogError("Poem Page Panel is not assigned!");
            return;
        }

        poemPagePanel.SetActive(true);

        if (!voicePlayed)
        {
            voicePlayed = true;
            GameAudio.PlayVoice("V05_Poem");
        }

        if (glow == null)
            CreateGlow();
    }

    private void Update()
    {
        if (poemPagePanel == null || !poemPagePanel.activeSelf)
            return;

        if (glowGroup != null)
            glowGroup.alpha = 0.65f + Mathf.Sin(Time.unscaledTime * 2.5f) * 0.3f;

        // Ma ymkench ysed l poeme 7ta ysali sawt
        bool canClose = !GameAudio.IsVoicePlaying;

        if (closeHint != null)
            closeHint.SetActive(canClose);

        if (canClose && Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            poemPagePanel.SetActive(false);

            isFinished = true;

            if (glow != null)
                Destroy(glow);

            if (roomDarknessManager != null)
            {
                roomDarknessManager.TurnOffRoom();
            }
            else
            {
                Debug.LogError("Room Darkness Manager is not assigned!");
            }
        }
    }

    private void CreateGlow()
    {
        glow = new GameObject("PoemGlow");

        Canvas canvas = glow.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 90;

        CanvasScaler scaler = glow.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        glowGroup = glow.AddComponent<CanvasGroup>();
        glowGroup.blocksRaycasts = false;

        // Daw dhbi 7da l7wachi, wst khawi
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
                float alpha = Mathf.SmoothStep(0f, 1f, (distance - 0.55f) / 0.7f);

                texture.SetPixel(x, y, new Color(1f, 0.72f, 0.25f, alpha * 0.85f));
            }
        }

        texture.Apply();

        GameObject picture = new GameObject("Glow", typeof(RectTransform), typeof(RawImage));
        picture.transform.SetParent(glow.transform, false);

        RectTransform rect = picture.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;

        RawImage image = picture.GetComponent<RawImage>();
        image.texture = texture;
        image.raycastTarget = false;

        CreateCloseHint();
    }

    // Ktaba "Press Esc to close" katban gha mli ysali sawt
    private void CreateCloseHint()
    {
        closeHint = new GameObject("CloseHint", typeof(RectTransform));
        closeHint.transform.SetParent(glow.transform, false);

        TextMeshProUGUI text = closeHint.AddComponent<TextMeshProUGUI>();
        text.text = "Press Esc to close";
        text.fontSize = 34f;
        text.fontStyle = FontStyles.Italic | FontStyles.Bold;
        text.color = new Color(1f, 0.92f, 0.72f);
        text.alignment = TextAlignmentOptions.Center;
        text.raycastTarget = false;

        RectTransform rect = text.rectTransform;
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0f);
        rect.anchoredPosition = new Vector2(0f, 50f);
        rect.sizeDelta = new Vector2(600f, 60f);

        closeHint.SetActive(false);
    }
}
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class WallsClosing : MonoBehaviour
{
    private const float CloseTime = 3f;     // ch7al kayakhdo l 7yout bach ytsedo
    private const float SlamTime = 0.7f;    // rjja mli kaytla9aw

    private static readonly string[] PanelNames =
    {
        "BookPuzzlePanel", "PoemPagePanel", "SecretCodePanel", "ChestCodePanel"
    };

    private GameOverManager gameOverManager;
    private RectTransform holder;
    private RectTransform leftWall;
    private RectTransform rightWall;

    public static void Play(GameOverManager manager, TMP_Text timerText)
    {
        WallsClosing walls = new GameObject("WallsClosing").AddComponent<WallsClosing>();
        walls.gameOverManager = manager;
        walls.StopPlayer(timerText);
        walls.Build();
        walls.StartCoroutine(walls.CloseRoutine());
    }

    private void StopPlayer(TMP_Text timerText)
    {
        FPSInput fpsInput = FindAnyObjectByType<FPSInput>();
        if (fpsInput != null) fpsInput.enabled = false;

        MouseLook mouseLook = FindAnyObjectByType<MouseLook>();
        if (mouseLook != null) mouseLook.enabled = false;

        Interactor interactor = FindAnyObjectByType<Interactor>();
        if (interactor != null) interactor.enabled = false;

        PromptStyle prompt = FindAnyObjectByType<PromptStyle>();
        if (prompt != null) prompt.gameObject.SetActive(false);

        // Nseddo ay panel li kan m7loul
        if (timerText != null && timerText.canvas != null)
        {
            foreach (string panelName in PanelNames)
            {
                Transform panel = timerText.canvas.transform.Find(panelName);
                if (panel != null) panel.gameObject.SetActive(false);
            }
        }

        GameObject poemGlow = GameObject.Find("PoemGlow");
        if (poemGlow != null) Destroy(poemGlow);
    }

    private IEnumerator CloseRoutine()
    {
        PlaySound("S02_Walls");

        Camera cam = Camera.main;
        Vector3 cameraStart = cam != null ? cam.transform.localPosition : Vector3.zero;

        float time = 0f;

        while (time < CloseTime)
        {
            time += Time.unscaledDeltaTime;
            float progress = Mathf.Clamp01(time / CloseTime);

            // Kaybdaw b chwiya w ytsr3o f lekher
            SetWalls(progress * progress);
            Shake(cam, cameraStart, Mathf.Lerp(2f, 10f, progress));

            yield return null;
        }

        SetWalls(1f);
        time = 0f;

        while (time < SlamTime)
        {
            time += Time.unscaledDeltaTime;
            Shake(cam, cameraStart, Mathf.Lerp(35f, 0f, time / SlamTime));

            yield return null;
        }

        Shake(cam, cameraStart, 0f);

        if (gameOverManager != null)
            gameOverManager.ShowGameOver();

        GameAudio.PlayVoice("V11_TimeUp");
    }

    // 0 = l 7yout m7lolin, 1 = msdodin
    private void SetWalls(float amount)
    {
        float edge = amount * 0.5f;

        leftWall.anchorMin = new Vector2(edge - 0.54f, -0.04f);
        leftWall.anchorMax = new Vector2(edge, 1.04f);

        rightWall.anchorMin = new Vector2(1f - edge, -0.04f);
        rightWall.anchorMax = new Vector2(1.54f - edge, 1.04f);
    }

    private void Shake(Camera cam, Vector3 cameraStart, float power)
    {
        holder.anchoredPosition = Random.insideUnitCircle * power;

        if (cam != null)
            cam.transform.localPosition = cameraStart + Random.insideUnitSphere * power * 0.003f;
    }

    private void PlaySound(string clipName)
    {
        AudioClip clip = Resources.Load<AudioClip>(clipName);

        if (clip == null)
        {
            Debug.LogError(clipName + " not found in Assets/Resources!");
            return;
        }

        AudioSource source = gameObject.AddComponent<AudioSource>();
        source.spatialBlend = 0f;
        source.clip = clip;
        source.Play();
    }

    private void Build()
    {
        Canvas canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = -1;   // te7t Game Over panel

        CanvasScaler scaler = gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        holder = CreateRect("Holder", transform);
        holder.anchorMin = Vector2.zero;
        holder.anchorMax = Vector2.one;
        holder.offsetMin = holder.offsetMax = Vector2.zero;

        Texture2D stone = CreateStoneTexture();

        leftWall = CreateWall("LeftWall", stone, false);
        rightWall = CreateWall("RightWall", stone, true);

        SetWalls(0f);
    }

    private RectTransform CreateRect(string rectName, Transform parent)
    {
        GameObject item = new GameObject(rectName, typeof(RectTransform));
        item.transform.SetParent(parent, false);
        return item.GetComponent<RectTransform>();
    }

    private RectTransform CreateWall(string wallName, Texture2D stone, bool isRight)
    {
        RectTransform wall = CreateRect(wallName, holder);
        wall.offsetMin = wall.offsetMax = Vector2.zero;

        RawImage image = wall.gameObject.AddComponent<RawImage>();
        image.texture = stone;
        image.raycastTarget = false;

        if (isRight)
            image.uvRect = new Rect(1f, 0f, -1f, 1f);

        // 7achya k7la f jnb li kaytla9a
        RectTransform shadow = CreateRect("Edge", wall);
        shadow.anchorMin = new Vector2(isRight ? 0f : 1f, 0f);
        shadow.anchorMax = new Vector2(isRight ? 0f : 1f, 1f);
        shadow.sizeDelta = new Vector2(14f, 0f);

        Image edgeImage = shadow.gameObject.AddComponent<Image>();
        edgeImage.color = new Color(0.03f, 0.02f, 0.015f);
        edgeImage.raycastTarget = false;

        return wall;
    }

    private Texture2D CreateStoneTexture()
    {
        const int width = 512;
        const int height = 576;
        const int brickWidth = 150;
        const int brickHeight = 72;

        Texture2D texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
        texture.wrapMode = TextureWrapMode.Clamp;

        Color[] pixels = new Color[width * height];

        for (int y = 0; y < height; y++)
        {
            int row = y / brickHeight;
            int shift = row % 2 == 0 ? 0 : brickWidth / 2;

            for (int x = 0; x < width; x++)
            {
                int column = (x + shift) / brickWidth;
                int inX = (x + shift) % brickWidth;
                int inY = y % brickHeight;

                float edge = Mathf.Min(
                    Mathf.Min(inX, brickWidth - inX),
                    Mathf.Min(inY, brickHeight - inY));

                // Kol 7jra 3ndha loun chwiya mkhtalef
                float tone = Mathf.PerlinNoise(column * 3.7f + 0.3f, row * 2.9f + 0.6f);
                float grain = Mathf.PerlinNoise(x * 0.06f, y * 0.06f);
                float dots = Mathf.PerlinNoise(x * 0.25f, y * 0.25f);

                float light = 0.14f + tone * 0.12f + grain * 0.12f + dots * 0.07f;
                light *= Mathf.Lerp(0.55f, 1f, Mathf.Clamp01((edge - 3f) / 12f));

                if (edge < 3f + dots * 3f)
                    light = 0.05f;

                pixels[y * width + x] = new Color(light * 1.1f, light, light * 0.85f, 1f);
            }
        }

        texture.SetPixels(pixels);
        texture.Apply();

        return texture;
    }
}
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.Events;
using TMPro;

public class ChestCodeController : MonoBehaviour
{
    [Header("Code Settings")]
    [SerializeField] private string correctCode = "7314";
    [SerializeField] private UnityEvent onUnlocked;

    [Header("Visual Settings")]
    [SerializeField] private Sprite numberBackground;
    [SerializeField] private Sprite wheelHighlight;
    [SerializeField] private TMP_FontAsset numberFont;

    [Header("Player Controls")]
    [SerializeField] private MouseLook mouseLook;
    [SerializeField] private FPSInput fpsInput;
    [SerializeField] private Interactor interactor;
    [SerializeField] private GameObject interactionPrompt;

    private readonly int[] digits = { 0, 0, 0, 0 };
    private readonly TextMeshProUGUI[] digitTexts = new TextMeshProUGUI[4];
    private readonly float[] wheelX = { 0.25f, 0.4167f, 0.5833f, 0.75f };
    private const float wheelY = 0.4744f;

    private readonly Color normalColor = new Color(1f, 0.82f, 0.4f);
    private readonly Color selectedColor = new Color(1f, 0.96f, 0.82f);
    private readonly Color wrongColor = new Color(0.85f, 0.25f, 0.15f);

    private ChestInteraction chest;
    private RectTransform highlight;
    private int selected;
    private int openedFrame;
    private bool busy;

    public void SetChest(ChestInteraction target)
    {
        chest = target;
    }

    private void Awake()
    {
        CreateHighlight();
        CreateDigits();
    }

    private void OnEnable()
    {
        openedFrame = Time.frameCount;
        busy = false;
        selected = 0;
        ResetDigits();
        SetPanelMode(true);
    }

    private IEnumerator Start()
    {
        // MouseLook.Start kayqfel curseur, dakchi 3lach n3awdo mn be3d frame
        yield return null;
        SetPanelMode(true);
    }

    private void OnDisable()
    {
        // Ila GameOver 7bbes controls, ma nrj3ouhomch
        if (mouseLook != null && mouseLook.enabled)
            SetPanelMode(false);
    }

    private void SetPanelMode(bool open)
    {
        if (mouseLook != null) mouseLook.SetUIOpen(open);
        if (fpsInput != null) fpsInput.enabled = !open;
        if (interactor != null) interactor.enabled = !open;
        if (open && interactionPrompt != null) interactionPrompt.SetActive(false);
    }

    private void Update()
    {
        if (mouseLook != null && !mouseLook.enabled)
        {
            gameObject.SetActive(false);
            return;
        }

        Keyboard kb = Keyboard.current;
        if (kb == null || busy) return;

        if (kb.escapeKey.wasPressedThisFrame)
        {
            Close();
            return;
        }

        if (kb.aKey.wasPressedThisFrame || kb.leftArrowKey.wasPressedThisFrame)
            Select((selected + 3) % 4);

        if (kb.dKey.wasPressedThisFrame || kb.rightArrowKey.wasPressedThisFrame)
            Select((selected + 1) % 4);

        if (kb.wKey.wasPressedThisFrame || kb.upArrowKey.wasPressedThisFrame)
            ChangeDigit(selected, 1);

        if (kb.sKey.wasPressedThisFrame || kb.downArrowKey.wasPressedThisFrame)
            ChangeDigit(selected, -1);

        if (kb.eKey.wasPressedThisFrame && Time.frameCount > openedFrame)
            Validate();
    }

    private void CreateHighlight()
    {
        if (wheelHighlight == null) return;

        GameObject go = new GameObject("Highlight", typeof(RectTransform), typeof(Image));
        go.transform.SetParent(transform, false);

        Image image = go.GetComponent<Image>();
        image.sprite = wheelHighlight;
        image.raycastTarget = false;

        highlight = go.GetComponent<RectTransform>();
        highlight.sizeDelta = new Vector2(96f, 150f);
    }

    private void CreateDigits()
    {
        for (int i = 0; i < 4; i++)
        {
            int index = i;

            GameObject digit = new GameObject("Digit_" + i,
                typeof(RectTransform), typeof(Image), typeof(Button));
            digit.transform.SetParent(transform, false);

            RectTransform rect = digit.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = new Vector2(wheelX[i], wheelY);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(60f, 110f);

            Image image = digit.GetComponent<Image>();
            image.sprite = numberBackground;
            image.color = new Color(1f, 1f, 1f, 0f);
            image.raycastTarget = true;

            Button button = digit.GetComponent<Button>();
            button.transition = Selectable.Transition.None;
            Navigation navigation = button.navigation;
            navigation.mode = Navigation.Mode.None;
            button.navigation = navigation;
            button.onClick.AddListener(() => IncreaseDigit(index));

            GameObject textObject = new GameObject("Number", typeof(RectTransform));
            textObject.transform.SetParent(digit.transform, false);

            RectTransform textRect = textObject.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = textRect.offsetMax = Vector2.zero;

            TextMeshProUGUI text = textObject.AddComponent<TextMeshProUGUI>();
            if (numberFont != null) text.font = numberFont;
            text.fontSize = 48;
            text.alignment = TextAlignmentOptions.Center;
            text.raycastTarget = false;

            digitTexts[i] = text;
        }
    }

    public void IncreaseDigit(int index)
    {
        if (busy) return;
        Select(index);
        ChangeDigit(index, 1);
    }

    private void Select(int index)
    {
        selected = index;
        UpdateDisplay();
    }

    private void ChangeDigit(int index, int step)
    {
        digits[index] = (digits[index] + step + 10) % 10;
        UpdateDisplay();
    }

    private void ResetDigits()
    {
        for (int i = 0; i < 4; i++) digits[i] = 0;
        UpdateDisplay();
    }

    private void UpdateDisplay()
    {
        for (int i = 0; i < 4; i++)
        {
            digitTexts[i].text = digits[i].ToString();
            digitTexts[i].color = i == selected ? selectedColor : normalColor;
        }

        if (highlight != null)
        {
            highlight.anchorMin = highlight.anchorMax = new Vector2(wheelX[selected], wheelY);
            highlight.anchoredPosition = Vector2.zero;
        }
    }

    private void Validate()
    {
        string entered = string.Join("", digits);

        if (entered == correctCode)
        {
            Debug.Log("Correct code!");

            if (chest != null)
                chest.OpenChest();

            onUnlocked.Invoke();
            Close();
        }
        else
        {
            StartCoroutine(WrongCode());
        }
    }

    private IEnumerator WrongCode()
    {
        busy = true;

        foreach (TextMeshProUGUI text in digitTexts)
            text.color = wrongColor;

        yield return new WaitForSecondsRealtime(0.8f);

        busy = false;
        ResetDigits();
    }

    private void Close()
    {
        gameObject.SetActive(false);
    }
}
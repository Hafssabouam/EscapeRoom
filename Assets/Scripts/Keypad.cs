using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;

public class Keypad : MonoBehaviour
{
    [Header("Code")]
    [SerializeField] private List<int> correctCode = new List<int> { 7, 3, 1, 4 };

    [Header("Visual")]
    [SerializeField] private TMP_FontAsset font;

    [Header("Player Controls")]
    [SerializeField] private MouseLook mouseLook;
    [SerializeField] private FPSInput fpsInput;
    [SerializeField] private Interactor interactor;
    [SerializeField] private GameObject interactionPrompt;

    public event Action Solved;

    private static readonly Color Gold = new Color(0.9f, 0.7f, 0.32f);
    private static readonly Color Cream = new Color(0.97f, 0.91f, 0.76f);
    private static readonly Color Dark = new Color(0.09f, 0.055f, 0.03f, 0.98f);
    private static readonly Color Wood = new Color(0.26f, 0.15f, 0.07f);
    private static readonly Color Red = new Color(0.9f, 0.25f, 0.15f);

    private CodeLock codeLock;
    private TextMeshProUGUI display;
    private bool busy;

    private void Awake()
    {
        Require.Field(mouseLook, "mouseLook", this);
        Require.Field(fpsInput, "fpsInput", this);
        Require.Field(interactor, "interactor", this);

        codeLock = new CodeLock(correctCode);
        Build();
    }

    private void OnEnable()
    {
        busy = false;
        codeLock.Clear();
        UpdateDisplay();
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

        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return;

        if (keyboard.escapeKey.wasPressedThisFrame)
            gameObject.SetActive(false);
    }

    public void Press(int digit)
    {
        if (busy) return;

        CodeResult result = codeLock.Press(digit);

        if (result == CodeResult.AlreadySolved) return;

        UpdateDisplay();

        if (result == CodeResult.Wrong)
            StartCoroutine(WrongCode());

        if (result == CodeResult.Correct)
        {
            Debug.Log("Correct code!");
            Solved?.Invoke();
            gameObject.SetActive(false);
        }
    }

    private IEnumerator WrongCode()
    {
        busy = true;
        display.color = Red;

        yield return new WaitForSecondsRealtime(0.8f);

        codeLock.Clear();
        UpdateDisplay();
        busy = false;
    }

    private void UpdateDisplay()
    {
        string text = "";

        for (int i = 0; i < codeLock.Length; i++)
        {
            text += i < codeLock.Entered.Count
                ? codeLock.Entered[i].ToString()
                : "_";

            if (i < codeLock.Length - 1)
                text += "  ";
        }

        display.text = text;
        display.color = Cream;
    }

    private void Build()
    {
        // Nkhbbiw tswira l9dima dyal roues
        Image old = GetComponent<Image>();
        if (old != null) old.enabled = false;

        RectTransform frame = CreateBox("KeypadFrame", transform, Dark,
            Vector2.zero, new Vector2(300f, 325f));
        AddBorder(frame.gameObject, 3f);

        display = CreateText("Display", frame, 38f,
            new Vector2(0f, 118f), new Vector2(260f, 55f));

        for (int number = 1; number <= 9; number++)
        {
            int column = (number - 1) % 3;
            int row = (number - 1) / 3;

            CreateDigit(frame, number,
                new Vector2((column - 1) * 82f, 60f - row * 52f));
        }

        CreateDigit(frame, 0, new Vector2(0f, -96f));

        TextMeshProUGUI hint = CreateText("Hint", frame, 15f,
            new Vector2(0f, -140f), new Vector2(280f, 25f));
        hint.text = "Click the numbers  -  Esc to close";
        hint.color = Gold;
    }

    private void CreateDigit(Transform parent, int number, Vector2 position)
    {
        RectTransform box = CreateBox("Button_" + number, parent, Wood,
            position, new Vector2(72f, 44f));
        AddBorder(box.gameObject, 1.5f);

        box.GetComponent<Image>().raycastTarget = true;

        Button button = box.gameObject.AddComponent<Button>();
        Navigation navigation = button.navigation;
        navigation.mode = Navigation.Mode.None;
        button.navigation = navigation;

        ColorBlock colors = button.colors;
        colors.highlightedColor = new Color(1.5f, 1.35f, 1.1f);
        colors.colorMultiplier = 1f;
        button.colors = colors;

        TextMeshProUGUI label = CreateText("Number", box, 28f,
            Vector2.zero, new Vector2(72f, 44f));
        label.text = number.ToString();

        box.gameObject.AddComponent<KeypadButton>().Setup(this, number);
    }

    private RectTransform CreateBox(string boxName, Transform parent, Color color,
        Vector2 position, Vector2 size)
    {
        GameObject box = new GameObject(boxName, typeof(RectTransform), typeof(Image));
        box.transform.SetParent(parent, false);

        Image image = box.GetComponent<Image>();
        image.color = color;
        image.raycastTarget = false;

        RectTransform rect = box.GetComponent<RectTransform>();
        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        return rect;
    }

    private void AddBorder(GameObject target, float size)
    {
        Outline outline = target.AddComponent<Outline>();
        outline.effectColor = Gold;
        outline.effectDistance = new Vector2(size, size);
    }

    private TextMeshProUGUI CreateText(string textName, Transform parent, float size,
        Vector2 position, Vector2 area)
    {
        GameObject textObject = new GameObject(textName, typeof(RectTransform));
        textObject.transform.SetParent(parent, false);

        TextMeshProUGUI text = textObject.AddComponent<TextMeshProUGUI>();
        if (font != null) text.font = font;
        text.fontSize = size;
        text.color = Cream;
        text.alignment = TextAlignmentOptions.Center;
        text.raycastTarget = false;
        text.rectTransform.anchoredPosition = position;
        text.rectTransform.sizeDelta = area;

        return text;
    }
}

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BookPuzzleUI : MonoBehaviour
{
    [Header("Puzzle Settings")]
    [SerializeField] private string correctWord = "CANDLE";
    [SerializeField] private FeedbackPopup popup;
    [SerializeField] private GameTimer gameTimer;

    private readonly string scrambledWord = "NCEALD";

    [Header("Title Settings")]
    [SerializeField] private Vector2 titlePosition = new Vector2(0, 155);
    [SerializeField] private Vector2 titleSize = new Vector2(500, 50);
    [SerializeField] private float titleFontSize = 28;

    [Header("Letters Settings")]
    [SerializeField] private Vector2 lettersStartPosition = new Vector2(-210, 35);
    [SerializeField] private float lettersSpacing = 84;
    [SerializeField] private Vector2 letterButtonSize = new Vector2(65, 65);
    [SerializeField] private float letterFontSize = 28;

    [Header("Answer Slots Settings")]
    [SerializeField] private Vector2 answersStartPosition = new Vector2(-210, -65);
    [SerializeField] private float answersSpacing = 84;
    [SerializeField] private Vector2 answerButtonSize = new Vector2(65, 65);

    [Header("Action Buttons Settings")]
    [SerializeField] private Vector2 checkPosition = new Vector2(-85, -155);
    [SerializeField] private Vector2 resetPosition = new Vector2(85, -155);
    [SerializeField] private Vector2 actionButtonSize = new Vector2(150, 45);

    private List<char> selectedLetters = new List<char>();
    private List<Button> letterButtons = new List<Button>();
    private List<Button> answerButtons = new List<Button>();

    private RectTransform bookPage;

    private void Start()
    {
        bookPage = GetComponent<RectTransform>();

        if (bookPage == null)
        {
            Debug.LogError("BookPage RectTransform is missing!");
            return;
        }

        if (popup == null)
        {
            Debug.LogError("FeedbackPopup is not assigned!", this);
            return;
        }

        if (gameTimer == null)
        {
            Debug.LogError("GameTimer is not assigned!", this);
            return;
        }

        ConfigureTitle();
        HideOldLetters();
        CreatePuzzleUI();
    }

    private void ConfigureTitle()
    {
        Transform titleObject = bookPage.Find("BookTitle");

        if (titleObject == null)
        {
            Debug.LogError("BookTitle not found!");
            return;
        }

        TMP_Text title = titleObject.GetComponent<TMP_Text>();
        RectTransform rect = titleObject.GetComponent<RectTransform>();

        SetRectTransform(rect, titlePosition, titleSize);

        title.text = "";
        title.fontSize = titleFontSize;
        title.alignment = TextAlignmentOptions.Center;
        title.color = new Color(0.35f, 0.16f, 0.06f);
    }

    private void HideOldLetters()
    {
        Transform oldLetters = bookPage.Find("ScrambledLetters");

        if (oldLetters != null)
            oldLetters.gameObject.SetActive(false);
    }

    private void CreatePuzzleUI()
    {
        CreateLetterButtons();
        CreateAnswerSlots();
        CreateActionButtons();
    }

    private void CreateLetterButtons()
    {
        for (int i = 0; i < scrambledWord.Length; i++)
        {
            int index = i;

            Vector2 position = new Vector2(
                lettersStartPosition.x + i * lettersSpacing,
                lettersStartPosition.y
            );

            Button button = CreateButton(
                "Letter_" + i,
                position,
                letterButtonSize
            );

            SetButtonText(
                button,
                scrambledWord[i].ToString(),
                letterFontSize
            );

            button.onClick.AddListener(() => SelectLetter(index));

            letterButtons.Add(button);
        }
    }

    private void CreateAnswerSlots()
    {
        for (int i = 0; i < correctWord.Length; i++)
        {
            int index = i;

            Vector2 position = new Vector2(
                answersStartPosition.x + i * answersSpacing,
                answersStartPosition.y
            );

            Button button = CreateButton(
                "AnswerSlot_" + i,
                position,
                answerButtonSize
            );

            SetButtonText(button, "_", letterFontSize);

            button.onClick.AddListener(() => RemoveLetter(index));

            answerButtons.Add(button);
        }
    }

    private void CreateActionButtons()
    {
        Button checkButton = CreateButton(
            "CheckButton",
            checkPosition,
            actionButtonSize
        );

        SetButtonText(checkButton, "CHECK", 20);
        checkButton.onClick.AddListener(CheckAnswer);

        Button resetButton = CreateButton(
            "ResetButton",
            resetPosition,
            actionButtonSize
        );

        SetButtonText(resetButton, "RESET", 20);
        resetButton.onClick.AddListener(ResetPuzzle);
    }

    private void SetRectTransform(
        RectTransform rect,
        Vector2 position,
        Vector2 size)
    {
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);

        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }

    private Button CreateButton(
        string objectName,
        Vector2 position,
        Vector2 size)
    {
        GameObject buttonObject = new GameObject(
            objectName,
            typeof(RectTransform),
            typeof(Image),
            typeof(Button)
        );

        buttonObject.transform.SetParent(bookPage, false);

        RectTransform rect =
            buttonObject.GetComponent<RectTransform>();

        SetRectTransform(rect, position, size);

        Image image = buttonObject.GetComponent<Image>();
        image.color = new Color(0.55f, 0.38f, 0.22f);

        return buttonObject.GetComponent<Button>();
    }

    private void SetButtonText(
        Button button,
        string value,
        float fontSize)
    {
        GameObject textObject = new GameObject(
            "Text",
            typeof(RectTransform),
            typeof(TextMeshProUGUI)
        );

        textObject.transform.SetParent(button.transform, false);

        RectTransform rect =
            textObject.GetComponent<RectTransform>();

        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        TMP_Text text = textObject.GetComponent<TMP_Text>();

        if (TMP_Settings.defaultFontAsset != null)
            text.font = TMP_Settings.defaultFontAsset;

        text.text = value;
        text.fontSize = fontSize;
        text.alignment = TextAlignmentOptions.Center;
        text.color = Color.white;
    }

    private void SelectLetter(int index)
    {
        if (selectedLetters.Count >= correctWord.Length)
            return;

        if (!letterButtons[index].interactable)
            return;

        selectedLetters.Add(scrambledWord[index]);
        letterButtons[index].interactable = false;

        UpdateAnswerSlots();
    }

    private void RemoveLetter(int index)
    {
        if (index >= selectedLetters.Count)
            return;

        selectedLetters.RemoveAt(index);

        for (int i = 0; i < letterButtons.Count; i++)
        {
            letterButtons[i].interactable =
                !selectedLetters.Contains(scrambledWord[i]);
        }

        UpdateAnswerSlots();
    }

    private void UpdateAnswerSlots()
    {
        for (int i = 0; i < answerButtons.Count; i++)
        {
            string value = i < selectedLetters.Count
                ? selectedLetters[i].ToString()
                : "_";

            SetSlotText(answerButtons[i], value);
        }
    }

    private void SetSlotText(Button button, string value)
    {
        TMP_Text text = button.GetComponentInChildren<TMP_Text>();
        text.text = value;
    }

    private void CheckAnswer()
    {
        string answer = new string(selectedLetters.ToArray());

        if (answer == correctWord)
        {
            FindAnyObjectByType<BookPuzzleController>().CompleteBook();
            popup.ShowSuccess("Correct! CANDLE");
            Debug.Log("Book puzzle solved!");
        }
        else
        {
            popup.ShowError("Wrong answer! Try again.");
            GameAudio.PlayVoice("V10_WrongWord");

            if (gameTimer != null)
            {
                gameTimer.DeductTime(10f);
            }

            Debug.Log("Wrong answer! 10 seconds deducted.");
        }
    }

    private void ResetPuzzle()
    {
        selectedLetters.Clear();

        foreach (Button button in letterButtons)
            button.interactable = true;

        UpdateAnswerSlots();
    }
}
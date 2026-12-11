using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MemoryPuzzleManager : MonoBehaviour
{
    [Header("Timer")]
    [SerializeField] private GameTimer gameTimer;

    [Header("Game Over")]
    [SerializeField] private GameOverManager gameOverManager;

    // Kay3lem bli l enigme t7lat (SmallKeyReward kaytsennet)
    public event Action Solved;

    // Book, Candle, Hourglass, Key
    private readonly int[] correctOrder = { 0, 1, 2, 6 };

    private readonly List<MemorySymbol> symbols =
        new List<MemorySymbol>();

    private int currentStep = 0;
    private int wrongAttempts = 0;

    private bool isResetting = false;
    private bool puzzleCompleted = false;

    private void Awake()
    {
        Require.Field(gameTimer, "gameTimer", this);
        Require.Field(gameOverManager, "gameOverManager", this);
    }

    public void RegisterSymbol(MemorySymbol symbol)
    {
        if (!symbols.Contains(symbol))
        {
            symbols.Add(symbol);
        }
    }

    public void SelectSymbol(MemorySymbol selected)
    {
        if (isResetting || puzzleCompleted ||
            currentStep >= correctOrder.Length)
            return;

        int selectedIndex = selected.SymbolIndex;

        Debug.Log("Selected index: " + selectedIndex);

        // Correct symbol in correct order
        if (selectedIndex == correctOrder[currentStep])
        {
            selected.SetCorrect();
            currentStep++;

            Debug.Log("Correct symbol! Step: " + currentStep);

            if (currentStep == correctOrder.Length)
            {
                CompletePuzzle();
            }

            return;
        }

        // Check if symbol belongs to correct sequence
        bool isCorrectSymbol = false;

        foreach (int index in correctOrder)
        {
            if (selectedIndex == index)
            {
                isCorrectSymbol = true;
                break;
            }
        }

        // Correct symbol, but wrong order
        if (isCorrectSymbol)
        {
            Debug.Log("Correct symbol, wrong order!");

            wrongAttempts++;

            if (gameTimer != null)
                gameTimer.DeductTime(10f);

            if (wrongAttempts >= 2)
            {
                LoseGame();
                return;
            }

            GameAudio.PlayVoice("V06_WrongSymbol");

            selected.ShowFeedback("Correct symbol, wrong order!");

            StartCoroutine(ResetPuzzleAfterDelay());
            return;
        }

        // Completely wrong symbol (decoy)
        wrongAttempts++;

        Debug.Log("Wrong symbol! Attempt: " + wrongAttempts);

        if (gameTimer != null)
            gameTimer.DeductTime(10f);

        if (wrongAttempts >= 2)
        {
            LoseGame();
            return;
        }

        GameAudio.PlayVoice("V06_WrongSymbol");

        selected.SetWrong();
        selected.ShowFeedback("Wrong symbol!");

        StartCoroutine(ResetPuzzleAfterDelay());
    }

    private void LoseGame()
    {
        GameAudio.PlayVoice("V07_SymbolLose");

        if (gameOverManager != null)
            gameOverManager.ShowGameOver();
    }

    private void CompletePuzzle()
    {
        puzzleCompleted = true;
        GameProgress.MemorySolved = true;
        GameAudio.PlayVoice("V08_Code");

        Debug.Log("Memory Puzzle Completed!");

        Solved?.Invoke();
    }

    private IEnumerator ResetPuzzleAfterDelay()
    {
        isResetting = true;

        yield return new WaitForSeconds(0.7f);

        ResetPuzzle();

        isResetting = false;
    }

    private void ResetPuzzle()
    {
        foreach (MemorySymbol symbol in symbols)
        {
            symbol.ResetVisual();
        }

        currentStep = 0;

        Debug.Log("Puzzle reset! Start again from Book.");
    }
}

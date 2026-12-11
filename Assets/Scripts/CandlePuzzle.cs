using UnityEngine;

public class CandlePuzzle : MonoBehaviour
{
    [Header("Candles")]
    [SerializeField] private GameObject candleA;
    [SerializeField] private GameObject candleB;
    [SerializeField] private GameObject candleC;

    [Header("Timer")]
    [SerializeField] private GameTimer gameTimer;

    [Header("Game Over")]
    [SerializeField] private GameOverManager gameOverManager;

    [Header("Falling Book")]
    [SerializeField] private FallingBook fallingBook;

    private int wrongChoices = 0;
    private bool puzzleSolved = false;
    private bool gameOver = false;

    public void SelectCandle(string candleId)
    {
        if (puzzleSolved || gameOver)
            return;

        if (candleId == "C")
        {
            puzzleSolved = true;
            TurnOffCandle(candleC);

            if (fallingBook != null)
            {
                fallingBook.Release();
            }
            else
            {
                Debug.LogError("FallingBook is not assigned!");
            }

            Debug.Log("Correct candle! Puzzle solved!");
            return;
        }

        if (candleId == "A")
            TurnOffCandle(candleA);
        else if (candleId == "B")
            TurnOffCandle(candleB);
        else
            return;

        wrongChoices++;

        if (gameTimer != null)
            gameTimer.DeductTime(10f);

        if (wrongChoices >= 2)
        {
            gameOver = true;
            Debug.Log("GAME OVER! Two wrong candles!");

            GameAudio.PlayVoice("V04_CandleLose");

            if (gameOverManager != null)
                gameOverManager.ShowGameOver();
        }
        else
        {
            Debug.Log("Wrong candle! You have one more chance.");

            GameAudio.PlayVoice("V03_WrongCandle");
        }
    }

    private void TurnOffCandle(GameObject candle)
    {
        if (candle == null)
            return;

        Transform flame = candle.transform.Find("New Prefab 17");
        Transform point = candle.transform.Find("Point");

        if (flame != null)
            flame.gameObject.SetActive(false);

        if (point != null)
        {
            Light candleLight = point.GetComponent<Light>();

            if (candleLight != null)
                candleLight.enabled = false;
        }
    }
}
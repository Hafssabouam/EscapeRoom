using UnityEngine;
using TMPro;

public class GameTimer : MonoBehaviour
{
    [Header("Timer Settings")]
    [SerializeField] private float totalTime = 600f;

    [Header("UI")]
    [SerializeField] private TMP_Text timerText;

    [Header("Game Over")]
    [SerializeField] private GameOverManager gameOverManager;

    private float remainingTime;
    private bool timerRunning = false;

    public float ElapsedTime
    {
        get { return totalTime - remainingTime; }
    }

    private void Awake()
    {
        Require.Field(timerText, "timerText", this);
        Require.Field(gameOverManager, "gameOverManager", this);
    }

    public float RemainingTime
    {
        get { return remainingTime; }
    }

    private void Start()
    {
        remainingTime = totalTime;
        timerRunning = true;

        UpdateTimerDisplay();

        // Kaybeddel loun dyal l bit mli ykoun l wa9t 9rib ysali
        gameObject.AddComponent<TimeDanger>().Init(this, timerText);
    }

    private void Update()
    {
        if (!timerRunning)
            return;

        remainingTime -= Time.deltaTime;

        if (remainingTime <= 0f)
        {
            EndGame();
            return;
        }

        UpdateTimerDisplay();
    }

    private void UpdateTimerDisplay()
    {
        if (timerText == null)
            return;

        int minutes = Mathf.FloorToInt(remainingTime / 60f);
        int seconds = Mathf.CeilToInt(remainingTime % 60f);

        if (seconds == 60)
        {
            minutes++;
            seconds = 0;
        }

        timerText.text = $"{minutes:00}:{seconds:00}";
    }

    public void DeductTime(float seconds)
    {
        if (!timerRunning)
            return;

        remainingTime -= seconds;

        if (remainingTime <= 0f)
        {
            EndGame();
            return;
        }

        UpdateTimerDisplay();
    }

    private void EndGame()
    {
        remainingTime = 0f;
        timerRunning = false;

        UpdateTimerDisplay();

        Debug.Log("Time is over! Game Over!");

        // L 7yout kaytsedo, mn be3d Game Over + sawt
        if (gameOverManager != null)
            WallsClosing.Play(gameOverManager, timerText);
    }
}

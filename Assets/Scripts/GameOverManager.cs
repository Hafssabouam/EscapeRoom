
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    [Header("Game Over UI")]
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject interactionPrompt;

    [Header("Player Controls")]
    [SerializeField] private MouseLook mouseLook;
    [SerializeField] private FPSInput fpsInput;
    [SerializeField] private Interactor interactor;

    private bool isGameOver = false;

    private void Start()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
    }

    public void ShowGameOver()
    {
        if (isGameOver)
            return;

        isGameOver = true;

        // Show Game Over screen
        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        // Hide interaction prompt
        if (interactionPrompt != null)
            interactionPrompt.SetActive(false);

        // Stop player interaction
        if (interactor != null)
            interactor.enabled = false;

        // Stop player controls
        if (mouseLook != null)
            mouseLook.enabled = false;

        if (fpsInput != null)
            fpsInput.enabled = false;

        // Unlock and show cursor
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // Freeze game
        Time.timeScale = 0f;
    }

    public void Retry()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }
}

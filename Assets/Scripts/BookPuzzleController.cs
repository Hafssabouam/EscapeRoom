using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class BookPuzzleController : MonoBehaviour
{
    [Header("Book UI")]
    [SerializeField] private GameObject bookPuzzlePanel;

    [Header("Player Controls")]
    [SerializeField] private MouseLook mouseLook;
    [SerializeField] private FPSInput fpsInput;

    [Header("Auto Close")]
    [SerializeField] private float closeDelay = 1.2f;

    private bool isBookOpen = false;
    private bool isSolved = false;

    private void Update()
    {
        if (isBookOpen &&
            Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            CloseBook();
        }
    }

    public void OpenBook()
    {
        if (bookPuzzlePanel == null) return;

        bookPuzzlePanel.SetActive(true);
        isBookOpen = true;

        if (mouseLook != null)
            mouseLook.enabled = false;

        if (fpsInput != null)
            fpsInput.enabled = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void CompleteBook()
    {
        if (isSolved) return;

        isSolved = true;
        StartCoroutine(CloseAfterDelay());
    }

    private IEnumerator CloseAfterDelay()
    {
        yield return new WaitForSeconds(closeDelay);

        if (isBookOpen)
            CloseBook();
    }

    public void CloseBook()
    {
        if (bookPuzzlePanel == null) return;

        bookPuzzlePanel.SetActive(false);
        isBookOpen = false;

        if (mouseLook != null)
            mouseLook.enabled = true;

        if (fpsInput != null)
            fpsInput.enabled = true;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // Daba 3ad "Well done..." w chm3at kayt7ellou
        if (isSolved)
            GameProgress.BookSolved = true;
    }
}
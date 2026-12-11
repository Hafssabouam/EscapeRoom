using UnityEngine;

public class BookInteractable : MonoBehaviour, IInteractable
{
    [SerializeField]
    private string prompt = "Press E to read the book";

    [SerializeField]
    private BookPuzzleController bookPuzzleController;

    public string Prompt
    {
        get
        {
            if (GameProgress.BookSolved)
                return "";

            return prompt;
        }
    }

    public void Interact(Interactor who)
    {
        if (GameProgress.BookSolved)
            return;

        if (bookPuzzleController != null)
        {
            bookPuzzleController.OpenBook();
            Debug.Log("Book puzzle opened!");
        }
        else
        {
            Debug.LogError("BookPuzzleController is not assigned!");
        }
    }
}
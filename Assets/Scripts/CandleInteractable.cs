using UnityEngine;

public class CandleInteractable : MonoBehaviour, IInteractable
{
    [SerializeField] private CandlePuzzle candlePuzzle;
    [SerializeField] private string candleId = "A";

    public string Prompt
    {
        get
        {
            if (!GameProgress.BookSolved)
                return "";

            return "Press E to extinguish the candle";
        }
    }

    public void Interact(Interactor who)
    {
        if (!GameProgress.BookSolved)
            return;

        if (candlePuzzle == null)
        {
            Debug.LogError("CandlePuzzle is not assigned!", this);
            return;
        }

        candlePuzzle.SelectCandle(candleId);
    }
}
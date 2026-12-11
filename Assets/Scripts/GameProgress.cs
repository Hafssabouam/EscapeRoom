using UnityEngine;
using UnityEngine.SceneManagement;

public static class GameProgress
{
    public static bool BookSolved;
    public static bool MemorySolved;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Setup()
    {
        BookSolved = false;
        MemorySolved = false;
        SceneManager.sceneLoaded -= ResetProgress;
        SceneManager.sceneLoaded += ResetProgress;
    }

    private static void ResetProgress(Scene scene, LoadSceneMode mode)
    {
        BookSolved = false;
        MemorySolved = false;
    }
}
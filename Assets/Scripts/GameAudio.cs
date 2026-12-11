using UnityEngine;
using UnityEngine.SceneManagement;

public class GameAudio : MonoBehaviour
{
    private const float MusicVolume = 0.6f;
    private const float MusicVolumeDuringVoice = 0.2f;
    private const float SilenceLevel = 0.02f;

    private static GameAudio instance;

    private AudioSource music;
    private AudioSource voice;
    private bool candleVoicePlayed;
    private bool introLock;

    private FPSInput fpsInput;
    private Interactor interactor;
    private GameTimer gameTimer;

    public static bool IsVoicePlaying
    {
        get
        {
            return instance != null && instance.voice != null
                && instance.voice.isPlaying;
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Setup()
    {
        SceneManager.sceneLoaded -= CreateAudio;
        SceneManager.sceneLoaded += CreateAudio;
    }

    private static void CreateAudio(Scene scene, LoadSceneMode mode)
    {
        instance = new GameObject("GameAudio").AddComponent<GameAudio>();
    }

    public static void PlayVoice(string clipName)
    {
        if (instance == null || instance.voice == null) return;

        AudioClip clip = Resources.Load<AudioClip>(clipName);

        if (clip == null)
        {
            Debug.LogError(clipName + " not found in Assets/Resources!");
            return;
        }

        instance.voice.Stop();
        instance.voice.clip = clip;
        instance.voice.timeSamples = FindVoiceStart(clip);
        instance.voice.Play();
    }

    // Kayqelleb fin kaybda sawt b sse7, w kaynqez skat li f lowel
    private static int FindVoiceStart(AudioClip clip)
    {
        if (clip.loadType != AudioClipLoadType.DecompressOnLoad) return 0;

        float[] data = new float[clip.samples * clip.channels];

        if (!clip.GetData(data, 0)) return 0;

        for (int i = 0; i < data.Length; i++)
        {
            if (Mathf.Abs(data[i]) > SilenceLevel)
            {
                // Nkhelliw 0.05 seconde qbel bach lkelma ma tqte3ch
                int start = Mathf.Max(0, i / clip.channels - clip.frequency / 20);

                Debug.Log(clip.name + ": skipped silence = "
                    + ((float)start / clip.frequency).ToString("0.00") + "s");

                return start;
            }
        }

        return 0;
    }

    private void Awake()
    {
        music = gameObject.AddComponent<AudioSource>();
        voice = gameObject.AddComponent<AudioSource>();
        voice.playOnAwake = false;

        music.clip = Resources.Load<AudioClip>("BackgroundMusic");
        music.loop = true;
        music.volume = MusicVolume;

        if (music.clip != null)
            music.Play();
        else
            Debug.LogError("BackgroundMusic not found in Assets/Resources!");
    }

    private void Start()
    {
        instance = this;

        PlayVoice("V01_Intro");
        LockPlayer(true);
    }

    // F lowel: la3eb ma ytherrekch, ma y7el walo, w l wa9t wa9ef
    private void LockPlayer(bool locked)
    {
        if (locked)
        {
            fpsInput = FindAnyObjectByType<FPSInput>();
            interactor = FindAnyObjectByType<Interactor>();
            gameTimer = FindAnyObjectByType<GameTimer>();
        }

        introLock = locked;

        if (fpsInput != null) fpsInput.enabled = !locked;
        if (interactor != null) interactor.enabled = !locked;
        if (gameTimer != null) gameTimer.enabled = !locked;
    }

    private void Update()
    {
        if (introLock && !voice.isPlaying)
            LockPlayer(false);

        if (!candleVoicePlayed && GameProgress.BookSolved)
        {
            candleVoicePlayed = true;
            PlayVoice("V02_Candle");
        }

        float target = voice.isPlaying ? MusicVolumeDuringVoice : MusicVolume;

        music.volume = Mathf.MoveTowards(
            music.volume, target, Time.unscaledDeltaTime);
    }
}
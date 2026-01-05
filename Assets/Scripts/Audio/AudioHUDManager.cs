using UnityEngine;
using static Constants.Constants;

public class AudioHUDManager : MonoBehaviour
{
    public static AudioHUDManager Instance { get; private set; }

    [Header("Audio Library")]
    public AudioLibrarySO audioLibrary;

    [Header("Handlers")]
    private SFXAudioHandler sfxHandler;
    private MusicAudioHandler musicHandler;

    public BGMType? CurrentBGM { get; private set; }
    public bool IsMusicPlaying => musicHandler != null && musicHandler.IsPlaying;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        InitHandlers();
    }

    private void InitHandlers()
    {
        // ---- SFX ----
        var sfxObj = new GameObject("SFX_Handler");
        sfxObj.transform.SetParent(transform);
        sfxHandler = sfxObj.AddComponent<SFXAudioHandler>();
        sfxHandler.Init(sfxObj.AddComponent<AudioSource>());

        // ---- Music ----
        var musicObj = new GameObject("Music_Handler");
        musicObj.transform.SetParent(transform);
        musicHandler = musicObj.AddComponent<MusicAudioHandler>();
        musicHandler.Init(musicObj.AddComponent<AudioSource>());
    }

    // ---------- SFX ----------

    public void PlaySFX(SFXType type, float volume = 1f)
    {
        if (!sfxHandler || !audioLibrary) return;

        var clip = audioLibrary.GetSFX(type);
        sfxHandler.PlayClip(clip, false, volume);
    }

    public void PlayUISFX(UISFXType type, float volume = 1f)
    {
        if (!sfxHandler || !audioLibrary) return;

        var clip = audioLibrary.GetUISFX(type);
        sfxHandler.PlayClip(clip, false, volume);
    }

    // ---------- MUSIC ----------

    public void PlayMusic(BGMType type, float volume = 0.5f)
    {
        if (!musicHandler || !audioLibrary) return;

        var clip = audioLibrary.GetBGM(type);
        if (clip == null) return;

        CurrentBGM = type;
        musicHandler.PlayClip(clip, true, volume);
    }

    public void PauseMusic()
    {
        musicHandler?.Pause();
    }

    public void ResumeMusic()
    {
        musicHandler?.Resume();
    }

    public void StopMusic()
    {
        musicHandler?.Stop();
        CurrentBGM = null;
    }
}

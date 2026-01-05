using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using static Constants.Constants;

public class AudioTester : MonoBehaviour
{
    [Header("References")]
    public AudioHUDManager AudioHUDManager;
    public AudioLibrarySO audioLibrary;

    [Header("BGM UI")]
    public TMP_Dropdown bgmDropdown;
    public Button bgmPlayButton;

    [Header("Game SFX UI")]
    public TMP_Dropdown sfxDropdown;
    public Button sfxPlayButton;

    [Header("UI SFX UI")]
    public TMP_Dropdown uiSfxDropdown;
    public Button uiSfxPlayButton;

    private BGMType[] bgmTypes;
    private SFXType[] sfxTypes;
    private UISFXType[] uiSfxTypes;

    void Start()
    {
        if (!AudioHUDManager)
            AudioHUDManager = AudioHUDManager.Instance;

        if (!AudioHUDManager || !audioLibrary)
        {
            Debug.LogError("AudioTester: Missing AudioManager or AudioLibrarySO");
            enabled = false;
            return;
        }

        PopulateDropdowns();
        HookButtons();
    }

    private void PopulateDropdowns()
    {
        // ---- BGM ----
        bgmTypes = Enum.GetValues(typeof(BGMType))
            .Cast<BGMType>()
            .Where(t => audioLibrary.GetBGM(t) != null)
            .ToArray();

        bgmDropdown.ClearOptions();
        bgmDropdown.AddOptions(bgmTypes.Select(t => t.ToString()).ToList());

        // ---- Game SFX ----
        sfxTypes = Enum.GetValues(typeof(SFXType))
            .Cast<SFXType>()
            .Where(t => audioLibrary.GetSFX(t) != null)
            .ToArray();

        sfxDropdown.ClearOptions();
        sfxDropdown.AddOptions(sfxTypes.Select(t => t.ToString()).ToList());

        // ---- UI SFX ----
        uiSfxTypes = Enum.GetValues(typeof(UISFXType))
            .Cast<UISFXType>()
            .Where(t => audioLibrary.GetUISFX(t) != null)
            .ToArray();

        uiSfxDropdown.ClearOptions();
        uiSfxDropdown.AddOptions(uiSfxTypes.Select(t => t.ToString()).ToList());
    }

    private void HookButtons()
    {
        bgmPlayButton.onClick.AddListener(ToggleBGM);
        sfxPlayButton.onClick.AddListener(PlaySelectedSFX);
        uiSfxPlayButton.onClick.AddListener(PlaySelectedUISFX);
    }

    // ---------- BGM TOGGLE ----------

    private void ToggleBGM()
    {
        if (bgmTypes.Length == 0) return;

        var selectedType = bgmTypes[bgmDropdown.value];

        // No music playing → play selected
        if (!AudioHUDManager.IsMusicPlaying)
        {
            AudioHUDManager.PlayMusic(selectedType);
            return;
        }

        // Same BGM → pause
        if (AudioHUDManager.CurrentBGM.HasValue &&
            AudioHUDManager.CurrentBGM.Value == selectedType)
        {
            AudioHUDManager.PauseMusic();
            return;
        }

        // Different BGM → switch
        AudioHUDManager.StopMusic();
        AudioHUDManager.PlayMusic(selectedType);
    }

    // ---------- SFX ----------

    private void PlaySelectedSFX()
    {
        if (sfxTypes.Length == 0) return;

        var type = sfxTypes[sfxDropdown.value];
        AudioHUDManager.PlaySFX(type);
    }

    private void PlaySelectedUISFX()
    {
        if (uiSfxTypes.Length == 0) return;

        var type = uiSfxTypes[uiSfxDropdown.value];
        AudioHUDManager.PlayUISFX(type);
    }
}

using System.Collections.Generic;
using UnityEngine;
using static Constants.Constants;

[CreateAssetMenu(menuName = "IGR/Audio Library")]
public class AudioLibrarySO : ScriptableObject
{
    [System.Serializable]
    public class SFXClip
    {
        [SerializeField]
        private SFXType m_SFXType;
        [SerializeField]
        private AudioClip m_SFXAudioClip;

        public SFXType SFXType { get { return m_SFXType; } }
        public AudioClip SFXAudioClip { get { return m_SFXAudioClip; } }
    }

    [System.Serializable]
    public class UISFXClip
    {
        [SerializeField]
        private UISFXType m_UISFXType;
        [SerializeField]
        private AudioClip m_UISFXAudioClip;

        public UISFXType UISFXType { get { return m_UISFXType; } }
        public AudioClip UISFXAudioClip { get { return m_UISFXAudioClip; } }
    }

    [System.Serializable]
    public class BGMClip
    {
        [SerializeField]
        private BGMType m_BGMusicType;
        [SerializeField]
        private AudioClip m_BGMusicClip;

        public BGMType BGMusicType {  get { return m_BGMusicType; }}
        public AudioClip BGMusicClip {  get { return m_BGMusicClip; }}  
    }

    [SerializeField]
    private List<SFXClip> m_SfxClips;

    [SerializeField]
    private List<UISFXClip> m_UISfxClips;

    [SerializeField]
    private List<BGMClip> m_BgMusicClips;

    [SerializeField]
    public AudioClip GetSFX(SFXType type) =>
        m_SfxClips.Find(x => x.SFXType == type)?.SFXAudioClip;

    [SerializeField]
    public AudioClip GetUISFX(UISFXType type) =>
        m_UISfxClips.Find(x => x.UISFXType == type)?.UISFXAudioClip;


    [SerializeField]
    public AudioClip GetBGM(BGMType type) =>
        m_BgMusicClips.Find(x => x.BGMusicType == type)?.BGMusicClip;
}

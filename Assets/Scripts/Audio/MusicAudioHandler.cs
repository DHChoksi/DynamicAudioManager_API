using UnityEngine;

public class MusicAudioHandler : AbstractAudioHandler
{
    private float lastPlaybackTime = 0f;

    public bool IsPlaying =>
        audioSource != null && audioSource.isPlaying;

    public override void PlayClip(AudioClip clip, bool loop = true, float volume = 0.5f)
    {
        if (clip == null || audioSource == null) return;

        audioSource.clip = clip;
        audioSource.loop = loop;
        audioSource.volume = volume;
        audioSource.time = 0f; // always restart on new music
        audioSource.Play();
    }

    public void Pause()
    {
        if (audioSource != null && audioSource.isPlaying)
        {
            lastPlaybackTime = audioSource.time;
            audioSource.Pause();
        }
    }

    public void Resume()
    {
        if (audioSource != null && !audioSource.isPlaying && audioSource.clip != null)
        {
            audioSource.time = lastPlaybackTime;
            audioSource.Play();
        }
    }

    public void Stop()
    {
        if (audioSource == null) return;

        lastPlaybackTime = 0f;
        audioSource.Stop();
        audioSource.clip = null;
    }
}

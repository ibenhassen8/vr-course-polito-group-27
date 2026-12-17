using UnityEngine;
using UnityEngine.Audio;

public static class SoundFX
{
    public static AudioSource Play(AudioClip clip, Vector3 position, AudioMixerGroup group, float volume = 1f, float pitch = 1f, float spatial = 1f)
    {
        if (clip == null) return null;
        var go = new GameObject("SFX " + clip.name);
        go.transform.position = position;
        var src = go.AddComponent<AudioSource>();
        src.clip = clip;
        src.outputAudioMixerGroup = group;
        src.volume = volume;
        src.pitch = pitch;
        src.spatialBlend = spatial;
        src.minDistance = 2f;
        src.maxDistance = 30f;
        src.rolloffMode = AudioRolloffMode.Linear;
        src.Play();
        Object.Destroy(go, clip.length / Mathf.Max(0.1f, pitch) + 0.1f);
        return src;
    }
}

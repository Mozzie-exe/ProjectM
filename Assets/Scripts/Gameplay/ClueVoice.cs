using UnityEngine;

// İpucu açılınca Wayne'in iç sesi (2D, sinematik kanalı). Aynı anda tek replik: yeni ipucu açılınca
// önceki susar, sesi olmayan ipucu çalmakta olanı kesmez. Replik ekran kapansa da biter (Wayne düşünmeye devam eder).
public static class ClueVoice
{
    public static AudioSource Current { get; private set; }

    public static AudioSource Play(AudioClip clip, float volume = 1f)
    {
        if (!clip) return null;
        Stop();
        var go = new GameObject("ClueVoice_" + clip.name);
        var src = go.AddComponent<AudioSource>();
        src.clip = clip;
        src.volume = volume;
        src.spatialBlend = 0f;
        src.playOnAwake = false;
        src.outputAudioMixerGroup = GameAudio.Group(AudioChannel.Cinematic);
        src.Play();
        if (Application.isPlaying) Object.Destroy(go, clip.length + 0.1f);
        Current = src;
        return src;
    }

    public static void Stop()
    {
        if (Current)
        {
            if (Application.isPlaying) Object.Destroy(Current.gameObject);
            else Object.DestroyImmediate(Current.gameObject);
        }
        Current = null;
    }
}

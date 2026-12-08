using System;
using UnityEngine;
using UnityEngine.Audio;

// Ses seviyeleri (0-1). Inspector'dan ayarlanır; ileride ayarlar menüsü SetVolume'u çağırır.
// Konum: Assets/Resources/GameAudioSettings.asset (Tools > Audio > Build Mixer oluşturur).
[CreateAssetMenu(menuName = "Audio/Game Audio Settings", fileName = "GameAudioSettings")]
public class GameAudioSettings : ScriptableObject
{
    [Serializable]
    public class Channel
    {
        public AudioChannel id;
        public AudioMixerGroup group;
        [Tooltip("Mixer'da expose edilmiş Volume parametresi")]
        public string param;
        [Range(0f, 1f)] public float level = 1f;
    }

    public AudioMixer mixer;
    public Channel[] channels = Defaults();

    static Channel[] Defaults()
    {
        var ids = (AudioChannel[])Enum.GetValues(typeof(AudioChannel));
        var list = new Channel[ids.Length];
        for (int i = 0; i < ids.Length; i++)
            list[i] = new Channel { id = ids[i], param = ids[i] + "Vol", level = 1f };
        return list;
    }

    // 0-1 -> dB (log ölçek). 0 tam sessiz: -80 dB, -Infinity değil.
    public static float LinearToDb(float level) => level <= 0.0001f ? -80f : Mathf.Log10(level) * 20f;

    Channel Find(AudioChannel id)
    {
        if (channels == null) return null;
        foreach (var c in channels)
            if (c != null && c.id == id) return c;
        return null;
    }

    public float GetVolume(AudioChannel id) => Find(id)?.level ?? 1f;

    public void SetVolume(AudioChannel id, float level)
    {
        var c = Find(id);
        if (c == null) return;
        c.level = Mathf.Clamp01(level);
        Apply(c);
    }

    public AudioMixerGroup GetGroup(AudioChannel id) => Find(id)?.group;

    // Oyuncu ayarı (Ayarlar menüsü) ve sinematik susturması. Kaydedilmez: asset'teki mix seviyesi (level)
    // ses arkadaşının ayarıdır ve hiç değişmez; oyuncu kazancı onunla çarpılır.
    [NonSerialized] float[] userGain;
    [NonSerialized] bool[] muted;

    static int Index(AudioChannel id) => (int)id;
    static int Count => Enum.GetValues(typeof(AudioChannel)).Length;

    void EnsureRuntime()
    {
        if (userGain == null || userGain.Length != Count)
        {
            userGain = new float[Count];
            for (int i = 0; i < userGain.Length; i++) userGain[i] = 1f;
        }
        if (muted == null || muted.Length != Count) muted = new bool[Count];
    }

    // Mixer'a yazılan değer: susturulmuşsa -80 dB, değilse mix seviyesi × oyuncu kazancı
    public static float EffectiveDb(float level, float userGain, bool muted)
        => muted ? -80f : LinearToDb(level * userGain);

    public float GetUserGain(AudioChannel id) { EnsureRuntime(); return userGain[Index(id)]; }

    public void SetUserGain(AudioChannel id, float gain)
    {
        EnsureRuntime();
        userGain[Index(id)] = Mathf.Clamp01(gain);
        Apply(Find(id));
    }

    public bool IsMuted(AudioChannel id) { EnsureRuntime(); return muted[Index(id)]; }

    public void SetMuted(AudioChannel id, bool on)
    {
        EnsureRuntime();
        muted[Index(id)] = on;
        Apply(Find(id));
    }

    // Ana menüye dönüşte: oyun sonunun susturmaları kalkar, oyuncunun ses ayarı kalır
    public void UnmuteAll()
    {
        EnsureRuntime();
        for (int i = 0; i < muted.Length; i++) muted[i] = false;
        ApplyAll();
    }

    // Oyun açılışında: susturmalar kalkar (domain reload kapalıyken önceki Play'den kalmasın)
    public void ResetRuntime()
    {
        userGain = null;
        muted = null;
        EnsureRuntime();
    }

    public void ApplyAll()
    {
        if (channels == null) return;
        foreach (var c in channels) Apply(c);
    }

    void Apply(Channel c)
    {
        if (c == null || !mixer || string.IsNullOrEmpty(c.param)) return;
        EnsureRuntime();
        int i = Index(c.id);
        mixer.SetFloat(c.param, EffectiveDb(c.level, userGain[i], muted[i]));
    }

    // Play modunda slider oynatınca anında duyulsun
    void OnValidate()
    {
        if (Application.isPlaying) ApplyAll();
    }
}

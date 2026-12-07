using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// Oyuncu ayarları (fare hassasiyeti, ses). PlayerPrefs'e kaydedilir, oyun açılınca uygulanır.
public static class GameSettings
{
    const string SensKey = "Settings.Sensitivity";
    const string VolKey = "Settings.Volume";

    public const float MinSensitivity = 0.2f;
    public const float MaxSensitivity = 6f;

    public static float Sensitivity
    {
        get => PlayerPrefs.GetFloat(SensKey, 2f);
        set { PlayerPrefs.SetFloat(SensKey, Mathf.Clamp(value, MinSensitivity, MaxSensitivity)); ApplySensitivity(); }
    }

    // 0-1, ana ses (Master kanalı)
    public static float Volume
    {
        get => PlayerPrefs.GetFloat(VolKey, 0.8f);
        set { PlayerPrefs.SetFloat(VolKey, Mathf.Clamp01(value)); ApplyVolume(); }
    }

    const string InvertKey = "Settings.InvertY";
    const string MusicKey = "Settings.MusicVolume";
    const string SfxKey = "Settings.SfxVolume";
    const string BrightKey = "Settings.Brightness";
    const string FullKey = "Settings.Fullscreen";
    const string SubsKey = "Settings.Subtitles";

    public static bool InvertY
    {
        get => PlayerPrefs.GetInt(InvertKey, 0) != 0;
        set { PlayerPrefs.SetInt(InvertKey, value ? 1 : 0); ApplySensitivity(); }
    }

    // 0-1, Music grubuna oyuncu kazancı
    public static float MusicVolume
    {
        get => Mathf.Clamp01(PlayerPrefs.GetFloat(MusicKey, 1f));
        set { PlayerPrefs.SetFloat(MusicKey, Mathf.Clamp01(value)); ApplyVolume(); }
    }

    // 0-1, SFX ve Ambience gruplarına oyuncu kazancı (Cinematic, SFX'in altında)
    public static float SfxVolume
    {
        get => Mathf.Clamp01(PlayerPrefs.GetFloat(SfxKey, 1f));
        set { PlayerPrefs.SetFloat(SfxKey, Mathf.Clamp01(value)); ApplyVolume(); }
    }

    // -1..1; 0 görüntüyü değiştirmez
    public static float Brightness
    {
        get => Mathf.Clamp(PlayerPrefs.GetFloat(BrightKey, 0f), -1f, 1f);
        set { PlayerPrefs.SetFloat(BrightKey, Mathf.Clamp(value, -1f, 1f)); ApplyBrightness(); }
    }

    public static bool Fullscreen
    {
        get => PlayerPrefs.GetInt(FullKey, 1) != 0;
        set { PlayerPrefs.SetInt(FullKey, value ? 1 : 0); ApplyFullscreen(); }
    }

    public static bool Subtitles
    {
        get => PlayerPrefs.GetInt(SubsKey, 1) != 0;
        set => PlayerPrefs.SetInt(SubsKey, value ? 1 : 0);
    }

    // Menüde gösterilen parlaklık adımı (-5..+5)
    public static int BrightnessStep(float v) => Mathf.RoundToInt(v * 5f);

    public static void Save() => PlayerPrefs.Save();

    public static void ApplyAll()
    {
        ApplySensitivity();
        ApplyVolume();
        ApplyBrightness();
        ApplyFullscreen();
    }

    static void ApplySensitivity()
    {
        float s = Sensitivity;
        bool inv = InvertY;
        foreach (var m in Object.FindObjectsByType<MouseLook>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            m.sens = s;
            m.invertY = inv;
        }
    }

    static void ApplyVolume()
    {
        // Oyuncu kazancı mix seviyesiyle çarpılır; asset'teki level değişmez (GameAudioSettings.SetUserGain)
        var s = GameAudio.Settings;
        if (!s) { AudioListener.volume = Volume; return; }
        s.SetUserGain(AudioChannel.Master, Volume);
        s.SetUserGain(AudioChannel.Music, MusicVolume);
        float sfx = SfxVolume;
        s.SetUserGain(AudioChannel.SFX, sfx);
        s.SetUserGain(AudioChannel.Ambience, sfx);
    }

    // Parlaklık: LiftGammaGain gamma.w (gölge/orta tonlar; lambalar patlamaz). 0'da Volume ağırlığı 0.
    public const float GammaScale = 0.4f;
    public static float BrightnessGamma(float v) => v * GammaScale;
    public static float BrightnessWeight(float v) => Mathf.Approximately(v, 0f) ? 0f : 1f;

    const string BrightnessObject = "PlayerBrightness";
    static Volume brightnessVolume;
    static LiftGammaGain brightnessLgg;

    static void ApplyBrightness()
    {
        if (!Application.isPlaying) return;   // Edit Mode'da sahneye obje kurulmaz
        float v = Brightness;
        if (!brightnessVolume)
        {
            var go = GameObject.Find(BrightnessObject);
            if (!go) go = new GameObject(BrightnessObject);
            brightnessVolume = go.GetComponent<Volume>();
            if (!brightnessVolume) brightnessVolume = go.AddComponent<Volume>();
            brightnessVolume.isGlobal = true;
            brightnessVolume.priority = 50f;   // sahnedeki Global Volume (0) ile MenuVolume_BW (100) arası
            var profile = ScriptableObject.CreateInstance<VolumeProfile>();
            profile.name = BrightnessObject;
            brightnessLgg = profile.Add<LiftGammaGain>();
            brightnessLgg.gamma.overrideState = true;
            brightnessVolume.profile = profile;
        }
        brightnessLgg.gamma.value = new Vector4(1f, 1f, 1f, BrightnessGamma(v));
        brightnessVolume.weight = BrightnessWeight(v);
    }

    // Tam ekran: masaüstü çözünürlüğünde pencereli tam ekran; kapalıyken 1280×720 pencere. Editörde etkisiz.
    static void ApplyFullscreen()
    {
#if !UNITY_EDITOR
        if (Fullscreen)
        {
            var r = Screen.currentResolution;
            Screen.SetResolution(r.width, r.height, FullScreenMode.FullScreenWindow);
        }
        else Screen.SetResolution(1280, 720, FullScreenMode.Windowed);
#endif
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void ApplyOnStart()
    {
        // Önceki Play'den kalan sinematik susturması (domain reload kapalıyken) temizlenir
        var s = GameAudio.Settings;
        if (s) s.ResetRuntime();
        ApplyAll();
    }
}

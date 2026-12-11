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

    // ---- 9 Aralık: kamera ve kare ayarları
    const string FovKey = "Settings.Fov";
    const string BobKey = "Settings.HeadBob";
    const string FrameKey = "Settings.FrameLimit";

    public const float MinFov = 60f;
    public const float MaxFov = 100f;

    // Oyuncu kamerasının dikey görüş açısı (sahnedeki değer 70)
    public static float Fov
    {
        get => Mathf.Clamp(PlayerPrefs.GetFloat(FovKey, 70f), MinFov, MaxFov);
        set { PlayerPrefs.SetFloat(FovKey, Mathf.Clamp(value, MinFov, MaxFov)); ApplyCamera(); }
    }

    // 0-1, kafa sallanmasının şiddeti. 0'da kamera sallanmaz; adım sesleri sürer.
    public static float HeadBob
    {
        get => Mathf.Clamp01(PlayerPrefs.GetFloat(BobKey, 1f));
        set { PlayerPrefs.SetFloat(BobKey, Mathf.Clamp01(value)); ApplyCamera(); }
    }

    // Kare sınırı seçenekleri: 0 = dikey eşitleme, sonra FPS sınırları, son = sınırsız
    public static readonly string[] FrameLimitOptions = { "VSync", "30", "60", "120", "144", "Unlimited" };

    public static int FrameLimit
    {
        get => Mathf.Clamp(PlayerPrefs.GetInt(FrameKey, 0), 0, FrameLimitOptions.Length - 1);
        set { PlayerPrefs.SetInt(FrameKey, Mathf.Clamp(value, 0, FrameLimitOptions.Length - 1)); ApplyFrameLimit(); }
    }

    public static void FrameLimitFor(int index, out int vSyncCount, out int targetFrameRate)
    {
        vSyncCount = index == 0 ? 1 : 0;
        int fps;
        targetFrameRate = index > 0 && int.TryParse(FrameLimitOptions[index], out fps) ? fps : -1;
    }

    static void ApplyCamera()
    {
        float fov = Fov;
        foreach (var m in Object.FindObjectsByType<MouseLook>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            var cam = m.GetComponentInChildren<Camera>(true);
            if (cam) cam.fieldOfView = fov;
        }
        float bob = HeadBob;
        foreach (var b in Object.FindObjectsByType<global::HeadBob>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            b.intensity = bob;
    }

    // Kalite seviyesi: 0 Low, 1 Medium, 2 High (Proje Ayarları > Quality sırası). Varsayılan en yüksek.
    const string QualityKey = "Settings.Quality";

    public static int Quality
    {
        get { int max = QualitySettings.names.Length - 1; return Mathf.Clamp(PlayerPrefs.GetInt(QualityKey, max), 0, max); }
        set { PlayerPrefs.SetInt(QualityKey, Mathf.Clamp(value, 0, QualitySettings.names.Length - 1)); ApplyQuality(); }
    }

    // Seviye değişince vSync seviyenin kendi değerine döner; kare sınırı ardından yeniden uygulanır
    static void ApplyQuality()
    {
        if (!Application.isPlaying) return;
        if (QualitySettings.GetQualityLevel() != Quality) QualitySettings.SetQualityLevel(Quality, true);
        ApplyFrameLimit();
    }

    // Editörde uygulanmaz: QualitySettings değişikliği proje ayarlarına yazılırdı
    static void ApplyFrameLimit()
    {
        if (!Application.isPlaying) return;
        FrameLimitFor(FrameLimit, out int vs, out int fps);
        QualitySettings.vSyncCount = vs;
        Application.targetFrameRate = fps;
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
        ApplyCamera();
        ApplyQuality();
        ApplyFrameLimit();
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

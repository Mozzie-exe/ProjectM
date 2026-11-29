using System.Collections;
using UnityEngine;

// Ana menü: Başla / Ayarlar / Çık. Oyunla aynı sahnede durur; Başla'ya basınca parazitle kararır
// ve giriş sinematiğini (araba) başlatır. Görünüm RadioMenuView'da.
[RequireComponent(typeof(RadioMenuView))]
public class MainMenu : MonoBehaviour
{
    public static bool IsOpen { get; private set; }

    [Header("Bağlantılar")]
    public IntroCinematic intro;
    public MenuBackdrop backdrop;

    [Header("Yazılar")]
    public string gameTitle = "";
    public string startLabel = "Start";
    public string settingsLabel = "Settings";
    public string quitLabel = "Quit";

    [Header("Geçiş")]
    public float transitionTime = 1.9f;
    [Range(0f, 1f)] public float ambienceHushInMenu = 0.55f;

    [Header("Müzik")]
    [Tooltip("Menüde döngüyle çalar; Başla'ya basınca geçişle birlikte söner")]
    public AudioClip music;
    [Range(0f, 1f)] public float musicVolume = 0.6f;
    public float musicFadeIn = 3f;
    [Tooltip("Klibin sonu sönerken bir sonraki kopya bu kadar saniye önce baştan başlar (döngüde sessiz boşluk kalmasın)")]
    public float musicLoopOverlap = 3f;
    [Tooltip("Menü açılırken radyo paraziti bu kadar saniye çalar, sonra söner; yalnızca Başla geçişinde tekrar gelir " +
             "(bas ağırlıklı müziğin üstüne binmesin)")]
    public float staticHoldOnOpen = 1.6f;

    RadioMenuView view;
    bool starting;
    readonly AudioSource[] musicSources = new AudioSource[2];
    int musicCurrent;
    float openedAt;
    float leaving;   // 0: menüde, 1: geçiş bitti

    // Çalan kopya klibin son "overlap" saniyesine girdiyse sıradaki kopya baştan başlamalı.
    public static bool MusicLoopDue(float playhead, float clipLength, float overlap)
        => playhead >= clipLength - overlap;

    // Menüde beklerken parazitin düzeyi: açılışta hold süresince tam, sonra sessiz.
    public static float IdleStaticLevel(float sinceOpen, float hold) => sinceOpen < hold ? 1f : 0f;

    // Menü müziğinin çarpanı: açılışta fadeIn sürede 0→1 yumuşak yükselir, çıkarken (leaving 0→1) söner.
    public static float MusicGain(float sinceOpen, float fadeIn, float leaving01)
    {
        float inGain = fadeIn > 0f ? Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(sinceOpen / fadeIn)) : 1f;
        return inGain * (1f - Mathf.Clamp01(leaving01));
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatic() => IsOpen = false;

    void Awake() => IsOpen = true;
    void OnDestroy() => IsOpen = false;

    void Start()
    {
        view = GetComponent<RadioMenuView>();
        // Sinematik yeniden kurulunca (Tools > Intro Cinematic > Build) sahnedeki bağlantı kopabilir: kendin bul
        if (!intro) intro = FindFirstObjectByType<IntroCinematic>(FindObjectsInactive.Include);
        if (!intro) Debug.LogWarning("MainMenu: IntroCinematic bulunamadı, Başla sinematiği başlatamaz.");
        GameSettings.ApplyAll();
        view.Build("MainMenuUI", gameTitle.Length > 0 ? 225f : 250f);
        if (!string.IsNullOrEmpty(gameTitle))
        {
            var title = view.NewText("Title", view.Canvas.transform, gameTitle, 84, new Vector2(160f, 300f));
            title.color = new Color(0.92f, 0.92f, 0.9f);
            title.rectTransform.sizeDelta = new Vector2(1400f, 120f);
        }
        view.AddItem(startLabel, 120f, OnStart);
        view.AddItem(settingsLabel, 50f, () => view.ShowSettings(true));
        view.AddItem(quitLabel, -20f, OnQuit);
        view.ShowSettings(false);

        if (intro != null && intro.ambience != null)
            foreach (var a in intro.ambience) if (a) a.hush = ambienceHushInMenu;
        StartMusic();
        StartCoroutine(FadeFromBlack());
    }

    void StartMusic()
    {
        openedAt = Time.unscaledTime;
        if (!music) return;
        // Klip başta ve sonda kendisi yükselip sönüyor; iki kopya üst üste binerek döner (loop kapalı)
        for (int i = 0; i < musicSources.Length; i++)
        {
            var s = gameObject.AddComponent<AudioSource>();
            s.clip = music;
            s.loop = false;
            s.playOnAwake = false;
            s.spatialBlend = 0f;
            s.volume = 0f;
            s.ignoreListenerPause = true;
            s.outputAudioMixerGroup = GameAudio.Group(AudioChannel.Music);
            musicSources[i] = s;
        }
        musicCurrent = 0;
        musicSources[0].Play();
    }

    void UpdateMusic()
    {
        var cur = musicSources[musicCurrent];
        if (!cur) return;
        if (leaving < 1f && cur.isPlaying && MusicLoopDue(cur.time, music.length, musicLoopOverlap))
        {
            musicCurrent = 1 - musicCurrent;
            musicSources[musicCurrent].time = 0f;
            musicSources[musicCurrent].Play();
        }
        float v = musicVolume * MusicGain(Time.unscaledTime - openedAt, musicFadeIn, leaving);
        foreach (var s in musicSources) if (s) s.volume = v;
    }

    void Update()
    {
        UpdateMusic();

        if (starting || view == null) return;
        view.radio?.SetStaticLevel(IdleStaticLevel(Time.unscaledTime - openedAt, staticHoldOnOpen));
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        if (view.InSettings && (Input.GetKeyDown(KeyCode.Escape) || Input.GetMouseButtonDown(1)))
            view.ShowSettings(false);
    }

    IEnumerator FadeFromBlack()
    {
        float t = 0f;
        while (t < 1.4f)
        {
            t += Time.unscaledDeltaTime;
            view.Black.color = new Color(0f, 0f, 0f, 1f - Mathf.SmoothStep(0f, 1f, t / 1.4f));
            yield return null;
        }
        view.Black.color = Color.clear;
    }

    void OnStart()
    {
        if (starting) return;
        StartCoroutine(StartGame());
    }

    IEnumerator StartGame()
    {
        starting = true;
        view.Busy = true;
        GameSettings.Save();
        view.Root.interactable = false;
        UnityEngine.EventSystems.EventSystem.current?.SetSelectedGameObject(null);
        view.radio?.Transition();
        view.radio?.SetStaticLevel(1.6f);

        float t = 0f;
        while (t < transitionTime)
        {
            t += Time.unscaledDeltaTime;
            float k = t / transitionTime;
            leaving = Mathf.Clamp01(k);
            view.MainList.alpha = 1f - Mathf.Clamp01(k * 1.6f);
            view.Static.SetBoost(Mathf.Sin(k * Mathf.PI) * 0.12f + k * 0.04f);
            view.Black.color = new Color(0f, 0f, 0f, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.35f, 1f, k)));
            yield return null;
        }
        view.Black.color = Color.black;
        leaving = 1f;
        foreach (var s in musicSources) if (s) { s.volume = 0f; s.Stop(); }

        if (backdrop) backdrop.Shutdown();
        view.radio?.CutStatic();   // sinematik başlarken parazit kesilir
        IsOpen = false;
        if (intro) intro.Begin();          // sinematik kendi karartmasından açılır

        yield return new WaitForSecondsRealtime(0.25f);
        Destroy(view.Canvas.gameObject);
        yield return new WaitForSecondsRealtime(2f);
        Destroy(gameObject);
    }

    void OnQuit() => QuitGame();

    public static void QuitGame()
    {
        GameSettings.Save();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}

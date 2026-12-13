using System.Collections;
using UnityEngine;

// Ana menü: Başla (kayıt varsa Devam Et / Yeni Oyun) / Ayarlar / Çık. Oyunla aynı sahnede durur; Başla'ya basınca parazitle kararır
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
    public string quitConfirm = "Quit the game?";
    public string continueLabel = "Continue";
    public string newGameLabel = "New Game";
    public string newGameConfirm = "Start a new game?";
    public string newGameWarning = "Your saved game will be deleted.";

    [Header("Geçiş")]
    public float transitionTime = 1.9f;
    [Range(0f, 1f)] public float ambienceHushInMenu = 0.55f;

    [Header("Müzik")]
    [Tooltip("Menüde döngüyle çalar; Başla'ya basınca geçişle birlikte söner")]
    public AudioClip music;
    [Range(0f, 1f)] public float musicVolume = 0.6f;
    public float musicFadeIn = 3f;
    [Tooltip("Müzik bittikten sonra bu kadar saniye sessizlik, sonra baştan başlar")]
    public float musicLoopGap = 8f;
    [Tooltip("Menü açılırken radyo paraziti bu kadar saniye çalar, sonra söner; yalnızca Başla geçişinde tekrar gelir " +
             "(bas ağırlıklı müziğin üstüne binmesin)")]
    public float staticHoldOnOpen = 1.6f;

    RadioMenuView view;
    bool starting;
    SaveGame.Data save;   // Devam Et'in yükleyeceği kayıt
    AudioSource musicSource;
    float musicEndedAt = -1f;   // -1: çalıyor
    float openedAt;
    float leaving;   // 0: menüde, 1: geçiş bitti

    // Müzik bittikten sonra "gap" saniye sessizlik geçtiyse baştan başlamalı.
    public static bool MusicRestartDue(float silentFor, float gap) => silentFor >= gap;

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

    void Awake()
    {
        IsOpen = true;
        ScreenFade.SetBlack();   // ilk kareden önce: Start'ta yumuşak açılır
    }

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
        save = SaveGame.Read();
        float y = 120f;
        if (save != null)
        {
            view.AddItem(continueLabel, y, OnContinue);
            view.AddItem(newGameLabel, y -= 70f, () => view.Confirm(newGameConfirm, newGameWarning, OnNewGame));
        }
        else view.AddItem(startLabel, y, OnStart);
        view.AddItem(settingsLabel, y -= 70f, () => view.ShowSettings(true));
        view.AddItem(quitLabel, y - 70f, OnQuit);
        view.ShowSettings(false);

        if (intro != null && intro.ambience != null)
            foreach (var a in intro.ambience) if (a) a.hush = ambienceHushInMenu;
        StartMusic();
        ScreenFade.In(1.8f);
    }

    void StartMusic()
    {
        openedAt = Time.unscaledTime;
        if (!music) return;
        // Klip başta ve sonda kendisi yükselip sönüyor; bitince musicLoopGap kadar susup baştan çalar (loop kapalı)
        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.clip = music;
        musicSource.loop = false;
        musicSource.playOnAwake = false;
        musicSource.spatialBlend = 0f;
        musicSource.volume = 0f;
        musicSource.ignoreListenerPause = true;
        musicSource.outputAudioMixerGroup = GameAudio.Group(AudioChannel.Music);
        musicSource.Play();
    }

    void UpdateMusic()
    {
        if (!musicSource) return;
        if (leaving < 1f && !musicSource.isPlaying)
        {
            if (musicEndedAt < 0f) musicEndedAt = Time.unscaledTime;
            if (MusicRestartDue(Time.unscaledTime - musicEndedAt, musicLoopGap))
            {
                musicSource.time = 0f;
                musicSource.Play();
                musicEndedAt = -1f;
            }
        }
        musicSource.volume = musicVolume * MusicGain(Time.unscaledTime - openedAt, musicFadeIn, leaving);
    }

    void Update()
    {
        UpdateMusic();

        if (starting || view == null) return;
        view.radio?.SetStaticLevel(IdleStaticLevel(Time.unscaledTime - openedAt, staticHoldOnOpen));
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        if (view.Busy || !(Input.GetKeyDown(KeyCode.Escape) || Input.GetMouseButtonDown(1))) return;
        if (view.InConfirm) { view.radio?.Click(); view.CancelConfirm(); }
        else if (view.InSettings) view.ShowSettings(false);
    }

    void OnStart()
    {
        if (starting) return;
        StartCoroutine(StartGame(null));
    }

    void OnNewGame()
    {
        SaveGame.Delete();
        OnStart();
    }

    void OnContinue()
    {
        if (starting) return;
        StartCoroutine(StartGame(save));
    }

    // data: yüklenecek kayıt; null ise baştan, giriş sinematiğiyle
    IEnumerator StartGame(SaveGame.Data data)
    {
        starting = true;
        view.Busy = true;
        GameSettings.Save();
        view.Root.interactable = false;
        UnityEngine.EventSystems.EventSystem.current?.SetSelectedGameObject(null);
        view.radio?.Transition();
        view.radio?.SetStaticLevel(1.6f);

        // Yazılar önce söner, sonra görüntü ve bütün sesler birlikte (perde 0.35'te başlar)
        float t = 0f;
        bool closing = false;
        while (!closing || ScreenFade.Level < 1f)
        {
            t += Time.unscaledDeltaTime;
            float k = Mathf.Min(1f, t / transitionTime);
            leaving = k;
            view.MainList.alpha = 1f - Mathf.Clamp01(k * 1.6f);
            view.Static.SetBoost(Mathf.Sin(k * Mathf.PI) * 0.12f + k * 0.04f);
            if (!closing && k >= 0.35f) { closing = true; ScreenFade.Out(transitionTime * 0.65f); }
            yield return null;
        }
        view.Black.color = Color.black;
        leaving = 1f;
        if (musicSource) { musicSource.volume = 0f; musicSource.Stop(); }

        if (backdrop) backdrop.Shutdown();
        view.radio?.CutStatic();   // sinematik başlarken parazit kesilir
        IsOpen = false;
        if (data != null && intro)
        {
            intro.SkipToGame();
            yield return null;             // oyuncu bileşenlerinin Start'ı çalışsın, sonra kayıt üstüne yazılsın
            yield return null;
            SaveGame.Apply(data);
            yield return null;
            ScreenFade.In(2.5f);
        }
        else
        {
            if (intro) intro.Begin();      // görüntüyü sinematik kendi karartmasından açar, ses perdeyle yükselir
            ScreenFade.In(1.5f);
        }

        yield return new WaitForSecondsRealtime(0.25f);
        Destroy(view.Canvas.gameObject);
        yield return new WaitForSecondsRealtime(2f);
        Destroy(gameObject);
    }

    void OnQuit() => view.Confirm(quitConfirm, "", () =>
    {
        view.Busy = true;
        ScreenFade.Quit();
    });
}

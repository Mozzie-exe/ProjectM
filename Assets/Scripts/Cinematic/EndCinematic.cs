using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

// Oyun sonu. Taş oda kapısı ilk açılınca: kısa bakış (cesede), ceset odası müziği, koşu kapanır.
// Cesetle etkileşimde (CorpseInspect) asıl sinematik oynar ve oyun siyah ekranla biter.
// Sahne kurulumu: Tools > End Cinematic > Build (EndCinematicBuilder).
public class EndCinematic : MonoBehaviour, ISaveState
{
    [Header("Level")]
    public Door door;
    [Tooltip("Örtülü ceset; bakış bunun görünür merkezine")]
    public Transform corpse;

    [Header("Oyuncu")]
    public Transform player;
    public Camera playerCamera;

    [Header("Ses")]
    public AudioClip music;
    [Range(0f, 1f)] public float musicVolume = 0.8f;
    public float musicFadeIn = 2f;

    [Header("Sinematik (builder bağlar)")]
    public PlayableDirector director;
    public Transform head;
    public Camera cinematicCamera;
    [Tooltip("Eller, kollar, fener ve kafa; sinematik başlayana kadar gizli")]
    public GameObject rig;
    [Tooltip("Sinematik zamanı (sn)")]
    public float hushAt = 13f, blackAt = 16.9f, endAt = 24.5f, creakAt = 15f;
    [Tooltip("Tam ekran siyah (Canvas altında, başta kapalı)")]
    public Image black;
    [Tooltip("Dolabın arkasında sönük ışık; korkuluğun ardından gelir")]
    public Light backLight;
    public float backLightIntensity = 150f;

    [Header("Korkuluk")]
    [Tooltip("Wayne'in arkasında; showScarecrowAt'a kadar kapalı, lungeAt–blackAt arası kameraya atılır")]
    public Transform scarecrow;
    [Tooltip("Atılmanın sonunda korkuluğun konumu (dünya): yüzü kameraya değer")]
    public Vector3 scarecrowHit;
    public float showScarecrowAt = 15f, flickerAt = 18f, lungeAt = 18.3f;
    [Tooltip("Sinematik fenerin ışıkları; flickerAt'ta iki kez söner")]
    public Light[] flashLights;

    [Header("Telefon konuşması")]
    [Tooltip("Altyazı (Canvas altında, siyahın üstünde)")]
    public Text subtitleText;
    public SubtitleLine[] subtitles;
    [Tooltip("Konuşma boyunca ceset odası müziğinin çarpanı")]
    [Range(0f, 1f)] public float musicDuck = 0.35f;

    public bool DoorLookDone { get; private set; }
    public bool Started { get; private set; }

    // Sinematik bitti (siyah ekran, sessizlik). Credits ekranı buna bağlanacak.
    public event System.Action Ended;

    Vector3 startPos;
    Quaternion startRot;
    bool blendDone, hushed, blacked, cinematicMuted, ended;

    AudioSource musicSource;
    bool doorTriggered, looking;
    float lookClock, musicClock = -1f;
    Quaternion lookFrom;

    Vector3 scarecrowRest;
    bool scarecrowRestSaved;

    void Awake()
    {
        musicSource = MakeSource(music, AudioChannel.Music);
        if (rig) rig.SetActive(false);
        if (backLight) backLight.enabled = false;
        SaveScarecrowRest();
        if (scarecrow) scarecrow.gameObject.SetActive(false);
        SetSubtitleAlpha(0f);
    }

    void SaveScarecrowRest()
    {
        if (!scarecrow || scarecrowRestSaved) return;
        scarecrowRest = scarecrow.position;
        scarecrowRestSaved = true;
    }

    // Korkuluk gıcırtıdan sonra arkada belirir, atılmada kameraya gelir (editörde kare kontrolü için de çağrılır)
    public void ApplyScarecrow(float t)
    {
        if (!scarecrow) return;
        SaveScarecrowRest();
        bool show = t >= showScarecrowAt;
        if (scarecrow.gameObject.activeSelf != show) scarecrow.gameObject.SetActive(show);
        scarecrow.position = Vector3.Lerp(scarecrowRest, scarecrowHit, EndCinematicMath.LungeProgress(t, lungeAt, blackAt));
    }

    // Fener duraksamadan sonra iki kez söner/yanar
    public void ApplyFlashlight(float t)
    {
        if (flashLights == null) return;
        bool on = EndCinematicMath.FlashlightOn(t, flickerAt);
        foreach (var l in flashLights)
            if (l) l.enabled = on;
    }

    // Editörde kare kontrolünden sonra korkuluğu ve feneri eski hâline getirmek için
    public void ResetScarecrow()
    {
        ApplyFlashlight(flickerAt - 1f);
        if (!scarecrow || !scarecrowRestSaved) return;
        scarecrow.position = scarecrowRest;
        scarecrow.gameObject.SetActive(false);
        scarecrowRestSaved = false;
    }

    // Arka ışık kamera geçişiyle birlikte yavaşça yanar (editörde kare kontrolü için de çağrılır)
    public void ApplyBackLight(float t)
    {
        if (!backLight) return;
        backLight.enabled = true;
        backLight.intensity = backLightIntensity * EndCinematicMath.StartBlend(t);
    }

    AudioSource MakeSource(AudioClip clip, AudioChannel ch)
    {
        var s = gameObject.AddComponent<AudioSource>();
        s.clip = clip;
        s.loop = true;
        s.playOnAwake = false;
        s.spatialBlend = 0f;
        s.volume = 0f;
        s.outputAudioMixerGroup = GameAudio.Group(ch);
        return s;
    }

    public Vector3 CorpseCenter
    {
        get
        {
            bool any = false;
            var b = new Bounds(corpse.position, Vector3.zero);
            foreach (var r in corpse.GetComponentsInChildren<Renderer>())
            {
                if (!any) { b = r.bounds; any = true; }
                else b.Encapsulate(r.bounds);
            }
            return b.center;
        }
    }

    void Update()
    {
        if (!doorTriggered && door && door.IsOpen) TriggerDoor();

        if (looking) UpdateDoorLook();

        if (musicClock >= 0f && !Started)
        {
            musicClock += Time.deltaTime;
            musicSource.volume = musicVolume * Mathf.Clamp01(musicClock / Mathf.Max(0.01f, musicFadeIn));
        }
    }

    void TriggerDoor()
    {
        EnterRoom();
        SaveGame.Request();

        PlayerControlLock.Push();
        // Kontrol kilidi imleci açar; bakış sırasında görünmesin
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        lookFrom = playerCamera.transform.localRotation;
        lookClock = 0f;
        looking = true;
    }

    void EnterRoom()
    {
        doorTriggered = true;
        foreach (var pm in FindObjectsByType<PlayerMovement>())
            pm.sprintAllowed = false;

        musicClock = 0f;
        if (music) musicSource.Play();
    }

    // Taş oda açılmışsa: müzik ve yürüme kuralı geri gelir, cesede bakış tekrarlanmaz
    public string SaveState() => doorTriggered ? "1" : null;
    public void LoadState(string state)
    {
        EnterRoom();
        DoorLookDone = true;
    }

    void UpdateDoorLook()
    {
        lookClock += Time.deltaTime;
        var cam = playerCamera.transform;
        if (lookClock >= EndCinematicMath.DoorLookDuration)
        {
            cam.localRotation = lookFrom;   // MouseLook'un iç açısıyla aynı kalsın
            looking = false;
            DoorLookDone = true;
            PlayerControlLock.Pop();
            return;
        }
        var worldTo = Quaternion.LookRotation(CorpseCenter - cam.position, Vector3.up);
        var parentRot = cam.parent ? cam.parent.rotation : Quaternion.identity;
        var localTo = Quaternion.Inverse(parentRot) * worldTo;
        cam.localRotation = Quaternion.Slerp(lookFrom, localTo, EndCinematicMath.DoorLookWeight(lookClock));
    }

    // ------------------------------------------------------------------ asıl sinematik (CorpseInspect başlatır)
    public void BeginMain()
    {
        if (Started) return;
        Started = true;

        PlayerControlLock.Push();   // bir daha açılmaz: oyun burada biter
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // Geçiş oyuncunun o anki bakışından başlar (eğilmiş, yan bakıyor olabilir)
        var pc = playerCamera.transform;
        startPos = pc.position;
        startRot = pc.rotation;

        // Aynı ayarlar (render texture, post-process) korunsun diye oyuncu kamerasını kopyala
        cinematicCamera.CopyFrom(playerCamera);
        var src = playerCamera.GetUniversalAdditionalCameraData();
        var dst = cinematicCamera.GetUniversalAdditionalCameraData();
        dst.renderPostProcessing = src.renderPostProcessing;
        dst.antialiasing = src.antialiasing;
        dst.renderShadows = src.renderShadows;
        cinematicCamera.nearClipPlane = 0.05f;   // eller kesilmesin
        cinematicCamera.transform.SetPositionAndRotation(startPos, startRot);

        // Oyuncu kamerası objesi kapanır: fener modeli ve ışığı, dinleyici, etkileşim yazısı da gider.
        // Sinematiğin feneri pil ve aç/kapa durumundan bağımsız hep yanar (Rig/HandR/FlashR/Beam).
        playerCamera.gameObject.SetActive(false);
        var listener = cinematicCamera.GetComponent<AudioListener>();
        if (!listener) listener = cinematicCamera.gameObject.AddComponent<AudioListener>();
        listener.enabled = true;
        cinematicCamera.enabled = true;
        if (rig) rig.SetActive(true);

        musicSource.volume *= musicDuck;   // konuşma duyulsun
        director.time = 0;
        director.Play();
    }

    void LateUpdate()
    {
        if (!Started) return;
        float t = (float)director.time;
        ApplyScarecrow(t);
        ApplyFlashlight(t);
        ApplyBackLight(t);

        var cam = cinematicCamera.transform;
        if (t < EndCinematicMath.StartBlendDuration)
        {
            float w = EndCinematicMath.StartBlend(t);
            cam.SetPositionAndRotation(Vector3.Lerp(startPos, head.position, w), Quaternion.Slerp(startRot, head.rotation, w));
        }
        else if (!blendDone)
        {
            cam.localPosition = Vector3.zero;
            cam.localRotation = Quaternion.identity;
            blendDone = true;
        }

        ShowSubtitle(t);
        if (!hushed && t >= hushAt) Hush();
        if (!blacked && t >= blackAt) Black();
        // Siyahtan sonra çarpma ve çınlama duyulur; Cinematic kanalı ancak sonda susar
        if (!cinematicMuted && t >= endAt - 0.001f)
        {
            cinematicMuted = true;
            Mute(AudioChannel.Cinematic);
        }
        if (!ended && t >= endAt - 0.001f)
        {
            ended = true;
            director.Pause();
            SetSubtitleAlpha(0f);
            Ended?.Invoke();
        }
    }

    // Her şey susar; yalnızca Cinematic kanalı (gıcırtı, korkuluk sesleri, hat) açık kalır.
    // Susturma GameAudioSettings.SetMuted ile: Ayarlar'da ses değişse bile susturulmuş kanal açılmaz.
    void Hush()
    {
        hushed = true;
        foreach (var ch in EndCinematicMath.HushChannels) Mute(ch);
        musicSource.Stop();
        // SFX grubu kısılamaz (Cinematic onun altında); o gruptaki kaynaklar tek tek susar
        var sfx = GameAudio.Group(AudioChannel.SFX);
        if (sfx)
            foreach (var a in FindObjectsByType<AudioSource>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                if (a.outputAudioMixerGroup == sfx) a.mute = true;
    }

    void Mute(AudioChannel id)
    {
        var s = GameAudio.Settings;
        if (s) s.SetMuted(id, true);
    }

    void Black()
    {
        blacked = true;
        if (!black) return;
        black.transform.SetAsLastSibling();
        if (subtitleText) subtitleText.transform.SetAsLastSibling();   // R6–R7 altyazısı siyahın üstünde
        black.color = Color.black;
        black.enabled = true;
    }

    void ShowSubtitle(float t)
    {
        if (!subtitleText) return;
        int i = Subtitles.ShownIndex(subtitles, t, GameSettings.Subtitles);
        if (i < 0) { SetSubtitleAlpha(0f); return; }
        subtitleText.text = Loc.T(subtitles[i].text);
        SetSubtitleAlpha(Subtitles.Alpha(subtitles[i], t));
    }

    void SetSubtitleAlpha(float a)
    {
        if (!subtitleText) return;
        var c = subtitleText.color;
        c.a = a;
        subtitleText.color = c;
        subtitleText.enabled = a > 0.001f;
    }
}

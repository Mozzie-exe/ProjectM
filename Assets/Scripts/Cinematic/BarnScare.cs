using System.Collections;
using UnityEngine;

// Ahır gerilim olayı: sürgülü kapı açıldıktan sonra oyuncu ahırın ön bölümündeyken bir kere oynar.
// Bekleyiş (samanlıkta oyuncuyla ilerleyen adımlar, sonra sessizlik; BarnBuildup) → gıcırtı → kamera samanlık
// kenarına çekilir → balyalar devrilip önüne düşer → kamera arkadaki korkuluğa kayar → kalp atışı → kontrol geri
// gelir → korkuluk oyuncu bakmayınca kaybolur, samanlıktan birkaç tek gıcırtı. Zamanlar BarnScareMath'te.
// 8 Aralık: bekleyişte ahşap adım öbekleri ve yükselen uğultu, sessizlikte kısık kalp atışı, korkuluk belirirken
// kalın vurgu, balyalardan sonra samanlıkta kaçan adımlar; korkuluk 2.3 sn ekranda.
// Kurulum: Tools > Level > Build Barn Scare (BarnScareBuilder).
public class BarnScare : MonoBehaviour, ISaveState
{
    public SlidingDoor door;
    public Vector3 areaSize = new Vector3(3f, 3f, 4f);   // yerel ölçüde tetik alanı
    public Vector3 areaCenter = Vector3.zero;

    [Header("Kadraj")]
    public Transform lookTarget;                         // kameranın çekileceği nokta (samanlık kenarı)

    [Header("Balyalar")]
    public Transform[] bales;
    public float[] baleHeights;                          // her balyanın düşeceği yükseklik
    public float[] baleSpins;                            // yere inene kadar toplam dönüş (derece); yoksa 90
    public Vector3 tipAxis = Vector3.forward;            // devrilme ekseni (dünya, samanlık kenarına paralel)
    public Vector3 outward = Vector3.right;              // kenardan koridora doğru (dünya)
    public float outwardReach = 1.2f;                    // devrilirken kenardan dışarı taşma
    public ParticleSystem dust;

    [Header("Ses")]
    public AudioClip creak;
    public AudioClip baleThud;
    public AudioClip[] baleThuds;                        // balya başına ayrı darbe (boşsa Resources/Barn karton düşmeleri)
    public AudioClip heartbeat;
    public AudioClip whisper;                            // Wayne fısıldar (kalp atışından sonra)
    public string whisperLine = "...Kim var orada?";
    public AudioClip woodSteps;
    [Range(0f, 1f)] public float heartVolume = 0.7f;

    [Header("v2: bekleyiş ve korkuluk")]
    public IndoorZone barnZone;                          // ahırın içi (bekleyiş burada sayar; yoksa ön bölüm)
    public GameObject scarecrow;                         // samanlıktaki korkuluk kopyası (başta gizli)
    public Transform crowFocus;                          // kameranın korkulukta baktığı nokta
    public Vector3 loftEdgeA, loftEdgeB;                 // samanlık kenarı (bekleyiş adımları bu çizgide)
    public AudioClip[] loftSteps;                        // bekleyişte yavaş adım öbekleri (yoksa creak)
    public AudioClip rustle;                             // korkuluk kaybolurken saman hışırtısı
    public AudioClip[] afterCreaks;                      // sonrası tek gıcırtılar (yoksa creak)

    [Header("Gerilim (8 Aralık)")]
    public AudioClip[] stepClips;                        // samanlıktaki adımlar (boşsa Resources/Footsteps_Ev)
    public AudioClip drone;                              // bekleyiş uğultusu (boşsa Korku/Ugultu/Ugultu_Derin)
    public AudioClip stinger;                            // korkuluk belirirken vurgu (boşsa Korku_Vurgu_Cok_Bas)
    [Range(0f, 1f)] public float stingerVolume = 0.8f;

    public static AudioClip[] DefaultStepClips() => Resources.LoadAll<AudioClip>("Footsteps_Ev");
    public static AudioClip DefaultDrone() => Resources.Load<AudioClip>("Korku/Ugultu/Ugultu_Derin");
    public static AudioClip DefaultStinger() => Resources.Load<AudioClip>("Korku/Ani/Korku_Vurgu_Cok_Bas");

    public bool Fired { get; private set; }

    Transform player;
    Camera playerCam;
    Vector3[] baleStart;
    Quaternion[] baleRot;
    readonly BarnBuildup buildup = new BarnBuildup();
    Vector3 lastPos;
    bool hasLast, releasedOnce;
    float releasedAt;
    int afterPlayed;
    float firedAt = -1f;
    AudioSource droneSrc, heartSrc;

    void Awake()
    {
        if (rustle == null) rustle = Resources.Load<AudioClip>("Rustle/Hisirti");
        if (stepClips == null || stepClips.Length == 0) stepClips = DefaultStepClips();
        if (drone == null) drone = DefaultDrone();
        if (stinger == null) stinger = DefaultStinger();
        if (baleThuds == null || baleThuds.Length == 0) baleThuds = Resources.LoadAll<AudioClip>("Barn");
        if (scarecrow != null) scarecrow.SetActive(false);
        int n = bales != null ? bales.Length : 0;
        baleStart = new Vector3[n];
        baleRot = new Quaternion[n];
        for (int i = 0; i < n; i++)
        {
            baleStart[i] = bales[i].position;
            baleRot[i] = bales[i].rotation;
            SetColliders(bales[i], false);   // düşerken oyuncuyu itmesin
        }
    }

    void Update()
    {
        if (door == null) return;
        if (player == null)
        {
            if (PlayerInventory.Instance == null) return;
            player = PlayerInventory.Instance.transform;
        }
        bool inside = Inside(player.position);   // ön bölüm: balyalar ve korkuluk buradan görünüyor
        bool inBarn = inside || (barnZone != null
                      && (barnZone.ClosestPoint(player.position) - player.position).sqrMagnitude < 0.01f);

        UpdateTension();

        if (!Fired)
        {
            // Bekleyiş: ahırın her yerinde samanlıkta oyuncuyla ilerleyen adımlar, sonra sessizlik; olay oyuncu ön
            // bölüme gelince
            Vector3 flat = player.position; flat.y = 0f;
            float moved = hasLast ? Vector3.Distance(flat, lastPos) : 0f;
            lastPos = flat; hasLast = true;
            var e = buildup.Tick(Time.deltaTime, door.IsOpen, inBarn, inside, moved);
            if (e == BarnBuildup.Event.Steps) StartCoroutine(LoftSteps());
            else if (e == BarnBuildup.Event.Fire) StartCoroutine(Run());
            return;
        }
        if (!releasedOnce) return;

        // Sonrası: korkuluk oyuncu bakmayınca kaybolur, samanlıktan birkaç tek gıcırtı
        if (scarecrow != null && scarecrow.activeSelf) CheckVanish(inBarn);
        if (BarnScareMath.AfterCreakDue(Time.time - releasedAt, afterPlayed))
        {
            afterPlayed++;
            if (inBarn) PlayLoft(Pick(afterCreaks), 0.7f);
        }
    }

    bool Inside(Vector3 pos)
    {
        Vector3 p = transform.InverseTransformPoint(pos) - areaCenter;
        return Mathf.Abs(p.x) < areaSize.x * 0.5f && Mathf.Abs(p.y) < areaSize.y * 0.5f && Mathf.Abs(p.z) < areaSize.z * 0.5f;
    }

    AudioClip Pick(AudioClip[] clips)
    {
        if (clips != null && clips.Length > 0)
        {
            var c = clips[Random.Range(0, clips.Length)];
            if (c != null) return c;
        }
        return creak;
    }

    void PlayLoft(AudioClip clip, float volume)
    {
        if (clip == null) return;
        GameAudio.PlayAt(clip, LoftPoint(), volume, AudioChannel.SFX, 40f, 3f, false);
    }

    void CheckVanish(bool inside)
    {
        // Oyuncu kamerası MainCamera etiketli değil; Camera.main boş döner, kamerayı MouseLook'tan al
        if (playerCam == null)
        {
            var ml = FindAnyObjectByType<MouseLook>();
            if (ml != null) playerCam = ml.GetComponentInChildren<Camera>();
        }
        var cam = playerCam;
        if (cam == null) return;
        Vector3 c = cam.transform.position;
        Vector3 f = crowFocus != null ? crowFocus.position : scarecrow.transform.position;
        float angle = Vector3.Angle(cam.transform.forward, f - c);
        float half = Mathf.Atan(Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad) * cam.aspect) * Mathf.Rad2Deg;
        // Bu olayın kendi objeleri (balyalar) engel sayılmaz; samanlık zemini ve duvarlar sayılır
        bool blocked = Physics.Linecast(c, f, out RaycastHit hit, ~0, QueryTriggerInteraction.Ignore)
                       && !hit.transform.IsChildOf(transform);
        if (!BarnScareMath.ShouldVanish(angle, half, blocked, inside)) return;
        scarecrow.SetActive(false);
        if (rustle != null) GameAudio.PlayAt(rustle, f, 0.8f, AudioChannel.SFX, 30f, 2f, false);
    }

    void MarkReleased()
    {
        if (releasedOnce) return;
        releasedOnce = true;
        releasedAt = Time.time;
        SaveGame.Request();
    }

    // Balyayı devrilmesinden tl sn sonraki yerine koyar; yere indiyse true
    bool PoseBale(int i, float tl)
    {
        float h = baleHeights != null && i < baleHeights.Length ? baleHeights[i] : 0f;
        float ang = BarnScareMath.TipAngle(tl);
        float drop = BarnScareMath.FallDrop(tl, h);
        // Devrildikten sonra düşerken dönmeye devam eder, yere yatık iner
        float spin = baleSpins != null && i < baleSpins.Length ? baleSpins[i] : 90f;
        float frac = h > 0f ? drop / h : 1f;
        bales[i].rotation = Quaternion.AngleAxis(ang + (spin - 90f) * frac, tipAxis.normalized) * baleRot[i];
        bales[i].position = baleStart[i] + outward.normalized * (outwardReach * ang / 90f) + Vector3.down * drop;
        return drop >= h - 1e-4f && tl > BarnScareMath.TipDuration;
    }

    // Olay geçmişse: balyalar yerde, korkuluk gitmiş, sonraki gıcırtılar da çalmış sayılır
    public string SaveState() => Fired ? "1" : null;
    public void LoadState(string state)
    {
        Fired = releasedOnce = true;
        afterPlayed = int.MaxValue;
        if (scarecrow != null) scarecrow.SetActive(false);
        for (int i = 0; i < baleStart.Length; i++)
        {
            PoseBale(i, 60f);
            SetColliders(bales[i], true);
        }
    }

    // Bekleyiş uğultusu ve kalp atışı: her karede hedef seviyeye yumuşakça gider (BarnScareMath.DroneGain/HeartGain)
    void UpdateTension()
    {
        float tScare = firedAt >= 0f ? Time.time - firedAt : -1f;
        float droneT = Fired ? 0f : BarnScareMath.DroneGain(buildup.Elapsed, buildup.IsSilent);
        float heartT = heartVolume * BarnScareMath.HeartGain(buildup.IsSilent, tScare);
        // Uğultu yavaş yükselir, sessizlikte hızla kesilir; kalp atışı patlamada hızla yükselir
        Fade(ref droneSrc, drone, droneT, droneT > 0f ? 0.15f : 1.2f);
        Fade(ref heartSrc, heartbeat, heartT, heartT > (heartSrc != null ? heartSrc.volume : 0f) ? 1.2f : 0.4f);
    }

    void Fade(ref AudioSource src, AudioClip clip, float target, float rate)
    {
        if (clip == null) return;
        if (src == null)
        {
            if (target <= 0f) return;
            src = gameObject.AddComponent<AudioSource>();
            src.outputAudioMixerGroup = GameAudio.Group(AudioChannel.SFX);
            src.spatialBlend = 0f;
            src.playOnAwake = false;
            src.loop = true;
            src.clip = clip;
            src.volume = 0f;
            src.Play();
        }
        src.volume = Mathf.MoveTowards(src.volume, target, rate * Time.deltaTime);
        if (target <= 0f && src.volume <= 0f)
        {
            Destroy(src);
            src = null;
        }
    }

    // Bekleyiş: samanlıkta oyuncuyla birlikte ilerleyen 2–3 yavaş ahşap adım; arada bir tahta gıcırtısı
    IEnumerator LoftSteps()
    {
        int n = Random.Range(2, BarnScareMath.LoftStepCount + 1);
        for (int i = 0; i < n; i++)
        {
            var clip = stepClips != null && stepClips.Length > 0 ? stepClips[Random.Range(0, stepClips.Length)] : null;
            if (clip != null && player != null)
                GameAudio.PlayAt(clip, LoftPoint(), 0.6f - i * 0.08f, AudioChannel.SFX, 40f, 3f, false, Random.Range(0.85f, 0.95f));
            yield return new WaitForSeconds(BarnScareMath.LoftStepGap);
        }
        if (Random.value < 0.4f) PlayLoft(Pick(loftSteps), 0.35f);
    }

    // Balyalardan sonra: samanlıkta biri hızla uzaklaşır (woodSteps atanmadıysa ahşap adımlardan)
    IEnumerator RunAway()
    {
        if (stepClips == null || stepClips.Length == 0) yield break;
        Vector3 from = lookTarget != null ? lookTarget.position : transform.position;
        Vector3 to = from;
        if (loftEdgeA != loftEdgeB)
            to = (loftEdgeA - from).sqrMagnitude > (loftEdgeB - from).sqrMagnitude ? loftEdgeA : loftEdgeB;
        for (int i = 0; i < BarnScareMath.RunAwaySteps; i++)
        {
            float k = i / (float)(BarnScareMath.RunAwaySteps - 1);
            var clip = stepClips[Random.Range(0, stepClips.Length)];
            GameAudio.PlayAt(clip, Vector3.Lerp(from, to, k), Mathf.Lerp(0.8f, 0.35f, k), AudioChannel.SFX, 40f, 3f, false,
                             Random.Range(1f, 1.1f));
            yield return new WaitForSeconds(BarnScareMath.RunAwayGap);
        }
    }

    Vector3 LoftPoint() => loftEdgeA != loftEdgeB
        ? BarnScareMath.StepsPoint(player.position, loftEdgeA, loftEdgeB, transform.forward, 3f)
        : (lookTarget != null ? lookTarget.position : transform.position);

    IEnumerator Run()
    {
        Fired = true;
        firedAt = Time.time;
        var look = FindAnyObjectByType<MouseLook>();
        Transform holder = look != null ? look.transform : null;
        Transform body = look != null ? look.playerBody : null;

        if (creak != null && lookTarget != null)
            GameAudio.PlayAt(creak, lookTarget.position, 1f, AudioChannel.SFX, 40f, 3f, false);

        int n = bales != null ? bales.Length : 0;
        var landed = new bool[n];
        bool locked = false, released = false, stingerDone = false, whisperDone = false, stepsDone = false, crowShown = false;
        float yaw0 = 0f, pitch0 = 0f, yawT = 0f, pitchT = 0f;
        float t = 0f;

        while (!released || !AllTrue(landed))
        {
            t += Time.deltaTime;

            // Kamera çekişi
            if (!locked && !released && t >= BarnScareMath.T_Pull && holder != null && body != null)
            {
                PlayerControlLock.Push();
                Cursor.lockState = CursorLockMode.Locked;   // Push imleci açar; bu olayda görünmesin
                Cursor.visible = false;
                locked = true;
                yaw0 = body.eulerAngles.y;
                pitch0 = look.Pitch;
            }
            if (locked)
            {
                // Hedef: önce balyalar, sonra korkuluğa doğru kayar
                Vector3 baleP = lookTarget != null ? lookTarget.position : holder.position + body.forward;
                Vector3 crowP = crowFocus != null ? crowFocus.position : baleP;
                Vector3 d = Vector3.Lerp(baleP, crowP, BarnScareMath.CrowWeight(t)) - holder.position;
                yawT = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
                pitchT = Mathf.Clamp(-Mathf.Atan2(d.y, new Vector2(d.x, d.z).magnitude) * Mathf.Rad2Deg, -80f, 80f);
                float w = BarnScareMath.LookWeight(t);
                if (t < BarnScareMath.T_Release)
                {
                    body.rotation = Quaternion.Euler(0f, Mathf.LerpAngle(yaw0, yawT, w), 0f);
                    holder.localRotation = Quaternion.Euler(Mathf.LerpAngle(pitch0, pitchT, w), 0f, 0f);
                }
                else
                {
                    look.Pitch = Mathf.DeltaAngle(0f, holder.localEulerAngles.x);
                    PlayerControlLock.Pop();
                    locked = false;
                    released = true;
                    MarkReleased();
                }
            }
            else if (t >= BarnScareMath.T_Release) { released = true; MarkReleased(); }   // oyuncu/kamera bulunamadıysa

            // Korkuluk balyalar düşerken (toz onu örterken) belirir
            if (!crowShown && t >= BarnScareMath.T_Crow)
            {
                crowShown = true;
                if (scarecrow != null) scarecrow.SetActive(true);
            }

            // Balyalar
            for (int i = 0; i < n; i++)
            {
                if (landed[i]) continue;
                float tl = t - (BarnScareMath.T_Bales + i * BarnScareMath.BaleStagger);
                if (tl <= 0f) continue;
                if (PoseBale(i, tl))
                {
                    landed[i] = true;
                    SetColliders(bales[i], true);
                    var thud = baleThuds != null && baleThuds.Length > 0 ? baleThuds[i % baleThuds.Length] : baleThud;
                    if (thud != null) GameAudio.PlayAt(thud, bales[i].position, BarnScareMath.BaleThudVolume(i), AudioChannel.SFX, 40f, 3f, false);
                    if (dust != null) { dust.transform.position = bales[i].position; dust.Emit(25); }
                }
            }

            // Korkuluk belirirken kalın vurgu
            if (!stingerDone && t >= BarnScareMath.T_Stinger)
            {
                stingerDone = true;
                CameraFeel.Shake(CameraFeelMath.StingerShake, CameraFeelMath.StingerShakeDuration);
                if (stinger != null)
                {
                    Vector3 sp = crowFocus != null ? crowFocus.position : (lookTarget != null ? lookTarget.position : transform.position);
                    GameAudio.PlayAt(stinger, sp, stingerVolume, AudioChannel.SFX, 60f, 8f, false);
                }
            }

            // Samanlıkta biri var: görünmez, yalnızca uzaklaşan ayak sesi
            if (!stepsDone && t >= BarnScareMath.T_Steps)
            {
                stepsDone = true;
                if (woodSteps != null && lookTarget != null)
                    GameAudio.PlayAt(woodSteps, lookTarget.position, 0.9f, AudioChannel.SFX, 40f, 3f, false);
                else StartCoroutine(RunAway());
            }
            // Kalp atışı UpdateTension'da (sessizlikte kısık başlar, balyalarla yükselir)

            // Wayne'in fısıltısı (2D, altyazı olarak HUD'da)
            if (!whisperDone && t >= BarnScareMath.T_Whisper)
            {
                whisperDone = true;
                if (whisper != null)
                {
                    var ws = gameObject.AddComponent<AudioSource>();
                    ws.outputAudioMixerGroup = GameAudio.Group(AudioChannel.SFX);
                    ws.spatialBlend = 0f;
                    ws.playOnAwake = false;
                    ws.PlayOneShot(whisper, 0.9f);
                    Destroy(ws, whisper.length + 0.1f);
                }
                if (!string.IsNullOrEmpty(whisperLine) && GameSettings.Subtitles) HudMessage.Show(Loc.T(whisperLine), 2f);
            }

            yield return null;
        }
    }

    static bool AllTrue(bool[] a) { foreach (var b in a) if (!b) return false; return true; }

    static void SetColliders(Transform t, bool on)
    {
        foreach (var c in t.GetComponentsInChildren<Collider>()) c.enabled = on;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.color = new Color(1f, 0.2f, 0.2f, 0.35f);
        Gizmos.DrawCube(areaCenter, areaSize);
    }
}

using System.Collections;
using UnityEngine;

// Ahır gerilim olayı: sürgülü kapı açıldıktan sonra oyuncu ahırın ön bölümündeyken bir kere oynar.
// Bekleyiş (samanlıkta oyuncuyla ilerleyen adımlar, sonra sessizlik; BarnBuildup) → gıcırtı → kamera samanlık
// kenarına çekilir → balyalar devrilip önüne düşer → kamera arkadaki korkuluğa kayar → kalp atışı → kontrol geri
// gelir → korkuluk oyuncu bakmayınca kaybolur, samanlıktan birkaç tek gıcırtı. Zamanlar BarnScareMath'te.
// Kurulum: Tools > Level > Build Barn Scare (BarnScareBuilder).
public class BarnScare : MonoBehaviour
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

    void Awake()
    {
        if (rustle == null) rustle = Resources.Load<AudioClip>("Rustle/Hisirti");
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

        if (!Fired)
        {
            // Bekleyiş: ahırın her yerinde samanlıkta oyuncuyla ilerleyen adımlar, sonra sessizlik; olay oyuncu ön
            // bölüme gelince
            Vector3 flat = player.position; flat.y = 0f;
            float moved = hasLast ? Vector3.Distance(flat, lastPos) : 0f;
            lastPos = flat; hasLast = true;
            var e = buildup.Tick(Time.deltaTime, door.IsOpen, inBarn, inside, moved);
            if (e == BarnBuildup.Event.Steps) PlayLoft(Pick(loftSteps), 0.8f);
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
        Vector3 pos = loftEdgeA != loftEdgeB
            ? BarnScareMath.StepsPoint(player.position, loftEdgeA, loftEdgeB, transform.forward, 3f)
            : (lookTarget != null ? lookTarget.position : transform.position);
        GameAudio.PlayAt(clip, pos, volume, AudioChannel.SFX, 40f, 3f, false);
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
    }

    IEnumerator Run()
    {
        Fired = true;
        var look = FindAnyObjectByType<MouseLook>();
        Transform holder = look != null ? look.transform : null;
        Transform body = look != null ? look.playerBody : null;
        var camT = holder != null ? holder.GetComponentInChildren<Camera>()?.transform : null;
        Vector3 camBase = camT != null ? camT.localPosition : Vector3.zero;

        if (creak != null && lookTarget != null)
            GameAudio.PlayAt(creak, lookTarget.position, 1f, AudioChannel.SFX, 40f, 3f, false);

        int n = bales != null ? bales.Length : 0;
        var landed = new bool[n];
        bool locked = false, released = false, heartDone = false, whisperDone = false, stepsDone = false, crowShown = false;
        float yaw0 = 0f, pitch0 = 0f, yawT = 0f, pitchT = 0f;
        float shake = 0f;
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
                float h = baleHeights != null && i < baleHeights.Length ? baleHeights[i] : 0f;
                float ang = BarnScareMath.TipAngle(tl);
                float drop = BarnScareMath.FallDrop(tl, h);
                // Devrildikten sonra düşerken dönmeye devam eder, yere yatık iner
                float spin = baleSpins != null && i < baleSpins.Length ? baleSpins[i] : 90f;
                float frac = h > 0f ? drop / h : 1f;
                bales[i].rotation = Quaternion.AngleAxis(ang + (spin - 90f) * frac, tipAxis.normalized) * baleRot[i];
                bales[i].position = baleStart[i] + outward.normalized * (outwardReach * ang / 90f) + Vector3.down * drop;
                if (drop >= h - 1e-4f && tl > BarnScareMath.TipDuration)
                {
                    landed[i] = true;
                    SetColliders(bales[i], true);
                    var thud = baleThuds != null && baleThuds.Length > 0 ? baleThuds[i % baleThuds.Length] : baleThud;
                    if (thud != null) GameAudio.PlayAt(thud, bales[i].position, BarnScareMath.BaleThudVolume(i), AudioChannel.SFX, 40f, 3f, false);
                    if (dust != null) { dust.transform.position = bales[i].position; dust.Emit(25); }
                    shake = 0.25f;
                }
            }

            // Kamerada küçük sarsıntı
            if (camT != null)
            {
                if (shake > 0f)
                {
                    shake -= Time.deltaTime;
                    camT.localPosition = camBase + Random.insideUnitSphere * (0.05f * Mathf.Clamp01(shake / 0.25f));
                }
                else camT.localPosition = camBase;
            }

            // Samanlıkta biri var: görünmez, yalnızca ayak sesi (ses atanırsa)
            if (!stepsDone && t >= BarnScareMath.T_Steps)
            {
                stepsDone = true;
                if (woodSteps != null && lookTarget != null)
                    GameAudio.PlayAt(woodSteps, lookTarget.position, 0.9f, AudioChannel.SFX, 40f, 3f, false);
            }

            // Kalp atışı
            if (!heartDone && t >= BarnScareMath.T_Heart)
            {
                heartDone = true;
                StartCoroutine(Heartbeat());
            }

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
        if (camT != null) camT.localPosition = camBase;
    }

    IEnumerator Heartbeat()
    {
        var src = gameObject.AddComponent<AudioSource>();
        src.outputAudioMixerGroup = GameAudio.Group(AudioChannel.SFX);
        src.spatialBlend = 0f;
        src.playOnAwake = false;
        if (heartbeat == null) yield break;

        src.clip = heartbeat;
        src.loop = true;
        src.volume = heartVolume;
        src.Play();
        const float hold = 1.5f, fade = 3f;
        float t = 0f;
        while (t < hold + fade)
        {
            t += Time.deltaTime;
            src.volume = heartVolume * (1f - Mathf.Clamp01((t - hold) / fade));
            yield return null;
        }
        src.Stop();
        Destroy(src);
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

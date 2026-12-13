using System.Collections;
using UnityEngine;
using UnityEngine.Events;

// Şömine: çakmak varken E ile yakılır.
// Karakter şöminenin önüne çömelir, çakmağı çıkarıp kapağını açar, çakar, alevi oduna uzatır; ateş yavaşça büyür.
// Ateş (alev, çekirdek, kıvılcım, duman), titreyen ışık ve sesler kodla oluşturulur; ses dosyası verilmezse sentezlenir.
public class Fireplace : MonoBehaviour, IInteractable, ISaveState
{
    [Header("Şart")]
    public string requiredItem = ItemIds.Lighter;

    [Header("Noktalar")]
    [Tooltip("Ateşin tabanı. İleri (mavi ok) odaya baksın.")]
    public Transform firePoint;
    [Tooltip("Yakarken kameranın geleceği konum ve bakış")]
    public Transform kneelView;

    [Header("Görseller")]
    [Tooltip("Rafta duran çakmağın modeli; elde onun kopyası görünür. İçinde 'Lid' ve 'FlamePoint' olmalı.")]
    public GameObject lighterModel;
    public Material flameMaterial;
    public Material emberMaterial;
    public Material smokeMaterial;
    public float fireWidth = 1.2f;
    public float fireDepth = 0.4f;
    public float flameHeight = 1.05f;
    [Tooltip("Ateşin tam büyüklüğe ulaşma süresi")]
    public float igniteTime = 3.5f;

    [Header("Işık")]
    public Color lightColor = new Color(1f, 0.52f, 0.2f);
    public float lightIntensity = 6f;
    public float lightRange = 12f;
    public bool lightShadows = true;

    [Header("Ses (boşsa kodla üretilir)")]
    public AudioClip lighterFlickSound;
    public AudioClip igniteSound;
    public AudioClip fireLoopSound;
    [Range(0f, 1f)] public float fireVolume = 0.55f;

    [Header("Yazılar")]
    public string lightPrompt = "Şömineyi Yak";
    public string inspectPrompt = "İncele";
    [TextArea] public string noLighterMessage = "İçinde odun var ama yakacak bir şeyim yok.";
    [TextArea] public string litMessage = "";

    [Header("Diğer")]
    public bool startLit = false;
    public UnityEvent onLit;

    public bool IsLit { get; private set; }

    bool busy;
    float heat;          // 0..1 ateşin büyüklüğü
    Transform fireRoot;
    ParticleSystem flames, core, embers, smoke;
    Light fireLight;
    AudioSource loopSrc;
    float seed;

    // ---------------- Etkileşim ----------------

    public string GetPrompt()
    {
        if (IsLit || busy) return null;
        return Progress.Has(requiredItem) ? lightPrompt : inspectPrompt;
    }

    public void Interact(Transform interactor)
    {
        if (IsLit || busy) return;
        if (!Progress.Has(requiredItem))
        {
            HudMessage.Show(noLighterMessage);
            return;
        }
        StartCoroutine(LightRoutine(interactor));
    }

    void Start()
    {
        seed = Random.value * 100f;
        BuildFire();
        if (startLit) { IsLit = true; heat = 1f; ApplyHeat(); }
    }

    void Update()
    {
        if (fireRoot == null || heat <= 0f) return;
        // ışık titremesi
        float t = Time.time + seed;
        float n = Mathf.PerlinNoise(t * 5.3f, 0f) * 0.6f + Mathf.PerlinNoise(t * 14f, 7f) * 0.4f;
        fireLight.intensity = lightIntensity * heat * (0.7f + 0.5f * n);
        fireLight.transform.localPosition = new Vector3(
            (Mathf.PerlinNoise(t * 3f, 2f) - 0.5f) * 0.12f,
            flameHeight * 0.7f + (Mathf.PerlinNoise(t * 4f, 5f) - 0.5f) * 0.1f,
            1f);
    }

    // ---------------- Yakma sahnesi ----------------

    IEnumerator LightRoutine(Transform cam)
    {
        var hands = cam.GetComponent<HeldItems>();
        if (hands != null && hands.lighterModel != null && hands.HasLighter)
            return LightWithHands(cam, hands);
        return LightStandalone(cam);
    }

    const float KneelDistance = 1.1f;   // göz ile tutuşturulan nokta arası
    const float ArmReach = 0.7f;        // çakmak gözden en fazla bu kadar uzağa uzanır

    Vector3 LighterTarget => firePoint.position + Vector3.up * 0.1f + firePoint.forward * (fireDepth * 0.6f);

    // Eldeki eşya sistemiyle: fener iner, çakmak gelir, yakılır, sonra eldeki eşyaya geri dönülür
    IEnumerator LightWithHands(Transform cam, HeldItems hands)
    {
        busy = true;
        PlayerControlLock.Push();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        Transform camParent = cam.parent;
        Vector3 startLocalPos = cam.localPosition;
        Quaternion startLocalRot = cam.localRotation;
        HeldItems.Item before = hands.Current;

        // çömelirken feneri bırakıp çakmağı al
        Coroutine sw = StartCoroutine(hands.SwitchTo(HeldItems.Item.Lighter));
        if (kneelView != null)
        {
            // çakmak artık elde: kol yetişsin diye ocağa KneelDistance kadar yaklaşılır (bakış yönü aynı kalır)
            Vector3 view = kneelView.position;
            if (firePoint != null) view = Vector3.MoveTowards(LighterTarget, view, KneelDistance);
            yield return MoveCam(cam, cam.position, cam.rotation, view, kneelView.rotation, 1.1f);
        }
        yield return sw;
        while (hands.IsSwitching) yield return null;
        yield return new WaitForSeconds(0.3f);

        // alevi oduna uzat
        Transform lt = hands.BeginLighterControl();
        if (lt != null && firePoint != null)
        {
            Vector3 from = lt.position;
            Quaternion fromRot = lt.rotation;
            Vector3 to = Vector3.MoveTowards(cam.position, LighterTarget, ArmReach);
            Quaternion toRot = cam.rotation * Quaternion.Euler(hands.lighterHoldRotation + Vector3.right * 20f);
            yield return Lerp(0.85f, k =>
            {
                lt.position = Vector3.Lerp(from, to, k) + Vector3.up * Mathf.Sin(k * Mathf.PI) * 0.08f;
                lt.rotation = Quaternion.Slerp(fromRot, toRot, k);
            });
        }
        yield return new WaitForSeconds(0.35f);

        Ignite();
        yield return new WaitForSeconds(0.9f);

        // çakmak ele döner, ayağa kalk
        yield return hands.ReturnLighter(0.55f);
        Vector3 backPos = camParent != null ? camParent.TransformPoint(startLocalPos) : startLocalPos;
        Quaternion backRot = camParent != null ? camParent.rotation * startLocalRot : startLocalRot;
        // kalkarken önceki eşyaya (fener) geç
        Coroutine back = before != HeldItems.Item.Lighter ? StartCoroutine(hands.SwitchTo(before)) : null;
        yield return MoveCam(cam, cam.position, cam.rotation, backPos, backRot, 1f);
        cam.localPosition = startLocalPos;
        cam.localRotation = startLocalRot;
        if (back != null) yield return back;
        while (hands.IsSwitching) yield return null;

        PlayerControlLock.Pop();
        busy = false;
        if (!string.IsNullOrEmpty(litMessage)) HudMessage.Show(litMessage);
    }

    IEnumerator LightStandalone(Transform cam)
    {
        busy = true;
        PlayerControlLock.Push();
        Cursor.lockState = CursorLockMode.Locked;   // Push imleci açar; bu sahnede görünmesin
        Cursor.visible = false;

        Transform camParent = cam.parent;
        Vector3 startLocalPos = cam.localPosition;
        Quaternion startLocalRot = cam.localRotation;

        // 1) şöminenin önüne çömel
        if (kneelView != null)
            yield return MoveCam(cam, cam.position, cam.rotation, kneelView.position, kneelView.rotation, 1.1f);

        // 2) çakmak ele gelir
        GameObject held = null;
        Transform lid = null, flamePoint = null;
        if (lighterModel != null)
        {
            held = Instantiate(lighterModel);
            held.name = "HeldLighter";
            held.SetActive(true);
            foreach (var c in held.GetComponentsInChildren<Collider>()) Destroy(c);
            held.transform.localScale = lighterModel.transform.lossyScale;
            lid = FindDeep(held.transform, "Lid");
            flamePoint = FindDeep(held.transform, "FlamePoint");
        }

        Vector3 hidden = new Vector3(0.34f, -0.6f, 0.75f);
        Vector3 view = new Vector3(0.17f, -0.2f, 0.62f);
        Quaternion holdRot = Quaternion.Euler(-8f, -18f, 6f);
        if (held != null) yield return MoveHeld(held.transform, cam, hidden, view, holdRot, holdRot, 0.45f);

        // 3) kapağı aç, çak
        if (lid != null) yield return RotateLid(lid, 0f, -125f, 0.14f);
        yield return new WaitForSeconds(0.25f);
        Play(lighterFlickSound, held != null ? held.transform.position : cam.position, 0.9f);
        ParticleSystem lighterFlame = null;
        Light lighterLight = null;
        if (flamePoint != null)
        {
            EmitSparks(flamePoint.position);
            lighterFlame = MakeLighterFlame(flamePoint);
            var lgo = new GameObject("LighterLight");
            lgo.transform.SetParent(flamePoint, false);
            lgo.transform.localPosition = Vector3.up * 0.05f;
            lighterLight = lgo.AddComponent<Light>();
            lighterLight.type = LightType.Point;
            lighterLight.color = new Color(1f, 0.62f, 0.3f);
            lighterLight.range = 3f;
            lighterLight.intensity = 0f;
        }
        float tl = 0f;
        while (tl < 0.6f)
        {
            tl += Time.deltaTime;
            if (lighterLight) lighterLight.intensity = Mathf.Lerp(0f, 1.6f, tl / 0.15f) * (0.85f + 0.3f * Mathf.PerlinNoise(Time.time * 12f, 0f));
            yield return null;
        }

        // 4) alevi oduna uzat
        if (held != null && firePoint != null)
        {
            Vector3 from = held.transform.position;
            Quaternion fromRot = held.transform.rotation;
            Vector3 to = firePoint.position + Vector3.up * 0.1f + firePoint.forward * (fireDepth * 0.6f);
            Quaternion toRot = cam.rotation * Quaternion.Euler(20f, -10f, 4f);
            yield return Lerp(0.85f, k =>
            {
                held.transform.position = Vector3.Lerp(from, to, k) + Vector3.up * Mathf.Sin(k * Mathf.PI) * 0.08f;
                held.transform.rotation = Quaternion.Slerp(fromRot, toRot, k);
                if (lighterLight) lighterLight.intensity = 1.6f * (0.85f + 0.3f * Mathf.PerlinNoise(Time.time * 12f, 0f));
            });
        }
        yield return new WaitForSeconds(0.35f);

        // ateş tutuşur
        Ignite();
        yield return new WaitForSeconds(0.9f);

        // 5) çakmağı geri çek, kapat
        if (held != null)
        {
            Vector3 from = held.transform.position;
            Quaternion fromRot = held.transform.rotation;
            yield return Lerp(0.55f, k =>
            {
                held.transform.position = Vector3.Lerp(from, cam.position + cam.rotation * view, k);
                held.transform.rotation = Quaternion.Slerp(fromRot, cam.rotation * holdRot, k);
            });
        }
        if (lighterFlame) { lighterFlame.Stop(true, ParticleSystemStopBehavior.StopEmitting); }
        if (lighterLight) Destroy(lighterLight.gameObject);
        if (lid != null) yield return RotateLid(lid, -125f, 0f, 0.12f);
        Play(lighterFlickSound, held != null ? held.transform.position : cam.position, 0.35f, 1.6f);
        if (held != null) yield return MoveHeld(held.transform, cam, view, hidden, holdRot, holdRot, 0.4f);
        if (held != null) Destroy(held);

        // 6) ayağa kalk
        Vector3 backPos = camParent != null ? camParent.TransformPoint(startLocalPos) : startLocalPos;
        Quaternion backRot = camParent != null ? camParent.rotation * startLocalRot : startLocalRot;
        yield return MoveCam(cam, cam.position, cam.rotation, backPos, backRot, 1f);
        cam.localPosition = startLocalPos;
        cam.localRotation = startLocalRot;

        PlayerControlLock.Pop();
        busy = false;
        if (!string.IsNullOrEmpty(litMessage)) HudMessage.Show(litMessage);
    }

    // Dışarıdan (ör. hikâye olayı) direkt yakmak için
    public void Ignite()
    {
        if (IsLit && heat > 0f) return;
        IsLit = true;
        if (fireRoot == null) BuildFire();
        Play(igniteSound, firePoint != null ? firePoint.position : transform.position, 0.8f);
        StartCoroutine(GrowFire());
        onLit?.Invoke();
        SaveGame.Request();
    }

    public string SaveState() => IsLit ? "1" : null;
    public void LoadState(string state)
    {
        IsLit = true;
        if (fireRoot == null) BuildFire();
        heat = 1f;
        ApplyHeat();
        onLit?.Invoke();
    }

    IEnumerator GrowFire()
    {
        if (loopSrc != null && !loopSrc.isPlaying) loopSrc.Play();
        float t = 0f;
        while (t < igniteTime)
        {
            t += Time.deltaTime;
            float k = Mathf.Clamp01(t / igniteTime);
            heat = k * k * (3f - 2f * k);
            ApplyHeat();
            yield return null;
        }
        heat = 1f;
        ApplyHeat();
    }

    // ---------------- Yardımcılar ----------------

    IEnumerator MoveCam(Transform cam, Vector3 p0, Quaternion r0, Vector3 p1, Quaternion r1, float time)
    {
        yield return Lerp(time, k =>
        {
            cam.position = Vector3.Lerp(p0, p1, k);
            cam.rotation = Quaternion.Slerp(r0, r1, k);
        });
    }

    IEnumerator MoveHeld(Transform held, Transform cam, Vector3 a, Vector3 b, Quaternion ra, Quaternion rb, float time)
    {
        yield return Lerp(time, k =>
        {
            held.position = cam.position + cam.rotation * Vector3.Lerp(a, b, k);
            held.rotation = cam.rotation * Quaternion.Slerp(ra, rb, k);
        });
    }

    IEnumerator RotateLid(Transform lid, float from, float to, float time)
    {
        yield return Lerp(time, k => lid.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(from, to, k)), false);
    }

    static IEnumerator Lerp(float time, System.Action<float> step, bool smooth = true)
    {
        float t = 0f;
        while (t < time)
        {
            t += Time.deltaTime;
            float k = Mathf.Clamp01(t / time);
            step(smooth ? k * k * (3f - 2f * k) : k);
            yield return null;
        }
        step(1f);
    }

    static Transform FindDeep(Transform root, string name)
    {
        foreach (var t in root.GetComponentsInChildren<Transform>(true))
            if (t.name == name) return t;
        return null;
    }

    void Play(AudioClip clip, Vector3 pos, float volume, float pitch = 1f)
    {
        if (clip == null) return;
        GameAudio.PlayAt(clip, pos, volume, AudioChannel.SFX, 15f, 1f, true, pitch);
    }

    // ---------------- Ateş ----------------

    void BuildFire()
    {
        if (firePoint == null) firePoint = transform;
        if (lighterFlickSound == null) lighterFlickSound = Resources.Load<AudioClip>("Lighter/Cakmak_Cakma") ?? FireSynth.LighterFlick();
        if (igniteSound == null) igniteSound = Resources.Load<AudioClip>("Lighter/Cakmak_Alev") ?? FireSynth.Ignite();
        if (fireLoopSound == null) fireLoopSound = FireSynth.FireLoop();

        fireRoot = new GameObject("Fire").transform;
        fireRoot.SetParent(firePoint, false);

        float h = flameHeight;

        flames = MakePS("Flames", flameMaterial, 400);
        {
            var m = flames.main;
            m.startLifetime = new ParticleSystem.MinMaxCurve(0.5f, 0.95f);
            m.startSize = new ParticleSystem.MinMaxCurve(h * 0.45f, h * 0.95f);
            m.startRotation = new ParticleSystem.MinMaxCurve(-0.25f, 0.25f);
            m.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 0.78f, 0.4f), new Color(1f, 0.48f, 0.14f));
            var sh = flames.shape; sh.shapeType = ParticleSystemShapeType.Box; sh.scale = new Vector3(fireWidth, 0.05f, fireDepth);
            Velocity(flames, 0.06f, h * 0.9f, h * 1.7f, 0.06f);
            SizeCurve(flames, 0.5f, 1f, 0.1f);
            ColorFade(flames, new[] { new Color(1f, 0.95f, 0.8f), new Color(1f, 0.7f, 0.3f), new Color(0.95f, 0.32f, 0.08f), new Color(0.4f, 0.07f, 0.02f) }, 0.85f);
            var no = flames.noise; no.enabled = true; no.strength = h * 0.35f; no.frequency = 1.6f; no.scrollSpeed = 1.3f; no.octaveCount = 2;
        }

        core = MakePS("Core", flameMaterial, 200);
        {
            var m = core.main;
            m.startLifetime = new ParticleSystem.MinMaxCurve(0.3f, 0.5f);
            m.startSize = new ParticleSystem.MinMaxCurve(h * 0.3f, h * 0.5f);
            m.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 0.9f, 0.65f), new Color(1f, 0.75f, 0.4f));
            var sh = core.shape; sh.shapeType = ParticleSystemShapeType.Box; sh.scale = new Vector3(fireWidth * 0.75f, 0.05f, fireDepth * 0.7f);
            Velocity(core, 0.03f, h * 0.4f, h * 0.8f, 0.03f);
            SizeCurve(core, 0.7f, 1f, 0.3f);
            ColorFade(core, new[] { new Color(1f, 1f, 0.9f), new Color(1f, 0.85f, 0.5f), new Color(1f, 0.55f, 0.2f), new Color(0.8f, 0.25f, 0.05f) }, 0.9f);
        }

        embers = MakePS("Embers", emberMaterial != null ? emberMaterial : flameMaterial, 120);
        {
            var m = embers.main;
            m.startLifetime = new ParticleSystem.MinMaxCurve(1.2f, 2.6f);
            m.startSize = new ParticleSystem.MinMaxCurve(0.025f, 0.055f);
            m.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 0.75f, 0.35f), new Color(1f, 0.45f, 0.12f));
            var sh = embers.shape; sh.shapeType = ParticleSystemShapeType.Box; sh.scale = new Vector3(fireWidth * 0.8f, 0.1f, fireDepth);
            Velocity(embers, 0.3f, h * 0.9f, h * 2.2f, 0.3f);
            ColorFade(embers, new[] { Color.white, new Color(1f, 0.8f, 0.5f), new Color(1f, 0.5f, 0.2f), new Color(0.6f, 0.15f, 0.05f) }, 1f);
            var no = embers.noise; no.enabled = true; no.strength = 0.9f; no.frequency = 2.2f; no.scrollSpeed = 1f;
        }

        smoke = MakePS("Smoke", smokeMaterial, 60);
        {
            var m = smoke.main;
            m.startLifetime = new ParticleSystem.MinMaxCurve(2.8f, 4.5f);
            m.startSize = new ParticleSystem.MinMaxCurve(h * 0.5f, h * 0.9f);
            m.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
            m.startColor = new Color(0.16f, 0.15f, 0.14f, 1f);
            var sh = smoke.shape; sh.shapeType = ParticleSystemShapeType.Box; sh.scale = new Vector3(fireWidth * 0.6f, 0.05f, fireDepth * 0.5f);
            sh.position = new Vector3(0f, h * 0.6f, 0f);
            Velocity(smoke, 0.05f, h * 0.6f, h * 1.0f, 0.05f, -0.15f);
            SizeCurve(smoke, 0.6f, 1.4f, 2.4f);
            var col = smoke.colorOverLifetime; col.enabled = true;
            var g = new Gradient();
            g.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                      new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(0.3f, 0.25f), new GradientAlphaKey(0f, 1f) });
            col.color = g;
            var rot = smoke.rotationOverLifetime; rot.enabled = true; rot.z = new ParticleSystem.MinMaxCurve(-0.4f, 0.4f);
        }

        var lgo = new GameObject("FireLight");
        lgo.transform.SetParent(fireRoot, false);
        lgo.transform.localPosition = new Vector3(0f, h * 0.7f, 1f);
        fireLight = lgo.AddComponent<Light>();
        fireLight.type = LightType.Point;
        fireLight.color = lightColor;
        fireLight.range = lightRange;
        fireLight.intensity = 0f;
        fireLight.shadows = lightShadows ? LightShadows.Soft : LightShadows.None;
        fireLight.shadowStrength = 0.85f;
        fireLight.shadowNearPlane = 0.2f;
        fireLight.enabled = false;

        loopSrc = fireRoot.gameObject.AddComponent<AudioSource>();
        loopSrc.clip = fireLoopSound;
        loopSrc.loop = true;
        loopSrc.playOnAwake = false;
        loopSrc.volume = 0f;
        loopSrc.outputAudioMixerGroup = GameAudio.Group(AudioChannel.SFX);
        GameAudio.Apply3D(loopSrc, 3f, 28f);

        heat = 0f;
        ApplyHeat();
    }

    void ApplyHeat()
    {
        if (fireRoot == null) return;
        SetRate(flames, 70f * heat);
        SetRate(core, 35f * heat);
        SetRate(embers, 7f * heat * heat);
        SetRate(smoke, 5f * heat);
        // küçükken alevler de küçük
        fireRoot.localScale = Vector3.one * Mathf.Lerp(0.35f, 1f, heat);
        fireLight.enabled = heat > 0f;
        if (heat > 0f && Application.isPlaying)
        {
            if (loopSrc != null)
            {
                loopSrc.volume = fireVolume * heat;
                if (!loopSrc.isPlaying) loopSrc.Play();
            }
        }
    }

    static void SetRate(ParticleSystem ps, float rate)
    {
        var e = ps.emission;
        e.rateOverTime = rate;
        if (rate > 0f && !ps.isPlaying) ps.Play();
    }

    ParticleSystem MakePS(string name, Material mat, int max)
    {
        var go = new GameObject(name);
        go.transform.SetParent(fireRoot, false);
        var ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var m = ps.main;
        m.loop = true;
        m.playOnAwake = false;
        m.startSpeed = 0f;
        m.maxParticles = max;
        m.simulationSpace = ParticleSystemSimulationSpace.World;
        m.scalingMode = ParticleSystemScalingMode.Hierarchy;
        var e = ps.emission; e.rateOverTime = 0f;
        var r = go.GetComponent<ParticleSystemRenderer>();
        r.renderMode = ParticleSystemRenderMode.Billboard;
        r.sharedMaterial = mat;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        r.receiveShadows = false;
        r.maxParticleSize = 2f;
        return ps;
    }

    static void Velocity(ParticleSystem ps, float side, float upMin, float upMax, float depth, float back = 0f)
    {
        var v = ps.velocityOverLifetime;
        v.enabled = true;
        v.space = ParticleSystemSimulationSpace.Local;
        v.x = new ParticleSystem.MinMaxCurve(-side, side);
        v.y = new ParticleSystem.MinMaxCurve(upMin, upMax);
        v.z = new ParticleSystem.MinMaxCurve(back - depth, back + depth);
    }

    static void SizeCurve(ParticleSystem ps, float a, float b, float c)
    {
        var s = ps.sizeOverLifetime;
        s.enabled = true;
        float mx = Mathf.Max(a, Mathf.Max(b, c));
        s.size = new ParticleSystem.MinMaxCurve(mx, new AnimationCurve(new Keyframe(0f, a / mx), new Keyframe(0.3f, b / mx), new Keyframe(1f, c / mx)));
    }

    static void ColorFade(ParticleSystem ps, Color[] c, float peakAlpha)
    {
        var col = ps.colorOverLifetime;
        col.enabled = true;
        var g = new Gradient();
        g.SetKeys(
            new[] { new GradientColorKey(c[0], 0f), new GradientColorKey(c[1], 0.3f), new GradientColorKey(c[2], 0.65f), new GradientColorKey(c[3], 1f) },
            new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(peakAlpha, 0.12f), new GradientAlphaKey(peakAlpha * 0.7f, 0.6f), new GradientAlphaKey(0f, 1f) });
        col.color = g;
    }

    void EmitSparks(Vector3 pos)
    {
        var go = new GameObject("Sparks");
        go.transform.position = pos;
        var ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var m = ps.main;
        m.loop = false; m.playOnAwake = false; m.duration = 0.2f;
        m.startLifetime = new ParticleSystem.MinMaxCurve(0.15f, 0.35f);
        m.startSpeed = new ParticleSystem.MinMaxCurve(0.4f, 1.2f);
        m.startSize = new ParticleSystem.MinMaxCurve(0.008f, 0.018f);
        m.startColor = new Color(1f, 0.8f, 0.45f);
        m.gravityModifier = 0.6f;
        m.simulationSpace = ParticleSystemSimulationSpace.World;
        var e = ps.emission; e.rateOverTime = 0f; e.SetBursts(new[] { new ParticleSystem.Burst(0f, 10) });
        var sh = ps.shape; sh.shapeType = ParticleSystemShapeType.Sphere; sh.radius = 0.01f;
        ColorFade(ps, new[] { Color.white, new Color(1f, 0.8f, 0.4f), new Color(1f, 0.5f, 0.2f), new Color(0.5f, 0.1f, 0f) }, 1f);
        var r = go.GetComponent<ParticleSystemRenderer>();
        r.sharedMaterial = emberMaterial != null ? emberMaterial : flameMaterial;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        ps.Play();
        Destroy(go, 1f);
    }

    ParticleSystem MakeLighterFlame(Transform parent)
    {
        var go = new GameObject("LighterFlame");
        go.transform.SetParent(parent, false);
        go.transform.rotation = Quaternion.identity;
        var ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var m = ps.main;
        m.loop = true; m.playOnAwake = false;
        m.startLifetime = new ParticleSystem.MinMaxCurve(0.16f, 0.26f);
        m.startSpeed = 0f;
        m.startSize = new ParticleSystem.MinMaxCurve(0.035f, 0.055f);
        m.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 0.85f, 0.5f), new Color(1f, 0.6f, 0.25f));
        m.simulationSpace = ParticleSystemSimulationSpace.World;
        m.maxParticles = 60;
        var e = ps.emission; e.rateOverTime = 45f;
        var sh = ps.shape; sh.shapeType = ParticleSystemShapeType.Sphere; sh.radius = 0.004f;
        var v = ps.velocityOverLifetime; v.enabled = true; v.space = ParticleSystemSimulationSpace.World;
        v.x = new ParticleSystem.MinMaxCurve(0f, 0f); v.y = new ParticleSystem.MinMaxCurve(0.22f, 0.38f); v.z = new ParticleSystem.MinMaxCurve(0f, 0f);
        SizeCurve(ps, 0.8f, 1f, 0.2f);
        ColorFade(ps, new[] { new Color(0.6f, 0.75f, 1f), new Color(1f, 0.85f, 0.5f), new Color(1f, 0.55f, 0.2f), new Color(0.6f, 0.15f, 0.05f) }, 1f);
        var r = go.GetComponent<ParticleSystemRenderer>();
        r.sharedMaterial = flameMaterial;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        ps.Play();
        return ps;
    }

    void OnDrawGizmosSelected()
    {
        if (firePoint != null)
        {
            Gizmos.color = new Color(1f, 0.5f, 0.1f);
            Gizmos.matrix = Matrix4x4.TRS(firePoint.position, firePoint.rotation, Vector3.one);
            Gizmos.DrawWireCube(new Vector3(0f, flameHeight * 0.5f, 0f), new Vector3(fireWidth, flameHeight, fireDepth));
            Gizmos.matrix = Matrix4x4.identity;
        }
        if (kneelView != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(kneelView.position, 0.1f);
            Gizmos.DrawRay(kneelView.position, kneelView.forward * 1.5f);
        }
    }
}

// Ses dosyası yoksa kullanılan basit ses sentezi (çakmak, tutuşma, çıtırtı)
public static class FireSynth
{
    const int Rate = 44100;

    public static AudioClip LighterFlick()
    {
        int n = (int)(Rate * 0.45f);
        var d = new float[n];
        var rnd = new System.Random(11);
        // çark sürtünmesi + tık
        for (int i = 0; i < n; i++)
        {
            float t = (float)i / Rate;
            float noise = (float)(rnd.NextDouble() * 2 - 1);
            float click = Mathf.Exp(-t * 400f) * noise * 0.9f + Mathf.Exp(-t * 60f) * Mathf.Sin(2f * Mathf.PI * 3100f * t) * 0.25f;
            float strike = t > 0.03f ? Mathf.Exp(-(t - 0.03f) * 120f) * noise * 0.5f : 0f;
            // "fuf" tutuşma
            float whoosh = t > 0.06f ? Mathf.Sin(Mathf.Clamp01((t - 0.06f) / 0.3f) * Mathf.PI) * 0.18f : 0f;
            d[i] = click + strike + whoosh * LowNoise(rnd, i);
        }
        return Make("LighterFlick", d);
    }

    public static AudioClip Ignite()
    {
        int n = (int)(Rate * 1.6f);
        var d = new float[n];
        var rnd = new System.Random(23);
        float lp = 0f;
        for (int i = 0; i < n; i++)
        {
            float t = (float)i / Rate;
            float noise = (float)(rnd.NextDouble() * 2 - 1);
            lp += (noise - lp) * 0.06f;
            float env = Mathf.Clamp01(t / 0.35f) * Mathf.Exp(-Mathf.Max(0f, t - 0.35f) * 2.2f);
            d[i] = lp * env * 1.8f;
        }
        return Make("FireIgnite", d);
    }

    public static AudioClip FireLoop()
    {
        float len = 6f, fade = 0.4f;
        int n = (int)(Rate * len), f = (int)(Rate * fade);
        var raw = new float[n + f];
        var rnd = new System.Random(5);
        float lp1 = 0f, lp2 = 0f;
        for (int i = 0; i < raw.Length; i++)
        {
            float t = (float)i / Rate;
            float noise = (float)(rnd.NextDouble() * 2 - 1);
            lp1 += (noise - lp1) * 0.02f;   // derin uğultu
            lp2 += (lp1 - lp2) * 0.05f;
            float roar = lp2 * 3.5f * (0.75f + 0.25f * Mathf.PerlinNoise(t * 0.8f, 0f));
            raw[i] = roar;
        }
        // çıtırtılar
        int pops = (int)(len * 9f);
        for (int p = 0; p < pops; p++)
        {
            int start = rnd.Next(0, raw.Length - 2000);
            float amp = (float)(0.15 + rnd.NextDouble() * (rnd.NextDouble() < 0.15 ? 0.8 : 0.35));
            int dur = rnd.Next(150, 1400);
            float decay = 6f / dur;
            float prev = 0f;
            for (int i = 0; i < dur && start + i < raw.Length; i++)
            {
                float noise = (float)(rnd.NextDouble() * 2 - 1);
                float hp = noise - prev; prev = noise;   // tiz çıtırtı
                raw[start + i] += hp * amp * Mathf.Exp(-i * decay) * 0.5f;
            }
        }
        // döngü dikişi: sonu başa karıştır
        var d = new float[n];
        for (int i = 0; i < n; i++) d[i] = raw[i];
        for (int i = 0; i < f; i++)
        {
            float k = (float)i / f;
            d[i] = raw[n + i] * (1f - k) + raw[i] * k;
        }
        return Make("FireLoop", d);
    }

    static float LowNoise(System.Random rnd, int i) => (float)(rnd.NextDouble() * 2 - 1);

    static AudioClip Make(string name, float[] data)
    {
        float peak = 0.0001f;
        foreach (var v in data) peak = Mathf.Max(peak, Mathf.Abs(v));
        float g = 0.9f / peak;
        for (int i = 0; i < data.Length; i++) data[i] *= g;
        var clip = AudioClip.Create(name, data.Length, 1, Rate, false);
        clip.SetData(data, 0);
        return clip;
    }
}

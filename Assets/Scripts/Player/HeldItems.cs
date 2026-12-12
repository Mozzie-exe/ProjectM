using System.Collections;
using UnityEngine;

// Eldeki eşyalar: fener ve çakmak. Fare tekerleği (veya 1 / 2 tuşları) ile aralarında geçilir.
// Geçişte eldeki eşya ekranın altına iner, diğeri kalkar.
// Çakmak eldeyken kapağı açılır, alev yanar ve zayıf, titrek bir ışık verir.
// Şömine gibi sahneler SwitchTo / BeginLighterControl / ReturnLighter ile çakmağı kendisi kullanır.
[DisallowMultipleComponent]
public class HeldItems : MonoBehaviour
{
    public enum Item { None, Flashlight, Lighter }

    [Header("Bağlantılar")]
    public Flashlight flashlight;
    [Tooltip("Çakmak modeli (içinde 'Lid' ve 'FlamePoint' olmalı). Elde bunun kopyası görünür.")]
    public GameObject lighterModel;
    public Material flameMaterial;
    public string lighterItemId = ItemIds.Lighter;

    [Header("Kontroller")]
    public bool useScrollWheel = true;
    public KeyCode flashlightKey = KeyCode.Alpha1;
    public KeyCode lighterKey = KeyCode.Alpha2;

    [Header("Çakmak")]
    public Vector3 lighterHoldPosition = new Vector3(0.22f, -0.24f, 0.6f);
    public Vector3 lighterHoldRotation = new Vector3(-6f, 30f, -10f);
    [Tooltip("Eldeki kopyanın boyu (yerdeki çakmağa göre); el modeli bu boya göre yapıldı")]
    public float lighterHeldScale = HeldArm.LighterScale;
    public Color lighterLightColor = new Color(1f, 0.62f, 0.3f);
    public float lighterLightIntensity = 2f;
    public float lighterLightRange = 4.5f;
    [Tooltip("Boşsa kodla üretilir")]
    public AudioClip lighterOpenSound;
    [TextArea] public string lighterHint = "Fare tekerleği ile fener ve çakmak arasında geçiş yapabilirsin.";

    [Header("Geçiş")]
    public float lowerTime = 0.18f;
    public float raiseTime = 0.24f;
    public float lowerDistance = 0.4f;

    public Item Current { get; private set; } = Item.Flashlight;
    public bool IsSwitching { get; private set; }
    public bool HasLighter => Progress.Has(lighterItemId);
    public bool LighterLit { get; private set; }
    public Transform LighterTransform => lighterGO != null ? lighterGO.transform : null;

    Transform cam;
    Camera view;
    HeldArm arm;
    bool flashWasOn;
    Transform[] flashModels = new Transform[0];
    Vector3[] flashBase = new Vector3[0];
    float flashDrop;

    GameObject lighterGO;
    Transform lid, flamePoint;
    ParticleSystem lighterFlame;
    Light lighterLight;
    Renderer[] lighterRenderers;
    float lighterDrop;
    bool lighterExternal;
    AudioSource sfx;
    float seed;

    void Start()
    {
        cam = transform;
        view = GetComponent<Camera>();
        arm = HeldArm.Create();
        seed = Random.value * 50f;
        if (flashlight == null) flashlight = GetComponent<Flashlight>();
        if (lighterOpenSound == null) lighterOpenSound = Resources.Load<AudioClip>("Lighter/Cakmak_Kapak") ?? FireSynth.LighterFlick();

        sfx = gameObject.AddComponent<AudioSource>();
        sfx.playOnAwake = false;
        sfx.spatialBlend = 0f;
        sfx.outputAudioMixerGroup = GameAudio.Group(AudioChannel.SFX);

        if (PlayerInventory.Instance != null) PlayerInventory.Instance.ItemAdded += OnItemAdded;
        Current = flashlight != null ? Item.Flashlight : Item.None;
    }

    void OnDestroy()
    {
        if (PlayerInventory.Instance != null) PlayerInventory.Instance.ItemAdded -= OnItemAdded;
        if (lighterGO != null) Destroy(lighterGO);
        if (arm != null) Destroy(arm.gameObject);
    }

    void OnDisable()
    {
        if (arm != null) arm.Hide();
    }

    void OnItemAdded(string id)
    {
        if (id == lighterItemId && !string.IsNullOrEmpty(lighterHint)) StartCoroutine(HintLater());
    }

    IEnumerator HintLater()
    {
        yield return new WaitForSeconds(3.2f);
        HudMessage.Show(lighterHint, 4f);
    }

    bool Available(Item i)
    {
        switch (i)
        {
            case Item.Flashlight: return flashlight != null;
            case Item.Lighter: return lighterModel != null && HasLighter;
            default: return true;
        }
    }

    void Update()
    {
        // oyuncu kontrolü
        if (!IsSwitching && !PlayerControlLock.IsLocked && Cursor.lockState == CursorLockMode.Locked)
        {
            Item want = Item.None;
            if (Input.GetKeyDown(flashlightKey)) want = Item.Flashlight;
            else if (Input.GetKeyDown(lighterKey)) want = Item.Lighter;
            else if (useScrollWheel && Mathf.Abs(Input.mouseScrollDelta.y) > 0.01f)
                want = Current == Item.Lighter ? Item.Flashlight : Item.Lighter;

            if (want != Item.None && want != Current && Available(want))
                StartCoroutine(SwitchTo(want));
        }

        // çakmak ışığı titremesi
        if (lighterLight != null && lighterLight.enabled)
        {
            float t = Time.time + seed;
            lighterLight.intensity = lighterLightIntensity * (0.8f + 0.35f * Mathf.PerlinNoise(t * 9f, 0f) - 0.1f * Mathf.PerlinNoise(t * 23f, 4f));
        }
    }

    void LateUpdate()
    {
        // çakmak kameraya göre konumlanır (kameranın ölçeği eğik olduğu için çocuğu yapılmıyor)
        if (lighterGO != null && lighterGO.activeSelf && !lighterExternal)
        {
            lighterGO.transform.position = HandPosition(lighterDrop);
            lighterGO.transform.rotation = HandRotation();
        }
        // fener inip kalkarken
        for (int i = 0; i < flashModels.Length; i++)
            if (flashModels[i] != null)
                flashModels[i].localPosition = flashBase[i] + Vector3.down * flashDrop;

        if (flashlight != null) flashlight.PlaceVisual(flashDrop);
        PlaceArm();
    }

    // Kol, o an görünen eşyayı tutar; ikisi de görünmüyorsa gizlenir
    void PlaceArm()
    {
        if (arm == null) return;
        if (lighterRenderers != null) HeldArm.SetLayers(lighterRenderers, lighterLight != null && lighterLight.enabled);
        if (!view.enabled) arm.Hide();
        else if (lighterGO != null && lighterGO.activeSelf) arm.Hold(HeldArm.Grip.Lighter, lighterGO.transform, cam, false, lighterLight);
        else if (flashlight != null && flashlight.Visual != null && flashlight.Visual.gameObject.activeSelf)
            arm.Hold(HeldArm.Grip.Flashlight, flashlight.Visual, cam, flashlight.IsOn);
        else arm.Hide();
    }

    Vector3 HandPosition(float drop) => cam.position + cam.rotation * (lighterHoldPosition + Vector3.down * drop);
    Quaternion HandRotation() => cam.rotation * Quaternion.Euler(lighterHoldRotation);

    // ---------------- Geçiş ----------------

    public IEnumerator SwitchTo(Item target)
    {
        if (target == Current && !IsSwitching) yield break;
        while (IsSwitching) yield return null;
        if (target == Current) yield break;
        if (!Available(target)) yield break;

        IsSwitching = true;

        // eldekini indir
        if (Current == Item.Lighter)
        {
            yield return CloseLighter();
            yield return Animate(lowerTime, k => lighterDrop = Ease(k) * lowerDistance);
            if (lighterGO != null) lighterGO.SetActive(false);
        }
        else if (Current == Item.Flashlight)
        {
            CacheFlashModels();
            yield return Animate(lowerTime, k => flashDrop = Ease(k) * lowerDistance);
            HolsterFlashlight();
        }

        Current = target;

        // yenisini kaldır
        if (target == Item.Lighter)
        {
            EnsureLighter();
            lighterDrop = lowerDistance;
            lighterGO.SetActive(true);
            yield return Animate(raiseTime, k => lighterDrop = (1f - Ease(k)) * lowerDistance);
            yield return OpenLighter();
        }
        else if (target == Item.Flashlight)
        {
            DrawFlashlight();
            flashDrop = lowerDistance;
            yield return Animate(raiseTime, k => flashDrop = (1f - Ease(k)) * lowerDistance);
            flashDrop = 0f;
        }

        IsSwitching = false;
    }

    void CacheFlashModels()
    {
        var list = new System.Collections.Generic.List<Transform>();
        foreach (Transform c in cam)
            if (c.name == "FlashlightModel") list.Add(c);
        if (flashModels.Length != list.Count)
        {
            flashModels = list.ToArray();
            flashBase = new Vector3[flashModels.Length];
            for (int i = 0; i < flashModels.Length; i++) flashBase[i] = flashModels[i].localPosition;
        }
    }

    void HolsterFlashlight()
    {
        if (flashlight == null) return;
        flashWasOn = flashlight.IsOn;
        flashlight.SetOn(false, false);
        flashlight.enabled = false;   // eldeyken F ile açılmasın
        foreach (var m in flashModels) if (m != null) m.gameObject.SetActive(false);
    }

    void DrawFlashlight()
    {
        if (flashlight == null) return;
        CacheFlashModels();
        foreach (var m in flashModels) if (m != null) m.gameObject.SetActive(true);
        flashlight.enabled = true;
        flashlight.SetOn(flashWasOn, flashWasOn);
    }

    // ---------------- Çakmak ----------------

    void EnsureLighter()
    {
        if (lighterGO != null) return;
        lighterGO = Instantiate(lighterModel);
        lighterGO.name = "HeldLighter";
        lighterGO.SetActive(true);
        foreach (var c in lighterGO.GetComponentsInChildren<Collider>()) Destroy(c);
        foreach (var r in lighterGO.GetComponentsInChildren<Renderer>())
        {
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            r.receiveShadows = false;
        }
        lighterRenderers = lighterGO.GetComponentsInChildren<Renderer>();
        lighterGO.transform.localScale = lighterModel.transform.lossyScale * lighterHeldScale;
        foreach (var t in lighterGO.GetComponentsInChildren<Transform>(true))
        {
            if (t.name == "Lid") lid = t;
            else if (t.name == "FlamePoint") flamePoint = t;
        }
        lighterGO.transform.SetPositionAndRotation(HandPosition(lowerDistance), HandRotation());

        if (flamePoint != null)
        {
            lighterFlame = MakeFlame(flamePoint);
            var lg = new GameObject("LighterLight");
            lg.transform.SetParent(flamePoint, false);
            lg.transform.localPosition = Vector3.up * 0.06f;
            lighterLight = lg.AddComponent<Light>();
            lighterLight.type = LightType.Point;
            lighterLight.color = lighterLightColor;
            lighterLight.range = lighterLightRange;
            lighterLight.intensity = 0f;
            lighterLight.shadows = LightShadows.None;
            lighterLight.enabled = false;
        }
    }

    IEnumerator OpenLighter()
    {
        if (lid != null) yield return Animate(0.13f, k => lid.localRotation = Quaternion.Euler(0f, 0f, -125f * k));
        yield return new WaitForSeconds(0.12f);
        if (lighterOpenSound != null) sfx.PlayOneShot(lighterOpenSound, 0.8f);
        if (lighterFlame != null) lighterFlame.Play();
        if (lighterLight != null) lighterLight.enabled = true;
        LighterLit = true;
    }

    IEnumerator CloseLighter()
    {
        if (lighterFlame != null) lighterFlame.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        if (lighterLight != null) lighterLight.enabled = false;
        LighterLit = false;
        if (lid != null) yield return Animate(0.11f, k => lid.localRotation = Quaternion.Euler(0f, 0f, -125f * (1f - k)));
        if (lighterOpenSound != null) sfx.pitch = 1.5f;
        if (lighterOpenSound != null) sfx.PlayOneShot(lighterOpenSound, 0.3f);
        yield return null;
        sfx.pitch = 1f;
    }

    // Şömine gibi sahneler çakmağı elden alıp kendisi hareket ettirir
    public Transform BeginLighterControl()
    {
        if (lighterGO == null) return null;
        lighterExternal = true;
        return lighterGO.transform;
    }

    public IEnumerator ReturnLighter(float time)
    {
        if (lighterGO == null) { lighterExternal = false; yield break; }
        Vector3 p0 = lighterGO.transform.position;
        Quaternion r0 = lighterGO.transform.rotation;
        yield return Animate(time, k =>
        {
            float e = Ease(k);
            lighterGO.transform.position = Vector3.Lerp(p0, HandPosition(0f), e);
            lighterGO.transform.rotation = Quaternion.Slerp(r0, HandRotation(), e);
        });
        lighterExternal = false;
    }

    ParticleSystem MakeFlame(Transform parent)
    {
        var go = new GameObject("LighterFlame");
        go.transform.SetParent(parent, false);
        var ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var m = ps.main;
        m.loop = true; m.playOnAwake = false;
        m.cullingMode = ParticleSystemCullingMode.AlwaysSimulate;   // yoksa ilk parçacık doğmadan "görünmüyor" sayılıp duruyor
        m.startLifetime = new ParticleSystem.MinMaxCurve(0.14f, 0.24f);
        m.startSpeed = 0f;
        m.startSize = new ParticleSystem.MinMaxCurve(0.032f, 0.05f);
        m.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 0.85f, 0.5f), new Color(1f, 0.6f, 0.25f));
        m.simulationSpace = ParticleSystemSimulationSpace.Local;   // World olunca yürürken alev geride kalıyor
        m.maxParticles = 60;
        var e = ps.emission; e.rateOverTime = 50f;
        var sh = ps.shape; sh.shapeType = ParticleSystemShapeType.Sphere; sh.radius = 0.003f;
        var v = ps.velocityOverLifetime; v.enabled = true; v.space = ParticleSystemSimulationSpace.World;
        v.x = new ParticleSystem.MinMaxCurve(0f, 0f); v.y = new ParticleSystem.MinMaxCurve(0.2f, 0.34f); v.z = new ParticleSystem.MinMaxCurve(0f, 0f);
        var sz = ps.sizeOverLifetime; sz.enabled = true;
        sz.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 0.8f), new Keyframe(0.3f, 1f), new Keyframe(1f, 0.2f)));
        var col = ps.colorOverLifetime; col.enabled = true;
        var g = new Gradient();
        g.SetKeys(new[] { new GradientColorKey(new Color(0.55f, 0.7f, 1f), 0f), new GradientColorKey(new Color(1f, 0.85f, 0.5f), 0.25f), new GradientColorKey(new Color(1f, 0.55f, 0.2f), 0.7f), new GradientColorKey(new Color(0.6f, 0.15f, 0.05f), 1f) },
                  new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.12f), new GradientAlphaKey(0.7f, 0.6f), new GradientAlphaKey(0f, 1f) });
        col.color = g;
        var r = go.GetComponent<ParticleSystemRenderer>();
        r.sharedMaterial = flameMaterial;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        r.receiveShadows = false;
        return ps;
    }

    // ---------------- Yardımcılar ----------------

    static float Ease(float k) => k * k * (3f - 2f * k);

    static IEnumerator Animate(float time, System.Action<float> step)
    {
        float t = 0f;
        while (t < time)
        {
            t += Time.deltaTime;
            step(Mathf.Clamp01(t / time));
            yield return null;
        }
        step(1f);
    }
}

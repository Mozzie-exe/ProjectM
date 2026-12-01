using UnityEngine;
using UnityEngine.UI;

// Oyuncunun koşu enerjisi + "nefes" göstergesi.
// Gösterge: ekranın altında hafif kavisli bir yay boyunca dizilmiş ince, hafif parlayan çentikler.
//  - Enerji azaldıkça çentikler uçlardan ortaya doğru söner, renk kemik beyazından kurumuş kana döner.
//  - Yoruldukça kalp atışı hızlanır; yay ve ekran kenarları bu atışla birlikte atar.
//  - Enerji tamamen bitince yay titrer, karakter nefeslenene kadar koşamaz.
public class Stamina : MonoBehaviour
{
    [Header("Değerler")]
    public float maxStamina = 100f;
    [Tooltip("Koşarken saniyede azalma. 100 / 9 = ~11 saniye koşu")]
    public float drainPerSecond = 9f;
    [Tooltip("Dinlenirken saniyede dolma")]
    public float regenPerSecond = 14f;
    [Tooltip("Koşu bittikten sonra dolmaya başlamadan önce bekleme (sn)")]
    public float regenDelay = 1f;
    [Tooltip("Enerji tamamen biterse bu orana dolana kadar koşulamaz")]
    [Range(0f, 1f)] public float exhaustedRecover = 0.3f;

    [Header("Gösterge")]
    public bool showIndicator = true;
    [Tooltip("Eski slider. Gösterge açıkken gizlenir.")]
    public Slider StaminaBar;
    [Range(9, 61)] public int tickCount = 37;
    public float arcRadius = 950f;
    [Range(5f, 60f)] public float arcAngle = 34f;
    public float bottomOffset = 78f;
    public Vector2 tickSize = new Vector2(3f, 20f);
    public Color fullColor = new Color(0.92f, 0.88f, 0.78f, 0.9f);   // kemik
    public Color lowColor = new Color(0.72f, 0.10f, 0.07f, 1f);      // kurumuş kan
    public Color emptyColor = new Color(1f, 1f, 1f, 0.07f);          // sönmüş çentik
    public Color lostColor = new Color(0.50f, 0.05f, 0.03f, 0.8f);   // az önce harcanan

    [Header("Kalp atışı / kenar kararması")]
    public bool heartbeatEffects = true;
    [Range(0f, 1f)] public float vignetteStrength = 0.7f;
    public Color vignetteColor = new Color(0.07f, 0f, 0f, 1f);

    public float Current { get; private set; }
    public float Normalized => maxStamina > 0f ? Current / maxStamina : 0f;
    public bool IsExhausted { get; private set; }
    public bool CanSprint => !IsExhausted && Current > 0f;
    // 0..1, kalp atışı efektinin anlık şiddeti (ses vb. bağlamak istersen)
    public float HeartbeatPulse { get; private set; }

    PlayerMovement movement;
    float sinceSprint = 99f;

    // UI
    GameObject canvasGO;
    RectTransform arcRT;
    CanvasGroup arcGroup;
    Image[] ticks, glows;
    float[] tickPos;
    Image vignetteImg;
    float lagValue = 1f, lagHold, hiddenTimer, exertion, beatPhase, vignetteAlpha;

    void Awake()
    {
        Current = maxStamina;
        movement = GetComponent<PlayerMovement>();
    }

    void Start()
    {
        if (StaminaBar != null) StaminaBar.gameObject.SetActive(false);
        if (showIndicator) BuildUI();
    }

    // PlayerMovement bu karede koşup koşmadığını belirledikten sonra çalışsın diye LateUpdate
    void LateUpdate()
    {
        bool sprinting = movement != null
            ? movement.IsSprinting
            : Input.GetKey(KeyCode.LeftShift) && CanSprint;

        if (sprinting)
        {
            sinceSprint = 0f;
            Current = Mathf.Max(0f, Current - drainPerSecond * Time.deltaTime);
            if (Current <= 0f) IsExhausted = true;
        }
        else
        {
            sinceSprint += Time.deltaTime;
            if (sinceSprint >= regenDelay)
                Current = Mathf.Min(maxStamina, Current + regenPerSecond * Time.deltaTime);
        }

        if (IsExhausted && Normalized >= exhaustedRecover) IsExhausted = false;

        if (canvasGO != null) UpdateUI(sprinting);
    }

    // ---------------- Gösterge ----------------

    void UpdateUI(bool sprinting)
    {
        float dt = Time.deltaTime;
        float f = Normalized;

        // Harcanan kısım kısa süre koyu kırmızı kalır, sonra erir
        if (f >= lagValue) { lagValue = f; lagHold = 0.4f; }
        else if (lagHold > 0f) lagHold -= dt;
        else lagValue = Mathf.MoveTowards(lagValue, f, 0.5f * dt);

        // Kalp atışı: yoruldukça hızlanır
        float targetExertion = IsExhausted ? 1f : (sprinting ? Mathf.Lerp(0.35f, 1f, 1f - f) : (1f - f) * 0.7f);
        exertion = Mathf.MoveTowards(exertion, targetExertion, dt * (targetExertion > exertion ? 0.35f : 0.12f));
        float bpm = Mathf.Lerp(60f, 150f, exertion);
        beatPhase = Mathf.Repeat(beatPhase + dt * bpm / 60f, 1f);
        float beat = Pulse(beatPhase, 0.05f, 0.05f) + 0.6f * Pulse(beatPhase, 0.24f, 0.05f); // lub-dub
        float effect = heartbeatEffects ? Mathf.Max(Mathf.InverseLerp(0.5f, 0f, f), IsExhausted ? 1f : 0f) : 0f;
        HeartbeatPulse = beat * effect;

        ApplyVisuals(f, lagValue, beat, effect, IsExhausted);

        // Görünürlük: koşarken / dolu değilken görünür, dolunca biraz sonra kaybolur. Menü açıkken gizli.
        bool locked = Cursor.lockState == CursorLockMode.Locked;
        bool want = (sprinting || f < 0.999f) && locked;
        hiddenTimer = want ? 0f : hiddenTimer + dt;
        float targetAlpha = locked && (want || hiddenTimer < 1f) ? 1f : 0f;
        arcGroup.alpha = Mathf.MoveTowards(arcGroup.alpha, targetAlpha, dt * (targetAlpha > arcGroup.alpha ? 4f : 1.2f));

        if (vignetteImg != null)
        {
            float target = locked ? vignetteStrength * effect * (0.45f + 0.4f * beat + (IsExhausted ? 0.15f : 0f)) : 0f;
            vignetteAlpha = Mathf.MoveTowards(vignetteAlpha, target, dt * 2.5f);
            var c = vignetteColor; c.a = vignetteAlpha;
            vignetteImg.color = c;
        }
    }

    // Çentiklerin görünümü (anlık değerlerden). f: doluluk, lag: gecikmeli iz, beat: 0..1.6, effect: 0..1
    void ApplyVisuals(float f, float lag, float beat, float effect, bool exhausted)
    {
        Color lit = Color.Lerp(lowColor, fullColor, Mathf.InverseLerp(0.15f, 0.55f, f));
        if (exhausted) lit = Color.Lerp(lowColor * 0.75f, lowColor, Mathf.Clamp01(beat));

        int mid = (ticks.Length - 1) / 2;
        float w = 1f / (mid + 1);
        for (int i = 0; i < ticks.Length; i++)
        {
            float p = tickPos[i];
            float on = Mathf.Clamp01((f - p) / w);
            float lagOn = Mathf.Clamp01((lag - p) / w);
            float lost = Mathf.Max(0f, lagOn - on);

            Color c = Color.Lerp(emptyColor, lit, on);
            c = Color.Lerp(c, lostColor, lost * (1f - on));
            ticks[i].color = c;

            Color g = lit;
            g.a = (0.12f + 0.16f * beat * effect) * on;
            glows[i].color = g;
        }

        float s = 1f + 0.035f * beat * effect;
        arcRT.localScale = new Vector3(s, s, 1f);
        Vector2 jitter = exhausted ? Random.insideUnitCircle * 1.5f : Vector2.zero;
        arcRT.anchoredPosition = new Vector2(0f, bottomOffset) + jitter;
    }

    static float Pulse(float x, float center, float width)
    {
        float d = (x - center) / width;
        return Mathf.Exp(-d * d);
    }

    void BuildUI()
    {
        canvasGO = new GameObject("StaminaUI");
        var canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 90;
        var scaler = canvasGO.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        // Kenar kararması
        if (heartbeatEffects)
        {
            var v = new GameObject("Vignette", typeof(RectTransform));
            v.transform.SetParent(canvasGO.transform, false);
            var vrt = (RectTransform)v.transform;
            vrt.anchorMin = Vector2.zero; vrt.anchorMax = Vector2.one;
            vrt.offsetMin = vrt.offsetMax = Vector2.zero;
            vignetteImg = v.AddComponent<Image>();
            vignetteImg.sprite = MakeVignetteSprite();
            vignetteImg.color = Color.clear;
            vignetteImg.raycastTarget = false;
        }

        // Yay
        var root = new GameObject("Arc", typeof(RectTransform));
        root.transform.SetParent(canvasGO.transform, false);
        arcRT = (RectTransform)root.transform;
        arcRT.anchorMin = arcRT.anchorMax = new Vector2(0.5f, 0f);
        arcRT.pivot = new Vector2(0.5f, 0.5f);
        arcRT.sizeDelta = Vector2.zero;
        arcRT.anchoredPosition = new Vector2(0f, bottomOffset);
        arcGroup = root.AddComponent<CanvasGroup>();
        arcGroup.alpha = 0f;
        arcGroup.interactable = false;
        arcGroup.blocksRaycasts = false;

        Sprite pill = MakePillSprite();
        Sprite glow = MakeGlowSprite();

        int n = tickCount | 1; // tek sayı: tam ortada bir çentik olsun
        int mid = (n - 1) / 2;
        ticks = new Image[n];
        glows = new Image[n];
        tickPos = new float[n];

        var glowLayer = new GameObject("Glow", typeof(RectTransform)).transform;
        glowLayer.SetParent(root.transform, false);
        var tickLayer = new GameObject("Ticks", typeof(RectTransform)).transform;
        tickLayer.SetParent(root.transform, false);

        for (int i = 0; i < n; i++)
        {
            float t = n > 1 ? (float)i / (n - 1) : 0.5f;
            float ang = Mathf.Lerp(-arcAngle * 0.5f, arcAngle * 0.5f, t) * Mathf.Deg2Rad;
            Vector2 pos = new Vector2(Mathf.Sin(ang) * arcRadius, Mathf.Cos(ang) * arcRadius - arcRadius);
            float p = (float)Mathf.Abs(i - mid) / (mid + 1);
            tickPos[i] = p;

            // ortadakiler uzun, uçlara doğru kısalır
            float h = tickSize.y * Mathf.Lerp(1f, 0.45f, p * p);

            var g = MakeImage("g" + i, glowLayer, glow, Image.Type.Simple);
            var grt = (RectTransform)g.transform;
            grt.anchoredPosition = pos;
            grt.sizeDelta = new Vector2(tickSize.x * 3.4f, h * 2.6f);
            grt.localRotation = Quaternion.Euler(0f, 0f, -ang * Mathf.Rad2Deg);
            glows[i] = g;

            var k = MakeImage("t" + i, tickLayer, pill, Image.Type.Sliced);
            var krt = (RectTransform)k.transform;
            krt.anchoredPosition = pos;
            krt.sizeDelta = new Vector2(tickSize.x, h);
            krt.localRotation = Quaternion.Euler(0f, 0f, -ang * Mathf.Rad2Deg);
            ticks[i] = k;
        }

        ApplyVisuals(1f, 1f, 0f, 0f, false);
    }

    static Image MakeImage(string name, Transform parent, Sprite sprite, Image.Type type)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var img = go.AddComponent<Image>();
        img.sprite = sprite;
        img.type = type;
        img.raycastTarget = false;
        return img;
    }

    static Texture2D NewTex(int s)
    {
        var tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;
        return tex;
    }

    // Yuvarlak uçlu çentik (9-slice)
    static Sprite MakePillSprite()
    {
        const int s = 32;
        var tex = NewTex(s);
        float r = s * 0.5f;
        for (int y = 0; y < s; y++)
            for (int x = 0; x < s; x++)
            {
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(r, r));
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Clamp01(r - d)));
            }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, s, s), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(15, 15, 15, 15));
    }

    // Yumuşak parıltı
    static Sprite MakeGlowSprite()
    {
        const int s = 64;
        var tex = NewTex(s);
        for (int y = 0; y < s; y++)
            for (int x = 0; x < s; x++)
            {
                float dx = (x + 0.5f) / s * 2f - 1f;
                float dy = (y + 0.5f) / s * 2f - 1f;
                float a = Mathf.Exp(-(dx * dx + dy * dy) * 4.5f);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
            }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, s, s), new Vector2(0.5f, 0.5f), 100f);
    }

    // Ortası şeffaf, kenarları koyu
    static Sprite MakeVignetteSprite()
    {
        const int s = 128;
        var tex = NewTex(s);
        for (int y = 0; y < s; y++)
            for (int x = 0; x < s; x++)
            {
                float dx = (x + 0.5f) / s * 2f - 1f;
                float dy = (y + 0.5f) / s * 2f - 1f;
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                float a = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.45f, 1.3f, d));
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
            }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, s, s), new Vector2(0.5f, 0.5f), 100f);
    }

    void OnDestroy()
    {
        if (canvasGO != null) Destroy(canvasGO);
    }
}

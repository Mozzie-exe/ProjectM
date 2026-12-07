using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Tab (veya J) ile Wayne'in not defterini açar: sol sayfada el yazısıyla bulunan ipuçları (seçili olan kırmızı okla,
// henüz bakılmamış olan kırmızı yıldızla), bulunmamışlar soluk boş satır; sağ sayfada seçilenin resmi bantla
// yapıştırılmış ve altında yorumu. Kağıt koyu ve eskimiş, arkada karanlık sahne görünür, kenarlar fener ışığı gibi kararır.
// W/S (ya da oklar) seçer, fareyle de tıklanır.
public class NotebookUI : MonoBehaviour
{
    public KeyCode toggleKey = KeyCode.Tab;
    public KeyCode altToggleKey = KeyCode.J;

    [Header("Sesler (SFX kanalı, 2B)")]
    [Tooltip("Kapak ayrılırken")] public AudioClip openClip;
    [Tooltip("Kapanış başında")] public AudioClip closeClip;
    [Range(0f, 1f)] public float sfxVolume = 0.8f;

    static readonly Color Ink = new Color(0.16f, 0.12f, 0.08f);
    static readonly Color RedInk = new Color(0.5f, 0.09f, 0.07f);
    static readonly Color FadedInk = new Color(0.16f, 0.12f, 0.08f, 0.3f);

    const float BookW = 1320f, BookH = 760f, PageW = 660f;
    const float ListTop = 150f, ListBottom = 50f, MaxRowH = 54f;
    const float BookY = 20f;
    static readonly Color CoverColor = new Color(0.13f, 0.09f, 0.06f);

    GameObject root;
    RectTransform book, frontCover;
    CanvasGroup backdrop;
    readonly List<CanvasGroup> contentGroups = new List<CanvasGroup>();
    readonly List<GameObject> leftHalf = new List<GameObject>();   // kapak kapalıyken görünmeyen sol yarı
    AudioSource sfx;
    readonly NotebookFlow flow = new NotebookFlow();
    RectTransform leftPage, rightPage, listRoot, photoArea, photo;
    RawImage image;
    AspectRatioFitter fitter;
    Text detail, empty, header, counter, hint;
    readonly List<GameObject> rows = new List<GameObject>();
    readonly List<Notebook.Entry> shown = new List<Notebook.Entry>();
    readonly HashSet<Notebook.Entry> seen = new HashSet<Notebook.Entry>();
    int selected = -1;

    void Start()
    {
        Build();
        if (Notebook.Instance != null) Notebook.Instance.EntryAdded += OnEntryAdded;
    }

    void OnDestroy()
    {
        if (Notebook.Instance != null) Notebook.Instance.EntryAdded -= OnEntryAdded;
        if (root != null) Destroy(root.transform.parent.gameObject);
    }

    void OnEntryAdded(Notebook.Entry e)
    {
        HudMessage.Show(AddedText(e.title), 3.5f);
    }

    public static string AddedText(string title) => Loc.F("Not defterine eklendi: {0}   [Tab]", Loc.T(title));

    public static string CounterText(int found, int total) => Loc.F("Bulunan: {0} / {1}", found, total);

    // Sahnedeki ipucu sayısı; sahne dışından eklenen bir kayıt olursa bulunandan az gösterilmez
    public static int TotalClues(int sceneClues, int found) => Mathf.Max(sceneClues, found);

    // Seçimi bir satır taşır, listenin uçlarında durur
    public static int Step(int index, int count, int delta) => count <= 0 ? 0 : Mathf.Clamp(index + delta, 0, count - 1);

    void Update()
    {
        if (!ReadableView.IsOpen && CanToggle(flow.Current != NotebookFlow.State.Hidden, PlayerControlLock.IsLocked)) HandleInput();
        Animate();
    }

    void HandleInput()
    {
        var s = flow.Current;
        bool visible = s == NotebookFlow.State.Opening || s == NotebookFlow.State.Open;
        if (Input.GetKeyDown(toggleKey) || Input.GetKeyDown(altToggleKey)) { if (visible) BeginClose(); else BeginOpen(); return; }
        if (!visible) return;
        if (Input.GetKeyDown(KeyCode.Escape)) { BeginClose(); return; }
        if (s != NotebookFlow.State.Open) return;   // açılırken seçim değişmez
        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow)) Select(Step(selected, shown.Count, -1));
        else if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow)) Select(Step(selected, shown.Count, 1));
    }

    // Başka bir şey (sinematik, kapı bakışı) oyuncuyu kilitlemişken not defteri açılmaz; açıksa kapatılabilir
    public static bool CanToggle(bool open, bool locked) => open || !locked;

    // Kapalıdan açılırken kilit bir kez alınır; kapanırken geri açılırsa (yarıda) yeniden alınmaz
    void BeginOpen()
    {
        bool fromHidden = flow.Current == NotebookFlow.State.Hidden;
        if (!flow.Open()) return;
        if (fromHidden)
        {
            root.SetActive(true);
            PlayerControlLock.Push();
            Rebuild();
        }
        Apply();
    }

    void BeginClose()
    {
        if (flow.Close()) Play(closeClip);
    }

    // Gerçek zamanla akar: duraklatma animasyonu dondurmaz
    void Animate()
    {
        if (flow.Current == NotebookFlow.State.Hidden) return;
        var cue = flow.Tick(Time.unscaledDeltaTime);
        if (cue == NotebookFlow.Cue.OpenSound) Play(openClip);
        if (cue == NotebookFlow.Cue.Hidden)
        {
            root.SetActive(false);
            PlayerControlLock.Pop();
            return;
        }
        Apply();
    }

    // Akışın o anki zamanını ekrana uygular: karartma, kalkan defter, dönen kapak, beliren yazılar
    void Apply()
    {
        float t = flow.T;
        backdrop.alpha = NotebookOpenMath.DimAlpha(t);
        book.anchoredPosition = new Vector2(0f, BookY - NotebookOpenMath.BookRise(t));

        // Kapak 90°'yi geçene kadar sağ yarıyı örter, sol yarı yok; geçince sol sayfa açılmış olur
        float angle = NotebookOpenMath.CoverAngle(t);
        bool coverUp = angle < 90f;
        frontCover.gameObject.SetActive(coverUp);
        if (coverUp) frontCover.localRotation = Quaternion.Euler(0f, angle, 0f);
        foreach (var g in leftHalf) g.SetActive(!coverUp);

        float alpha = NotebookOpenMath.ContentAlpha(t);
        bool live = flow.Current == NotebookFlow.State.Open;   // tıklama yalnız tam açıkken
        foreach (var g in contentGroups)
        {
            g.alpha = alpha;
            g.interactable = live;
            g.blocksRaycasts = live;
        }
    }

    void Play(AudioClip clip)
    {
        if (clip != null && sfx != null) sfx.PlayOneShot(clip, sfxVolume);
    }

    // ---------- kurulum ----------

    void Build()
    {
        var canvas = UiFactory.CreateCanvas("NotebookUI", 115);
        root = UiFactory.Rect("NotebookRoot", canvas.transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero).gameObject;

        // Arkada sahne görünsün ama kararsın; kenarlar fener ışığı gibi daha da koyu (açılışta yavaşça gelir)
        var backdropRt = UiFactory.Rect("Backdrop", root.transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        backdrop = backdropRt.gameObject.AddComponent<CanvasGroup>();
        UiFactory.Panel("Dim", backdropRt, new Color(0f, 0f, 0f, 0.55f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        var vignette = UiFactory.Rect("Vignette", backdropRt, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero).gameObject.AddComponent<RawImage>();
        vignette.texture = VignetteTexture();
        vignette.raycastTarget = false;

        book = Centered("Book", root.transform, BookW + 28f, BookH + 28f, new Vector2(0f, BookY));
        // Arka kapak iki yarı: sol yarı yalnız kapak açılınca görünür
        leftHalf.Add(UiFactory.Panel("CoverL", book, CoverColor, Vector2.zero, new Vector2(0.5f, 1f), Vector2.zero, Vector2.zero).gameObject);
        UiFactory.Panel("CoverR", book, CoverColor, new Vector2(0.5f, 0f), Vector2.one, Vector2.zero, Vector2.zero);

        var paper = PaperTexture();
        leftPage = Page("LeftPage", book, paper, true);
        rightPage = Page("RightPage", book, paper, false);
        leftHalf.Add(leftPage.gameObject);

        // Cilt: ortada koyu çizgi, iki yanında hafif gölge
        var spine = Centered("Spine", book, 6f, BookH, Vector2.zero);
        spine.gameObject.AddComponent<Image>().color = new Color(0.1f, 0.07f, 0.05f);
        var shadowL = Centered("SpineShadowL", book, 40f, BookH, new Vector2(-23f, 0f));
        shadowL.gameObject.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.16f);
        leftHalf.Add(shadowL.gameObject);
        Centered("SpineShadowR", book, 40f, BookH, new Vector2(23f, 0f)).gameObject.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.16f);

        // Ön kapak: sağ yarıyı örter, cilt çizgisi etrafında sola döner
        frontCover = UiFactory.Rect("FrontCover", book, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        frontCover.pivot = new Vector2(0f, 0.5f);
        frontCover.sizeDelta = new Vector2(PageW + 14f, BookH + 28f);
        frontCover.anchoredPosition = Vector2.zero;
        frontCover.gameObject.AddComponent<Image>().color = CoverColor;
        // kapakta ince, biraz açık bir çerçeve: kapalı defter düz bir kutu gibi durmasın
        var frameColor = new Color(0.27f, 0.2f, 0.13f, 0.85f);
        const float In = 34f, W = 2f;
        UiFactory.Panel("FrameT", frontCover, frameColor, new Vector2(0f, 1f), Vector2.one, new Vector2(In, -In - W), new Vector2(-In, -In));
        UiFactory.Panel("FrameB", frontCover, frameColor, Vector2.zero, new Vector2(1f, 0f), new Vector2(In, In), new Vector2(-In, In + W));
        UiFactory.Panel("FrameL", frontCover, frameColor, Vector2.zero, new Vector2(0f, 1f), new Vector2(In, In), new Vector2(In + W, -In));
        UiFactory.Panel("FrameR", frontCover, frameColor, new Vector2(1f, 0f), Vector2.one, new Vector2(-In - W, In), new Vector2(-In, -In));
        frontCover.gameObject.SetActive(false);

        // Sayfalardaki yazılar ayrı gruplarda: açılışın sonunda belirir, yalnız tam açıkken tıklanır
        var leftContent = ContentGroup("LeftContent", leftPage);
        var rightContent = ContentGroup("RightContent", rightPage);

        // Sol sayfa: kırmızı kenar çizgisi, başlık, sayaç, liste
        var margin = TopRect("Margin", leftPage, 74f, PageW - 76f, 0f, BookH);
        margin.gameObject.AddComponent<Image>().color = new Color(0.55f, 0.14f, 0.1f, 0.35f);
        margin.SetAsFirstSibling();   // çizgi kağıdın parçası, yazıların altında
        header = PaperText("Header", leftContent, 34, TextAnchor.LowerLeft, 92f, 200f, 40f, 70f, Ink);
        counter = PaperText("Counter", leftContent, 22, TextAnchor.LowerRight, 380f, 40f, 46f, 60f, Ink);
        listRoot = TopRect("List", leftContent, 0f, 0f, ListTop, BookH - ListTop - ListBottom);

        // Sağ sayfa: bantlı resim ve yorum
        photoArea = TopRect("PhotoArea", rightContent, 70f, 70f, 60f, 440f);
        photo = UiFactory.Rect("Photo", photoArea, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        photo.gameObject.AddComponent<Image>().color = new Color(0.9f, 0.86f, 0.76f);   // fotoğraf/kağıt kenarı
        fitter = photo.gameObject.AddComponent<AspectRatioFitter>();
        fitter.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
        image = UiFactory.Rect("Image", photo, Vector2.zero, Vector2.one, new Vector2(10f, 10f), new Vector2(-10f, -10f)).gameObject.AddComponent<RawImage>();
        image.raycastTarget = false;
        var tape = UiFactory.Rect("Tape", photo, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(-55f, -14f), new Vector2(55f, 18f));
        tape.gameObject.AddComponent<Image>().color = new Color(0.86f, 0.8f, 0.6f, 0.72f);
        tape.localRotation = Quaternion.Euler(0f, 0f, 4f);

        detail = PaperText("Detail", rightContent, 24, TextAnchor.UpperLeft, 70f, 60f, 530f, 190f, Ink);
        empty = PaperText("Empty", rightContent, 28, TextAnchor.MiddleCenter, 60f, 60f, 260f, 200f, FadedInk);

        // Defterin altında, karanlıkta: tuşlar
        hint = UiFactory.Label("Hint", root.transform, 20, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-600f, -BookH / 2f - 40f), new Vector2(600f, -BookH / 2f - 8f));
        hint.color = new Color(0.66f, 0.62f, 0.55f);
        contentGroups.Add(hint.gameObject.AddComponent<CanvasGroup>());

        // Defter sesleri: konumsuz, SFX kanalından (oyuncunun Efekt ayarına uyar)
        sfx = gameObject.AddComponent<AudioSource>();
        sfx.playOnAwake = false;
        sfx.spatialBlend = 0f;
        sfx.outputAudioMixerGroup = GameAudio.Group(AudioChannel.SFX);

        root.SetActive(false);
    }

    RectTransform ContentGroup(string name, RectTransform page)
    {
        var rt = UiFactory.Rect(name, page, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        contentGroups.Add(rt.gameObject.AddComponent<CanvasGroup>());
        return rt;
    }

    RectTransform Page(string name, RectTransform book, Texture paper, bool left)
    {
        var page = UiFactory.Rect(name, book, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        page.sizeDelta = new Vector2(PageW, BookH);
        page.anchoredPosition = new Vector2(left ? -PageW / 2f : PageW / 2f, 0f);
        var img = page.gameObject.AddComponent<RawImage>();
        img.texture = paper;
        img.uvRect = left ? new Rect(0f, 0f, 1f, 1f) : new Rect(1f, 0f, -1f, 1f);   // sağ sayfa aynalı: yanık kenar dışta
        return page;
    }

    static RectTransform Centered(string name, Transform parent, float w, float h, Vector2 pos)
    {
        var rt = UiFactory.Rect(name, parent, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        rt.sizeDelta = new Vector2(w, h);
        rt.anchoredPosition = pos;
        return rt;
    }

    // Üstten konumlu dikdörtgen: soldan/sağdan boşluk, üstten uzaklık, yükseklik (piksel)
    static RectTransform TopRect(string name, Transform parent, float left, float right, float top, float height)
        => UiFactory.Rect(name, parent, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(left, -top - height), new Vector2(-right, -top));

    // Kağıda yazılmış el yazısı: gölgesiz, mürekkep renginde
    static Text PaperText(string name, Transform parent, int size, TextAnchor anchor, float left, float right, float top, float height, Color color)
    {
        var rt = TopRect(name, parent, left, right, top, height);
        var t = rt.gameObject.AddComponent<Text>();
        t.font = UiFactory.DefaultFont;
        t.fontSize = size;
        t.alignment = anchor;
        t.raycastTarget = false;
        t.horizontalOverflow = HorizontalWrapMode.Wrap;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        UiFactory.UseHand(t);
        t.color = color;
        return t;
    }

    // ---------- içerik ----------

    void Rebuild()
    {
        foreach (var r in rows) Destroy(r);
        rows.Clear();
        shown.Clear();

        var entries = Notebook.Instance != null ? Notebook.Instance.Entries : null;
        if (entries != null) shown.AddRange(entries);
        int found = shown.Count;
        int total = TotalClues(FindObjectsByType<ClueItem>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length, found);

        // Defter açıkken dil değişemez (duraklatma kilitliyken açılmıyor); yazılar her açılışta çevrilir
        header.text = Loc.T("Not Defteri");
        counter.text = CounterText(found, total);
        hint.text = Loc.T("W/S  seç     [Tab]  Kapat");
        empty.text = Loc.T("Henüz bir şey bulmadım.");
        empty.gameObject.SetActive(found == 0);
        photo.gameObject.SetActive(false);
        detail.text = "";

        float listH = BookH - ListTop - ListBottom;
        float rowH = Mathf.Min(MaxRowH, listH / Mathf.Max(1, total));
        int fontSize = Mathf.RoundToInt(Mathf.Min(26f, rowH * 0.5f));

        for (int i = 0; i < total; i++)
        {
            // defter çizgisi: yazı çizginin üstüne oturur
            var line = TopRect("Line" + i, listRoot, 8f, 30f, (i + 1) * rowH - 2f, 2f);
            line.gameObject.AddComponent<Image>().color = new Color(0.3f, 0.33f, 0.4f, 0.3f);
            rows.Add(line.gameObject);

            var row = TopRect("Row" + i, listRoot, 0f, 30f, i * rowH, rowH);
            rows.Add(row.gameObject);
            if (i >= found)
            {
                PaperText("Blank", row, fontSize, TextAnchor.LowerLeft, 92f, 0f, 0f, rowH - 4f, FadedInk).text = (i + 1) + ".  .  .  .";
                continue;
            }

            int index = i;
            var hit = row.gameObject.AddComponent<Image>();
            hit.color = Color.clear;   // tıklama alanı
            row.gameObject.AddComponent<Button>().onClick.AddListener(() => Select(index));

            var arrow = PaperText("Arrow", row, fontSize, TextAnchor.LowerLeft, 50f, 0f, 0f, rowH - 4f, RedInk);
            arrow.text = "›";
            var label = PaperText("Text", row, fontSize, TextAnchor.LowerLeft, 92f, 40f, 0f, rowH - 4f, Ink);
            label.text = (i + 1) + ". " + Loc.T(shown[i].title);
            // Uzun başlık (ör. çevirisi Türkçesinden uzun olan) satırdan taşmasın: sığana kadar küçülür
            label.resizeTextForBestFit = true;
            label.resizeTextMinSize = Mathf.RoundToInt(label.fontSize * 0.6f);
            label.resizeTextMaxSize = label.fontSize;
            var star = PaperText("New", row, fontSize, TextAnchor.LowerRight, 0f, 0f, 0f, rowH - 4f, RedInk);
            star.text = "*";
            var underline = UiFactory.Rect("Underline", row, new Vector2(0f, 0f), new Vector2(0f, 0f), Vector2.zero, Vector2.zero);
            underline.gameObject.AddComponent<Image>().color = new Color(RedInk.r, RedInk.g, RedInk.b, 0.75f);
        }

        selected = -1;
        if (found > 0) Select(found - 1);
    }

    // rows içinde her bulunan ipucu için: çizgi, satır (sırayla)
    GameObject RowOf(int index) => index >= 0 && index * 2 + 1 < rows.Count ? rows[index * 2 + 1] : null;

    void Select(int index)
    {
        if (index < 0 || index >= shown.Count) return;
        selected = index;
        var e = shown[index];
        seen.Add(e);

        for (int i = 0; i < shown.Count; i++)
        {
            var row = RowOf(i);
            if (row == null) continue;
            bool on = i == index;
            row.transform.Find("Arrow").gameObject.SetActive(on);
            row.transform.Find("New").gameObject.SetActive(!seen.Contains(shown[i]));
            var label = row.transform.Find("Text").GetComponent<Text>();
            var underline = (RectTransform)row.transform.Find("Underline");
            underline.gameObject.SetActive(on);
            if (on)
            {
                float w = Mathf.Min(label.preferredWidth, PageW - 92f - 70f);
                underline.offsetMin = new Vector2(92f, 6f);
                underline.offsetMax = new Vector2(92f + w, 8f);
            }
        }

        var front = e.Front(Loc.Current);
        photo.gameObject.SetActive(front != null);
        image.texture = front;
        if (front != null)
        {
            fitter.aspectRatio = (float)front.width / front.height;
            photo.localRotation = Quaternion.Euler(0f, 0f, ((index * 37) % 7 - 3) * 0.7f);   // her kağıt biraz farklı eğik
        }
        detail.text = Loc.T(string.IsNullOrEmpty(e.comment) ? e.text : e.comment);
    }

    // ---------- dokular (bir kez üretilir) ----------

    static Texture2D paperTex, vignetteTex;

    // Koyu, sararmış kağıt: lekeli, kenarları yanık
    static Texture2D PaperTexture()
    {
        if (paperTex != null) return paperTex;
        const int W = 256, H = 296;
        paperTex = new Texture2D(W, H, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, name = "NotebookPaper" };
        var baseCol = new Color(0.6f, 0.52f, 0.38f);
        var px = new Color[W * H];
        for (int y = 0; y < H; y++)
        for (int x = 0; x < W; x++)
        {
            float u = x / (float)W, v = y / (float)H;
            float mottle = Mathf.PerlinNoise(u * 5f + 3.1f, v * 5f + 7.7f) * 0.6f + Mathf.PerlinNoise(u * 19f, v * 19f) * 0.4f;
            float stain = Mathf.Clamp01((Mathf.PerlinNoise(u * 2.3f + 11f, v * 2.3f + 5f) - 0.62f) * 4f);
            float edge = Mathf.Min(Mathf.Min(u, v), 1f - v) * 9f;        // dış kenar (sol, üst, alt) yanık; cilt tarafı değil
            float burn = 1f - Mathf.Clamp01(edge);
            float k = 0.86f + mottle * 0.2f - stain * 0.12f - burn * burn * 0.45f;
            px[y * W + x] = new Color(baseCol.r * k, baseCol.g * k * 0.98f, baseCol.b * k * 0.93f, 1f);
        }
        paperTex.SetPixels(px);
        paperTex.Apply();
        return paperTex;
    }

    // Ortası açık, kenarları kararan halka (fener ışığında okuma hissi)
    static Texture2D VignetteTexture()
    {
        if (vignetteTex != null) return vignetteTex;
        const int S = 128;
        vignetteTex = new Texture2D(S, S, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, name = "NotebookVignette" };
        var px = new Color[S * S];
        for (int y = 0; y < S; y++)
        for (int x = 0; x < S; x++)
        {
            float dx = (x + 0.5f) / S * 2f - 1f, dy = (y + 0.5f) / S * 2f - 1f;
            float d = Mathf.Sqrt(dx * dx + dy * dy) / 1.414f;
            px[y * S + x] = new Color(0f, 0f, 0f, Mathf.SmoothStep(0f, 0.85f, Mathf.InverseLerp(0.35f, 1f, d)));
        }
        vignetteTex.SetPixels(px);
        vignetteTex.Apply();
        return vignetteTex;
    }
}

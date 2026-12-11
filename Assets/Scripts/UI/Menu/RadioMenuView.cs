using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Ana menü ve duraklatma menüsünün ortak görünümü: yazı tabanlı liste, radyo frekans göstergesi,
// parazit katmanı, Ayarlar paneli (hassasiyet + ses) ve seçim/hover sesleri.
// Hangi tuşun ne yaptığına sahibi (MainMenu / PauseMenu) karar verir; bu sınıf sadece görünüm ve gezinme.
public class RadioMenuView : MonoBehaviour
{
    public static readonly Color Idle = new Color(0.55f, 0.55f, 0.55f);

    [Header("Görünüm")]
    public Font font;   // boşsa Resources/Fonts/CourierPrime/CourierPrime-Regular
    public RadioUiAudio radio;
    public int sortingOrder = 200;
    public bool leftShade = true;

    [Header("Ayarlar yazıları")]
    public string settingsLabel = "Settings";
    public string sensitivityLabel = "Sensitivity";
    public string soundLabel = "Sound";
    public string backLabel = "Back";
    public string languageLabel = "Language";
    public string invertLabel = "Invert Y";
    public string musicLabel = "Music";
    public string effectsLabel = "Effects";
    public string brightnessLabel = "Brightness";
    public string fullscreenLabel = "Fullscreen";
    public string subtitlesLabel = "Subtitles";
    public string fovLabel = "Field of view";
    public string headBobLabel = "Head bob";
    public string frameLimitLabel = "Frame limit";
    public string qualityLabel = "Quality";
    public string onLabel = "On";
    public string offLabel = "Off";
    public string hint = "W/S  select     Enter  confirm     Esc  back";

    [Header("Onay yazıları")]
    public string yesLabel = "Yes";
    public string noLabel = "No";

    public Canvas Canvas { get; private set; }
    public CanvasGroup Root { get; private set; }
    public CanvasGroup MainList { get; private set; }
    public MenuStatic Static { get; private set; }
    public Image Black { get; private set; }
    public bool InSettings { get; private set; }
    public bool InConfirm { get; private set; }   // "emin misin?" sorusu açık
    public bool Busy { get; set; }   // geçiş sırasında girdi alma

    CanvasGroup settingsGroup, confirmGroup;
    GameObject confirmNo;
    string confirmQuestion = "", confirmDetail = "";
    System.Action confirmYes;
    Text tuner;
    GameObject firstMain, firstSettings, lastSelected;
    readonly Dictionary<GameObject, MenuText> texts = new Dictionary<GameObject, MenuText>();
    // Seçili dilde gösterilen yazılar ve çevrilmemiş halleri (dil değişince yeniden yazılır)
    readonly List<(Text text, string source, bool upper)> localized = new List<(Text, string, bool)>();
    // Ayarlar satırları (tablo sırasıyla), her satırın etiketi ve dil değişince yenilenen değer yazıları
    readonly List<Selectable> settingsRows = new List<Selectable>();
    readonly List<(GameObject row, Text label)> rowLabels = new List<(GameObject, Text)>();
    readonly List<System.Action> valueRefresh = new List<System.Action>();

    public IReadOnlyList<Selectable> SettingsRows => settingsRows;

    // Satır düzeni (1920×1080 referans): etiket, kaydırıcı, değer
    const float LabelX = 160f, SliderX = 560f, SliderW = 440f, ValueX = 1030f;
    // 14 satır, frekans göstergesi (y 225) ile ipucu (y -440) arasına sığar
    const float HeaderY = 195f, FirstRowY = 150f, RowStep = 42f;
    const int RowFont = 32, ValueFont = 26;

    // Büyük harf başlık: Türkçede "Dil" → "DİL" (invariant "DIL" yapardı)
    public static string Header(string label)
        => Loc.Upper(Loc.T(label), Loc.Current);

    public static string LanguageName(Language l) => l == Language.Turkish ? "Türkçe" : "English";

    void Retranslate()
    {
        if (this == null) { Loc.Changed -= Retranslate; return; }
        foreach (var l in localized)
            if (l.text) l.text.text = l.upper ? Header(l.source) : Loc.T(l.source);
        foreach (var r in valueRefresh) r();
    }

    void OnDestroy() => Loc.Changed -= Retranslate;

    Text Localized(Text t, string source, bool upper = false)
    {
        localized.Add((t, source, upper));
        t.text = upper ? Header(source) : Loc.T(source);
        return t;
    }

    // ------------------------------------------------------------------ kurulum
    public void Build(string canvasName, float tunerY)
    {
        if (font == null) font = Resources.Load<Font>("Fonts/CourierPrime/CourierPrime-Regular");
        if (EventSystem.current == null) new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        Loc.Changed -= Retranslate;
        Loc.Changed += Retranslate;   // OnEnable yerine burada: Editor testinde de çalışsın

        var go = new GameObject(canvasName, typeof(RectTransform));
        go.transform.SetParent(transform, false);
        Canvas = go.AddComponent<Canvas>();
        Canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        Canvas.sortingOrder = sortingOrder;
        var scaler = go.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;
        go.AddComponent<GraphicRaycaster>();
        Root = go.AddComponent<CanvasGroup>();

        if (leftShade)
        {
            var shade = NewImage("Shade", go.transform, Color.white);
            Full(shade.rectTransform);
            shade.sprite = Sprite.Create(GradientTex(), new Rect(0, 0, 256, 1), new Vector2(0.5f, 0.5f));
            shade.raycastTarget = false;
        }

        var st = new GameObject("Static", typeof(RectTransform));
        st.transform.SetParent(go.transform, false);
        Full((RectTransform)st.transform);
        st.AddComponent<RawImage>();
        Static = st.AddComponent<MenuStatic>();

        tuner = NewText("Tuner", go.transform, "", 22, new Vector2(164f, tunerY));
        tuner.color = new Color(1f, 1f, 1f, 0.35f);

        MainList = Group("Main", go.transform);
        BuildSettings(go.transform);
        BuildConfirm(go.transform);

        var h = Localized(NewText("Hint", go.transform, "", 18, new Vector2(164f, -440f)), hint);
        h.color = new Color(1f, 1f, 1f, 0.22f);
        h.rectTransform.sizeDelta = new Vector2(1200f, 40f);

        Black = NewImage("Black", go.transform, Color.clear);
        Full(Black.rectTransform);
        Black.raycastTarget = false;
    }

    void BuildSettings(Transform parent)
    {
        settingsGroup = Group("Settings", parent);
        var head = Localized(NewText("Header", settingsGroup.transform, "", 26, new Vector2(164f, HeaderY)), settingsLabel, true);
        head.color = new Color(1f, 1f, 1f, 0.4f);

        settingsRows.Clear(); rowLabels.Clear(); valueRefresh.Clear();
        int row = 0;
        float Y() => FirstRowY - RowStep * row++;

        AddSliderRow("Sens", sensitivityLabel, Y(), GameSettings.MinSensitivity, GameSettings.MaxSensitivity,
            GameSettings.Sensitivity, v => GameSettings.Sensitivity = v, Num);
        AddChoiceRow("Invert", invertLabel, Y(), () => OnOff(GameSettings.InvertY),
            _ => GameSettings.InvertY = !GameSettings.InvertY);
        AddSliderRow("Fov", fovLabel, Y(), GameSettings.MinFov, GameSettings.MaxFov, GameSettings.Fov,
            v => GameSettings.Fov = Mathf.Round(v), v => Mathf.RoundToInt(v) + "°");
        AddSliderRow("Bob", headBobLabel, Y(), 0f, 1f, GameSettings.HeadBob, v => GameSettings.HeadBob = v, Percent);
        AddSliderRow("Vol", soundLabel, Y(), 0f, 1f, GameSettings.Volume, v => GameSettings.Volume = v, Percent);
        AddSliderRow("Music", musicLabel, Y(), 0f, 1f, GameSettings.MusicVolume, v => GameSettings.MusicVolume = v, Percent);
        AddSliderRow("Effects", effectsLabel, Y(), 0f, 1f, GameSettings.SfxVolume, v => GameSettings.SfxVolume = v, Percent);
        AddSliderRow("Brightness", brightnessLabel, Y(), -1f, 1f, GameSettings.Brightness, v => GameSettings.Brightness = v,
            v => Signed(GameSettings.BrightnessStep(v)));
        // Kalite: Düşük → Orta → Yüksek, iki yönde döner (seviye adları Proje Ayarları > Quality'den)
        AddChoiceRow("Quality", qualityLabel, Y(), () => Loc.T(QualitySettings.names[GameSettings.Quality]),
            d => { int n = QualitySettings.names.Length; GameSettings.Quality = ((GameSettings.Quality + d) % n + n) % n; });
        AddChoiceRow("Fullscreen", fullscreenLabel, Y(), () => OnOff(GameSettings.Fullscreen),
            _ => GameSettings.Fullscreen = !GameSettings.Fullscreen);
        // Kare sınırı: VSync → 30 → 60 → 120 → 144 → Sınırsız, iki yönde döner
        AddChoiceRow("FrameLimit", frameLimitLabel, Y(), () => Loc.T(GameSettings.FrameLimitOptions[GameSettings.FrameLimit]),
            d => { int n = GameSettings.FrameLimitOptions.Length; GameSettings.FrameLimit = ((GameSettings.FrameLimit + d) % n + n) % n; });
        AddChoiceRow("Subtitles", subtitlesLabel, Y(), () => OnOff(GameSettings.Subtitles),
            _ => GameSettings.Subtitles = !GameSettings.Subtitles);
        // Dil: iki seçenek, her adım Türkçe ↔ English
        AddChoiceRow("Lang", languageLabel, Y(), () => LanguageName(Loc.Current),
            _ => Loc.Current = Loc.Current == Language.Turkish ? Language.English : Language.Turkish);

        var back = AddItem(settingsGroup, backLabel, Y(), () => ShowSettings(false));
        settingsRows.Add(back.GetComponent<Selectable>());
        firstSettings = settingsRows[0].gameObject;
        Chain(settingsRows.ToArray());
    }

    // "Emin misin?" paneli: soru, altında kısa uyarı, Evet / Hayır. Açılınca Hayır seçili gelir (yanlışlıkla Enter zarar vermesin).
    void BuildConfirm(Transform parent)
    {
        confirmGroup = Group("Confirm", parent);
        var q = NewText("Question", confirmGroup.transform, "", 34, new Vector2(164f, 190f));
        q.color = new Color(0.92f, 0.92f, 0.9f);
        q.rectTransform.sizeDelta = new Vector2(1400f, q.rectTransform.sizeDelta.y);
        var d = NewText("Detail", confirmGroup.transform, "", 24, new Vector2(164f, 145f));
        d.color = new Color(1f, 1f, 1f, 0.4f);
        d.rectTransform.sizeDelta = new Vector2(1400f, d.rectTransform.sizeDelta.y);
        valueRefresh.Add(() =>
        {
            if (q) q.text = Loc.T(confirmQuestion);
            if (d) d.text = Loc.T(confirmDetail);
        });

        var yes = AddItem(confirmGroup, yesLabel, 50f, () =>
        {
            var act = confirmYes;
            ShowSettings(false);
            act?.Invoke();
        });
        yes.name = "Yes";
        confirmNo = AddItem(confirmGroup, noLabel, -20f, CancelConfirm);
        confirmNo.name = "No";
        Chain(yes.GetComponent<Selectable>(), confirmNo.GetComponent<Selectable>());
        Set(confirmGroup, false);
    }

    // Soru ve uyarı İngilizce kaynak metin; seçili dile çevrilir. onYes yalnızca Evet'te çalışır.
    public void Confirm(string question, string detail, System.Action onYes)
    {
        confirmQuestion = question ?? "";
        confirmDetail = detail ?? "";
        confirmYes = onYes;
        foreach (var r in valueRefresh) r();
        InSettings = false;
        InConfirm = true;
        Set(MainList, false);
        Set(settingsGroup, false);
        Set(confirmGroup, true);
        SelectFirst();
    }

    public void CancelConfirm()
    {
        if (!InConfirm) return;
        ShowSettings(false);
    }

    // Kaydırıcı satırı: etiket solda, kaydırıcı ortada, değer sağda. Etiketin üstüne gelmek de satırı seçer.
    void AddSliderRow(string id, string label, float y, float min, float max, float value,
                      System.Action<float> set, System.Func<float, string> format)
    {
        var l = Localized(NewText(id + "Label", settingsGroup.transform, "", RowFont, new Vector2(LabelX, y)), label);
        var s = MenuSlider.Create(settingsGroup.transform, new Vector2(SliderX, y), SliderW, min, max, value);
        s.name = id + "Slider";
        var v = NewText(id + "Value", settingsGroup.transform, format(s.value), ValueFont, new Vector2(ValueX, y));
        s.onValueChanged.AddListener(x => { set(x); v.text = format(x); radio?.Tick(); });
        l.raycastTarget = true;
        l.rectTransform.sizeDelta = new Vector2(SliderX - LabelX - 20f, l.rectTransform.sizeDelta.y);
        AddHover(l.gameObject, s.gameObject);
        AddHover(s.gameObject);
        settingsRows.Add(s);
        rowLabels.Add((s.gameObject, l));
    }

    // Aç/kapa ya da seçim satırı: etiket seçilir; A/D, Enter veya tık değeri değiştirir, değer sağda yazılır.
    void AddChoiceRow(string id, string label, float y, System.Func<string> current, System.Action<int> step)
    {
        var l = Localized(NewText(id + "Label", settingsGroup.transform, "", RowFont, new Vector2(LabelX, y)), label);
        l.raycastTarget = true;
        l.rectTransform.sizeDelta = new Vector2(ValueX - LabelX + 300f, l.rectTransform.sizeDelta.y);   // değere tıklamak da sayılır
        var sel = l.gameObject.AddComponent<Selectable>();
        sel.transition = Selectable.Transition.None;
        var v = NewText(id + "Value", settingsGroup.transform, current(), ValueFont, new Vector2(ValueX, y));
        System.Action refresh = () => { if (v) v.text = current(); };
        valueRefresh.Add(refresh);
        var choice = l.gameObject.AddComponent<MenuChoice>();
        choice.onStep = d =>
        {
            if (Busy) return;
            radio?.Click();
            step(d);
            refresh();
        };
        AddHover(l.gameObject);
        settingsRows.Add(sel);
        rowLabels.Add((l.gameObject, l));
    }

    string OnOff(bool on) => Loc.T(on ? onLabel : offLabel);
    static string Percent(float v) => Mathf.RoundToInt(v * 100f) + "%";
    static string Signed(int n) => n > 0 ? "+" + n : n.ToString(CultureInfo.InvariantCulture);
    static string Num(float v) => v.ToString("0.0", CultureInfo.InvariantCulture);

    // Ana listeye yazı tabanlı bir seçenek ekler. İlk eklenen, liste açılınca seçili gelir.
    public GameObject AddItem(string label, float y, UnityEngine.Events.UnityAction onClick)
    {
        var go = AddItem(MainList, label, y, onClick);
        if (firstMain == null) firstMain = go;
        return go;
    }

    GameObject AddItem(CanvasGroup group, string label, float y, UnityEngine.Events.UnityAction onClick)
    {
        var t = Localized(NewText(label, group.transform, "", 52, new Vector2(160f, y)), label);
        t.raycastTarget = true;
        var b = t.gameObject.AddComponent<Button>();
        b.transition = Selectable.Transition.None;
        b.onClick.AddListener(() => { if (!Busy) { radio?.Click(); onClick(); } });
        var mt = t.gameObject.AddComponent<MenuText>();
        mt.text = t;
        texts[t.gameObject] = mt;
        AddHover(t.gameObject);
        return t.gameObject;
    }

    public Text AddCaption(string s, float y)
    {
        var t = Localized(NewText("Caption", MainList.transform, "", 26, new Vector2(164f, y)), s);
        t.color = new Color(1f, 1f, 1f, 0.4f);
        return t;
    }

    // Üstüne gelince target (verilmezse kendisi) seçilir
    void AddHover(GameObject go, GameObject target = null)
    {
        var sel = target ? target : go;
        var trig = go.AddComponent<EventTrigger>();
        var e = new EventTrigger.Entry { eventID = EventTriggerType.PointerEnter };
        e.callback.AddListener(_ => { if (!Busy && EventSystem.current) EventSystem.current.SetSelectedGameObject(sel); });
        trig.triggers.Add(e);
    }

    // ------------------------------------------------------------------ durum
    public void ShowSettings(bool show)
    {
        InSettings = show;
        InConfirm = false;
        confirmYes = null;
        Set(MainList, !show);
        Set(settingsGroup, show);
        if (confirmGroup) Set(confirmGroup, false);
        SelectFirst();
        if (!show) GameSettings.Save();
    }

    public void SelectFirst()
    {
        if (EventSystem.current)
            EventSystem.current.SetSelectedGameObject(InConfirm ? confirmNo : InSettings ? firstSettings : firstMain);
        lastSelected = null;   // ilk seçimde hover sesi çalmasın
    }

    public void SetVisible(bool on)
    {
        Canvas.gameObject.SetActive(on);
        if (on) { ShowSettings(false); RefreshHighlight(); }
        else if (EventSystem.current) EventSystem.current.SetSelectedGameObject(null);
    }

    void Update()
    {
        if (Canvas == null || !Canvas.gameObject.activeInHierarchy || Busy) return;

        var es = EventSystem.current;
        var sel = es ? es.currentSelectedGameObject : null;
        // fare boşluğa tıklayınca seçim kaybolur; klavyeye dokununca geri gelsin
        if (sel == null && es != null && Input.anyKeyDown && !Input.GetMouseButtonDown(0)) SelectFirst();
        if (sel != lastSelected)
        {
            if (sel != null && lastSelected != null) radio?.Hover();
            lastSelected = sel;
            RefreshHighlight();
        }

        if (tuner != null)
        {
            float f = 87.5f + Mathf.PerlinNoise(Time.unscaledTime * 0.07f, 3.1f) * 20.5f;
            tuner.text = f.ToString("0.0", CultureInfo.InvariantCulture) + " MHz" + (Random.value < 0.02f ? "  ..." : "");
        }
    }

    void RefreshHighlight()
    {
        var sel = EventSystem.current ? EventSystem.current.currentSelectedGameObject : null;
        foreach (var kv in texts) kv.Value.Highlighted = kv.Key == sel;
        foreach (var (row, label) in rowLabels) if (label) label.color = row == sel ? Color.white : Idle;
    }

    // ------------------------------------------------------------------ yardımcılar
    static void Chain(params Selectable[] list)
    {
        for (int i = 0; i < list.Length; i++)
        {
            var n = new Navigation { mode = Navigation.Mode.Explicit };
            n.selectOnUp = list[(i - 1 + list.Length) % list.Length];
            n.selectOnDown = list[(i + 1) % list.Length];
            list[i].navigation = n;
        }
    }

    static void Set(CanvasGroup g, bool on)
    {
        g.alpha = on ? 1f : 0f;
        g.interactable = on;
        g.blocksRaycasts = on;
    }

    static CanvasGroup Group(string n, Transform parent)
    {
        var g = new GameObject(n, typeof(RectTransform));
        g.transform.SetParent(parent, false);
        Full((RectTransform)g.transform);
        return g.AddComponent<CanvasGroup>();
    }

    public Text NewText(string n, Transform parent, string s, int size, Vector2 pos)
    {
        var g = new GameObject(n, typeof(RectTransform));
        g.transform.SetParent(parent, false);
        var r = (RectTransform)g.transform;
        r.anchorMin = r.anchorMax = new Vector2(0f, 0.5f);
        r.pivot = new Vector2(0f, 0.5f);
        r.anchoredPosition = pos;
        r.sizeDelta = new Vector2(700f, size * 1.6f);
        var t = g.AddComponent<Text>();
        t.font = font;
        t.fontSize = size;
        t.text = s;
        t.alignment = TextAnchor.MiddleLeft;
        t.horizontalOverflow = HorizontalWrapMode.Overflow;
        t.color = Idle;
        t.raycastTarget = false;
        return t;
    }

    static Image NewImage(string n, Transform parent, Color c)
    {
        var g = new GameObject(n, typeof(RectTransform));
        g.transform.SetParent(parent, false);
        var i = g.AddComponent<Image>();
        i.color = c;
        return i;
    }

    static void Full(RectTransform r)
    {
        r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one;
        r.offsetMin = r.offsetMax = Vector2.zero;
    }

    static Texture2D GradientTex()
    {
        var t = new Texture2D(256, 1, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
        for (int x = 0; x < 256; x++)
        {
            float u = x / 255f;
            float a = Mathf.Lerp(0.88f, 0f, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.15f, 0.62f, u)));
            t.SetPixel(x, 0, new Color(0f, 0f, 0f, a));
        }
        t.Apply();
        return t;
    }
}

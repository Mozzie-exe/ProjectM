using UnityEngine;
using UnityEngine.UI;

// Not, fotoğraf, harita gibi şeyleri ekranda büyük gösterir. E / Esc / sağ tık ile kapanır, R ile arkası çevrilir.
// Kağıt 3B: katlı gelir, katlarından açılır, R ile döner (PaperSheet). Kendi kamerasıyla bir RenderTexture'a
// çizilir; kamera, ışık ve kağıt sahnenin çok altında (y −10000) durur, oyun dünyasından hiçbir şey görmez.
public class ReadableView : MonoBehaviour
{
    static ReadableView instance;

    public static bool IsOpen => instance != null && instance.root.activeSelf;

    const float RigY = -10000f, CamDistance = 1f, Fov = 30f, Fill = 0.96f;
    const float RiseDrop = 0.45f, RiseTilt = 12f, CloseDrop = 0.6f, CaptionFade = 0.2f;
    const float SwayDeg = 0.6f, SwayHz = 0.25f;

    GameObject root;
    RawImage image;
    RectTransform imageArea;
    Text title;
    Text caption;
    Text hint;

    GameObject rig;
    Camera paperCam;
    PaperSheet sheet;
    Transform paper;
    RenderTexture rt;
    AudioSource sfx;

    // Sesler (ipucu PaperSoundSet vermezse sessiz çalışır)
    AudioClip unfoldClip, foldTickClip, flipClip, closeClip;
    float sfxVolume = 0.8f;

    readonly ReadableFlow flow = new ReadableFlow();
    Notebook.Entry current;
    PaperStyle style;
    Texture2D ghost;
    float paperH;
    int ticksPlayed;
    float captionAlpha;
    int openedFrame;
    bool popNextFrame;

    public static void Show(Notebook.Entry entry, PaperStyle style = null, PaperSoundSet sounds = null)
    {
        if (entry == null) return;
        if (instance == null) Create();
        instance.SetSounds(sounds);
        instance.Open(entry, style ?? new PaperStyle());
    }

    void SetSounds(PaperSoundSet s)
    {
        unfoldClip = s ? s.unfold : null;
        foldTickClip = s ? s.foldTick : null;
        flipClip = s ? s.flip : null;
        closeClip = s ? s.close : null;
        sfxVolume = s ? s.volume : 0.8f;
    }

    static void Create()
    {
        var canvas = UiFactory.CreateCanvas("ReadableUI", 120);
        instance = canvas.gameObject.AddComponent<ReadableView>();
        var v = instance;

        v.root = UiFactory.Panel("Dim", canvas.transform, new Color(0f, 0f, 0f, 0.86f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero).gameObject;

        v.imageArea = UiFactory.Rect("ImageArea", v.root.transform, new Vector2(0.2f, 0.2f), new Vector2(0.8f, 0.9f), Vector2.zero, Vector2.zero);
        var imgRt = UiFactory.Rect("Image", v.imageArea, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        v.image = imgRt.gameObject.AddComponent<RawImage>();
        v.image.raycastTarget = false;

        v.title = UiFactory.Label("Title", v.root.transform, 34, TextAnchor.MiddleCenter, new Vector2(0.1f, 0.91f), new Vector2(0.9f, 0.98f), Vector2.zero, Vector2.zero);
        v.caption = UiFactory.Label("Caption", v.root.transform, 28, TextAnchor.UpperCenter, new Vector2(0.15f, 0.07f), new Vector2(0.85f, 0.19f), Vector2.zero, Vector2.zero);
        UiFactory.UseHand(v.caption);
        v.hint = UiFactory.Label("Hint", v.root.transform, 22, TextAnchor.LowerCenter, new Vector2(0.1f, 0.01f), new Vector2(0.9f, 0.06f), Vector2.zero, Vector2.zero);
        v.hint.color = new Color(0.7f, 0.7f, 0.7f);
        v.root.SetActive(false);

        v.sfx = canvas.gameObject.AddComponent<AudioSource>();
        v.sfx.playOnAwake = false;
        v.sfx.spatialBlend = 0f;
        v.sfx.outputAudioMixerGroup = GameAudio.Group(AudioChannel.SFX);

        v.CreateRig();
    }

    void CreateRig()
    {
        rig = new GameObject("ReadablePaperRig");
        rig.transform.position = new Vector3(0f, RigY, 0f);

        var camGo = new GameObject("PaperCamera");
        camGo.transform.SetParent(rig.transform, false);
        camGo.transform.localPosition = new Vector3(0f, 0f, -CamDistance);
        paperCam = camGo.AddComponent<Camera>();
        paperCam.fieldOfView = Fov;
        paperCam.nearClipPlane = 0.05f;
        paperCam.farClipPlane = 10f;
        paperCam.clearFlags = CameraClearFlags.SolidColor;
        paperCam.backgroundColor = new Color(0f, 0f, 0f, 0f);
        paperCam.allowHDR = false;
        paperCam.allowMSAA = true;
        paperCam.enabled = false;

        var lightGo = new GameObject("PaperLight");
        lightGo.transform.SetParent(rig.transform, false);
        lightGo.transform.localPosition = new Vector3(0.2f, 0.4f, -0.8f);
        var l = lightGo.AddComponent<Light>();
        l.type = LightType.Point;
        l.range = 4f;
        l.intensity = 0.5f;

        // Kameradan zayıf dolgu: ışığa sırtı dönen kat yüzleri simsiyah kalmasın
        var fillGo = new GameObject("PaperFill");
        fillGo.transform.SetParent(camGo.transform, false);
        var fl = fillGo.AddComponent<Light>();
        fl.type = LightType.Point;
        fl.range = 4f;
        fl.intensity = 0.25f;

        var paperGo = new GameObject("Paper");
        paperGo.transform.SetParent(rig.transform, false);
        paperGo.AddComponent<MeshFilter>();
        paperGo.AddComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        sheet = paperGo.AddComponent<PaperSheet>();
        paper = paperGo.transform;
        rig.SetActive(false);
    }

    void Open(Notebook.Entry entry, PaperStyle paperStyle)
    {
        bool wasOpen = root.activeSelf;
        current = entry;
        style = paperStyle;
        // Kağıt açıkken dil değişemez (duraklatma kilitliyken açılmıyor); her açılışta çevrilir
        title.text = Loc.T(entry.title);
        caption.text = Loc.T(string.IsNullOrEmpty(entry.comment) ? entry.text : entry.comment);
        hint.text = Loc.T("[R] Çevir    [E] Kapat");

        EnsureTarget();
        BuildPaper();

        flow.Open(style.folds);
        ticksPlayed = 0;
        captionAlpha = 0f;
        ApplyPose();
        ApplyCaption();
        PlaySfx(unfoldClip);

        root.SetActive(true);
        rig.SetActive(true);
        paperCam.enabled = true;
        openedFrame = Time.frameCount;
        if (!wasOpen) PlayerControlLock.Push();
    }

    // Resim alanı kadar bir RenderTexture (ekran boyutu değişince yeniden)
    void EnsureTarget()
    {
        Canvas.ForceUpdateCanvases();
        var r = imageArea.rect;
        float scale = imageArea.lossyScale.x;
        int w = Mathf.Clamp(Mathf.RoundToInt(r.width * scale), 64, 2048);
        int h = Mathf.Clamp(Mathf.RoundToInt(r.height * scale), 64, 2048);
        if (w <= 64 || h <= 64) { w = Mathf.Max(64, Mathf.RoundToInt(Screen.width * 0.6f)); h = Mathf.Max(64, Mathf.RoundToInt(Screen.height * 0.7f)); }
        if (rt != null && rt.width == w && rt.height == h) return;
        if (rt != null) { paperCam.targetTexture = null; rt.Release(); Destroy(rt); }
        rt = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32) { antiAliasing = 4, name = "ReadablePaper" };
        paperCam.targetTexture = rt;
        image.texture = rt;
    }

    void BuildPaper()
    {
        var front = current.Front(Loc.Current);
        if (ghost != null) { Destroy(ghost); ghost = null; }
        Texture back = current.Back(Loc.Current);
        if (back == null && front != null)
        {
            ghost = PaperTextures.Ghost(front, PaperTextures.PaperColor, PaperTextures.GhostStrength);
            back = ghost;
        }

        // Düzleşmiş kağıt resim alanını en-boy oranıyla doldurur (eski AspectRatioFitter gibi)
        float aspect = front != null ? (float)front.width / front.height : 1f;
        float camAspect = (float)rt.width / rt.height;
        float viewH = 2f * CamDistance * Mathf.Tan(Fov * 0.5f * Mathf.Deg2Rad) * Fill;
        float viewW = viewH * camAspect;
        float pw, ph;
        if (aspect > camAspect) { pw = viewW; ph = pw / aspect; }
        else { ph = viewH; pw = ph * aspect; }
        paperH = ph;
        sheet.Build(front, back, pw, ph, style);
        image.enabled = front != null;
    }

    void Update()
    {
        if (popNextFrame)
        {
            popNextFrame = false;
            PlayerControlLock.Pop();
        }

        if (!root.activeSelf) return;

        if (Time.frameCount != openedFrame)
        {
            if (Input.GetKeyDown(KeyCode.R) && flow.PressFlip()) PlaySfx(flipClip);
            if ((Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Escape) || Input.GetMouseButtonDown(1)) && flow.PressClose())
                PlaySfx(closeClip);
        }

        flow.Tick(Time.unscaledDeltaTime);
        if (flow.Current == ReadableFlow.State.Hidden)
        {
            root.SetActive(false);
            paperCam.enabled = false;
            rig.SetActive(false);
            popNextFrame = true; // aynı karede E tekrar etkileşim başlatmasın
            return;
        }

        if (flow.Current == ReadableFlow.State.Opening)
        {
            // Her kat açılmaya başlarken küçük bir çıtırtı
            while (ticksPlayed < style.folds && flow.Clock >= PaperFoldMath.Rise + ticksPlayed * PaperFoldMath.PerFold)
            {
                ticksPlayed++;
                PlaySfx(foldTickClip);
            }
        }

        ApplyPose();
        ApplyCaption();
    }

    void ApplyPose()
    {
        float t = flow.Clock;
        bool stiff = style.stiff;
        float rest = stiff ? 0f : PaperFoldMath.RestCurl;
        float[] hinges = new float[style.folds];
        float bend = rest, yaw = flow.ShowingBack ? 180f : 0f, tilt = 0f, drop = 0f, roll = 0f, alpha = 1f;

        switch (flow.Current)
        {
            case ReadableFlow.State.Opening:
                float rise = PaperFoldMath.RiseWeight(t);
                drop = -RiseDrop * paperH * (1f - rise);
                tilt = RiseTilt * (1f - rise);
                hinges = PaperFoldMath.HingeAngles(t, style.folds);
                bend = rest * PaperFoldMath.SettleWeight(t, style.folds);
                alpha = rise;
                break;
            case ReadableFlow.State.Idle:
                if (!stiff) roll = SwayDeg * Mathf.Sin(2f * Mathf.PI * SwayHz * t);
                break;
            case ReadableFlow.State.Flipping:
                yaw = PaperFoldMath.FlipAngle(t, !flow.ShowingBack);
                bend = rest + PaperFoldMath.FlipBend(t, stiff);
                break;
            case ReadableFlow.State.Closing:
                float c = PaperFoldMath.CloseWeight(t);
                drop = -CloseDrop * paperH * c;
                alpha = 1f - c;
                break;
        }

        sheet.Pose(hinges, bend);
        paper.localPosition = new Vector3(0f, drop, 0f);
        paper.localRotation = Quaternion.Euler(tilt, yaw, roll);
        image.color = new Color(1f, 1f, 1f, alpha);
    }

    void ApplyCaption()
    {
        float target = flow.CaptionVisible ? 1f : 0f;
        captionAlpha = Mathf.MoveTowards(captionAlpha, target, Time.unscaledDeltaTime / CaptionFade);
        var cc = caption.color; cc.a = captionAlpha; caption.color = cc;
        var hc = hint.color; hc.a = captionAlpha; hint.color = hc;
    }

    void PlaySfx(AudioClip clip)
    {
        if (clip != null && sfx != null) sfx.PlayOneShot(clip, sfxVolume);
    }

    void OnDestroy()
    {
        if (rig != null) Destroy(rig);
        if (rt != null) { rt.Release(); Destroy(rt); }
        if (ghost != null) Destroy(ghost);
        if (instance == this) instance = null;
    }
}

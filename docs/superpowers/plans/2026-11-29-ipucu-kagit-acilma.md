# İpucu kağıt açılma ve çevirme — uygulama planı

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** İpucu okuma ekranında düz resmin yerine, katlı gelip açılan ve R ile dönen 3B bir kağıt.

**Architecture:** Saf hesaplar (zaman → kat açıları, çevirme açısı, esneme; kat açıları → köşe konumu)
`PaperFoldMath`'te, EditMode testli. `PaperSheet` bölmeli bir ağı bu hesaplarla büker. `ReadableView` kağıdı uzakta
(y −10000) duran kendi kamerasıyla bir RenderTexture'a çizdirip bugünkü RawImage'da gösterir ve açılış / bekleme /
çevirme / kapanış durumlarını yürütür.

**Tech Stack:** Unity 6.5 URP, C#, NUnit EditMode (`Assets/Scripts/Editor/Tests`, asmdef yok), unityMCP.

**Spec:** `docs/superpowers/specs/2026-11-29-ipucu-kagit-acilma-design.md`

## Global Constraints

- Kullanıcı commit'leri kendisi yapar: planda commit adımı yok, hiçbir şey commit edilmez.
- Static flag ayarlanmaz, occlusion bake edilmez. Proje ayarlarına layer eklemek gerekirse önce kullanıcıya sorulur.
- `ReadableView.Show(entry)` çağıranlar, `ReadableView.IsOpen` davranışı ve kontrol kilidi (Push/Pop, E'nin aynı karede
  yeniden etkileşim başlatmaması) bozulmaz.
- Arka plan kararması (%86 siyah), başlık, el yazısı yorum, tuş ipucu satırı aynı yerde kalır.
- Süreler: yükseliş 0.2 sn, kat başına 0.25 sn, oturma 0.15 sn, çevirme 0.45 sn, kapanış 0.25 sn.
- Tuş ipucu her ipucunda `"[R] Çevir    [E] Kapat"`.
- Sesler SFX kanalından, 2B. Geçici sesler `Assets/Sfx/Paper/`: `Paper_Unfold`, `Paper_Fold_Tick`, `Paper_Flip`, `Paper_Close`.
- Level arkadaşının ipucu yerleri ve yazıları değişmez; ses ihtiyaçları `docs/ses-notlari.md`'ye, level'a dokunan
  ayarlar `docs/level-notlari.md`'ye yazılır, PDF'leri yeniden üretilir.
- Build/derleme öncesi `EditorApplication.isPlaying` kontrol edilir.

## Review Focus

1. Animasyon ortasında E (açılırken, dönerken): kapanış hemen başlar, kontrol kilidi bir kez açılır, aynı karede yeni etkileşim olmaz.
2. Arka resmi olmayan ipucu (7'nin 6'sı): R çalışır, arkada soluk aynalı iz görünür; ön resim okunabilir (okunmaz/izi yanlış yönde değil).
3. Okuma ekranı açıkken başka bir ipucunun `Show` çağrısı (`wasOpen` yolu): yeni kağıt baştan açılır, kilit ikinci kez itilmez.
4. Okunmaz doku (`isReadable` false): soluk arka yüz yine üretilebilir (RenderTexture üzerinden).
5. Ekran oranı 16:9 dışı (16:10, 21:9): düzleşmiş kağıt resim alanına sığar, kırpılmaz.

Her birinin testi aşağıda sahibi olan göreve eklendi (1 ve 3: Görev 3 `ReadableFlowTests`; 2 ve 4: Görev 2
görsel kontrolü ve `PaperTexturesTests`; 5: Görev 3 görsel kontrolü).

---

### Görev 1: `PaperFoldMath` — zamanlama ve büküm hesapları

**Files:**
- Create: `Assets/Scripts/UI/PaperFoldMath.cs`
- Create: `Assets/Scripts/UI/PaperStyle.cs`
- Test: `Assets/Scripts/Editor/Tests/PaperFoldMathTests.cs`

**Interfaces:**
- Produces:
  - `[System.Serializable] public class PaperStyle { public int folds = 1; public bool stiff = false; }`
    (`folds` 0–3, `stiff` = fotoğraf gibi sert: çevirmede esnemez, durgun kıvrım yok)
  - `public static class PaperFoldMath` sabitleri: `Rise = 0.2f, PerFold = 0.25f, Settle = 0.15f, Flip = 0.45f, Close = 0.25f, FlipBendMax = 0.06f, RestCurl = 0.015f`
  - `float OpenDuration(int folds)` = Rise + folds·PerFold + Settle
  - `float RiseWeight(float t)` — 0→1, [0, Rise] arası yumuşak (smoothstep)
  - `float HingeAngle(float t, int hinge, int folds)` — derece; menteşe sırası: 0. menteşe önce açılır;
    i. menteşe [Rise + i·PerFold, Rise + (i+1)·PerFold] aralığında 180'den 0'a yumuşak iner; öncesinde 180, sonrasında 0
  - `float[] HingeAngles(float t, int folds)` — uzunluk `folds`
  - `float SettleWeight(float t, int folds)` — açılışın son Settle süresinde 0→1 (kıvrımın oturması)
  - `float FlipAngle(float t, bool toBack)` — [0, Flip] arasında 0→180 (toBack) veya 180→0, yumuşak
  - `float FlipBend(float t, bool stiff)` — stiff ise 0; değilse sin(π·u)·FlipBendMax, u = t/Flip kırpılmış
  - `float CloseWeight(float t)` — [0, Close] 0→1
  - `Vector3 Deform(Vector2 uv, float[] hinges, float width, float height, float bend)` — kağıdın yerel
    düzlemindeki (uv 0..1) noktanın 3B konumu. Kağıt yatay kat çizgileriyle `hinges.Length + 1` eşit şeride bölünür
    (v ekseninde). Sabit şerit = `hinges.Length / 2` (ortadaki); açılma ortadan dışa: sabitin altındaki ve üstündeki
    menteşeler sırayla, 0. menteşe sabit şeridin hemen üstü, 1. altı, 2. bir üstteki… Komşu menteşeler zıt yönde
    katlanır (akordeon), böylece 180°'de tüm şeritler sabit şeridin üstünde düz bir deste olur (her kat 0.5 mm
    öne). `bend` x'e göre parabolik z esnemesi ekler: z += bend·(1 − (2u−1)²) − bend/2. Merkez (0,0,0); +y yukarı, −z kameraya.

- [ ] **Adım 1: Başarısız testleri yaz** (`PaperFoldMathTests`)

```csharp
[Test] public void OpenDuration_ByFolds() { Assert.AreEqual(0.35f, PaperFoldMath.OpenDuration(0), 1e-4f); Assert.AreEqual(0.85f, PaperFoldMath.OpenDuration(2), 1e-4f); }
[Test] public void Hinges_OpenInOrder() {
  Assert.AreEqual(180f, PaperFoldMath.HingeAngle(0.2f, 0, 2), 1e-3f);
  Assert.AreEqual(0f,   PaperFoldMath.HingeAngle(0.45f, 0, 2), 1e-3f);
  Assert.AreEqual(180f, PaperFoldMath.HingeAngle(0.45f, 1, 2), 1e-3f);
  Assert.AreEqual(0f,   PaperFoldMath.HingeAngle(0.70f, 1, 2), 1e-3f);
  float mid = PaperFoldMath.HingeAngle(0.325f, 0, 2); Assert.Greater(mid, 0f); Assert.Less(mid, 180f); }
[Test] public void Flip_GoesAndReturns() {
  Assert.AreEqual(0f, PaperFoldMath.FlipAngle(0f, true), 1e-3f); Assert.AreEqual(180f, PaperFoldMath.FlipAngle(0.45f, true), 1e-3f);
  Assert.AreEqual(180f, PaperFoldMath.FlipAngle(0f, false), 1e-3f); Assert.AreEqual(0f, PaperFoldMath.FlipAngle(0.45f, false), 1e-3f); }
[Test] public void FlipBend_ZeroAtEnds_ZeroWhenStiff() {
  Assert.AreEqual(0f, PaperFoldMath.FlipBend(0f, false), 1e-4f); Assert.AreEqual(0f, PaperFoldMath.FlipBend(0.45f, false), 1e-4f);
  Assert.AreEqual(PaperFoldMath.FlipBendMax, PaperFoldMath.FlipBend(0.225f, false), 1e-4f);
  Assert.AreEqual(0f, PaperFoldMath.FlipBend(0.225f, true), 1e-4f); }
[Test] public void Deform_FlatWhenOpen() {
  var p = PaperFoldMath.Deform(new Vector2(1f, 1f), new float[] { 0f, 0f }, 2f, 3f, 0f);
  Assert.AreEqual(1f, p.x, 1e-4f); Assert.AreEqual(1.5f, p.y, 1e-4f); Assert.AreEqual(0f, p.z, 1e-4f); }
[Test] public void Deform_OneFoldClosed_TopHalfLiesOnBottom() {
  // 1 kat: sabit şerit 0 (alt yarı). Kapalıyken üst kenar (v=1) alt kenarın (v=0) üstüne, kameraya doğru gelir.
  var top = PaperFoldMath.Deform(new Vector2(0.5f, 1f), new float[] { 180f }, 2f, 2f, 0f);
  Assert.AreEqual(-1f, top.y, 1e-3f); Assert.Less(top.z, 0f); }
[Test] public void Deform_TwoFoldsClosed_StackStaysWithinMiddlePanel() {
  float h = 3f; var hs = new float[] { 180f, 180f };
  foreach (float v in new[] { 0f, 0.2f, 0.5f, 0.8f, 1f }) {
    var p = PaperFoldMath.Deform(new Vector2(0.5f, v), hs, 2f, h, 0f);
    Assert.GreaterOrEqual(p.y, -0.5f - 1e-3f); Assert.LessOrEqual(p.y, 0.5f + 1e-3f); } }
```

- [ ] **Adım 2: Çalıştır, başarısız olduğunu gör**
Run: unityMCP `run_tests` EditMode, filtre `PaperFoldMathTests`. Expected: derleme hatası (`PaperFoldMath` yok) ya da FAIL.

- [ ] **Adım 3: `PaperStyle` ve `PaperFoldMath`'i yaz** (yukarıdaki imzalar). `Deform`: v'den şerit indeksi bulunur,
  sabit şeritten o şeride kadar menteşeler sırayla uygulanır (her menteşe bir önceki şeridin kenarında x ekseni
  etrafında dönme; yön işareti menteşeden menteşeye değişir).

- [ ] **Adım 4: Çalıştır, geçtiğini gör.** Expected: 7/7 PASS. Sonra tüm EditMode paketi: önceki 85 + 7 = 92 PASS.

---

### Görev 2: `PaperSheet` ve `PaperTextures` — kağıt ağı ve soluk arka yüz

**Files:**
- Create: `Assets/Scripts/UI/PaperSheet.cs`
- Create: `Assets/Scripts/UI/PaperTextures.cs`
- Test: `Assets/Scripts/Editor/Tests/PaperTexturesTests.cs`

**Interfaces:**
- Consumes: Görev 1'in `PaperStyle`, `PaperFoldMath.Deform`, sabitleri.
- Produces:
  - `public class PaperSheet : MonoBehaviour`
    - `void Build(Texture front, Texture back, float width, float height, PaperStyle style)` — 2 yüzlü bölmeli ağ:
      ön yüz +uv, arka yüz ayrı alt ağ (aynalı uv), iki malzeme (URP Lit, smoothness 0.1). Bölme: x'te 12, her şeritte
      v'de 6 + kat çizgisinde çift sıra köşe.
    - `void Pose(float[] hinges, float bend)` — köşeleri `Deform` ile yazar, normalleri yeniden hesaplar.
  - `public static class PaperTextures`
    - `Texture2D Ghost(Texture front, Color paper, float strength, int maxSize = 512)` — RenderTexture'a Blit +
      ReadPixels (okunmaz doku da çalışır), yatay aynalı, `Color.Lerp(paper, gri(front), strength)`.
    - `Color PaperColor = new Color(0.86f, 0.83f, 0.76f)`; ghost strength 0.12.

- [ ] **Adım 1: Başarısız testleri yaz** (`PaperTexturesTests`)

```csharp
[Test] public void Ghost_MirrorsAndFades() {
  var src = new Texture2D(4, 1, TextureFormat.RGBA32, false); // okunmaz yapılır: Apply(false, true)
  src.SetPixels(new[] { Color.black, Color.white, Color.white, Color.white }); src.Apply(false, true);
  var g = PaperTextures.Ghost(src, Color.white, 0.5f, 512);
  Assert.AreEqual(4, g.width);
  Assert.AreEqual(0.5f, g.GetPixel(3, 0).r, 0.05f);  // siyah piksel sağa aynalandı, yarı solgun
  Assert.AreEqual(1f, g.GetPixel(0, 0).r, 0.05f); }
[Test] public void Ghost_DownscalesLargeTextures() {
  var src = new Texture2D(1024, 512); var g = PaperTextures.Ghost(src, Color.white, 0.1f, 512);
  Assert.AreEqual(512, g.width); Assert.AreEqual(256, g.height); }
```

- [ ] **Adım 2: Çalıştır, başarısız olduğunu gör.** Expected: derleme hatası / FAIL.
- [ ] **Adım 3: `PaperTextures` ve `PaperSheet`'i yaz.** Ghost: Blit sırasında `Graphics.Blit(front, rt, new Vector2(-1,1), new Vector2(1,0))` ile aynala; sRGB/linear farkı için RT `RenderTextureReadWrite.sRGB`.
- [ ] **Adım 4: Çalıştır, geçtiğini gör.** Expected: 2/2 PASS, tüm paket 94 PASS.
- [ ] **Adım 5: Görsel kontrol (editörde, play değil).** execute_code ile geçici sahne dışı bir PaperSheet kur
  (y −10000, geçici kamera + nokta ışık), `Clue_MailNote` resmiyle 2 kat; hinges {180,180}, {0,180}, {0,0} ve
  bend 0.06 ile 4 PNG'yi scratchpad'e çiz, bak: kapalı deste düz ve ortada, yarı açık şerit menteşede dönüyor,
  açık hâl düz, arka yüz soluk aynalı iz. Geçici objeleri ve PNG'leri sil.

---

### Görev 3: `ReadableView` — kağıt kamerası ve durumlar

**Files:**
- Modify: `Assets/Scripts/UI/ReadableView.cs`
- Modify: `Assets/Scripts/Gameplay/ClueItem.cs` (`public PaperStyle paper = new PaperStyle();`, `Show(entry, paper)`)
- Create: `Assets/Scripts/UI/ReadableFlow.cs`
- Test: `Assets/Scripts/Editor/Tests/ReadableFlowTests.cs`

**Interfaces:**
- Consumes: Görev 1 ve 2'nin tümü.
- Produces:
  - `public static void ReadableView.Show(Notebook.Entry entry, PaperStyle style = null)` (null = `new PaperStyle()`, 1 kat)
  - `public class ReadableFlow` — saf durum makinesi (MonoBehaviour değil):
    - `enum State { Hidden, Opening, Idle, Flipping, Closing }`
    - `void Open(int folds)`, `void Tick(float dt)`, `bool PressFlip()`, `bool PressClose()`
    - `State State`, `float Clock` (durum içi süre), `bool ShowingBack`, `bool CaptionVisible` (Idle/Flipping'de true)
    - Opening süresi `OpenDuration(folds)` bitince Idle; Flipping `Flip` sonra Idle ve `ShowingBack` değişir;
      Closing `Close` sonra Hidden. PressClose her durumda (Hidden hariç) Closing'e geçirir ve true döner;
      ikinci PressClose false. PressFlip yalnızca Idle'da true.

- [ ] **Adım 1: Başarısız testleri yaz** (`ReadableFlowTests`)

```csharp
[Test] public void Open_ThenIdleAfterDuration() { var f = new ReadableFlow(); f.Open(2); f.Tick(0.84f); Assert.AreEqual(ReadableFlow.State.Opening, f.State); f.Tick(0.02f); Assert.AreEqual(ReadableFlow.State.Idle, f.State); Assert.IsTrue(f.CaptionVisible); }
[Test] public void CloseDuringOpening_StartsClosingOnce() { var f = new ReadableFlow(); f.Open(1); f.Tick(0.1f); Assert.IsTrue(f.PressClose()); Assert.AreEqual(ReadableFlow.State.Closing, f.State); Assert.IsFalse(f.PressClose()); f.Tick(0.26f); Assert.AreEqual(ReadableFlow.State.Hidden, f.State); }
[Test] public void Flip_OnlyFromIdle_TogglesBack() { var f = new ReadableFlow(); f.Open(0); Assert.IsFalse(f.PressFlip()); f.Tick(0.4f); Assert.IsTrue(f.PressFlip()); Assert.IsFalse(f.PressFlip()); f.Tick(0.46f); Assert.IsTrue(f.ShowingBack); }
[Test] public void CloseDuringFlip_Closes() { var f = new ReadableFlow(); f.Open(0); f.Tick(0.4f); f.PressFlip(); f.Tick(0.1f); Assert.IsTrue(f.PressClose()); Assert.AreEqual(ReadableFlow.State.Closing, f.State); }
[Test] public void ReopenWhileOpen_RestartsOpening() { var f = new ReadableFlow(); f.Open(1); f.Tick(1f); f.Open(2); Assert.AreEqual(ReadableFlow.State.Opening, f.State); Assert.AreEqual(0f, f.Clock, 1e-5f); Assert.IsFalse(f.ShowingBack); }
```

- [ ] **Adım 2: Çalıştır, başarısız olduğunu gör.** Expected: derleme hatası / FAIL.
- [ ] **Adım 3: `ReadableFlow`'u yaz.** Çalıştır: 5/5 PASS.
- [ ] **Adım 4: `ReadableView`'i bağla.**
  - `Create()`: y −10000'de "ReadablePaperRig" (DontDestroy değil, canvas'ın çocuğu değil; ReadableView yok olunca
    silinir): `Camera` (perspektif, FOV 30, clear SolidColor alfa 0, `enabled = false`, elle `Render()`),
    `PaperSheet`, önden-üstten bir nokta ışık (range 4) ve çok zayıf ikinci ışık arkadan (arka yüz okunsun).
    RenderTexture ekran boyunun resim alanı kadar (ImageArea piksel boyutu, en fazla 2048), `RawImage.texture` buna.
    Kamera/ışık sahnenin başka hiçbir objesini görmez/aydınlatmaz (uzaklık yüzünden); kamera `farClipPlane` 10.
  - Kağıt boyutu: düzleştiğinde kamera görüşünde ImageArea'yı resim en-boy oranıyla dolduracak şekilde (bugünkü
    AspectRatioFitter davranışı); fitter kaldırılır, RawImage ImageArea'yı doldurur.
  - `Open(entry, style)`: arka doku = `entry.backImage` ya da `PaperTextures.Ghost(entry.image, PaperColor, 0.12f)`;
    `Build`, `flow.Open(style.folds)`, `Paper_Unfold` sesi; `wasOpen` ise kilit tekrar itilmez.
  - `Update` (unscaled delta): `flow.Tick`; Opening: konum = alttan `RiseWeight` ile yükselme + hafif eğiklik (10°→0),
    `HingeAngles`, kıvrım `RestCurl·SettleWeight`; her menteşe açılmaya başlarken `Paper_Fold_Tick`. Idle: kıvrım
    RestCurl, çok yavaş salınım (±0.6°, 0.25 Hz; stiff'te 0). Flipping: y ekseninde `FlipAngle`, `FlipBend`;
    başında `Paper_Flip`. Closing: aşağı kayma ve RawImage alfası `1 − CloseWeight`; başında `Paper_Close`;
    Hidden olunca `root.SetActive(false)` ve `popNextFrame = true`.
  - Girdi: E/Esc/sağ tık → `PressClose()`; R → `PressFlip()` (artık arka resim şartı yok). Açıldığı karede girdi yok (bugünkü `openedFrame`).
  - Yorum ve ipucu satırı `CaptionVisible`'a göre 0.2 sn'de belirir. İpucu satırı her zaman `"[R] Çevir    [E] Kapat"`.
  - `IsOpen` Closing bitene kadar true kalır.
  - Ses: ReadableView'e 2B bir AudioSource (spatialBlend 0, SFX grubu `GameAudio.Group(AudioChannel.SFX)`) ve
    `void PlaySfx(AudioClip clip)` (null ise sessiz). Ses çalınacak dört nokta bu görevde `PlaySfx(null)` olarak
    hazırlanır; klipleri Görev 4 bağlar.
- [ ] **Adım 5: `ClueItem`'ı güncelle:** `paper` alanı, `ReadableView.Show(entry, paper)`. Sahnede 7 ipucuna spec
  tablosundaki değerleri execute_code ile yaz (yırtık not 1, günlük 1, posta notu 2, kat planı 2, harita 3,
  fotoğraf 0 + stiff, takvim 0) ve sahneyi kaydet.
- [ ] **Adım 6: Tüm paket.** Expected: 92 + 2 + 5 = 99 PASS, konsolda hata yok.
- [ ] **Adım 7: Görsel ve play kontrolü.** Play modunda execute_code ile her ipucunun `Interact`'ını çağır;
  açılışın ortası, sonu ve çevirmenin ortası için oyun görünümünden PNG (ScreenCapture) al ve bak: düzleşmiş kağıt
  eski resimle aynı alanı kaplıyor, yazı okunuyor. Game view 16:10 ve 21:9'da birer kez düzleşmiş hâl: kırpılma yok.
  Açılış ortasında E: kapanıyor, kilit açılıyor (`PlayerControlLock` sayacı 0), aynı karede ipucu yeniden açılmıyor.
  PNG'leri sil, play'den çık.

---

### Görev 4: Geçici kağıt sesleri ve notlar

**Files:**
- Create: `scratchpad/paper_sfx.py` (geçici, projeye girmez)
- Create: `Assets/Sfx/Paper/Paper_Unfold.wav`, `Paper_Fold_Tick.wav`, `Paper_Flip.wav`, `Paper_Close.wav`
- Create: `Assets/Scripts/UI/PaperSoundSet.cs`, `Assets/Sfx/Paper/PaperSounds.asset`
- Modify: `Assets/Scripts/UI/ReadableView.cs`, `Assets/Scripts/Gameplay/ClueItem.cs`
- Modify: `docs/ses-notlari.md` (+ PDF), `docs/level-notlari.md` (+ PDF)

**Interfaces:**
- Consumes: Görev 3'ün ReadableView ses noktaları.
- Produces: `[CreateAssetMenu] public class PaperSoundSet : ScriptableObject { public AudioClip unfold, foldTick, flip, close; [Range(0,1)] public float volume = 0.8f; }`;
  `ClueItem.paperSounds` (PaperSoundSet) → `ReadableView.Show(entry, paper, paperSounds)`.

- [ ] **Adım 1: Sesleri üret.** Python (`-I`), 44.1 kHz mono 16-bit, filtrelenmiş gürültü + kısa tıkırtılar:
  Unfold 0.5 sn hışırtı, Fold_Tick 0.12 sn kuru çıtırtı, Flip 0.35 sn hızlı hışırtı, Close 0.3 sn yumuşak hışırtı;
  tepe −6 dBFS. Unity'de import, `PaperSounds.asset` oluştur, 7 ipucuna bağla, sahneyi kaydet.
- [ ] **Adım 2: Play'de dinlenebilirlik kontrolü:** bir ipucu aç; AudioSource'un çaldığı klipleri logla
  (unfold → tick(ler) → flip → close sırası).
- [ ] **Adım 3: Notlar.** `ses-notlari.md`: "İpucu okuma ekranı" bölümü: 4 dosya, ne zaman çaldıkları, süreleri,
  geçici olduğu ve ses arkadaşından istenen (gerçek kağıt: açılma, kat çıtırtısı, çevirme, bırakma; SFX kanalı, 2B).
  `level-notlari.md`: ipucu başına `ClueItem > Paper` ayarı (kat sayısı, sert) ve tablo; yeni ipucu eklerse ayarlaması.
  Spec'e "Durum: onaylandı, uygulandı" yaz. İki PDF'i `mdpdf.py` ile üret.
- [ ] **Adım 4: Tüm EditMode paketi** 99 PASS; self-review (spec'teki her hedef ve kaçınılacaklar listesi), wrap_up.

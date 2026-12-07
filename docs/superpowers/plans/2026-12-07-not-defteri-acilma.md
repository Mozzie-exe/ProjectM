# Not defteri açılma animasyonu ve sesi — Uygulama planı

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Tab/J ile not defteri ~0.5 sn'de kapağı dönerek açılsın, ~0.3 sn'de kapansın; açılış ve kapanışta Pixabay sesleri çalsın.

**Architecture:** Durum ve zaman Unity'den bağımsız `NotebookFlow` sınıfında (ipucu kağıdındaki `ReadableFlow` gibi), eğriler saf statik `NotebookOpenMath`'te; ikisi EditMode testli. `NotebookUI` her karede bu değerleri kitap, ön kapak ve `CanvasGroup`'lara uygular, sesleri SFX kanalından 2B çalar.

**Tech Stack:** Unity 6.5 URP, uGUI, NUnit EditMode, unityMCP (derleme, test, oynatma, ekran görüntüsü).

**Spec:** `docs/superpowers/specs/2026-12-07-not-defteri-acilma-design.md`

## Global Constraints

- Açılış 0.5 sn, kapanış 0.3 sn; gerçek zamanla (`Time.unscaledDeltaTime`).
- Açılış zaman çizelgesi (açılış saniyesi T): karartma 0→0.2; defter 120 px aşağıdan 0→0.2 ease-out; ses T=0.15; kapak 0°→180° T=0.15→0.45 ease-in-out; yazılar T=0.4→0.5.
- Kapanış = aynı eğriler ters, 0.5/0.3 hızla; kapanma sesi kapanışın başında.
- Yarıda kesilince olduğu yerden geri döner; kontrol kilidi açılışın başında bir kez `Push`, kapanış bitince bir kez `Pop`.
- W/S ve tıklama yalnızca tam açıkken.
- Sesler: `Assets/Sfx/Paper/Notebook_Open.wav`, `Notebook_Close.wav` (hazır, işlendi); 2B, `GameAudio.Group(AudioChannel.SFX)`, volume 0.8.
- Ses arkadaşının dosyalarına ve level arkadaşının yazılarına dokunulmaz; static flag / occlusion yok.
- Commit yok (kullanıcı kendisi commit'ler). Testlerden sonra PlayerPrefs `Settings.Language` = `tr`.

## Review Focus

1. Açılırken art arda hızlı Tab (aç-kapa-aç 0.1 sn içinde) → kilit sayısı 1'i geçmez, sonunda kapalıysa 0 olur. (Task 1 testi + Task 2 oyun kontrolü)
2. Kapanırken yeniden açınca açılma sesi tekrar çalmaz (kapak zaten açık, T > 0.15). (Task 1 testi)
3. Defter açıkken duraklatma (`Time.timeScale = 0`) animasyonu dondurmaz. (Task 2 oyun kontrolü)
4. Açılış sırasında W/S ve fareyle tıklama seçim değiştirmez. (Task 2 oyun kontrolü)
5. Açık defterde dil değişmez; `Rebuild` açılışın başında bir kez çağrılır, kapanırken çağrılmaz. (Task 2 kod incelemesi)

---

### Task 1: NotebookFlow ve NotebookOpenMath

**Files:**
- Create: `Assets/Scripts/UI/NotebookFlow.cs`
- Create: `Assets/Scripts/UI/NotebookOpenMath.cs`
- Test: `Assets/Scripts/Editor/Tests/NotebookFlowTests.cs` (yeni; mevcut `NotebookUITests` dokunulmaz)

**Interfaces:**
- Produces:
  - `public class NotebookFlow` — `enum State { Hidden, Opening, Open, Closing }`, `enum Cue { None, OpenSound, Hidden }`
  - `State Current { get; }`, `float T { get; }` (açılış saniyesi, 0..OpenTime)
  - `bool Open()` — Hidden/Closing'den Opening'e geçerse true; Opening/Open'da false
  - `bool Close()` — Opening/Open'dan Closing'e geçerse true; Hidden/Closing'de false
  - `Cue Tick(float dt)` — Opening: T += dt, T 0.15'i ilk kez yukarı geçtiği karede `OpenSound`, T ≥ 0.5'te Open; Closing: T -= dt·(0.5/0.3), T ≤ 0'da Hidden ve `Hidden` döner
  - `public static class NotebookOpenMath` — `const float OpenTime = 0.5f, CloseTime = 0.3f, SoundAt = 0.15f, RiseOffset = 120f`; `float DimAlpha(float t)`, `float BookRise(float t)` (px, aşağı), `float CoverAngle(float t)` (derece), `float ContentAlpha(float t)` — hepsi sınırlarda kenetli

- [ ] **Step 1: Testleri yaz** (`NotebookFlowTests`)

```csharp
[Test] public void Open_FromHidden_ReachesOpenAfterOpenTime()
{ var f = new NotebookFlow(); Assert.IsTrue(f.Open()); f.Tick(0.49f); Assert.AreEqual(NotebookFlow.State.Opening, f.Current); f.Tick(0.02f); Assert.AreEqual(NotebookFlow.State.Open, f.Current); }
[Test] public void OpenSound_CuesOnceWhenPassingSoundAt()
{ var f = new NotebookFlow(); f.Open(); Assert.AreEqual(NotebookFlow.Cue.None, f.Tick(0.1f)); Assert.AreEqual(NotebookFlow.Cue.OpenSound, f.Tick(0.1f)); Assert.AreEqual(NotebookFlow.Cue.None, f.Tick(0.1f)); }
[Test] public void Close_FromOpen_HidesAfterCloseTime()
{ var f = new NotebookFlow(); f.Open(); f.Tick(1f); Assert.IsTrue(f.Close()); Assert.AreEqual(NotebookFlow.Cue.None, f.Tick(0.29f)); Assert.AreEqual(NotebookFlow.Cue.Hidden, f.Tick(0.02f)); Assert.AreEqual(NotebookFlow.State.Hidden, f.Current); }
[Test] public void Close_MidOpening_ReversesFromCurrentPoint()
{ var f = new NotebookFlow(); f.Open(); f.Tick(0.2f); f.Close(); Assert.AreEqual(0.2f, f.T, 1e-4f); Assert.AreEqual(NotebookFlow.Cue.None, f.Tick(0.11f)); Assert.AreEqual(NotebookFlow.Cue.Hidden, f.Tick(0.02f)); }
[Test] public void Open_MidClosing_ResumesWithoutSecondOpenSound()
{ var f = new NotebookFlow(); f.Open(); f.Tick(1f); f.Close(); f.Tick(0.06f); Assert.AreEqual(0.4f, f.T, 1e-3f); Assert.IsTrue(f.Open()); Assert.AreEqual(NotebookFlow.Cue.None, f.Tick(0.2f)); Assert.AreEqual(NotebookFlow.State.Open, f.Current); }
[Test] public void Open_WhenOpeningOrOpen_IsNoOp() { var f = new NotebookFlow(); f.Open(); Assert.IsFalse(f.Open()); f.Tick(1f); Assert.IsFalse(f.Open()); }
[Test] public void Close_WhenHiddenOrClosing_IsNoOp() { var f = new NotebookFlow(); Assert.IsFalse(f.Close()); f.Open(); f.Tick(1f); f.Close(); Assert.IsFalse(f.Close()); }
[Test] public void Curves_HitScheduleEndpoints()
{
    Assert.AreEqual(0f, NotebookOpenMath.DimAlpha(0f), 1e-4f);   Assert.AreEqual(1f, NotebookOpenMath.DimAlpha(0.2f), 1e-4f);
    Assert.AreEqual(120f, NotebookOpenMath.BookRise(0f), 1e-3f); Assert.AreEqual(0f, NotebookOpenMath.BookRise(0.2f), 1e-3f);
    Assert.AreEqual(0f, NotebookOpenMath.CoverAngle(0.15f), 1e-3f); Assert.AreEqual(90f, NotebookOpenMath.CoverAngle(0.3f), 1e-3f); Assert.AreEqual(180f, NotebookOpenMath.CoverAngle(0.45f), 1e-3f);
    Assert.AreEqual(0f, NotebookOpenMath.ContentAlpha(0.4f), 1e-4f); Assert.AreEqual(0.5f, NotebookOpenMath.ContentAlpha(0.45f), 1e-4f); Assert.AreEqual(1f, NotebookOpenMath.ContentAlpha(0.5f), 1e-4f);
    Assert.AreEqual(180f, NotebookOpenMath.CoverAngle(5f), 1e-3f); Assert.AreEqual(0f, NotebookOpenMath.DimAlpha(-1f), 1e-4f);   // kenetli
}
```

- [ ] **Step 2: Çalıştır, kırmızıyı gör** — `refresh_unity` (derle) → `read_console`. Beklenen: `NotebookFlow` / `NotebookOpenMath` bulunamadı derleme hatası.
- [ ] **Step 3: `NotebookOpenMath` ve `NotebookFlow`'u yaz.** Kolaylık: `SmoothStep` (ease-in-out) kapak için, `1-(1-x)^2` ease-out kalkış için; karartma ve yazılar doğrusal. Ses ipucu: önceki T < SoundAt ≤ yeni T ve durum Opening.
- [ ] **Step 4: Çalıştır, yeşili gör** — `run_tests` EditMode `group_names: ["NotebookFlowTests", "NotebookUITests"]`. Beklenen: hepsi geçer.

### Task 2: NotebookUI'yi animasyona ve seslere bağla

**Files:**
- Modify: `Assets/Scripts/UI/NotebookUI.cs` (`SetOpen`, `Update`, `Build`; yeni `Apply()`)
- Modify: `Assets/Scenes/SampleScene.unity` (yalnızca NotebookUI bileşenine iki ses atanır)

**Interfaces:**
- Consumes: Task 1'deki `NotebookFlow`, `NotebookOpenMath`.
- Produces: `public AudioClip openClip, closeClip; [Range(0,1)] public float sfxVolume = 0.8f;` alanları.

- [ ] **Step 1: Kurulum.** `Build()`'de: Dim + Vignette için bir `CanvasGroup` (karartma), sayfa içerikleri (header, counter, list, photoArea, detail, empty) ve hint için bir `CanvasGroup` (yazılar). Arkadaki "Cover" sol yarısı + LeftPage + SpineShadowL "sol yarı" olarak toplanır. Yeni "FrontCover" paneli: Book içinde, pivot (0, 0.5), merkezde, boyut (PageW + 14, BookH + 28), renk Cover'la aynı, hiyerarşide sayfaların üstünde. 2B `AudioSource` (playOnAwake false, spatialBlend 0, output `GameAudio.Group(AudioChannel.SFX)`).
- [ ] **Step 2: Sürüş.** `bool open` yerine `NotebookFlow flow`. `Update`: `ReadableView.IsOpen` erken dönüşü ve `CanToggle(flow.Current != Hidden, locked)` korunur. Tab/J: Hidden/Closing → `Open()`, Opening/Open → `Close()`; Esc: `Close()`. Hidden'dan açılırken: `root.SetActive(true)`, `PlayerControlLock.Push()`, `Rebuild()`. `Close()` true dönerse `closeClip` çalar. `Tick(Time.unscaledDeltaTime)`: `OpenSound` → `openClip`; `Hidden` → `root.SetActive(false)`, `PlayerControlLock.Pop()`. W/S yalnız `Current == Open`; yazılar `CanvasGroup.blocksRaycasts/interactable` yalnız Open'da true.
- [ ] **Step 3: `Apply()`** her karede (root aktifken): karartma alpha = `DimAlpha(T)`; Book `anchoredPosition.y = 20 - BookRise(T)`; açı = `CoverAngle(T)`; açı < 90: FrontCover görünür, `localRotation = Euler(0, açı, 0)`, sol yarı gizli; açı ≥ 90: FrontCover gizli, sol yarı görünür; yazılar alpha = `ContentAlpha(T)`.
- [ ] **Step 4: Sahneye sesleri ata.** `isPlaying` false iken `execute_code`: SampleScene'deki `NotebookUI`'ye `openClip = Notebook_Open`, `closeClip = Notebook_Close` (AssetDatabase), sahneyi kaydet. Beklenen: `read_console` temiz, alanlar dolu.
- [ ] **Step 5: Oyunda doğrula.** Play harness (MainMenu.OnStart → IntroCinematic Handoff). Reflection ile `flow`'u Open'a al, `T`'yi 0.1 / 0.3 / 0.5'e ayarlayıp `Apply()` çağırarak her birinde `manage_camera` ekran görüntüsü (`Temp/Shots_Notebook/`). Beklenen: 0.1'de kapalı defter aşağıda, karartma yarım; 0.3'te kapak dönerken; 0.5'te bugünkü açık defter. Hızlı aç-kapa-aç dizisi sonrası `PlayerControlLock` sayısı beklenen değerde; `Time.timeScale = 0` iken açılış ilerliyor. Konsol temiz. Ekran görüntüleri silinir, Play durdurulur.
- [ ] **Step 6: Tüm testler** — `run_tests` EditMode tümü. Beklenen: 171 + Task 1'in 8 testi = 179/179. PlayerPrefs `Settings.Language` = `tr`.

### Task 3: Ses notları

**Files:**
- Modify: `docs/ses-notlari.md` (yeni bölüm "Not defteri sesleri (7 Aralık)", "İpucu okuma ekranı: kağıt sesleri" bölümünün ardına)
- Modify: `docs/ses-notlari.pdf` (yeniden üretim)

- [ ] **Step 1: Bölümü yaz.** Tablo: dosya, süre, ne zaman çalar, kaynak. `Notebook_Open.wav` — 0.64 sn — açılışta kapak ayrılırken (0.15 sn) — Pixabay "Book Opening", Soumages (https://pixabay.com/sound-effects/film-special-effects-book-opening-345808/), 0.26–0.90 sn kesildi, mono 48 kHz, +21.3 dB, tepe −1.9 dBFS. `Notebook_Close.wav` — 0.38 sn — kapanış başında — Pixabay "Book Closing", freesound_community (https://pixabay.com/sound-effects/film-special-effects-book-closing-48311/), 0.84–1.22 sn kesildi, mono 48 kHz, −2.1 dB, tepe −3 dBFS. Pixabay İçerik Lisansı. SFX kanalı, 2B, volume 0.8 (`NotebookUI` > Sfx Volume). Ses arkadaşı isterse aynı adla değiştirebilir.
- [ ] **Step 2: PDF'i üret** — `python -I "$S/mdpdf.py" docs/ses-notlari.md "$S/ses.html" docs/ses-notlari.pdf "ProjectM · Ses notları · 7 Aralık 2026"`. Beklenen: PDF yazıldı, hata yok.

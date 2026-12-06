# Oyun sonu telefon konuşması — uygulama planı

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Oyun sonu sinematiğine Wayne'in Richard'ı aradığı telefon konuşmasını eklemek (ses + TR/EN altyazı), ölümden sonra Richard'ın telefondan seslenmesi; ahırda şaşırma sesini kaldırıp Wayne'in fısıltısını eklemek.

**Architecture:** Replikler ElevenLabs'te üretilip ffmpeg ile efektlenir (`Assets/Sfx/Ending/Dialogue/`). Zamanlama saf bir fonksiyonla replik sürelerinden hesaplanır (`EndCinematicMath.Schedule`). Kamera ve eller yeniden yazılmaz: builder pozları eski zaman çizelgesine göre üretiyor, yeni zaman `EndCinematicMath.BeatTime` ile eskiye eşlenir (inceleme–uzanma ve bekleme bölümleri esner). Altyazı girişteki `SubtitleLine`/`Subtitles` sistemiyle gösterilir.

**Tech Stack:** Unity 6.5 URP, Timeline, uGUI, NUnit EditMode; ElevenLabs MCP (`eleven_v4` üretim, `eleven_scribe_v1` kesim için transkripsiyon); ffmpeg; unityMCP doğrulama.

**Spec:** `docs/superpowers/specs/2026-12-06-son-telefon-design.md`

## Global Constraints

- Kullanıcı commit'leri kendisi yapar; hiçbir adım commit etmez.
- Türkçe altyazı metinleri spec tablosundaki gibi, birebir. İngilizce ses = İngilizce altyazı metni.
- ElevenLabs sesleri: Richard `iRc49NKOKzEg1DVxmcRs`, Wayne `wcATjh8zBDfepqUbl99V`, model `eleven_v4` (girişle aynı). ElevenLabs'e yalnızca replik metinleri gider.
- Ses arkadaşının dosyaları (`Cabinet_*`, `Ear_Ring`, `Balya_*`, `Heartbeat_Loop`) değiştirilmez.
- Level arkadaşının objeleri (ceset, örtü, dolap) taşınmaz; static flag / occlusion'a dokunulmaz.
- Derleme/refresh öncesi `EditorApplication.isPlaying` kontrol edilir. Testlerden sonra PlayerPrefs `Settings.Language` = `tr`.
- Ses/level değişiklikleri `docs/ses-notlari.md` ve `docs/level-notlari.md`'ye yazılır, PDF'leri yeniden üretilir (`scratchpad/mdpdf.py`).

## Review Focus

- İngilizcede altyazılar İngilizce, Türkçede Türkçe görünmeli (Loc tablosunda 11 satır eksiksiz) → Task 3 Step 6 kapsama testi, Task 4.
- Siyah ekrandaki R6–R7 altyazısı siyah görüntünün **üstünde** görünmeli → Task 3 `EndCinematic_SubtitleDrawnAboveBlack` + Play ekran görüntüsü.
- Hush (her şey susar) R4 bitmeden gelmemeli; R5 hush'tan sonra, gıcırtıdan önce → Task 2 testleri, Task 3 `Scene_HushAfterGetOutLine`.
- Konuşma sırasında ceset odası müziği replikleri bastırmamalı → Task 3 müzik kısma + Play ölçümü.
- Replik dosyalarından biri eksikse builder hata vermeli, sessizce kısa sinematik kurmamalı → Task 3 Step 3 LogError ve erken dönüş.

---

### Task 1: Seslendirme ve efektler

**Files:**
- Create: `Assets/Sfx/Ending/Dialogue/End_R1_IsItDone.wav`, `End_W1_Body.wav`, `End_R2_ABody.wav`, `End_W2_CallYou.wav`, `End_R3_Whose.wav`, `End_W3_Jacket.wav`, `End_R4_GetOut.wav`, `End_R5_Wayne.wav`, `End_R6_AnswerMe.wav`, `End_R7_Wayne.wav`
- Create: `Assets/Sfx/Ending/Phone_Ring.wav` (giden arama çalma sesi), `Assets/Sfx/Ending/Line_Hiss.wav` (hat cızırtısı döngüsü)
- Create: `Assets/Sfx/Barn/Barn_W_WhoThere.wav`
- Create (scratchpad, projeye girmez): `end_fx.py`, ham kayıtlar `end_orig/`

**Interfaces:**
- Produces: yukarıdaki dosya adları, sıra R1, W1, R2, W2, R3, W3, R4, R5, R6, R7 (Task 3 bu sırayla yükler; Task 4 `Barn_W_WhoThere`).

- [ ] **Step 1:** ElevenLabs'te üret (eleven_v4, ses etiketleri, replikler arası `[long pause]`, her konuşmacı tek istek). Richard: R1 `[on the phone, late at night, tired] Wayne. Is it done?`, R2 `[caught off guard] A body?`, R3 `[slow, uneasy] ...Whose body, Wayne?`, R4 `[sudden, urgent, tense, fast] Listen to me. Get out of there. Now.`, R5 `[quiet, worried] Wayne?`, R6 `[alarmed, louder] Wayne? [beat] ...Wayne! Answer me.`, R7 `[quiet, broken] ...Wayne.` Wayne: W1 `[low, shaken, almost whispering] Richard... there's a body down here. In the basement. Under a sheet.`, W2 `[uneasy] What do I do? You said call you. Not the station.`, W3 `[slow, realizing] I don't know. The jacket... it's the same as mine.`, ahır `[whisper, scared] ...Who's there?`
- [ ] **Step 2:** `eleven_scribe_v1` ile kelime zamanlarını al, her repliği ayrı ham wav olarak `end_orig/`'e kes (başta 0.05 sn, sonda 0.15 sn pay).
- [ ] **Step 3:** `end_fx.py` (dlg_fx.py'den): Richard R1–R5 telefon zinciri (AMR-NB 7.95k, cızırtı 0.005, her replikte 1 kopma, −22 LUFS); R6–R7 aynı zincir + `lowpass=f=1500`, −27 LUFS (yerde, dolabın altında). Wayne: taş oda yankısı `aecho=0.8:0.6:7|13|21|34:0.3|0.22|0.15|0.1`, −21 LUFS; ahır fısıltısı −26 LUFS, yankısız. Phone_Ring: ABD çalma sesi 440+480 Hz, 2 çalış (1.2 sn açık / 0.9 sn kapalı), telefon bandı, sonda 30 ms açılma tıkı, −24 LUFS. Line_Hiss: 4 sn pembe gürültü, bandpass 1400 Hz, −48 LUFS, döngüye uygun.
- [ ] **Step 4:** Doğrula: 13 dosya var; her repliği scribe ile tekrar yazıya döktür, metin spec'le eşleşsin; süreleri listele.
  Expected: 10 replik + 3 ses, transkriptler eşleşiyor.

### Task 2: Zamanlama (saf matematik)

**Files:**
- Modify: `Assets/Scripts/Cinematic/EndCinematicMath.cs` (`PhoneBuzzStarts`, `PhoneEnd` ve titreşim sabitleri silinir)
- Test: `Assets/Scripts/Editor/Tests/EndCinematicMathTests.cs` (`PhoneBuzz_Schedule`, `PhoneEnd_AfterLastBuzzAndTail`, `Builder_SilenceBeforeCreakIsTwoSeconds`, `Builder_EndsWhenPhoneStops` silinir)

**Interfaces:**
- Produces:
  - `public struct EndSchedule { public float[] lineStarts; public float ringAt, reach, hush, creak, turnStart, turnEnd, fall, black, end; }`
  - `public static EndSchedule Schedule(float[] lineLengths)` — 10 eleman, sıra R1, W1, R2, W2, R3, W3, R4, R5, R6, R7.
  - `public static float BeatTime(float t, float reach, float creak)` — yeni zaman → eski poz zamanı; `public static float BeatTimeInverse(float old, float reach, float creak)`.
  - Sabitler: `RingAt = 0.3f, FirstLineAt = 3.0f, LineGap = 0.45f, ReachAfterW3 = 0.6f, HushAfterR4 = 0.2f, SilenceBeforeR5 = 2.0f, CreakAfterR5 = 0.3f, R6AfterBlack = 1.6f, R7Gap = 1.2f, EndAfterR7 = 1.5f, OldReach = 13f, OldCreak = 15f`.

- [ ] **Step 1: Testler**
```csharp
static readonly float[] L = { 1.2f, 4.0f, 0.9f, 3.4f, 1.6f, 3.5f, 2.4f, 0.8f, 2.6f, 1.0f };
[Test] public void Schedule_LinesAreSequentialWithoutOverlap() {
    var s = EndCinematicMath.Schedule(L);
    Assert.AreEqual(EndCinematicMath.FirstLineAt, s.lineStarts[0], 1e-4f);
    for (int i = 1; i <= 6; i++) Assert.AreEqual(s.lineStarts[i-1] + L[i-1] + EndCinematicMath.LineGap, s.lineStarts[i], 1e-4f); }
[Test] public void Schedule_HushAfterGetOut_ThenSilence_ThenWayne() {
    var s = EndCinematicMath.Schedule(L);
    Assert.AreEqual(s.lineStarts[6] + L[6] + 0.2f, s.hush, 1e-4f);
    Assert.AreEqual(s.hush + 2.0f, s.lineStarts[7], 1e-4f);
    Assert.AreEqual(s.lineStarts[7] + L[7] + 0.3f, s.creak, 1e-4f); }
[Test] public void Schedule_ReachDuringJacketLine() {
    var s = EndCinematicMath.Schedule(L);
    Assert.AreEqual(s.lineStarts[5] + 0.6f, s.reach, 1e-4f); }
[Test] public void Schedule_FallKeepsOldOffsetsFromCreak() {
    var s = EndCinematicMath.Schedule(L);
    Assert.AreEqual(s.creak + 0.7f, s.turnStart, 1e-4f); Assert.AreEqual(s.creak + 1.1f, s.turnEnd, 1e-4f);
    Assert.AreEqual(s.creak + 1.1f, s.fall, 1e-4f); Assert.AreEqual(s.creak + 1.9f, s.black, 1e-4f); }
[Test] public void Schedule_RichardCallsAfterBlack_ThenCredits() {
    var s = EndCinematicMath.Schedule(L);
    Assert.AreEqual(s.black + 1.6f, s.lineStarts[8], 1e-4f);
    Assert.AreEqual(s.lineStarts[8] + L[8] + 1.2f, s.lineStarts[9], 1e-4f);
    Assert.AreEqual(s.lineStarts[9] + L[9] + 1.5f, s.end, 1e-4f); }
[Test] public void BeatTime_MapsKnotsAndIsMonotonic() {
    Assert.AreEqual(0.6f, EndCinematicMath.BeatTime(0.6f, 21f, 27f), 1e-4f);
    Assert.AreEqual(13f, EndCinematicMath.BeatTime(21f, 21f, 27f), 1e-4f);
    Assert.AreEqual(15f, EndCinematicMath.BeatTime(27f, 21f, 27f), 1e-4f);
    Assert.AreEqual(16.9f, EndCinematicMath.BeatTime(28.9f, 21f, 27f), 1e-4f);
    float prev = -1f; for (float t = 0; t < 35f; t += 0.1f) { float b = EndCinematicMath.BeatTime(t, 21f, 27f); Assert.GreaterOrEqual(b, prev); prev = b; } }
[Test] public void BeatTime_InverseRoundTrips() {
    foreach (var t in new[] { 0.5f, 5f, 19f, 24f, 30f })
        Assert.AreEqual(t, EndCinematicMath.BeatTimeInverse(EndCinematicMath.BeatTime(t, 21f, 27f), 21f, 27f), 1e-3f); }
```
- [ ] **Step 2:** EditMode `EndCinematicMathTests` çalıştır. Expected: derleme hatası (`Schedule`, `BeatTime` yok).
- [ ] **Step 3:** Uygula. `BeatTime`: parça doğrusal düğümler (0,0), (1.2,1.2), (reach,13), (creak,15); creak'ten sonra `t - creak + 15`. `BeatTimeInverse` aynı düğümlerin tersi. `Schedule`: R1…R4 art arda (`LineGap`), kalanlar yukarıdaki sabitlerle; `ringAt = RingAt`.
- [ ] **Step 4:** Testleri çalıştır. Expected: `EndCinematicMathTests` hepsi PASS.

### Task 3: Sinematiği yeniden kur (builder + çalışma zamanı + altyazı)

**Files:**
- Modify: `Assets/Scripts/Editor/EndCinematicBuilder.cs` (`T_*` sabitleri → `Schedule` sonucu; poz/el örnekleme `BeatTime` üzerinden; adım zamanları `BeatTimeInverse`; ses parçaları; altyazı; preload listesi; `RenderCheckFrames`)
- Modify: `Assets/Scripts/Cinematic/EndCinematic.cs` (altyazı, müzik kısma, Black sırası)
- Modify: `Assets/Resources/Localization/strings.txt` (+10 satır)
- Test: `Assets/Scripts/Editor/Tests/EndCinematicBuildTests.cs` (yeni), `EndCinematicMathTests.EndingSounds_ArePreloaded` (güncellenir)

**Interfaces:**
- Consumes: Task 1 dosya adları; Task 2 `Schedule`, `BeatTime`, `BeatTimeInverse`, `EndSchedule`.
- Produces: `EndCinematic.subtitleText (Text)`, `EndCinematic.subtitles (SubtitleLine[])`, `EndCinematic.musicDuck (float = 0.35f)`; Timeline parçaları `Diyalog`, `Cagri`, `Hat`; `Telefon` parçası kalkar.

- [ ] **Step 1: Testler** (`EndCinematicBuildTests`, kaydedilmiş `EndCinematic.playable` ve açık sahneyi okur):
  - `Timeline_HasAllTenLinesInOrder`: `Diyalog` parçasında 10 klip, klip adları Task 1 sırasında, başlangıçlar artan, çakışma yok.
  - `Timeline_NoPhoneBuzzTrack`: `Telefon` adlı parça yok.
  - `Timeline_EndsAfterLastLine`: `tl.duration` ≥ son klip bitişi + 1.4.
  - `Scene_HushAfterGetOutLine`: sahnedeki `EndCinematic.hushAt` ≥ R4 bitişi; `creakAt` > R5 bitişi; `blackAt` < R6 başlangıcı.
  - `Scene_SubtitlesCoverEveryLine`: `subtitles.Length == 10`, her `start` ilgili klibin başlangıcına eşit, metinler spec TR metinleri.
  - `EndCinematic_SubtitleDrawnAboveBlack`: aynı Canvas'ta `subtitleText` sibling index'i `black`'ten büyük.
  - `EndingSounds_ArePreloaded`: listede `Phone_Buzz` yerine 10 replik + `Phone_Ring` + `Line_Hiss`.
- [ ] **Step 2:** Testleri çalıştır. Expected: FAIL (parça/alan yok).
- [ ] **Step 3: Builder.** Replikler `Assets/Sfx/Ending/Dialogue/` altından; biri yoksa `Debug.LogError` ve `Build` sahneye dokunmadan döner. `var s = EndCinematicMath.Schedule(lengths)`. Poz/el/kabine eğilme örneklemesinde her `t` için mevcut fonksiyonlar `BeatTime(t, s.reach, s.creak)` ile çağrılır; dolap açısı ve arka ışık runtime'da yeni zamanlarla (`creakAt`, `fallAt`) hesaplanmaya devam eder. Adım sesleri: yeni zaman = `BeatTimeInverse(StepTimes[i], …)`. Ses parçaları (hepsi Cinematic grubundaki `Audio_<parça>` kaynaklarına bağlı, preload açık): `Cagri` Phone_Ring @ `ringAt` vol 0.7; `Diyalog` 10 klip @ `lineStarts` vol 1.0; `Hat` Line_Hiss arka arkaya klipler `hush`→`end` vol 0.6; gıcırtı @ `creak`; devrilme @ `black - FallImpactIn`, `lineStarts[8]`'de kesilir; çınlama @ `black + 0.05`. `ec.hushAt/blackAt/endAt/fallAt/creakAt` = schedule. Altyazı: Canvas'ta `EndSubtitle` (IntroCinematicBuilder.SetupSubtitle stili), `EndBlack`'ten sonra sıralı; satırlar `SubtitleLine(start, min(start+len+0.35, sonrakiStart-0.05), trMetin)`.
- [ ] **Step 4: Runtime.** `EndCinematic.LateUpdate`: `Subtitles.IndexAt` + `Subtitles.Alpha` + `Loc.T` (IntroCinematic deseni). `BeginMain`: `musicSource.volume *= musicDuck`. `Black()`: siyah `SetAsLastSibling`'den sonra `subtitleText.transform.SetAsLastSibling()`.
- [ ] **Step 5: strings.txt** — 10 satır `TR\tEN` (spec tablosundan; R6 tek satır: `Wayne? ...Wayne! Cevap ver.\tWayne? ...Wayne! Answer me.`).
- [ ] **Step 6:** `isPlaying` değilken derle, `EndCinematicBuilder.Build()`, sahneyi kaydet; tüm EditMode testleri.
  Expected: hepsi PASS (`LocCoverageTests.EveryPlayerTextHasBothLanguages` dahil); konsolda hata yok.
- [ ] **Step 7: Play doğrulaması** (önceki harness: MainMenu.OnStart, giriş atla ve `Handoff`, `BeginMain`): `[SND]` rms logu + o anki altyazı metni logu. Expected: replikler zamanında duyulur (rms > 0.01), hush'tan R5'e kadar yalnızca hat cızırtısı (rms < 0.005), çarpma duyulur, siyahta R6–R7 ve altyazısı görünür (ekran görüntüsü), `end`'de credits. Aynısı İngilizce (altyazı İngilizce, ekran görüntüsü). Dili `tr`'ye geri al.

### Task 4: Ahır — şaşırma yok, Wayne'in fısıltısı

**Files:**
- Modify: `Assets/Scripts/Cinematic/BarnScare.cs` (`gasp` alanı ve `PlayOneShot(gasp)` silinir; `public AudioClip whisper; public string whisperLine = "...Kim var orada?";`)
- Modify: `Assets/Scripts/Cinematic/BarnScareMath.cs` (`public const float T_Whisper = T_Heart + 0.5f;`)
- Modify: `Assets/Scripts/Editor/BarnScareBuilder.cs` (`scare.gasp` satırı → `scare.whisper = Barn_W_WhoThere`)
- Modify: `strings.txt` (+1: `...Kim var orada?\t...Who's there?`)
- Test: `Assets/Scripts/Editor/Tests/BarnScareMathTests.cs`

- [ ] **Step 1: Testler** `Whisper_AfterHeartbeatBeforeRelease`: `Assert.Greater(BarnScareMath.T_Whisper, BarnScareMath.T_Heart); Assert.Less(BarnScareMath.T_Whisper, BarnScareMath.T_Release);` ve `Barn_HasNoGaspField`: `Assert.IsNull(typeof(BarnScare).GetField("gasp"));`
- [ ] **Step 2:** Çalıştır. Expected: FAIL.
- [ ] **Step 3:** Uygula. `Run()` içinde `T_Whisper`'da `whisper` 2D, SFX kanalı, vol 0.9 çalar ve `HudMessage.Show(Loc.T(whisperLine), 2f)`.
- [ ] **Step 4:** BarnScareBuilder'ı çalıştır, sahneyi kaydet, tüm testler. Expected: PASS.
- [ ] **Step 5: Play:** olayı tetikle (önceki ahır harness'ı: oyuncuyu ön bölüme koy, `Run` coroutine). Expected: kalp atışı var, nefes yok, fısıltı + yazı görünür.

### Task 5: Notlar

- [ ] `ses-notlari.md`: oyun sonu bölümü yeni akış ve tablo (replikler, zamanlar, efekt zinciri, `Phone_Buzz` artık kullanılmıyor, gerçek çalma sesi ve hat cızırtısı isteği); ahır tablosu (gasp kalktı, fısıltı eklendi).
- [ ] `level-notlari.md`: sinematik süresi ve akış; level tarafında değişiklik yok.
- [ ] İki PDF'i yeniden üret. Geçici dosyaları sil (`Temp/Shots*`).

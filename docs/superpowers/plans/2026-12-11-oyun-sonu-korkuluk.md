# Oyun sonu: ceket, saat ve korkuluk — uygulama planı

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Dolap devrilmesini kaldırıp sonu "örtü köşesi → ceset kolunda saat → kendi bileğinde aynı saat → dönüş → korkuluk → duraksama → fener titrer → saldırı → siyah" akışıyla değiştirmek.

**Architecture:** Zamanlar `EndCinematicMath.Schedule`'da (telefon replik sürelerinden). Kamera ve el pozları builder'da "poz zamanında" yazılır, `EndCinematicMath.BeatTime` ile gerçek zamana eşlenir (düğümler artık 7 tane). Örtü köşesi animasyon klibinde, korkuluk atılması ve fener titremesi oyunda `EndCinematic.LateUpdate`'te koddan.

**Tech Stack:** Unity 6.5 URP, Timeline, NUnit EditMode testleri, unityMCP.

**Spec:** `docs/superpowers/specs/2026-12-11-oyun-sonu-korkuluk-design.md`

## Global Constraints

- Telefon konuşması, replik dosyaları ve altyazı metinleri değişmez (`LinesTR` aynen).
- Dönemeç hiçbir yazı/replikte söylenmez; kimlik yalnızca ceket kolu + aynı saat.
- Dolap devrilmez (hareket kodu ve `Dolap_Devrilme` parçası kalkar).
- Yeni sesler Cinematic kanalından: `Resources/Korku/Ani/Korku_Vurgu_Cok_Bas.wav`, `Resources/Korku/Ani/Korku_Darbe.wav`, `Sfx/Ending/Breath_Hold.mp3`.
- Susturma düzeni (`HushChannels`, `GameAudioSettings.SetMuted`) aynen kalır.
- `execute_code` için `compiler: codedom` (C# 6). Derlemeden önce `isPlaying` bak. Commit kullanıcının.

## Review Focus

1. Kısa/uzun replik süreleri: sıra (köşe < W3 < bilek < R4 < … < siyah < R6) her uzunlukta korunmalı → `Schedule_EndingBeatsInOrder` iki farklı süre setiyle.
2. Fener titreme penceresi dışında hiç sönmemeli (siyah sonrası dahil) → `Flashlight_OnOutsideFlicker`.
3. Korkuluk siyahtan önce kameranın içinden geçmemeli: atılma siyah anında biter → `Lunge_AcceleratesAndArrivesAtBlack` + oyun içi görüntü.
4. Korkuluk sinematik başlamadan (oyunda) görünmemeli → `Scene_ScarecrowHiddenAtStart`.
5. Editörde kare kontrolü sahneyi bozmamalı (korkuluk/fener eski hâline döner) → `RenderFrames` finally bloğu; oyun içi görüntü öncesi sahne kaydedilmez.

---

### Task 1: Zaman çizelgesi ve saf hesaplar (`EndCinematicMath`)

**Files:**
- Modify: `Assets/Scripts/Cinematic/EndCinematicMath.cs`
- Test: `Assets/Scripts/Editor/Tests/EndCinematicMathTests.cs`

**Interfaces — Produces:**
- `EndSchedule` alanları: `lineStarts, ringAt, pull, pullEnd, wrist, back, hush, creak, turnStart, turnEnd, pauseEnd, lungeStart, black, end` (`reach`, `fall` kalkar).
- Sabitler (public): `PullBeforeW3 = 1.6f, PullDuration = 1.0f, WristAfterW3 = 0.5f, TurnStartAfterCreak = 0.7f, TurnDuration = 0.4f, PauseDuration = 1.2f, FlickerDuration = 0.3f, LungeDuration = 0.35f`.
- `public static readonly float[] PoseKnots = { 0f, 1.2f, 13f, 14f, 15.1f, 18.5f, 20.5f }` — poz zamanı düğümleri (0, blend, pull, pullEnd, wrist, back, creak); gıcırtıdan sonra kayma sabit.
- `float BeatTime(float t, EndSchedule s)`, `float BeatTimeInverse(float old, EndSchedule s)`.
- `float CornerLift(float t, float start, float end)` → 0..1, smooth.
- `float LungeProgress(float t, float start, float end)` → 0..1, u².
- `bool FlashlightOn(float t, float flickerStart)` → pencere `[start, start+0.3]` içinde iki sönme: göreli `[0.04, 0.10)` ve `[0.17, 0.25)`.
- `CabinetAngle` ve dolap sabitleri kalkar.

- [ ] **Step 1: Testleri yaz** — dolap testleri, `Schedule_ReachDuringJacketLine`, `Schedule_FallKeepsOldOffsetsFromCreak`, eski `BeatTime_*` silinir; eklenir:
  - `Schedule_PullAndWristAroundJacketLine`: `pull == W3 - 1.6`, `pullEnd == pull + 1.0`, `wrist == W3 + 0.5`, `back == lineStarts[6]`.
  - `Schedule_AttackBeats`: `turnStart == creak + 0.7`, `turnEnd - turnStart == 0.4`, `pauseEnd - turnEnd == 1.2`, `lungeStart - pauseEnd == 0.3`, `black - lungeStart == 0.35`.
  - `Schedule_EndingBeatsInOrder` (iki süre seti: mevcut `L` ve tüm replikler 0.6 sn): `pull < pullEnd < lineStarts[5] < wrist < back < hush < lineStarts[7] < creak < turnStart < turnEnd < pauseEnd < lungeStart < black < lineStarts[8]`.
  - `BeatTime_MapsKnotsAndIsMonotonic`: düğüm gerçek zamanları `PoseKnots`'a eşlenir; `BeatTime(creak + 2.95) == 20.5 + 2.95`; 0..end monoton.
  - `BeatTime_InverseRoundTrips`.
  - `CornerLift_Profile`: başta 0, sonda 1, ortada (0,1), monoton.
  - `Lunge_AcceleratesAndArrivesAtBlack`: `start`'ta 0, `end`'de 1, ilk yarıdaki ilerleme < 0.5.
  - `Flashlight_OnOutsideFlicker`: `start - 5 .. start` ve `start + 0.3 .. start + 10` her 0.01'de açık.
  - `Flashlight_FlickersTwice`: pencerede 0.005 adımla örneklenince açık→kapalı geçişi tam 2 kez.
- [ ] **Step 2: Çalıştır, kırmızı** (derleme hatası: yeni üyeler yok).
- [ ] **Step 3: Uygula.**
- [ ] **Step 4: `EndCinematicMathTests` yeşil.**

### Task 2: Oyun içi korkuluk, fener, dolapsız `EndCinematic`

**Files:** Modify `Assets/Scripts/Cinematic/EndCinematic.cs`

**Interfaces — Produces (builder bağlar):**
- Kalkar: `cabinet, cabinetPivot, cabinetAxis, fallAt, ApplyCabinet, ResetCabinet`.
- Eklenir: `public Transform scarecrow; public Vector3 scarecrowHit; public float showScarecrowAt, flickerAt, lungeAt; public Light[] flashLights;`
- `public void ApplyScarecrow(float t)` — `t < showScarecrowAt` ise gizli; değilse görünür, konum `Lerp(rest, scarecrowHit, LungeProgress(t, lungeAt, blackAt))`.
- `public void ApplyFlashlight(float t)` — `flashLights` → `FlashlightOn(t, flickerAt)`.
- `public void ResetScarecrow()` — dinlenme konumu + gizli, fener açık.
- Testler Task 3'te (sahne kurulumuyla).

### Task 3: Builder — pozlar, köşe, saat, korkuluk, sesler

**Files:**
- Modify: `Assets/Scripts/Editor/EndCinematicBuilder.cs`
- Test: `Assets/Scripts/Editor/Tests/EndCinematicBuildTests.cs`, `EndCinematicMathTests.cs` (ses testleri)

**Interfaces — Consumes:** Task 1 ve 2'nin tümü.

**Kararlar:**
- Poz sabitleri: `T_Pull=13, T_PullEnd=14, T_Wrist=15.1, T_Back=18.5, T_Creak=20.5, T_TurnStart=21.2, T_TurnEnd=21.6, T_PauseEnd=22.8, T_LungeStart=23.1, T_Black=23.45`.
- Örtü köşesi `EndCinematic/OrtuKosesi`: menteşe örtünün baş ucu kenarında (zeminde), parça ceset kolunun üstüne serili, çift yüzlü ızgara mesh, `Linen_Dirty`; klipte menteşe çevresinde `150° * CornerLift` döner. Sol el 13'te serbest kenarı tutar, 14'e kadar onu izler.
- Saat `Saat` (kasa silindir + kayış + açık yüz): Wayne `Rig/ForeL` ve `CesetKolu/Olcek/Fore` çocuğu, bilekten 3.5 cm geride.
- Bilek bakışı: sol el 14–15.1 dizin önünde avuç aşağı poza gelir, bakış 15.1–15.8 bileğe iner; 18.5–19.3 cesede döner, el sarkar.
- Korkuluk `EndCinematic/Korkuluk`: `farm_details.fbx` içindeki `Scarecrow` mesh'i + aynı malzemeler, çömelmiş kameranın arkasında (dolap yönünde) ~1.5 birim, kameraya dönük, başta kapalı. `scarecrowHit`: yüzü siyah anında kameraya varır.
- Bakış dönüşte korkuluğun yüzüne; duraksamada hafif titreme; atılmada sol el savunmaya kalkar.
- Timeline: `Dolap_Devrilme` kalkar; `Vurgu` (turnEnd), `Nefes` (turnEnd + 0.1), `Darbe` (black) eklenir; gıcırtı ve çınlama aynen.

- [ ] **Step 1: Testleri yaz:**
  - `Timeline_NoCabinetFall_HasAttackSounds`: `Dolap_Devrilme` yok; `Vurgu`, `Nefes`, `Darbe` var; `Darbe` başlangıcı `ec.blackAt`.
  - `Scene_CabinetDoesNotMove`: `typeof(EndCinematic).GetField("cabinet") == null`.
  - `Scene_ScarecrowHiddenAtStart`: `ec.scarecrow` var, `activeSelf == false`, `ec.lungeAt + 0.35 == ec.blackAt`.
  - `Scene_WatchOnBothWrists`: `Rig/ForeL/Saat` ve `CesetKolu/Olcek/Fore/Saat` var.
  - `Scene_SheetCornerCoversCorpseWrist`: `OrtuKosesi` var, malzemesi `Linen_Dirty`; ceset saati köşenin xz sınırları içinde.
  - `Scene_FlashLightsBound`: `ec.flashLights` iki ışık.
  - Ses: `FallSound_LeavesHeadroom` → `ImpactSound_LeavesHeadroom` (`Darbe` için `peak*vol <= 0.6`); preload listesine yeni üç ses, `Cabinet_Fall` çıkar.
- [ ] **Step 2: Kırmızı** (yeni sahne objeleri yok).
- [ ] **Step 3: Builder'ı uygula, Tools > End Cinematic > Build, sahneyi kaydet.**
- [ ] **Step 4: Bu testler yeşil.**

### Task 4: Doğrulama

- [ ] Tüm EditMode testleri.
- [ ] `RenderFrames` ile köşe, bilek, dönüş, duraksama anları; poz ince ayarı.
- [ ] Oyunda uçtan uca: menüyü geç (`MainMenu.OnStart` yansıma, `IntroCinematic.skipClock = 0`), oyuncuyu cesede getir, `BeginMain`, anahtar anlarda ekran görüntüsü (köşe, bilek, dönüş, duraksama, siyah).
- [ ] Geçici dosyaları (`Temp/ICShots`, ekran görüntüleri) sil; `Settings.Language == "tr"`.

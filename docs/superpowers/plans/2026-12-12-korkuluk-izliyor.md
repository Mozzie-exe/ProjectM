# Korkuluk izliyor — Uygulama Planı

> **For agentic workers:** Kullanıcı alt ajan istemiyor: superpowers:executing-plans ile bu oturumda uygulanır. Adımlar `- [ ]` ile izlenir.

**Goal:** Ev–ahır yolunda ve tarlada oyuncuya "korkuluk beni izliyor" dedirten, bakılmazken olan küçük olaylar.

**Architecture:** Kurallar (açı, mesafe, zaman) saf `WatchMath` ve `RustleGate` içinde; üç küçük bileşen (`ScarecrowWatch`, `RoadScare`, `FieldRustle`) bunları sahneye uygular. `ScarecrowFace` editör yardımcısı yüzü ekler. `ScarecrowWatchBuilder` hepsini kurar.

**Tech Stack:** Unity 6.5 URP, C#, NUnit EditMode.

**Spec:** `docs/superpowers/specs/2026-12-12-korkuluk-izliyor-design.md`

## Global Constraints

- Oyuncu bir korkuluğun döndüğünü ya da kaybolduğunu görmez.
- `Korkuluk_Cebi` ve korkuluğu (190.3, 385.9) yer değiştirmez; yalnızca dikey eksende döner.
- Kamera çekme, kontrol alma, ani vurgu sesi, yeni ses dosyası yok.
- Oyuncu kamerası `MouseLook`'tan alınır; `Camera.main` boş döner.
- Modelin önü yerel −Y; duruş `Quaternion.Euler(270, yaw, 0)`.
- `BarnScareBuilder.Build` ve `EndCinematicBuilder` **çalıştırılmaz**. İlkinin sabit konumları sahneden 60 m kaymış; bu ayrı bir iş.
- Sahne yalnızca gerçek değişiklik için kaydedilir. Commit'i kullanıcı yapar.

## Review Focus

- Oyuncu korkuluğa çok yakınken arkasını döner: kollar geniş açı kaplar, dönüş göz ucunda görülmemeli (Task 1, `Unseen_CloseNeedsWiderMargin`).
- Oyuncu fotoğrafı tarlaya hiç uğramadan bulur: tek seferlik dönüş hiç yaşanmamış olsa da dördü birden çalışmalı (Task 1, `ShouldTurn_PhotoSkipsFirstStage`).
- Oyuncu lambaya bakmadan ahıra koşar: lamba yine sönmeli, sonsuza dek yanık kalmamalı (Task 1, `LampTrigger_FallbackWhenNotLooking`).
- Oyuncu hışırtı sürerken anahtarı alır, tarladan çıkar ya da not defterini açar: ses takılı kalmamalı (Task 1, `Rustle_StopsWhenConditionsEnd`).
- Oyuncu dönmüş korkuluğun cebinden anahtarı almak ister: cep ulaşılabilir kalmalı (Task 4, oyunda kontrol).

---

### Task 1: Kurallar

**Files:** Create `Assets/Scripts/Gameplay/WatchMath.cs`, `Assets/Scripts/Gameplay/RustleGate.cs`; Test `Assets/Scripts/Editor/Tests/WatchMathTests.cs`

**Interfaces — Produces:**
- `WatchMath.Unseen(float angleDeg, float halfViewDeg, float distance, float halfWidth) -> bool`; pay = `max(10, atan(halfWidth/distance) + 5)`
- `WatchMath.ShouldTurn(bool unseen, float distance, bool hasPhoto, bool noticed, bool firstTurnUsed) -> bool`
- `WatchMath.FacingYaw(Vector3 from, Vector3 to) -> float`
- `WatchMath.LampTrigger(float distance, bool inView) -> bool`
- `WatchMath.LampGain(float t) -> float` (0–1, t = tetikten beri)
- Sabitler: `NoticeDistance=25`, `MinTurnDistance=3`, `LampNear=35`, `LampForce=15`, `RoadCrowNear=18`, `BangDelay=1`, `LampOutAt=0.9`, `ArmHalfWidth=2.2`
- `RustleGate.Tick(float dt, bool allowed, bool moving) -> bool` (hışırtı çalıyor mu); `int Bouts`; sabitler `MaxBouts=3`, `MinGap=25`, `StopDelay=0.6`, `MaxBoutTime=8`, `WalkBefore=2` (başlamadan önce kesintisiz yürüme)

- [ ] **Step 1: Testleri yaz**
  - `Unseen_InViewIsFalse`: `Unseen(0,45,20,2.2)` false; `Unseen(50,45,20,2.2)` false; `Unseen(70,45,20,2.2)` true.
  - `Unseen_CloseNeedsWiderMargin`: `Unseen(70,45,3,2.2)` false; `Unseen(90,45,3,2.2)` true.
  - `ShouldTurn_NeverWhileSeenOrTooClose`: `unseen=false` → false; `distance=2` → false.
  - `ShouldTurn_BeforePhotoOnceAndOnlyNoticed`: fotoğraf yok: `noticed=false` → false; `noticed=true, used=false` → true; `used=true` → false.
  - `ShouldTurn_PhotoSkipsFirstStage`: `hasPhoto=true, noticed=false, used=false` → true.
  - `FacingYaw_PointsFrontAtPlayer`: 4 yön için `Quaternion.Euler(270,yaw,0) * Vector3.down` ile hedef yönü arası < 1°.
  - `LampTrigger_NeedsLook`: `(30,true)` true; `(30,false)` false; `(40,true)` false.
  - `LampTrigger_FallbackWhenNotLooking`: `(14,false)` true.
  - `LampGain_FlickersTwiceThenStaysOff`: `LampGain(0)==1`; 0–0.9 arasında 0.4'ün altına tam iki kez iner, ikisinden sonra 0.6'nın üstüne çıkar; `t>=0.9` için 0.
  - `Rustle_StartsAfterWalking`, `Rustle_StopsAfterPlayerStops` (0.5 sn'de hâlâ çalar, 0.7 sn'de susar), `Rustle_GapAndMax` (aralık ≥ 25 sn, toplam 3), `Rustle_StopsWhenConditionsEnd` (`allowed=false` → aynı Tick'te false), `Rustle_BoutEndsAfter8s`.
- [ ] **Step 2: İmzaları boş gövdeyle ekle, koş** — `run_tests group_names=WatchMathTests`; beklenen: derlenir, testler FAIL.
- [ ] **Step 3: Gövdeleri yaz.** `LampGain`: 0.15–0.25 ve 0.45–0.6 sn'de kısılır, 0.9'da söner.
- [ ] **Step 4: Koş** — beklenen: hepsi PASS.

### Task 2: Yüz

**Files:** Create `Assets/Scripts/Editor/ScarecrowFace.cs`; Modify `BarnScareBuilder.cs` (`BuildScarecrow`), `EndCinematicBuilder.cs` (`BuildScarecrow`), sahne; Test `Assets/Scripts/Editor/Tests/ScarecrowWatchSceneTests.cs`

**Interfaces — Produces:** `ScarecrowFace.Build(Transform scarecrow) -> Transform`: varsa eski `Yuz` silinir, yenisi kurulur. Kafa yerel ölçüsü: merkez x 0, z 2.0–2.4, ön yüzey y ≈ −0.19.

- [ ] **Step 1: Testi yaz** — `AllScarecrows_HaveFaceOnFront`: sahnede mesh'i `Scarecrow` olan **en az 6** obje; her birinde tek `Yuz`, en az 3 renderer, 0 collider, `Yuz` renderer'larının yerel y'si < 0.
- [ ] **Step 2: Koş** — beklenen: FAIL (yüz yok).
- [ ] **Step 3: `ScarecrowFace`'i yaz.** İki göz (yassı silindir, çap ~0.075, z ≈ 2.27, x ±0.075; biri biraz aşağıda) ve ağız (ince yatay çizgi + 5 dikey dikiş, z ≈ 2.12). Malzeme `Fixture_Dark`; parçalar gölge düşürmez. Yüz yan ya da tepeden bakınca kafadan 2 cm'den fazla çıkmaz.
- [ ] **Step 4: İki builder'ın `BuildScarecrow`'una çağrıyı ekle** (menüler çalıştırılmaz). Altı sahne korkuluğuna `execute_code` ile uygula, sahneyi kaydet.
- [ ] **Step 5: Koş ve kare al** — test PASS. Geçici kamerayla fener benzeri ışıkta 10 m'den bir kare; göz ve ağız seçilmeli.

### Task 3: Bileşenler ve kurulum

**Files:** Create `Assets/Scripts/Gameplay/ScarecrowWatch.cs`, `RoadScare.cs`, `FieldRustle.cs`, `Assets/Scripts/Editor/ScarecrowWatchBuilder.cs`; Modify sahne; Test `ScarecrowWatchSceneTests.cs`

**Interfaces:**
- Consumes: Task 1 kuralları, `ScarecrowFace.Build`, `Progress.Has`, `BarnScare.Fired`, `GameAudio.PlayAt`, `PlayerInventory.Instance`.
- Produces: `ScarecrowWatch.crows : Transform[]`; `RoadScare { Light lamp; Renderer glow; Transform crow; Transform bangPoint; BarnScare barn; AudioClip bang; }`; `FieldRustle { Vector3 areaMin, areaMax; AudioClip rustle; }`. Kök obje `KorkulukIzliyor`.

- [ ] **Step 1: Sahne testlerini ekle**
  - `Watch_HasFourFieldScarecrows`: `crows.Length == 4`, hepsi `FarmSet/Scarecrows` altında, tekrarsız.
  - `PocketKey_StaysOnItsScarecrow`: `Korkuluk_Cebi`'nin ebeveyni `crows` içinde; ebeveyn konumu (190.3, 10, 385.9) ± 0.5.
  - `RoadCrow_HasNoColliderAndStandsOffPath`: collider yok; ahır kapısı–ev doğrusuna uzaklığı 25–45 m.
  - `Lamp_SingleShadowless`: `lamp.shadows == None`, `KorkulukIzliyor` altında tek `Light`, menzil ≤ 15.
  - `Lamp_VisibleFromPath`: lambadan 100 m güneyde, yol ekseninin ±15 m'sindeki 7 göz noktasından en az 4'ü lambayı engelsiz görür.
- [ ] **Step 2: Koş** — beklenen: yeni testler FAIL.
- [ ] **Step 3: `ScarecrowWatch`.** Her karede dört korkuluk için `Unseen` + `ShouldTurn`; dönünce `rotation = Euler(270, FacingYaw, 0)`. `noticed`: oyuncu o korkuluğu 25 m içinde, görüşündeyken gördü. Sinematikte (oyuncu kamerası kapalıyken) çalışmaz.
- [ ] **Step 4: `RoadScare`.** Lamba: `LampTrigger` → `LampGain` ile söner, `BangDelay` sonra `bangPoint`'te bir çarpma (hacim 0.9, menzil 80 m). Kapı daha önce açıldıysa tetiklenmeden söner. Yol korkuluğu: (oyuncu < 18 m **ya da** `barn.Fired`) **ve** `Unseen` ise `SetActive(false)`.
- [ ] **Step 5: `FieldRustle`.** `allowed` = alan içinde, `CluePhoto` var, `KeyBasement` yok, `PlayerMovement` etkin. Döngülü tek `AudioSource` (SFX grubu, `Apply3D`) oyuncunun 5 m arkasında, 8 m yanında ilerler; 0.3 sn'de açılır, 0.2 sn'de kısılır. Taraf her seferinde rastgele.
- [ ] **Step 6: `ScarecrowWatchBuilder`** (`Tools/Level/Build Scarecrow Watch`). Eski `KorkulukIzliyor`'u siler, yeniden kurar. Lamba `Kulube_Int_Lantern` kopyası, `Ahir_Kapi_Sag_Aralik` renderer'ından dışarı ~4 m'de 2 m'lik direkte. Yol korkuluğu zemine oturtulup (-125, 330) civarına, yüzü yola dönük. Tarla alanı `Field` çitinin sınırlarından (x 135–228, z 274–409). Konumlar sahnedeki objelerden hesaplanır. Altı korkuluğa `ScarecrowFace.Build` uygular.
- [ ] **Step 7: Kur, kaydet, tüm EditMode'u koş** — beklenen: hepsi PASS (254 + yeniler).

### Task 4: Oyunda doğrulama ve belge

**Files:** Modify `docs/level-notlari.md`, `docs/itch-yol-haritasi.md` (1.3), tasarım notunun durumu

- [ ] **Step 1: Yol** — Play'de yolun ortasından lamba görünüyor mu; 35 m'de bakarken ve koşarken sönüyor mu, çarpma geliyor mu; siluet fener kapalı/açık kareleri; yaklaşıp bakmayınca kayboluyor mu.
- [ ] **Step 2: Tarla** — fotoğraftan önce tek dönüş; fotoğrafı ekleyip dördünün dönüşü; dönüş anındaki karede korkuluk ekranda değil; hışırtı yürürken var, durunca yok; dönmüş korkuluğun cebinden anahtar alınıyor.
- [ ] **Step 3: Ahır ve oyun sonu** — korkuluğun göründüğü anlardan birer kare; yüz doğru yönde ve görüntüyü bozmuyor.
- [ ] **Step 4: Gerekirse ince ayar** — test sınırları içinde; sonra tüm EditMode yeniden. Konsolda hata yok; dil "tr"; geçici kareler silindi.
- [ ] **Step 5: Belgeleri güncelle, sonucu kullanıcıya bildir.** Commit kullanıcıda.

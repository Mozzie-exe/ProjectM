# Ahır v2 (bekleyiş + korkuluk) — uygulama planı

> **Ajanlar için:** GEREKLİ ALT BECERİ: superpowers:executing-plans (bu oturumda, satır içi). Adımlar `- [ ]`.

**Amaç:** Ahır olayına bekleyiş (oyuncuyla ilerleyen samanlık adımları + sessizlik), balyalardan sonra samanlıkta
korkuluk ve sonrasında tek gıcırtılar eklemek.

**Mimari:** Bekleyişin durum makinesi saf bir sınıf (`BarnBuildup`); zamanlar ve küçük hesaplar `BarnScareMath`'te.
`BarnScare` bekleyişi her karede çalıştırır, patlamada kamerayı balyalardan korkuluğa kaydırır, sonra korkuluğun
kayboluşunu ve sonrası gıcırtılarını yönetir. `BarnScareBuilder` korkuluk kopyasını, samanlık kenar noktalarını ve
yeni tetik bölgesini kurar.

**Teknoloji:** Unity 6.5 URP, C#, NUnit EditMode (`Assets/Scripts/Editor/Tests/`), unityMCP.

**Spec:** `docs/superpowers/specs/2026-11-28-ahir-korkuluk-design.md`

## Genel kısıtlar

- Commit yok (kullanıcı kendisi yapar). Statik bayrak/occlusion yok.
- Kontrol kaybı en çok 3.5 sn; `T_Release = 3.2`.
- Tarladaki korkuluklara (`FarmSet/Scarecrows/*`, `Korkuluk_Cebi`) dokunulmaz; kopya `BarnScare` altında.
- Ses alanı boşsa olay sessiz çalışır. Geçici ses: mevcut `Cabinet_Creak` (adım/gıcırtı yerine).
- `IndoorZone_Ahir` dış sesi zaten kısıyor (`outsideMuffle`); spec'in "0. Kapı" sessizleşmesi için kod yok.
- Derlemeden/Build'den önce `EditorApplication.isPlaying` kontrolü.

## İnceleme odağı

1. Oyuncu hiç kıpırdamazsa bekleyiş tıkanmamalı → `StandingStill_StepEvery4s` (Görev 1).
2. Oyuncu bölgeden çıkıp girerse bekleyiş baştan, patlama bir kez → `LeavingZone_Resets`, `FiresOnce` (Görev 1).
3. Bekleyiş bitti ama oyuncu yürümeye devam ediyor: sessizlik yine gelmeli (adım çalmamalı) →
   `Silence_NoStepsAfterBuildup` (Görev 1).
4. Patlama anında oyuncu balyaların ineceği yerde olmamalı: tetik bölgesi girişten 1–8 m (balyalar ≥ 9 m) →
   Görev 3'te bölge sınırı; Görev 4'te gözle.
5. Kontrol döner dönmez oyuncu başka yere bakarsa korkuluk hemen kaybolmalı, bakmaya devam ederse kalmalı →
   `ShouldVanish_*` (Görev 1), Görev 4'te gözle.

---

### Görev 1: Saf hesaplar (`BarnBuildup`, `BarnScareMath` eklemeleri)

**Dosyalar:** Oluştur `Assets/Scripts/Cinematic/BarnBuildup.cs`; değiştir `Assets/Scripts/Cinematic/BarnScareMath.cs`;
test `Assets/Scripts/Editor/Tests/BarnBuildupTests.cs`, `BarnScareMathTests.cs` (eklemeler + `LookWeight_ZeroAfterRelease`
3.3'e).

**Arayüzler (üretir):**
- `BarnScareMath`: `T_Crow = 0.9f` (korkuluk açılır), `T_CrowShift = 1.4f, CrowShiftDuration = 0.5f`, `T_Release = 3.2f`;
  `float CrowWeight(float t)` (1.4'ten önce 0, 1.9'da 1, `T_Release`'ten sonra 0, arası smoothstep);
  `bool ShouldVanish(float angleDeg, float halfAngleDeg, bool blocked, bool playerInBarn)` =
  `!playerInBarn || blocked || angleDeg > halfAngleDeg + 10`;
  `float[] AfterCreakTimes = {8f, 17f, 26f}` ve `bool AfterCreakDue(float sinceRelease, int played)`;
  `Vector3 StepsPoint(Vector3 player, Vector3 edgeA, Vector3 edgeB, Vector3 inward, float lead)` — `player + inward*lead`
  noktasının `edgeA–edgeB` doğru parçasına en yakın noktası (y parçadan).
- `public class BarnBuildup` (MonoBehaviour değil): sabitler `MinBuildup = 8f, Silence = 2f, MinClusters = 2,
  StepMove = 1.5f, StepCooldown = 1.2f, StepIdle = 4f`; `public enum Event { None, Steps, Fire }`;
  `public Event Tick(float dt, bool doorOpen, bool inZone, float moved)`; `public bool Fired { get; }`;
  `public int Clusters { get; }`. Kurallar: kapı kapalı veya `Fired` → None. Bölge dışı → sıfırla, None. İnşa evresinde
  süre ve yürünen yol birikir; (`yol ≥ StepMove` ya da son adımdan beri `≥ StepIdle`) ve soğuma bittiyse → Steps.
  `süre ≥ MinBuildup && Clusters ≥ MinClusters` → sessizlik evresi (adım çalmaz); `Silence` dolunca → Fire (bir kez).

- [ ] **Adım 1: Testler** — `BarnBuildupTests`: `NoDoor_NothingHappens`, `Walking_PlaysStepsWithCooldown`
  (0.1 sn adım, karede 0.3 m: ilk Steps 0.5 sn'de; sonraki ≥ 1.2 sn sonra), `StandingStill_StepEvery4s` (moved 0:
  ilk Steps 4 sn'de), `FiresOnlyAfterMinBuildupAndSilence` (yürürken Fire zamanı ≥ 10 sn ve < 10.3), `Silence_NoStepsAfterBuildup`,
  `LeavingZone_Resets` (Clusters 0'a döner), `FiresOnce`. `BarnScareMathTests`: `CrowWeight_Ramp` (1.3→0, 1.9→1,
  2.5→1, 3.3→0), `ShouldVanish_LookingAway_True_LookingAt_False_LeftBarn_True`, `AfterCreakDue_InOrder`,
  `StepsPoint_ProjectsAndClamps`.
- [ ] **Adım 2: Stub, RED gör.**
- [ ] **Adım 3: Uygula.**
- [ ] **Adım 4: Paket GREEN.**

### Görev 2: `BarnScare` davranışı

**Dosya:** `Assets/Scripts/Cinematic/BarnScare.cs`.
**Tüketir:** Görev 1.
**Yeni alanlar:** `public GameObject scarecrow; public Transform crowFocus; public Vector3 loftEdgeA, loftEdgeB;
public AudioClip[] loftSteps; public AudioClip rustle; public AudioClip[] afterCreaks;`
**Davranış:**
- `Fired` olmadan önce her kare `buildup.Tick(dt, door.IsOpen, inside, yatayYürünen)`; Steps → `loftSteps`'ten rastgele
  (yoksa `creak`) `StepsPoint(player, loftEdgeA, loftEdgeB, inward=transform.forward, 3f)` konumunda,
  `PlayAt(..., 0.8f, SFX, 40f, 3f, false)`; Fire → `Run()`. Eski `CanTrigger` yerine bu.
- `Run()`: kamera hedefi her kare `Lerp(lookTarget, crowFocus, CrowWeight(t))`; `T_Crow`'da `scarecrow.SetActive(true)`;
  sürüm `T_Release` (3.2).
- Sonrası (`Update`, `Fired` ve serbest bırakıldıktan sonra): korkuluk açıksa `ShouldVanish(açı, yatay yarı FOV,
  Linecast engeli (korkuluğun kendisi hariç), inside)` → gizle, `rustle`'ı korkuluk konumunda çal. `AfterCreakDue` →
  oyuncu bölgedeyse `afterCreaks` (yoksa `creak`) samanlıkta, `StepsPoint` konumunda.
- `scarecrow` `Awake`'te gizlenir.

- [ ] **Adım 1:** Uygula (Görev 1 testleri davranışın çekirdeğini tutar; MonoBehaviour akışı Görev 4'te play mode'da).
- [ ] **Adım 2:** Derle, konsol temiz, paket GREEN.

### Görev 3: Builder

**Dosya:** `Assets/Scripts/Editor/BarnScareBuilder.cs`.
- Tetik bölgesi: `areaSize = (24, 4, 7)`, `areaCenter = (0, 0.5, -1.7)` (kök 6.2 m içeride → bölge 1–8 m).
- `loftEdgeA = LoftEdge(-104f)`, `loftEdgeB = LoftEdge(-118f)`.
- Korkuluk: `FarmSet/Scarecrows` altındaki ilk `Scarecrow`'un mesh/malzemesiyle yeni obje `Korkuluk` (MeshFilter +
  MeshRenderer, collider yok, ölçek 1.0), ortadaki balyanın arkasında samanlık zemininde (`edge + WallAxis*2.4`,
  y raycast), yüzü tetik köküne dönük; gizli kurulur. `crowFocus` = korkuluk bounds üst üçte biri.
- `loftSteps`/`afterCreaks` geçici olarak `{Cabinet_Creak}`.
- [ ] **Adım 1:** Uygula, `Tools/Level/Build Barn Scare` çalıştır. Beklenen: konsolda "Barn Scare kuruldu", `Korkuluk`
  gizli, sahne kaydedildi.
- [ ] **Adım 2:** Korkuluğun yönünü/yerini ekran görüntüsüyle kontrol et (tetik bölgesinden bakış), gerekirse yön düzelt.

### Görev 4: Play mode doğrulaması ve notlar

- [ ] Play mode: kapıyı aç, bölgede yürü; Steps zamanlarını, Fire zamanını (≥ 10 sn), korkuluğun görünmesini, kontrolün
  3.2 sn'de dönmesini, başka yere bakınca kaybolmasını kaydet (log/`execute_code`). Ekran görüntüleri sonra silinir.
- [ ] `docs/level-notlari.md` ahır bölümü ve `docs/ses-notlari.md` ahır tablosu "uygulandı" olarak güncellenir
  (alanlar: `loftSteps`, `rustle`, `afterCreaks`, `SlidingDoor.slideSound`); PDF'ler yeniden üretilir.
- [ ] Tüm EditMode paketi GREEN. Commit yok; eklenecek yeni dosyalar listelenir.

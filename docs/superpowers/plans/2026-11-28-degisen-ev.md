# İlerledikçe değişen ev — uygulama planı

> **Ajanlar için:** GEREKLİ ALT BECERİ: superpowers:subagent-driven-development (önerilen) ya da
> superpowers:executing-plans ile görev görev uygula. Adımlar onay kutusu (`- [ ]`) ile izlenir.
> **Not:** Bu planı kimin uygulayacağı henüz belli değil; kullanıcı yalnızca planın yazılmasını istedi.

**Amaç:** Bulunan ipucu sayısına göre üç evrede (2/4/6) evde, oyuncu bakmıyorken önce küçük sonra belirgin
değişiklikler yapan, yerden bağımsız bir sistem.

**Mimari:** Saf hesaplar `HouseShiftMath`'te (evre, zamanlama, görüş testi, seçim). Sahnedeki her değişiklik bir
`HouseShift` bileşeni (tür + evre + hedefler). Sahnede tek bir `HouseShiftDirector` not defterini izler, sıradaki
uygun değişikliği seçer ve uygular; Wayne repliğini değişiklik ilk görüldüğünde `ClueVoice` ile çalar. Var olan
`Door` ve `RockingChairSeat`'e birer küçük dış çağrı eklenir.

**Teknoloji:** Unity 6.5, URP, C#; EditMode testleri NUnit (`Assets/Scripts/Editor/Tests/`, asmdef yok →
Assembly-CSharp-Editor). Doğrulama unityMCP (`run_tests`, `read_console`, `execute_code`).

**Spec:** `docs/superpowers/specs/2026-11-28-degisen-ev-design.md`

## Genel kısıtlar

- Kullanıcı commit'leri kendisi yapar: **hiçbir görevde commit adımı yok, commit atılmaz.**
- Statik bayrak ayarlanmaz, occlusion pişirilmez (level arkadaşının işi).
- Level arkadaşının yönlendirme metinleri, ipucu yerleri ve obje adları (`RockingChair`, kapılar, `LampFlicker`'lı
  lambalar) değişmez. Değişim noktalarını sahneye **level arkadaşı** koyar; bu plan sahneye kalıcı obje eklemez
  (yönetici hariç, Görev 5).
- Değişiklik yolu asla kapatmaz: `Door.locked` hiçbir türde değişmez; ipucu (`ClueItem`), anahtar/eşya
  (`PickupItem`) taşıyan objeler `HouseShift` hedefi olamaz.
- Ev lambaları giriş sinematiğinde `HouseLights` köküyle kapanır; "lamba yanar" değişikliği o kökün dışındaki ayrı bir
  lamba kopyasının `Swap` ile açılmasıdır (alevi `LampFlamesFollowHouseLights.flames`'te olmamalı).
- Kovalama, hasar, kamera çekme, kontrol alma yok.
- Ses atanmamışsa olay sessiz ama yine çalışır.
- Varsayılanlar: evre eşikleri `{2, 4, 6}`, iki değişiklik arası `minGap = 30` sn, görsel değişiklikte oyuncuya en az
  `minDistance = 4` m, ses türü için en çok `maxSoundDistance = 20` m, repliğin tetiklendiği görme mesafesi
  `sightDistance = 8` m.
- Yorumlar Türkçe, mevcut dosyaların stilinde (dosya başında bir yorum satırı).
- Play mode'a girmeden ya da derlemeden önce `EditorApplication.isPlaying` kontrol edilir.

## İnceleme odağı

1. **Oyuncu ipucu okurken ya da Wayne konuşurken** değişiklik tetiklenmemeli (ses ve replik üst üste biner) —
   `CanFire` `busy` testi Görev 1'de, `Step_Busy_FiresNothing` Görev 4'te.
2. **Kapalı kapıya "kapat" / açık kapıya "arala"** düşen nokta sırayı tıkamamalı: atlanır, beklemede kalır, koşulu
   sonra sağlanırsa çalışır — Görev 4, `Step_DoorShiftOnClosedDoor_SkippedAndStaysPending`.
3. **Oyuncu çok yakınken** (arkasında olsa bile) görsel değişiklik olmamalı — Görev 1, `IsUnseen_TooClose_False`.
4. **Kapının kendi collider'ı** görüş ışınını "engel" saymamalı, yoksa kapı hep görünmez sayılır — Görev 3,
   `IsBlocker_OwnDoorChild_False_OtherWall_True`.
5. **Oyuncu sandalyede otururken / yaklaşınca** hayalet sallanma oturma akışını bozmamalı ve durmalı — Görev 1,
   `ChairRockTarget_SeatedOrGhostUntilPlayerNear`; Görev 6 Adım 2'de gözle.

---

### Görev 1: `HouseShiftMath` (saf hesaplar)

**Dosyalar:**
- Oluştur: `Assets/Scripts/Gameplay/HouseShiftMath.cs`
- Test: `Assets/Scripts/Editor/Tests/HouseShiftMathTests.cs`

**Arayüzler:**
- Üretir (`public static class HouseShiftMath`, hepsi `public static`):
  - `int StageFor(int clueCount, int[] thresholds)` — geçilen eşik sayısı (0–3). `thresholds` null/boşsa 0.
  - `bool CanFire(float now, float lastFire, float minGap, bool busy)` — `!busy && now - lastFire >= minGap`.
  - `bool IsUnseen(Vector3 camPos, Vector3 camFwd, float halfAngleDeg, Vector3 target, float minDistance, bool lineBlocked)`
    — mesafe `< minDistance` ise **false**; değilse `lineBlocked || açı > halfAngleDeg + 10`.
  - `bool IsSeen(Vector3 camPos, Vector3 camFwd, float halfAngleDeg, Vector3 target, float maxDistance, bool lineBlocked)`
    — `!lineBlocked && mesafe <= maxDistance && açı <= halfAngleDeg - 5`.
  - `float HorizontalHalfAngle(float verticalFovDeg, float aspect)` — `atan(tan(v/2)·aspect)` derece. Görüş testinde
    yarı açı olarak yatay yarı açı kullanılır (geniş ekranda dikeyden büyük).
  - `int PickIndex(int[] stages, bool[] ready, int currentStage)` — `stages[i] <= currentStage && ready[i]` olanlar
    içinde evresi en küçük olanın indeksi (eşitlikte küçük indeks); yoksa -1.
  - `float ChairRockTarget(bool seated, float ghostLeft, float playerDistance, float stopDistance)` — oturuyorsa 1;
    `ghostLeft > 0 && playerDistance > stopDistance` ise 1; değilse 0.

- [ ] **Adım 1: Başarısız testleri yaz**

```csharp
public class HouseShiftMathTests
{
    static readonly int[] T = { 2, 4, 6 };

    [Test] public void StageFor_CountsThresholds()
    {
        Assert.AreEqual(0, HouseShiftMath.StageFor(1, T));
        Assert.AreEqual(1, HouseShiftMath.StageFor(2, T));
        Assert.AreEqual(2, HouseShiftMath.StageFor(5, T));
        Assert.AreEqual(3, HouseShiftMath.StageFor(7, T));
        Assert.AreEqual(0, HouseShiftMath.StageFor(7, null));
    }

    [Test] public void CanFire_RespectsGap()
    {
        Assert.IsFalse(HouseShiftMath.CanFire(40f, 15f, 30f, false));
        Assert.IsTrue(HouseShiftMath.CanFire(46f, 15f, 30f, false));
        Assert.IsTrue(HouseShiftMath.CanFire(0f, float.NegativeInfinity, 30f, false));
    }

    [Test] public void CanFire_FalseWhileBusy() =>
        Assert.IsFalse(HouseShiftMath.CanFire(100f, 0f, 30f, true));

    [Test] public void IsUnseen_BehindCamera_True() =>
        Assert.IsTrue(HouseShiftMath.IsUnseen(Vector3.zero, Vector3.forward, 45f, new Vector3(0, 0, -6), 4f, false));

    [Test] public void IsUnseen_InViewUnblocked_False() =>
        Assert.IsFalse(HouseShiftMath.IsUnseen(Vector3.zero, Vector3.forward, 45f, new Vector3(1, 0, 6), 4f, false));

    [Test] public void IsUnseen_InViewButBlocked_True() =>
        Assert.IsTrue(HouseShiftMath.IsUnseen(Vector3.zero, Vector3.forward, 45f, new Vector3(1, 0, 6), 4f, true));

    [Test] public void IsUnseen_TooClose_False() =>
        Assert.IsFalse(HouseShiftMath.IsUnseen(Vector3.zero, Vector3.forward, 45f, new Vector3(0, 0, -2), 4f, true));

    [Test] public void IsSeen_InViewNearUnblocked_TrueOtherwiseFalse()
    {
        Assert.IsTrue(HouseShiftMath.IsSeen(Vector3.zero, Vector3.forward, 45f, new Vector3(0, 0, 5), 8f, false));
        Assert.IsFalse(HouseShiftMath.IsSeen(Vector3.zero, Vector3.forward, 45f, new Vector3(0, 0, 5), 8f, true));
        Assert.IsFalse(HouseShiftMath.IsSeen(Vector3.zero, Vector3.forward, 45f, new Vector3(0, 0, 12), 8f, false));
        Assert.IsFalse(HouseShiftMath.IsSeen(Vector3.zero, Vector3.forward, 45f, new Vector3(6, 0, 1), 8f, false));
    }

    [Test] public void HorizontalHalfAngle_WideScreen() =>
        Assert.AreEqual(39.7f, HouseShiftMath.HorizontalHalfAngle(50f, 16f / 9f), 0.2f);

    [Test] public void PickIndex_LowestReadyStageWithinCurrent()
    {
        int[] st = { 2, 1, 1, 3 };
        Assert.AreEqual(2, HouseShiftMath.PickIndex(st, new[] { true, false, true, true }, 2));
        Assert.AreEqual(0, HouseShiftMath.PickIndex(st, new[] { true, false, false, true }, 2));
        Assert.AreEqual(-1, HouseShiftMath.PickIndex(st, new[] { false, false, false, true }, 2));
    }

    [Test] public void ChairRockTarget_SeatedOrGhostUntilPlayerNear()
    {
        Assert.AreEqual(1f, HouseShiftMath.ChairRockTarget(true, 0f, 0.5f, 2.5f));
        Assert.AreEqual(1f, HouseShiftMath.ChairRockTarget(false, 3f, 6f, 2.5f));
        Assert.AreEqual(0f, HouseShiftMath.ChairRockTarget(false, 3f, 2f, 2.5f));
        Assert.AreEqual(0f, HouseShiftMath.ChairRockTarget(false, 0f, 6f, 2.5f));
    }
}
```

- [ ] **Adım 2: Derleme için stub yaz** (her metot `default` döner), testleri çalıştır.
  Çalıştır: unityMCP `run_tests` mode=EditMode, filtre `HouseShiftMathTests`.
  Beklenen: testlerin çoğu FAIL (yanlış değer yüzünden, derleme hatası değil).
- [ ] **Adım 3: `HouseShiftMath`'i Arayüzler'deki tanımlara göre uygula.** Açı `Vector3.Angle(camFwd, target - camPos)`.
- [ ] **Adım 4: Testleri çalıştır.** Beklenen: `HouseShiftMathTests` tamamı PASS, `read_console`'da hata yok.

---

### Görev 2: Var olan bileşenlere dış çağrılar (`Door.OpenTo`, `RockingChairSeat.RockUnattended`)

**Dosyalar:**
- Değiştir: `Assets/Scripts/Interaction/Door.cs` (`Close` metodunun yanına)
- Değiştir: `Assets/Scripts/Interaction/RockingChairSeat.cs` (`Update` içindeki `rockAmount` satırı ve gıcırtı koşulu;
  `Sit` başı)
- Test: `Assets/Scripts/Editor/Tests/HouseShiftHooksTests.cs`

**Arayüzler:**
- Tüketir: `HouseShiftMath.ChairRockTarget` (Görev 1).
- Üretir:
  - `public void Door.OpenTo(float angle, float time)` — kapalıysa `targetAngle = angle`, yumuşaklık `time`,
    `openSound` çalar; `locked`'a dokunmaz. Açıksa hiçbir şey yapmaz.
  - `public void RockingChairSeat.RockUnattended(float seconds)` — oturan yoksa hayalet sallanma süresini başlatır.
  - `public bool RockingChairSeat.IsRockingUnattended { get; }` — kalan süre > 0.
  - `public float stopDistance = 2.5f` (RockingChairSeat, Inspector).

Davranış: `Update`'te `rockAmount`'ın hedefi `HouseShiftMath.ChairRockTarget(seated, ghostLeft, oyuncuMesafesi,
stopDistance)` olur; `ghostLeft` her karede azalır, oyuncu `stopDistance`'a girince 0'a çekilir, `Sit` başlarken 0
olur. Gıcırtı koşulu `seated` yerine `seated || ghostLeft > 0`. Oyuncu `PlayerInventory.Instance.transform`
(yoksa mesafe sonsuz). Oturma/kalkma akışı değişmez.

- [ ] **Adım 1: Başarısız testleri yaz**

```csharp
public class HouseShiftHooksTests
{
    [Test] public void Door_OpenTo_OpensClosedDoor_KeepsLock()
    {
        var d = new GameObject("D").AddComponent<Door>();
        d.OpenTo(25f, 2f);
        Assert.IsTrue(d.IsOpen);
        Assert.IsFalse(d.locked);
        Object.DestroyImmediate(d.gameObject);
    }

    [Test] public void Door_OpenTo_OnOpenDoor_DoesNothing_CloseStillWorks()
    {
        var d = new GameObject("D").AddComponent<Door>();
        d.OpenTo(25f, 2f);
        d.OpenTo(-90f, 2f);
        d.Close(1f);
        Assert.IsFalse(d.IsOpen);
        Object.DestroyImmediate(d.gameObject);
    }

    [Test] public void Chair_RockUnattended_SetsFlag()
    {
        var c = new GameObject("C").AddComponent<RockingChairSeat>();
        Assert.IsFalse(c.IsRockingUnattended);
        c.RockUnattended(6f);
        Assert.IsTrue(c.IsRockingUnattended);
        Object.DestroyImmediate(c.gameObject);
    }
}
```

- [ ] **Adım 2: Stub ekle** (`OpenTo` ve `RockUnattended` boş, `IsRockingUnattended => false`), testleri çalıştır.
  Beklenen: üç test FAIL.
- [ ] **Adım 3: Uygula** (yukarıdaki davranış).
- [ ] **Adım 4: Tüm EditMode paketini çalıştır.** Beklenen: hepsi PASS (bugünkü 70 + yeniler), konsolda hata yok.

---

### Görev 3: `HouseShift` (değişim noktası)

**Dosyalar:**
- Oluştur: `Assets/Scripts/Gameplay/HouseShift.cs`
- Test: `Assets/Scripts/Editor/Tests/HouseShiftTests.cs`

**Arayüzler:**
- Tüketir: `Door.OpenTo`, `Door.Close`, `Door.IsOpen`, `RockingChairSeat.RockUnattended`, `RockingChairSeat.IsSeated`
  (Görev 2); `GameAudio.PlayAt(clip, pos, volume, AudioChannel.SFX, maxDistance, minDistance, occlude)`.
- Üretir:
  - `public enum HouseShiftKind { DoorClose, DoorAjar, Swap, ChairRock, Sound }`
  - `public class HouseShift : MonoBehaviour` alanları:
    `[Range(1,3)] public int stage = 1; public HouseShiftKind kind; public Door door;
    [Range(10f,60f)] public float ajarAngle = 22f; public GameObject[] before; public GameObject[] after;
    public RockingChairSeat chair; public float rockSeconds = 8f; public AudioClip applySound;
    [Range(0f,1f)] public float soundVolume = 1f; public AudioClip wayneLine; [Range(0f,1f)] public float wayneVolume = 1f;`
  - `public bool Applied { get; private set; }`
  - `public bool CanApply()` — `Applied` ise false. DoorClose: `door && door.IsOpen`. DoorAjar: `door && !door.IsOpen`.
    Swap: `before`/`after`'da en az bir null olmayan obje. ChairRock: `chair && !chair.IsSeated`.
    Sound: `applySound != null`.
  - `public void Apply()` — `CanApply()` false ise hiçbir şey yapmaz. DoorClose: `door.Close(2.5f)`. DoorAjar:
    `door.OpenTo(ajarAngle, 3f)`. Swap: `before` kapanır, `after` açılır (null'lar atlanır). ChairRock:
    `chair.RockUnattended(rockSeconds)`. Sonra `applySound` varsa noktanın konumunda
    `GameAudio.PlayAt(applySound, transform.position, soundVolume, AudioChannel.SFX, 30f, 2f, true)`. `Applied = true`.
  - `public Vector3 FocusPoint { get; }` — Door türleri: `door.transform.position + Vector3.up*1.2f`; Swap: ilk aktif
    `after`'ın renderer bounds merkezi (yoksa `transform.position`); ChairRock: `chair.transform.position +
    Vector3.up*0.8f`; Sound: `transform.position`.
  - `public bool IsVisual => kind != HouseShiftKind.Sound;`
  - `public bool IsBlocker(Transform hit)` — `hit` bu objenin, `door`'un, `chair`'in ya da `before`/`after`
    objelerinden birinin altındaysa (`IsChildOf`) **false**, değilse true.
  - `public void Validate()` — `before`/`after`'dan `ClueItem` ya da `PickupItem` içeren objeleri çıkarır ve her biri
    için `Debug.LogWarning("HouseShift: ...")` yazar. `OnValidate()` bunu çağırır.
  - `OnDrawGizmos`: evreye göre renk (1 sarı, 2 turuncu, 3 kırmızı) küre + `FocusPoint`'e çizgi.

- [ ] **Adım 1: Başarısız testleri yaz** (isimler ve iddialar):
  - `DoorClose_OnlyWhenOpen_ClosesWithoutLocking` — kapalı kapıda `CanApply()==false`; `door.OpenTo(60,1)` sonrası
    true; `Apply()` → `door.IsOpen==false`, `door.locked==false`, `Applied==true`.
  - `DoorAjar_ClosedDoor_Opens` — `Apply()` → `door.IsOpen==true`, `door.locked==false`.
  - `Swap_HidesBeforeShowsAfter` — `before.activeSelf==false`, `after.activeSelf==true`.
  - `Apply_Twice_SecondIsNoop` — ilk `Apply` sonrası `after`'ı elle kapat, ikinci `Apply` → `after.activeSelf==false`.
  - `Swap_NullEntries_DoNotThrow` — `before = { null }`, `after = { go }` → `Assert.DoesNotThrow(s.Apply)`.
  - `Sound_WithoutClip_CannotApply` — `CanApply()==false`.
  - `IsBlocker_OwnDoorChild_False_OtherWall_True` — kapının çocuğu için false, alakasız obje için true.
  - `Validate_RemovesClueItemFromAfter` — `after = { ClueItem'lı obje }`; `LogAssert.Expect(LogType.Warning,
    new Regex("HouseShift"))`; `Validate()` → `after.Length == 0`.
- [ ] **Adım 2: Stub ile çalıştır.** Beklenen: FAIL.
- [ ] **Adım 3: Uygula.**
- [ ] **Adım 4: `HouseShiftTests` + tüm paket.** Beklenen: PASS, konsol temiz.

---

### Görev 4: `HouseShiftDirector` (yönetici) ve Wayne repliği

**Dosyalar:**
- Oluştur: `Assets/Scripts/Gameplay/HouseShiftDirector.cs`
- Test: `Assets/Scripts/Editor/Tests/HouseShiftDirectorTests.cs`

**Arayüzler:**
- Tüketir: Görev 1'in tümü; `HouseShift` (Görev 3); `Notebook.Instance.Entries.Count`; `ReadableView.IsOpen`;
  `ClueVoice.Play(clip, volume)`, `ClueVoice.Current`.
- Üretir:
  - `public class HouseShiftDirector : MonoBehaviour` alanları: `public int[] thresholds = {2,4,6};
    public float minGap = 30f, minDistance = 4f, maxSoundDistance = 20f, sightDistance = 8f;
    public LayerMask sightMask = ~0;` ve özel `float lastFire = float.NegativeInfinity`.
  - `public HouseShift Step(float now, int clueCount, HouseShift[] shifts, Func<HouseShift,bool> ready, bool busy)` —
    `CanFire` false ise null. Aday: `!s.Applied && s.CanApply() && ready(s)`; `PickIndex(stages, adaylar,
    StageFor(clueCount, thresholds))` ile seçilir; seçilen `Apply()` edilir, `lastFire = now`, döner. Aday yoksa null,
    `lastFire` değişmez.
  - `public void CheckSightings(HouseShift[] shifts, Func<HouseShift,bool> seen)` — `Applied && IsVisual &&
    wayneLine != null` olan ve repliği henüz çalmamış noktalar için `seen(s)` true ise `ClueVoice.Play(wayneLine,
    wayneVolume)` ve işaretle. Çağrı başına en fazla bir replik; `ClueVoice.Current` çalarken başlatmaz.
  - `Update` (Play mode): her 0.25 sn'de bir. `Start`'ta noktaları bir kez toplar
    (`FindObjectsByType<HouseShift>(FindObjectsSortMode.None)`). `busy = ReadableView.IsOpen ||
    (ClueVoice.Current && ClueVoice.Current.isPlaying)`; `clueCount = Notebook.Instance != null ?
    Notebook.Instance.Entries.Count : 0`. Oyundaki `ready(s)`: görselse `IsUnseen(cam.pos, cam.fwd,
    HorizontalHalfAngle(cam.fieldOfView, cam.aspect), s.FocusPoint, minDistance, blocked)`; sesse oyuncu mesafesi
    `<= maxSoundDistance`. `seen(s)`: `IsSeen(..., sightDistance, blocked)`. `blocked` = `Physics.Linecast(cam.pos,
    s.FocusPoint, out hit, sightMask, QueryTriggerInteraction.Ignore) && s.IsBlocker(hit.transform)`. Kamera
    `Camera.main`; yoksa o adım atlanır.

- [ ] **Adım 1: Başarısız testleri yaz** (gerçek `HouseShift` objeleri, çoğunlukla `Swap` türünde ve `after`'lı;
  `ready`/`seen` lambda; her test sonunda objeler `DestroyImmediate`, TearDown'da `ClueVoice.Stop()`):
  - `Step_BelowFirstThreshold_FiresNothing` — clueCount 1 → null, hiçbiri `Applied` değil.
  - `Step_FiresLowestStageFirst` — evre 2 ve evre 1 noktası, clueCount 4 → dönen evre 1 noktası.
  - `Step_WithinGap_FiresNothing` — `Step(0,…)` birini ateşler, `Step(10,…)` null, `Step(31,…)` diğerini ateşler.
  - `Step_Busy_FiresNothing` — busy true → null.
  - `Step_NotReadyShift_SkippedOtherFires` — `ready` ilk nokta için false → ikincisi döner, ilki `Applied==false`.
  - `Step_DoorShiftOnClosedDoor_SkippedAndStaysPending` — evre 1 DoorClose (kapalı kapı) + evre 1 Swap: `Step(0,…)`
    Swap'ı döner; `door.OpenTo(60,1)`; `Step(40,…)` DoorClose noktasını döner ve kapı kapanır.
  - `CheckSightings_PlaysWayneLineOnceWhenSeen` — `AudioClip.Create("w", 4410, 1, 44100, false)` ile replikli,
    uygulanmış nokta: `seen` false → `ClueVoice.Current == null`; true → `ClueVoice.Current.clip.name == "w"`;
    `ClueVoice.Stop()` sonrası tekrar `CheckSightings(seen: true)` → `ClueVoice.Current == null`.
- [ ] **Adım 2: Stub ile çalıştır.** Beklenen: FAIL.
- [ ] **Adım 3: Uygula.**
- [ ] **Adım 4: `HouseShiftDirectorTests` + tüm paket.** Beklenen: PASS, konsol temiz.

---

### Görev 5: Kurulum aracı, Wayne replikleri, Wayne'li fotoğraf dokusu

**Dosyalar:**
- Oluştur: `Assets/Scripts/Editor/HouseShiftSetup.cs` — menü `Tools/Level/Add House Shift Director`: sahnede
  `HouseShiftDirector` yoksa kökte `"HouseShiftDirector"` objesi oluşturur, varsa onu seçer; sahneyi kirli işaretler.
  Statik bayrak ayarlamaz.
- Oluştur: `Assets/Sfx/HouseShift/Shift_Wayne_DoorClosed.wav`, `Assets/Sfx/HouseShift/Shift_Wayne_CellarCalls.wav`
- Oluştur: `Assets/Textures/Clues/FamilyPhoto_Wayne.png` — `Clue_FamilyPhoto` objesindeki `ClueItem.entry.image`
  dokusunun kopyası, kazınmış yüzün yerinde Wayne'in yüzü.

- [ ] **Adım 1: Replik metinlerini kullanıcıya onaylat.** Önerilen (İngilizce iç ses, ipucu seslendirmeleri gibi):
  - Evre 2, kapanmış kapı: "I left this door open. ...Didn't I?"
  - Evre 3, kilere giden yanık lambalar: "It wants me down there."
  Kullanıcı değiştirirse onun metni kullanılır.
- [ ] **Adım 2: Sesleri üret.** ElevenLabs, ses `wcATjh8zBDfepqUbl99V`, model `eleven_v4`, tek üretim. İndirmeden önce
  kullanıcıdan izin al. İpucu seslerindeki gibi kes ve normalize et: -19 LUFS, -1.5 dBTP, 44.1 kHz mono, başta 0.06 sn
  sonda 0.30 sn pay, 10 ms giriş / 150 ms çıkış fade. Import: DecompressOnLoad, Vorbis kalite 1, preload açık.
  Beklenen: `ebur128` ölçümü I ≈ -19 LUFS, Peak ≤ -1.5 dBFS.
- [ ] **Adım 3: Dokuyu hazırla.** Import ayarları kaynak dokuyla aynı. Kullanıcıya göster, onay al.
- [ ] **Adım 4: Menü aracını yaz ve çalıştır** (`execute_menu_item`). Beklenen: sahnede tek `HouseShiftDirector`;
  ikinci çalıştırmada ikinci obje oluşmaz. Sahneyi kaydet.

---

### Görev 6: Play mode doğrulaması ve notlar

**Dosyalar:**
- Değiştir: `docs/level-notlari.md` ("İlerledikçe değişen ev" maddesi), `docs/ses-notlari.md` (aynı başlık)
- Yeniden üret: `docs/level-notlari.pdf`, `docs/ses-notlari.pdf`

- [ ] **Adım 1: Geçici test kurulumu (kaydedilmez).** Play mode'da `execute_code` ile: evin içinde açık bir kapıya
  evre 1 DoorClose, geçici iki küple evre 1 Swap, `RockingChair`'e evre 2 ChairRock noktası ekle; yöneticide
  `minGap = 2`; not defterine 4 sahte giriş ekle (`Notebook.Instance.Add`).
- [ ] **Adım 2: Gözle doğrula.** Kamera noktaya bakarken hiçbir şey değişmemeli; arkasını dönünce değişmeli
  (`Applied == true`). Sandalye boşken sallanmalı, oyuncu 2.5 m'ye yaklaşınca durmalı. Kapı kilitlenmemeli
  (`locked == false`, E ile açılabilmeli). Ekran görüntüleri alınırsa işin sonunda silinir.
- [ ] **Adım 3: Play mode'dan çık.** Beklenen: geçici objeler yok, sahne kirli değil.
- [ ] **Adım 4: Notları güncelle.** Level notuna: bileşenin adı (`HouseShift`), alanları, her tür için ne koyulacağı,
  Gizmo renkleri, `Tools/Level/Add House Shift Director`, Wayne'li fotoğrafın yolu; "kodu henüz yazılmadı"
  ifadelerini kaldır. Ses notuna: seslerin bağlanacağı alanlar (`HouseShift.applySound`, `RockingChairSeat.creaks`).
- [ ] **Adım 5: PDF'leri üret** (scratchpad'deki `mdpdf.py` ile; alt bilgi "ProjectM · Level notları · <tarih>" ve
  "ProjectM · Ses notları · <tarih>"). Beklenen: iki PDF yeni tarihli; yeni tablolar HTML'de `<td>` olarak görünür.
- [ ] **Adım 6: Tüm EditMode paketini son kez çalıştır.** Beklenen: hepsi PASS. Commit atma; kullanıcıya eklenecek
  yeni dosyaların listesini ver.

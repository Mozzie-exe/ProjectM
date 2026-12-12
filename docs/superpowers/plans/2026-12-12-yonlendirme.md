# Yönlendirme (fener izi ve kapı ipuçları) Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Oyuncuyu ahırdan kulübeye sırayla yanıp sönen gaz lambaları götürsün; kilitli kapılar, korkuluk ve harita nereye bakılacağını söylesin.

**Architecture:** Kurallar sahneden bağımsız `TrailMath`'te; `LanternTrail` onları lambalara uygular. Lamba kurulumu `ScarecrowWatchBuilder`'dan ortak `GasLampBuilder`'a taşınır. `KeyLock`'ta ipucu ayrı alan olur; sahne yazılarını da kurulum menüsü yazar.

**Tech Stack:** Unity 6.5 URP, C#, NUnit EditMode testleri, unityMCP.

**Spec:** [2026-12-12-yonlendirme-design.md](../specs/2026-12-12-yonlendirme-design.md)

## Global Constraints

- Commit'i kullanıcı atar; plan commit, dal ya da alt ajan adımı içermez.
- Kurmadan ve derlemeden önce `isPlaying` bakılır. `AssetDatabase.SaveAssets` kullanılmaz. `Pixelated.renderTexture`'a dokunulmaz.
- `KorkulukIzliyor` objesi yeniden kurulmaz; ahır lambası bugünkü gibi kalır.
- Yaklaşma 12 m, karanlık 1 sn, 7 lamba (ölçümden sonra 5–6'dan çıkarıldı), aralık en fazla 70 m. Aynı anda en çok bir lamba yanar.
- Lambalarda gölge, direklerde collider yok. Yeni ses, figür yok.
- Seslendirilmiş `comment` metinleri değişmez. Her yeni cümlenin İngilizcesi `strings.txt`'de olur.

## Review Focus

- Oyuncu koşarken (10,5 m/s) ya da bir lambanın uzağından geçerken iz takılmaz (Task 1 testi).
- Oyuncu kulübeyi geçip geri dönerse sönen lamba yanmaz, son lamba yanık kalır (Task 1 testi).
- Anahtarı almadan kulübeye giden oyuncu hiç lamba görmez (Task 1 testi).
- Oyuncu anahtarla birlikte ahırda oyalanırsa iz boşa başlamaz (Task 1 testi).
- Dil değişince birleşik kapı mesajı iki dilde de düzgün okunur (Task 2 testi).

---

### Task 1: İz kuralları

**Files:** Create `Assets/Scripts/Gameplay/TrailMath.cs`, `Assets/Scripts/Gameplay/LanternTrail.cs` · Test `Assets/Scripts/Editor/Tests/TrailMathTests.cs`

**Interfaces (Produces):**
- `TrailMath.NearDistance = 12f`, `DarkTime = 1f`, `MaxGap = 70f`, `PassMargin = 3f`
- `bool TrailMath.Starts(bool hasKey, bool insideBarn, bool shedOpen)`
- `int TrailMath.Next(Vector3[] lamps, Vector3 player, int lit)`: yanması gereken lambanın sırası; `lit`'ten küçük olmaz, `lamps.Length - 1`'i geçmez
- `LanternTrail : MonoBehaviour`: `Lamp[] lamps` (`Lamp { Light light; Renderer flame; HeadlightGlare glare; }`), `Bounds barn`, `Door shedDoor`, `string requiredKey = ItemIds.KeyShed`, `int Lit` (-1: hiçbiri)

Bir lamba şu durumda geçilmiş sayılır: yatay uzaklık ≤ 12 m, ya da oyuncu son lambaya bu lambadan en az 3 m daha yakın.

- [ ] **Step 1: Testleri yaz.** Lambalar x = 60, 120, 180, 240, 300 (z = 0):

```csharp
Assert.IsFalse(TrailMath.Starts(false, false, false));          // anahtar yok
Assert.IsFalse(TrailMath.Starts(true, true, false));            // hâlâ ahırda
Assert.IsFalse(TrailMath.Starts(true, false, true));            // kulübe zaten açık
Assert.IsTrue(TrailMath.Starts(true, false, false));
Assert.AreEqual(0, TrailMath.Next(L, new Vector3(40, 0, 0), 0)); // 20 m: henüz değil
Assert.AreEqual(1, TrailMath.Next(L, new Vector3(49, 0, 0), 0)); // 11 m
Assert.AreEqual(1, TrailMath.Next(L, new Vector3(70, 5, 40), 0)); // uzağından geçti (yükseklik sayılmaz)
Assert.AreEqual(3, TrailMath.Next(L, new Vector3(200, 0, 0), 0)); // iki lamba atladı
Assert.AreEqual(3, TrailMath.Next(L, new Vector3(0, 0, 0), 3));   // geri döndü: geridekiler yanmaz
Assert.AreEqual(4, TrailMath.Next(L, new Vector3(300, 0, 0), 4)); // son lamba kalır
```

- [ ] **Step 2: Taslak gövdelerle çalıştır.** `run_tests EditMode group TrailMathTests` → Beklenen: FAIL.
- [ ] **Step 3: `TrailMath`'i yaz**, testleri çalıştır → Beklenen: PASS.
- [ ] **Step 4: `LanternTrail`'i yaz.** Başta bütün lambalar kapalı. `Next` artınca yanan lamba `WatchMath.LampGain` ile söner (0,9 sn), `DarkTime` sonra yenisi yanar. Yanarken ahır lambasındaki Perlin titremesi. `shedDoor.IsOpen` olunca yanan lamba aynı titremeyle söner ve bileşen kapanır. Oyuncu konumu `PlayerView`'dan. Beklenen: konsolda hata yok.

### Task 2: Kapı ipuçları

**Files:** Modify `Assets/Scripts/Gameplay/KeyLock.cs`, `Assets/Resources/Localization/strings.txt` · Test `Assets/Scripts/Editor/Tests/KeyLockTests.cs`

**Interfaces (Produces):** `KeyLock` yeni alanları `string hint`, `string hintClue`, `string clueHint`; `string LockedLine(bool hasAnyKey, bool hasClue)` çevrilmiş tek satır döner. İlk kısım: anahtar varsa `wrongKeyMessage`, yoksa `noKeyMessage` (boşsa kapının `lockedText`'i). İkinci kısım: `hasClue` ve `clueHint` doluysa `clueHint`, yoksa `hint`. Boş kısım boşluk bırakmaz.

- [ ] **Step 1: Testleri yaz** (`Loc.UseTable` ile küçük tablo; bitince eski hâline döner):

```csharp
Assert.AreEqual("Kilitli. Anahtarı yatak odasında olabilir.", Lock(hint).LockedLine(false, false));
Assert.AreEqual("Bu anahtar uymuyor. Anahtarı yatak odasında olabilir.", Lock(hint).LockedLine(true, false));
Assert.AreEqual("Bu anahtar uymuyor.", Lock("").LockedLine(true, false));
StringAssert.EndsWith("Anahtar onda olabilir mi?", hatch.LockedLine(true, true));
StringAssert.EndsWith("Anahtarı bulmam lazım.", hatch.LockedLine(true, false));
// İngilizce: "This key doesn't fit. The key might be in the bedroom."
```

- [ ] **Step 2: Çalıştır** → Beklenen: FAIL. **Step 3: `KeyLock`'u yaz**, `TryUnlock` `LockedLine`'ı göstersin → Beklenen: PASS.
- [ ] **Step 4: `strings.txt`'ye ekle:**

| Türkçe | İngilizce |
|---|---|
| Anahtarı yatak odasında olabilir. | The key might be in the bedroom. |
| Anahtarı evin içinde bir yerde olmalı. | The key must be somewhere in the house. |
| Anahtarı başka bir yerde olmalı. | The key must be somewhere else. |
| Anahtarı bulmam lazım. | I need to find the key. |
| Anahtarı olmalı. | There must be a key somewhere. |
| "Korkuluk onu hep izliyor..." Anahtar onda olabilir mi? | "The scarecrow is always watching him..." Could it have the key? |
| Eski bir korkuluk. Saman ve küf kokuyor... Gözleri sanki beni takip ediyor. Ceketinin cebi kabarık. | An old scarecrow. It smells of straw and mould... Its eyes seem to follow me. There's something in its jacket pocket. |
| Tarladaki kuyudan doğuya doğru adımlar ve kırmızı bir çarpı. | Steps east from the well in the field, and a red cross. |

### Task 3: Lambaları ve yazıları sahneye kur

**Files:** Create `Assets/Scripts/Editor/GasLampBuilder.cs`, `Assets/Scripts/Editor/LanternTrailBuilder.cs` · Modify `Assets/Scripts/Editor/ScarecrowWatchBuilder.cs` (lamba kurulumu taşınır), `Assets/Scenes/SampleScene.unity` · Test `Assets/Scripts/Editor/Tests/LanternTrailSceneTests.cs`

**Interfaces:**
- Produces: `GasLampBuilder.Build(Transform parent, string name, Vector3 ground)` → `LanternTrail.Lamp`; `LanternTrailBuilder.Build()`, menü `Tools > Level > Build Lantern Trail`, kök obje `FenerIzi`
- Consumes: Task 1 `LanternTrail`, `TrailMath`; Task 2 `KeyLock` alanları

- [ ] **Step 1: Sahne testlerini yaz.** 5–7 lamba; ardışık yatay aralık ≤ 70 m; son lambaya uzaklık her adımda azalır; ilk lamba ahır kapısına ≤ 70 m, son lamba `Kapi_Kulube`'ye ≤ 6 m; gölge ve collider yok; `shedDoor` bağlı. Ardışık lambalar arasında 0,5 m yarıçaplı kapsül (arazi hariç) engele çarpmaz. Altı `KeyLock`'un `hint`'i dolu ve `noKeyMessage` "Kilitli." ile başlar; `Kapak_Bodrum.hintClue == clue_photo`; cebin ve haritanın yeni metni yerinde. → Beklenen: FAIL.
- [ ] **Step 2: `GasLampBuilder`'ı ayır.** `ScarecrowWatchBuilder` onu kullanır; sahne yeniden kurulmaz. `ScarecrowWatchSceneTests` → Beklenen: 6/6 PASS.
- [ ] **Step 3: Yerleri ölç.** Düz çizginin 30–50 m güneyinden geçen kavis üzerinde adaylar. Her adaydan sonrakine parlak işaret konup kare alınır; bir önceki lambanın çevresindeki 12 m'lik noktaların yarısından fazlasında görünen dizi seçilir. Kazanan konumlar builder'a sabit yazılır. Bu ölçüt hiçbir dizide tutmazsa kullanıcıya sorulur.
- [ ] **Step 4: Builder'ı yaz, kur, sahneyi kaydet.** Aynı menü kapı, cep ve harita yazılarını da yazar. Sahne testleri → Beklenen: PASS. `git diff` ile sahnede beklenmeyen kayıp olmadığına bakılır.
- [ ] **Step 5: Bütün EditMode testleri** (`LocCoverageTests` dahil) → Beklenen: hepsi PASS.

### Task 4: Oyunda kontrol ve notlar

**Files:** Modify `docs/level-notlari.md`, `docs/itch-yol-haritasi.md`, spec

- [ ] **Step 1: Play'de izi dene.** Anahtarsız ahırdan çıkış: lamba yok. Anahtarla yürüme (6 m/s) ve koşma (10,5 m/s): lambalar sırayla, aynı anda en çok biri. Yoldan 30 m saparak: iz takılmaz. Kulübe kapısı açılınca hepsi söner. Ahır olayı ve ahır lambası eskisi gibi. Konsolda hata yok.
- [ ] **Step 2: Kareler.** Her lambanın yanından sonrakine bakış, fener kapalı ve açık. Kapı, cep ve kapak mesajları Türkçe ve İngilizce; dil sonunda "tr" kalır.
- [ ] **Step 3: Notlar.** `level-notlari.md`'ye fener izi (ağaç ya da çit değişirse yeniden ölç) ve çözülen yönlendirme maddeleri; yol haritasında 1.5 ✅; spec durumu "uygulandı". Geçici kareler silinir, sonuç kareleri kullanıcıya gönderilir.

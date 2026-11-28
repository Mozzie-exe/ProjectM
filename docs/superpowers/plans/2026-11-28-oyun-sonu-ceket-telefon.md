# Oyun sonu: ceket ve telefon — Uygulama planı

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Oyun sonu sinematiğinde örtünün altından Wayne'in ceketini giymiş bir kol sarkar ve siyah ekranda telefon üç kez titreyip susar.

**Architecture:** Titreşim zamanlaması `EndCinematicMath`'te saf ve testli; `EndCinematicBuilder` bu zamanlara göre Timeline'a "Telefon" ses izi ve `EndCinematic` köküne (Rig'e değil, hep görünür) `CesetKolu` kurar. `T_End` uzar; `EndCinematic.endAt` builder'dan gelir, credits `Ended` ile zaten bağlı.

**Tech Stack:** Unity 6.5 URP, Timeline, NUnit EditMode (`Assets/Scripts/Editor/Tests`), unityMCP ile doğrulama.

**Spec:** `docs/superpowers/specs/2026-11-28-oyun-sonu-ceket-telefon-design.md`

## Global Constraints

- Yüz, isim, rozet, yazı yok; arayan söylenmez (altyazı yok). Zil yok, yalnızca titreşim.
- Level objelerine (`Bodrum_OrtuluSekil`, `Bodrum_Ortu`, dolap) bileşen/animasyon eklenmez; kol `EndCinematic` altında.
- Static flag ve occlusion'a dokunulmaz. Commit yok (kullanıcı yapar).
- Titreşim: çınlamadan sonra 0.8 sn boşluk; 3 tur; tur = vızıltı 0.6 + ara 0.4 + vızıltı 0.6; turlar arası 1.5 sn; son vızıltıdan sonra 1.5 sn sessizlik.

## Review Focus

- Telefon `Cinematic` kanalından çalmalı; 13. sn'deki susturma (`HushChannels`) onu kesmemeli, `endAt`'teki Cinematic susturması son vızıltıdan sonra gelmeli.
- `T_End` uzayınca animasyon klibi ve el biçimi eğrileri yeni sonu kapsamalı (siyahta kamera/eller zıplamasın).
- Kol, oyuncu odaya girerken de görünür; collider yok, sinematik kamerasının çömeldiği yerin içine girmez.
- Credits, telefon bitmeden başlamamalı.
- Builder ikinci kez çalışınca kol çift kurulmamalı (kök zaten yeniden kuruluyor).

---

### Task 1: Titreşim zamanlaması (saf hesap)

**Files:**
- Modify: `Assets/Scripts/Cinematic/EndCinematicMath.cs`
- Test: `Assets/Scripts/Editor/Tests/EndCinematicMathTests.cs`

**Interfaces:**
- Produces: `EndCinematicMath.PhoneGap = 0.8f, BuzzOn = 0.6f, BuzzOff = 0.4f, RoundGap = 1.5f, PhoneTail = 1.5f; const int PhoneRounds = 3;`
  `static float[] PhoneBuzzStarts(float from)` (6 eleman, artan), `static float PhoneEnd(float from)` (son vızıltı bitişi + PhoneTail).

- [ ] **Step 1: Testleri yaz**

```csharp
[Test] public void PhoneBuzz_Schedule()
{
    var s = EndCinematicMath.PhoneBuzzStarts(21.4f);
    Assert.AreEqual(6, s.Length);
    float[] want = { 22.2f, 23.2f, 25.3f, 26.3f, 28.4f, 29.4f };
    for (int i = 0; i < 6; i++) Assert.AreEqual(want[i], s[i], 1e-4f);
}
[Test] public void PhoneEnd_AfterLastBuzzAndTail()
{
    Assert.AreEqual(31.5f, EndCinematicMath.PhoneEnd(21.4f), 1e-4f);
}
```

- [ ] **Step 2:** Imzaları boş gövdeyle ekle (derlensin), testleri çalıştır. Beklenen: 2 FAIL.
- [ ] **Step 3:** Gövdeleri yaz. Tur başı = `from + PhoneGap + r * (2*BuzzOn + BuzzOff + RoundGap)`, turun ikinci vızıltısı `+ BuzzOn + BuzzOff`.
- [ ] **Step 4:** Tüm EditMode testleri. Beklenen: hepsi PASS.

### Task 2: Telefon sesi ve Timeline

**Files:**
- Create: `Assets/Sfx/Ending/Phone_Buzz.wav` (geçici; scratchpad'deki Python betiğiyle üretilir: ~170 Hz vızıltı + harmonikler, hafif genlik dalgalanması ve taş zemin tıkırtısı, alçak geçiren ile boğuk, 0.6 sn, mono 44.1 kHz, kenarlarda 20 ms yumuşatma)
- Modify: `Assets/Scripts/Editor/EndCinematicBuilder.cs` (`T_End`, `BuildTimeline`, ses içe aktarma)

**Interfaces:**
- Consumes: Task 1 `PhoneBuzzStarts`, `PhoneEnd`.
- Produces: `const float T_PhoneFrom = 21.4f` (çınlama bitişi: `T_Black + RingDelay + Ear_Ring` ≈ 21.37), `T_End = 31.5f`; Timeline'da "Telefon" AudioTrack (diğer izler gibi Cinematic grubuna bağlanır).

- [ ] **Step 1:** Sesi üret, Unity'de içe aktar; uzunluğunu ve tepe seviyesini oku (beklenen ~0.6 sn, tepe −6…−3 dBFS).
- [ ] **Step 2:** `T_End = 31.5f`, `T_PhoneFrom = 21.4f`; `BuildTimeline`'a "Telefon" izi: her `PhoneBuzzStarts(T_PhoneFrom)` anına bir klip, volume 0.8. `PhoneEnd(T_PhoneFrom)` ile `T_End` 0.05 sn'den fazla ayrışırsa `Debug.LogError`. Ses `.wav` olduğu için `EndClip` yerine ayrı yükleme.
- [ ] **Step 3:** Builder'ı çalıştır (`isPlaying` değilken). Doğrula: Timeline süresi 31.5, "Telefon" izinde 6 klip, izin AudioSource'u Cinematic grubunda; `EndCinematic.endAt == 31.5`; konsolda hata yok.

### Task 3: Ceketli kol

**Files:**
- Modify: `Assets/Scripts/Editor/EndCinematicBuilder.cs` (`Build` içinde, Rig'den sonra: `BuildCorpseArm(root.transform)`)

**Interfaces:**
- Consumes: `Prepare`'in hesapladığı örtü sınırları (`headEndX`, `southZ`), `reachPoint`, zemin yüksekliği; `MeshGO`, `HandGO`, `ArmsFbx`.
- Produces: `EndCinematic/CesetKolu` (Forearm mesh + el "Relax" biçimi, collider yok, hep açık).

- [ ] **Step 1:** `BuildCorpseArm` yaz: kol örtünün güney kenarından dışarı, baş ucuna yakın (x ≈ `headEndX − 0.5`, kesin değer Step 3'te), zemine yatık; ön kolun ~yarısı örtünün altında; el avuç yukarı. Malzemeler sinematik kollarıyla aynı.
- [ ] **Step 2:** Builder'ı çalıştır; `CesetKolu` var, Rig dışında, aktif, collider yok.
- [ ] **Step 3:** Ekran görüntüsü: (a) sinematiğin 15. sn pozundan Wayne'in eli ve ceset kolu kadrajda yan yana, ikisi de ceketli; (b) oda kapısından bakış. Gerekirse x/açı ayarla, tekrarla. Geçici PNG'leri sil.

### Task 4: Oyunda deneme, notlar

**Files:**
- Modify: `docs/level-notlari.md` (Oyun sonu bölümü: kol, çizmeler, yeni süre), `docs/ses-notlari.md` (Oyun sonu tablosu: Phone_Buzz, 31.5 sn), iki PDF; `docs/superpowers/specs/2026-11-21-oyun-sonu-sinematigi-design.md` başına bu eke işaret.

- [ ] **Step 1:** Oyun modunda sinematiği başlat; 22–31 sn arası Telefon izinin çaldığını, 31.5'te `Ended`'in geldiğini ve credits'in o zaman açıldığını doğrula.
- [ ] **Step 2:** Notları güncelle, PDF'leri `mdpdf.py` ile üret.
- [ ] **Step 3:** Tüm EditMode testleri. Beklenen: hepsi PASS.

# Türkçe / İngilizce lokalizasyon — uygulama planı

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Ayarlardan seçilen dile göre (Türkçe / İngilizce) oyundaki bütün oyuncu metinlerini o dilde göstermek.

**Architecture:** `Resources/Localization/strings.tsv` tablosu (tr, en) ve statik `Loc` sınıfı. Metinler Inspector'da
ve kodda olduğu gibi kalır; ekrana basıldıkları ~9 yerde `Loc.T` ile çevrilir. Eşleme iki yönlü. Dil değişince
`Loc.Changed` ile açık yazılar yenilenir. Eksik çeviriyi sahneyi tarayan bir EditMode testi yakalar.

**Tech Stack:** Unity 6.5 URP, C#, uGUI `Text`, NUnit EditMode testleri, unityMCP (derleme, test, Play doğrulaması).

**Spec:** `docs/superpowers/specs/2026-12-05-lokalizasyon-design.md`

## Global Constraints

- Türkçe metinler (Inspector ve kod) değiştirilmez; level arkadaşının metinleri.
- Seslendirme İngilizce kalır. İngilizce modda seslendirmeli metinler seslendirmeyle birebir aynı olmalı.
- Unity Localization paketi kullanılmaz; paket indirilmez.
- Commit yok (kullanıcı kendisi atar). Static flag / occlusion bake yok.
- Play'e girmeden önce `EditorApplication.isPlaying` kontrolü; script'te `Edit/Undo` yok; geçici PNG'ler silinir.
- unityMCP `execute_code`: CodeDom (`$` interpolasyon ve yerel fonksiyon yok, `UnityEngine.Object` yaz).
- Kimlik alanları çevrilmez: `itemId`, `requiredKey`, `requiredClue`, `grantItemId`, `m_EditorClassIdentifier`,
  adında `id`/`Id` geçen alanlar.
- Dil kaydı: PlayerPrefs anahtarı `Settings.Language`, değer `"tr"` ya da `"en"`.
- Spec'ten sapma (karar): eksik çeviride çalışma anında uyarı **yazılmaz**. Bileşik yazılar (`"Take: Basement key"`)
  tabloda bulunmadığı için sahte uyarı üretirdi; eksikleri `EveryPlayerTextHasBothLanguages` testi yakalar.

## Review Focus

1. İpucu kağıdı ya da not defteri açıkken dil değişirse (Esc → ayarlar) açık yazı yeni dile geçmeli. → Görev 6, adım 3 (Play).
2. Bileşik yazılar (`"Al: " + displayName`, `"Not defterine eklendi: …"`, `"… alındı."`) parça parça çevrilmeli.
   → Görev 2, `PickupItem_PromptIsTranslatedPerPart`, `Notebook_AddedTextTranslatesTemplateAndTitle`.
3. Excel'den kaydedilen tabloda `\r\n`, sondaki boş satır ve BOM. → Görev 1, `Parse_HandlesCrlfBomAndBlankLines`.
4. Büyük harf başlıkta Türkçe `i`: "Dil" başlığı `DİL` olmalı, `DIL` değil. → Görev 3, `Header_UppercasesWithLanguageCulture`.
5. İngilizce jenerik dosyası yoksa jenerik boş kalmamalı, Türkçeye düşmeli. → Görev 2, `CreditsSource_FallsBackToTurkish`.

---

### Görev 1: `Loc` çekirdeği ve tablo

**Files:**
- Create: `Assets/Scripts/UI/Localization/Loc.cs`
- Create: `Assets/Resources/Localization/strings.tsv` (yalnızca başlık satırı: `tr<TAB>en`)
- Test: `Assets/Scripts/Editor/Tests/LocTests.cs`

**Interfaces:**
- Produces:
  - `public enum Language { Turkish, English }`
  - `public static class Loc`
    - `static Language Current { get; set; }`: get PlayerPrefs `Settings.Language`'tan okur, yoksa
      `DefaultFor(Application.systemLanguage)`; set kaydeder ve değer değiştiyse `Changed`'i çağırır.
    - `static event System.Action Changed`
    - `static Language DefaultFor(SystemLanguage sys)`: Turkish → Turkish, diğerleri → English
    - `static string T(string s)`: null/boş → aynen; normalize edilmiş metin bir satırın `tr` ya da `en` hücresiyle
      eşleşirse seçili dilin hücresi; hedef hücre boşsa `s` aynen; eşleşme yoksa `s` aynen.
    - `static string F(string format, params object[] args)` = `string.Format(T(format), args)`
    - `static void UseTable(string tsv)`: tabloyu verilen metinle değiştirir (testler için); `UseTable(null)`
      sonraki `T`'de `Resources.Load<TextAsset>("Localization/strings")`'ten yeniden yükler.
    - `static List<(string tr, string en)> Parse(string tsv)`
    - `static string Normalize(string s)`: `\r\n`→`\n`, baştaki/sondaki boşluk kırpılır
  - Hücrede satır sonu `\n` (iki karakter) olarak yazılır; `Parse` bunu gerçek satır sonuna çevirir. Aynı metin iki
    satırda varsa ilk satır kazanır.

- [ ] **Adım 1: Testleri yaz** (`LocTests`; `[SetUp]` `Loc.UseTable(...)`, `[TearDown]` `Loc.UseTable(null)` ve
  PlayerPrefs `Settings.Language` önceki değerine geri)
  - `T_TurkishSourceInEnglish_ReturnsEnglish`: tablo `"tr\ten\nKapıyı Aç\tOpen door"`, English → `"Open door"`
  - `T_EnglishSourceInTurkish_ReturnsTurkish`: Turkish, `T("Open door")` → `"Kapıyı Aç"`
  - `T_SameLanguage_ReturnsColumnText`: Turkish, `T("Kapıyı Aç")` → `"Kapıyı Aç"`
  - `T_Unknown_ReturnsInput`: `T("Yok böyle")` → `"Yok böyle"`; `T(null)` → `null`; `T("")` → `""`
  - `T_IgnoresSurroundingWhitespaceAndCrlf`: hücre `Bir\nİki` (kaçışlı), English, `T(" Bir\r\nİki ")` → İngilizce hücre
  - `T_EmptyTargetCell_FallsBackToInput`: satır `"Taslak\t"`, English → `"Taslak"`
  - `F_TranslatesFormatThenFills`: satır `"{0} alındı.\t{0} taken."`, English, `F("{0} alındı.", "Key")` → `"Key taken."`
  - `Parse_HandlesCrlfBomAndBlankLines`: `"﻿tr\ten\r\nA\tB\r\n\r\n"` → tek satır `("A","B")`
  - `Current_PersistsAndRaisesChangedOnce`: English'e set → PlayerPrefs `"en"`, `Changed` 1 kez; aynı değere tekrar
    set → `Changed` çağrılmaz
  - `DefaultFor_TurkishSystemIsTurkish_OthersEnglish`: Turkish → Turkish; French, English → English
- [ ] **Adım 2: RED** — `refresh_unity` (compile), `read_console` error. Beklenen: `Loc` bulunamadı.
- [ ] **Adım 3: `Loc.cs` ve başlık satırlı tabloyu yaz.**
- [ ] **Adım 4: GREEN** — `run_tests` EditMode, hepsi geçer.

### Görev 2: Ekrana basılan yerler çevrilsin

**Files:**
- Modify: `Assets/Scripts/UI/HudMessage.cs` (`Show`: kaynak metni sakla, `Loc.T` ile göster; `Changed`'de yeniden çevir)
- Modify: `Assets/Scripts/Interaction/PlayerInteractor.cs:61` (`Loc.T(prompt)`)
- Modify: `Assets/Scripts/Interaction/RockingChairSeat.cs:244` (`Loc.T(standPrompt)`)
- Modify: `Assets/Scripts/Gameplay/PickupItem.cs:30,44`
- Modify: `Assets/Scripts/UI/ReadableView.cs:80,139-140` (başlık, metin/yorum, ipucu; açıkken `Changed`'de yenile)
- Modify: `Assets/Scripts/UI/NotebookUI.cs:34,65,66,85,107,120` (açıkken `Changed`'de yenile)
- Modify: `Assets/Scripts/Cinematic/IntroCinematic.cs:261` (`Loc.T(subtitles[i].text)`)
- Modify: `Assets/Scripts/UI/Credits/CreditsScreen.cs:63`
- Test: `Assets/Scripts/Editor/Tests/LocDisplayTests.cs`

**Interfaces:**
- Consumes: `Loc.T`, `Loc.F`, `Loc.Changed`, `Loc.Current`, `Loc.UseTable` (Görev 1)
- Produces:
  - `PickupItem.PromptText(string prompt, string displayName)` (statik) → `Loc.T(prompt) + ": " + Loc.T(displayName)`
  - `PickupItem.TakenText(string pickupMessage, string displayName)` (statik) → mesaj boşsa
    `Loc.F("{0} alındı.", Loc.T(displayName))`, değilse `Loc.T(pickupMessage)`
  - `NotebookUI.AddedText(string title)` (statik) → `Loc.F("Not defterine eklendi: {0}   [Tab]", Loc.T(title))`
  - `CreditsScreen.CreditsSource(Language lang, string tr, string en)` (statik) → English ve `en` boş değilse `en`, yoksa `tr`
  - Kodda sabit kalan Türkçe yazılar (Görev 4'teki `CodeStrings`'e girer): `"Yedek pil alındı."`,
    `"Yedek pili feneri taktım."`, `"Kaz (basılı tut)"`, `"İncele"`, `"{0} alındı."`,
    `"Not defterine eklendi: {0}   [Tab]"`, `"Not Defteri"`, `"[Tab] Kapat"`, `"Henüz bir şey bulmadım."`,
    `"[R] Çevir    [E] Kapat"`. Kaynakta Türkçe kalırlar; basıldıkları yerdeki `Loc.T` çevirir.

- [ ] **Adım 1: Testleri yaz** (English, tablo `UseTable` ile)
  - `PickupItem_PromptIsTranslatedPerPart`: satırlar `Al\tTake`, `Bodrum anahtarı\tBasement key` →
    `PromptText("Al","Bodrum anahtarı") == "Take: Basement key"`
  - `PickupItem_TakenTextUsesTemplateWhenMessageEmpty`: + `{0} alındı.\t{0} taken.` →
    `TakenText("", "Bodrum anahtarı") == "Basement key taken."`
  - `Notebook_AddedTextTranslatesTemplateAndTitle`: satırlar `Not defterine eklendi: {0}   [Tab]\tAdded to notebook: {0}   [Tab]`,
    `Takvim\tCalendar` → `AddedText("Takvim") == "Added to notebook: Calendar   [Tab]"`
  - `CreditsSource_FallsBackToTurkish`: `(English,"TR",null) == "TR"`, `(English,"TR","EN") == "EN"`,
    `(Turkish,"TR","EN") == "TR"`
- [ ] **Adım 2: RED** — derleme hatası (statik yardımcılar yok).
- [ ] **Adım 3: Uygula.** Jenerik `Resources.Load<TextAsset>("Credits/Credits_en")` ve `CreditsSource`; Inspector'daki
  `content` doluysa Türkçe kaynak odur. Menülere dokunma (Görev 3).
- [ ] **Adım 4: GREEN** — tüm EditMode testleri.

### Görev 3: Menüler ve ayarlarda dil satırı

**Files:**
- Modify: `Assets/Scripts/UI/Menu/RadioMenuView.cs` (`NewText`/`AddItem`/başlık/ipucu çevirisi, dil satırı, `Changed`'de yenileme)
- Modify: `Assets/Scripts/UI/Menu/PauseMenu.cs` (`pausedCaption` çevrilir)
- Modify: `Assets/Scripts/UI/Credits/CreditsScreen.cs:252` (`Loc.T(skipHint)`)
- Test: `Assets/Scripts/Editor/Tests/LocMenuTests.cs`

**Interfaces:**
- Consumes: Görev 1
- Produces:
  - `RadioMenuView.Header(string label)` (statik) → `Loc.T(label)`'ı seçili dilin kültürüyle büyütür
    (Turkish: `tr-TR`, English: invariant). Bugünkü `settingsLabel.ToUpperInvariant()` bunun yerine geçer.
  - `RadioMenuView.LanguageName(Language l)` (statik) → `"Türkçe"` / `"English"` (çevrilmez)
  - `public string languageLabel = "Language";` (yeni Inspector alanı)

- [ ] **Adım 1: Testleri yaz**
  - `Header_UppercasesWithLanguageCulture`: tablo `Dil\tLanguage`; Turkish → `Header("Language") == "DİL"`; English → `"LANGUAGE"`
  - `LanguageName_IsNotTranslated`: iki dilde de `"Türkçe"` / `"English"`
  - `MenuText_RetranslatesOnLanguageChange`: `RadioMenuView` `Build` ile kurulur, `AddItem("Start", 0f, () => {})`
    (tablo `Başla\tStart`); `Loc.Current = Turkish` → öğenin `Text.text == "Başla"`; English → `"Start"`. Sonda canvas
    `DestroyImmediate`.
- [ ] **Adım 2: RED**
- [ ] **Adım 3: Uygula.** `NewText` her yazının kaynağını ve büyük harf olup olmadığını tutar; `OnEnable`'da
  `Loc.Changed`'e abone olur, `OnDisable`/`OnDestroy`'da çıkar; değişince hepsini yeniden yazar. Ayarlarda ses
  satırının altına dil satırı: etiket `languageLabel` (y −80), değer `LanguageName(Loc.Current)` (x 720, y −130);
  "Back" y −150'den −210'a iner. Dil satırı W/S ile seçilir, Enter ya da tık `Loc.Current`'ı diğer dile çevirir ve
  `radio?.Click()` çalar; seçiliyken etiketi diğer satırlar gibi beyaz.
- [ ] **Adım 4: GREEN**

### Görev 4: Metin toplayıcı ve eksik-çeviri testi

**Files:**
- Create: `Assets/Scripts/Editor/LocCollector.cs`
- Test: `Assets/Scripts/Editor/Tests/LocCoverageTests.cs`
- Modify: `Assets/Resources/Localization/strings.tsv`

**Interfaces:**
- Consumes: `Loc.Parse`, `Loc.Normalize`, `Loc.UseTable`, `Loc.T` (Görev 1); Görev 2'nin kod sabitleri; Görev 3'ün `languageLabel`
- Produces:
  - `LocCollector.CodeStrings` (`static readonly string[]`): Görev 2'deki kod sabitleri
  - `LocCollector.Collect(Scene scene) -> List<string>`: sahnedeki global namespace'teki her `MonoBehaviour`'un
    `SerializedObject` string alanları (kimlik alanları hariç, boş olmayan), `SubtitleLine.text` dahil; normalize,
    tekil; + `CodeStrings`
  - `LocCollector.EnglishSourceFields`: kaynağı bugün İngilizce olan alanlar: `RadioMenuView` (`settingsLabel`,
    `sensitivityLabel`, `soundLabel`, `backLabel`, `hint`, `languageLabel`), `MainMenu` (`startLabel`,
    `settingsLabel`, `quitLabel`), `PauseMenu` (`pausedCaption`, `resumeLabel`, `settingsLabel`, `quitLabel`),
    `CreditsScreen.skipHint`
  - Menü `Tools > Localization > Collect Strings`: açık sahneden toplar; tabloda olmayan metni, alanı
    `EnglishSourceFields`'teyse `en` hücresine, değilse `tr` hücresine yazar; var olan satırlara dokunmaz; kaç satır
    eklendiğini loglar.

- [ ] **Adım 1: Testi yaz** — `EveryPlayerTextHasBothLanguages`: `Assets/Scenes/SampleScene.unity` additive açılır,
  `Collect`, sahne kapatılır; `Loc.UseTable(null)`; her metin için iki hücresi de dolu bir satır olmalı. Mesajda
  eksiklerin ilk 30'u.
- [ ] **Adım 2: RED** — önce derleme hatası; araç yazılınca eksik listesiyle FAIL.
- [ ] **Adım 3: Aracı yaz ve bir kez çalıştır.** Beklenen log: ~150 satır eklendi.
- [ ] **Adım 4:** Test hâlâ FAIL (karşı hücreler boş); Görev 5 GREEN yapar. Bu ara durum ledger'a yazılır.

### Görev 5: Çeviriler, İngilizce jenerik, notlar

**Files:**
- Modify: `Assets/Resources/Localization/strings.tsv`
- Create: `Assets/Resources/Credits/Credits_en.txt`
- Modify: `docs/level-notlari.md` + PDF, `docs/ses-notlari.md` + PDF

- [ ] **Adım 1: İpucu yorumları** — 7 `ClueItem.comment` satırının `en` hücresi `docs/ses-notlari.md` "İpucu
  seslendirmeleri" tablosundaki replik, birebir.
- [ ] **Adım 2: Giriş altyazıları (22 satır)** — **kullanıcı kararına bağlı:** kullanıcının verdiği İngilizce metin,
  ya da kullanıcı onaylarsa ses dosyalarının ElevenLabs ile yazıya dökümü. Karar yoksa boş kalır, durup sorulur.
- [ ] **Adım 3: Kalanlar** — taslak İngilizce; Wayne'in iç sesi kısa, kuru, birinci tekil şahıs; etkileşim yazıları
  fiil + nesne ("Open door", "Close drawer"). Kağıt metinlerinde satır sonları korunur. İngilizce kaynaklı menü
  satırlarının `tr` hücresi: Başla, Ayarlar, Çık, Devam, Hassasiyet, Ses, Geri, Dil, "- DURAKLATILDI -", tuş ipuçları.
- [ ] **Adım 4: `Credits_en.txt`** — `Credits.txt` ile aynı biçim, başlıklar İngilizce, isimler aynı.
- [ ] **Adım 5: GREEN** — tüm EditMode testleri, `EveryPlayerTextHasBothLanguages` dahil.
- [ ] **Adım 6: Notlar** — `level-notlari.md` yeni bölüm "Lokalizasyon": tablonun yeri, Türkçe metin değişince
  tablodaki satırın da güncellenmesi gerektiği, testin bunu yakaladığı, İngilizce taslakların onay beklediği.
  `ses-notlari.md`: İngilizce modda altyazının seslendirmeyle aynı olduğu. İki PDF `mdpdf.py` ile.

### Görev 6: Play'de doğrulama

- [ ] **Adım 1:** Ana menü İngilizce; Settings → Language → Türkçe: menü o an Türkçe, başlıklar `AYARLAR`, `DİL`; Geri.
- [ ] **Adım 2:** Giriş sinematiğinde ~3.7 sn'deki altyazı seçili dilde.
- [ ] **Adım 3:** Bir kapı yazısı, bir ipucu (başlık, metin, yorum, tuş ipucu), not defteri iki dilde; ipucu açıkken
  Esc → ayarlar → dil değiştir → kapat: açık kağıt yeni dilde.
- [ ] **Adım 4:** `read_console` error/warning temiz; Play'den çık; PlayerPrefs dilini başlangıç değerine geri al.

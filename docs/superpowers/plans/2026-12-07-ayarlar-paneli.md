# Ayarlar paneli Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Ayarlar paneline Y ters, Müzik, Efekt, Parlaklık, Tam ekran ve Altyazı ayarlarını kompakt tek liste düzeninde eklemek.

**Architecture:**
- Ayarlar `GameSettings`'te (PlayerPrefs) saklanır ve uygulanır.
- Ses, `GameAudioSettings`'e eklenen serileştirilmeyen kullanıcı kazancı ve susturma bilgisiyle mixer'a yazılır;
  asset seviyesi değişmez.
- Parlaklık, çalışma anında kurulan bir global Volume'dur (LiftGammaGain).
- Panel `RadioMenuView.BuildSettings`'te satır başına etiket + kaydırıcı/değer olarak yeniden kurulur.
  Aç/kapa satırları sol/sağ için küçük bir bileşen kullanır.

**Tech Stack:** Unity 6.5 URP, uGUI (legacy Text), NUnit EditMode, unityMCP.

**Spec:** `docs/superpowers/specs/2026-12-07-ayarlar-paneli-design.md`

## Global Constraints

- Yanıtlar Türkçe. Commit yok; kullanıcı kendisi commit eder.
- `Assets/Resources/GameAudioSettings.asset`'teki `level` değerleri hiçbir kod yolunda değişmez.
- Parlaklık 0 → PlayerBrightness Volume ağırlığı 0 (görüntü bugünküyle aynı).
- Sahnedeki "Global Volume" ve "MenuVolume_BW"'ye dokunulmaz; static flag / occlusion yok.
- Arkadaşın Türkçe metinleri ve ses dosyaları değişmez; strings.txt'ye yalnızca yeni satır eklenir.
- Panel sırası: Hassasiyet, Y ters, Ses, Müzik, Efekt, Parlaklık, Tam ekran, Altyazı, Dil, Geri.
- Varsayılanlar: InvertY kapalı, Müzik 1, Efekt 1, Parlaklık 0, Tam ekran açık, Altyazı açık.
- Derleme/yenilemeden önce `EditorApplication.isPlaying` kontrol edilir.
- Testlerden sonra PlayerPrefs "Settings.Language" = "tr".
- Kendi geçici dosyaların (`Temp/Shots*`) silinir.

## Review Focus

1. **Son sahnede ayar değişikliği.** Hush sonrası duraklatma menüsünde Efekt/Müzik oynatılırsa susturulmuş kanallar sessiz kalmalı.
   → Task 2 `Muted_WinsOverUserGain`.
2. **Asset değişmemeli.** Kaydırıcı oynatmak asset `level`'ını değiştirmemeli; editörde Play'de asset kalıcı değişirdi.
   → Task 2 `UserGain_DoesNotChangeAssetLevel`.
3. **Aralık dışı PlayerPrefs.** Brightness 7 ya da MusicVolume -1 gibi bir değer okununca sınırlanmalı.
   → Task 1 `OutOfRangePrefs_AreClampedOnRead`.
4. **Oyun içinde Y ters.** Duraklatma menüsünde Y ters açılınca o anki MouseLook hemen etkilenmeli.
   → Task 3 `ApplyAll_SetsInvertOnExistingMouseLook`.
5. **Altyazı aç/kapa.** Kapalıyken sinematik satırı hiç görünmemeli, açılınca aynı karede geri gelmeli.
   → Task 4 `ShownIndex_FollowsSetting`.

---

### Task 1: GameSettings saklama

**Files:**
- Modify: `Assets/Scripts/UI/Menu/GameSettings.cs`
- Test: `Assets/Scripts/Editor/Tests/GameSettingsTests.cs` (yeni)

**Interfaces:**
- Produces (hepsi `public static` `GameSettings` üyesi):
  - `bool InvertY { get; set; }` — anahtar `Settings.InvertY`, varsayılan false
  - `float MusicVolume { get; set; }` — `Settings.MusicVolume`, 0–1, varsayılan 1
  - `float SfxVolume { get; set; }` — `Settings.SfxVolume`, 0–1, varsayılan 1
  - `float Brightness { get; set; }` — `Settings.Brightness`, -1–1, varsayılan 0
  - `bool Fullscreen { get; set; }` — `Settings.Fullscreen`, varsayılan true
  - `bool Subtitles { get; set; }` — `Settings.Subtitles`, varsayılan true
  - `int BrightnessStep(float v)` → `Mathf.RoundToInt(v * 5)` (ekranda -5…+5)
- Getter'lar okurken de sınırlar.
- Setter'lar sınırlar, yazar ve ilgili `Apply*`'ı çağırır. `Apply*` yollarını Task 2–4 doldurur; bu taskta boş ya da var olan yollar kullanılır.

- [ ] **Step 1: Testleri yaz.** SetUp'ta bu altı anahtar ile Volume ve Sensitivity kaydedilir, TearDown'da geri yüklenir (LocMenuTests deseni).
  - `Defaults_WhenKeysMissing`: anahtarlar silinmişken InvertY false, MusicVolume 1, SfxVolume 1, Brightness 0, Fullscreen true, Subtitles true.
  - `OutOfRangePrefs_AreClampedOnRead`: `PlayerPrefs.SetFloat("Settings.Brightness", 7f)` → `Brightness == 1f`; `MusicVolume` için -1 → 0.
  - `Setters_Clamp`: `SfxVolume = 2f` → 1; `Brightness = -3f` → -1.
  - `BrightnessStep_MapsToMinusFiveToFive`: -1 → -5, 0 → 0, 1 → 5, 0.5 → `Mathf.RoundToInt(2.5f)`.
- [ ] **Step 2: Çalıştır, kırmızıyı gör** — `run_tests` EditMode, filtre `GameSettingsTests`. Beklenen: derleme hatası (üyeler yok).
- [ ] **Step 3: Üyeleri ekle.**
- [ ] **Step 4: Çalıştır** — Beklenen: GameSettingsTests yeşil.

### Task 2: Ses — kullanıcı kazancı ve susturma

**Files:**
- Modify:
  - `Assets/Scripts/Audio/GameAudioSettings.cs`
  - `Assets/Scripts/UI/Menu/GameSettings.cs`
  - `Assets/Scripts/Cinematic/EndCinematic.cs` (Mute ve varsa susturmayı geri açan yer)
- Test: `Assets/Scripts/Editor/Tests/GameAudioTests.cs`

**Interfaces:**
- Produces (`GameAudioSettings`):
  - `public static float EffectiveDb(float level, float userGain, bool muted)` → muted ise -80, değilse `LinearToDb(level * userGain)`
  - `public void SetUserGain(AudioChannel id, float gain)`: 0–1 sınırlı, `[NonSerialized]` saklanır, varsayılan 1
  - `public float GetUserGain(AudioChannel id)`
  - `public void SetMuted(AudioChannel id, bool muted)` ve `public bool IsMuted(AudioChannel id)`
  - `Apply(c)` artık `EffectiveDb(c.level, gain, muted)` yazar.
  - `SetVolume` olduğu gibi kalır (Inspector/test yolu).
- `GameSettings.ApplyVolume`, hepsini `SetUserGain` ile uygular:
  - Master ← `Volume`
  - Music ← `MusicVolume`
  - SFX ve Ambience ← `SfxVolume`
  - Asset yoksa `AudioListener.volume = Volume` (bugünkü yedek).
- `EndCinematic.Mute(id)` → `GameAudio.Settings.SetMuted(id, true)`; doğrudan `mixer.SetFloat` kalkar.
  - EndCinematic'te susturmayı geri açan kod varsa `SetMuted(id, false)` olur.
  - Domain reload kapalı olabilir. Bu yüzden oyun açılışında, `GameSettings.ApplyAll` öncesi, tüm kanallar muted=false olarak sıfırlanır.

- [ ] **Step 1: Testleri yaz** (GameAudioTests'e):
  - `EffectiveDb_MultipliesLevelAndGain`: `EffectiveDb(0.3f, 0.5f, false)` ≈ `LinearToDb(0.15f)`.
  - `Muted_WinsOverUserGain`: `EffectiveDb(1f, 1f, true) == -80f`. Ayrıca CreateInstance ile `SetMuted(SFX,true)`, ardından `SetUserGain(SFX,1f)`: mixer'sız hata vermemeli ve `IsMuted(SFX)` true kalmalı.
  - `UserGain_DoesNotChangeAssetLevel`: `SetVolume(SFX,0.3f); SetUserGain(SFX,0.5f)` → `GetVolume(SFX) == 0.3f`, `GetUserGain(SFX) == 0.5f`.
  - `UserGain_DefaultIsOne`.
- [ ] **Step 2: Çalıştır, kırmızıyı gör** — derleme hatası.
- [ ] **Step 3: GameAudioSettings, GameSettings.ApplyVolume ve EndCinematic'i değiştir.**
- [ ] **Step 4: Çalıştır** — GameAudioTests ve EndCinematic testleri yeşil.
- [ ] **Step 5: Play kontrolü.**
  - Play'e gir ve `GameSettings.SfxVolume = 0.5f` çalıştır.
  - `mixer.GetFloat("SFXVol")` ≈ `LinearToDb(0.3*0.5)` olmalı.
  - Play'den çık ve asset'te `level: 0.3` durduğunu `grep` ile doğrula.

### Task 3: Parlaklık, Y ters, tam ekran

**Files:**
- Modify: `Assets/Scripts/UI/Menu/GameSettings.cs`, `Assets/Scripts/Player/MouseLook.cs`
- Test: `Assets/Scripts/Editor/Tests/GameSettingsTests.cs`

**Interfaces:**
- **Y ters:**
  - `MouseLook.invertY` (public bool).
  - `public static float PitchDelta(float mouseY, float sens, bool invert)` → `mouseY * sens * (invert ? -1 : 1)`.
  - `Update` bunu kullanır: `xRot -= PitchDelta(...)`.
- **Parlaklık eşlemesi:**
  - `GameSettings.BrightnessGamma(float v)` → `v * 0.4f` (LiftGammaGain gamma.w).
  - `GameSettings.BrightnessWeight(float v)` → `Mathf.Approximately(v,0f) ? 0f : 1f`.
- **`GameSettings.ApplyBrightness()`:**
  - Adı "PlayerBrightness" olan GameObject'i bulur ya da kurar: global `Volume`, priority 50.
  - Volume'un kendi `VolumeProfile` örneği olur; içinde yalnızca `LiftGammaGain`, `gamma` override'ı açık.
  - gamma = `new Vector4(1,1,1, BrightnessGamma(v))`, weight = `BrightnessWeight(v)`.
  - Oyun çalışmıyorken (Edit Mode) sahneye obje kurmaz.
- **`GameSettings.ApplyFullscreen()`:**
  - Açık → `Screen.fullScreenMode = FullScreenMode.FullScreenWindow` ve `Screen.SetResolution(Screen.currentResolution.width, Screen.currentResolution.height, FullScreenMode.FullScreenWindow)`.
  - Kapalı → `Screen.SetResolution(1280, 720, FullScreenMode.Windowed)`.
  - Editörde çalışmaz: gövde `#if !UNITY_EDITOR` içinde.
- **`ApplyAll` sırası:** Sensitivity+InvertY, Volume, Brightness, Fullscreen.

- [ ] **Step 1: Testleri yaz:**
  - `PitchDelta_InvertFlipsSign`: `PitchDelta(1f,2f,false) == 2f`, `PitchDelta(1f,2f,true) == -2f`.
  - `ApplyAll_SetsInvertOnExistingMouseLook`: yeni GameObject + MouseLook; `GameSettings.InvertY = true` → `invertY == true`; sonra false → false. Sonunda DestroyImmediate.
  - `Brightness_ZeroHasNoWeight`: `BrightnessWeight(0f) == 0f`, `BrightnessWeight(0.2f) == 1f`, `BrightnessGamma(1f) == 0.4f`, `BrightnessGamma(-1f) == -0.4f`.
- [ ] **Step 2: Kırmızıyı gör.**
- [ ] **Step 3: Uygula.**
- [ ] **Step 4: Yeşili gör.**
- [ ] **Step 5: Play kontrolü.**
  - Tarla görünümünde Brightness -1, 0 ve +1 için `manage_camera screenshot` al (Temp/Shots_bright).
  - 0'da PlayerBrightness ağırlığı 0 olmalı.
  - +1 gölgeleri açıyor ama lamba ve gökyüzü patlamıyorsa ölçek 0.4 kalır. Değilse ölçek ayarlanır, test değeri güncellenir ve bu bir ruling olarak not edilir.
  - Ekran görüntülerini sil.

### Task 4: Altyazı kapısı

**Files:**
- Modify:
  - `Assets/Scripts/Cinematic/Subtitles.cs`
  - `Assets/Scripts/Cinematic/IntroCinematic.cs` (ShowSubtitle, ~261)
  - `Assets/Scripts/Cinematic/EndCinematic.cs` (ShowSubtitle, ~299)
  - `Assets/Scripts/Cinematic/BarnScare.cs:292`
- Test: `Assets/Scripts/Editor/Tests/SubtitlesTests.cs`

**Interfaces:**
- Produces: `Subtitles.ShownIndex(SubtitleLine[] lines, float t, bool enabled)` → enabled değilse -1, değilse `IndexAt`.
- Intro ve End, `ShownIndex(subtitles, t, GameSettings.Subtitles)` kullanır. Ses kısma (`Duck`) aynen kalır.
- BarnScare fısıltı HudMessage'ı yalnızca `GameSettings.Subtitles` açıkken gösterir.

- [ ] **Step 1: Test yaz** — `ShownIndex_FollowsSetting`: mevcut `Lines` içinden bir satırın ortasındaki t için `ShownIndex(Lines,t,false) == -1` ve `ShownIndex(Lines,t,true) == IndexAt(Lines,t)`.
- [ ] **Step 2: Kırmızıyı gör.**
- [ ] **Step 3: Uygula.**
- [ ] **Step 4: Yeşili gör** — SubtitlesTests ve EndCinematicBuildTests.

### Task 5: Panel — kompakt tek liste

**Files:**
- Modify: `Assets/Scripts/UI/Menu/RadioMenuView.cs` (BuildSettings, RefreshHighlight, alanlar), `Assets/Resources/Localization/strings.txt`
- Create: `Assets/Scripts/UI/Menu/MenuChoice.cs` — sol/sağ ve tıkla değişen satır bileşeni
- Test: `Assets/Scripts/Editor/Tests/LocMenuTests.cs` (panel testleri buraya; aynı SetUp kullanılır)

**Interfaces:**
- Consumes: Task 1'in özellikleri; `RadioMenuView.LanguageName`.
- Produces:
  - **`MenuChoice : MonoBehaviour, IMoveHandler, IPointerClickHandler, ISubmitHandler`:**
    - `public System.Action<int> onStep`: sol -1; sağ, tık ve Enter +1.
    - Satırda `Button` yerine `Selectable` (transition None) ve MenuChoice kullanılır, böylece Enter iki kez tetiklenmez.
  - **Satır yerleşimi:**
    - etiket x 160, yazı boyu 36
    - kaydırıcı `MenuSlider.Create` ile x 560, genişlik 440
    - değer metni x 1030
    - başlık y 170, ilk satır y 115, adım 56, Geri y -389
  - **Değer metinleri:**
    - Ses, Müzik ve Efekt mevcut "NN%" biçimini kullanır.
    - Parlaklık, `BrightnessStep` değerini gösterir ("+2", "0", "-3"); kaydırıcı -1…1.
    - Aç/kapa değerleri `Loc.T("On")` / `Loc.T("Off")`. Dil değişince Retranslate bunları da yeniler.
  - `public IReadOnlyList<Selectable> SettingsRows`: testler için, tablo sırasıyla 10 öğe.
- strings.txt'ye eklenecek satırlar (TR\tEN). Her satır için önce grep yapılır, varsa tekrar eklenmez:
  - `Y ters	Invert Y`
  - `Müzik	Music`
  - `Efekt	Effects`
  - `Parlaklık	Brightness`
  - `Tam ekran	Fullscreen`
  - `Altyazı	Subtitles`
  - `Açık	On`
  - `Kapalı	Off`

- [ ] **Step 1: Testleri yaz:**
  - `Settings_HasTenRowsChainedInOrder`: view.Build sonrası `SettingsRows.Count == 10`. Her i için `rows[i].navigation.selectOnDown == rows[(i+1)%10]`. Satır 0 Slider, satır 1 MenuChoice, satır 9 Geri.
  - `InvertRow_StepTogglesSetting`: InvertY false iken satır 1'in `MenuChoice.onStep(1)` çağrısı `GameSettings.InvertY`'yi true yapar; tekrar çağrılınca false olur. PlayerPrefs SetUp/TearDown'da korunur.
  - `ToggleValues_Translate`: tabloya `Açık\tOn\nKapalı\tOff` eklenir. Türkçe'de "Açık"/"Kapalı", English'te "On"/"Off" görünür.
- [ ] **Step 2: Kırmızıyı gör.**
- [ ] **Step 3: Uygula.**
- [ ] **Step 4: Yeşili gör** — LocMenuTests, LocCoverageTests, MainMenuMusicTests.
- [ ] **Step 5: Görsel kontrol.**
  - Play'e gir, `RadioMenuView.ShowSettings(true)` çağır, TR ve EN ekran görüntüsü al (Temp/Shots_settings).
  - Satırlar üst üste binmemeli; başlık, MHz yazısı ve STRAWMAN ile çakışmamalı; Geri ipucunun üstünde kalmalı.
  - Duraklatma menüsünde de bak: oyuna geç, `PauseMenu`'yü aç.
  - W/S ve A/D gezinmesini `EventSystem` üzerinden dene.
  - Ekran görüntülerini sil, dili "tr"ye döndür.

### Task 6: Belgeler ve son kontrol

**Files:**
- Modify: `docs/ses-notlari.md`, `docs/ses-notlari.pdf`, `docs/level-notlari.md`, `docs/level-notlari.pdf`

- [ ] **Step 1:** ses-notlari.md'ye "Oyuncu ses ayarları" bölümü ekle:
  - kullanıcı kazancı mix seviyesiyle çarpılır
  - Efekt = SFX + Ambience
  - asset değişmez
  - son sahne susturması SetMuted ile yapılır
- [ ] **Step 2:** level-notlari.md'ye yaz: Parlaklık ayarı eklendi, 0'da görünüm aynı, ışık ayarları sende.
- [ ] **Step 3:** İki PDF'i `python -I "$S/mdpdf.py" ...` ile yeniden üret.
- [ ] **Step 4:** Tüm EditMode suite'i çalıştır. Beklenen: tamamı yeşil (156 + yeniler).
- [ ] **Step 5:** Play'de giriş → handoff → oyun içi duraklatma → Ayarlar akışını izle. Konsolda hata/uyarı olmamalı (yol mesh uyarısı hariç). Dil "tr" kalmalı.

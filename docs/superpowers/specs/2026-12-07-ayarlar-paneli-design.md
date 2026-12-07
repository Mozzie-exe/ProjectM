# Ayarlar paneli: eksik ayarlar — tasarım

Tarih: 7 Aralık 2026

## Amaç ve neden

Oyun henüz yayınlanmıyor; biz ve çevremizdekiler oynayacak. Test edenlerin gerçekten takılacağı ayarlar
eklenecek: karanlık oyunda herkesin ekranı farklı (parlaklık), müzik/efekt dengesi kişiye göre değişir,
ters fare kullanan biri oynayamaz, pencere modu kayıt/geçiş için lazım, altyazıyı kapatmak isteyen olabilir.
Başarı: test eden biri Ayarlar'a girip bunları ayarlayabiliyor, oyun yeniden açılınca ayarlar duruyor.

## Kapsam

Panelde sırayla (9 ayar + Geri):

| Satır | Tür | Varsayılan |
|---|---|---|
| Hassasiyet | kaydırıcı 0.2–6 | 2.0 (var) |
| Y ters | aç/kapa | Kapalı |
| Ses (ana ses) | kaydırıcı %0–100 | %80 (var) |
| Müzik | kaydırıcı %0–100 | %100 |
| Efekt | kaydırıcı %0–100 | %100 |
| Parlaklık | kaydırıcı -5…+5 | 0 |
| Tam ekran | aç/kapa | Açık |
| Altyazı | aç/kapa | Açık |
| Dil | seçim | Türkçe (var) |
| Geri | | |

**Hedef dışı:** çözünürlük listesi, grafik kalitesi, altyazı boyutu, ayrı konuşma kanalı, gamepad.

**Olmaması gerekenler:**
- Ayar değiştirmek ses arkadaşının mix seviyelerini (GameAudioSettings.asset) değiştirmesin.
- Parlaklık 0'dayken oyunun görüntüsü bugünküyle birebir aynı kalsın.
- Son sahnedeki susturma, ayar değişince geri açılmasın.

## Yaklaşımlar (seçilen: ikisinde de A)

**Panel düzeni**
- **A. Kompakt tek liste (seçildi):** etiket solda, kaydırıcı/değer aynı satırın sağında. W/S gezinme, A/D değiştirme;
  radyo listesi görünümü korunur, duraklatma menüsünde aynen çalışır.
- B. İki sütun: her şey görünür ama klavye gezinmesi dört yönlü olur, karışır.
- C. Alt sayfalar: daha çok tıklama ve kod; 9 ayar için gereksiz.

**Parlaklık**
- **A. Gölgeleri açmak (seçildi):** oyun çalışırken ayrı bir global Volume (LiftGammaGain, gamma) eklenir;
  sahnedeki Global Volume'a dokunulmaz. Karanlık yerler açılır, lambalar patlamaz. Menü arkasında sahne
  göründüğü için etki canlı görülür.
- B. Pozlama (exposure): her şeyi eşit aydınlatır, lambalar ve bloom fazla parlar, korku havası kaybolur.

## Kararlaştırılan nasıl

### Panel (RadioMenuView.BuildSettings)
- Her satır: etiket x≈160, kaydırıcı x≈560 (genişlik ≈440), değer metni x≈1030. Satır yazı boyu 36.
  Başlık "AYARLAR" y≈170, ilk satır y≈115, adım ≈56, Geri y≈-390; ipucu y=-440 yerinde kalır. *(Konumlar benim
  önerim; 1920×1080 ve küçük Game penceresinde ekran görüntüsüyle doğrulanır.)*
- Aç/kapa ve Dil satırları: değer metni sağda ("Açık/Kapalı", "Türkçe/English"). Enter, tık, A/D veya sol/sağ ok
  değiştirir. Sol/sağ için küçük bir bileşen (IMoveHandler) eklenir; Button'un dikey zinciri aynen kalır.
- Seçili satırın etiketi beyaz, diğerleri Idle gri (bugünkü RefreshHighlight mantığı tüm satırlara genişler).
- Gezinme zinciri yukarıdaki tablo sırasıyla döngüsel (Chain).
- Ana menü ve duraklatma menüsü aynı paneli kullanır; ikisinde de çalışmalı.

### Saklama (GameSettings)
PlayerPrefs anahtarları (mevcutlara ek):
- `Settings.InvertY` (int)
- `Settings.MusicVolume`
- `Settings.SfxVolume`
- `Settings.Brightness` (-1…1, ekranda ×5 yuvarlanmış)
- `Settings.Fullscreen` (int)
- `Settings.Subtitles` (int)

Her biri sınırlanır (clamp) ve set edilince hemen uygulanır. `ApplyAll` açılışta hepsini uygular.

### Ses
- Kullanıcı kazancı mix seviyesiyle **çarpılır**: etkin = asset `level` × kullanıcı kazancı. `GameAudioSettings`'e
  serileştirilmeyen bir kullanıcı kazancı eklenir; asset'teki `level` hiç değişmez.
- Ana ses (Master) da bu yola taşınır (bugün `SetVolume(Master)` asset'i değiştiriyor).
- Müzik → Music grubu. Efekt → SFX ve Ambience grupları (Cinematic, SFX'in altında olduğu için ona uyar).
- Son sahnedeki `EndCinematic.Hush` susturması `GameAudioSettings` üzerinden "susturulmuş" bilgisiyle yapılır;
  böylece duraklatma menüsünde ses ayarı değişse bile susturulmuş kanal açılmaz.

### Parlaklık
- Oyun çalışırken bir kez oluşturulan global Volume "PlayerBrightness", öncelik 50 (Global Volume 0 ile
  MenuVolume_BW 100 arası), içinde yalnızca LiftGammaGain. Gamma'nın w bileşeni = değer × 0.4 *(ölçek benim
  önerim; ekran görüntüsüyle ayarlanır)*. Değer 0 iken Volume ağırlığı 0 → görüntü bugünküyle aynı.
- Sinematikleri ve jeneriği de etkiler; bu istenen davranış.

### Tam ekran
- Açık: `FullScreenMode.FullScreenWindow`, masaüstü çözünürlüğü. Kapalı: 1280×720 pencere *(benim önerim)*.
  Editörde etkisizdir; build'de doğrulanır.

### Y ters
- `MouseLook`'a `invertY` alanı; dikey bakış işareti ters çevrilir. `GameSettings`, hassasiyet gibi tüm
  MouseLook'lara uygular.

### Altyazı
- Kapalıyken gösterilmeyenler:
  - giriş sinematiği altyazıları
  - son sinematik altyazıları
  - ahırdaki fısıltının ekrandaki satırı
- Diğer HudMessage'lar (eşya alındı, kilitli vb.) altyazı değildir; etkilenmez.

### Yerelleştirme
- Kaynak etiketler mevcut düzende İngilizce: "Invert Y", "Music", "Effects", "Brightness", "Fullscreen",
  "Subtitles", "On", "Off".
- Türkçe karşılıkları strings.txt'ye eklenir: Y ters, Müzik, Efekt, Parlaklık, Tam ekran, Altyazı, Açık, Kapalı.
- Arkadaşın Türkçe metinlerine dokunulmaz.

### Belgeler
- `docs/ses-notlari.md`: kullanıcı kazancının mix seviyesiyle çarpıldığı, Efekt'in SFX+Ambience'ı kapsadığı,
  asset'in artık değişmediği; PDF yeniden üretilir.
- `docs/level-notlari.md`: parlaklık ayarı eklendiği, 0'da sahnenin aynı göründüğü, ışık ayarlarının hâlâ
  arkadaşta olduğu; PDF yeniden üretilir.

## Kurucuya kalanlar
- Kesin konumlar, gamma ölçeği, aç/kapa bileşeninin adı ve iç yapısı.
- Testler (EditMode):
  - GameSettings varsayılanları ve sınırları
  - kazanç çarpımı ve susturmanın ayardan etkilenmemesi
  - parlaklık eşlemesi (0 → ağırlık 0)
  - Y ters işareti
  - altyazı kapısı
  - panelin 10 seçilebilir satırı doğru sırayla zincirlemesi
  - yeni etiketlerin yerelleştirme kapsamı
- Play'de TR ve EN ekran görüntüsüyle panel kontrolü; konsol temiz; test sonrası dil "tr"ye döner.

# Türkçe / İngilizce lokalizasyon — tasarım

Tarih: 5 Aralık 2026 · Durum: onay bekliyor

## Amaç ve neden

Oyun şu an karışık: oyun içi metinler Türkçe, menüler İngilizce, seslendirme İngilizce. İstenen:

- oyun yabancı oyunculara da gösterilebilsin;
- seçilen dil neyse ekranda her şey o dilde olsun, karışıklık kalmasın.

Şimdilik iki dil: Türkçe ve İngilizce.

## Hedefler

- Ayarlar menüsünde bir **Dil / Language** satırı. Oyuncu basınca Türkçe ile İngilizce arasında geçer; ekrandaki
  yazılar o an değişir (yeniden başlatma yok). Seçim kaydedilir.
- İlk açılışta bilgisayarın dili Türkçeyse Türkçe, değilse İngilizce. *(benim kararım)*
- Ekrana çıkan bütün oyuncu metinleri iki dilde: menüler, etkileşim yazıları ("[E] Kapıyı Aç"), alt yazı mesajları,
  ipucu kağıtları (başlık, metin, Wayne'in yorumu), not defteri, giriş sinematiği altyazıları, duraklatma menüsü, jenerik.
- Çevirisi eksik metni yakalayan bir test.

## Hedef olmayanlar

- Türkçe seslendirme. Seslendirme iki dilde de İngilizce kalır; Türkçe seçilince altyazı Türkçe olur (bugünkü gibi),
  İngilizce seçilince seslendirmeyle aynı İngilizce metin gelir.
- Üçüncü bir dil, Unity Localization paketi, geliştirici/debug yazıları (`DemoRecorder` gibi).

## Olmaması gerekenler

- Level arkadaşının çalışma şeklinin değişmesi: Inspector'a yine Türkçe yazar.
- Ekranda iki dilin karışık görünmesi.
- Türkçe metinlerin değişmesi (onlar level arkadaşının; dokunulmaz).

## Yaklaşımlar

1. **Tek çeviri tablosu, metnin kendisi anahtar — seçildi.** Inspector'daki yazılar olduğu gibi kalır. Bir tablo
   dosyasında her satır bir Türkçe ve bir İngilizce metin. Yazı ekrana basılırken seçili dildeki karşılığı alınır.
   Neden: en az değişiklik, arkadaşın iş akışı aynı. Bedeli: bir Türkçe metin değişirse tablodaki satır eşleşmez;
   eksik-çeviri testi bunu yakalar.
2. **Unity Localization paketi.** Resmi ve güçlü, ama ~25 script'teki ~240 alanın türü değişir, metinler paketin
   tablolarına taşınır, paket indirilmeli. Şimdilik ağır.
3. **Her alanın yanına İngilizce alan.** Basit kod ama Inspector'da her yazının ikizi olur, 25 script değişir.

## Tasarım

### Tablo

- `Assets/Resources/Localization/strings.tsv`: sekmeyle ayrılmış iki sütun, `tr` ve `en`; ilk satır başlık.
  Excel / Google Sheets ile açılıp düzenlenebilir. Çok satırlı metinlerde satır sonu `\n` olarak yazılır.
- Eşleme **iki yönlü**: aranan metin bir satırın `tr` ya da `en` sütunuyla eşleşirse, seçili dildeki sütun döner.
  Böylece bugün İngilizce yazılmış menü alanları ("Start", "Settings") değiştirilmeden çalışır.
- Karşılaştırmadan önce baştaki/sondaki boşluk ve `\r\n` farkı yok sayılır.
- Karşılığı olmayan metin olduğu gibi gösterilir; Editor'da her metin için bir kez uyarı yazılır.

### Kod

- `Loc` (statik): `Language` (Turkish/English), `T(string)` çeviri, `F(string format, params object[])` biçimli
  çeviri (ör. `"Not defterine eklendi: {0}   [Tab]"`), `Changed` olayı.
- Dil `GameSettings` içinde PlayerPrefs'e kaydedilir.
- Çeviri, yazının **ekrana basıldığı yerde** yapılır; ~25 oyun script'i değişmez. Basılan yerler:
  `HudMessage`, `PlayerInteractor` (etkileşim yazısı), `ReadableView` (kağıt, ipucu ve tuş ipucu), `NotebookUI`,
  `IntroCinematic` altyazısı, `RadioMenuView` (ana menü ve ayarlar), `PauseMenu`, `CreditsScreen`,
  `RockingChairSeat`.
- Kodun içine sabit yazılmış yazılar ("Henüz bir şey bulmadım.", "[R] Çevir    [E] Kapat", "Kaz (basılı tut)",
  "Yedek pil alındı." …) da `Loc.T` ile basılır ve tabloya girer.
- Dil değişince açık olan menü yazıları ve o an görünen yazılar `Changed` ile yenilenir. Not defteri kayıtları Türkçe
  saklanmaya devam eder, gösterilirken çevrilir; böylece dil oyunun ortasında değişse de doğru görünür.

### Ayarlar menüsü

Ayarlarda hassasiyet ve sesin altına yeni satır:

```
SETTINGS
  Sensitivity      2.0
  Sound            80%
  Language         English      ← Enter / tık: Türkçe ↔ English
  Back
```

Türkçe seçiliyken başlıklar da Türkçe ("Dil  Türkçe"). Radyo menüsündeki diğer satırlar gibi seçilir ve ses verir.

### Jenerik

`Credits.txt` (Türkçe) yanına `Credits_en.txt`. `CreditsScreen` seçili dile göre okur; İngilizce dosya yoksa
Türkçeye düşer.

### Çeviriler

- Seslendirmesi olan metinlerin İngilizcesi seslendirmeyle **birebir aynı** olmalı: 7 ipucu yorumu (`ses-notlari.md`
  tablosunda var) ve giriş sinematiğinin 22 repliği (İngilizce metni projede yazılı değil; ses dosyalarından
  çıkarılacak).
- Geri kalanların (~150 benzersiz metin) İngilizcesini ben taslak olarak yazarım; level arkadaşı gözden geçirir.
  Taslakların onaylanmadığı `docs/level-notlari.md`'ye not edilir.

### Doğrulama

- EditMode testleri: tablo okuma, iki yönlü eşleme, boşluk/satır sonu farkı, eksik metin, biçimli çeviri, dil kaydı.
- Eksik-çeviri testi: sahnedeki bütün oyuncu metni alanlarını ve kod içi sabitleri toplayıp tabloda karşılığı
  olmayanları listeler. Kimlik alanları (`itemId`, `requiredKey`, `requiredClue` …) hariç.
- Play'de iki dilde menü, bir ipucu, bir kapı ve giriş altyazısı kontrol edilir.

## Builder'a kalanlar

- Tablonun ilk doldurulması: sahneden ve koddan metinleri toplayan bir Editor aracı (bir kez çalışır).
- Yazıyı yenileme ayrıntıları (`Changed` olayını kimin dinlediği).
- İngilizce metinlerin kağıt fontuna (Caveat) ve satır uzunluklarına sığıp sığmadığı.

# Not defteri açılma animasyonu ve sesi — tasarım (7 Aralık 2026)

## Amaç

Kullanıcının isteği: "notdefteri açılırken de bi açılma animasyonu ve defter açma sesi yapalım".
Bugün `NotebookUI.SetOpen` defteri tek karede gösterip gizliyor (`root.SetActive`), ses yok. Defter oyunda
sık açılıyor; açılış bir "defter açma" hissi versin ama oyuncuyu bekletmesin.

**Hedefler**
- Tab/J ile açılışta kısa bir açılma animasyonu ve defter açma sesi.
- Kapanışta daha kısa ters animasyon ve kapanma sesi.
- Animasyon yarıda kesilince (açılırken Tab) takılmadan geri döner.

**Hedef olmayanlar**
- Sayfa çevirme animasyonu (W/S seçimi) — bu iş değil.
- Ses arkadaşının dosyaları (`Kagit_Alma_*` vb.) değişmez, kullanılmaz.
- Defterin düzeni, yazıları, ipucu metinleri değişmez.

**Başarısızlık sayılır**
- Oyuncu her açışta bekliyormuş gibi hissetmesi (uzun animasyon).
- Kontrol kilidinin çift alınması ya da hiç bırakılmaması (oyuncu donup kalır).

## Yaklaşımlar

- **A) Gerçek defter açılışı (seçildi):** kapalı defter aşağıdan kalkar, ön kapak soldan dönerek açılır,
  sayfalar görünür. "Açılma" hissini veren tek seçenek.
- **B) Hızlı belirme:** açık defter kayarak/büyüyerek gelir. Basit ama kapak hissi yok.
- Kullanıcı sırayı ve A'yı onayladı.

## Tasarım

### Zamanlama (açılış ~0.5 sn, gerçek zamanla — duraklatmadan etkilenmez)

| Süre | Olan |
|---|---|
| 0 – 0.2 sn | Karartma + vinyet 0'dan tam opaklığa; kapalı defter (sadece kapak, sağ yarıda) 120 px aşağıdan kalkıp yerine oturur, ease-out |
| 0.15 sn | **Defter açma sesi** başlar (kapak ayrılmaya başlarken) |
| 0.15 – 0.45 sn | Ön kapak cilt çizgisi etrafında sağdan sola döner (Y ekseninde 0° → 180°, ease-in-out); 90°'yi geçince arka yüzü sol sayfanın altında kaybolur, sol sayfa görünür |
| 0.4 – 0.5 sn | Sayfa yazıları (başlık, liste, resim, ipucu satırı) 0 → 1 belirir |

Kapanış ~0.3 sn: aynı eğri ters ve hızlandırılmış (yazılar söner → kapak kapanır → defter iner + karartma
söner). **Kapanma sesi** kapanışın başında çalar. Kapanış bitince `root` gizlenir.

### Yarıda kesilme

- Açılırken Tab/J/Esc: animasyon olduğu andan kapanışa döner (zaman tersine akar), baştan başlamaz.
- Kapanırken Tab/J: olduğu andan açılışa döner.
- Kontrol kilidi açılış başında bir kez alınır (`PlayerControlLock.Push`), kapanış tamamen bitince bir kez
  bırakılır (`Pop`). Arada yön değişse de sayı değişmez.
- W/S seçimi ve tıklama yalnızca tam açıkken çalışır.
- `ReadableView.IsOpen` ve kilit kuralları (`CanToggle`) bugünkü gibi kalır.

### Yapı

- Durum ve zaman, ipucu kağıdındaki `ReadableFlow` gibi Unity'den bağımsız küçük bir sınıfta tutulur
  (Hidden / Opening / Open / Closing, saat, yön değiştirme). EditMode testleri buna yazılır.
- Eğriler (kalkış, kapak açısı, yazı opaklığı, karartma) saf statik fonksiyonlar; testler belirli anlardaki
  değerleri kontrol eder.
- `NotebookUI` her karede bu değerleri `Book`, kapak ve `CanvasGroup`'lara uygular. Kapak dönüşü için
  sağ yarıda ayrı bir "FrontCover" paneli eklenir (bugünkü "Cover" arka kapak olarak kalır).

### Sesler (Pixabay)

- Kullanıcının kararı (7 Aralık): "sesleri pixabayden yapalım artık cila işlerindeyiz". Sentetik ses yok.
- Pixabay'den iki ses: defter açma (deri/karton kapak açılışı + kısa sayfa hışırtısı) ve defter kapama.
  Adaylar kullanıcıya bağlantılarıyla sunulur; her indirme için kullanıcıdan izin alınır.
- Gerekirse kırpılır (açılış ~0.4–0.6 sn, kapanış ~0.3–0.4 sn), başlangıçtaki sessizlik atılır, tepe −1 dBTP.
  Dosyalar `Assets/Sfx/Paper/Notebook_Open.wav` ve `Notebook_Close.wav`.
- 2B (konumsuz), SFX kanalından (`GameAudio.Group(AudioChannel.SFX)`), volume 0.8; oyuncunun Efekt
  ayarına uyar.
- `docs/ses-notlari.md`'ye "Not defteri sesleri" bölümü eklenir: kaynak (Pixabay sayfa adresi, sanatçı),
  Pixabay İçerik Lisansı, yapılan kırpma/düzey; ses arkadaşı isterse kendi sesiyle değiştirebilir. PDF
  yeniden üretilir.

## Kurucuya kalanlar

- Kesin eğri biçimi ve piksel değerleri (yukarıdakiler hedef, ekran görüntüsüyle ince ayar serbest).
- Kapağın arka yüzünün rengi/dokusu (cilt rengine yakın koyu kahve).
- Sentetik seslerin üretim yöntemi (önceki Paper_* sesleri gibi).

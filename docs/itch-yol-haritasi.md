# STRAWMAN — itch.io yol haritası

Okul teslimi bitti. Bu doküman oyunu itch.io'da yayınlamak ve sonrasında nereye götüreceğimize karar vermek için.
Hedef: **20–40 dakikalık, ücretsiz ya da "istediğin kadar öde" bir korku oyunu**; yayıncıların oynayacağı, oyuncunun
sonuna kadar götüreceği kadar sıkı. Büyük bir sürüm (Steam, ikinci bölüm) ancak bu yayının sonuçlarına göre konuşulur.

**Sahiplik:** okul tesliminden sonra (8 Aralık 2026) projeyi Mustafa Kerem Göceli tek başına sürdürüyor. Etiketler
artık kişi değil, işin alanını gösterir: [Level] bölüm ve sahne · [Ses] ses ve müzik · [Kod] oyun kodu ·
[Hikâye] hikâye, sinematikler, sayfa ve tanıtım · [Genel] proje kararları.
Süreler kabaca tahmindir; ayrılabilen zamana göre değişir.

## Neden potansiyel var, neyi düzeltmemiz gerek

| Güçlü yanlar | Riskler |
|---|---|
| Tek cümlede anlatılan kanca: 1999, telefondaki eski dost, korkuluk, "ceset ben miyim?" | Anlar arası boş yürüyüşler; oyuncu ilk 5 dakikada sıkılırsa bırakır |
| Ses tasarımı türdeki çoğu oyundan güçlü (telefon kodeği, kapalı alanlar, ahır, son sahne) | Görsel kimlik yok; hazır modeller kapak görselinde bizi ayırt ettirmiyor |
| Yayıncı anları hazır: bakınca kaybolan korkuluk, değişen ev, ahır olayı | Lisanslar ve yapay zekâ içeriği (seslendirme ElevenLabs, müzikler taslak kayıttan) |
| Bitmiş bir ürün: menü, ayarlar, iki dil, altyazı, jenerik, otomatik testler | Eski ekip üyelerinin katkılarının hakları yazılı değil |

## Faz 0 — Temel (1 hafta, diğer her şeyden önce)

| # | İş | Alan | Not |
|---|---|---|---|
| 0.1 | Eski ekiple anlaşma: Abdullah Kerem Güvenli (level), Berke Ayhan (ses) ve Berke Emre Yüksel (kod) katkılarının yayında kullanılmasına izin veriyor mu, jenerikte nasıl anılacaklar, gelir olursa pay var mı | [Genel] | kısa, yazılı, herkesin onayladığı bir metin yeter; izin vermeyen olursa o katkı yeniden yapılır |
| 0.2 | İsim kontrolü: itch ve Steam'de "Strawman" adlı oyun var mı | [Genel] | çakışma varsa alt başlık ya da yeni isim |
| 0.3 | Lisans listesi: her ses, model, doku, font ve paket için kaynak + lisans + "ticari kullanım olur mu" | [Ses] [Level] [Kod] | Pixabay sesleri ve Unity Asset Store paketleri genelde sorunsuz; Freesound kaynaklıları tek tek bakılmalı (bazıları ticari kullanıma kapalı) |
| 0.4 | Yapay zekâ kararı: ElevenLabs seslendirmesi kalacak mı, beyan nasıl yazılacak | [Genel] | itch yayınlarken yapay zekâ kullanımını beyan etmeyi istiyor; bir kısım oyuncu bundan hoşlanmıyor. Uzun vadede gerçek seslendirme kaliteyi belirgin artırır |
| 0.5 | Müziklerin kaynağı: FL Studio'da kurulan üç parçanın taslak kayıtları nereden geldi, kullanım hakkı bizde mi | [Hikâye] | netleşmezse parçalar sıfırdan bestelenir |
| 0.6 | Derleme ve sürüm düzeni: her derlemeye sürüm numarası, `STRAWMAN_BurstDebugInformation_DoNotShip` zip'e girmesin | [Kod] | itch'in yükleme aracı (butler) ile güncelleme kolaylaşır |

## Faz 1 — Oyunu sıkılaştırmak (2–3 hafta)

En büyük kazanç burada. Hedef: oyuncu hiçbir yerde "şimdi ne yapacağım" ya da "ne zaman bir şey olacak" demesin.

| # | İş | Alan | Not |
|---|---|---|---|
| 1.1 | Tempo haritası: oyunu baştan sona oynayıp her bölümün süresini ve "hiçbir şey olmayan" aralıkları not et | [Genel] | en uzun boşluklar önce |
| 1.2 | ✅ **Yapıldı (8 Aralık).** Yürüme 8 → 6, koşma 14 → 10.5, eğilme 3.5 → 3 (sahne + Player prefab, `PlayerSpeedTests`). Önce 4 / 6.5 denendi, oynayınca fazla yavaş bulundu | [Kod] | toplam yürüme ≈4.7 dk → ≈6.3 dk; 1.3 (boş aralıklara olay) yine önemli. Kafa sallanması ve adım sesi aynı temposunda |
| 1.3 | ✅ **Korkuluk izliyor yapıldı (12 Aralık).** Ahır yolunda sönen lamba + kapı çarpması ve ağaçların arasında kaybolan korkuluk; tarlada oyuncuya dönen dört korkuluk ve peşinden gelen hışırtı; bütün korkuluklara yüz. Değişen ev noktaları ve kestirmeler yapılmadı | [Level] [Ses] | oynayıp dozuna bak; ayrıntı `level-notlari.md`, "Korkuluk izliyor" |
| 1.4 | ✅ **İlk 5 dakika yapıldı (13 Aralık).** Kontrol geçince hedef yazısı; evin penceresinde bir an yanan ışık ve korkuluk gölgesi; tıkırdayan posta kutusu; zincirli ön kapıya içeriden üç vuruş. Sinematiğe dokunulmadı | [Level] [Hikâye] | oynayıp dozuna bak; ayrıntı `level-notlari.md`, "İlk 5 dakika" |
| 1.5 | ✅ **Yönlendirme yapıldı (12 Aralık).** Kulübe anahtarından sonra sırayla yanan yedi gaz lambası kulübeye götürüyor; kapılar, korkuluğun cebi, bodrum kapağı ve tarla haritası nereye bakılacağını söylüyor | [Level] | oynayıp dozuna bak; ayrıntı `level-notlari.md`, "Yönlendirme: fener izi" |
| 1.6 | Ses tekrarları: ahıra özel tahta gıcırtısı (şu an son sahnenin dolap gıcırtısı), ağır samanlık adımları, kaçan adımlar, kazı, merdiven, sallanan koltuk (sessiz) | [Ses] | liste `docs/ses-notlari.md` "Senden istenenler" tablosunda |
| 1.7 | ✅ **Kayıt ve yumuşak geçişler yapıldı (13 Aralık).** Kendiliğinden kayıt, menüde "Devam Et" / "Yeni Oyun", Esc menüsünde "Kaydet ve Ana Menüye Dön" / "Kaydet ve Çık". Bütün giriş ve çıkışlarda görüntü ve ses birlikte söner ve açılır | [Kod] | build alınınca pencerenin X'iyle kapanışı dene; ayrıntı `level-notlari.md`, "Kayıt ve geçişler" |
| 1.8 | Dış oyun testi: oyunu hiç görmemiş 5 kişiye oynat, konuşmadan izle, nerede takıldıklarını yaz | [Genel] | en değerli adım; 1.1–1.7 bundan sonra yeniden sıralanır |
| 1.9 | Teknik: farklı ekran kartlarında performans, düşük ayarlar, çözünürlük seçenekleri | [Kod] | ilk ölçüm 8 Aralık: `docs/performans-olcumu.md` (RTX 4060: en kötü yer ev önü, 95 FPS, 30.7 M üçgen; önce tıkanma verisi ve ağır eşyalar) |

## Faz 2 — Görsel kimlik (Faz 1 ile paralel, 1–2 hafta)

| # | İş | Alan | Not |
|---|---|---|---|
| 2.1 | Stil denemesi: 2–3 farklı görünüm yan yana (90'lar konsol görüntüsü: düşük çözünürlük ve titreşen dokular; VHS bozulması; güçlü renk tonu) | [Kod] [Level] | 1999 temasına uyuyor ve hazır modellerin "hazır" görüntüsünü gizliyor |
| 2.2 | Seçilen stili bütün sahnelere uygula, karanlık yerlerin okunabilirliğini kontrol et | [Kod] [Level] | Ayarlar'daki parlaklık ile birlikte |
| 2.3 | Logo ve yazı karakteri: menü, kapak ve fragmanda aynı | [Hikâye] | menüdeki Courier Prime ve radyo teması iyi bir başlangıç |

## Faz 3 — Sayfa ve yayın (1 hafta)

| # | İş | Alan | Not |
|---|---|---|---|
| 3.1 | Kapak görseli (itch önerisi 630×500) ve 5–6 ekran görüntüsü | [Hikâye] [Level] | kapak küçük boyutta da okunmalı: korkuluk + tek renk |
| 3.2 | 3–4 kısa hareketli GIF: ahır, değişen ev, korkuluğun kaybolması | [Hikâye] | sayfada en çok bakılan şey |
| 3.3 | 30–60 sn fragman | [Hikâye] [Ses] | sesle kurulmuş bir fragman bizi öne çıkarır: telefon cümleleri + ahır |
| 3.4 | Sayfa metni Türkçe ve İngilizce: tek cümlelik kanca, süre, "kulaklıkla oynayın", içerik uyarıları, sistem gereksinimleri, yapay zekâ beyanı, emeği geçenler | [Hikâye] | |
| 3.5 | Fiyat: ücretsiz ya da "istediğin kadar öde" | [Genel] | ilk yayında indirme sayısı gelirden önemli |
| 3.6 | Yayıncı listesi: küçük ve orta boy korku yayıncıları (Türkçe ve İngilizce), kısa ve kişisel bir e-posta + indirme bağlantısı | [Genel] | ilk indirme dalgası büyük ihtimalle buradan gelir |
| 3.7 | Geliştirici günlüğü (devlog): yapım sürecinden 1–2 yazı (ses tasarımı yazısı ilgi çeker) | [Genel] | itch'te görünürlüğü artırır |

## Faz 4 — Yayından sonra (ilk 30 gün)

- Yorumları ve yayıncı videolarını izleyin; oyuncuların takıldığı ve korktuğu yerleri not edin.
- İlk hafta içinde bir düzeltme sürümü çıkarın (hata, yönlendirme, performans).
- Takip edilecek sayılar: indirme, sayfa görüntüleme → indirme oranı, yayıncı videosu sayısı, yorumlar, bağış.

## Karar noktası (yayından ~30 gün sonra)

| Sonuç | Ne yapılır |
|---|---|
| Birkaç bin indirme ve birkaç yayıncı videosu | Büyük sürüm konuşulur: GDD'deki "hastanede devam eden ikinci bölüm" fikri, gerçek seslendirme, Steam sayfası |
| Az ilgi ama iyi yorumlar | Sayfa ve fragman yenilenir, yayıncılara ikinci tur; oyun portfolyoda kalır |
| Az ilgi, karışık yorumlar | Öğrenilenler yazılır; bir sonraki proje daha küçük ve daha hızlı yapılır |

Her durumda elimizde yayınlanmış, bitmiş bir oyun olur; bu da portfolyoda değerli (eski ekip üyeleri de jenerikte yer aldığı işi gösterebilir).

## Önerilen sıra (özet)

1. Faz 0: anlaşma, isim, lisanslar, yapay zekâ kararı.
2. Faz 1.1 ve 1.8: tempo haritası ve dış oyun testi; ne düzelteceğimizi bunlar belirler.
3. Faz 1 ve Faz 2 paralel: tempo, yönlendirme, ses tekrarları, görsel stil.
4. Faz 3: sayfa, fragman, yayıncılar.
5. Yayın, 30 gün takip, karar.

Toplam: ayrılabilen zamana göre kabaca 5–8 hafta.

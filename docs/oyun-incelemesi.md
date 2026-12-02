# Oyun incelemesi: baştan sona oynayış

Tarih: 29 Kasım 2026. Oyun Unity'de Play modunda oynandı: ana menü, giriş sinematiği, oyuncuya geçiş ve ilerleme
zincirindeki her etkileşim sırayla denendi (ipuçları, anahtarlar, kilitler, kazı, raf, korkuluk, bodrum). Kilitli
yerler eşya almadan önce de denendi ve verdikleri mesajlar okundu. Sahnedeki tüm ses alanları tek tek tarandı.
Konsolda hata ya da uyarı çıkmadı. Oyun sonu sinematiği aynı gün ayrıca test edildiği için burada tekrar oynatılmadı.

Öncelik: **Y** yüksek (oyuncunun hemen fark edeceği eksik), **O** orta, **D** düşük (cila).
Kimin işi: **[Ses]** ses arkadaşı, **[Level]** level arkadaşı, **[Kod]** biz.

## Özet: en önemli 8 madde

1. **Y [Ses][Kod]** Oyuncunun ayak sesi yok. Bunu yapan bir sistem bile yok. Korku oyununda en çok duyulan ses bu.
2. **Y [Ses]** Oyundaki hiçbir kapı, çekmece, kilit, eşya alma, sürgülü kapı ya da raf ses çıkarmıyor. Hepsinin ses
   alanı boş ve kod boş alanda sessiz kalıyor.
3. **Y [Level]** Haritada yaklaşık 2.2 km yürünüyor; bunun çoğu boş tarlada gidiş-dönüş. Sondaki korkuluk yolu tek
   başına yaklaşık 770 m.
4. **Y [Kod]** Yürüme hızı 8 m/s, koşma 14 m/s. Bu bir koşucu hızı; korku oyunlarında yürüme genelde 3–4 m/s olur.
5. **O [Level]** Hikâyede tarih çelişkisi var: girişte "Aile '89'da gitti" deniyor, ama fotoğraf '94, takvim 1996.
6. **O [Kod]** Kayıt yok. Oyun yaklaşık 15–25 dakika sürüyor; kapanırsa en baştan başlanıyor.
7. **O [Kod]** Envanter ekranı yok. Oyuncu hangi anahtarları taşıdığını göremiyor.
8. ~~Ana menü müziği kullanılmıyor.~~ **Yapıldı (29 Kasım):** menüye bağlandı (ayrıntı aşağıda).

## Tasarım

### Akış ve yönlendirme

İlerleme zinciri çalışıyor; her adım sırayla açıldı:

1. Posta kutusu notu
2. Ön kapı zincirli
3. Ahır: kulübe anahtarı ve takvim
4. Kulübe: kürek, yırtık not, harita ve pil
5. Kazı: teneke kutu ve arka kapı anahtarı
6. Arka kapı
7. Kiler: yatak odası anahtarı
8. Yatak odası: çalışma odası anahtarı ve aile fotoğrafı
9. Çalışma odası: kat planı ve günlük
10. Kiler rafı
11. Korkuluk: bodrum anahtarı
12. Bodrum kapağı
13. Taş oda ve ceset

| Yol | Mesafe | 8 m/s'de | 4 m/s'de |
|---|---|---|---|
| Başlangıç → posta kutusu | 172 m | 21 sn | 43 sn |
| Ön kapı → ahır | 271 m | 34 sn | 68 sn |
| Ahır → kulübe | 372 m | 46 sn | 93 sn |
| Kulübe → kazı yeri | 294 m | 37 sn | 74 sn |
| Kazı yeri → arka kapı | 275 m | 34 sn | 69 sn |
| Ev → korkuluk | 379 m | 47 sn | 95 sn |
| Korkuluk → bodrum kapağı | 388 m | 49 sn | 97 sn |
| **Toplam** | **≈2250 m** | **≈4.7 dk** | **≈9.4 dk** |

- **Y [Level] Uzun ve boş yürüyüşler.** Hız düşürülürse (madde 4) oyunun yaklaşık yarısı yürümek olur. Öneriler:
  - korkuluğu evin yakınına almak, ya da fotoğrafın olduğu yere yakın bir korkuluk kullanmak;
  - kulübeyi ahıra yaklaştırmak;
  - uzun yollara küçük olaylar koymak: uzakta bir ses, bir ışığın sönmesi, yolda bulunan bir eşya.
- **O [Level] Kulübe hiçbir yerde gösterilmiyor.** Anahtar "kulübe" diyor ama hiçbir ipucu kulübenin nerede olduğunu
  söylemiyor; kulübe 372 m uzakta. Takvim ipucu ("17 Ekim, Richard'ın beni sattığı gün") oyuncuyu bir yere
  yönlendirmiyor. Bir çözüm: takvimin yanına "kulübe" yazan bir not koymak, ya da kulübenin önüne uzaktan görünen
  bir ışık koymak.
- **O [Level] Korkuluğa dönüş belirsiz.** Fotoğrafın arkasında "Korkuluk onu hep izliyor" yazıyor, bu iyi. Ama
  korkuluğu eşyasız incelemek ("Gözleri sanki beni takip ediyor") cebe bakılabileceğini hiç ima etmiyor. Oyuncu
  korkuluğun önünden geçmişse geri dönmeyi düşünmeyebilir. "Ceketinin cebi kabarık" gibi küçük bir ipucu yeter.
- **O [Level] Çalışma odasının kilit mesajı yalnızca "Kilitli."** Diğer kapılar ipucu veriyor (örneğin "Anahtarı evin
  içinde bir yerde olmalı"). Bu kapıya da benzer bir cümle gerekiyor.
- **D [Level]** Kilerdeki rafı ittikten sonra çıkan mesaj bir sonraki karede geliyor, sorun değil. Bodrum kapağı rafın
  altında; kapak bulununca anahtar yokken "Anahtarı bulmam lazım" diyor ama nerede olabileceğini söylemiyor. Burada
  fotoğrafa geri gönderen bir cümle olabilir.

### Hikâye ve yazılar

- **O [Level] Tarih çelişkisi.** Giriş: "Eski Miller evi. Aile '89'da gitti. O günden beri kimse dokunmadı."
  Ama aile fotoğrafı "Eylül '94", takvim "Ekim 1996" ve günlük "19 Ekim … Yarın şehre gidiyoruz" diyor.
  - Bu kasıtlıysa (örneğin Wayne'e yanlış bilgi verilmişse), oyuncunun bunu fark edeceği bir an olmalı.
  - Kasıtlı değilse tarihlerin biri düzeltilmeli.
  - Metinlere dokunmadım; karar level arkadaşının.
- **D [Kod] Dil karışık.**
  - İngilizce olanlar: ana menü ve duraklatma menüsü (Start, Settings, Quit, PAUSED, Resume, Sensitivity, Sound,
    "W/S select …"), sinematikte "Hold SPACE to skip" ve "10:30 PM".
  - Türkçe olanlar: oyun içi her şey.
  - Ya hepsi Türkçe olmalı ya da bir dil seçeneği eklenmeli.
- ~~Ana menüde oyunun adı yok.~~ **Yapıldı (2 Aralık):** oyunun adı **STRAWMAN**; ana menüde ve jenerikte yazıyor.

### Görsel

- **O [Kod/Level]** Fener elde tutulmuyor gibi görünüyor: ekranın sağ altında düz siyah bir silindir. Bir el ya da en
  azından tutuş/ışık detayı oyuncunun her an gördüğü şeyi çok iyileştirir.
- **D [Level]** Bodrum geniş ve boş; yolu sadece kan izi gösteriyor. Birkaç dolu raf, eski eşya ya da kapı ile hem
  daha inandırıcı olur hem de gerilim kurulacak köşeler çıkar.
- **D** Giriş sinematiğinin ilk 12 sn'si tamamen siyah (karanlıkta diyalog), sonra 6 sn'de açılıyor. Telefon
  konuşması için bilinçli bir seçim olabilir, ama ilk kez oynayan biri oyunun donduğunu sanabilir. Ekranın köşesinde
  küçük bir işaret (ör. telefon ikonu veya dalga çizgisi) bu süreyi taşır.

## Mekanik

- **Y [Kod] Hız.** `PlayerMovement.speed` 8, `sprintSpeed` 14. Öneri: yürüme 3.5–4, koşma 6–6.5, eğilme 1.8–2.
  Bunu değiştirmek sinematik ve level zamanlamalarını etkilemez; ama yürüyüşler uzayacağı için yukarıdaki mesafe
  maddesiyle birlikte düşünülmeli.
- **O [Kod] Kayıt veya kontrol noktası yok.** Sadece ayarlar ve "giriş izlendi" bilgisi kaydediliyor. En azından
  önemli adımlarda (arka kapı açıldı, bodrum açıldı) otomatik kayıt olmalı.
- **O [Kod] Duraklatma menüsünde "Quit" oyunu tamamen kapatıyor.** "Ana menüye dön" seçeneği yok.
- **O [Kod] Envanter ekranı yok.** Anahtarlar sadece alındığında yazıyla bildiriliyor. Not defterine (Tab) bir
  "Eşyalar" sayfası eklemek yeter.
- **O [Level] 58 çekmece boş.** Açılıyorlar ama içlerinde hiçbir şey yok. Birkaçına küçük ödüller konursa (yedek pil,
  kısa not, fotoğraf parçası) aramanın bir anlamı olur. Hepsi boş kalırsa oyuncu bir süre sonra aramayı bırakır.
- **O [Level] 17 kırılabilir cam ilerlemeye bağlı değil.** "Camı kır" yazısı oyuncuya oradan içeri girebileceğini
  düşündürüyor. Kırılınca arkasında görünmez bir engel kalıyor (`keepBlocker`), oyuncu giremiyor; bu yanıltıcı ve
  sinir bozucu. İki yol var:
  - camların bir kısmını kırılamaz yapmak;
  - ya da kırılan camdan içeriye bir şey uzanabilsin (ör. pencere kenarındaki bir eşyayı almak).
- **D [Kod] Eğilme sadece kamerayı indiriyor.** Eğilmenin oyunda bir işi yok (saklanma, alçak geçit vb.). Ya bir
  kullanım alanı verilmeli ya da tuş kaldırılabilir.
- **D [Kod] Zıplama açık.** Bu tür oyunlarda çoğu zaman kapalıdır. Çitlerin ve evin çevresinde oyuncunun istenmeyen
  yerlere çıkıp çıkamadığı kontrol edilmeli.
- **D [Kod] Pil mekaniği oyunda iz bırakmıyor.**
  - Fener 15 dakikada bitiyor. İlk geçişte yaklaşık %4 düştü; yedek pil ilerleme yolunda zaten var.
  - Pil hiçbir zaman gerçekten azalmayacağı için bitmeye yakın titreme oyuncuya hiç görünmüyor.
  - Ya süre kısaltılmalı (ör. 6–8 dk) ya da bodrum merdiveninde zorla titretme bilerek kullanılmalı.
- **D [Kod] Kazı sırasında Camera.main kullanılıyor.** `DigSpot`, yakındaki ayak sesini `Camera.main`'e göre
  konumluyor, ama oyuncu kamerası etiketsiz, yani `Camera.main` null. Kod o zaman kazı yerinin kendisine geri
  düşüyor ve ses oyuncunun arkasında değil kazı yerinin yanında çalıyor. Şu an `footstepsNearby` boş olduğu için
  duyulmuyor; ses gelince düzeltilmeli. Kamera `MouseLook`'tan alınmalı.

## Ses ve ses efektleri

### Hiç ses çıkarmayan etkileşimler

Kod boş ses alanında sessiz kalıyor. Yedek bir ses yalnızca kırılan camda var; o da kodla üretilen bir ses.

| Ne | Kaç tane | Boş alan | Not |
|---|---|---|---|
| Kapı (`Door`) | 15 | openSound, closeSound, lockedSound | `Assets/Sfx/Intro/Door_Open.mp3` ve `Door_Close.mp3` girişte kullanılıyor; geçici olarak bunlar takılabilir |
| Çekmece (`Drawer`) | 58 | openSound, closeSound, lockedSound | ahşap kayma ve tık |
| Kilit (`KeyLock`) | 6 | unlockSound | anahtar dönmesi, asma kilit açılması (kulübe ve bodrum asma kilit, diğerleri kapı kilidi) |
| Eşya alma (`PickupItem`) | 6 | pickupSound | anahtar şıngırtısı, kürek, kutu |
| Sürgülü ahır kapısı | 1 | slideSound | paslı ray sürtünmesi |
| Ahır kapısı rüzgârda çarpma (`WindRattle`) | 1 | bangSound | **önemli:** oyuncuyu uzaktan ahıra çeken ses bu olmalı |
| Kazı (`DigSpot`) | 1 | digLoop, footstepsNearby | kürek toprağa; kazının ortasında arkadan adım sesi (gerilim) |
| Kulübe kapısının arkadan kapanması | 1 | creakSound | gıcırtı ve çarpma |
| Kiler rafı (`PushableShelf`) | 1 | scrapeSound | ağır ahşabın taş zeminde sürtünmesi |
| Merdiven (`LadderStairs`) | 2 | creaks (liste boş) | basamak gıcırtıları |
| Sallanan sandalye | 1 | creaks (liste boş) | sallanırken gıcırtı |
| Ahır korkusu (`BarnScare`) | 1 | woodSteps, rustle | samanlıkta adım ve hışırtı (loftSteps dolu) |

### Eksik ses sistemleri

- **Y [Ses][Kod] Oyuncunun ayak sesi.** Kodda böyle bir sistem yok. Gereken:
  - zemine göre farklı sesler: toprak/çakıl (dışarı), çimen/tarla, ahşap (ev ve ahır), taş (bodrum);
  - yürüme, koşma ve eğilme için farklı ses düzeyi ve hız;
  - zıplayıp yere inme sesi.
  `Assets/Sfx/Intro/Footsteps_Gravel.mp3` dışarısı için geçici olarak kullanılabilir.
- **O [Ses] İç mekân ortam sesleri yok.**
  - Dışarıda rüzgâr, cırcır böceği, tarlada kargalar ve çeşme var; bunlar iyi.
  - Ev, ahır içi, kulübe ve bodrumun kendi ortam sesi yok; `IndoorZone` sadece dış sesi boğuyor.
  - İçeride sessizlik oluyor. Gereken: evde ahşap çatırtıları ve uzak rüzgâr uğultusu, bodrumda alçak bir uğultu ve
    damlama.
- **O [Ses] Oyun içi müzik veya gerilim vurgusu neredeyse yok.**
  - Müzik yalnızca ahır korkusunda (kalp atışı), son sinematikte ve jenerikte var.
  - Önemli anlarda kısa bir vurgu sesi gerekiyor: kazıda metal çarpınca, fotoğrafta "Bu ceket benimkinin aynısı"
    anında, bodrum kapağı açılınca.
- **Ana menü müziği: yapıldı (29 Kasım).** `MainMenuTheme_creepy_subtle_lesshiss_long70_varied.mp3` artık
  `MainMenu`'nün `music` alanında. Radyo parazitinin altında çalıyor:
  - Music kanalından, ses düzeyi 0.6, döngüde;
  - 3 sn'de yükseliyor; Başla'ya basınca 1.9 sn'lik geçişle birlikte sönüyor;
  - döngüde iki kopya 3 sn üst üste biniyor, dikiş yerinde sessizlik kalmıyor;
  - ana menüdeki radyo paraziti sadece geçişlerde çalıyor (açılışta 1.6 sn ve Başla'da), müziğin üstüne binmesin
    diye.
  Düzeyler Inspector'dan değiştirilebilir.
- **D [Ses] Ahır korkusu, son sinematikteki sesleri tekrar kullanıyor** (`Cabinet_Creak`, `Cabinet_Fall`). Oyuncu
  sonda aynı sesleri tanırsa son sahnenin etkisi azalır. Ahır için ayrı gıcırtı ve balya düşme sesi istenmeli.
- **D [Ses]** Hayvanlar (inek, tavuk) seslerini kendi listelerinden çalıyor; bunlar dolu. Hayvanların ve çeşmenin evin
  her yerinden duyulması düzeltildi (2 Aralık).
- **2 Aralık durumu:** ayak sesi (tek set), anahtar alma, kilit açma, kilitli kapı ve kağıt sesleri geldi. Kalanlar
  ses notlarının "Gelen sesler ve duyulma mesafesi" bölümünde.

## Çalışan ve iyi olanlar

- Zincirin her adımı doğru sırayla açılıyor. Kilitli yerler eşyasız denenince anlamlı mesajlar veriyor
  ("Elimle kazamam, bir küreğe ihtiyacım var", "Rastgele kazmanın anlamı yok").
- İpuçlarının yorumları ve Wayne'in sesi oyuncuyu bir sonraki yere iyi yönlendiriyor: posta notu ahıra, yırtık not ve
  harita kazıya, kat planı kilere, fotoğraf korkuluğa.
- Hikâyenin kişisel tarafı iyi kuruluyor: "Bu el yazısı neden bu kadar tanıdık?", "Bu ceket. Benimkinin aynısı."
- Giriş sinematiğinin altyazıları ve atmosferi güçlü. Oyuncuya geçişte kontrol temiz açılıyor.
- Duraklatma menüsü, not defteri veya okuma ekranı Esc ile kapanırken aynı karede açılmıyor; kodda bunun için önlem
  var (elle denenmedi).
- Konsol temiz: hata ya da uyarı yok.

## Önerilen sıra

1. **[Kod]** Ayak sesi sistemi; hız değerleri; kapı ve çekmecelere geçici olarak mevcut kapı sesleri.
2. **[Ses]** Yukarıdaki tablodaki sesler (öncelik: ayak sesi, kapı/çekmece, kilit, eşya alma, ahır kapısı çarpması).
3. **[Level]** Yürüme mesafeleri ve kulübenin yönlendirmesi; tarih çelişkisinin kararı.
4. **[Kod]** Kayıt, envanter sayfası, "Ana menüye dön".
5. Cila: dil birliği, fener eli, çekmece içerikleri, iç mekân ortam sesleri.

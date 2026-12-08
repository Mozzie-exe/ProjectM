<!-- cover -->
STRAWMAN
Oyun Tasarım Dokümanı (GDD)
Ekip: 2(B+K)
Abdullah Kerem Güvenli · Berke Ayhan · Berke Emre Yüksel · Mustafa Kerem Göceli
Ders: Ses Tasarımı
Aralık 2026
<!-- /cover -->

## 1. Oyunun adı ve genel tanıtımı

**Strawman**, birinci şahıs bakış açısıyla oynanan, hikâye odaklı bir psikolojik korku oyunudur. Oyuncu, yıllardır
boş duran bir çiftlik evine gönderilen dedektif Wayne'i yönetir. Çiftliği ve evi araştırır, ipuçlarını bir araya
getirir ve evin altındaki gizli odaya ulaşır.

Oyunun adı, çiftliğin tarlalarında duran korkuluklardan (İngilizcede *strawman*, "saman adam") gelir. Korkuluk
oyun boyunca hem gerçek bir nesne hem de bir semboldür: aile fotoğrafının arkasında "Korkuluk onu hep izliyor"
yazar, ahırda Wayne'e bakan bir korkuluk belirir, bodrumun anahtarı da bir korkuluğun cebindedir.

Oyun tek oturumda, yaklaşık 15–25 dakikada biter. Korku, ani çığlıklardan (jump scare) çok ortamdan, sesten ve
oyuncunun yavaş yavaş "burada bir terslik var" diye düşünmesinden gelir.

![Ana menü: radyo temalı menü, oyunun adı ve parazit efekti](img/menu.png)

## 2. Oyunun konusu, hikâyesi ve amacı

**Yıl 1999.** Dedektif Wayne, üç yıl önce eski dostu ve üstü Richard'ın kendisini sattığı bir olaydan sonra arşiv
odasına sürülmüştür. Bir gece, kendi adına gelen bir ihbar üzerine 1989'dan beri boş olan Miller çiftliğine
gönderilir. Elindeki notta tek bir cümle vardır: "Işıklar sönmeden gel." Wayne çiftliğe vardığında evin ışıkları
söner.

**Oyunun akışı dört bölümden oluşur:**

1. **Yolda (giriş sinematiği).** Wayne arabayla çiftliğe giderken Richard'la telefonda konuşur. Konuşma soğuk ve
   kırgındır. Oyuncu hikâyenin geçmişini bu konuşmadan öğrenir. Sinematik oyuncu isterse atlanabilir.
2. **Çiftlikte keşif.** Wayne ahırı, kulübeyi, tarlayı ve evi araştırır. Bulduğu notlar ve fotoğraflar, Miller
   ailesinden çok **Wayne'in kendi hayatını** anlatmaya başlar: haritadaki el yazısı ona tanıdık gelir, fotoğraftaki
   adamın ceketi kendi ceketinin aynısıdır, takvimde Richard'ın onu sattığı gün işaretlidir.
3. **Bodrum.** Eski kat planı, evde olmaması gereken bir alt katı gösterir. Kilerdeki raf itilir, bodruma inilir,
   kan izleri taş bir odaya götürür. Odada örtülü bir ceset vardır.
4. **Son (oyun sonu sinematiği).** Wayne Richard'ı arar ve cesedi bulduğunu söyler. Cesedin ceketi de Wayne'inkinin
   aynısıdır. Richard "Çık oradan. Hemen." der. Bir dolap Wayne'in üstüne devrilir, ekran kararır, Richard
   telefondan seslenmeye devam eder ama cevap alamaz.

**Dönemeç.** Bütün hikâye aslında Wayne'in zihninde geçer. Oyun bunu **hiçbir yerde açıkça söylemez**, yalnızca
sezdirir: ihbarın onun adına gelmesi, tanıdık el yazısı, aynı ceket, takvimdeki kendi tarihi, 1989'da boşaldığı
söylenen evde 1996 takvimi bulunması ve oyuncu ilerledikçe değişen ev. Hiçbiri tek başına "hepsi hayal" demez;
oyuncunun oyun bittiğinde parçaları kendisinin birleştirmesi amaçlanır.

**Oyuncunun amacı:** ihbarın sebebini bulmak. Pratikte bu, ipuçlarını takip ederek kilitli yerleri açmak ve
sonunda bodrumdaki odaya ulaşmaktır. Kazanma ya da kaybetme yoktur; oyun hikâyenin sonuna ulaşınca biter.

## 3. Hedef kitle ve oyun türü

- **Tür:** birinci şahıs, hikâye odaklı psikolojik korku / gerilim; keşif ve bulmaca ağırlıklı ("walking simulator"
  ile macera oyunu arasında).
- **Hedef kitle:** 16 yaş ve üstü; atmosferik korku, gizem ve hikâye sevenler. Hızlı refleks ya da dövüş
  gerektirmediği için korku türüne yeni başlayanlar da oynayabilir.
- **Oturum:** tek oturum, 15–25 dakika.
- **Platform:** PC (Windows), klavye ve fare.
- **Dil:** Türkçe ve İngilizce (menüden değiştirilebilir, altyazılı).
- **Esinlenilen hava:** düşmanla kovalamaca yerine ortamın ve hikâyenin korkuttuğu, sonu oyuncuyu düşündüren kısa
  anlatı oyunları.

## 4. Oynanış yapısı ve temel mekanikler

**Yapı.** Oyun bir giriş sinematiği, serbest keşif bölümü ve bir oyun sonu sinematiğinden oluşur. Keşif bölümü bir
**ilerleme zinciri** üzerine kuruludur: her adım bir sonraki adımın anahtarını, aletini ya da ipucunu verir.

![İlerleme zinciri: oyuncunun bodruma ulaşmak için izlediği yol](img/akis.svg)

**Temel mekanikler:**

- **Keşif ve etkileşim.** Oyuncu kapıları, çekmeceleri ve sürgülü kapıları açar, eşyaları alır. Bakılan nesnenin
  ne yapılabileceği ekranda kısa bir yazıyla görünür ("Kapıyı Aç", "İncele").
- **İpuçları.** Notlar, harita, fotoğraf, takvim, günlük ve kat planı incelenebilir. İnceleme ekranında kağıt
  katlanmış halden açılır, arkası çevrilebilir. Wayne her ipucu için kısa bir yorum yapar; yorum hem seslendirilir
  hem yazı olarak görünür.
- **Not defteri.** Bulunan ipuçları otomatik olarak Wayne'in not defterine eklenir. Oyuncu defteri istediği an
  açıp ipuçlarını tekrar okuyabilir. Defter açılırken kapağı açılır ve sesi duyulur.
- **Kilit ve anahtar.** Kilitli kapılar oyuncuya anahtarın nerede olabileceğine dair kısa bir mesaj verir. Beş
  anahtar zinciri ilerletir.
- **Kazı.** Kulübede bulunan kürekle, haritada işaretli yer kazılır; içinden bir teneke kutu çıkar.
- **İtilebilir raf.** Kilerdeki raf itilince bodruma inen gizli kapak ortaya çıkar.
- **Işık kaynakları.** Oyuncunun elinde bir el feneri ve bir çakmak vardır. Fenerin pili zamanla azalır; yedek pil
  bulunabilir. Çakmakla şömine yakılabilir.
- **Hareket.** Yürüme, koşma (dayanıklılık / stamina ile sınırlı), eğilme ve zıplama.
- **Gerilim olayları.** Ahıra girince yukarıdan adımlar duyulur, balyalar düşer ve samanlıktan Wayne'e bakan bir
  korkuluk belirip kaybolur; kulübenin kapısı oyuncunun arkasından kapanır. Bu anlarda oyuncunun kontrolü birkaç
  saniyeliğine alınır.
- **Değişen ev (tasarım).** Oyuncu ipucu buldukça ev ona bakmadığı anlarda küçük değişiklikler gösterecek şekilde
  tasarlanmıştır (aralanan kapı, kendi kendine sallanan sandalye, ters dönen çerçeve). Değişiklikler hiçbir zaman
  yolu kapatmaz.
- **Ölüm ve düşman yok.** Oyuncu ölmez, kovalanmaz. Korku tamamen atmosfer, ses ve hikâyeden gelir.

## 5. Kontrol şeması

| Tuş | İşlev |
|---|---|
| W A S D | yürüme |
| Fare | etrafa bakma (hassasiyet ve dikey ters çevirme ayarlanabilir) |
| Sol Shift (basılı) | koşma (stamina harcar) |
| Sol Ctrl (basılı) | eğilme |
| Space | zıplama |
| E | etkileşim: aç / kapat / al / incele / otur |
| F | el fenerini aç / kapat |
| 1 / 2 ya da fare tekerleği | el feneri ile çakmak arasında geçiş |
| Tab ya da J | not defterini aç / kapat |
| W / S (defterde) | ipuçları arasında gezinme |
| R (ipucu ekranında) | kağıdı çevirme |
| E, Esc ya da sağ tık (ipucu ekranında) | kağıdı kapatma |
| Esc | duraklatma menüsü / geri |
| Space, Enter ya da Esc (basılı tutma) | sinematiği atlama |
| W / S, Enter, Esc (menülerde) | seçim, onay, geri; fareyle de kullanılabilir |

## 6. Karakter, mekân ve nesne tasarımları

### Karakterler

| Karakter | Rolü | Tasarım notu |
|---|---|---|
| **Wayne** | oyuncunun yönettiği dedektif | yalnızca elleri ve sesi görünür; ceketi hikâyenin anahtarıdır (fotoğraftaki adamın ve cesedin ceketiyle aynı) |
| **Richard** | Wayne'in eski dostu ve üstü | hiç görünmez, yalnızca telefondaki sesiyle vardır; oyunun başını ve sonunu bağlar |
| **Miller ailesi** | evin eski sahipleri | hiç görünmezler; notlar, fotoğraf ve günlük üzerinden anlatılırlar |
| **Korkuluk** | tarlalardaki saman adam | oyunun simgesi; fotoğrafta, ahırda ve bodrum anahtarında karşımıza çıkar |
| **Ceset** | bodrumdaki taş odada | yüzü hiç görünmez; oyuncunun "bu ben miyim?" diye düşünmesi için tasarlandı |

### Mekânlar

- **Yol ve tünel** (giriş sinematiği): gece, sokak lambaları, karşıdan gelen arabalar; araba içinden görülür.
- **Çiftlik ve tarlalar:** geniş, karanlık, rüzgârlı; korkuluklar, kuyu, kazı yeri, posta kutusu.
- **Ahır:** samanlık katı, balyalar, hayvanlar; oyunun ilk gerilim anı burada.
- **Kulübe:** alet deposu; kürek, harita ve pil burada.
- **Ev:** iki katlı eski bir çiftlik evi; kiler, yatak odası, çalışma odası, şömine, sallanan sandalye. Işıklar
  oyunun başında söner.
- **Bodrum ve taş oda:** kat planında bile olmaması gereken alt kat; kan izleri, devrilen dolap, örtülü ceset.

![Giriş sinematiği: Wayne çiftliğe giderken](img/sinematik.png)

![Çiftlik: oyuncuya kontrol geçtikten sonra](img/ciftlik.png)

![Evin içi](img/ev.png)

![Bodrum](img/bodrum.png)

### Binaların dış görünümü

Çiftlikteki yapılar dışarıdan aşağıdaki gibi görünür. Oyun gece geçtiği için bu görüntüler, tasarımın seçilebilmesi
amacıyla oyundakinden biraz daha aydınlık çekildi.

![Ev: ön veranda ve yan cephe](img/binalar/ev.jpg)

![Ev: arka cephe ve çatı](img/binalar/ev2.jpg)

![Ahır: ön cephe ve sürgülü kapılar](img/binalar/ahir.jpg)

![Ahır: arkasında silo](img/binalar/ahir2.jpg)

![Kulübe (alet deposu)](img/binalar/kulube.jpg)

![Kuyu](img/binalar/kuyu.jpg)

![Yel değirmeni](img/binalar/degirmen.jpg)

![Silo](img/binalar/silo.jpg)

### Nesneler

| Nesne | Ne işe yarar |
|---|---|
| Posta kutusundaki not | yedek anahtarlara ve ahıra yönlendirir |
| Tarla haritası | kuyunun doğusunda kırmızı bir çarpı gösterir; el yazısı Wayne'e tanıdık gelir |
| Yırtık not | kuyunun doğusunda bir şey gömülü olduğunu söyler |
| Aile fotoğrafı | bir adamın yüzü kazınmış; arkasında "Korkuluk onu hep izliyor" yazar |
| Duvar takvimi (Ekim 1996) | 17 Ekim işaretli: Richard'ın Wayne'i sattığı gün |
| Son günlük sayfası | "Onu götürdüğümüz gece yağmur yağıyordu." |
| Eski kat planı | mutfağın ve kilerin altında bir oda gösterir |
| Anahtarlar (5 adet) | kulübe, arka kapı, yatak odası, çalışma odası, bodrum; zinciri ilerletir |
| Kürek | kazı yerini kazmak için |
| Pil | el fenerini doldurur |
| El feneri ve çakmak | ışık kaynakları |
| Çekmeceler, camlar, sallanan sandalye, şömine | dünyayı canlı ve inandırıcı yapan etkileşimli eşyalar |

## 7. UI/UX tasarımı

**Tasarım dili.** Arayüz eski bir **radyo** fikri üzerine kurulu: yazı tabanlı menü, köşede değişen bir frekans
göstergesi (MHz), ekranın üstünde hafif bir parazit dokusu ve seçim yapınca radyo klikleri. Yazı tipi daktilo
havası veren Courier Prime. Renkler siyah, gri ve kirli beyaz. Arayüz oyunun 1999 atmosferini bozmamak için sade
tutuldu.

- **Ana menü:** oyunun adı, Başla / Ayarlar / Çık. Başla'ya basınca parazit yoğunlaşır, ekran kararır ve giriş
  sinematiği başlar. Arkada menü müziği çalar.
- **Ayarlar:** fare hassasiyeti, dikey bakışı ters çevirme, ana ses, müzik, efekt sesi, parlaklık, tam ekran,
  altyazı ve dil (Türkçe / English). Ayarlar kaydedilir ve hem ana menüden hem oyun içinden açılır.
- **Duraklatma menüsü:** Esc ile açılır; oyun durur, ekran iri pikselli bir "radyo görüntüsüne" döner. Devam /
  Ayarlar / Ana Menü / Çık. Ana Menü ve Çık, ilerlemenin kaybolacağını söyleyen bir onay ister.
- **Oyun içi arayüz (HUD):** neredeyse yok. Yalnızca bakılan nesnenin işlevi ve kısa bildirimler ("Kilitli",
  "Yedek pil alındı") görünür. Böylece ekran oyuncunun dikkatini dağıtmaz.
- **İpucu okuma ekranı:** kağıt katlanmış halden açılır, kağıt sesi duyulur, arkası çevrilebilir.
- **Not defteri:** deri kaplı bir defter; açılırken kapağı döner. Sol sayfada bulunan ipuçlarının listesi ve sayacı
  ("Bulunan: 3 / 7"), sağ sayfada seçili ipucunun fotoğrafı ve metni.
- **Altyazılar:** sinematik konuşmaları ve Wayne'in yorumları için; ayarlardan kapatılabilir.
- **Jenerik:** oyun bittikten sonra ana menüyle aynı görünümde; ardından oyun ana menüye döner.

**Kullanılabilirlik kararları.** Bütün menüler hem klavyeyle hem fareyle kullanılabilir. Kilitli kapılar oyuncuyu
anahtarın yerine yönlendiren cümleler söyler. Sinematikler basılı tutarak atlanabilir, yanlışlıkla atlanmaz.
Onay pencerelerinde varsayılan seçim "Hayır"dır.

![Ayarlar paneli](img/ayarlar.png)

![İpucu okuma ekranı](img/ipucu.png)

![Not defteri](img/defter.png)

## 8. Ses tasarımı yaklaşımı ve kullanılan ses öğeleri

### 8.1 Yaklaşım

Strawman'de korkunun büyük kısmını ses taşır. Oyun gece geçer ve görüntü çoğu zaman karanlıktır; oyuncu çevreyi
gözünden çok kulağıyla algılar. Ses tasarımında beş ilke izlendi:

- **Önce dünyanın kendi sesi.** Seslerin neredeyse tamamı oyun dünyasının içinden gelir (adımlar, rüzgâr, kapılar,
  telefon). Müzik yalnızca üç yerde kullanılır; böylece çaldığı an anlam kazanır.
- **Görmeden duymak.** "Biri var" duygusu görüntüyle değil sesle verilir: ahırda kimse görünmez, yalnızca
  samanlıkta oyuncuyla birlikte ilerleyen adımlar duyulur.
- **Sessizlik bir araçtır.** En güçlü anlar seslerin kesildiği anlardır: ahır olayından önceki iki saniyelik
  sessizlik ve oyun sonunda Richard "Çık oradan" dedikten sonra her şeyin susması.
- **Dönem dokusu.** Hikâye 1999'da geçer. Telefon konuşmaları gerçek bir cep telefonu kodeğinden geçirildi; menü
  bir radyo gibi ses verir (istasyon arama, klik, parazit).
- **Ses aynı zamanda geri bildirimdir.** Kilitli kapı, anahtar alma, kilit açma ve kağıt sesleri oyuncuya ne olduğunu
  ekrana bakmadan anlatır.

### 8.2 Kullanılan ses öğeleri

| Grup | İçerik | Varyasyon / not |
|---|---|---|
| Ayak sesleri | dışarıda bot sesi, ev içinde ahşap zemin | 15 + 22 kayıt; her adımda rastgele biri seçilir, aynı ses art arda tekrarlanmaz |
| Kapı, çekmece, raf | kapı açma/kapama, çekmece açma/kapama, rafın yerde sürtünmesi | evdeki 58 çekmece ve bütün kapılar aynı seti paylaşır |
| Kilit ve eşya | kilit açma, kilitli kapı, anahtar alma (3), eşya alma | kilitli kapı sesi oyuncuya "anahtar lazım" der |
| Kağıt ve defter | kağıt alma (7), kat yeri çıtırtısı, çevirme, bırakma; not defteri açma/kapama | ipucu ekranının ve defterin animasyonuyla eşzamanlı |
| Işık | fener tıkı; çakmak kapağı, çakma, alev; şömine | — |
| Korku | uzaktan uğultular, ani kısa sesler, rüzgârın bir şeyi çarpması, hışırtı, balya düşmesi (3), kalp atışı, dolap gıcırtısı ve düşüşü, kulak çınlaması | dışarıda rastgele aralıklarla ve belirli noktalarda bir kez çalar |
| Ortam | rüzgâr, cırcır böcekleri, kargalar, inek, tavuk, çeşme, uzaktan köpek | döngüler iki kaynakla çapraz geçişli çalınır, döngü noktası duyulmaz |
| Araç (giriş sinematiği) | araç içi yol sesi, motor, vites, el freni, kontak, kapı, motor soğurken tıkırtılar, geçen arabalar | sinematiğin zaman çizelgesine yerleştirildi |
| Konuşma | giriş sinematiği (22 replik), oyun sonu (7 replik), ipucu yorumları (7), ahırdaki fısıltı | İngilizce seslendirme, Türkçe / İngilizce altyazı |
| Müzik | ana menü, ceset odası, jenerik | 3 parça |
| Arayüz | radyo istasyon arama (üzerine gelince), klik (seçince), parazit dalgası (oyuna geçişte) | menünün radyo temasının parçası |

**Kaynaklar.** Oyun içi efektlerin büyük kısmı ekibin ses sorumlusu Berke Ayhan tarafından hazırlandı (ayak, kapı,
çekmece, kilit, anahtar, kağıt, çakmak, korku ve eşya sesleri). Sinematik ve ortam seslerinin bir kısmı telifsiz
kütüphanelerden (Freesound, Pixabay) alınıp işlendi. Konuşmalar yapay zekâ seslendirmesiyle (ElevenLabs) üretildi.

### 8.3 Seslendirme ve konuşma efektleri

Karakterlerin sesi oyun boyunca aynıdır. Konuşmalar "temiz" kaydedildikten sonra, sahnenin geçtiği yere göre
efekt zincirinden geçirildi:

| Kim / nerede | İşlem | Amacı |
|---|---|---|
| Richard, telefonda | 300–3400 Hz bant, gerçek telefon kodeği (AMR-NB), hafif hat cızırtısı | gerçek bir 1999 telefon görüşmesi |
| Richard, Wayne köye yaklaşırken | kodek kalitesi 12.2 → 10.2 → 7.95 kbit/s düşer, 65 ms'lik kopmalar ve dijital çıtırtılar başlar | Wayne yalnızlaşıyor, dünyayla bağı zayıflıyor |
| Wayne, arabada | küçük kabin yankısı (4–23 ms erken yansımalar) | kapalı, dar araç içi |
| Wayne, bodrumda | kısa, sert taş oda yankısı | yeraltında, taş duvarlar arasında |
| Richard, son sahnede | telefon yerde ve dolabın altında: ek olarak 1500 Hz alçak geçiren filtre | boğuk, ulaşılamayan bir ses |
| Wayne'in ipucu yorumları | kuru, yakın; telefon konuşmasından ~1 dB alçak | iç ses gibi |

Seslendirme iki dilde de İngilizcedir; Türkçe seçildiğinde altyazılar Türkçe çeviridir. Altyazılar ayarlardan
kapatılabilir.

### 8.4 Ses işleme ve seviye ayarı

- Bütün dosyalar ölçülerek ayarlandı: algılanan ses yüksekliği (LUFS) ve gerçek tepe seviyesi (true peak).
  Efektler için hedef yaklaşık −20…−30 LUFS ve en fazla −1 dBTP; ipucu yorumları −19 LUFS.
- Dış kaynaklı sesler kesildi (ölü sessizlikler atıldı), tek kanala (mono) indirildi ve seviyesi oyundaki benzer
  seslere eşitlendi. Örneğin not defteri açma sesi kaynağında çok kısık olduğu için 21 dB yükseltildi.
- Kağıt seslerinin tepesi −6 dBFS civarında tutuldu, çünkü Wayne'in ipucu yorumuyla aynı anda çalıyor ve onu
  bastırmamalı.
- Ahırda üç balya 0.12 saniye arayla düşer; sesleri üst üste binip kırpılmasın diye seviyeleri kademeli kısıldı
  (ilk balya en yüksek).
- Bütün replikler, arkadaki yol ve motor sesinin en az 7.5 dB üstünde kalacak şekilde karıştırıldı.

### 8.5 Oyun içindeki ses yapısı

**Mikser.** Bütün sesler altı kanallı bir mikserden geçer:

| Kanal | Varsayılan seviye | Ne çalar |
|---|---|---|
| Master | 1.00 | hepsi |
| Music | 1.00 | menü, ceset odası ve jenerik müzikleri |
| SFX | 0.30 | oyun içi efektler |
| Cinematic | 0.40 | sinematiklerin sesleri, konuşmalar |
| Ambience | 0.40 | rüzgâr, böcekler, kargalar |
| UI | 1.00 | menü sesleri |

- **Oyuncu ayarları:** ayarlarda Ses, Müzik ve Efekt kaydırıcıları var. Oyuncunun ayarı kanal seviyeleriyle çarpılır;
  hiçbir ayara dokunmayan oyuncu karışımı tasarlandığı gibi duyar.
- **Otomatik kısma (ducking):** sinematikte biri konuşurken sürüş, motor, soğuma tıkırtısı ve geçen arabalar yarıya
  (−6 dB) iner, konuşma bitince 0.8 saniyede geri gelir.
- **Mesafe ve duvarlar:** dünyadaki 3D sesler belirli bir mesafede tamamen susar (örneğin inek 60 m, tavuk 30 m).
  Ses kaynağıyla oyuncu farklı kapalı alanlardaysa ses kısılır ve boğuklaşır, duvar arkasından geliyormuş gibi olur.
- **Kapalı alanlar:** eve, ahıra, kulübeye ya da bodruma girince odanın yankısı duyulur, dışarıdaki rüzgâr ve
  böcek sesleri kısılıp boğuklaşır. Oyuncu içeride olduğunu sesten anlar.
- **Zemine göre adım:** ayak sesi dışarıda bot, evin içinde ahşap zemin setinden çalar.
- **Korku atmosferi:** oyuncu dışarıdayken arada bir etrafından rastgele kısa bir korku sesi gelir; ahıra yaklaşmak
  gibi belirli noktalarda bir kez çalan sesler vardır.

### 8.6 Müziklerin yapımı (FL Studio)

Oyundaki üç müzik (ana menü, ceset odası, jenerik) FL Studio 2026'da kuruldu. Her parçada aynı yol izlendi:

1. Önce elimizdeki taslak kayıt analiz edildi: tempo, ölçü, hangi notaların çaldığı, frekans dağılımı ve ortalama ses
   seviyesi çıkarıldı.
2. Bu notalardan bir MIDI dosyası üretildi ve FL Studio'ya aktarıldı (her partisyon ayrı bir kanala ve mikser
   girişine).
3. Her kanala FLEX'in General MIDI kütüphanesinden bir enstrüman seçildi; gerekiyorsa EQ ve tremolo ayarlandı.
4. Master kanala Fruity Reeverb 2 eklendi (oda büyüklüğüne göre farklı preset).
5. WAV, MP3 ve OGG olarak dışa aktarıldı; ortalama seviye (RMS) taslakla eşleşene kadar master seviyesi düşürülüp
   yeniden aktarıldı.

| Parça | Tempo / ölçü | Kanallar ve enstrümanlar | Yankı | Süre | Master |
|---|---|---|---|---|---|
| Ana menü | 96 BPM, 4/4 | Sub E1 (Sine Wave, tek E1 pedalı), Cluster Pad (Warm Pad, tremolo %13), High Pair (Bowed Glass) | Cathedral | 77 sn | −14 dB |
| Ceset odası | 57 BPM, 4/4 | Sub A ve Sub B (iki Sine Wave, aralarında +47 cent fark), Heartbeat (Taiko), Glass (Crystal) | Large Hall | 64 sn | −11,5 dB |
| Jenerik | 76 BPM, 3/4 | Piano Figure (Acoustic Piano, tizi kısık), Low Pad (Warm Pad, tremolo %13), High Cluster (Bowed Glass) | Cathedral | 68 sn | −17,8 dB |

- **Ana menü:** altta tek bir E1 pedalı, üstünde her bar değişen yarım ses kümeleri (C#–D–D# ↔ A#–B–C); yaklaşık her
  22 saniyede bir E–F sürtünmesi ve aralıklarla giren ince bir C#–D ikilisi. Rahatsız edici ama sakin bir bekleme hissi.
- **Ceset odası:** iki sinüs dalgası arasındaki küçük perde farkı saniyede yaklaşık bir kez "dalgalanan" bir uğultu
  yaratır. Üstünde her ~2 saniyede bir "lub-dub" kalp atışı ve çok kısık bir cam tınısı vardır. Oyuncunun kendi
  nabzını duyuyormuş gibi hissetmesi amaçlandı.
- **Jenerik:** her bar tekrar eden üç notalı (G–E–F/D) boğuk bir piyano figürü, altında yavaş dalgalanan bir ped.
  Parça bilerek çok kısıktır (ortalama −32 dB); hikâye bittikten sonra düşünmeye alan bırakır.

**Ana menü teması**

![MIDI dosyasının içe aktarma ayarları](img/muzik/menu/01_midi_import_ayarlari.jpg)

![Oluşan üç kanal ve mikser girişleri](img/muzik/menu/02_kanallar_ve_mixer.jpg)

![Cluster Pad: yarım ses kümeleri (piano roll)](img/muzik/menu/03_piano_roll_cluster_pad.jpg)

![Sub E1: Sine Wave](img/muzik/menu/04_sub_e1_sine_wave.jpg)

![Cluster Pad: Warm Pad, tremolo %13](img/muzik/menu/05_cluster_pad_warm_pad_tremolo.jpg)

![High Pair: Bowed Glass](img/muzik/menu/06_high_pair_bowed_glass.jpg)

![Master: Fruity Reeverb 2, Cathedral](img/muzik/menu/07_master_reeverb2_cathedral.jpg)

![Dışa aktarma: WAV + MP3 + OGG](img/muzik/menu/08_export_wav_mp3_ogg.jpg)

![Çalarken mikser](img/muzik/menu/09_calarken_mixer.jpg)

![Master seviyesi −14 dB](img/muzik/menu/10_master_volume_eksi14dB.jpg)

**Ceset odası**

![MIDI dosyasının içe aktarma ayarları](img/muzik/ceset/01_midi_import_ayarlari.jpg)

![Oluşan dört kanal: Sub A, Sub B, Heartbeat, Glass](img/muzik/ceset/02_kanallar_import_sonrasi.jpg)

![Sub A: Sine Wave, C#1](img/muzik/ceset/03_sub_a_sine_wave.jpg)

![Sub B: Sine Wave, perde +47 cent](img/muzik/ceset/04_sub_b_pitch_plus47cent.jpg)

![Heartbeat: Taiko](img/muzik/ceset/05_heartbeat_taiko.jpg)

![Glass: Crystal](img/muzik/ceset/06_glass_crystal.jpg)

![Master: Fruity Reeverb 2, Large Hall](img/muzik/ceset/07_master_reeverb2_large_hall.jpg)

![Çalarken mikser](img/muzik/ceset/08_calarken_mixer.jpg)

![Dışa aktarma: WAV + MP3 + OGG](img/muzik/ceset/09_export_wav_mp3_ogg.jpg)

![Master seviyesi −11,5 dB (ilk kayıt kırpılıyordu)](img/muzik/ceset/10_master_volume_eksi11.5dB.jpg)

![Heartbeat piano roll: "lub-dub" vuruşları ve velocity farkları](img/muzik/ceset/11_piano_roll_heartbeat.jpg)

**Jenerik**

![MIDI dosyasının içe aktarma ayarları](img/muzik/jenerik/01_midi_import_ayarlari.jpg)

![Oluşan üç kanal: Piano Figure, Low Pad, High Cluster](img/muzik/jenerik/02_kanallar_import_sonrasi.jpg)

![Piano Figure: Acoustic Piano, EQ Hi en düşükte](img/muzik/jenerik/03_piano_figure_acoustic_piano_eq_hi_kisik.jpg)

![Low Pad: Warm Pad, tremolo %13](img/muzik/jenerik/04_low_pad_warm_pad_tremolo.jpg)

![High Cluster: Bowed Glass](img/muzik/jenerik/05_high_cluster_bowed_glass.jpg)

![Master: Fruity Reeverb 2, Cathedral](img/muzik/jenerik/06_master_reeverb2_cathedral.jpg)

![Çalarken mikser](img/muzik/jenerik/07_calarken_mixer.jpg)

![Dışa aktarma: WAV + MP3 + OGG](img/muzik/jenerik/08_export_wav_mp3_ogg.jpg)

![Master seviyesi −17,8 dB](img/muzik/jenerik/09_master_volume_eksi17.8dB.jpg)

![Piano Figure piano roll: G–E–F/D figürü](img/muzik/jenerik/10_piano_roll_piano_figure.jpg)

## 9. Müzik, efekt ve ortam seslerinin kullanım amaçları

| Ses grubu | Amacı |
|---|---|
| Menü müziği | oyuncuyu oyuna başlamadan havaya sokmak; Başla'ya basınca parazitle birlikte söner |
| Ceset odası müziği | taş odanın kapısı açıldığında başlar; oyunun doruk noktasını işaretler, konuşma sırasında kısılır |
| Jenerik müziği | hikâye bittikten sonra oyuncuya düşünecek zaman tanır |
| Ortam sesleri | dünyanın boş ve ıssız olduğunu hissettirmek; kapalı mekâna girince kısılarak "içerideyim" hissi vermek |
| Ayak sesleri | oyuncunun kendi varlığını ve zeminin farkını hissettirmek; ahırda başkasının adımları gerilim yaratır |
| Etkileşim sesleri | yapılan işin geri bildirimi; dünyayı somut ve inandırıcı yapar |
| Korku sesleri | ani ama ölçülü korku anları; "bir şey var" duygusu |
| Sessizlik | gerilimin doruğu; oyun sonunda her şeyin kesilmesi dönemecin hissedildiği an |
| Konuşmalar ve iç ses | hikâyeyi anlatmak, Wayne'in ruh halini ve ipuçlarının ona dokunan tarafını göstermek |
| Arayüz sesleri | menünün radyo temasını tamamlamak |

### 9.1 Sesle kurulan sahneler

**Giriş sinematiği (129.5 sn).** İlk saniyelerde ekran simsiyahtır; oyuncu yalnızca araba içi yol sesini ve çalan
telefonu duyar. Konuşma karanlıkta başlar, görüntü sonra açılır. Wayne köye yaklaştıkça Richard'ın sesi bozulur ve
kopmaya başlar. Araba durup kontak kapanınca motor susar; geriye yalnızca motorun soğurken çıkardığı tıkırtılar ve
telefonun son cümleleri kalır. Bu sessizlik, oyuncuyu çiftliğin ıssızlığına hazırlar.

**Ahır olayı.** Oyuncu ahıra girince samanlıktan yavaş, ağır adımlar duyulur; adımlar oyuncuyla birlikte ilerler.
Bu sırada derin bir uğultu yavaşça yükselir. En az sekiz saniyelik bekleyişten sonra uğultu birden kesilir; iki
saniye yalnızca kısık bir kalp atışı duyulur. Ardından tahta gıcırdar, balyalar düşer, kalp atışı yükselir;
samanlıkta korkuluk belirirken kalın bir vurgu sesi çalar ve yukarıda biri hızla uzaklaşır. Wayne fısıldar:
"...Kim var orada?" Kamera iki saniyeden uzun bir süre korkulukta kalır. Korkuluk, oyuncu bakmadığı an kaybolur;
sonraki yarım dakikada samanlıktan tek tük gıcırtılar gelir.

**Oyun sonu sinematiği (42.6 sn).**

| Zaman (sn) | Ses | Etkisi |
|---|---|---|
| 0.3 | telefonun çalma sesi | Wayne, Richard'ı arıyor |
| 3.0–29.9 | konuşma; ceset odası müziği kısılır | oyuncu cesede yaklaşırken hikâye toparlanır |
| 30.1 | müzik ve ortam tamamen susar; yalnızca açık hattın cızırtısı kalır | "Çık oradan. Hemen." sonrası boşluk |
| 32.1 | Richard, kısık: "Wayne?" | — |
| 33.0 | dolap gıcırtısı | tehlike sesle gelir, görüntüden önce |
| 34.9 | çarpma, ekran kararır | — |
| 35.0 | kulak çınlaması | darbenin öznel etkisi |
| 36.5–41.1 | Richard yerdeki telefondan boğuk sesle seslenir | cevap gelmez |
| 42.6 | jenerik müziği | — |

**Menü.** Menüde bir seçeneğin üzerine gelince radyo istasyon arama sesi, seçince klik duyulur. Başla'ya basınca
parazit dalgası yükselir, menü müziği söner ve oyun karanlıktan, yol sesiyle başlar.

## 10. Teknik altyapı ve kullanılan yazılımlar

| Alan | Kullanılan |
|---|---|
| Oyun motoru | Unity 6 (6000.5), Universal Render Pipeline (URP) |
| Programlama | C# |
| Sinematikler | Unity Timeline; sinematikler elle değil, editör script'leriyle (builder) kuruldu |
| Arayüz | Unity UI (uGUI), Courier Prime yazı tipi |
| Level ve modelleme | Unity Terrain, ProBuilder, Blender |
| Ses | Unity Audio Mixer; ses düzenleme için Audacity / ffmpeg; müzik için FL Studio 2026; seslendirme için ElevenLabs |
| Lokalizasyon | Türkçe / İngilizce metin tablosu; menüden anlık dil değişimi |
| Test | Unity Test Framework (NUnit); 180'den fazla otomatik test |
| Sürüm kontrolü | Git ve GitHub |
| Yardımcı araçlar | Claude Code (yapay zekâ destekli kodlama asistanı), Visual Studio / Rider |

**Mimariden notlar:**

- Kod, işlevlere göre klasörlenmiştir: oyuncu (hareket, fener, stamina), etkileşim (kapı, çekmece, cam), oynanış
  (ipucu, anahtar, kazı, raf, ilerleme), sinematik, ses ve arayüz.
- Zamanlamalar ve kararlar (not defterinin açılma eğrisi, ahır olayının akışı, ses kısma) Unity'den bağımsız küçük
  sınıflarda tutuldu; böylece otomatik testlerle doğrulanabildi.
- Sinematikler editör script'leriyle kurulduğu için level değiştiğinde tek tıkla yeniden kurulabiliyor.
- Ayarlar (ses, parlaklık, dil vb.) bilgisayarda saklanır ve oyun her açıldığında geri yüklenir.

## 11. Grup üyeleri ve görev dağılımları

Ekip adı: **2(B+K)**

| Üye | Görevler |
|---|---|
| Mustafa Kerem Göceli | giriş ve oyun sonu sinematikleri, ses sisteminin oyuna bağlanması, menüler ve ayarlar, ipucu ve not defteri ekranları, lokalizasyon, otomatik testler |
| Abdullah Kerem Güvenli | level tasarımı, terrain, ev ve bodrum, ipuçlarının yerleşimi ve metinleri, ilk arayüz ve duraklatma menüsü |
| Berke Emre Yüksel | karakter kontrolcüsü ve stamina, kapı ve çekmece etkileşimleri, hayvanlar, şömine, çakmak ve el feneri |
| Berke Ayhan | ses efektleri: ayak, kapı, kilit, anahtar, kağıt, korku ve eşya sesleri |

## 12. Dört haftalık iş akış planı

Proje 9 Ekim – 7 Aralık 2026 arasında yürütüldü. Çalışma, git geçmişindeki yoğun dönemlere göre dört haftalık
evreye ayrılmıştır.

| Hafta | Tarih | Odak | Yapılanlar |
|---|---|---|---|
| 1. hafta | 9–19 Ekim | Temel ve prototip | proje kurulumu ve gökyüzü; karakter kontrolcüsü, stamina, imleç ve Esc; arazi (terrain); ana ev modeli, ilk level tasarımı ve evin dokuları |
| 2. hafta | 10–20 Kasım | Level ve etkileşimler | level tasarımının sürmesi; yürüme, kapılar ve çekmeceler; el feneri; ipucu ve not defteri sistemi; giriş sinematiğinin ilk sürümü (araba, fener, eller) ve ilk sesleri |
| 3. hafta | 21–29 Kasım | Hikâye ve sinematikler | bodrum katı; oyun sonu sinematiği; giriş sinematiğinin diyalogları ve sesleri; inekler, tavuklar, şelale ve sallanan koltuk; arayüz ve Esc menüsü; ahır gerilim sahnesi; ana menü müziği |
| 4. hafta | 1–7 Aralık | Ses, dil ve cila | stamina düzeltmeleri; şömine, çakmak ve el feneri; ses efektleri (adım, anahtar, kilit, kağıt, korku sesleri, ev içi ayak sesleri, eşya sesleri); Türkçe / İngilizce dil desteği; ayarlar paneli; not defteri animasyonu; onaylı menüler; testler ve hata düzeltmeleri |

20 Ekim – 9 Kasım arasında depoya kayıtlı bir çalışma yoktur; bu nedenle ilk hafta ile ikinci hafta arasında
yaklaşık üç haftalık bir ara bulunmaktadır.

## 13. Süreç Değerlendirmesi

**İyi gidenler**

- Görevler kişilerin güçlü olduğu alanlara göre ayrıldı (level, oynanış, ses, sinematik ve arayüz); herkes kendi
  alanında ilerleyebildi.
- Alanlar arasındaki iletişim yazılı notlarla yürütüldü: level ve ses sorumlularına, yapılan değişiklikleri ve
  onlardan istenenleri anlatan düzenli notlar hazırlandı.
- Sinematiklerin editör script'leriyle kurulması, level değiştikçe sinematiğin bozulmasını önledi.
- Otomatik testler, sona doğru yapılan değişikliklerin eski özellikleri bozmadığını gösterdi.
- Oyun baştan sona oynanarak bir inceleme yapıldı; eksikler önceliklendirildi ve büyük kısmı giderildi (ses
  efektleri, dil desteği, ana menüye dönüş).

**Zorlayanlar**

- Aynı Unity sahnesinde birden fazla kişinin çalışması git'te çakışmalara yol açtı.
- Harita büyük olduğu için oyuncu bazı yerlerde uzun ve boş yürüyüşler yapıyor; bunu gerilim olaylarıyla doldurmak
  gerekti.
- Ses efektleri projenin sonlarına doğru geldiği için ses kontrolü ve karışım kısa bir sürede yapıldı.

**Gelecek çalışmalar**

- Kayıt ve kontrol noktası sistemi (şu an oyun tek oturumda oynanıyor).
- Envanter ekranı.
- Değişen ev ve yeni gerilim olaylarının tamamlanması.
- Hikâyenin devamı: Wayne'in hikâyesinin bir hastanede sürdüğü ikinci bir bölüm fikri.

**Öğrendiklerimiz**

- Korku oyununda gerilimin büyük kısmını sesin taşıdığını gördük. Oyuncunun görmediği bir şeyi duyması, ekranda
  gösterilen her şeyden daha etkili oldu; bu yüzden ahır ve bodrum sahnelerini önce sesle kurduk.
- Ses dosyalarının oyuna doğrudan konamayacağını öğrendik. Her dosyanın ses seviyesi (LUFS) ve tepe değeri ölçülüp
  aynı düzeye getirilmeli; konuşma sırasında müzik ve ortam sesi kısılmalı (ducking); kanallar mikser üzerinden
  ayrı ayrı ayarlanabilmeli.
- Unity'de Timeline ile sinematik kurmayı ve bu sinematikleri editör script'leriyle yeniden üretilebilir hale
  getirmeyi öğrendik.
- Ekip içinde yazılı notların sözlü anlaşmadan daha güvenilir olduğunu gördük. Kimin hangi dosyadan sorumlu olduğu
  baştan belli olunca birbirimizin işini bozmadan ilerleyebildik.
- Oyunu başkasına oynatmak, kendi oynadığımızda fark etmediğimiz sorunları gösterdi: uzun yürüyüşler, kaçırılan
  ipuçları ve yönlendirme eksikleri ancak bu şekilde ortaya çıktı.
- Oyun mantığını Unity'den bağımsız küçük parçalara ayırınca bu parçaları otomatik testlerle denetleyebildik.

**Baştan yapsaydık farklı yapacaklarımız**

- Sahneyi en başta prefab'lara ve ayrı sahnelere bölerdik; böylece aynı dosya üzerinde çalışırken git
  çakışmaları yaşanmazdı.
- Sesi projenin sonuna bırakmaz, ilk haftadan geçici seslerle başlardık. Karışımı da oyunla birlikte, adım adım
  yapardık.
- İlk oynanabilir sürümü daha erken çıkarır ve oyunu her hafta birilerine oynatırdık.
- Haritayı daha küçük ve daha yoğun tutardık; boş yürüyüşleri sonradan doldurmak yerine baştan önlerdik.
- Hikâyenin tarihlerini, karakterlerini ve ipucu metinlerini yazmaya başlamadan önce tek bir belgede
  netleştirirdik; sonradan ortaya çıkan tutarsızlıkları düzeltmek zaman aldı.
- Kayıt sistemi ve envanter gibi oyunun her yerine dokunan sistemleri en baştan planlardık.

## 14. Teslim ve Sınav Koşulları

**Teslim edilenler**

| Teslim | Açıklama |
|---|---|
| Oyun tasarım dokümanı | Bu doküman (PDF). |
| Oyunun Windows sürümü | Unity'den alınan 64 bit Windows derlemesi (STRAWMAN, sürüm 0.1.0). Klasör açılıp `STRAWMAN.exe` çalıştırılır; kurulum gerekmez. |
| Proje dosyaları | GitHub deposu: https://github.com/Mozzie-exe/ProjectM. Proje Unity 6000.5.2f1 (Unity 6.5) ve URP ile açılır. |

**Oynama koşulları**

- Windows 10 / 11, 64 bit.
- Kulaklıkla oynanması önerilir. Oyunun gerilimi büyük ölçüde sese ve seslerin yönüne dayanır.
- Oyun tek oturumda, yaklaşık 15–25 dakikada biter. Kayıt sistemi olmadığı için oyun kapatılırsa baştan başlar.
- Dil (Türkçe / İngilizce), altyazı, ses seviyeleri (genel, müzik, efekt), fare hassasiyeti, parlaklık ve tam ekran
  ana menüdeki Ayarlar bölümünden değiştirilebilir.

**Sınavda gösterim**

Sınavda oyun baştan sona oynanarak gösterilir. Ses tasarımı açısından özellikle şu bölümler öne çıkarılır:

1. Ana menü: radyo paraziti ve menü müziği.
2. Giriş sinematiği: telefon konuşması, araba ve yol sesi, konuşma sırasında kısılan ortam sesi.
3. Çiftlik ve ev: ortam sesleri, zemine göre değişen ayak sesleri, ev içi ses bölgeleri.
4. Ahır gerilim sahnesi: sesle kurulan korku anı.
5. Bodrum ve oyun sonu sinematiği.
6. Ayarlar paneli: genel ses, müzik ve efekt seviyelerinin ayrı ayrı ayarlanması, altyazı seçeneği.

Her üyenin katkısı 11. bölümde ve projenin git geçmişinde görülebilir.

<!-- cover -->
STRAWMAN
Oyun Tasarım Dokümanı (GDD)
Ekip: 2(B+K)
Üyeler: [doldurulacak]
Ders: [doldurulacak]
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

**Yaklaşım.** Strawman'de korkunun büyük kısmını ses taşır. Görüntü karanlık olduğu için oyuncu çevreyi çoğu zaman
kulağıyla algılar. Bu yüzden sessizlik de bilinçli bir araç olarak kullanıldı: ahırdaki olay, adımlardan sonra
gelen iki saniyelik sessizlikle başlar; oyun sonunda Richard "Çık oradan" dedikten sonra bütün sesler kesilir.

**Ses öğeleri:**

- **Konuşmalar:** giriş ve oyun sonu sinematiğindeki telefon konuşmaları ile Wayne'in yedi ipucu yorumu. Yapay
  zekâ ile seslendirildi (ElevenLabs); Wayne'in sesi bütün oyunda aynıdır.
- **Efektler:** ayak sesleri (asfalt, ahşap, ev içi), kapı, çekmece, kilit, anahtar, kağıt, not defteri, kazı,
  raf, dolap gıcırtısı ve düşüşü, kulak çınlaması, telefon, araba (motor, vites, el freni, kapı).
- **Ortam sesleri:** rüzgâr, cırcır böcekleri, kargalar, uzaktan köpek havlaması; kapalı mekânlarda dış ses kısılır.
- **Müzik:** ana menü müziği, bodrumdaki ceset odası müziği ve jenerik müziği.

**Kaynaklar.** Ses efektlerinin çoğu ekibin ses sorumlusu tarafından hazırlandı. Bazı efektler telifsiz
kütüphanelerden (Pixabay, Freesound) alınıp kesildi, seviyesi ayarlandı ve tek kanala indirildi.

**Teknik yapı.** Bütün sesler altı kanallı bir mikserden geçer: Master, Music, SFX, Cinematic, Ambience, UI. Oyuncu
ayarlardan ana sesi, müziği ve efektleri ayrı ayrı değiştirebilir. Sinematiklerde biri konuşurken motor, yol ve
trafik sesleri otomatik olarak yarıya kısılır, konuşma bitince geri gelir. Bütün replikler arka planın en az
7.5 dB üstünde kalacak şekilde karıştırıldı.

## 9. Müzik, efekt ve ortam seslerinin kullanım amaçları

| Ses grubu | Amacı |
|---|---|
| Menü müziği | oyuncuyu oyuna başlamadan önce havaya sokmak; Başla'ya basınca parazitle birlikte söner |
| Ceset odası müziği | bodrumdaki taş odanın kapısı açıldığında başlar; oyunun doruk noktasını işaretler |
| Jenerik müziği | hikâye bittikten sonra oyuncuya düşünecek zaman tanır |
| Ortam sesleri (rüzgâr, böcekler, kargalar) | dünyanın boş ve ıssız olduğunu hissettirmek; kapalı mekâna girince kısılarak "içerideyim" hissi verir |
| Ayak sesleri | oyuncunun kendi varlığını ve zeminin farkını (asfalt, toprak, ahşap) hissettirmek; ahırda başkasının adımları gerilim yaratır |
| Etkileşim sesleri (kapı, kilit, çekmece, kağıt) | yapılan işin geri bildirimi; dünyayı somut ve inandırıcı yapar |
| Gerilim sesleri (gıcırtı, balya düşmesi, kalp atışı) | ani ama ölçülü korku anları; "bir şey var" duygusu |
| Sessizlik | gerilimin doruğu; oyun sonunda her şeyin kesilmesi dönemecin hissedildiği an |
| Konuşmalar ve iç ses | hikâyeyi anlatmak, Wayne'in ruh halini ve ipuçlarının ona dokunan tarafını göstermek |
| Menü sesleri (radyo klikleri, parazit) | arayüzün radyo temasını tamamlamak |

## 10. Teknik altyapı ve kullanılan yazılımlar

| Alan | Kullanılan |
|---|---|
| Oyun motoru | Unity 6 (6000.5), Universal Render Pipeline (URP) |
| Programlama | C# |
| Sinematikler | Unity Timeline; sinematikler elle değil, editör script'leriyle (builder) kuruldu |
| Arayüz | Unity UI (uGUI), Courier Prime yazı tipi |
| Level ve modelleme | Unity Terrain, ProBuilder, Blender |
| Ses | Unity Audio Mixer; ses düzenleme için Audacity / ffmpeg; seslendirme için ElevenLabs |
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
| [doldurulacak] (KeremGoceli) | giriş ve oyun sonu sinematikleri, ses sisteminin oyuna bağlanması, menüler ve ayarlar, ipucu ve not defteri ekranları, lokalizasyon, otomatik testler |
| [doldurulacak] (Mozzie-exe) | level tasarımı, terrain, ev ve bodrum, ipuçlarının yerleşimi ve metinleri, ilk arayüz ve duraklatma menüsü |
| [doldurulacak] (sezber0) | karakter kontrolcüsü ve stamina, kapı ve çekmece etkileşimleri, hayvanlar, şömine, çakmak ve el feneri |
| [doldurulacak] (iDavidGTX) | ses efektleri: ayak, kapı, kilit, anahtar, kağıt, korku ve eşya sesleri |

## 12. Dört haftalık iş akış planı

| Hafta | Odak | Yapılanlar |
|---|---|---|
| 1. hafta | Temel ve prototip | karakter kontrolcüsü, stamina, imleç ve Esc; terrain; evin dokuları; proje yapısı |
| 2. hafta | Level ve etkileşimler | level tasarımı, ev ve bodrum katı; kapılar, çekmeceler, yürüme; giriş sinematiğinin ilk sürümü, araba ve eller |
| 3. hafta | Hikâye ve sinematikler | giriş sinematiği diyalogları, oyun sonu sinematiği, ahır gerilim sahnesi, ipucu okuma ekranı, ana menü ve müzik, duraklatma menüsü |
| 4. hafta | Ses, dil ve cila | ses efektlerinin eklenmesi, Türkçe / İngilizce dil desteği, ayarlar paneli, not defteri animasyonu, onaylı menüler, testler ve hata düzeltmeleri |

[doldurulacak]: Haftaların tarihleri ve varsa dersin verdiği plan. (Yukarıdaki dağılım projenin git geçmişinden
çıkarıldı.)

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

[doldurulacak]: Ekibin kendi değerlendirmesi (neler öğrenildi, neler farklı yapılırdı).

## 14. Teslim ve Sınav Koşulları

[doldurulacak]: Ödev metninde bu bölüm için istenenler.

Teslim edilenler:

- Bu doküman (PDF).
- Oyunun Windows sürümü: [doldurulacak]
- Proje dosyaları (GitHub deposu): [doldurulacak]
- Oynanış videosu (varsa): [doldurulacak]

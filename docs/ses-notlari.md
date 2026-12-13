# Ses efektleri notları (giriş ve oyun sonu sinematikleri)

Sinematiklerde hangi sesin nerede, ne zaman ve hangi seviyede çaldığını anlatıyor. Bir sesi değiştirmek ya da
yenisini eklemek istediğinde nereye dokunman gerektiği burada.

## Hikâye (kısaca, ton için)

Dedektif Wayne, kendi adına gelen bir ihbarla 1999'da yıllardır boş duran Miller çiftliğine gider. Yolda, üç yıl önce
onu satan eski dostu Richard'la soğuk bir telefon konuşması yapar. Evde bulduğu notlar ve fotoğraflar giderek
Miller ailesinden çok **kendi hayatını** anlatır; ev de ilerledikçe değişir. Sonunda bodrumdaki kan izlerini takip
eder, taş odada örtülü bir ceset bulur ve incelerken bir dolap üzerine devrilir. Oyun orada biter. Aslında her şey
Wayne'in zihninde geçiyor, ama bu hiçbir yerde açıkça söylenmiyor.

Ses için anlamı: korku **dışarıdan bir canavar** değil, **evin Wayne'i tanıması**. Sesler "burada biri var"dan çok
"bu ev beni biliyor" hissi vermeli: yakın, sessiz, inkâr edilebilir. Patlama ve sıçratma yerine boğuk, uzak, tek
tük sesler. Hikâyenin tamamı level notlarının başında.

## Sesler oyuna nasıl bağlı

- Sinematik sesleri Unity Timeline üzerinde duruyor. Timeline'ları elle değil, builder script'leri kuruyor:
  - Giriş: `Tools > Intro Cinematic > Build` (`Assets/Scripts/Editor/IntroCinematicBuilder.cs`)
  - Oyun sonu: `Tools > End Cinematic > Build` (`Assets/Scripts/Editor/EndCinematicBuilder.cs`)
- Timeline'daki bir klibi elle taşırsan bir sonraki Build'de geri gelir. Zamanlamayı değiştirmek istersen bize söyle,
  builder'da değiştirelim.
- **Bir sesi değiştirmenin en kolay yolu:** aynı adla, aynı klasöre yeni dosyayı koy (ör. `Assets/Sfx/Ending/Cabinet_Fall.mp3`
  üstüne yaz). Dosyanın `.meta`'sı aynı kalırsa sahnedeki bağlantılar bozulmaz. Sonra ilgili Build'i çalıştır.
- Dosya adını değiştirirsen builder dosyayı bulamaz. Yeni bir ses eklemek istersen adını ve nerede çalacağını söyle.

### Mikser kanalları

`AudioMixer` içinde 6 kanal var. Ayarlar menüsündeki ses kaydırıcıları bunlara bağlı. Varsayılan seviyeler:

| Kanal | Varsayılan | Ne çalıyor |
|---|---|---|
| Master | 1.00 | hepsi |
| Music | 1.00 | menü müziği, ceset odası müziği, credits müziği |
| SFX | 0.30 | oyun içi efektler (adım, kapı vb.) |
| Cinematic | 0.40 | iki sinematiğin Timeline sesleri |
| Ambience | 0.40 | rüzgâr, cırcır böceği, kargalar |
| UI | 1.00 | menü sesleri |

- Sinematik sesleri **Cinematic** kanalından çıkıyor. Duyulan ses = dosyanın kendi seviyesi × klibin volume değeri ×
  kanal seviyesi.
- Oyun sonu sinematiğinde Richard "Çık oradan. Hemen." dedikten hemen sonra (30.1 sn) Music, Ambience ve UI kanalları
  tamamen susturuluyor (−80 dB). Yalnızca Cinematic açık kalıyor (konuşma, hat cızırtısı, dolap sesleri). Sinematik
  bitince (42.6 sn) o da susturuluyor.
- **SFX kanalı kısılmıyor**, çünkü mixer'da Cinematic onun altında. Eskiden kısılıyordu ve bu yüzden gıcırtı, dolap
  düşmesi ve çınlama hiç duyulmuyordu. Artık SFX kanalına bağlı ses kaynakları tek tek susturuluyor (mute).
  SFX ses ayarı sinematik seslerini de etkilemeye devam ediyor.
- Sonun bütün sesleri (`Cabinet_Creak`, `Cabinet_Fall`, `Ear_Ring`, `Phone_Ring`, `Line_Hiss` ve 10 replik) önceden
  yükleniyor (Preload Audio Data açık, Vorbis 0.7), anında çalabilsinler diye.

### Oyuncu ses ayarları (7 Aralık, yeni)

Ayarlar menüsünde artık üç ses kaydırıcısı var: **Ses** (ana ses), **Müzik** ve **Efekt**.

- Oyuncunun ayarı yukarıdaki tablodaki seviyelerle **çarpılıyor**. Senin seviyelerin (`GameAudioSettings.asset`)
  artık hiç değişmiyor. Örneğin SFX 0.30 ve oyuncu Efekt'i %50 yaptıysa duyulan 0.15 olur.
- Önceden ana ses kaydırıcısı Master'ın seviyesini doğrudan değiştiriyordu. Artık o da çarpılıyor.
- **Müzik** → Music kanalı.
- **Efekt** → SFX ve Ambience kanalları birlikte. Cinematic, SFX'in altında olduğu için o da Efekt'le birlikte kısılır.
- UI kanalını yalnızca ana ses etkiliyor.
- Oyun sonundaki susturma artık bir "susturuldu" bilgisi olarak tutuluyor. Oyuncu o sırada duraklatma menüsünde sesi
  değiştirse bile susturulmuş kanallar açılmıyor. Jenerik başlayınca susturma kalkıyor ve oyuncunun ayarı geri geliyor.
- Varsayılanlar: Ses %80 (önceden de böyleydi), Müzik %100, Efekt %100. Yani bir şeye dokunmayan oyuncu senin mix'ini
  eskisi gibi duyuyor.

## Oyun sonu sinematiği (bodrum, 42.6 sn; 6 Aralık'ta telefon konuşması eklendi)

Oyuncu örtülü cesede E ile basınca başlıyor. **Wayne Richard'ı arıyor** (girişte Richard "işin bitince beni ara,
karakolu değil" demişti). Akış: hattın öbür ucunda çalma sesi → konuşma (kamera bu sırada cesedi inceliyor, yanına
yürüyor, çömelip örtüye uzanıyor) → Richard işlerin karıştığını anlayıp "Çık oradan. Hemen." diyor → **her şey susuyor,
yalnızca açık hattın cızırtısı** → 2 sn sonra Richard kısık "Wayne?" → dolap gıcırdıyor → kamera dönüyor → dolap
devriliyor → siyah ekran → çınlama → **yerdeki telefondan Richard seslenmeye devam ediyor**, cevap yok → credits.
Eski telefon titreşimi (`Phone_Buzz`) kaldırıldı.

Replikler İngilizce seslendirildi (ElevenLabs, giriş konuşmasıyla aynı Richard ve Wayne sesleri; geçici), altyazı
Türkçe/İngilizce. Zamanlar replik sürelerinden hesaplanıyor (`EndCinematicMath.Schedule`): bir replik dosyasını aynı
adla değiştirip Build'i çalıştırırsan sinematik kendini yeni süreye göre ayarlar.

Dosyalar: `Assets/Sfx/Ending/`, replikler `Assets/Sfx/Ending/Dialogue/` (adım sesi `Footsteps_Gravel` ise `Assets/Sfx/Intro/` içinde)

| Zaman (sn) | Dosya | Süre | Volume | Not |
|---|---|---|---|---|
| 0.30 | Phone_Ring | 4.20 | 0.7 | iki çalış + açılma tıkı (geçici, sentetik) |
| 3.00 | End_R1_IsItDone | 4.10 | 1.0 | Richard: "Wayne. Is it done?" |
| 5.80 | Footsteps_Gravel | 0.4 | 0.9 | adım (dosyanın 3.59. sn'sinden) |
| 7.55 | End_W1_Body | 5.94 | 1.0 | Wayne: "Richard... there's a body down here..." |
| 11.61, 12.79, 13.97, 15.15, 16.24 | Footsteps_Gravel | 0.4 | 0.9 | yürüyüş adımları (konuşmaya göre yavaşladı) |
| 13.94 | End_R2_ABody | 0.88 | 1.0 | "A body?" |
| 15.27 | End_W2_CallYou | 4.01 | 1.0 | "What do I do? You said call you. Not the station." |
| 19.74 | End_R3_Whose | 1.84 | 1.0 | "...Whose body, Wayne?" |
| 22.03 | End_W3_Jacket | 4.61 | 1.0 | "I don't know. The jacket... it's the same as mine." (el örtüye uzanıyor) |
| 27.09 | End_R4_GetOut | 2.82 | 1.0 | "Listen to me. Get out of there. Now." |
| 30.11–42.6 | Line_Hiss | 4 sn döngü | 0.6 | hat cızırtısı, çok kısık (−48 LUFS dosya) |
| 32.11 | End_R5_Wayne | 0.60 | 1.0 | kısık "Wayne?" |
| 33.01 | Cabinet_Creak | 1.72 | 1.0 | dolap yavaşça 5° eğiliyor |
| 34.39 | Cabinet_Fall | 2.12 | 0.5 | çarpma anı dosyanın 0.52. sn'si = 34.91 (ekran kararıyor) |
| 34.96 | Ear_Ring | 1.42 | 1.0 | siyah ekranda kulak çınlaması |
| 36.51 | End_R6_AnswerMe | 2.74 | 1.0 | "Wayne? ...Wayne! Answer me." (yerdeki telefondan, boğuk) |
| 40.45 | End_R7_Wayne | 0.68 | 1.0 | "...Wayne." (boğuk, son) |

Replik efektleri (scratchpad betiği, girişteki gibi): Richard telefon zinciri (300–3400 Hz bant, AMR-NB 7.95k kodek,
hat cızırtısı, köy çekimi gibi kısa kopmalar), −22…−24 LUFS; R6–R7 ayrıca 1500 Hz alçak geçiren (telefon yerde,
dolabın altında), −27/−28 LUFS. Wayne: taş bodrum yankısı (kısa, sert erken yansımalar), −21…−22 LUFS.
Konuşma boyunca ceset odası müziği 0.35'e kısılıyor (replikler duyulsun).

**Senden istenenler (geçici sesler):**
- `Phone_Ring.wav`: şu an 440+480 Hz sentetik çalma sesi (iki çalış, 1.2 sn açık / 0.9 sn kapalı, sonda tık). Gerçeği:
  telefonun hoparlöründen duyulan çalma sesi ve karşı taraf açınca kısa bir tık. 4.2 sn civarı; aynı adla değiştir.
- `Line_Hiss.wav`: 4 sn pembe gürültü (telefon bandı). Gerçeği: açık kalmış bir cep telefonu hattının çok kısık
  hışırtısı, döngüye uygun (başı-sonu ekli duyulmasın).

Önemli anlar:

| Zaman (sn) | Olay |
|---|---|
| 0 | kapı açılınca başlayan ceset odası müziği (`ceset_room_extended.wav`, Music, 0.8, döngü) zaten çalıyor; konuşmada 0.35'e iner |
| 0.3–4.5 | çalma sesi |
| 3.0–29.9 | konuşma (R1…R4) |
| 22.6 | el örtünün üstünde duruyor |
| 30.1 | sessizlik: müzik ve tüm kanallar susuyor (Cinematic açık, yalnızca hat cızırtısı) |
| 32.1 | Richard: "Wayne?" |
| 33.0 | gıcırtı |
| 33.7–34.1 | kamera dolaba dönüyor |
| 34.1 | dolap devrilmeye başlıyor (0.8 sn, hızlanarak) |
| 34.9 | çarpma, siyah ekran |
| 36.5–41.1 | Richard telefondan sesleniyor |
| 42.6 | sinematik bitiyor, credits başlıyor |

## Ahır gerilim olayı (3.2 sn, oyun içi; 8 Aralık'ta 4.2 sn, bkz. "Oyun testinden sonra ses düzeltmeleri")

Oyuncu ahırın sağ ön kapısını E ile açıp ahırda bekleyiş bitince, ön bölüme geldiğinde bir kere oynuyor (`BarnScare`, bkz. v2). Yürüme kısa süre duruyor,
kamera samanlığa çekiliyor, balyalar düşüyor; kimse görünmüyor, "biri var" hissini
sesler veriyor. Şimdilik **oyun sonu sinematiğinin
seslerini ödünç kullanıyor**, gerçekleri senden:

| Zaman (sn) | Ses | Şu an (geçici) | İstenen |
|---|---|---|---|
| kapı E | ağır ahşap kapının rayda kayması (~1.2 sn) | **yok** | paslı ray, ağır ahşap sürtünmesi; kapıda 3D |
| 0.0 | samanlık tahtası gıcırtısı (yukarıdan) | `Cabinet_Creak` | kısa, kuru tahta gıcırtısı; biri üstte yürüyormuş gibi |
| 1.93 / 2.05 / 2.17 | balya ×3 yere düşüyor (0.8'de devrilmeye başlıyorlar) | **geldi:** `Resources/Barn/Balya_Dusme_01–03.wav` (0.45/0.38/0.31 volume; `Cabinet_Fall` yalnızca bu klasör boşsa çalar) | tamam |
| 1.0 | samanlıkta uzaklaşan hızlı ayak sesleri (balyaların oradan çalar) | **yok** | tahta zeminde 4–5 hızlı adım, uzaklaşıyor, ~1 sn; 3D. Görsel siluet kaldırıldı, bu ses artık "biri var" hissinin ana kaynağı (`BarnScare.woodSteps`) |
| 1.6 | kalp atışı (2D) | `Heartbeat_Loop` (1.5 sn tam, 3 sn'de söner); **şaşırma nefesi (`Breath_Gasp`) 6 Aralık'ta kaldırıldı** | uygun, istersen ayrı varyasyon |
| 2.1 | Wayne fısıldıyor: "...Who's there?" (2D, 0.9, altyazı "...Kim var orada?") | `Assets/Sfx/Barn/Barn_W_WhoThere.wav` (ElevenLabs, −26 LUFS, kuru; geçici) | — |

Hepsi SFX kanalında. Dosyaları verirsen `BarnScare` objesinin alanlarına bağlarım (kapı sesi `SlidingDoor.slideSound`).

**Balya sesleri kısıldı (6 Aralık):** üç balya 0.12 sn arayla düşüyor ve sesleri üst üste biniyor. Eskiden 1.0/0.85/0.7
seviyesindeydiler; dosyaların tepesi ~0.86 olduğu için toplam 2.2'ye kadar çıkıp kırpılabiliyordu. Şimdi
0.45/0.38/0.31 (yaklaşık −7 dB). Sıra ve oran aynı, ilk balya en yüksek. Üçü aynı anda tepe yapsa bile toplam 1'i
geçmiyor (`BarnScareMath.BaleThudVolume`). Yeni bir balya sesi verirsen tepesi 0.86'yı geçmesin, yoksa seviyeyi
yeniden ayarlarız.

### Bekleyiş ve korkuluk (v2, 28 Kasım'da uygulandı)

Olay uzadı (kontrol artık 3.2 sn'de dönüyor) ve iki parça eklendi; yukarıdaki tablodakiler hâlâ gerekli. Ek olarak:

| Bölüm | Ses | Alan | Şu an (geçici) | Not |
|---|---|---|---|---|
| bekleyiş (8+ sn) | samanlıkta yavaş tahta adımlar, 3–4 adımlık öbekler, 4–5 varyasyon | `BarnScare.loftSteps` (dizi, rastgele seçiliyor) | `Cabinet_Creak` | oyuncu her ~1.5 m yürüdüğünde ya da 4 sn durduğunda bir öbek; oyuncunun ~3 m önünde, samanlık kenarında çalıyor; sakin, ağır; ahır olayının asıl gerilimi bu |
| bekleyiş sonu | **sessizlik** (en az 2 sn) | — | — | ses yok; oyuncu ahırın dibindeyse ön bölüme dönene kadar uzar; dış ortamın ahır içinde kısılması önemli |
| korkuluk kaybolur | kısa saman hışırtısı, samanlıktan | `BarnScare.rustle` | **yok** | bir şey samanın içine çekilmiş gibi; 1 sn altı |
| sonrası (8 / 17 / 26 sn) | 3 tek gıcırtı | `BarnScare.afterCreaks` (dizi) | `Cabinet_Creak` | yalnızca oyuncu hâlâ ahırdaysa; tablodaki gıcırtıyla aynı olabilir |

Ahırdaki "biri var" hissi artık bu adımlardan geliyor; `woodSteps` (hızlı, uzaklaşan) yerine yavaş ve yakın olmalı.

## Giriş sinematiği (araba, 129.5 sn)

Dosyalar: `Assets/Sfx/Intro/`. Zamanlar sinematiğin başından. "Başlangıç" dosyanın kaçıncı saniyesinden çaldığı.
İlk 12 sn ekran simsiyah, sonra 6 sn'de açılıyor. İlk 3.7 sn sadece yol sesi; telefon konuşması karanlıkta
başlıyor. 72.2–95.5 arası kontak kapandıktan sonraki duraklama: motor sustu, sadece soğuma tıkırtısı ve telefonun
son kısmı var.

| Zaman (sn) | Dosya | Süre | Başlangıç | Volume |
|---|---|---|---|---|
| 0 | Drive_Interior | 58.5 | — | 1.0 |
| 48.6 | Car_Passing (pikap) | 6.86 | — | 0.25 |
| 53.5 | Car_ArriveStopDoor (rölanti) | 6 | 3.5 | 0.18 |
| 54.0 | Car_ArriveAndStop | 9.6 | 4.5 | 0.22 |
| 58.9 | Car_ArriveStopDoor (rölanti) | 6 | 3.5 | 0.18 |
| 59.34 | GearShift | 0.7 | 36.22 | 0.7 |
| 60.57 | Handbrake | 0.65 | 0.37 | 0.8 |
| 64.3 | Car_ArriveStopDoor (rölanti) | 6 | 3.5 | 0.28 |
| 64.9 | Paper_Grab | 0.9 | 0.8 | 0.6 |
| 66.8 | Paper_Rustle | 0.9 | 0.2 | 0.9 |
| 68.3 | Flashlight_Pickup | 0.8 | 8.2 | 0.65 |
| 69.7 | Car_ArriveStopDoor (rölanti) | 1.55 | 3.5 | 0.28 |
| 70.3 | EngineOff_Key | 3.1 | 2.4 | 0.8 |
| 71.7 | Paper_Rustle | 0.9 | 0.2 | 0.8 |
| 72.2 | Car_CoolingTicks | 54.3 | — | 0.15 |
| 95.55 | Door_Open | 1.1 | — | 0.9 |
| 97.6 | Cloth_Rustle | 3.0 | 2.5 | 1.0 |
| 98.3 | Footsteps_AsphaltBoost | 2.6 | 4.0 | 0.55 |
| 100.27 | Flashlight_Click | 0.8 | — | 1.0 |
| 101.7 | Footsteps_AsphaltBoost | 1.2 | 6.2 | 0.70 |
| 102.5 | Door_Close | 2.0 | 0.4 | 0.45 |
| 104.54–108.09 | Footsteps_AsphaltBoost (6 adım) | 0.42 | — | 0.85 |
| 113.9 | Car_Passing (wagon) | 6.86 | — | 0.95 |
| 121.3 | Dog_DistantBark | 6.3 | — | 0.35 |
| 125.4–128.01 | Footsteps_AsphaltBoost (5 adım) | 0.42 | — | 0.90 |

**Otomatik kısma:** Biri konuşurken sürüş, rölanti, varış, soğuma tıkırtısı ve geçen arabalar yarıya (−6 dB) iner,
konuşma bitince 0.8 sn'de geri gelir. Diğer efektler kısılmaz. Yeni bir motor/yol sesi verirsen bu kısmayı
hesaba kat: konuşmalı yerlerde zaten iniyor. Karışımda bütün replikler arka planın en az 7.5 dB üstünde.

**Radyo müziği kaldırıldı (7 Aralık):** Arabada çalan radyo (Radio_Car, 0.07) sinematikten çıkarıldı; timeline'daki
"Radyo" izi silindi, builder da artık eklemiyor. `Assets/Sfx/Intro/Radio_Car.mp3` dosyası yerinde duruyor, silinmedi.
Aşağıdaki seviye tablolarındaki Radio_Car satırları eski ölçüm, sinematikte artık duyulmuyor.

### Telefon konuşması

**Hikâye:** Richard ve Wayne eski ortak. Üç yıl önce bir yol ayrımında Richard, Wayne'i sattı; Wayne arşiv odasına
sürüldü. Konuşma soğuk başlıyor, Wayne'in öfkesiyle patlıyor ("Sen de beni gömdün"), uzun bir sessizlikten sonra
Richard konuyu kapatıyor. Park ettikten sonra Wayne, bütün kırgınlığına rağmen doğruyu soruyor; Richard'ın bildiği
tek şey işin ona verilmesi.

Placeholder seslendirme (ElevenLabs), `Assets/Sfx/Intro/Dialogue/`, mono wav. Ham (efektsiz) hâlleri bizde yedekli;
efekt zincirini değiştirmek istersen söyle, yeniden üretiriz.

- **Richard (telefon):** 300 Hz–3.4 kHz bant, gerçek cep telefonu kodeğinden geçirildi (AMR-NB, 8 kHz), altında
  hafif hat cızırtısı (konuşma aralarında yaklaşık −46 dB). Tartışma boyunca hat temiz (12.2 kbit/s). Wayne köye
  yaklaştıkça çekim zayıflıyor: kodek kalitesi düşüyor (12.2 → 10.2 → 7.95 kbit/s), cızırtı artıyor ve 65 ms'lik
  kopmalar başlıyor (Locals'ta 1, Miller ve AskedForYou'da 2'şer, park sonrası her replikte 2). Kopma anında kısa,
  kısık bir dijital çıtırtı var.
- **Wayne (arabada):** küçük kabin yankısı (4–23 ms erken yansımalar), hafif gövde. Sürüşteki replikler yol
  gürültüsü yüzünden biraz yüksek (öfkeli replikte −17.5 LUFS), "...Miller." fısıltısı ve park sonrası alçak (−22…−24).
- **Nefes:** Wayne park sonrası soruyu sormadan önce nefes alıyor (`Ending/Breath_Hold`, 71.95 sn, volume 0.5).
- **İç çekişler** konuşmanın içinde: "Sen de beni gömdün"den sonraki sessizliğin sonunda Richard, "Peki."den sonra Wayne
  iç çekiyor. "Tabelayı yeni geçtim" araba tabelayı geçtiği anda (38.7 sn) geliyor.

| Zaman (sn) | Dosya | Kim | Altyazı |
|---|---|---|---|
| 3.67 | Dlg_00a_Richard_BeenAWhile | Richard | Uzun zaman oldu. |
| 5.93 | Dlg_00b_Wayne_ThreeYears | Wayne | Üç yıl. Saydığını bilmiyordum. |
| 9.53 | Dlg_00c_Richard_Counted | Richard | Saydım. Her gününü. |
| 12.58 | Dlg_00d_Wayne_RecordsRoom | Wayne | Komik. Ben de saydım. Arşiv odasında. |
| 17.38 | Dlg_00e_Richard_WayneCut | Richard | Wayne— |
| 17.98 | Dlg_00f_Wayne_MyCall | Wayne | O odada durup kararın benim olduğunu söyledin. Benim kararım, Richard. |
| 23.33 | Dlg_00g_Richard_Family | Richard | Bir ailem vardı. İkimizi birden gömerlerdi. |
| 26.98 | Dlg_00h_Wayne_Buried | Wayne | Sen de beni gömdün. |
| 30.98 | Dlg_00i_Richard_NotTheTime | Richard | (iç çeker) Burası tartışmanın ne yeri ne zamanı, Wayne. Çiftliğe vardın mı? |
| 36.05 | Dlg_00j_Wayne_Fine | Wayne | Peki. (iç çeker) |
| 38.7 | Dlg_02_Wayne_PassedSign | Wayne | Tabelayı yeni geçtim. |
| 40.6 | Dlg_03_Richard_Locals | Richard | Köylüler o çiftlik evinden sesler duyuyormuş… |
| 46.75 | Dlg_03b_Richard_Miller | Richard | Eski Miller evi. Aile '89'da gitti… |
| 51.95 | Dlg_03c_Wayne_Miller | Wayne | ...Miller. |
| 53.3 | Dlg_04_Wayne_Touching | Wayne | Ve aklına ben geldim. Ne incelik. |
| 55.85 | Dlg_05_Richard_AskedForYou | Richard | Gelmedin. İhbar senin adınla geldi. Seni istediler. |
| 67.4 | Dlg_07_Wayne_Note | Wayne | "Işıklar sönmeden gel." (notu okur) |
| 72.9 | Dlg_08b_Wayne_Truth1 | Wayne | Richard. Onca yılın hatrına... beni nasıl bir konumda bıraktığını bir kenara bırak ve bana doğruyu söyle. |
| 80.35 | Dlg_08c_Wayne_Truth2 | Wayne | Beni kim istedi? Ve neden? |
| 84.55 | Dlg_09b_Richard_AllIKnow | Richard | Tek bildiğim, eski dostum, bu işi sana vermeleri. |
| 88.5 | Dlg_09c_Richard_CallMe | Richard | İşin bitince beni mutlaka ara. Karakolu değil. Beni. |
| 93.0 | Dlg_10_Wayne_OldTimes | Wayne | Tıpkı eski günlerdeki gibi. |

**Senden istenen telefon sesleri** (ayrı dosyalar, biz yerleştiririz):

1. **Telefon titreşimi/zili** (siyah ekranda, 3.6 sn'den önce biten): eski bir cep telefonu ya da araç telefonu,
   1–2 çalış, sonra açılma tıkı. Kısa ve kısık olsun, karanlıkta ilk duyulan şey bu.
2. **Hat sesi**: Richard konuşurken çok hafif bir telefon hattı cızırtısı/uğultusu (−45 LUFS civarı, döngü olabilir).
3. **Hattın kapanması** (94.8 sn civarı, Wayne'in "Tıpkı eski günlerdeki gibi" repliğinden hemen sonra): kapanma tıkı
   ve ardından kısa, boğuk bir meşgul sinyali ya da sessizleşen cızırtı (en fazla 0.7 sn). Sonra 95.55'te kapı açılıyor.

## Ortam sesleri ve müzikler

- `NightAmbience/Wind` → `Ambience_Wind`, `NightAmbience/Crickets` → `Ambience_Crickets`,
  `Field/AmbienceZone_Tarla` → `Ambience_Ravens`. Hepsi Ambience kanalında, 2D, döngü. Her objede iki AudioSource var
  (döngü noktası çapraz geçişle gizleniyor), ikisini de bırak.
- Müzikler: `MainMenuTheme_creepy_subtle_lesshiss_long70_varied.mp3` (menü), `ceset_room_extended.wav` (bodrum),
  `credits_extended.wav` (credits; dolabın çarpmasından yaklaşık 2 sn sonra başlıyor, 2 sn'de açılıyor, sonunda 2.5 sn'de kısılıyor. Müziğin tamamı, 57.6 sn, çalıyor).

## Dosya seviyeleri

Ölçüm: integrated loudness (LUFS) ve true peak (dBTP). Kaba hedef: efektler −20…−30 LUFS, true peak en fazla
**−1 dBTP**. 0 ve üstü, dosyanın kendisinde kırpılma riski demek.

| Dosya | LUFS | True peak | Süre |
|---|---|---|---|
| Ending/Cabinet_Creak | −22.0 | −5.8 | 1.65 sn |
| Ending/Cabinet_Fall | −7.9 | **+0.7** | 3.00 sn |
| Ending/Ear_Ring | −28.0 | −23.4 | 1.35 sn |
| Footsteps_Gravel | −32.3 | | |
| Car_ArriveAndStop | −18.6 | | |
| Car_ArriveStopDoor | −19.7 | −1.0 | |
| Car_CoolingTicks | −24.2 | | |
| Car_Passing | −15.8 | | |
| Cloth_Rustle | −42.2 | | |
| Dog_DistantBark | −24.5 | | |
| Door_Close | −14.5 | **+0.2** | |
| Door_Open | −24.7 | | |
| Drive_Interior | −29.8 | | |
| EngineOff_Key | −42.6 | | |
| Flashlight_Click | −36.7 | | |
| Flashlight_Pickup | −30.2 | **+1.9** | |
| Footsteps_Asphalt | −36.2 | | |
| Footsteps_AsphaltBoost | −27.4 | **0.0** | |
| GearShift | −22.2 | **+1.4** | |
| Handbrake | −22.5 | **+1.4** | |
| Paper_Grab | −22.2 | **+0.5** | |
| Paper_Rustle | −28.0 | | |
| Radio_Car | −11.9 | **0.0** | |
| Ambience_Crickets | −38.0 | | |
| Ambience_Wind | −31.5 | | |
| Ambience_Ravens | −29.5 | | |
| MainMenuTheme | −18.4 | | |
| ceset_room_extended | −14.1 | −2.6 | |
| credits_extended | −27.4 | | |

## Bilinen sorunlar (senden istenenler)

Oyun sonu sinematiğini kaydedip dinledik. Bulduklarımız, önem sırasıyla:

1. **Devrilme sesi kırpılıyordu (6 Aralık'ta oyunda kısıldı).** `Cabinet_Fall` çok yüksek (−7.9 LUFS, +0.7 dBTP),
   tepe değeri tam 1.0'a dayanıyor. Timeline'daki seviyesini 1.0'dan **0.5'e (−6 dB)** indirdik; artık çıkışta
   kırpılma yok ve sonun yine en yüksek sesi. Ama dosyanın içi zaten kırpık (dalganın tepesi düzleşmiş), bu yüzden
   çarpma biraz "çatlak" duyulabilir. Dosyayı −1 dBTP'ye indirip yeniden verirsen seviyeyi birlikte tekrar ayarlarız.
2. **Devrilme sesinin sonunda tık var** (36.5 sn, Richard'ın siyahtaki seslenişinin hemen öncesi). Dosya sessizliğe inmeden bitiyor. Sona kısa bir fade-out
   (0.2–0.3 sn) koy, ya da 2.1 sn içinde doğal olarak sönen bir ses seç.
3. **Çınlama duyulmuyor.** `Ear_Ring` (sentetik 3.7 kHz ton + hafif gürültü) devrilmenin altında kayboluyor. Gerçek bir
   kulak çınlaması (tinnitus) sesi ya da çarpmadan sonra yükselen daha belirgin bir ton işe yarar.
4. **Bodrum adımları müziğin altında kalıyor.** `Footsteps_Gravel` müziğin bas sesleriyle maskeleniyor. Daha net
   toprak/taş zemin adımları (−25 LUFS civarı) daha iyi olur.
5. **Sessizlik artık tam sıfır değil (6 Aralık).** 30.1–33.0 arası yalnızca açık telefon hattının cızırtısı
   (`Line_Hiss`, geçici) duyuluyor. Gerçek bir hat hışırtısı yukarıdaki istekte.
6. **Gıcırtı hâlâ kapı gibi duyuluyor.** Ağır, tahta bir dolabın yavaşça eğilmesi gibi olmalı: alçak, uzun, gergin bir
   ahşap gıcırtısı (1.7 sn).
7. **Giriş seslerinde kırpılma riski.** Yukarıdaki tabloda true peak'i 0 ve üstü olan 7 dosya (Door_Close,
   Flashlight_Pickup, GearShift, Handbrake, Paper_Grab, Footsteps_AsphaltBoost, Radio_Car) −1 dBTP'ye indirilmeli.

## Kullanılmayan dosyalar

`Assets/Sfx/Ending` içinde `Breath_Nervous` ve `Breath_Gasp` artık hiçbir yerde çalmıyor (ahırdaki şaşırma da 6 Aralık'ta
kalktı); `Heartbeat_Loop` yalnızca ahırda. `Phone_Buzz.wav` (eski telefon titreşimi) da artık kullanılmıyor; silmedik. `Breath_Hold` artık giriş sinematiğinde kullanılıyor, silme. Konuşma yeniden yazılınca
kullanılmayan `Dlg_01_Richard_ThereYet`, `Dlg_06_Wayne_WhoDid`, `Dlg_08_Wayne_WhoAskedForMe` ve
`Dlg_09_Richard_TakeALook` 28 Kasım'da silindi (git geçmişinde duruyorlar).

## İleride gerekecekler

- Fikir aşamasında: siyah ekrandan sonra kâğıt/örtü hışırtısı, fenerin elden düşme sesi, fenerin titreme/cızırtı sesi.
  Bunlardan hangileri yapılacak henüz belli değil.
- Ses kaynakları: şimdiye kadar Pixabay kullanıldı. Başka bir kaynak kullanırsan lisansını kontrol et.

## İpucu seslendirmeleri (oyun içi)

Oyuncu bir ipucunu (`ClueItem`) incelediğinde Wayne yorumunu sesli söylüyor; Türkçe yorum ekranda yazı olarak
kalıyor. Dosyalar `Assets/Sfx/Clues/`, ElevenLabs (Wayne'in giriş sinematiğindeki sesi, eleven_v4), tek kayıttan
kesildi. Hepsi −19 LUFS, tepe −1.5 dBTP (girişteki telefon konuşmasından ~1 dB alçak, iç ses gibi). 2D, **Cinematic**
kanalında (`ClueVoice`); aynı anda tek replik çalar, yeni ipucu açılınca önceki susar.

| Dosya | Süre | Replik |
|---|---|---|
| Clue_Wayne_FieldMap | 7.9 sn | A red cross, east of the well. I need to dig there. Why does this handwriting look so familiar? |
| Clue_Wayne_DiaryPage | 4.2 sn | "It was raining the night we took him." ...Took who? |
| Clue_Wayne_FamilyPhoto | 11.5 sn | Someone scratched out a man's face. "The scarecrow is always watching him." The one in the field? ...That jacket. It's the same as mine. |
| Clue_Wayne_Calendar | 4.4 sn | October seventeenth. The day Richard sold me out. |
| Clue_Wayne_MailNote | 5.6 sn | Spares... spare keys? The animals. I should check the barn. |
| Clue_Wayne_FloorPlan | 6.4 sn | There's a room drawn under the kitchen. This house has no basement... I should check the pantry. |
| Clue_Wayne_TornNote | 4.3 sn | The number's torn off. Something's buried east of the well. |

Senden: kâğıt sesiyle (`paperSound`) birlikte dinleyip seviyeyi kontrol et. Ses fısıltıya yakın üretildiği için
yükseltildi; sende hışırtı/oda tonu duyulursa söyle. Ses efekti eklemen gerekmiyor.

## İpucu okuma ekranı: kağıt sesleri (29 Kasım, yeni, geçici)

İpucu açılınca kağıt önümüzde katlarından açılıyor, R ile çevriliyor, E ile kapanıyor. Dört ses var; hepsi benim
yaptığım **geçici** sentetik sesler (`Assets/Sfx/Paper/`), SFX kanalından 2B (konumsuz) çalıyor, volume 0.8
(`Assets/Sfx/Paper/PaperSounds` asset'inden değişir).

| Dosya | Süre | Ne zaman | İstenen gerçek ses |
|---|---|---|---|
| Paper_Unfold | 0.5 sn | **artık çalmıyor** (2 Aralık; yerine `Kagit_Alma_*`) | geldi |
| Paper_Fold_Tick | 0.12 sn | her kat açılırken (0–3 kez, 0.25 sn arayla) | kat yerinin açılırken çıkardığı kuru, kısa çıtırtı |
| Paper_Flip | 0.35 sn | R ile çevirirken | kağıdı hızlıca çevirme, hafif "fıs" |
| Paper_Close | 0.3 sn | E ile kapatırken | kağıdı bırakma / indirme, yumuşak hışırtı |

- Fotoğrafta ve takvimde kat yok: yalnızca Unfold ve Close çalıyor (fotoğraf için daha sert, kartonumsu bir ses
  ayrıca istenirse söyle, ayrı set bağlarız).
- Aynı adlarla değiştirmen yeterli. Tepe seviyeyi −6 dBFS civarında tut; ipucu seslendirmesiyle (Wayne'in iç sesi)
  üst üste çalıyor, onu bastırmasın.

## Not defteri sesleri (7 Aralık, yeni)

Tab/J ile not defteri artık animasyonla açılıyor: defter aşağıdan kalkıyor, ön kapak cilt etrafında dönüyor
(açılış 0.5 sn, kapanış 0.3 sn, duraklatmadan etkilenmez). İki ses var; ikisi de **Pixabay**'den (Pixabay İçerik
Lisansı: ücretsiz, oyunda kullanılabilir, kaynak gösterme zorunlu değil ama burada yazılı). SFX kanalından 2B
(konumsuz) çalıyor, volume 0.8 (`Player` > `NotebookUI` > Sfx Volume); oyuncunun Efekt ayarına uyuyor.

| Dosya | Süre | Ne zaman | Kaynak | Yapılan |
|---|---|---|---|---|
| `Sfx/Paper/Notebook_Open` | 0.64 sn | açılışın 0.15. sn'sinde, kapak ayrılırken | [Book Opening — Soumages](https://pixabay.com/sound-effects/film-special-effects-book-opening-345808/) | 0.26–0.90 sn kesildi, mono 48 kHz, +21.3 dB (aslı çok kısıktı), tepe −1.9 dBFS, −23.7 LUFS |
| `Sfx/Paper/Notebook_Close` | 0.38 sn | kapanışın başında | [Book Closing — freesound_community](https://pixabay.com/sound-effects/film-special-effects-book-closing-48311/) | 0.84–1.22 sn kesildi, mono 48 kHz, −2.1 dB, tepe −3 dBFS |

- Not defteri açılırken seslendirme çalmıyor, o yüzden ipucu kağıdındaki −6 dBFS sınırı burada gerekmedi;
  seviye `Kagit_Alma_*` seslerine (−25…−29 LUFS) yakın tutuldu.
- Kapanırken yeniden açılırsa (yarıda) açma sesi tekrar çalmıyor; kapak zaten açık.
- Kendi sesini koymak istersen aynı adlarla değiştirmen yeterli.

## Gaz lambası sesleri (13 Aralık, yeni)

Fener izindeki lambalar ve ahırın önündeki lamba sönerken çalıyor (`LampOutFx`). 3B, SFX kanalı, volume 0.8; izdekiler
45 m'ye, ahırdaki 90 m'ye kadar duyuluyor. Hepsi **Pixabay**'den (Pixabay İçerik Lisansı), yükleyen freesound_community.

| Dosya | Süre | Ne zaman | Kaynak | Yapılan |
|---|---|---|---|---|
| `Sfx/Lamp/Lamba_Titreme` | 0.75 sn | alev titremeye başlarken | [flame flicker foley](https://pixabay.com/sound-effects/film-special-effects-flame-flicker-foley-65697/) | 12.20–12.95 sn kesildi, mono 48 kHz, +10 dB, tepe −10 dBFS |
| `Sfx/Lamp/Lamba_Sonme` | 1.5 sn | söndüğü an | [blowing out candle.wav](https://pixabay.com/sound-effects/film-special-effects-blowing-out-candlewav-14441/) + [Match Sizzle 01](https://pixabay.com/sound-effects/film-special-effects-match-sizzle-01-86275/) | üfleme 0.24–0.74 sn (+2 dB), altında 90 ms sonra başlayan kısık cızırtı; mono 48 kHz, tepe −3 dBFS |

- Ahır lambasında "püf"ten 1 sn sonra kapı çarpıyor; "püf" ondan kısık kalmalı.
- Kendi sesini koymak istersen aynı adlarla değiştirmen yeterli.

## Çalışma odası çekmecesi (13 Aralık, yeni)

`Sfx/Drawer/Cekmece_Firlama` (0.95 sn): çekmece kendi kendine fırlarken (`DeskScare`), 3B, SFX, volume 1, 30 m. Kaynak
**Pixabay** (Pixabay İçerik Lisansı): [desk drawer open/slam](https://pixabay.com/sound-effects/household-desk-drawer-open-slam-93149/),
1.80–2.75 sn; kayma kısmı +14 dB, çarpma +3 dB, mono 48 kHz. Çarpma 0.2. saniyede, çekmecenin durduğu ana denk geliyor.
Lamba her karardığında `Sfx/Lamp/Lamba_Titreme` kısık çalıyor (volume 0.5).

## Eve varış sesleri (13 Aralık, yeni)

`Sfx/Arrival`, hepsi **Pixabay** (Pixabay İçerik Lisansı), mono 48 kHz, `ArrivalScare` çalıyor. Kulakla dinlenmedi.

- `Kapi_Vurma` (0.6 sn, tek vuruş; oyunda 0.75 sn arayla üç kez): [doorknock heavy](https://pixabay.com/sound-effects/household-doorknock-heavy-107879/)
  1.92–2.52 sn, altına [knocking 3 times](https://pixabay.com/sound-effects/household-knocking-3-timesv2-deeper-102952/) vuruşunun bası. Volume 1, 45 m.
- `Posta_Kapak_01–03` (0.4–0.55 sn): [metal mailbox opening and closing](https://pixabay.com/sound-effects/household-metal-mailbox-opening-and-closing-80342/)
  1.22, 4.32 ve 8.03. saniyeler. Volume 0.45–0.7, 60 m.
- Pencere yanarken var olan `Korku_Vurgu_Bas_02` kısık çalıyor (volume 0.5).

## Planlanan gerilim olayları (taslak, henüz yapılmadı)

Oyunun ortasındaki keşif bölümüne gerilim eklemeyi düşünüyoruz. Fikir aşamasında; yapılacaklar kesinleşince tam liste
ve zamanlar gelecek. Şimdiden hazırlanabilecekler (hepsi oyun içi, 3D, SFX kanalı):

| Olay | Ses | Not |
|---|---|---|
| Üst kattan / tavandan biri yürüyor | tahta zeminde yavaş ayak sesleri, 3–4 adım, 3–4 varyasyon | uzaktan, tavanın arkasından duyulur gibi (boğuk); hızlı değil, sakin yürüyüş daha ürkütücü |
| Aynı yerden tek sesler | tek tahta gıcırtısı, duvara tek vuruş, bir şeyin yere düşmesi (küçük, tok) | her biri 2–3 varyasyon, arada bir rastgele çalacak |
| Uzakta kapı kapanması | iç kapının sertçe kapanması, başka bir odadan | yankılı, uzak |
| Sallanan sandalye kendi kendine | eski ahşap sandalyenin ritmik gıcırtısı (loop) | `RockingChair` üstünden çalacak; ritim yavaş |
| Fener pili azalıyor | fenerin titreme / cızırtı sesi (yukarıdaki listede de var), pilin bitme "tık"ı | fener titrerken çalacak; kısa ve kuru |

Ahır olayındaki ayak sesi (`BarnScare.woodSteps`) ile aynı tahta zemin karakterinde olursa oyun boyunca "aynı kişi"
hissi verir.

### İlerledikçe değişen ev (karar verildi, kodu henüz yok)

Ev, bulunan ipucu sayısına göre üç evrede değişecek (2, 4, 6 ipucu). Tasarım:
`docs/superpowers/specs/2026-11-28-degisen-ev-design.md`. Değişiklikler oyuncu bakmıyorken olur; çoğunu oyuncu
yalnızca **sesten** anlar, o yüzden bu sesler önemli. Yukarıdaki tabloya ek olarak:

| Evre | Ses | Not |
|---|---|---|
| 1 | kapının kendi kendine aralanması: yavaş, uzun bir menteşe gıcırtısı (2–3 sn) | uzak, hafif; "bana mı öyle geldi" kadar |
| 1 | sönük bir gaz lambasının kendi kendine yanması: fitilin tutuşma "fıss"ı ve camın tıkırdaması | sessiz denecek kadar küçük; oyuncu genelde sesi duyup döner |
| 2 | açık kapının başka odada kapanması | tabloda "uzakta kapı kapanması" olarak var; daha sert olabilir |
| 2 | sallanan sandalye, boşken | tablodaki loop; birkaç salınım sonra yavaşlayıp durur |
| 3 | kilerin altından tok vuruş ve sürtünme (ağır bir şey sürükleniyor) | aşağıdan, boğuk; 2–3 varyasyon |

Bunlara ek olarak Wayne'in iki kısa iç sesi gelecek (biz üreteceğiz, ipucu seslendirmeleriyle aynı ses ve seviye).

## Gelen sesler ve duyulma mesafesi (2 Aralık, yeni)

**Gelen ve çalışan sesler** (`Assets/Resources/` altından kodla yükleniyor; aşağıdaki 29 Kasım listesinde bunlar hâlâ
eksik görünüyor, geçerli durum bu tablo):

| Ses | Dosya | Kalan |
|---|---|---|
| Ayak sesi | `Footsteps/Footstep_Boot_*` (15 dosya) | tek set, her zeminde aynı; zemine göre setler ve zıplayıp inme sesi yok |
| Anahtar alma | `Keys/Anahtar_Alma_01–03` | kürek gibi diğer eşyalar sessiz |
| Kilit açma | `Locks/Kilit_Acma` | asma kilit için ayrı ses yok |
| Kilitli kapı | `Locks/Kilitli_Kapi` | yalnızca `KeyLock` olan kapılarda çalıyor; ön dış kapı sessiz |
| Kağıt alma | `Paper/Kagit_Alma_01–07` | ipucu alınınca tek açılış sesi bu; geçici `Paper_Unfold` bağlantısı kaldırıldı (kat, çevirme ve kapanma sesleri hâlâ geçici) |

Yeni ihtiyaç: şömine ve çakmak sesleri (`Fireplace` lighterFlickSound, igniteSound, fireLoopSound;
`HeldItems.lighterOpenSound`) boş.

**Duyulma mesafesi düzeltildi.** İnek, tavuk ve çeşme evin her yerinden duyuluyordu. Neden: kaynaklar Unity'nin
*Logarithmic* eğrisini kullanıyordu. Bu eğri Max Distance'tan sonra sıfıra inmez, ses o seviyede sabit kalır. Duvar
boğuklaşması da bu kaynaklarda yoktu. Artık `WorldSound` bileşeni var:

- Max Distance'ta ses tamamen susuyor (inek 60 m, tavuk 30 m; çeşme 40 m'den 28 m'ye indirildi).
- Kaynakla oyuncu farklı kapalı alandaysa ses kısılıp boğuklaşıyor.
- Yakındaki düzeyler değişmedi. Çeşme evin ön duvarının dibinde çok hafif, odalarda duyulmuyor.

**Kural:** sahneye kalıcı bir 3D ses koyarsan AudioSource'un yanına `WorldSound` ekle; Min/Max Distance ve Volume'u
AudioSource'tan ayarla, eğriyi kendisi kurar.

## Lokalizasyon ve seslendirme (5 Aralık, yeni)

Oyun artık Türkçe ve İngilizce oynanıyor (Ayarlar → Dil). **Seslendirme değişmiyor, iki dilde de İngilizce.** Türkçe
modda altyazılar Türkçe çeviri; İngilizce modda altyazılar seslendirmenin kendisi (giriş konuşması ve ipucu yorumları,
ElevenLabs'e verdiğimiz metinle birebir aynı). Bir repliği farklı sözlerle yeniden üretirsek
`Assets/Resources/Localization/strings.txt`'deki İngilizce satırı da değiştirmemiz gerekiyor; yoksa İngilizce altyazı
sesle ayrışır.

## Oyun testinden sonra ses düzeltmeleri (8 Aralık, yeni)

Oyun baştan sona oynandı; şunlar düzeltildi. Senin dosyalarına dokunulmadı, hepsi kod ve sahne ayarı.

- **Ahırda uğultu bastırıyordu.** Ahır çevresindeki korku uğultusu (`Ugultu_Terk_Gecitler`, 2D, dosyası −17 dB RMS)
  ahırın içinde de ~%74 düzeyde çalıyordu: ahır az boğuyor (0.4) ve alçak geçiren filtre bas uğultuyu kesmiyor.
  Samanlık sesleri (−25 dB RMS, 3 m uzakta) altında kalıyordu. `IndoorZone`'a `ambienceGain` eklendi: içerideyken
  dışarıdaki bütün ortam sesleri (uğultu, cırcır, rüzgâr) bu orana iner, kenarda yumuşak geçer. Ahırda **0.2**
  (uğultu 0.37 → 0.074, yaklaşık −14 dB). Diğer kapalı alanlarda 1 (değişmedi).
- **Jenerikten ana menüye dönünce menü sesleri çıkmıyordu.** Oyun sonu sinematiği Music, Ambience, UI ve Cinematic
  kanallarını susturuyor; menüye dönüşte bu susturma kalkmıyordu. Menünün geçiş/tık sesleri (UI) sessizdi, ikinci
  oyunda giriş sinematiği ve ortam sesleri de sessiz kalacaktı. Artık dönüşte bütün susturmalar kalkıyor, oyuncunun
  Ayarlar'daki seviyeleri korunuyor.
- **Perdesi değiştirilen tek seferlik seslerin sonu kesiliyordu.** Korku noktaları (0.8–0.95 perde) ve rastgele
  korku sesleri, kaynak klibin süresi dolunca silindiği için kalın perdede kuyruklarının ~%5–20'sini kaybediyordu.
  `GameAudio.PlayAt` artık perdeyi alıp süreyi ona göre uzatıyor (ayak sesi ve şömine de aynı yoldan).
- **Kazı sessizdi.** `DigSpot`'ta kürek sesi ve "yakında ayak sesi" atanmamıştı, kodda yedek yoktu. Şimdilik
  `Resources/Footsteps` (toprak adımları) kalın perdeyle (0.7–0.8) her ~0.6 sn kürek vuruşu gibi çalıyor; kazının
  ortasında oyuncunun 6 m arkasında üç adım duyuluyor. Ayrıca adımların yeri `Camera.main`'e göre hesaplanıyordu
  (oyunda boş döner); artık oyuncunun kamerasına göre.
- **Bodrum merdiveni sessizdi.** Merdivende oyuncu script'le taşındığı için normal adım sesi yok, gıcırtı listesi de
  boştu. Şimdilik `Resources/Footsteps_Ev` (ahşap adımlar) her basamakta çalıyor.
- **Merdiven ve sallanan koltuk mikseri atlıyordu** (`PlayClipAtPoint`): Ayarlar'daki efekt sesi bunları
  etkilemiyordu. Artık SFX grubundan çalıyorlar.
- **Ahır olayında gerilim oturmuyordu.** Oyun testinde "ahırdaki gerilim hissiyatını tam alamıyoruz" dendi.
  Nedenleri: bekleyişteki "adımlar" tek bir dolap gıcırtısıydı (`Cabinet_Creak`, her seferinde aynı), uğultu kısılınca
  bekleyiş boş kaldı, patlamada vurgu yoktu, kaçan adımlar (`woodSteps`) atanmamıştı ve korkuluk 1.3 sn görünüyordu.
  Yeni dosya eklenmedi, projedeki seslerle kuruldu:

  | An | Ne çalıyor | Seviye |
  |---|---|---|
  | bekleyiş, her öbek | `Footsteps_Ev` ahşap adımlarından 2–3 yavaş adım (0.5 sn arayla, perde 0.85–0.95), samanlık kenarında oyuncunun önünde; öbeklerin %40'ında sonda kısık gıcırtı (`loftSteps`) | 0.6 → 0.44 |
  | bekleyiş boyunca | `Korku/Ugultu/Ugultu_Derin` (2D döngü), 8 sn'de yavaşça yükselir | 0 → 0.3 |
  | sessizlik (2 sn) | uğultu ~0.25 sn'de kesilir; kalp atışı kısık başlar | kalp 0.21 |
  | 0.8 (balyalar) | kalp atışı tam sese çıkar | 0.7 |
  | 0.9 (korkuluk belirir) | `Korku/Ani/Korku_Vurgu_Cok_Bas`, korkuluğun yerinden | 0.8 |
  | 1.0 | samanlıkta uzaklaşan 6 hızlı ahşap adım (0.26 sn arayla, `woodSteps` boşken) | 0.8 → 0.35 |
  | 4.2 | kontrol döner (eskiden 3.2); korkuluk 2.3 sn ekranda kalır | — |
  | 5.7 → 8.7 | kalp atışı söner | — |

  Hepsi SFX kanalında. Seviyeler `BarnScareMath`'te (`DroneGain`, `HeartGain`), testleri var.

**Senden istenenler (bu düzeltmelerden çıkan):**

| Ses | Nereye | Not |
|---|---|---|
| Kürek toprağa giriyor, 3–4 varyasyon (ya da döngü) | `DigSpot.digLoop` | şu an toprak adımları yerine çalıyor |
| Merdiven basamağı gıcırtısı, 3–4 varyasyon | `LadderStairs.creaks` (üst ve alt giriş) | şu an ev içi ahşap adımlar |
| Sallanan koltuk gıcırtısı, 2–3 varyasyon | `RockingChairSeat.creaks` | hâlâ boş, koltuk sessiz |
| Samanlık adımları, 4–5 varyasyon (ağır, yavaş, ahşap) | `BarnScare.stepClips` | şu an ev içi ahşap adımlar çalıyor; ahıra özel daha ağır bir set olursa daha iyi |
| Samanlık tahta gıcırtısı, 2–3 varyasyon | `BarnScare.loftSteps`, `afterCreaks`, `creak` | hâlâ `Cabinet_Creak` (son sahnenin gıcırtısı); sonda aynı sesi duymak son sahnenin etkisini azaltıyor |
| Samanlıkta kaçan adımlar (hızlı, uzaklaşan, ~1.5 sn) | `BarnScare.woodSteps` | şu an ahşap adımlardan 6 hızlı adım kuruluyor |

### Yukarıdaki tablonun sesleri (13 Aralık, yol haritası 1.6): dosyalar hazır, HENÜZ BAĞLANMADI

Pixabay'den (Pixabay İçerik Lisansı), kırpılmış, mono 48 kHz wav. Sahne alanlarına atanmadı, oyunda denenmedi, kulakla dinlenmedi.
Sayfa adresi: `https://pixabay.com/sound-effects/<ad>/`.

| Dosya (`Assets/Sfx/`) | Bağlanacağı alan | Kaynak ve kesit başlangıcı (sn) | Tepe |
|---|---|---|---|
| `Barn/Samanlik_Gicirti_01–05` | `BarnScare.creak`, `loftSteps`, `afterCreaks` | `household-floorboard-creak-01-499645`, `-02-499644`, `-03-499651`, `household-086133-wood-creak-single-v1-41402`, `film-special-effects-wood-creak-single-v3-14657` | −5 dB |
| `Barn/Samanlik_Adim_01–05` | `BarnScare.stepClips` | `household-boots-on-floor-61079`: 3.66, 4.33, 5.02, 6.28, 12.57 (bas +5 dB) | −3 dB |
| `Barn/Samanlik_Kacis` | `BarnScare.woodSteps` | `household-field-recording-wood-stairs-going-running-29736`: 16.9, 1.95 sn, sona doğru kısılıyor | −3 dB |
| `Dig/Kazi_01–05` | `DigSpot` (yeni alan gerekir) | `film-special-effects-digging-with-shovel-63069`: 2.05, 5.42, 8.65, 15.6; `film-special-effects-shovel-digging-1-374005`: 16.05 | −3 dB |
| `Stairs/Merdiven_01–06` | `LadderStairs.creaks` (`Inis_Ust`, `Inis_Alt`) | `household-creaky-wooden-steps-down-and-up-74815`: 0.48, 1.87, 3.0, 6.35, 8.38; `household-creaky-stairs-fx-64729`: 5.5 | −3 dB |
| `Chair/Koltuk_Gicirti_01–03` | `RockingChairSeat.creaks` | `household-antique-rocking-chair-77567`: 2.25, 5.6, 15.15 | −4 dB |

Kalan iş: `DigSpot`'a ayrı kürek sesi alanı (arkadaki üç adım toprak adımı olarak kalmalı, kürek vuruşlarında 0.7–0.8 perde
kullanılmamalı), alanların sahnede atanması, bağlantı testi, oyunda deneme. Yeni sesleri `Resources/Barn`'a koyma: oradaki her
dosya balya düşme sesi olarak çalınıyor.

## Oyun incelemesinden: eksik oyun içi sesler (29 Kasım, yeni)

Oyun baştan sona oynandı (tamamı `docs/oyun-incelemesi.md`). Oyun içindeki etkileşimlerin neredeyse hiçbiri ses
çıkarmıyor: Inspector'daki ses alanları boş ve kod boş alanda sessiz kalıyor. Yedek ses sadece kırılan camda var;
o da kodla üretilen bir ses. Sen dosyaları verince alanlara biz bağlarız. Öncelik sırasıyla:

### 1. Oyuncunun ayak sesi (en önemlisi)

Şu an hiç yok; bunu çalan bir sistem de yok, kodunu biz yazacağız. Gereken:

- Zemine göre ayrı setler, her biri 6–8 tek adım (aynı ses arka arkaya tekrar etmesin diye):
  - toprak/çakıl: avlu ve yollar;
  - çimen/tarla;
  - ahşap: ev, ahır, kulübe; hafif gıcırtılı olabilir;
  - taş: bodrum ve taş oda.
- Yürüme, koşma ve eğilme ayrı çalınacak. Koşma için daha sert adımlar olursa iyi; eğilmeyi biz kısık çalarız.
- Zıplayıp yere inme: her zemin için 1–2 ses.
- Gelene kadar dışarıda geçici olarak `Assets/Sfx/Intro/Footsteps_Gravel.mp3` kullanılabilir.

### 2. Etkileşim sesleri

| Ne | Kaç tane | İstenen ses | Not |
|---|---|---|---|
| Kapı açılma / kapanma | 15 kapı | ahşap kapı menteşesi; açılma ve kapanma ayrı | `Assets/Sfx/Intro/Door_Open.mp3` ve `Door_Close.mp3` araba kapısı; ev kapısına uymaz |
| Kilitli kapıyı zorlama | 15 kapı | kolu çevirip kilide takılma, kısa | |
| Çekmece açılma / kapanma | 58 | ahşap kayma, sonda küçük tık; 2–3 varyasyon | çok sık duyulacak, yorucu olmasın |
| Anahtarla kilit açma | 4 kapı | anahtarın kilitte dönmesi | arka kapı, veranda, çalışma odası, yatak odası |
| Asma kilit açma | 2 | paslı asma kilidin açılıp düşmesi | kulübe ve bodrum kapağı |
| Eşya alma | 6 | anahtar şıngırtısı (4 anahtar, korkuluk cebi); kürek için ayrı, ağır ses | |
| Sürgülü ahır kapısı | 1 | paslı rayda uzun sürtünme | |
| Ahır kapısının rüzgârda çarpması | 1 | uzaktan duyulan tahta çarpma; 2–3 varyasyon | **önemli:** oyuncuyu uzaktan ahıra çeken ses bu |
| Kazı | 1 | küreğin toprağa girmesi, döngü (loop) | 3 sn basılı tutulurken çalar |
| Kazı sırasında arkada adım sesi | 1 | birkaç yavaş adım, toprakta | kazının ortasında, gerilim için |
| Kulübe kapısının arkadan kapanması | 1 | yavaş gıcırtı, sonda çarpma | |
| Kiler rafını itme | 1 | ağır ahşabın taş zeminde sürtünmesi, cam kavanoz tıkırtısı | |
| Bodrum merdiveni | 2 | basamak gıcırtıları, 3–4 varyasyon | |
| Sallanan sandalye (oturunca) | 1 | sallanma gıcırtısı, 2–3 varyasyon | "değişen ev"deki boş sandalye sesiyle aynı olabilir |
| Ahır korkusu: samanlıkta adım ve hışırtı | 1 | ahşap üstünde ağır adım; saman hışırtısı | samanlık adımları (`loftSteps`) dolu; bu ikisi boş |

### 3. Ortam ve müzik

- **İç mekân ortam sesleri yok.** Dışarıda rüzgâr, cırcır böceği, tarlada kargalar ve çeşme var. Evin, ahırın içinin,
  kulübenin ve bodrumun kendi sesi yok; içeride dış ses sadece boğuklaşıyor, yani neredeyse sessizlik. İstenen
  döngüler:
  - ev: ahşap çatırtıları, uzak rüzgâr uğultusu;
  - ahır içi: tahta gıcırtısı, hayvan kıpırtısı;
  - bodrum: alçak bir uğultu, damlama.
- **Gerilim vurguları.** Oyun içinde müzik neredeyse yok. Üç önemli an için kısa vurgu sesleri (1–3 sn) isteniyor:
  - kazıda kürek metale çarpınca;
  - aile fotoğrafı açılınca ("Bu ceket. Benimkinin aynısı.");
  - bodrum kapağı açılınca.
- **Ana menü müziği artık çalıyor (29 Kasım).** `Assets/Sfx/MainMenuTheme_creepy_subtle_lesshiss_long70_varied.mp3`
  önceden hiçbir yere bağlı değildi; şimdi menüde radyo parazitinin altında çalıyor:
  - Music kanalından, ses düzeyi 0.6, döngüde;
  - 3 sn'de yükseliyor; Başla'ya basınca 1.9 sn'de sönüyor.
  - Döngü: klip 70.3 sn ve başta ~1 sn'de yükselip sonda 66.3 sn'den itibaren ~4 sn'de sönüyor. Müzik sonuna kadar
    çalıyor, sonra 8 sn sessizlik, sonra baştan başlıyor (`MainMenu` → `musicLoopGap`; 5 Aralık). Önceki üst üste
    binen döngü müziğin hiç bitmeden yeniden başlaması gibi duyuluyordu.
  - Ana menüdeki radyo paraziti artık sadece geçişlerde çalıyor: menü açılırken ilk 1.6 sn (`staticHoldOnOpen`),
    sonra susuyor; Başla'ya basınca parazit dalgası olarak geri geliyor. Neden: müzik neredeyse tamamen bas (tiz
    bileşeni yok denecek kadar az), parazit ise geniş bantlı tiz hışırtı. Parazit 0.12'ye (≈ −5 dB) kısıldığında
    bile tiz aralığın tamamını kapladığı için müziğin üstüne biniyormuş gibi duyuluyordu. Düzeyi 0.12
    (`RadioUiAudio` → `staticVolume`). Duraklatma menüsündeki parazit (0.154) değişmedi.
  - Kulakla dinlenip ayarlanmadı. Düzeyleri parazitle birlikte dinleyip `musicVolume` ve `staticVolume`'u
    ayarlayabilirsin.
- **Ahır korkusu, son sahnenin gıcırtısını kullanıyor** (`Cabinet_Creak`). Oyuncu sonda aynı sesi tanırsa son
  sahnenin etkisi azalır. Ahır için ayrı bir gıcırtı istenir. (Balya düşme sesleri geldi: `Balya_Dusme_01–03`.)

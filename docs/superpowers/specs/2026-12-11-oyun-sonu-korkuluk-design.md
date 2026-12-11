# Oyun sonu: ceket, saat ve korkuluk — tasarım

Tarih: 11 Aralık 2026. Kaynak: oyun testi geri bildirimi. Dolap devrilmesinin yerini alır
(`2026-11-21-oyun-sonu-sinematigi-design.md`, `2026-12-06-son-telefon-design.md`); telefon konuşması aynen kalır.

## Neden

Tester sonda korkuluğun belirip saldırmasını beklemiş; üstüne dolap devrilmesi "tırt" gelmiş, "beklediğim patlamayı
yaşayamadım" demiş. Hikâyeyi de anlamamış, Wayne'in sadece öldüğünü sanmış.

Kullanıcının kararları:

- Dönemeç (her şey Wayne'in zihninde) oyuncuda **güçlü şüphe** bırakmalı, açıkça söylenmemeli.
- Sonda **A seçeneği**: Wayne örtünün köşesini kaldırır ve cesette kendi ceketini ve kendi saatini görür. Döndüğünde
  korkuluk dibindedir, **bir an duraksar, sonra saldırır**. Ekran kararır.
- Yüz gösterilmez (yüz modeli yok); kimlik **ceket kolu ve aynı saat** ile verilir.

## Amaçlar

- Son, oyunun en sert korku anı olsun: dönüş → korkuluk → duraksama → saldırı → siyah.
- Oyuncu cesedin Wayne olduğundan güçlü biçimde şüphelensin: aynı ceket kolu, aynı saat, ikisi art arda görülür.
- Telefon konuşması ve seslendirme aynen kalsın (yeni kayıt yok).

## Amaç olmayanlar

- Yüz modeli, örtünün tamamen kalkması, ceset modeli.
- Silah modeli (bıçak, orak). Saldırı silahsız: korkuluk kameraya atılır.
- Richard'ın repliklerini veya altyazıları değiştirmek.

## Yapılmaması gerekenler (başarısızlık sayılır)

- Dönemecin açıkça söylenmesi (yazı, replik, "hepsi hayaldi" anlamına gelen bir şey).
- Korkuluğun saldırı anında net, uzun süre görünmesi (statik model; yakın planda uzun kalırsa ucuz görünür).
- Ekranın siyaha geçmeden önce saldırının ıskalıyor ya da duvarın içinden geçiyor görünmesi.
- Oyuncunun kendi ses ayarlarının sonradan bozulması (mevcut susturma düzeni korunur).

## Akış (konuşma aynı, zamanlar konuşmaya bağlı)

| An | Ne olur |
|---|---|
| W3'ten önce | Wayne çömelir, örtünün başa yakın köşesine uzanır, köşeyi ~1 sn'de geri çeker. Altında ceket kolu, el ve bilekte saat görünür. |
| W3 "Ceketi... benimkinin aynısı." | Kamera cesedin bileğinden Wayne'in kendi sol bileğine iner: aynı saat. Replik boyunca orada kalır. |
| R4 "Çık oradan. Hemen." | Kamera cesede geri döner. Ardından mevcut sessizlik (kalp atışı) ve R5 "Wayne?" |
| Gıcırtı | Arkadan tahta gıcırtısı (mevcut gıcırtı sesi). |
| Dönüş (~0.4 sn) | Wayne arkasına döner; fener korkuluğu ~1.5 m ötede, yüz hizasında aydınlatır. Dönüş bitince vurgu sesi. |
| Duraksama (~1.2 sn) | Korkuluk kıpırdamaz; kamera hafif titrer, nefes tutma sesi. |
| Fener titrer (~0.3 sn) | Fener iki kez söner/yanar. |
| Saldırı (~0.35 sn) | Korkuluk hızla kameraya atılır; temas anında darbe sesi ve ekran siyah. |
| Siyah | Mevcut düzen: kulak çınlaması, Richard R6–R7 ("Wayne? ...Cevap ver", "...Wayne."), jenerik. |

Dolap artık devrilmez; yerinde durur.

## Yaklaşımlar

- **Seçilen: mevcut sinematiği genişletmek.** Pozlar `EndCinematicBuilder`'da (yeni anlar: köşe çekme, bileğe bakış,
  dönüş sonrası korkuluk), zamanlar `EndCinematicMath.Schedule`'da, oyun içi hareketler (örtü köşesi, korkuluk
  atılması, fener titremesi) `EndCinematic`'te dolabın yapıldığı gibi koddan. Gerekçe: konuşma zamanlaması, susturma
  ve jenerik zaten bu yapıda; yeniden yazmak riskli.
- Yeni ayrı bir sinematik yazmak: konuşma, altyazı, susturma ve jenerik bağlantısı yeniden kurulurdu. Elendi.
- Örtüyü gerçek kumaş gibi canlandırmak (cloth / Blender animasyonu): görüntü daha iyi ama birkaç kat iş ve loş
  ışıkta fark az. Elendi; köşe parçası kayar.

## Kararlar (benim, düzeltilebilir)

- **Örtü köşesi:** örtü modeli tek parça olduğu için ayrı, küçük bir örtü parçası (aynı `Linen_Dirty` malzemesi)
  köşenin üstüne konur; kaldırılan bu parçadır. Gerekirse asıl örtü o köşede hafifçe kaydırılır ki altındaki kol
  ortaya çıksın.
- **Ceset kolu:** sinematikteki kol modelleri (`Forearm_Trim` + `IC_Sleeve`, `Hand_*_Relax_Trim` + `IC_Skin`)
  örtünün altına yatırılır. Wayne'in kolundaki ile aynı ceket malzemesi.
- **Saat:** basit şekillerden (silindir kadran, ince kutu kayış, açık renk kadran yüzü). Aynı saat hem cesedin bileğine
  hem Wayne'in sinematik sol bileğine takılır (rig `ForeL/Wrist`).
- **Korkuluk:** ahırdaki korkuluğun modeli (`FarmSet/Scarecrows/Scarecrow` mesh'i) kopyalanır, başta gizli. Dönüş
  bitince Wayne'in arkasında görünür.
- **Sesler:** vurgu `Resources/Korku/Ani/Korku_Vurgu_Cok_Bas`, darbe `Resources/Korku/Ani/Korku_Darbe`, duraksamada
  mevcut `Sfx/Ending/Breath_Hold`. Hepsi Cinematic kanalından (sessizlikte de duyulsun).
- **Zamanlar:** `EndCinematicMath`'e yeni sabitler: köşe çekme W3'ten 1.6 sn önce başlar, 1.0 sn sürer; bileğe bakış
  W3 başından 0.5 sn sonra; dönüş 0.4 sn; duraksama 1.2 sn; titreme 0.3 sn; atılma 0.35 sn; siyah = temas anı.
  R6 siyahtan 1.6 sn sonra (mevcut).

## Test edilecekler

- `EndCinematicMath`: yeni zaman çizelgesi sırası (köşe < W3 < bileğe bakış < R4 < gıcırtı < dönüş < duraksama <
  titreme < atılma = siyah < R6), konuşmayla çakışmama, dolap açısının sabit kalması.
- Korkuluk atılma eğrisi: hızlanarak kameraya varır; temas anı siyahla aynı.
- Fener titremesi: titreme penceresi dışında fener hep açık.
- Kurulum testleri (`EndCinematicBuildTests`): saat iki yerde var, korkuluk başta gizli, örtü köşesi ve ceset kolu
  sahnede.
- Oyunda: sinematiği uçtan uca oynatıp anahtar anlarda ekran görüntüsü (köşe, bilek, dönüş, duraksama, siyah).

## Kurucuya kalanlar

- Kamera pozlarının ince ayarı (açılar, fenerin yönü), örtü parçasının tam şekli ve yeri, korkuluğun duruş açısı ve
  yüksekliği: sahnede görüntüye bakarak.

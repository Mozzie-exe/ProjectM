# STRAWMAN — performans ölçümü

Yol haritası 1.9 için başlangıç ölçümü. Optimizasyonlardan sonra aynı ölçüm tekrar alınıp bu tabloyla karşılaştırılacak.

## Nasıl ölçülür

1. Proje Ayarları > Player > **Frame Timing Stats** açılır (yalnızca ölçüm derlemesi için; sonra kapatılır).
2. Ayrı bir klasöre derleme alınır (ör. `Builds/PerfTest`).
3. `STRAWMAN.exe -perfbench` ile açılır. `Assets/Scripts/Dev/PerfBench.cs` menüyü ve girişi atlar, oyuncuyu 9 noktaya
   ışınlar; her noktada 2.5 sn ısınma, 4 sn durarak, 4 sn 360° dönerek ölçer. Ahır olayı ölçüm sırasında kapalıdır.
   Fener açıktır, vSync kapalıdır.
4. Sonuç `%USERPROFILE%\AppData\LocalLow\2(B+K)\STRAWMAN\perfbench.txt` dosyasına yazılır, oyun kendini kapatır (~2 dk).

Parametre verilmezse `PerfBench` hiçbir şey yapmaz.

## Ölçüm 1 — 8 Aralık 2026 (optimizasyon öncesi)

RTX 4060, Ryzen 5 5600X, 16 GB, 1920×1080 tam ekran, kalite "PC", Direct3D 12.
GPU süresi D3D12'de raporlanmadı; "batches" sayacı yayın derlemesinde yok. Üçgen sayısı gölge çizimleri dahil.

| Nokta | Hal | Ort. FPS | %1 düşük FPS | En uzun kare (ms) | >50 ms | CPU ms | SetPass | Üçgen | Gölge düşüren |
|---|---|---|---|---|---|---|---|---|---|
| Başlangıç (tarla) | durağan | 232 | 66 | 19.5 | 0 | 4.1 | 251 | 4.0 M | 325 |
| Başlangıç (tarla) | dönerken | 175 | 75 | 17.3 | 0 | 4.8 | 284 | 10.7 M | 375 |
| **Ev önü** | **durağan** | **95** | **55** | 22.2 | 0 | **8.6** | **430** | **30.7 M** | **2071** |
| Ev önü | dönerken | 129 | 72 | 14.4 | 0 | 6.4 | 334 | 16.0 M | 947 |
| Ev salonu | durağan | 142 | 79 | 21.4 | 0 | 5.8 | 294 | 16.9 M | 694 |
| Ev salonu | dönerken | 162 | 100 | 10.5 | 0 | 5.1 | 286 | 12.6 M | 1072 |
| Bodrum | durağan | 146 | 85 | 12.3 | 0 | 5.7 | 250 | 19.1 M | 1951 |
| Bodrum | dönerken | 140 | 75 | 13.9 | 0 | 5.8 | 286 | 16.8 M | 1512 |
| Ahır önü | durağan | 153 | 86 | 16.0 | 0 | 5.2 | 259 | 16.7 M | 1249 |
| Ahır önü | dönerken | 226 | 49 | 22.6 | 0 | 3.8 | 209 | 5.1 M | 625 |
| Ahır içi | durağan | 264 | 58 | 18.3 | 0 | 3.5 | 190 | 3.9 M | 765 |
| Ahır içi | dönerken | 237 | 55 | 20.7 | 0 | 3.9 | 210 | 4.9 M | 593 |
| Kazı yeri | durağan | 266 | 58 | 18.2 | 0 | 3.2 | 210 | 3.2 M | 417 |
| Kazı yeri | dönerken | 240 | 52 | 21.1 | 0 | 3.6 | 205 | 4.7 M | 431 |
| Korkuluk tarlası | durağan | 292 | 58 | 27.3 | 0 | 3.0 | 168 | 3.1 M | 231 |
| Korkuluk tarlası | dönerken | 190 | 56 | 19.0 | 0 | 4.4 | 214 | 7.4 M | 293 |
| Kulübe | durağan | 147 | 90 | 12.1 | 0 | 5.7 | 257 | 14.0 M | 482 |
| Kulübe | dönerken | 184 | 66 | 19.8 | 0 | 4.6 | 216 | 8.6 M | 422 |

### Okuma

- Bu bilgisayarda oyun rahat: en kötü nokta ortalama 95 FPS, hiç 50 ms'yi aşan takılma yok, en uzun kare 27 ms.
- Kare süresi CPU ana iş parçacığı süresine çok yakın: darboğaz çizim komutlarını hazırlamak (kaç nesne, kaç gölge).
- En ağır yer **evin önü**: kare başına 30.7 milyon üçgen ve 2071 gölge düşüren nesne. Tıkanma verisi pişirilmediği
  için evin içindeki her şey (213 bin üçgenlik şamdanlar, kutular) dışarıdan bakarken de, gölgeleriyle birlikte çiziliyor.
  Bodrum ve salon da aynı nedenle 17–19 milyon üçgende.
- %1 düşük FPS çoğu yerde 50–90: ortalamanın 3–4 katı uzun, ~18–27 ms'lik tek tük kareler var. Fark edilir takılma
  değil, ama zayıf bilgisayarda büyür.
- Zayıf ekran kartlarında (GTX 1050, dizüstü tümleşik ekran kartı) 30 milyon üçgen asıl sorun olur; itch oyuncularının
  önemli bir kısmı böyle makinelerde oynar.

### Öncelik (ölçüme göre)

1. Tıkanma verisini pişirmek (ev, bodrum, kulübe, ahır): ev önü ve salondaki üçgen ve gölge sayısını en çok bu düşürür.
2. Ev içindeki aşırı detaylı eşyaları sadeleştirmek (şamdanlar, kutular, saksılar) ve küçük eşyaların gölgesini kapatmak.
3. Gölgeli ışık sayısını azaltmak, sabit ışıkları pişirmek.
4. Sis ve görüş mesafesi, arazi ayarları (tarla noktaları zaten hızlı; bunlar daha çok zayıf makineler için).

## Ölçüm 2 — 8 Aralık 2026 (tıkanma verisi pişirildikten sonra)

Değişiklik: evin 68 duvar ve çatı parçası (en az 2 m yüksek, opak, betiksiz) engel (occluder) yapıldı; kulübe, ahır ve yeni
bodrum zaten işaretliydi. Oyun alanını kapsayan `OcclusionArea_Oyun` (1364 × 50 × 690 m) eklendi. Pişirme: en küçük engel
3 m, en küçük delik 0.25 m; veri 4.6 MB (`Assets/Scenes/SampleScene/OcclusionCullingData.asset`).
Kontrol: 49 noktadan 592 görünüm tıkanma açık ve kapalı çizilip karşılaştırıldı; 591'i birebir aynı, birinde 1 piksel fark.
İlk denemede veranda döşemesi ve basamaklar da engeldi, verandanın kenarında ince şeritler kayboldu; bu yüzden
2 m'den alçak parçalar çıkarıldı.

| Nokta | Hal | Ort. FPS | %1 düşük FPS | En uzun kare (ms) | CPU ms | SetPass | Üçgen (önce → sonra) | Gölge düşüren |
|---|---|---|---|---|---|---|---|---|
| Başlangıç (tarla) | durağan | 190 | 127 | 8.5 | 5.2 | 249 | 4.0 M → 4.0 M | 324 |
| Başlangıç (tarla) | dönerken | 158 | 46 | 28.5 | 5.6 | 281 | 10.7 M → 9.7 M | 370 |
| **Ev önü** | **durağan** | **119** | 72 | 14.5 | **7.2** | 351 | **30.7 M → 19.9 M** | 2071 |
| Ev önü | dönerken | 140 | 75 | 19.7 | 6.5 | 311 | 16.0 M → 12.2 M | 989 |
| Ev salonu | durağan | 132 | 40 | 33.0 | 6.6 | 255 | 16.9 M → 11.9 M | 695 |
| Ev salonu | dönerken | 163 | 52 | 21.0 | 5.4 | 256 | 12.6 M → 9.7 M | 1088 |
| Bodrum | durağan | 155 | 53 | 19.5 | 5.6 | 201 | 19.1 M → 15.5 M | 1948 |
| Bodrum | dönerken | 148 | 53 | 20.0 | 5.9 | 246 | 16.8 M → 13.4 M | 1520 |
| Ahır önü | durağan | 164 | 77 | 20.1 | 5.3 | 225 | 16.7 M → 12.6 M | 1248 |
| Ahır önü | dönerken | 209 | 73 | 17.1 | 4.7 | 202 | 5.1 M → 4.7 M | 634 |
| Ahır içi | durağan | 253 | 165 | 7.4 | 3.9 | 167 | 3.9 M → 3.0 M | 771 |
| Ahır içi | dönerken | 249 | 174 | 8.3 | 4.0 | 178 | 4.9 M → 2.2 M | 594 |
| Kazı yeri | durağan | 223 | 57 | 18.5 | 4.1 | 210 | 3.2 M → 3.2 M | 417 |
| Kazı yeri | dönerken | 208 | 49 | 22.0 | 4.5 | 204 | 4.7 M → 4.6 M | 432 |
| Korkuluk tarlası | durağan | 257 | 85 | 17.6 | 3.8 | 168 | 3.1 M → 3.0 M | 232 |
| Korkuluk tarlası | dönerken | 176 | 50 | 21.9 | 5.1 | 215 | 7.4 M → 7.3 M | 287 |
| Kulübe | durağan | 160 | 49 | 20.9 | 5.4 | 232 | 14.0 M → 11.2 M | 480 |
| Kulübe | dönerken | 202 | 82 | 19.6 | 4.6 | 194 | 8.6 M → 6.4 M | 424 |

### Okuma

- Üçgen sayısı bina çevresinde %20–35 düştü; en ağır nokta (ev önü) 95 → 119 FPS, CPU 8.6 → 7.2 ms.
- FPS değerleri ölçümden ölçüme ±%15 oynuyor (tarla noktaları hiç değişmediği hâlde 232 → 190 ölçüldü); üçgen ve gölge
  sayıları ise her seferinde aynı, karşılaştırmada onlara bakmak daha güvenilir. %1 düşük değerlerindeki iniş çıkışlar
  tek tük uzun karelerden; tıkanmayla ilgisi yok.
- **Gölge düşüren nesne sayısı değişmedi** (ev önünde 2071): tıkanma gölge çizimini azaltmaz. Kalan üçgenlerin büyük kısmı
  gölgeli ışıkların gölge çizimleri. Sıradaki en büyük kazanç: küçük eşyaların gölgesini kapatmak, gölgeli ışık sayısını
  azaltmak ve aşırı detaylı eşyaları sadeleştirmek.

## Ölçüm 3 — 9 Aralık 2026 (performans adımı 1: P1, P4, P5, P6)

Değişiklikler (testleri `Assets/Scripts/Editor/Tests/PerformanceSettingsTests.cs`):

- **P1:** en büyük boyutu 0.6 m'den küçük 390 eşyanın gölgesi kapatıldı (oyuncunun elindekiler ve sinematik objeleri hariç).
  Çoğu çiftlik eşyası (254), yol kenarındaki elektrik hattı parçaları (66) ve yol kenarı eşyaları (46).
- **P4:** sis 70–2305 m yerine 60–180 m; oyuncu kamerasının uzak kesme mesafesi 500 → 250 m. Menü ve sinematik kameraları
  dokunulmadı (sinematik kameralar ayarı oyuncu kamerasından kopyalıyor).
- **P5:** iki arazide ağaç mesafesi 5000 → 300 m, çimen mesafesi 150 → 80 m. Toplu çizim (draw instanced) yalnızca URP
  gölgelendiricili `Terrain_` arazisinde açık. Oyun alanının çoğunu kaplayan `Terrain` özel `Custom/TerrainRandomRotate`
  gölgelendiricisini kullanıyor ve toplu çizimde zemini dokusuz/siyah çiziyor; orada kapalı kaldı.
- **P6:** PC kalitesinde gölge kademesi 4 → 2 (gölge mesafesi 50 m, bölme %25).

Görünüm kontrolü: başlangıç tarlası, ev önü, korkuluk tarlası ve ahır önünden önce/sonra görüntüleri karşılaştırıldı;
fark gözle seçilmiyor (gece karanlığında 180 m ötesi zaten görünmüyordu).

| Nokta | Hal | Ort. FPS (Ölçüm 2 → 3) | %1 düşük FPS | En uzun kare (ms) | CPU ms | SetPass | Üçgen (2 → 3) | Gölge düşüren (2 → 3) |
|---|---|---|---|---|---|---|---|---|
| Başlangıç (tarla) | durağan | 190 → **468** | 176 | 12.9 | 2.1 | 96 | 4.0 M → 1.2 M | 324 → 150 |
| Başlangıç (tarla) | dönerken | 158 → **398** | 105 | 14.2 | 2.2 | 102 | 9.7 M → 2.5 M | 370 → 184 |
| **Ev önü** | **durağan** | 119 → **353** | 238 | 4.6 | 2.4 | 104 | **19.9 M → 6.6 M** | **2071 → 974** |
| Ev önü | dönerken | 140 → **335** | 105 | 14.9 | 2.8 | 98 | 12.2 M → 2.5 M | 989 → 393 |
| Ev salonu | durağan | 132 → **369** | 101 | 11.4 | 2.5 | 85 | 11.9 M → 2.8 M | 695 → 289 |
| Ev salonu | dönerken | 163 → **315** | 97 | 11.7 | 2.8 | 98 | 9.7 M → 3.8 M | 1088 → 522 |
| Bodrum | durağan | 155 → **303** | 170 | 8.2 | 2.5 | 98 | 15.5 M → 8.5 M | 1948 → 867 |
| Bodrum | dönerken | 148 → **362** | 104 | 13.5 | 2.4 | 91 | 13.4 M → 4.4 M | 1520 → 679 |
| Ahır önü | durağan | 164 → **422** | 109 | 12.9 | 2.1 | 79 | 12.6 M → 3.0 M | 1248 → 519 |
| Ahır önü | dönerken | 209 → **462** | 123 | 9.4 | 2.0 | 89 | 4.7 M → 2.2 M | 634 → 268 |
| Ahır içi | durağan | 253 → **528** | 387 | 3.3 | 1.9 | 76 | 3.0 M → 1.9 M | 771 → 400 |
| Ahır içi | dönerken | 249 → **465** | 122 | 10.8 | 1.9 | 84 | 2.2 M → 1.4 M | 594 → 297 |
| Kazı yeri | durağan | 223 → **446** | 116 | 10.8 | 1.9 | 102 | 3.2 M → 1.5 M | 417 → 163 |
| Kazı yeri | dönerken | 208 → **420** | 119 | 9.8 | 2.1 | 102 | 4.6 M → 2.9 M | 432 → 187 |
| Korkuluk tarlası | durağan | 257 → **411** | 111 | 10.4 | 2.1 | 95 | 3.0 M → 2.4 M | 232 → 96 |
| Korkuluk tarlası | dönerken | 176 → **444** | 110 | 11.5 | 1.9 | 83 | 7.3 M → 2.3 M | 287 → 79 |
| Kulübe | durağan | 160 → **134** | 95 | 10.7 | **7.4** | 65 | 11.2 M → 0.3 M | 480 → 191 |
| Kulübe | dönerken | 202 → **119** | 69 | 20.4 | **8.4** | 77 | 6.4 M → 0.8 M | 424 → 173 |

### Okuma

- Kulübe dışındaki her noktada FPS 2–3 katına çıktı; CPU süresi 4–7 ms'den ~2 ms'ye indi. En ağır nokta (ev önü)
  119 → 353 FPS. Gölge düşüren nesne sayısı yarıdan fazla, üçgen sayısı %40–80 azaldı.
- 50 ms'yi aşan kare yine yok; en uzun kare 3–15 ms (kulübede dönerken 20 ms).
- **Kulübe kötüleşti** (160 → 134 FPS): üçgen 11.2 M'den 0.3 M'ye düştüğü hâlde CPU süresi 5.4 → 7.4 ms. Çizim değil,
  o noktadaki başka bir iş (betik, fizik ya da ses) pahalı görünüyor; ayrıca incelenmeli. Kulübe ölçümün son noktası
  olduğu için ölçüm sırasının etkisi de ayrıca kontrol edilmeli.

### Kulübe incelemesi — 9 Aralık 2026

Play modunda kulübe ile ahır içi karşılaştırıldı: kulübede betiklerin `Update` süresi 7.0 ms, ahırda 0.6 ms. Betik türleri
tek tek kapatılınca sürenin neredeyse tamamı (6.2 ms) `PlayerMovement.Update` içindeki iki `CharacterController.Move`
çağrısından çıktı. Neden: oyuncunun başının ~35 cm üstünde asılı fenerin (`Lantern_01.006`) 30.830 üçgenlik, dışbükey
olmayan ağ çarpıştırıcısı. Fener kapatılınca tek `Move` 2.86 ms'den 0.25 ms'ye indi. Yavaşlık ölçüme özgü değil: oyuncu
kulübenin ortasından her geçtiğinde oluyordu.

Düzeltme: 2 m'den küçük, 2000 üçgenden ağır 22 eşyanın ağ çarpıştırıcısı, eşyanın sınırlarına oturan kutu çarpıştırıcıyla
değiştirildi (20'si kulübe içi/dışı, ocak üstü ve kapağı evde). Hiçbiri betikli değil; toplanabilir eşyalar ve ipuçlarıyla
çakışan kutu yok. Test: `PerformanceSettingsTests.SmallProps_HaveNoHeavyMeshColliders`.

Sonuç (editörde): kulübede tek `Move` 2.86 → 0.019 ms.

## Ölçüm 4 — 9 Aralık 2026 (ağır çarpıştırıcılar kutuya çevrildikten sonra)

Aynı bilgisayar ve ayarlar. Kulübe dışındaki noktaların sahnesi Ölçüm 3'le neredeyse aynı (yalnızca evdeki ocağın iki
parçası değişti).

| Nokta | Hal | Ort. FPS (Ölçüm 3 → 4) | %1 düşük FPS | En uzun kare (ms) | CPU ms (3 → 4) |
|---|---|---|---|---|---|
| Başlangıç (tarla) | durağan | 468 → 481 | 125 | 9.0 | 2.1 → 1.7 |
| Başlangıç (tarla) | dönerken | 398 → 438 | 121 | 9.8 | 2.2 → 2.0 |
| Ev önü | durağan | 353 → 410 | 268 | 4.6 | 2.4 → 2.0 |
| Ev önü | dönerken | 335 → 462 | 127 | 8.4 | 2.8 → 1.9 |
| Ev salonu | durağan | 369 → 528 | 137 | 7.9 | 2.5 → 1.7 |
| Ev salonu | dönerken | 315 → 455 | 127 | 11.4 | 2.8 → 1.9 |
| Bodrum | durağan | 303 → 344 | 223 | 4.8 | 2.5 → 2.2 |
| Bodrum | dönerken | 362 → 404 | 126 | 8.7 | 2.4 → 2.2 |
| Ahır önü | durağan | 422 → 517 | 138 | 11.0 | 2.1 → 1.7 |
| Ahır önü | dönerken | 462 → 467 | 125 | 8.9 | 2.0 → 1.8 |
| Ahır içi | durağan | 528 → 492 | 140 | 7.5 | 1.9 → 1.7 |
| Ahır içi | dönerken | 465 → 486 | 134 | 8.0 | 1.9 → 1.7 |
| Kazı yeri | durağan | 446 → 476 | 131 | 8.9 | 1.9 → 1.7 |
| Kazı yeri | dönerken | 420 → 451 | 117 | 12.6 | 2.1 → 1.8 |
| Korkuluk tarlası | durağan | 411 → 446 | 117 | 8.9 | 2.1 → 1.8 |
| Korkuluk tarlası | dönerken | 444 → 505 | 121 | 11.6 | 1.9 → 1.7 |
| **Kulübe** | **durağan** | **134 → 656** | 494 | 2.7 | **7.4 → 1.5** |
| **Kulübe** | **dönerken** | **119 → 623** | 376 | 15.4 | **8.4 → 1.6** |

### Okuma

- Kulübe en yavaş noktadan en hızlı noktaya çıktı: 134 → 656 FPS, CPU 7.4 → 1.5 ms.
- Artık her noktada CPU süresi 1.5–2.2 ms; en kötü ortalama 344 FPS (bodrum), en uzun kare 15 ms, 50 ms'yi aşan kare yok.
- Diğer noktalardaki artış büyük olasılıkla ölçümden ölçüme oynama (Ölçüm 2'de de ±%15 görülmüştü); üçgen ve gölge
  sayıları Ölçüm 3'le aynı.

## Ölçüm 5 — 9 Aralık 2026 (Adım 3: P2 lamba gölgeleri, A4 kalite seviyeleri)

Değişenler:

- **P2:** kavşaktaki 15 sokak lambasının gölgesi kapatıldı. Bu lambalar çiftlikten ~100 m uzakta ve sisin içinde.
  Işıkları ve titremeleri duruyor; açık/kapalı ekran görüntüleri gözle ayırt edilemiyor. Pişirme yapılmadı,
  çünkü titreyen ışık pişirilemiyor.
- **A4:** kalite seviyeleri artık Düşük / Orta / Yüksek. Ayarlar menüsüne "Kalite" satırı eklendi.

| | Düşük | Orta | Yüksek (varsayılan) |
|---|---|---|---|
| Çözünürlük | %80 | %100 | %100 |
| SSAO | kapalı | kapalı | açık |
| Ay gölgesi | 1 kademe, 1024 | 2 kademe, 2048 | 2 kademe, 2048 |
| Lamba gölgeleri | kapalı | açık, 1024 | açık, 2048 |

Ölçüm Yüksek seviyede, aynı bilgisayarda yapıldı. İki kez koşuldu: ilk koşuda Unity editörü arka planda ~1,7 çekirdek
kullanıyordu ve her nokta (kulübe dahil) ~0,4 ms yavaş çıktı. Tablodaki değerler ikinci koşudan.

| Nokta | Hal | Ort. FPS (Ölçüm 4 → 5) | En uzun kare (ms) | CPU ms (4 → 5) |
|---|---|---|---|---|
| Başlangıç (tarla) | durağan | 481 → 546 | 10.7 | 1.7 → 1.8 |
| Başlangıç (tarla) | dönerken | 438 → 478 | 9.8 | 2.0 → 1.9 |
| Ev önü | durağan | 410 → 421 | 3.5 | 2.0 → 1.9 |
| Ev önü | dönerken | 462 → 478 | 8.2 | 1.9 → 1.9 |
| Ev salonu | durağan | 528 → 451 | 12.5 | 1.7 → 1.9 |
| Ev salonu | dönerken | 455 → 391 | 9.7 | 1.9 → 2.2 |
| Bodrum | durağan | 344 → 340 | 4.8 | 2.2 → 2.2 |
| Bodrum | dönerken | 404 → 402 | 14.8 | 2.2 → 2.2 |
| Ahır önü | durağan | 517 → 419 | 11.7 | 1.7 → 2.0 |
| Ahır önü | dönerken | 467 → 434 | 10.2 | 1.8 → 2.1 |
| Ahır içi | durağan | 492 → 417 | 12.1 | 1.7 → 2.1 |
| Ahır içi | dönerken | 486 → 404 | 8.7 | 1.7 → 2.4 |
| Kazı yeri | durağan | 476 → 424 | 10.3 | 1.7 → 2.0 |
| Kazı yeri | dönerken | 451 → 396 | 12.3 | 1.8 → 2.2 |
| Korkuluk tarlası | durağan | 446 → 406 | 10.8 | 1.8 → 2.2 |
| Korkuluk tarlası | dönerken | 505 → 420 | 10.1 | 1.7 → 2.1 |
| Kulübe | durağan | 656 → 523 | 3.4 | 1.5 → 1.9 |
| Kulübe | dönerken | 623 → 500 | 16.2 | 1.6 → 2.0 |

### Okuma

- Yüksek seviyede belirgin bir fark yok. Bu bilgisayarda kareler CPU'ya bağlı (1,8–2,4 ms) ve ölçüm noktalarının hiçbiri
  kavşakta değil. Farklar, lambaların hiç görünmediği kulübede de aynı yönde olduğu için ölçümden ölçüme oynama sayılmalı.
- 50 ms'yi aşan kare yok; en kötü ortalama 340 FPS (bodrum).
- Düşük ve Orta seviyelerin kazancı zayıf ekran kartlarında görülür; bu bilgisayarda ölçülmedi.

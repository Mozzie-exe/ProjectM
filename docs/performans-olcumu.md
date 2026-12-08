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

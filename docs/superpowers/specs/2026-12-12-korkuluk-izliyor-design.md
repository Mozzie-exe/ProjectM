# Korkuluk izliyor: yol ve tarla olayları — kısa tasarım

Tarih: 12 Aralık 2026 · Durum: uygulandı (12 Aralık), kullanıcının oynaması bekleniyor · Yol haritası: 1.3

## Neden

Uzun yürüyüşler boş. Ev–ahır yolu 271 m ve üzerinde yalnızca bir ses noktası var; tarladaki dört korkuluk hiçbir şey
yapmıyor. Aile fotoğrafının arkasında "Korkuluk onu hep izliyor" yazıyor ama ahır dışında oyun bunu göstermiyor.

## Hedefler

- İki yürüyüşte de oyuncu "izleniyorum" desin.
- Ahırdaki korkuluk ve oyunun sonundaki korkuluk daha güçlü gelsin: oyuncu korkuluğu önceden tanımış olsun.

## Hedef olmayanlar

- Kovalama, hasar, kamera çekme, kontrolü alma, ani vurgu sesi. Bunlar ahıra ait.
- Yeni ses dosyası ya da yeni korkuluk modeli (yüz, aşağıda, basit parçalardan).

## Kaçınılacaklar

- Oyuncu bir korkuluğun döndüğünü ya da kaybolduğunu **görürse** iş başarısızdır.
- Anahtarı taşıyan korkuluk (`Korkuluk_Cebi`, 190, 386) yer değiştirirse ya da cebine ulaşılamazsa iş başarısızdır.
- Ahır olayından önce yakından bir korkuluk gösterilirse ahırın sürprizi azalır; yoldaki korkuluk hep uzak kalır.

## Yaklaşımlar

1. **Tek fikir: korkuluk izliyor (seçilen).** Olaylar oyunun kendi cümlesinden çıkıyor ve ahırı hazırlıyor. Ölçüsü
   kaçarsa ahırın etkisini azaltır.
2. **Bağımsız küçük olaylar.** Kurması kolay, ama hikâyeye bağlanmadıkları için çabuk unutulur.
3. **Rastgele olay sistemi.** Tekrar oynayana iyi gelir, ama oyun zaten rastgele sesler çalıyor ve anı biz seçemeyiz.

## Olaylar

### A. Ev–ahır yolu

| Ne zaman | Ne olur |
|---|---|
| Ahıra giderken | Ahırın önünde bir gaz lambası yanıyor. Sis 150 m'de bittiği için yolun ikinci yarısında görünür; hedef gibi çalışır. |
| Lambaya ~35 m kala, oyuncu lambaya bakarken (bakmıyorsa en geç 15 m kala) | Lamba iki kez titrer ve söner. 1 sn sonra ahırdan tek bir kapı çarpması gelir. Lamba bir daha yanmaz. |
| Aynı yürüyüşte | Yoldan ~30 m içeride, ağaçların arasında bir korkuluk silueti durur. Üzerine ışık ya da ses konmaz; fark etmek oyuncuya kalır. |
| Oyuncu ona 18 m'den fazla yaklaşırsa | Korkuluk, oyuncu bakmadığı ilk anda kaybolur. |
| Ahır olayından sonra, dönüşte | Korkuluk artık yerinde yok. |

### B. Tarla

| Ne zaman | Ne olur |
|---|---|
| Fotoğraftan önce | Oyuncu bir korkuluğa 25 m'den fazla yaklaşıp sonra arkasını dönerse **o korkuluk** oyuncuya döner. Bir kez olur, tek korkulukla. |
| Fotoğraftan sonra | Dört korkuluk da her bakılmadığında oyuncuya döner. Oyuncu nereye giderse gitsin, baktığında ona bakıyorlardır. |
| Fotoğraftan sonra, tarlanın içinde | Oyuncu yürürken arkasında, 8 m kadar yanda mısır hışırtısı onunla birlikte ilerler. Oyuncu durunca 0,6 sn sonra hışırtı da durur. En çok 3 kez, aralarında en az 25 sn. |
| Anahtar alındıktan sonra | Hışırtı bir daha gelmez. Korkuluklar bakmaya devam eder. |

## Yüz

Modelin önü ve arkası neredeyse aynı (12 Aralık'ta iki yönden alınan kare); yüzü olmayan korkuluğun döndüğü fark
edilmez. Kullanıcı "Yüz ekle" yolunu seçti; diğer yol, korkulukların bakılmazken yaklaşmasıydı.

- Çuval kafanın önüne iki koyu düğme göz ve dikişli bir ağız. Mesh değişmez; parçalar `Yuz` adlı alt objede, collider'sız.
- Altı korkuluk da aynı yüzü alır: tarladaki dört, ahırdaki ve oyun sonundaki. Yoldaki korkuluk da öyle.
- Ahır ve oyun sonu sahnelerinde başka hiçbir şey değişmez; ikisi de kareyle kontrol edilir.

## Nasıl

- **"Bakmıyor" tanımı:** korkuluk, kollarıyla birlikte, görüş alanının tamamen dışında. Pay en az 10°; yakında kolların
  kapladığı açıya göre büyür. Ağaç ya da mısırın arkasında kalmak sayılmaz, çünkü ince bir gövde kolları örtmez.
- **Çok yakında dönmez:** oyuncu 3 m'den yakınken korkuluk kıpırdamaz; kolları oyuncuya çarpmasın.
- **Dönüş** yalnızca dikey eksende ve anlıktır. Modelin kendi eğimi korunur. Çarpışma kutusu ve cepteki anahtar
  korkulukla birlikte döner.
- **Parçalar:** `ScarecrowWatch` (tarla), `RoadScare` (yol), `FieldRustle` (hışırtı). Mesafe, açı ve zaman kuralları
  ayrı bir `WatchMath` sınıfında durur ki testleri sahne açmadan çalışsın.
- **Kurulum:** `Tools > Level > Build Scarecrow Watch`. Yeni objeler `KorkulukIzliyor` altında toplanır; menü yeniden
  çalışınca yalnızca bu obje silinip kurulur.
- **Yoldaki korkuluk** ahırdaki gibi tarla korkuluğunun mesh'ini ve malzemesini kullanır, collider'ı yoktur.
- **Sesler hazır olanlardan:** kapı çarpması `Wind/Ruzgar_Carpma`, hışırtı `Rustle/Hisirti`. Hepsi dünyada bir
  noktadan gelir ve SFX kanalından çalar.
- **Lamba** gölge düşürmez; dış ışık sayısı bir artar.

## Testler

- `WatchMath`: bakılırken dönmez; bakılmazken döner; fotoğraftan önce yalnızca bir kez; hışırtı durunca susar, 3 kezi
  ve 25 sn aralığı geçmez; anahtardan sonra çalmaz.
- Sahne: dört korkuluk da bağlı; `Korkuluk_Cebi` aynı korkuluğun altında ve aynı yerde; yoldaki korkuluğun collider'ı
  yok; lamba tek ve gölgesiz.

## Oyunda bakılacaklar

- Yüz fenerle 10–15 m'den seçiliyor mu, gündelik bir oyuncak gibi değil de rahatsız edici duruyor mu?
- Yoldaki siluet fener kapalıyken gökyüzüne karşı seçiliyor mu, açıkken fazla belirgin mi?
- Dönmüş korkuluğun cebinden anahtar alınabiliyor mu?
- Lamba sönerken, oyuncu koşarak gelse de, görülüyor mu?

## Benim kararlarım

Mesafeler (35, 30, 18, 25 ve 8 m), hışırtının 3 kez ve 25 sn sınırı, ve korkulukların anahtardan sonra da bakmaya
devam etmesi benim önerim. Oynadıkça değişebilirler.

## Uygularken değişenler

- **Yüz** ayrı parçalar yerine Blender'da yapılmış tek model (`Korkuluk_Yuz.fbx`, kullanıcı görüp onayladı).
- **Fotoğraftan önceki tek dönüş** en az 45° ise olur; daha küçüğü fark edilmez ve hak boşa giderdi.
- **Lamba ve yol korkuluğunun yeri** karelerle ölçülerek seçildi, çünkü yol orman. Korkuluk yoldan 26 m içeride.
- **Lambaya parlama** eklendi ve ışığı 26 m menzile çıkarıldı; ilk hâli ağaçların arasından okunmuyordu.
- **"Lambaya bakıyor"** artık arada gövde ya da duvar olmamasını da istiyor. Yapraklar sayılmıyor.
- Lamba sönünce ahır yaklaşmasındaki `Korku_Vurus` 60 sn susturulur; çarpma tek başına duyulsun.

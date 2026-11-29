# İpucu okuma ekranı: kağıt açılma ve çevirme animasyonu — tasarım

Tarih: 29 Kasım 2026. Durum: onaylandı, uygulandı (plan: `docs/superpowers/plans/2026-11-29-ipucu-kagit-acilma.md`).

## Amaç ve neden

İpucuna E ile basınca okuma ekranı (`ReadableView`) resmi anında, düz bir görüntü olarak açıyor. Oyuncu kağıdı
gerçekten eline alıp açıyormuş gibi hissetmeli: kağıt önümüzde katlı belirir, katlarından açılır; R ile her
çevirişte gerçekten döner. Eller yok. Bu tür okuma ekranları korku oyunlarında yaygın bir kalıp; görünüş bizim
oyunun karanlık havasına göre yapılır, başka bir oyunun görselleri kopyalanmaz.

## Hedefler

- Açılış: kağıt ekranın ortasında katlı belirir, katlar sırayla açılır, hafif kıvrık yerine oturur.
- Çevirme: R ile kağıt dikey eksende 180° döner, dönerken kenarı hafifçe esner. Her basışta tekrar.
- Kapanış: E / Esc / sağ tık ile kağıt kısa sürede aşağı kayıp kaybolur.
- 7 ipucunun hepsi bu ekrandan açılır; her biri kendi kat sayısıyla.

## Hedef olmayanlar

- Eller, kollar, sahnedeki objenin kameraya uçması.
- Not defteri ekranı (`NotebookUI`) değişmiyor.
- Yeni kağıt modelleri veya yeni ipucu resimleri.

## Kaçınılacaklar (olursa iş başarısız sayılır)

- Okumayı geciktirmek: açılış uzun sürüp oyuncuyu bekletirse. E her an basılabilir; animasyon ortasında bile kapatır.
- Yazının okunamaz olması: kağıt yerine oturunca resim şu ankinden küçük veya bulanık görünmemeli.
- Mevcut akışı bozmak: kontrol kilidi, E'nin aynı karede tekrar etkileşim başlatmaması, Wayne'in sesi ve yorumu,
  `HudMessage` ve `NotebookUI`'nin `ReadableView.IsOpen` kontrolü aynen çalışmalı.

## Kısıtlar

- Unity 6.5 URP. Oyuncu kamerası etiketsiz (`Camera.main` null).
- Level ipuçları arkadaşın işi: ipucu objelerinin yeri ve yazıları değişmiyor; yalnızca ipucu başına yeni bir
  "kağıt ayarı" alanı eklenir.
- Ses arkadaşın işi: açılma ve çevirme sesleri ondan istenir; gelene kadar geçici sentetik sesler kullanılır.
  `docs/ses-notlari.md`'ye yazılır.
- Saf hesaplar test edilebilir ayrı bir sınıfta (projede `EndCinematicMath`, `BarnBuildup` gibi), EditMode testli.

## Yaklaşımlar

1. **Ekranın önünde 3B kağıt (seçildi).** Okuma ekranındaki düz resmin yerine ince, bölmeli bir kağıt ağı
   (mesh); kod katları ve çevirmeyi açılarla büker. Mevcut resimler kullanılır, model gerekmez. En inandırıcısı.
2. Düz 2B hile (resmi ölçekleyerek açma/çevirme). Ucuz ama kat izi ve kıvrım yok; karton gibi görünür.
3. Sahnedeki objenin kendisini kameraya getirmek. Fotoğraf çerçevesi, duvar takvimi ve 1 m'lik harita uymuyor;
   ipucu başına ayrı iş.

Kullanıcı 1'i seçti.

## Tasarım

### Görünüş ve akış

- Arka plan kararması (%86 siyah), başlık, alttaki yorum yazısı (el yazısı fontu) ve tuş ipucu satırı olduğu gibi
  kalır. Yalnızca ortadaki resim alanı 3B kağıda döner.
- **Açılış (~0.8 sn):** kağıt katlı, küçük ve hafif eğik hâlde alttan yükselir (0.2 sn), sonra katlar sırayla
  açılır (kat başına ~0.25 sn, yumuşak başlayıp biten), son olarak hafif bir yaylanmayla düzleşir. Düzleşmiş hâlde
  çok hafif bir kıvrım ve çok yavaş bir salınım kalır (canlı dursun diye; yazıyı oynatmayacak kadar az).
- Yorum yazısı ve tuş ipucu açılış bitince belirir (kısa bir solma). Wayne'in sesi bugünkü gibi hemen başlar.
- **Çevirme (~0.45 sn):** R ile kağıt dikey eksende döner; ortada kenarları dönüş yönünün tersine hafifçe esner.
  Arka yüz: ipucunun arka resmi varsa o (şu an yalnızca aile fotoğrafında var), yoksa boş kağıt arkası
  (ön resmin soluk, aynalanmış ve çok silik bir izi: ışığa tutulmuş kağıt gibi). R artık her ipucunda çalışır;
  ipucu satırı her zaman "[R] Çevir    [E] Kapat".
- **Kapanış (~0.25 sn):** kağıt aşağı kayar ve solar; sonra ekran kapanır. Yeniden katlanmaz (her kapanışta
  beklemesin diye).
- Animasyon ortasında E: hemen kapanış başlar. Çevirme ortasında R: çevirme bitince ikinci çevirme sıraya girmez
  (yok sayılır).

### İpucu başına kağıt ayarı

`ClueItem`'a bir kat ayarı eklenir (kat sayısı ve yönü, katı/sert mi). Önerilen değerler:

| İpucu | Açılış |
|---|---|
| Yırtık not | ikiye katlı (1 kat) |
| Son günlük sayfası | ikiye katlı (1 kat) |
| Posta kutusundaki not | mektup gibi üçe katlı (2 kat) |
| Eski kat planı | üçe katlı (2 kat) |
| Tarla haritası | dörde katlı (3 kat, tek yönde) |
| Aile fotoğrafı | katsız, sert: yalnızca alttan yükselir; çevirmede esnemez |
| Duvar takvimi | katsız sayfa: yükselir, hafif kıvrık |

Değerler Inspector'dan değişir; level arkadaşı istediğini ayarlayabilir.

### Nasıl kurulur (sınırlar)

- Kağıt, okuma ekranına ait ayrı bir kamerayla bir RenderTexture'a çizilir ve bugünkü resim alanında (RawImage)
  gösterilir. Böylece kararma, başlık ve yazılar Canvas'ta kalır; oyuncu kamerasının sis, post-process ve
  ışıklarından etkilenmez. Kağıt kendi sabit ışığıyla aydınlanır.
- Kağıt ağı kodla üretilen bölmeli bir düzlem (kat yerlerinde yeterli bölme); ön ve arka yüz ayrı malzeme.
  Resmin en-boy oranı korunur, düzleşince kapladığı alan bugünkü resim alanıyla aynı olur.
- Kat açıları, çevirme açısı, esneme ve zamanlama saf bir sınıfta hesaplanır (zaman → açı/poz); EditMode testleri
  bu sınıfı sınar. Ağın bükülmesi bu sınıfın çıktısını uygular.
- `ReadableView.Show(entry)` çağıranlar değişmez; ek ayar `ClueItem`'dan geçirilir.

### Sesler

- Açılma: kağıt hışırtısı + her katta küçük bir "kat açılma" sesi. Çevirme: kısa kağıt sesi. Kapanma: hafif hışırtı.
- Şu an ipuçlarının `paperSound` alanı hepsinde boş, yani hiç kağıt sesi çalmıyor. Geçici sentetik sesler
  `Assets/Sfx/Paper/` altına konur (Paper_Unfold, Paper_Fold_Tick, Paper_Flip, Paper_Close); gerçekleri ses
  arkadaşından istenir. UI kanalından değil SFX kanalından, 2B çalar.

## Builder'a kalanlar

- Tam süreler, eğrilerin şekli, kıvrım ve salınımın miktarı (kaçınılacaklar listesine uyarak).
- Kağıt kamerasının nereye konacağı ve neyi gördüğü (başka hiçbir şeyi görmemeli; proje ayarlarına yeni layer
  eklemek gerekirse sor).
- Ağın bölme sayısı.
- Geçici seslerin sentezi.

## Doğrulama

- EditMode testleri: kat açıları zamanla sırayla 180°'den 0°'ye iniyor; açılış süresi kat sayısıyla doğru;
  çevirme 0'dan 180°'ye ve geri; sert kağıtta esneme sıfır; E ile kapanış her an başlayabiliyor.
- Görsel: her ipucu için açılışın ortası ve sonu, çevirmenin ortası ekran görüntüsü; düzleşmiş hâlin bugünkü
  resimle aynı boyda olduğunun karşılaştırması.
- Play modunda: bir ipucu aç, animasyon ortasında E ile kapat, hemen tekrar etkileşim olmadığını kontrol et.

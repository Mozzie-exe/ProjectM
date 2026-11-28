# Oyun sonu: ceket ve telefon (kısa tasarım)

Tarih: 28 Kasım 2026. Durum: onay bekliyor.
Dayandığı tasarım: `2026-11-21-oyun-sonu-sinematigi-design.md` (bu belge ona iki ekleme yapar).

## Amaç ve neden

Oyunun dönemeci (her şey Wayne'in zihninde) hiçbir yerde açıkça söylenmiyor, sezdiriliyor. Hikâye kararına göre
ceset, fotoğrafta yüzü kazınmış adam: üstünde Wayne'in ceketi var, yüzü hiç görünmüyor. Oyun sonu sinematiği şu an
bunu göstermiyor: örtünün altında yalnızca iki çizme var. Ayrıca oyun siyah ekranla, hiçbir şey olmadan bitiyor.
Amaç, oyuncunun aklında en çok kalacak anı dönemece hizmet ettirmek.

## Hedefler

1. **Ceket:** örtünün altından cesedin kolu sarkıyor. Kolu Wayne'in sinematik kollarıyla aynı model ve aynı ceket
   malzemesi. Sinematikteki sessizlikte (13–18 sn) Wayne'in örtüye uzanan eli ve cesedin kolu kadrajda yan yana, aynı
   ceket.
2. **Telefon:** dolap devrilip ekran karardıktan ve kulak çınlaması söndükten sonra, siyahın içinde Wayne'in
   telefonu titriyor (boğuk, dolabın altından). Üç kez titriyor, kimse açmıyor, susuyor; sonra credits.

## Hedef olmayanlar / kaçınılacaklar

- Yüz görünmeyecek; isim, rozet ya da yazı ile "bu Wayne" denmeyecek.
- Arayanın kim olduğu söylenmeyecek (altyazı, ses, ekranda isim yok). Oyuncu Richard'ın "İşin bitince beni mutlaka
  ara" sözüyle kendisi bağlıyor.
- Zil melodisi yok (1999 cep telefonu melodisi komik kaçabilir); yalnızca titreşim.
- Level objelerine (örtü, ceset kökü, dolap) bileşen ya da animasyon eklenmeyecek; kol sinematiğin kendi objesi.

## Yaklaşımlar

- **Ceket A (seçildi): örtünün altından çıkan kol.** Baştan görünüyor (kullanıcı kararı): oyuncu odaya girince de
  orada; karanlıkta ceket olduğu fener düşene kadar pek seçilmiyor. Sağlam, hiçbir şey açıklamadan gösteriyor.
- Ceket B: Wayne dokununca örtü kayar, kol görünür. Örtü tek parça mesh; kayma inandırıcı olmaz. Seçilmedi.
- **Telefon: titreşim (seçildi)**, zil değil.

## Tasarım

**Kol (`EndCinematicBuilder`):**
- Builder, `EndCinematic` kökünün altına (sinematiğe kadar kapalı duran `Rig`'in değil) `CesetKolu` kurar: ön kol +
  el, sinematik kollarıyla aynı mesh ve malzeme (ceket, el teni); el gevşek ("Relax" biçimi), zeminde.
- Yer: örtünün baş ucuna yakın, kameranın yürüdüğü güney yanından dışarı sarkar; ön kolun bir kısmı örtünün altında
  kalır. Sessizlikte fenerin düştüğü yer (`reachPoint` çevresi) kadraja alır. Kesin yer ve açı ekran görüntüsüyle
  ayarlanır.
- Collider yok. Kameranın içinden geçeceği yere taşmaz.

**Telefon (`EndCinematicBuilder` + `EndCinematic`):**
- Çınlama bitince (~21.4 sn) ~0.8 sn boşluk, sonra 3 titreşim turu: her tur iki kısa vızıltı (~0.6 sn açık, 0.4 sn
  kapalı), turlar arası ~1.5 sn. Son turdan sonra ~1.5 sn sessizlik, sonra sinematik biter (credits başlar).
  Sinematik ~21.5 sn'den ~31 sn'ye uzar (`T_End`, `EndCinematic.endAt`).
- Ses 2D, Timeline'daki çınlamayla aynı yoldan çalar (13. sn'deki "her şey susuyor" kısması bunu kesmemeli).
- Geçici ses `Assets/Sfx/Ending/Phone_Buzz.wav`: elde üretilen basit vızıltı (taş zeminde hafif tıkırtılı, boğuk).
  Gerçeği ses arkadaşından; ses notlarına eklenir.

**Ek düzeltme (yapıldı):** örtünün altındaki çizmeler tersti (konçların ağzı dışarıdaydı). İkisi kendi ortası
etrafında 180° çevrildi: tabanlar dışarıda, burunlar yukarıda.

## Uygulayana kalanlar

- Kolun kesin yeri, açısı, el biçimi; ekran görüntüsüyle (13–18 sn ve odaya girerken) kontrol.
- Titreşim sesinin üretimi (frekans, tıkırtı) ve seviyesi; çınlamanın sonunu ezmemeli.
- Level notları (kolun yeri boş kalsın, çizmeler) ve ses notları (yeni ses, yeni süre) güncellenir, PDF'ler yeniden
  üretilir.

# Ahır gerilim sahnesi v2: bekleyiş ve korkuluk — tasarım

Tarih: 28 Kasım 2026 · Durum: onay bekliyor
Önceki tasarım: `2026-11-27-ahir-gerilim-sahnesi-design.md`. Kapı, balyalar, kurulum ve testler oradaki gibi kalır;
bu belge **olay akışının** yerini alır.

## Neden

Kullanıcı oynadı: "beni tam germedi. normal geldi." Bugünkü olay ~2.4 sn: oyuncu kapıyı açar, 6 m yürür, gıcırtı →
kamera çekilir → 3 balya düşer → kalp atışı → biter. Sorunlar:

- Öncesinde **bekleyiş yok**; korku gerilim birikmeden geliyor. Sonrasında da hiçbir şey kalmıyor.
- Siluet kaldırıldı, yerine konacak ayak sesi (`woodSteps`) boş: balyalar **kendi kendine** düşmüş gibi duruyor.
- Hikâyeyle bağı yok: evdeki ipuçları Wayne'e dokunuyor, ahır yalnızca fiziksel bir sürpriz.
- Sesler ödünç (`Cabinet_Creak`, `Cabinet_Fall`); sürgülü kapının sesi yok.

## Karar

(Kullanıcı "önerine göre yapalım herşeyi" dedi; seçimler benim.) Olay üç bölüm olur: **bekleyiş → patlama →
korkuluk**. Oyuncu bir şey **görür**: tarladaki korkuluğun bir kopyası, balyaların düştüğü samanlık kenarında,
Wayne'e bakarak durur ve oyuncu bir daha baktığında orada yoktur. Aile fotoğrafının arkasında "Korkuluk onu hep
izliyor" yazdığı için oyuncu fotoğrafı bulunca ahırdakini hatırlar; görülen şey rastgele bir siluet değil, hikâyenin
bir parçası. (Kullanıcı daha önce rastgele silueti "gerek yok" diye kaldırmıştı; korkuluk bu yüzden siluet değil,
tanıdık bir obje.)

## Hedefler

- Oyuncu kapıyı açtığı andan patlamaya kadar **"bir şey olacak"** hissetsin.
- Patlamadan sonra **"o neydi?"** kalsın: korkuluğu görmüş olsun, kaybolduğunu fark etsin.
- Mesaj kaçırılmasın: korkuluk kamera çekişinin içinde, garanti görülsün.

## Hedef olmayanlar

- Kovalama, hasar, korkuluğun hareket ettiğini **görmek** (hiçbir zaman göz önünde kımıldamaz).
- Samanlığa çıkış, yeni görev.

## Kaçınılacaklar

- Kontrol uzun süre elden alınır (üst sınır **3.5 sn**).
- Korkuluk komik görünür (yakından, aydınlık, tam boy). Uzakta, karanlıkta, yarı gölgede kalmalı.
- Oyuncu `Ahir_Varil`'i alıp çıkarsa olay hiç yaşanmaz ya da yarım kalır.
- Patlama bekleyiş bitmeden gelir (eski "6 m yürü, patla" hissi).

## Yaklaşımlar

1. **Mevcut `BarnScare`'i genişletmek (seçilen).** `BarnScareMath`'e yeni zamanlar, `BarnScare`'e bekleyiş ve
   korkuluk bölümleri, builder'a korkuluk kopyası. Balya, kamera ve testler korunur.
2. **Timeline ile baştan yapmak.** Oyuncunun yürüyüşüne bağlı bir bekleyiş Timeline'a uymaz; ağır.
3. **Serbest/fizik.** Oyuncu korkuluğu kaçırabilir; bu olayın tek görsel mesajı o.

## Tasarım

### 0. Kapı açılınca

- Sürgülü kapı ağır ahşap-ray sesiyle açılır (`SlidingDoor.slideSound`, şu an boş → ses isteği).
- İçerisi sessizleşir: ahırın içinde rüzgâr/dış ortam sesi kısılır (`IndoorZone_Ahir` bunu zaten yapıyorsa dokunulmaz;
  yapmıyorsa level notuna yazılır).

### 1. Bekleyiş (oyuncu kontrolde)

- Kapı açıldığı an başlar. Samanlıkta, oyuncunun **biraz önünde ve üstünde**, yavaş tahta gıcırtıları/adımlar: oyuncu
  yürüdükçe ses de samanlık boyunca onunla birlikte ilerler; oyuncu durursa ses de durur (biri yukarıda onu izliyor).
- 3–4 adım öbeği, aralarında sessizlik. En az **8 sn** sürer ve **2 sn tam sessizlikle** biter.
- Tetik değişir: eski şerit yerine "oyuncu ahırın ön bölümünde (kapıdan balyalara kadar, tüm genişlik) **ve**
  bekleyiş bitti". Oyuncu varili alıp erken çıkarsa bekleyiş durur; geri gelince baştan başlar, patlama bir kere olur.

### 2. Patlama (eski olay, küçük değişikliklerle)

- 0.0 tek, yakın bir gıcırtı; 0.3 kamera samanlık kenarına çekilir; 0.8 balyalar düşer, toz, sarsıntı (bugünkü gibi).

### 3. Korkuluk

- Korkuluk balyaların düştüğü yerin **arkasında**, samanlık katında durur; toz dolu karanlıkta yarı gölgede.
  Başta gizlidir; balyalar düşerken (toz onu örterken) açılır.
- ~1.4 sn: kamera balyalardan korkuluğa doğru hafifçe kayar ve onun üstünde ~1 sn durur. 1.6 kalp atışı.
- ~3.2 sn: kontrol geri gelir (eskiden 2.4).
- Kaybolma: kontrol döndükten sonra oyuncu korkuluğa **bakmadığı ilk anda** (görüş alanı dışı ya da arada engel)
  gizlenir, samanlıkta kısa bir saman hışırtısı çalar. Oyuncu hep bakarsa yerinde kalır; ahırdan çıkınca gizlenir.
  Bir daha görünmez.

### 4. Sonrası

- Oyuncu ahırdayken sonraki ~30 sn içinde samanlıktan 2–3 tek gıcırtı, sonra sessizlik. Ahır "bitmiş" hissetmesin.

## Kısıtlar

- Korkuluk mevcut modelden kopya (`Assets/Models/Farm/farm_details.fbx`, mesh `Scarecrow`). Tarladakiler ölçek 1.7
  (4.8 m); samanlıkta ölçek ~1.0 (~2.8 m) önerim, samanlık–çatı arası 11 m. Kopya `BarnScare` altında, builder kurar;
  tarladaki korkuluklara dokunulmaz (biri `Korkuluk_Cebi` anahtarını taşıyor).
- Tarladaki korkulukların malzemesi `BasementFloor`; kopya da aynı kalırsa tanınır. Karanlıkta okunmuyorsa kopyaya
  koyu bir malzeme verilir (builder'ın kararı, gözle).
- Statik bayrak yok, occlusion yok. Ses yoksa olay sessiz ama çalışır.
- Kamera kilidi, imleç ve `PlayerControlLock` davranışı bugünkü gibi.

## Builder'a kalanlar (benim kararlarım)

- Bekleyişte sesin oyuncuyla ilerleme biçimi: ses kaynağı samanlık kenarı boyunca, oyuncunun koridordaki konumunun
  ~3 m önünde; adım öbeği oyuncu 1.5 m yürüdükçe tetiklenir.
- Zamanlar (8 sn, 2 sn, 1.4 / 3.2 sn, 30 sn) önerim; oynanınca ayarlanır, `BarnScareMath` testleriyle sabitlenir.
- "Bakmıyor" testi değişen ev planındaki gibi (görüş açısı + ışın); değişen ev uygulanırsa ortak kullanılabilir.
- Korkuluğun tam yeri ve yönü builder'da raycast ile, balyaların arkasında, oyuncunun tetik bölgesine dönük.

## Level ve ses ihtiyaçları

- Level: oyuncunun ahıra gelmeden önce tarladaki bir korkuluğu **görmüş olması** bağı güçlendirir; yol öyle değilse
  level arkadaşı karar verir. `IndoorZone_Ahir` dış sesi kısıyor mu, kontrol edilmeli.
- Ses: sürgülü kapı (ağır ahşap ray), samanlıkta yavaş adımlar (3–4 adımlık öbekler, 4–5 varyasyon), tek yakın
  gıcırtı, saman balyası düşüşü (yumuşak, ağır; dolap sesi yerine), saman hışırtısı (korkuluk kaybolurken),
  sonrası için tek gıcırtılar.

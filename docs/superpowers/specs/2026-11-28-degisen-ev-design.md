# İlerledikçe değişen ev — tasarım

Tarih: 28 Kasım 2026 · Durum: onay bekliyor

## Amaç ve neden

Oyunu test eden 1–2 kişi orta bölüm için "yürüme simülasyonu gibi" dedi. Oyuncu 7 ipucu ve 6 anahtar toplarken
yalnızca iki gerilim olayı yaşıyor (ahır, arkadan kapanan kulübe kapısı). Hikâyede her şey Wayne'in zihninde geçiyor:
ev, Wayne bu aileyle bağını sorguladıkça **değişmeli**. Değişiklikler hem keşfe gerilim katar hem de sondaki
"hepsi onun kafasındaymış" fikrini önceden hissettirir.

## Karar: tırmanan değişim

(Kullanıcı seçti.) Değişiklikler bulunan ipucu **sayısına** göre üç evrede sertleşir:

| Evre | İpucu sayısı | Oyuncu ne hisseder | Örnek değişiklikler |
|---|---|---|---|
| 1. Şüphe | 2 | "Bana mı öyle geldi?" | kapalı bir kapı aralanmış; sönük bir lamba kendi kendine yanmış; duvardaki bir çerçeve eğik ya da ters |
| 2. İnkâr edilemez | 4 | "Bu ev değişiyor." | açık bıraktığı kapı kapalı; sallanan sandalye boşken sallanıyor (gıcırtıyla); üst kattan ayak sesi; aile fotoğrafının bir kopyası, kazınmış yüz yerine Wayne'in yüzüyle |
| 3. Çağrı | 6 | "Ev beni aşağı istiyor." | kilere giden yoldaki lambalar yanar, geri kalanı söner; kiler kapısı aralık; sesler artık kilerin altından gelir |

Sayı kullanılıyor, belirli ipuçları değil: ipuçlarının sırası sabit değil (yalnızca fotoğraf → korkuluk cebi ve kat
planı → itilebilir raf zinciri var), sayı her yolda çalışır.

## Hedefler

- Her evrede en az bir değişiklik oyuncunun **geri döndüğü** bir yerde olsun ki fark edilsin.
- Değişiklik **oyuncu bakmıyorken** olur. Oyuncu hiçbir zaman bir şeyin değiştiği anı görmez, yalnızca sonucunu
  görür (sesler hariç).
- İkinci evrede bir, üçüncü evrede bir değişikliğe Wayne'in kısa iç sesi eşlik edebilir ("Bu kapıyı açık
  bırakmıştım."). İpucu seslendirmesiyle aynı yoldan çalar (`ClueVoice`), aynı ses ve seviyede.

## Hedef olmayanlar

- Kovalama, hasar, ölüm, düşman görünmesi.
- Kamera çekme ya da kontrolü alma (bu ahırda var; tekrarlamak etkisini azaltır).
- Kaydetme/yükleme desteği (oyunda kayıt yok).

## Kaçınılacaklar (bunlar olursa iş başarısız sayılır)

- Bir değişiklik **yolu kapatır** ya da ilerlemeyi bozar: kapanan kapı kilitlenmez, yer değiştiren eşya ilerleme
  için gereken bir eşya olamaz, ipucu ya da anahtar asla taşınmaz/gizlenmez.
- Oyuncu değişikliği **olurken** görür (obje göz önünde zıplar).
- Değişiklikler üst üste yığılır: iki ipucu art arda bulununca dört olay aynı anda patlar.
- Level arkadaşının yönlendirme metinleri ya da ipucu yerleri değişir.

## Kısıtlar

- Yerleşim level arkadaşının işi. Sistem yerden bağımsız olmalı: arkadaşın sahneye "değişim noktası" koyar, kod
  neyin ne zaman olacağını yönetir. Neyin nereye konacağı `docs/level-notlari.md`'de yazılı.
- Sesler ses arkadaşından gelecek; ses atanmamışsa olay sessiz ama yine çalışmalı (`BarnScare` gibi).
- Ev ışıkları giriş sinematiğinin sonunda sönüyor; görsel değişikliklerin fenerle görülebilir olması gerekiyor.
- Statik bayrak ayarlanmaz, occlusion pişirilmez (arkadaşın işi). Taşınan objeler statik olmamalı; bu level notunda.
- Mevcut objelerin adları (`RockingChair`, kapılar, `LampFlicker`'lı lambalar) değişmemeli.

## Yaklaşımlar

1. **Tek yönetici + değişim noktaları (seçilen).** Her değişim noktasına bir bileşen konur: türü (kapı kapat/arala,
   obje değiştir, lamba söndür/yak, sandalye salla, ses çal), evresi ve isteğe bağlı Wayne repliği. Tek bir
   yönetici not defterindeki ipucu sayısını izler, evresi gelen noktaları sıraya alır ve her birini oyuncu
   bakmıyorken, aralarında boşluk bırakarak tetikler. Artı: yerden bağımsız, arkadaşın yalnızca obje koyar, kurallar
   (görünmezken, yolu kapatmadan, yığılmadan) tek yerde test edilir. Eksi: yeni kod ve testler.
2. **`ProgressActivator`'ı çoğaltmak.** Kod yazmadan obje açıp kapatır. Ama belirli bir ipucuna bağlı (sayıya değil),
   değişiklik oyuncunun gözü önünde anında olur, kapı/sandalye/ses yapamaz. Kaçınılacakların ikisine takılıyor.
3. **Her olay için ayrı Timeline.** Sinematik kalitesinde ama her küçük değişiklik için ağır; oyuncu bakmıyorken
   tetikleme yine elle yazılmalı. Gereğinden büyük.

Kullanıcı nasıl yapılacağını bana bıraktı ("önerine göre yaparız"); 1. yaklaşım benim seçimim.

## Tasarım (1. yaklaşım)

**Değişim noktası** (sahnedeki her değişiklik için bir obje):
- `stage` (1–3) ve tür. Türler ve hedefleri:
  - kapıyı kapat / arala: hedef `Door`. Yalnızca oyuncu kapıyı açık bıraktıysa çalışır; kapalıysa bu nokta atlanır
    (yerine aynı evreden başka bir nokta seçilir). Kilit değişmez.
  - obje değiştir: `before` kapanır, `after` açılır (ör. düz çerçeve → ters çerçeve, fotoğraf → Wayne'li fotoğraf).
  - lamba yak: ayrı bir tür değil, "obje değiştir"in `after`'ı olarak ışıklı lamba objesi. (Plan sırasında
    bulundu: giriş sinematiği bütün `HouseLights` kökünü kapatıyor ve `LampFlamesFollowHouseLights` alevleri ona
    bağlı tutuyor; oyunda ev lambaları zaten sönük, "söndür" anlamsız. Yanan lamba bu kökün dışında, kendi ışığı ve
    alevi olan bir kopya olmalı.)
  - sandalye salla: `RockingChair` oyuncu oturmuyorken kendi kendine sallanır, birkaç salınımdan sonra durur ya da
    oyuncu yaklaşınca durur. `RockingChairSeat`'in sallanma hesabı kullanılır, oturma akışı değişmez.
  - ses çal: noktanın konumundan 3D ses (üst kat, tavan arası, kiler altı).
- İsteğe bağlı Wayne repliği (`AudioClip`), değişikliği oyuncu ilk **gördüğünde** çalar (ses türü hariç).

**Yönetici** (sahnede bir tane):
- Evre eşikleri: 2, 4, 6 ipucu (Inspector'dan değişebilir).
- Bir evre açılınca o evrenin noktaları sıraya girer. Bir nokta, oyuncu ona bakmıyorken (kamera görüş alanının
  dışında ya da arada duvar var) ve en az birkaç metre uzaktayken tetiklenir.
- İki değişiklik arasında en az ~30 sn olur; sesler bu sınıra dahildir. Evre atlanırsa (ör. 3 → 5 ipucu hızlıca)
  eski evrenin bekleyenleri önce biter.
- Her nokta bir kez çalışır.

**Wayne'in yüzlü fotoğraf** için yeni bir doku gerekiyor (mevcut aile fotoğrafının düzenlenmiş hali).

## Builder'a kalanlar (benim kararım olarak işaretli)

- "Bakmıyor" testi: görüş alanı açısı + bir ışın (raycast) ile engel kontrolü. Benim kararım; kesin eşikler builder'ın.
- 30 sn boşluk ve evre eşikleri (2/4/6) benim önerim; oynanınca ayarlanabilir.
- Wayne replikleri: 2 kısa replik (evre 2 ve 3), aynı ElevenLabs sesi ve -19 LUFS. Metinleri plan aşamasında
  kullanıcıya sorulacak.
- Hangi somut değişikliklerin yapılacağı ve yerleri level arkadaşından gelecek; kod, nokta konmamış bir evreyi
  sessizce atlar.

## Level ve ses ihtiyaçları

- Level: her evre için en az bir nokta, oyuncunun iki kez geçtiği yerlerde; obje değişimi için ikinci kopyalar;
  ses noktaları (üst kat, tavan arası, kiler altı); kilere giden yolun lambaları. Ayrıntı `docs/level-notlari.md`.
- Ses: kapı aralanma gıcırtısı, uzakta kapı kapanması, sandalye gıcırtısı (loop), üst kat ayak sesleri, kiler
  altından tok vuruş/sürtünme, lamba sönme "tık"ı. Ayrıntı `docs/ses-notlari.md`.

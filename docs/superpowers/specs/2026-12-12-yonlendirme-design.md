# Yönlendirme: fener izi ve kapı ipuçları — kısa tasarım

Tarih: 12 Aralık 2026 · Durum: uygulandı (oynayıp onaylanacak) · Yol haritası: 1.5 · Plan: `docs/superpowers/plans/2026-12-12-yonlendirme.md`

## Neden

Oyuncu hiçbir yerde "şimdi ne yapacağım" dememeli; dış oyun testinden (1.8) önce bitmeli. Bugünkü sorunlar:

- Kulübe ahırdan 360 m ötede ve yerini söyleyen bir şey yok. Kulübenin önüne konan deneme ışığı ahırın önünden,
  100 m'den ve 200 m'den görünmedi, ancak son 70 m'de seçildi (ağaçlar).
- Ahırdan kulübeye düz yürüyen oyuncunun önünü ~52. metrede bir çit kesiyor. Sağdan (güneyden) ~40 m kavis çizen yol açık.
- `KeyLock`, oyuncuda herhangi bir anahtar varsa yalnızca "Bu anahtar uymuyor." diyor; kapının kendi ipucu kayboluyor.
- İki kuyu var: evin yanında (-52, 190) ve tarlada (84, 339). Kazı yeri tarladakinin 14 m doğusunda.
- Korkuluğun cebi ve bodrum kapağı nereye bakılacağını söylemiyor.

## Yaklaşımlar

1. **Fener izi (kullanıcı seçti).** Yolu gösterir ve boş yürüyüşü doldurur. En çok iş isteyen yol.
2. **Sadece not.** Hızlı, ama oyuncu karanlıkta yine kaybolabilir.
3. **Kulübeyi ahıra yaklaştırmak.** Çevresi ve kazıya giden yol yeniden düzenlenir; elendi.

## Fener izi

| Ne zaman | Ne olur |
|---|---|
| Kulübe anahtarı alındı, oyuncu ahırdan çıktı | İlk gaz lambası uzakta yanar. |
| Oyuncu yanan lambaya ~12 m yaklaştı | Lamba titreyip söner. 1 sn karanlıktan sonra ilerideki yanar. |
| Oyuncu bir lambayı atlayıp ilerlediyse | Geridekine dönmesi gerekmez; ilerideki lamba yanar. |
| Son lamba | Kulübenin sol önünde (kullanıcı taşıdı, 13 Aralık). Kapı açılana kadar sönmez. |
| Kulübe kapısı açıldı | Bütün lambalar kalıcı olarak söner. |

- Aynı anda en çok bir lamba yanar. Sönen lamba bir daha yanmaz.
- 7 lamba (tasarımda 5–6'ydı: 5 ve 6 lambalık hiçbir dizi ağaçların arasından yeterince görünmedi), aralarında en fazla ~70 m, çitin açık tarafından kavis çizerek. Yerler oyundan kare alınarak ölçülür:
  her lamba bir öncekinin yanından görünmeli ve aradaki yol yürünebilir olmalı.
- Ahır lambasıyla aynı model, ışık ve titreme. Gölge yok, direklerin collider'ı yok.
- Sönerken çırpınma ve "püf" sesi (Pixabay), kısa bir kor ve ince duman; ahır lambasında da (kullanıcı istedi, 12–13 Aralık).
- Yanlarında hiçbir figür ya da yazı yok. Kimin yaktığı söylenmez.
- Oyuncu izi takip etmek zorunda değil; kulübeye kendi yolundan da girebilir.

## Yazılar

| Yer | Bugün | Yeni |
|---|---|---|
| Kilitli kapı, yanlış anahtar | Bu anahtar uymuyor. | "Bu anahtar uymuyor." + kapının kendi ipucu |
| Çalışma odası | Kilitli. | Kilitli. Anahtarı yatak odasında olabilir. |
| `DisKapi_Veranda2` | Kilitli. | Kilitli. Anahtarı başka bir yerde olmalı. |
| Korkuluğun cebi, fotoğraftan önce | ...Gözleri sanki beni takip ediyor. | sonuna: "Ceketinin cebi kabarık." |
| Bodrum kapağı, fotoğraf bulunduysa | Kilitli. Anahtarı bulmam lazım. | Kilitli. "Korkuluk onu hep izliyor..." Anahtar onda olabilir mi? |
| Tarla haritası, okunan metin | Kuyudan doğuya doğru adımlar... | Tarladaki kuyudan doğuya doğru adımlar... |

Seslendirilmiş cümleler (Wayne'in ipucu yorumları) değişmez. Her yeni cümlenin İngilizcesi tabloya eklenir.

## Kapsam dışı

Tarih çelişkisi, boş çekmeceler, kırılan camlar, envanter ekranı, hedef yazısı ya da harita işareti.

## Kaçınılacaklar

- İki lamba arasında oyuncu hiçbir ışık görmeden yönünü kaybederse iş başarısızdır.
- İz oyunu kilitlememeli: oyuncu lambaları hiç görmese de kulübe açılabilmeli.

## Kurulum ve kontrol

- Ayrı bir menü kurar (`Tools > Level > Build Lantern Trail`); `KorkulukIzliyor`'a dokunmaz.
- Testler: sıra, atlama, anahtarsız yanmama, kapı açılınca sönme; kapı mesajları; çevirilerin tam olması.
- Play'de: ahırdan kulübeye yürüme ve koşma, fener açık ve kapalı, yoldan sapma; her lambadan sonrakinin karesi.

## Benim kararlarım

12 m, 1 sn, lamba sayısı ve aralığı; son lambanın kapı açılana kadar yanması; yukarıdaki cümleler. Oynadıkça değişebilir.

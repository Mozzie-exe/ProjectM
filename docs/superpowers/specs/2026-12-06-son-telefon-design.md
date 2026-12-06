# Oyun sonu: Richard'la telefon konuşması (kısa tasarım)

## Neden

Girişte Richard'ın son sözü "İşin bitince beni mutlaka ara. Karakolu değil. Beni." Sonda Wayne cesedi bulunca onu
arıyor; Richard işlerin karıştığını anlayıp kaçmasını söylüyor, ama geç. Ölüm sessiz bir telefon hattının ortasında
geliyor, Richard'ın sesi Wayne öldükten sonra da sürüyor. Amaç: sona hikâye bağı ve son bir ağırlık katmak.

## Kararlar (kullanıcının)

- Wayne cesetle etkileşince önce Richard'ı arar; ceset bulduğunu, ne yapacağını sorar.
- Richard olayların karıştığını anlar, hemen çıkmasını söyler.
- Sonra bütün arka sesler kesilir; yalnızca Wayne ve Richard'ın sesi kalır.
- Richard seslenir, Wayne arkasını döner: mevcut dolap devrilmesi, siyah ekran. Wayne orada ölür.
- Richard seslenmeye devam eder; cevap gelmez. Sonra credits.
- Sinematik gerektiği kadar uzayabilir.
- **Yaklaşım 1 (seçildi):** konuşma yalnızca ses + altyazı; kamera, eller ve dolap şimdiki gibi. (Yaklaşım 2 —
  elde görünen telefon modeli ve animasyonu — çok daha büyük iş, şimdilik yok.)
- Ahır: şaşırma sesi (`Breath_Gasp`) kalkar, kalp atışı kalır.

## Benim önerilerim (düzeltilebilir)

### Replikler (ses İngilizce, altyazı TR/EN — giriş gibi)

| # | Kim | Altyazı (TR) | Ses / altyazı (EN) | Not |
|---|---|---|---|---|
| — | — | (çalma sesi ×2, açılma tıkı) | | sinematik başında, Wayne arıyor |
| R1 | Richard | Wayne. Bitti mi? | Wayne. Is it done? | |
| W1 | Wayne | Richard... burada bir ceset var. Bodrumda. Üstü örtülü. | Richard... there's a body down here. In the basement. Under a sheet. | alçak sesle |
| R2 | Richard | Ceset mi? | A body? | |
| W2 | Wayne | Ne yapayım? Beni ara demiştin. Karakolu değil. | What do I do? You said call you. Not the station. | girişe bağ |
| R3 | Richard | ...Kimin cesedi, Wayne? | ...Whose body, Wayne? | |
| W3 | Wayne | Bilmiyorum. Ceketi... benimkinin aynısı. | I don't know. The jacket... it's the same as mine. | örtüye uzanırken |
| R4 | Richard | Beni dinle. Çık oradan. Hemen. | Listen to me. Get out of there. Now. | gergin, hızlı; ardından **her şey susar** |
| R5 | Richard | Wayne? | Wayne? | ~2 sn sessizlikten sonra, kısık; Wayne döner |
| R6 | Richard | Wayne? ...Wayne! Cevap ver. | Wayne? ...Wayne! Answer me. | siyah ekranda, yerdeki telefondan, boğuk |
| R7 | Richard | ...Wayne. | ...Wayne. | son; ardından credits |

### Zamanlama (yaklaşık, replik süreleri belirleyecek)

- 0–20 sn: arama ve konuşma; kamera cesedi inceliyor, yürüyor, çömeliyor, örtüye uzanıyor (yürüyüş ve inceleme
  konuşmaya göre yavaşlatılır; adım sesleri yürüyüşe bağlı kalır).
- R4'ten hemen sonra: Music/Ambience/UI kanalları ve SFX kaynakları susar (bugünkü "hush" anı, sadece yeri kayar).
  Hat cızırtısı çok kısık devam eder, "telefon hâlâ açık" hissi.
- ~2 sn sessizlik → R5 → kamera döner → gıcırtı + devrilme → siyah ekran.
- Siyah ekranda çınlama, sonra R6–R7 (yerdeki telefondan, daha boğuk). Telefon titreşimi (`Phone_Buzz`) kalkar.
- Credits R7'den ~1.5 sn sonra. Toplam tahminen 30–33 sn (şimdi 24.5).

### Ses

- Seslendirme: girişteki ElevenLabs sesleri (Wayne ve Richard), placeholder. **Replik metinleri ElevenLabs'e
  gönderilir; üretmeden önce ayrıca onay istenir.**
- Richard: girişteki telefon zinciri (bant + kodek + hat cızırtısı), çekim zayıf (köydeyiz: kısa kopmalar). R6–R7
  ayrıca boğuk (telefon yerde, dolabın altında).
- Wayne: taş bodrum yankısı (kısa, sert erken yansımalar), alçak ses.
- Çalma sesi: girişteki gibi sentetik geçici bir ses, ses arkadaşından gerçeği istenir.
- Hepsi Cinematic kanalında (hush onu kısmıyor).

### Ahır

- `Breath_Gasp` çalmaz; kalp atışı aynı.
- Wayne'in sesi: kalp atışı başladıktan ~0.5 sn sonra fısıltı: "...Kim var orada?" / "...Who's there?" (2D,
  kısık, altyazılı). Aynı ElevenLabs Wayne sesi.

## Kapsam dışı

- Elde görünen telefon modeli/animasyonu.
- Ses arkadaşının dosyalarını değiştirmek; yeni istekler `ses-notlari.md`'ye yazılır.
- Level arkadaşının sahnesi (ceset, örtü, dolap yerleri) değişmez; yalnızca zamanlar kayar.

## Uygulayıcıya kalan

- Kamera beat'lerinin yeni süreleri (konuşmaya oturtma), altyazı gösterimi (girişteki `SubtitleLine` sistemi
  yeniden kullanılabilir), testler (zamanlama sırası, hush'tan sonra yalnızca diyalog), dokümanlar
  (`ses-notlari.md`, `level-notlari.md`, PDF'ler) ve lokalizasyon tablosu (`strings.txt`).

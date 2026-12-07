# Strawman GDD (okul teslimi) — tasarım notu

## Amaç ve neden

Ders teslimi için Strawman'in oyun tasarım dokümanı. Okuyan: dersin hocası. Oyunu açmadan ne olduğunu, nasıl
oynandığını, nasıl yapıldığını ve ekibin süreci nasıl yürüttüğünü görebilmeli. Çıktı PDF.

## Bilinenler

- Oyunun adı: **Strawman**. Ekip adı: **2(B+K)**.
- Başlıklar hocanın listesi, bu sırayla ve bu adlarla:
  1. Oyunun adı ve genel tanıtımı
  2. Oyunun konusu, hikâyesi ve amacı
  3. Hedef kitle ve oyun türü
  4. Oynanış yapısı ve temel mekanikler
  5. Kontrol şeması
  6. Karakter, mekân ve nesne tasarımları
  7. UI/UX tasarımı
  8. Ses tasarımı yaklaşımı ve kullanılan ses öğeleri
  9. Müzik, efekt ve ortam seslerinin kullanım amaçları
  10. Teknik altyapı ve kullanılan yazılımlar
  11. Grup üyeleri ve görev dağılımları
  12. Dört haftalık iş akış planı
  13. Süreç Değerlendirmesi
  14. Teslim ve Sınav Koşulları

## Yaklaşımlar

1. Mevcut notlarla aynı markdown → PDF düzeni, yalnız metin. Hızlı ama görselsiz.
2. **Seçilen:** aynı düzen + kapak sayfası, oyun içi ekran görüntüleri ve ilerleme akış şeması. Hoca oyunu açmadan
   görebilir; metin zaten notlarda hazır.
3. Word (.docx). Elle düzenlemesi kolay ama hantal, notlarla tutarsız görünür.

## Tasarım

- **Dosyalar:** `docs/gdd/strawman-gdd.md` (kaynak), `docs/gdd/strawman-gdd.pdf` (teslim), görseller
  `docs/gdd/img/`. PDF mevcut dönüştürücüyle (ses/level notlarındaki) üretilir; kapak sayfası eklenir.
- **Kapak:** STRAWMAN, "Oyun Tasarım Dokümanı", ekip 2(B+K), üyeler, ders/tarih.
- **Ton:** dışarıya yazılmış, akıcı Türkçe. Ekip içi iş notları, "arkadaşa bırakıldı" türü ifadeler ve kod yolları
  girmez (teknik bölümde gerektiği kadar).
- **Hikâye:** dönemeç (her şeyin Wayne'in zihninde geçmesi) bir tasarım dokümanı olduğu için açıkça anlatılır, ama
  oyunda yalnızca sezdirildiği ve bunu sağlayan ipuçları da belirtilir.
- **Ekran görüntüleri (Unity Play modunda, ~6–8 adet):** ana menü, ayarlar, giriş sinematiği, çiftlik/ev dışı,
  ev içi, not defteri, ipucu kağıdı okuma ekranı, bodrum. Geçici dosyalar silinir; seçilenler `docs/gdd/img/`'e.
- **Akış şeması:** 11 adımlık ilerleme zinciri (posta kutusu → … → bodrum), basit bir görsel (SVG/PNG).
- **Kaynaklar:** `docs/level-notlari.md`, `docs/ses-notlari.md`, `docs/oyun-incelemesi.md`,
  `docs/superpowers/specs/*`, kod (kontroller, ayarlar) ve git geçmişi.
- **Hedef kitle ve tür (benim önerim):** birinci şahıs, hikâye odaklı psikolojik korku/gerilim; 16+; 15–25 dk tek
  oturum.
- **Mevcut eksikler** (kayıt yok, envanter ekranı yok vb.) süreç değerlendirmesinde dürüstçe, "gelecek çalışma"
  olarak geçer.

## Ekipten gelecek bilgiler

Bunlar gelene kadar dokümanda `[doldurulacak]` olarak işaretli kalır:

- Üyelerin gerçek adları ve sezber0'ın görevi (git'te: KeremGoceli, Mozzie-exe, iDavidGTX, sezber0).
- Dört haftalık planın nasıl bölüneceği (proje 9 Ekim–7 Aralık arası). Gelmezse git geçmişinden dört evreye bölen
  bir öneri yazılır.
- Süreç değerlendirmesi için ekibin görüşü (neler iyi gitti, neler zorladı). Gelmezse git ve notlardan bir taslak.
- Teslim ve Sınav Koşulları: ödev metninde bu bölüm için ne istendiği.

## Hedef olmayanlar

- Oyunda değişiklik yapmak; GDD yalnızca belgeler.
- Level arkadaşının Türkçe ipucu metinlerini değiştirmek (alıntılanır, düzeltilmez).

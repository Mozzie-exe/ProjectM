# Koyu sis ve karanlık dış mekân — kısa tasarım

Tarih: 11 Aralık 2026 · Durum: onaylandı, uygulandı (sis 0.03/0.04/0.06, 15–150 m; ay 1.3)

## Neden

Oyunu oynayınca: "Feneri açsam da açmasam da önüm görünüyor, fenerin bir işlevi yok gibi." Ev–ahır yolunda ve
tarlada alınan karelerde fener kapalıyken yer aslında karanlıktı. "Görünüyor" hissinin kaynakları:

- açık gri sis (renk ~0.32): uzaktaki silo ve ahır sisin içinde açık renkli parlıyor, sis bir şey saklamıyor;
- aydınlık gökyüzü ve ay (yönlü ışık 1.9): yön bulmak hiç zorlaşmıyor.

Yol haritası 1.3'teki (boş yürüyüşlere olaylar) olaylar da bu görüşe göre kurulacak: sis uzağı yutmazsa
"sisten bir şey belirir" ya da "uzakta bir ışık söner" gibi olaylar etki etmez. Bu yüzden önce bu iş yapılıyor.
P4'teki (9 Aralık, `docs/performans-olcumu.md`) sis mesafesi kararının üzerine kurulur; mesafe sınırı değişmez.

## Hedefler

- Fener kapalıyken ağaç ve mısır siluetleri gökyüzüne karşı **görünür kalır** (kullanıcı kararı).
- Uzaktaki binalar parlamaz, kararıp sisin içinde kaybolur.
- Yanan pencereler ve sokak lambaları sisin içinden seçilir; oyuncu ışığa doğru yürüyerek yön bulur.
- Fener kapalıyken yer ve yakın ayrıntılar zor seçilir; fener belirgin işe yarar.

## Hedef olmayanlar / kaçınılacaklar

- Fenersiz zifiri karanlık (oyuncu yolunu kaybeder, 2,2 km yürüyüş yorucu olur).
- İç mekânları (ev, bodrum, ahır, kulübe) karartmak; onlar ayrı ışıklarla çalışıyor.
- Sinematiklerin görünümünü bozmak (giriş ve son sinematik aynı sahne ayarlarını kullanıyor; kontrol edilecek).

## Yaklaşımlar

1. **Koyu sis, mesafe aşağı yukarı aynı (kullanıcı seçti).** Renk koyu gece mavisi, başlangıç ~15 m, bitiş ~150 m
   (performans testinin 120–200 m aralığında). Gökyüzü sislenmediği için siluetler kalır; lambalar sisin içinden seçilir.
2. Yakın, ~90 m'de tam kapanan sis: daha boğucu ama uzaktaki pencereler ve lambalar da kaybolur, yön bulmak zorlaşır.
3. Mesafeyle yoğunlaşan (üstel) sis: parlak ışıklar her mesafeden görünür ama yakında pus bırakır, ayarı en zor olan.

## Yapılacaklar (değerler kareye bakılarak ince ayarlanır)

- Sis: doğrusal kalır; renk ~(0.03, 0.04, 0.06), başlangıç ~15 m, bitiş ~150 m. Oyuncu kamerasının uzak kesme
  mesafesi sis bitişinden kısa olmamalı (mevcut test).
- Ay (yönlü ışık): 1.9 → ~1.3 (benim önerim: yer biraz daha kararsın, siluetler kalsın).
- Gökyüzü: gerekirse gökyüzü malzemesinin parlaklığı hafifçe kısılır; siluetler kaybolacak kadar değil.
- Testler: sis rengi koyu (en parlak kanal ≤ 0.1), sis bitişi 120–200 m aralığında kalır, ay ışığı ≤ 1.5.
- Kontrol: aynı iki noktadan (ev–ahır yolu, tarla) fener açık/kapalı önce–sonra kareleri; ayrıca ev önü,
  giriş sinematiğinden bir kare ve Düşük kalite seviyesi.

## Yapıcıya kalan

- Kesin renk ve ışık değerleri karelere bakılarak seçilir.
- Ayarlar'daki parlaklık ayarı ekranı karanlık olanlar için telafi eder; değişmez.

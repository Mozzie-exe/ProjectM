# İlk 5 dakika (yol haritası 1.4) — tasarım

**Neden:** Sinematik merakı kuruyor, ama kontrol oyuncuya geçince hedef yok ve ahıra kadar (~80 sn) kurulmuş bir korku
anı yok. Oyuncular ve yayıncılar en çok burada bırakır.

**Seçenekler:** A ışık ve kapı (kullanıcı seçti, 13 Aralık); B yalnızca hedef (yolu netleştirir, korkutmaz); C sinematiği
kısaltmak (telefon konuşması hikâyenin temeli, zaten atlanabiliyor).

**Kurgu**
1. Hedef: kontrol geçince iki satır düşünce yazısı, sesi yok: "Işıklar sönmeden gel" yazıyordu. Geç kaldım. / Eve bakmalıyım.
2. Işık: yoldan görünen ön pencere (`Cam_E_On1`), oyuncu ~56 m'den bakarken ~6,5 sn yanar. Camda
   kıpırdamayan bir korkuluk gölgesi var. Sonra titreyip söner. Oyuncu yaklaşırsa hemen söner.
3. Posta kutusu: not okunana kadar kapağı rüzgârda tıkırdar.
4. Ön kapı: oyuncu zincirli kapıyı dener (ya da yanına gelip uzaklaşır); içeriden üç kez vurulur, kapı sarsılır.
   Sonra Wayne nereye bakacağını söyler: not okunmadıysa posta kutusu, okunduysa ahır.

**Sınırlar:** Sinematiğe dokunulmaz. Her olay bir kez olur. Yazılar Türkçe ve İngilizce. Sesler Pixabay'den.
**Kod:** `ArrivalMath` (kurallar), `ArrivalScare` (sahne), `KnockDoor` (kapı denemesi), `ArrivalScareBuilder` (menü).

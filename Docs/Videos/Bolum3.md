# Bölüm 3 Videosu · Döngüler

**Süre hedefi:** ~5 dk · **Anlatıcı:** Berkay (ElevenLabs sesi) · **Defne:** yalnızca ekranda yazılı balon, seslendirilmez.

**Kazanımlar:** 1 (tekrar eden adımları fark eder), 2 (sayılı ve koşullu döngü). 3 (döngü + koşul) ve 4'e (döngülü / döngüsüz karşılaştırma) zemin hazırlar.

**Nasıl kullanılır**
- ElevenLabs'e `Bolum3_seslendirme.txt` yapıştırılır, tek bir ses dosyası (`Bolum3.mp3`) alınır.
- Yalnızca `> ` ile başlayan satırlar okunur. *Ekran* notları kurgu içindir.
- "Tur" yalnızca döngünün tekrarı için, programın her çalışması için "sipariş" (oyunla aynı).

---

## B3-01 · Kanca (~0:00–0:35)
**Ekran:** Kalite Odası'nın ışıkları yanık; kamera Seri Üretim Odası'na geçer. Bandın batı ucundaki hazne malzemeleri tek tek bırakır. Bölüm 2'den uzun, aynı blokların tekrar ettiği bir program kayar; "100 oyuncak?" yazısı.

> Hoş geldin baş mühendis! Kalite Odası artık çalışıyor. Şimdi sırada Seri Üretim Odası var. Kasabadan büyük siparişler gelmeye başladı. Bandın başındaki hazne, malzemeleri banda tek tek bırakıyor. Hatırlıyor musun? Kalite Odası'nda her oyuncak için aynı blokları tekrar tekrar yazdık. Peki ya yüz oyuncak gelirse? Defne'nin aklına güzel bir fikir geldi: Makineye "tekrarla" diyebilsek?

**Ekran:** Defne balonu: *"Makineye 'tekrarla' diyebilsek?"*

---

## B3-02 · Döngü nedir? (~0:35–1:05)
**Ekran:** Merdiven çizimi; bir karakter basamak basamak çıkar, her basamakta aynı "Bir basamak çık" kartı parlar. Sonra kartlar tek bir "tekrarla" kutusuna toplanır. Tanım kartı: **DÖNGÜ** · Aynı adımları tekrar tekrar çalıştırmak.

> Merdiven çıkarken ne yaparsın? Bir basamak çıkarsın. Sonra bir basamak daha. Sonra bir basamak daha. Hep aynı adım! Her basamağı ayrı ayrı söylemeyiz. "Bir basamak çık, bunu tekrarla" deriz.

> Bir işi tekrar tekrar yaptırmaya döngü diyoruz. Döngü, aynı adımları yeniden yazmadan tekrar çalıştırır.

---

## B3-03 · Sayılı döngü (~1:05–1:50)
**Ekran:** 24 bloklu uzun program ekrandan taşar. Sonra dört blok "6 kez tekrarla" bloğunun içine kayar; blok sayısı 24 → 6. Fabrika: 6 mavi top A'ya gider, döngünün yanında "1 / 6, 2 / 6 …" sayacı.

> Fabrikada şöyle bir iş düşün: Altı ham plastik geliyor. Hepsi mavi top olup A kutusuna gidecek. Her biri için dört blok gerekiyor: al, kalıba dök, boya, gönder. Döngü olmadan bu, yirmi dört blok eder!

> Döngüyle ise bu dört bloğu "tekrarla" bloğunun içine koyarız. Kaç kez olacağını da seçeriz: altı kez. Hepsi bu kadar!

> Döngünün her tekrarına bir tur deriz. Program çalışırken döngünün yanında bir sayaç kaçıncı turda olduğunu gösterir: altıda bir, altıda iki, diye ilerler. Altıncı tur bitince döngü durur.

---

## B3-04 · Kaç tane geleceğini bilmiyorsak (~1:50–2:40)
**Ekran:** İki takvim kartı: *Bugün 4* · *Yarın 7*. "4 kez" ile bantta 3 malzeme kalır (sarı uyarı); "7 kez" ile bant biter, Defne: *"Alınacak malzeme kalmadı!"* Sonra "Bant boşalana kadar tekrarla" bloğu; iki siparişte de bant boşalınca durur, sayaç "3. tur" gibi yazar. Tabak ve kaşık çizimi.

> Ama bazen kaç malzeme geleceğini önceden bilemeyiz. Mesela bugün dört malzeme geliyor, yarın yedi. Programa "dört kez" yazarsan, yedi malzemeli günde üç malzeme bantta kalır. "Yedi kez" yazarsan, dört malzemeli günde bant biter ve makine "alınacak malzeme kalmadı" der.

> Bunun için başka bir döngü var: "Bant boşalana kadar tekrarla." Bu döngü sayı sormaz. Bantta malzeme oldukça döner, bant bitince durur.

> Yemek yerken de böyle yaparsın. Tabakta yemek bitene kadar bir kaşık daha alırsın. Kaç kaşık olacağını önceden saymazsın.

---

## B3-05 · Hangisi ne zaman? (~2:40–2:55)
**Ekran:** İki sütun: **Sayıyı biliyorum → 6 kez tekrarla** · **Bilmiyorum → Bant boşalana kadar tekrarla**.

> Peki hangisini ne zaman kullanacağız? Kaç kez olacağını biliyorsan, sayılı döngüyü kullan. Bilmiyorsan, bir şey olana kadar dönen döngüyü kullan.

---

## B3-06 · Döngünün içinde koşul (~2:55–3:30)
**Ekran:** "Bant boşalana kadar tekrarla" bloğunun içinde Al + eğer bozuk mu? → C, değilse eğer kırmızı mı? → A, değilse → B. Karışık oyuncaklar sırayla gelir, her turda tarayıcı ✓ / ✗ yakar, oyuncak doğru kutuya gider.

> Şimdi iki fikri birleştirelim. Oyuncaklar bantta karışık geliyor. Bozuklar C'ye, kırmızılar A'ya, diğerleri B'ye gidecek. Döngünün içine bir "eğer" bloğu koyarız. Böylece döngünün her turunda yeni bir oyuncak alınır ve ona yeniden soru sorulur. Döngü işi tekrar eder, koşul doğru kutuyu seçer.

---

## B3-07 · İçinde mi, dışında mı? (~3:30–4:05)
**Ekran:** "Al" döngünün üstünde, dışarıda. 1. turda oyuncak alınır; 2. turda masa boş, bant aynı kalır (kırmızı çerçeve). "Al" döngünün içine kayar, bant azalmaya başlar. Akış şeması: Başla → Al → karar kutuları → … ve aşağıdan "Al"a geri dönen ok.

> Dikkat etmen gereken bir şey var: Hangi blok döngünün içinde, hangisi dışında? "Al" bloğu döngünün dışında kalırsa, makine yalnızca bir kez malzeme alır. Sonraki turlarda masada yeni oyuncak olmaz ve bant hiç azalmaz.

> Akış şemasında döngüyü geri dönen bir okla gösteririz. Ok, tekrar edilecek ilk adıma, yani "Al" adımına döner. Böylece her turda yeni bir oyuncak alınır.

---

## B3-08 · Özet (~4:05–4:25)
**Ekran:** Dört kart: **Döngü · Kez tekrarla / Boşalana kadar · Döngü + koşul · İçinde mi?**

> Hadi toparlayalım. Döngü, aynı adımları tekrar tekrar çalıştırır. Sayıyı biliyorsan "kez tekrarla", bilmiyorsan "bant boşalana kadar tekrarla" kullanırsın. Döngünün içine koşul koyarak her tura ayrı karar verdirebilirsin. Ve tekrar edilecek her blok döngünün içinde olmalı.

---

## B3-09 · Göreve geçiş (~4:25–5:00)
**Ekran:** Aşama 1 → Aşama 2 → Usta Görevi çipleri. Tekrarla bloğundaki sayı çipi menüsü (2-10) açılır, 6 seçilir. "1. sipariş: 4 · 2. sipariş: 7" kartı. Usta kuralları (bozuk → C, kırmızı → A, diğer → B, "2 hata!"), ✕ blok ekleme / silme, ✓ yer ve ayar. Adım adım düğmesi. En sonda Seri Üretim Odası'nın ışıkları yanmayı bekler.

> Bu odada seni iki aşama ve bir Usta Görevi bekliyor. Birinci aşamada altı mavi top yapacaksın. Tekrarla bloğunu programa koyunca kaç kez döneceğini üstündeki düğmeden seçersin.

> İkinci aşamada iki sipariş gelecek: önce dört, sonra yedi malzeme. Programın her çalışmasına sipariş diyoruz, tur ile karışmasın. Aynı program iki siparişte de doğru çalışmalı.

> Usta Görevinde dedenin programını düzelteceksin. Kural şu: Bozuklar C'ye, kırmızılar A'ya, diğerleri B'ye gider. Programda iki hata var. Yine yeni blok ekleyemez, blok silemezsin. Yalnızca blokların yerini ve ayarını değiştirirsin. Takılırsan Adım adım düğmesine bas ve döngünün her turunda masaya yeni oyuncak gelip gelmediğine bak.

> Seri Üretim Odası seni bekliyor, baş mühendis. Hadi makineye tekrar etmeyi öğretelim!

---

## Kurgu notları
- **Oyunla uyum:** Aşama 1 = 6 ham plastik → mavi top → A, "6 kez tekrarla" (döngüsüz 24 blok). Aşama 2 = iki sipariş (4 ve 7) → kırmızı araba → B, "Bant boşalana kadar tekrarla". Usta (Karışık Bant) = iki sipariş (5 ve 7), bozuk → C, kırmızı → A, diğer → B; hatalar: "Al" döngünün dışında, önce "kırmızı mı?" soruluyor.
- **Blok adları oyundaki gibi:** "6 kez tekrarla", "Bant boşalana kadar tekrarla". Sayaç "3 / 6" ya da "3. tur".
- **Oyun kayıtları gereken yerler:** B3-01 (hazne), B3-03 (tur sayacı), B3-04 (iki sipariş), B3-07 ("Al" dışarıda hatası).

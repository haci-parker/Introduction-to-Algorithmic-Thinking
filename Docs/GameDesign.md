# Oyun Tasarımı

## Ürün vizyonu
- **Vaat:** Hiç kod yazmamış bir 6. sınıf öğrencisi, 2 saatte bir oyuncak fabrikasını kendi algoritmasıyla çalıştırır.
- **His:** Merak, ustalık, gurur.
- **Temel fikir:** Algoritma yazmak = fabrikayı çalıştırmak. Öğrenilen kavram ile oyundaki eylem birebir aynı.
- **Kapsam ilkesi:** Az ama iyi. Yeni görev eklemek yerine mevcut görevleri cilala.

## Hikâye
Çarkçı Oyuncak Fabrikası yıllardır kapalı. Makineler sağlam ama **programları silinmiş**; fiziksel tamir yok, öğrenci **otomasyonu yeniden kuruyor**. Fabrikayı kuran usta artık çalışamıyor. Torunu **Defne** makineleri tanıyor ama programlamayı bilmiyor. Kasabadan 23 Nisan için oyuncak siparişleri gelince öğrenciden yardım istiyor; öğrenci **baş mühendis** oluyor.

Her oda programlanıp çalışmaya başladıkça fabrika canlanıyor. Finalde öğrencinin ürettiği oyuncaklar kamyonla kasabaya gidiyor.

**Final cümlesi (Defne):** "Başardık! Dedem bunu görse çok gururlanırdı. Artık sen de bir ustasın."

## Defne (takım arkadaşı)
- Fabrikanın eski ustasının torunu, öğrenciyle yaşıt. Makineleri biliyor (bilgi), öğrenci programlamayı öğreniyor (beceri). Öğretmen değil, birlikte düşünen bir arkadaş.
- **Görevleri anlatır:** "Bugün 3 araba üreteceğiz!"
- **Makineleri tanıtır:** "Bu boya makinesini dedem kendi yapmış!"
- **Hatada birlikte düşünür:** "Hmm, ördek yanlış kutuya gitti. Hangi blok onu oraya gönderdi, bakalım mı?"
- **Başarıda en çok o sevinir.**
- Tepki şiddeti olaya göre (bkz. `UI.md`): program yazılırken sakin, hatada destekleyici, aşama bitince sevinçli, oda canlanınca en coşkulu.
- **Görsel:** Şimdilik yer tutucu (hardal sarısı daire, içinde "D"). Gerçek portre cila aşamasında. Düşünülen yön: kalın çizgili flat vektör, 6 ifade (gülümsüyor, çok mutlu, şaşkın, düşünceli, üzgün ama gülümsüyor, konuşuyor), imza detaylar: alnından kayan büyük gözlük, burnunda yağ lekesi, eksik ön diş, elinde küçük anahtar. Başka bir oyunun karakterini kopyalama.

## Üretim yolculuğu = bölümler
Her oda üretimin bir adımı, her adım bir algoritma kavramı:

| # | Oda | Üretim adımı | Kavram |
| --- | --- | --- | --- |
| 1 | Kalıp ve Boya Odası | Ham plastik kalıba dökülür, boyanır | Algoritma, sıralama, ayrıştırma, akış şeması |
| 2 | Kalite Odası | Oyuncaklar kontrol edilip ayrılır | Koşullar |
| 3 | Seri Üretim Odası | Aynı işlem çok sayıda oyuncağa tekrarlanır | Döngüler |
| 4 | Paket ve Sevkiyat Odası | Oyuncaklar sayılıp kutulanır, kamyona yüklenir | Değişkenler |

Hata ayıklama ve verimlilik ayrı bir bölüm değil; "Adım adım" modu ve ipuçları her bölümde destek olarak var. Fonksiyonlar kursta yok.

## 120 dakikalık akış
Her bölüm aynı ritim: **kazanım kartı → video → görev (2 aşama) → Usta Görevi → yansıtma.**

| Parça | Süre |
| --- | --- |
| Giriş (hikâye, kazanım kartı, arayüz turu) | 5 dk |
| Bölüm 1-4, her biri: video 5 + görev 10 + Usta 8 + yansıtma 2 | 4 × 25 = 100 dk |
| Test (8 soru, her bölümden 2) | 10 dk |
| Kapanış (Mühendis Karnesi) | 5 dk |
| **Toplam** | **120 dk** |
| Bonus: 23 Nisan Siparişi | Süre dışı, isteğe bağlı |

Süreler ortalama öğrenci için; yavaş öğrenciyi 3. kademe ipucu (çözümün ilk adımı) korur.

## Oyuncaklar
- **Ham plastik:** Beyazımsı, yumuşak köşeli blok. Kalıba dökülünce oyuncak olur.
- **Tür:** Araba, Ördek, Top.
- **Renk:** Kırmızı, Yeşil, Mavi (kalıptan çıkınca beyaz). Renk körlüğü için her rengin sembolü var: kırmızı **üçgen**, yeşil **daire**, mavi **kare**. Kırmızı koyu, yeşil açık ve turkuaza yakın.
- **Durum (Bölüm 2'den itibaren):** Sağlam, Bozuk (C kutusuna). Lekeli durumu kodda duruyor ama görevlerde kullanılmıyor.
- Renk oyunda bir veri (koşullarda kullanılıyor); sahnede ve arayüzde başka baskın kırmızı/yeşil/mavi kullanma.

## Fabrika
- **Bant:** Ham plastikleri masaya taşır.
- **Masa:** İşlemlerin yapıldığı yer.
- **Kalıp makinesi:** Ham plastiği araba / ördek / top yapar.
- **Boya makinesi:** Masadaki oyuncağı boyar.
- **Pistonlar:** Oyuncağı A ve B kutularına iter. C kutusu bandın düz devamı.
- **Kamera (Bölüm 2'den itibaren):** Oyuncağın rengine, türüne ve durumuna bakar.
- **Kutu kapatma (Bölüm 4):** A kutusundaki kutuyu kapatır.

## Bloklar
| Blok | Açıldığı bölüm |
| --- | --- |
| **Başla** (şapka biçimli, her programda zorunlu) | 1 |
| Sıradaki malzemeyi al | 1 |
| Kalıba dök: araba / ördek / top | 1 |
| Boya: kırmızı / yeşil / mavi | 1 |
| Gönder → A / B / C | 1 |
| Eğer … ise / değilse, değilse eğer | 2 |
| VE / VEYA / DEĞİL | 2 |
| Koşul seçenekleri: renk, tür, durum | 2 |
| N kez tekrarla | 3 |
| Bant boşalana kadar tekrarla | 3 |
| Sayaç: artır / sıfırla, sayı karşılaştırma (sayaç = 3 vb.) | 4 |
| Kutuyu kapat | 4 |

"Bitir" bloğu yok; program son blokta biter. Başla olmadan program çalışmaz, Defne uyarır.

## Bölümler ve görevler

### Bölüm 1 · Kalıp ve Boya Odası: Algoritma
- **Video:** Algoritma, girdi-çıktı (ham plastik girer, oyuncak çıkar), büyük işi küçük adımlara bölmek, sıranın önemi, akış şeması. Günlük örnek: tost yapmak.
- **Görev 1-1, Aşama 1:** Üç ham plastik, üç iş. Her biri kalıba dökülüp doğru kutuya gönderilir: Başla → Al → Kalıba dök → Gönder (× 3). Boş masaya kalıp dökülemez, ham plastik gönderilemez.
- **Görev 1-1, Aşama 2:** Dört ham plastik, tam üretim: kalıba dök, boya, gönder; biri boyasız gidecek. Öğrenci büyük işi adımlara böler.
- **Usta Görevi 1, Bozuk Tarif:** Uzun bir akış şeması ve ona göre yazılmış iki hatalı program (boya kalıptan önce gelmiş, son oyuncak yanlış kutuya gidiyor). Yeni blok eklenmez, bloklar silinmez; öğrenci yalnızca blokların yerini ve ayarını değiştirir. Şemayla karşılaştırıp düzelt. Akış şeması paneli açılıp kapanabilir.
- **Yansıtma:** "Sabah okula hazırlanırken yaptığın adımları yaz. Hangi iki adımın yeri değişirse sorun çıkar?"

### Bölüm 2 · Kalite Odası: Koşullar
- **Hikâye:** Kalıp ve Boya Odası'ndan çıkan oyuncaklar artık bantla Kalite Odası'na geliyor. Dedenin kalite makinesi her oyuncağa bakıp rengini, türünü ve bozuk olup olmadığını görebiliyor ama neye göre karar vereceğini bilmiyor; programı silinmiş. Oyuncaklar karışık sırayla geliyor, bu yüzden makinenin "eğer … ise" diye karar vermesi gerekiyor. Bölüm sonunda oda canlanıyor (lamba yanar, kalite damgası çalışır).
- **Video:** Eğer / değilse, değilse eğer, VE / VEYA, koşulların sırası. Günlük örnek: "Yağmur yağıyorsa şemsiye al."
- Bu bölümden itibaren oyuncakların sırası bilinmez; program her oyuncak için baştan çalışır (otomatik "her oyuncak için" döngüsü, döngüler 3. bölümde açıkça öğretilir). Oyuncaklar bantta hazır gelir (kalıp ve boya yapılmış).
- Yapı Bölüm 1 ile aynı: Aşama 1 → Aşama 2 → Usta Görevi → test (Defne'nin notları) → Puanlama. Yansıtma yok.
- **Görev 2-1, Aşama 1:** Kırmızı A, yeşil B, mavi C ("değilse eğer" zinciri).
  - Defne giriş: "Burası Kalite Odası! Oyuncaklar karışık sırayla geliyor. Makine her oyuncağa bakıp nereye gideceğine karar vermeli."
  - Görev başı: "Eğer … ise bloğuyla makineye soru sordur, cevaba göre kutuyu seç."
  - Başarı: "Makine artık renkleri ayırt ediyor! Şimdi iki soruyu birlikte soralım."
  - İpuçları: (1) "Makine her oyuncak için ne sormalı? Önce rengine bak." (2) "Parlayan blok 'Değilse eğer'. İkinci rengi onunla sor." (3) "Eğer kırmızı → A, değilse eğer yeşil → B, değilse → C."
- **Görev 2-1, Aşama 2:** "Kırmızı VE araba" A'ya, diğerleri B'ye; ardından aynı oyuncaklarla "kırmızı VEYA araba". Fark kutulardaki sonuçta görülür.
  - Defne giriş: "Bu sefer makine iki şeye birden bakacak: rengine ve türüne."
  - Başarı: "Gördün mü? VE ile A kutusuna az oyuncak gitti, VEYA ile çok. Tek kelime her şeyi değiştirdi!"
  - İpuçları: (1) "VE: iki koşul da doğru olmalı. VEYA: biri doğru olsa yeter." (2) "Kırmızı top A'ya gitmeli mi? VE'de hayır, VEYA'da evet." (3) "Eğer kırmızı VE araba → A, değilse → B."
- **Usta Görevi 2, Kalite Hattı (hata ayıklama, Bölüm 1 Usta Görevi gibi):** Kural: bozuklar C'ye, kırmızı arabalar A'ya, kalanlar B'ye. Dedenin hazır programında koşulların sırası karışmış: önce "kırmızı VE araba" soruluyor, bu yüzden bozuk kırmızı araba A'ya gidiyor. Yeni blok eklenmez, silinmez; öğrenci yalnızca yer ve ayar değiştirir. Akış şeması paneli var.
  - Defne giriş: "Dedemin kalite programı burada ama bozuk bir araba müşteriye gidiyordu! Hangi soru önce sorulmalı?"
  - Başarı: "Bozuk oyuncaklar artık kaçamıyor! Kalite Odası çalışıyor!"
  - İpuçları: (1) "Adım adım çalıştır. Bozuk kırmızı araba hangi soruda yakalanıyor?" (2) "Bozuk oyuncak önce yakalanmazsa başka bir soruya 'evet' der." (3) "'Eğer bozuk' sorusu en başa gelmeli."
- **Test (Defne'nin notları):** Eğer/değilse, VE/VEYA farkı, koşulların sırası, akış şemasında karar (eşkenar dörtgen) üzerine 4 soru.
- **Oda canlanınca (Defne):** "Kalite Odası da çalışıyor! Artık hiçbir bozuk oyuncak kasabaya gitmeyecek."

### Bölüm 3 · Seri Üretim Odası: Döngüler
- **Video:** Aynı adımların tekrarı, sayılı döngü, koşullu döngü, döngünün içinde koşul. Günlük örnek: merdiven çıkmak.
- **Görev 3-1, Aşama 1:** 10 ham plastik, hepsi mavi top olacak: Başla → 10 kez tekrarla { Al, Kalıba dök, Boya, Gönder }.
- **Görev 3-1, Aşama 2:** İki tur, oyuncak sayıları farklı; "bant boşalana kadar tekrarla" gerekir.
- **Usta Görevi 3, Karışık Bant:** İki tur, döngünün içinde koşul: bozuklar C'ye, kırmızılar A'ya, diğerleri B'ye.
- Defne döngünün programı kısalttığını bir gözlem olarak söyleyebilir; blok sayısı puanı etkilemez.
- **Yansıtma:** "Tekrar tekrar yaptığın bir işi düşün. Kaç kez yapacağını önceden biliyor musun, yoksa bir şey olana kadar mı yapıyorsun?"

### Bölüm 4 · Paket ve Sevkiyat Odası: Değişkenler
- **Video:** Değişken bir kutu gibidir, içinde bir sayı saklar. Değer verme, artırma, sıfırlama; değişkene göre karar verme (sayı karşılaştırma).
- **Görev 4-1, Aşama 1:** Her oyuncakta sayacı 1 artır; bant bitince sayaç kaç oyuncak geçtiğini göstersin. Adım adım modda sayacın değişimi izlenir.
- **Görev 4-1, Aşama 2:** Sayaç 3 olunca kutuyu kapat ve sayacı sıfırla.
- **Usta Görevi 4, Sevkiyat:** Kırmızılar A'daki 3'lü kutulara, diğerleri B'ye. İkinci bir sayaç kapanan kutuları sayar; 4 kutu olunca kamyon dolar ve yola çıkar.
- **Yansıtma:** "Günlük hayatta aklında tuttuğun bir sayı düşün (skor, adım sayısı...)."

### Bonus · 23 Nisan Siparişi (süre dışı)
Bütün odalar bir arada; sıra, koşul, döngü ve değişken. Bitince kamyon kasabaya gider, Defne'nin final cümlesi gelir.

### Giriş
1. **Hikâye sahnesi (2 dk):** Task sahnesi ışıkları sönük. Kapı gıcırdar, ışık süzülür, kamera tozlu fabrikanın üstünden geçer. Defne: "Merhaba! Ben Defne. Bu fabrikayı dedem kurdu ama makinelerin programları silinmiş. Kasabadan siparişler geliyor, bana yardım eder misin?" Tek düğme: "Yardım ederim!" Konuşma tıklayınca ilerler. Yalnızca ilk girişte.
2. **Kazanım kartı (1 dk):** 4 madde, 4 oda; oda tamamlandıkça yanındaki simge yanar.
3. **Arayüz turu (2 dk):** Tek malzeme, iki blok açık (Al, Gönder → A), diğerleri kilitli. Defne bir blok sürükletir, Çalıştır'a bastırır; bant ilk kez hareket eder. Hata yapılamaz, puan yok.

## Değerlendirme
- **Oyun yolu değil sonucu kontrol eder:** Program bitince fabrikanın son hali (her oyuncak doğru kutuda, doğru renkte, bantta ve masada bir şey kalmamış, kutular doğru sayıda kapalı) hedefle karşılaştırılır. Bir problemin birden fazla doğru çözümü olabilir; **blok sayısı ölçüt değil.**
- **Aşamalar:** Puansız, yıldızsız. Bitince yalnızca Defne'nin kutlaması.
- **Usta Görevi yıldızları:** ★ işi tamamla · ★★ en fazla 5 denemede ya da adım adım modla · ★★★ ipucusuz ya da yalnızca 1. kademe ipucuyla. Yıldızlar bilerek bonkör; rubrik puanı ayrı hesaplanır. Yıldızlar hiçbir şeyin kilidi değil; karnede ve Hub'da gösterilir.
- **Puanlama (100):** 4 Usta Görevi 60 (her biri 15), test 40. Yansıtma en fazla **+10 bonus** (bölüm başına 2,5; en az 10 kelime yazan alır).
- **Usta Görevi rubriği (50 üzerinden, 15'e ölçeklenir):**

| Ölçüt | Usta (tam) | Kalfa (yarım) | Çırak (çeyrek) | Puan |
| --- | --- | --- | --- | --- |
| Doğruluk | İşin tamamı doğru | En az %70 doğru | %70'ten az doğru | 20 |
| Yapı kullanımı | Bölümün hedef yapısı (sıra, koşul, döngü, değişken) yerinde kullanılmış | Kullanılmış ama gereksiz tekrar var | Kullanılmamış | 15 |
| Bağımsızlık | İpucusuz | 1. ya da 2. kademe ipucu | 3. kademe ipucu | 10 |
| Hata ayıklama süreci | En fazla 3 denemede ya da adım adım modla | 4-6 denemede | 6'dan fazla deneme | 5 |

- **Puanın gösterilmesi:** Usta Görevi rubrik puanı görev bitince hesaplanır ama öğrenciye bölümün testinden sonra gösterilir. Rubrik her an görülebilir: fabrika, video ve test ekranlarında "Puanlama" düğmesi aynı paneli açar.
- **"Düzenli program" (yapı kullanımı) Bölüm 1'de:** Doğru program, çözümün blok sayısını (`targetBlockCount`) aşmıyorsa Usta, aşıyorsa Kalfa, görev bitmediyse Çırak.
- **Bölüm testi (Bölüm 1'de yapıldı):** Görevlerden sonra aşama çubuğunda "Test" olarak durur; Usta Görevi bitince sağ alttaki "TEST →" düğmesiyle geçilir. Defne'nin "Makine Notlarım" kâğıdı: 4 çoktan seçmeli soru, her biri 2,5 puan. Tekrar açılabilir; puan ilk çözüşten gelir, sonrakiler alıştırma.
- **Test:** 8 soru (her bölümden 2): çoktan seçmeli, çıktı tahmini, blok sıralama, akış şeması okuma, hata bulma.
- **Mühendis Karnesi:** Puanlar, rozetler ve 6 haneli doğrulama kodu. Öğrenci ekran görüntüsünü Classroom'a yükler.
- **İsteğe bağlı (kesin değil):** Yansıtma cevaplarına LLM ile tek cümlelik geri bildirim. LLM puan vermez. API anahtarı oyunda durmaz (araya küçük bir sunucu), kişisel veri gönderilmez, servis çalışmazsa oyun takılmaz.

## Kazanımlar (Bloom fiilleriyle)
- **Bölüm 1:** Algoritmayı günlük bir örnekle tanımlar · Bir işin girdisini, çıktısını ve adımlarını belirler · Adımları doğru sırayla dizerek program oluşturur · Basit bir akış şemasını blok programa dönüştürür.
- **Bölüm 2:** Koşul kavramını açıklar · Renge, türe ve duruma göre eğer-değilse kurar · VE / VEYA ile birleşik koşul yazar · Koşullu bir programın sonucunu tahmin eder.
- **Bölüm 3:** Tekrar eden adımları tanır · Sayılı ve koşullu döngü kullanır · Döngünün içinde koşul kullanır · Döngülü ve döngüsüz çözümü karşılaştırır.
- **Bölüm 4:** Değişkenin ne olduğunu açıklar · Sayaç oluşturur, artırır ve sıfırlar · Değişkenin değerine göre karar verir · Programdaki değişkenin değerini adım adım takip eder.

## Ders yönergesiyle ilişki
- **Yöntemler (3):** Doğrudan anlatım (videolar) · Simülasyon ve rol oynama (fabrika, baş mühendis rolü) · Problem tabanlı öğrenme (iş kartları, Usta Görevleri).
- **Fırsat eşitliği:** Kurulumsuz WebGL ve masaüstü sürüm, altyazılı videolar ve PDF özet, renk körü desteği (semboller), kaldığı yerden devam, oyun içi SSS.
- **Materyal:** Videolar kendi üretimimiz (oyun ekran kaydı ve anlatım); hazır video en fazla 1 dk olabilir; YouTube linki verilmez. Telifsiz kaynaklar (Kenney CC0, Poly Haven CC0, OFL fontlar).
- **Soru Panosu:** Asenkron soru-cevap (Padlet ya da Classroom); destek aracı, resmi yöntem değil.

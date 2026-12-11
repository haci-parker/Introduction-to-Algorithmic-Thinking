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
Her bölüm aynı ritim: **kazanım kartı → video → görev aşamaları → Usta Görevi → bölüm testi → Puanlama.**

Aşama sayısı bölüme göre değişir: Bölüm 1'de 2, Bölüm 2'de 3 aşama var. Yansıtma sorusu Bölüm 1 ve 2'de yok.

| Parça | Süre |
| --- | --- |
| Giriş (hikâye, kazanım kartı, arayüz turu) | 4 dk |
| Bölüm 1-4, her biri: video 5 + aşamalar 12 + Usta 8 + bölüm testi 3 | 4 × 28 = 112 dk |
| Kapanış (Mühendis Karnesi) | 4 dk |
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
- **Paket kutusu (Bölüm 4):** A'nın üstündeki açık karton. Program bitince kendiliğinden kapanır.

## Bloklar
| Blok | Açıldığı bölüm |
| --- | --- |
| **Başla** (şapka biçimli, her programda zorunlu) | 1 |
| Sıradaki malzemeyi al | 1 |
| Kalıba dök: araba / ördek / top | 1 |
| Boya: kırmızı / yeşil / mavi | 1 |
| Gönder → A / B / C | 1 |
| Eğer … ise / değilse, değilse eğer (soru boş gelir: "soru seç ▼"; varsayılan soru çözümü ele vermesin diye) | 2 |
| VE / VEYA / DEĞİL | 2 |
| Koşul seçenekleri: renk, tür, durum | 2 |
| N kez tekrarla | 3 |
| Bant boşalana kadar tekrarla | 3 |
| "sayaç = ◯" (ovale sayıyı öğrenci yazar, yalnızca rakam) | 4 |
| Oval "sayaç" bloğu; "◯ kere tekrarla" döngüsünün boşluğuna sürüklenir | 4 |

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
- **Ekipman (masa merkezde, her şey masada olur, kutuya gönderme en sonda):**
  - **Bant** (batı) ve **A / B / C kutuları**: Bölüm 1 ile aynı.
  - **Damga makinesi** (kuzey, yukarıdan iner): Bölüm 1'in kalıp presi, görünümü değişir. Sağlam oyuncağa onay damgası basar; damga oyuncakta görünür. Yeni blok: **Damga vur**.
  - **Boya makinesi** (güney): Bölüm 1 ile aynı görünüm. Boyasız oyuncakları boyar.
  - **Tarayıcı** (güneydoğu köşesi, ayak üstünde kamera, masaya ~45° çapraz bakar): Bütün koşulları o kontrol eder (renk, tür, boyasız mı, bozuk mu). Koşul sorulunca masadaki oyuncağa konik ışın gönderir, sonuç ✓ / ✗ olarak yanar. Damganın inişini, boya kolunu ve C'ye giden yolu kesmez.
  - Bozuk oyuncak bir bakışta anlaşılmalı (çatlak / kırık işareti).
  - Bir oyuncağın sırası: Al → Tarayıcı sorar (Eğer…) → gerekirse Boya / Damga → Gönder.
- **Video:** Eğer / değilse, değilse eğer, VE / VEYA, koşulların sırası. Günlük örnek: "Yağmur yağıyorsa şemsiye al."
- Oyuncakların sırası bilinmez: bant her çalıştırmada karışık sırayla gelir. Döngü yok (döngüler 3. bölümde); öğrenci her oyuncak için "Al → eğer … → Gönder" yazar. Oyuncaklar bantta hazır gelir (kalıp ve boya yapılmış).
- Yapı Bölüm 1 ile aynı: Aşama 1 → Aşama 2 → Usta Görevi → test (Defne'nin notları) → Puanlama. Yansıtma yok.
- **Görev 2-1, Aşama 1:** 3 oyuncak, iki renk: kırmızı A, yeşil B. Tek bir "eğer … ise / değilse" bloğuyla (Scratch'teki iki ağızlı blok). Blok listesinde yalnızca Başla, Al, eğer/değilse, Gönder.
  - Defne giriş: "Burası Kalite Odası! Oyuncaklar karışık sırayla geliyor. Makine her oyuncağa bakıp nereye gideceğine karar vermeli."
  - Görev başı: "Eğer … ise bloğuyla makineye soru sordur, cevaba göre kutuyu seç."
  - Başarı: "Makine artık renkleri ayırt ediyor! Şimdi iki soruyu birlikte soralım."
  - İpuçları: (1) "Makine her oyuncak için ne sormalı? Önce rengine bak." (2) "Parlayan blok 'eğer … ise / değilse'. Cevap 'evet' ise üst kısım, 'hayır' ise değilse kısmı çalışır." (3) "Al → eğer kırmızı mı? ise Gönder A, değilse Gönder B."
- **Görev 2-1, Aşama 2 ve 3:** Aşama 2'de "kırmızı VE araba" A'ya, diğerleri B'ye; Aşama 3'te aynı oyuncaklarla "kırmızı VEYA araba". 4 oyuncak. Fark kutulardaki sonuçta görülür (VE: 1 oyuncak, VEYA: 3).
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
- **Hikâye:** Kasabadan büyük siparişler gelmeye başladı. Dedenin Seri Üretim Odası'nda bandın başında bir **malzeme haznesi** var; hazne malzemeleri banda tek tek bırakıyor. Makineler aynı işi tekrar tekrar yapabiliyor ama program her oyuncak için baştan yazılırsa çok uzuyor. Defne, 2. bölümde her oyuncak için aynı blokları tekrar tekrar yazdığımızı hatırlatıyor: "Makineye 'tekrarla' diyebilsek?" Bölüm sonunda oda canlanıyor.
- **Ekipman:** Bölüm 1 ve 2'deki her şey (bant, kalıp presi, boya, tarayıcı, A / B / C). Yeni:
  - **Malzeme haznesi** (bandın batı ucunda): Bantta en fazla 5 malzeme görünür; fazlası haznede bekler, bant ilerledikçe banda iner.
  - **Tur sayacı:** Program çalışırken döngü bloğunun yanında "3 / 6" (sayılı döngü) ya da "3. tur" (bant boşalana kadar) yazar.
- **Yeni bloklar:** **Tekrarla: N kez** (2-10, çipten seçilir) ve **Bant boşalana kadar tekrarla**. İkisi de "eğer" gibi içine blok alır.
- **İki siparişli görev:** Program aynı görevde iki kez, iki farklı bantla çalışır (ör. önce 4, sonra 7 malzeme). İki sipariş de doğruysa görev biter. ("Tur" kelimesi yalnızca döngünün turları için kullanılır, karışmasın diye program turuna "sipariş" denir.) Sabit sayı yazan program turlardan birinde yanlış çıkar; böylece "kaç tane geleceğini bilmiyorsak" fikri yaşanarak öğrenilir.
- **Video:** Aynı adımların tekrarı, sayılı döngü, koşullu döngü, döngünün içinde koşul. Günlük örnek: merdiven çıkmak.
- **Görev 3-1, Aşama 1 · N kez tekrarla:** 6 ham plastik, hepsi mavi top olup A'ya gidecek. Döngüsüz yazılırsa 24 blok gerekir. Çözüm: Başla → 6 kez tekrarla { Al, Kalıba dök: top, Boya: mavi, Gönder → A }.
- **Görev 3-1, Aşama 2 · Bant boşalana kadar:** İki sipariş: önce 4, sonra 7 ham plastik; hepsi kırmızı araba olup B'ye gidecek. Çözüm: Başla → Bant boşalana kadar tekrarla { Al, Kalıba dök: araba, Boya: kırmızı, Gönder → B }.
- **Usta Görevi 3, Karışık Bant:** İki sipariş (5 ve 7 hazır oyuncak, sırası karışık), döngünün içinde koşul: bozuklar C'ye, kırmızılar A'ya, diğerleri B'ye. Dedenin programında iki hata var: "Al" döngünün dışında kalmış ve önce "kırmızı mı?" soruluyor (bozuk kırmızılar A'ya kaçıyor). Akış şemasıyla karşılaştırıp düzeltilir.
- Defne döngünün programı kısalttığını bir gözlem olarak söyleyebilir; blok sayısı puanı etkilemez.
- **Test:** 4 soru, 4 şık: değişken nedir; sayaç = 4 iken döngü kaç kez döner; değer döngüden sonra verilirse döngü kaç kez döner (0); sayaç = 2 ve iki döngüyle 6 oyuncaktan kaçı bantta kalır (2).
- **Yansıtma:** "Tekrar tekrar yaptığın bir işi düşün. Kaç kez yapacağını önceden biliyor musun, yoksa bir şey olana kadar mı yapıyorsun?"
- **Oda canlanınca (Defne):** "Seri Üretim Odası da çalışıyor! Sipariş ne kadar büyük olursa olsun makine yorulmaz."

### Bölüm 4 · Paket ve Sevkiyat Odası: Değişkenler
- **Hikâye:** Son oda. Kasabaya gidecek kamyon kapıda bekliyor; oyuncaklar 3'lü kutulara konup kamyona yüklenecek. Dedenin paketleme makinesi kutuya kaç oyuncak koyduğunu aklında tutamıyor; programı silinmiş. Defne: "Makinenin aklında bir sayı tutması lazım. Buna sayaç diyelim." Bölüm sonunda kamyon kutularla kasabaya gider (kursun finali).
- **Tek sayaç:** Bütün bölümde tek bir değişken var, adı "sayaç". Scratch'teki gibi değer verilir: "sayaç = ◯" bloğunda sayıyı öğrenci ovale yazar (yalnızca rakam; harf, eksi, özel karakter girilmez; en çok 3 hane; boş bırakılırsa 0). Değişken, döngünün tekrar sayısı olarak kullanılır: döngü programa konunca "◯ kere tekrarla" olarak gelir, oval "sayaç" bloğu boşluğa sürüklenir (tıklayınca da ilk boş yuvaya girer; boşluktaki ovale tıklayınca çıkar). Boşluk boşken çalıştırılırsa Defne uyarır. Artırma, sıfırlama ve sayı karşılaştırma bu bölümde yok (6. sınıf için sade tutuldu).
- **Ekipman:** Önceki odaların hepsi. Yeni:
  - **Paket kutusu** (A'nın üstünde açık karton): A'ya gönderilen oyuncaklar kutuya dizilir. Program bitince kutu kendiliğinden kapanır, kenara dizilir. "Kutuyu kapat" bloğu yok.
  - **Sayaç göstergesi:** Kutunun üstünde "Sayaç: N" tabelası; her değişimde zıplar.
  - **Kamyon:** Usta Görevi bitince kapanan kutular kamyona yüklenir; kamyon yola çıkarken saydamlaşarak kaybolur.
- **Yeni bloklar:** sayaç = ◯ · oval sayaç · ◯ kere tekrarla.
- **Video:** Değişken bir kutu gibidir, içinde bir sayı saklar. Değer verme; değişkeni döngüde tekrar sayısı olarak kullanma; değer vermenin sırası. Günlük örnek: oyunda skor tutmak.
- **Görev 4-1, Aşama 1 · Kutuya 4:** 6 oyuncak, kutuya 4 girecek, 2'si bantta kalır. Çözüm: Başla → sayaç = 4 → (sayaç) kere tekrarla { Al, Gönder → A }. sayaç = 3 yazılırsa "Kapanan bir kutuda 3 oyuncak var, 4 olmalıydı."
- **Görev 4-1, Aşama 2 · Yarı yarıya:** 6 oyuncak; 3'ü A'daki kutuya, 3'ü B'ye. Bant boşalmalı. Çözüm: Başla → sayaç = 3 → (sayaç) kere tekrarla { Al, Gönder → A } → (sayaç) kere tekrarla { Al, Gönder → B }. Aynı değişken iki döngüde kullanılır.
- **Usta Görevi 4, Sevkiyat:** 8 oyuncak; ilk 5'i A'daki kutuya, kalan 3'ü B'ye. Dedenin programı: Başla → (sayaç) kere tekrarla { Al, Gönder → A } → sayaç = 5 → Bant boşalana kadar { Al, Gönder → A }. İki hata: (1) değer döngüden sonra veriliyor, döngü çalışırken sayaç 0 olduğu için hiç dönmüyor; (2) ikinci döngü de A'ya gönderiyor, bütün 8 oyuncak kutuya giriyor ("Kapanan bir kutuda 8 oyuncak var, 5 olmalıydı."). Düzeltme: "sayaç = 5" döngünün önüne taşınır, ikinci döngüdeki Gönder B'ye çevrilir. Yeni blok eklenmez. Bitince kutu kapanır, kamyon kutuyla yola çıkar.
- **Test:** 4 soru, 4 şık: değişken nedir; sayaç = 4 iken döngü kaç kez döner; değer döngüden sonra verilirse döngü kaç kez döner (0); sayaç = 2 ve iki döngüyle 6 oyuncaktan kaçı bantta kalır (2).
- **Yansıtma:** "Tekrar tekrar yaptığın bir işi düşün. Kaç kez yapacağını önceden biliyor musun, yoksa bir şey olana kadar mı yapıyorsun?"
- **Oda canlanınca (Defne):** "Seri Üretim Odası da çalışıyor! Sipariş ne kadar büyük olursa olsun makine yorulmaz."

### Bölüm 4 · Paket ve Sevkiyat Odası: Değişkenler
- **Hikâye:** Son oda. Kasabaya gidecek kamyon kapıda bekliyor; oyuncaklar 3'lü kutulara konup kamyona yüklenecek. Dedenin paketleme makinesi kutuya kaç oyuncak koyduğunu aklında tutamıyor; programı silinmiş. Defne: "Makinenin aklında bir sayı tutması lazım. Buna sayaç diyelim." Bölüm sonunda kamyon kutularla kasabaya gider (kursun finali).
- **Tek sayaç:** Bütün bölümde tek bir değişken var, adı "sayaç". Scratch'teki gibi değer verilir: "sayaç = ___ olsun" bloğunda sayıyı öğrenci kutucuğa yazar (yalnızca rakam; harf, eksi, özel karakter girilmez; en çok 3 hane; boş bırakılırsa 0). "Sayacı artır" 1 ekler. Eski "Sayacı sıfırla" bloğunun yerini "sayaç = 0 olsun" aldı. İki sayaç (kutudaki oyuncak + kapanan kutu) 6. sınıf için ağır bulunduğu için kullanılmadı.
- **Ekipman:** Önceki odaların hepsi. Yeni:
  - **Paket kutusu** (A'nın yerinde açık karton): "Kutuyu kapat" bloğuyla kapağı kapanır, kapanan kutu kenara dizilir, yerine boş kutu gelir.
  - **Sayaç göstergesi:** Sayacın değeri her an görünür (fabrikada büyük bir sayı tabelası ve program panelinde "Sayaç: 2" rozeti). Adım adım modda her artışta sayı zıplar.
  - **Kamyon:** Usta Görevi bitince kapanan kutular kamyona yüklenir, kamyon yola çıkar.
- **Yeni bloklar:** sayaç = ___ olsun · Sayacı artır · Kutuyu kapat. Koşul menüsüne "sayaç = 3 mü?" eklenir (sayı çipten seçilir).
- **Video:** Değişken bir kutu gibidir, içinde bir sayı saklar. Değer verme, artırma, sıfırlama; değişkene göre karar verme (sayı karşılaştırma). Günlük örnek: oyunda skor tutmak.
- **Görev 4-1, Aşama 1 · Saymak:** 5 hazır oyuncak A'ya gidecek; her oyuncakta sayaç 1 artar, bant bitince sayaç 5'i göstermeli. Çözüm: Başla → sayaç = 0 olsun → Bant boşalana kadar { Al, Gönder → A, Sayacı artır }. Adım adım modda sayacın değişimi izlenir.
- **Görev 4-1, Aşama 2 · 3'lü kutular:** 6 oyuncak, 3'lü 2 kutu. Çözüm: Başla → Bant boşalana kadar { Al, Gönder → A, Sayacı artır, eğer sayaç = 3 mü? ise { Kutuyu kapat, sayaç = 0 olsun } }.
- **Usta Görevi 4, Sevkiyat:** 8 oyuncak, 2'si bozuk (bant sabit sırada; 2. oyuncak bozuk, böylece birinci hata her denemede görünür). Bozuklar C'ye, sağlamlar A'daki 3'lü kutulara. Dedenin programı: Başla → sayaç = 0 olsun → Bant boşalana kadar { Al, Sayacı artır, eğer bozuk mu? ise Gönder → C değilse Gönder → A, eğer sayaç = 3 mü? ise Kutuyu kapat }. İki hata: "Sayacı artır" bozuklar için de çalışıyor (kutu 3 dolmadan kapanıyor) ve "sayaç = 0 olsun" yalnızca başta çalışıyor (ikinci kutu hiç kapanmıyor). Düzeltme: artır değilse kısmına (Gönder → A'nın arkasına), "sayaç = 0 olsun" Kutuyu kapat'ın arkasına taşınır. Yeni blok eklenmez. Bitince kamyon kutularla yola çıkar.
- **Test:** 4 soru, 4 şık: değişken nedir; sayaç = 4 iken döngü kaç kez döner; değer döngüden sonra verilirse döngü kaç kez döner (0); sayaç = 2 ve iki döngüyle 6 oyuncaktan kaçı bantta kalır (2).
- **Yansıtma:** Şimdilik yok (hocaya sorulacak). Aday soru: "Günlük hayatta aklında tuttuğun bir sayı düşün (skor, adım sayısı...)."
- **Oda canlanınca (Defne):** Kursun final cümlesi; kamyon kasabaya gider.

### Bonus · 23 Nisan Siparişi (süre dışı)
Bütün odalar bir arada; sıra, koşul, döngü ve değişken. Bitince kamyon kasabaya gider, Defne'nin final cümlesi gelir.

### Giriş
1. **Hikâye sahnesi (2 dk):** Task sahnesi ışıkları sönük. Kapı gıcırdar, ışık süzülür, kamera tozlu fabrikanın üstünden geçer. Defne: "Merhaba! Ben Defne. Bu fabrikayı dedem kurdu ama makinelerin programları silinmiş. Kasabadan siparişler geliyor, bana yardım eder misin?" Tek düğme: "Yardım ederim!" Konuşma tıklayınca ilerler. Yalnızca ilk girişte.
2. **Kazanım kartı (1 dk):** 4 madde, 4 oda; oda tamamlandıkça yanındaki simge yanar.
3. **Arayüz turu (2 dk):** Tek malzeme, iki blok açık (Al, Gönder → A), diğerleri kilitli. Defne bir blok sürükletir, Çalıştır'a bastırır; bant ilk kez hareket eder. Hata yapılamaz, puan yok.

## Değerlendirme
- **Oyun yolu değil sonucu kontrol eder:** Program bitince fabrikanın son hali (her oyuncak doğru kutuda, doğru renkte, bantta ve masada bir şey kalmamış, kutular doğru sayıda kapalı) hedefle karşılaştırılır. Bir problemin birden fazla doğru çözümü olabilir; **blok sayısı ölçüt değil.**
- **Genel puan:** Son bölümün (Bölüm 4) testinde bölüm puanı gelince "Genel puanım" düğmesi çıkar. Her bölümün Usta Görevi ve Test puanı sırayla satır satır yazılır; her satırdan sonra alttaki Toplam birer birer artar ve x / 100 olur. %60 ve üstünde konfeti.
- **Aşamalar:** Puansız, yıldızsız. Bitince yalnızca Defne'nin kutlaması.
- **Usta Görevi yıldızları:** ★ işi tamamla · ★★ en fazla 5 denemede ya da adım adım modla · ★★★ ipucusuz ya da yalnızca 1. kademe ipucuyla. Yıldızlar bilerek bonkör; rubrik puanı ayrı hesaplanır. Yıldızlar hiçbir şeyin kilidi değil; karnede ve Hub'da gösterilir.
- **Puanlama (100):** 4 Usta Görevi 60 (her biri 15), 4 bölüm testi 40 (her biri 10). Yansıtma en fazla **+10 bonus** (bölüm başına 2,5; en az 10 kelime yazan alır).
- **Usta Görevi rubriği (50 üzerinden, 15'e ölçeklenir):**

| Ölçüt | Usta (tam) | Kalfa (yarım) | Çırak (çeyrek) | Puan |
| --- | --- | --- | --- | --- |
| Doğruluk | İşin tamamı doğru | En az %70 doğru | %70'ten az doğru | 20 |
| Yapı kullanımı | Bölümün hedef yapısı (sıra, koşul, döngü, değişken) yerinde kullanılmış | Kullanılmış ama gereksiz tekrar var | Kullanılmamış | 15 |
| Bağımsızlık | İpucusuz | 1. ya da 2. kademe ipucu | 3. kademe ipucu | 10 |
| Hata ayıklama süreci | En fazla 3 denemede ya da adım adım modla | 4-6 denemede | 6'dan fazla deneme | 5 |

- **Puanın gösterilmesi:** Usta Görevi rubrik puanı görev bitince hesaplanır ama öğrenciye bölümün testinden sonra gösterilir. Rubrik her an görülebilir: fabrika, video ve test ekranlarında "Puanlama" düğmesi aynı paneli açar.
- **"Düzenli program" (yapı kullanımı) Bölüm 1'de:** Doğru program, çözümün blok sayısını (`targetBlockCount`) aşmıyorsa Usta, aşıyorsa Kalfa, görev bitmediyse Çırak.
- **Bölüm testi (Bölüm 1 ve 2'de yapıldı):** Her bölümün kendi testi var. Görevlerden sonra aşama çubuğunda "Test" olarak durur; Usta Görevi bitince sağ alttaki "TEST →" düğmesiyle geçilir. Defne'nin "Makine Notlarım" kâğıdı: 4 çoktan seçmeli soru, her birinde 4 şık (a-d), her soru 2,5 puan. Doğru cevaplar şıklara dağıtılır. Tekrar açılabilir; puan ilk çözüşten gelir, sonrakiler alıştırma.
- **Test toplamı:** Ayrı bir final testi yok. 4 bölüm × 4 soru × 2,5 = 40 puan. Soru türleri: kavram, çıktı tahmini, akış şeması okuma, hata bulma.
- **Mühendis Karnesi:** Puanlar, rozetler ve 6 haneli doğrulama kodu. Öğrenci ekran görüntüsünü Classroom'a yükler.
- **İsteğe bağlı (kesin değil):** Yansıtma cevaplarına LLM ile tek cümlelik geri bildirim. LLM puan vermez. API anahtarı oyunda durmaz (araya küçük bir sunucu), kişisel veri gönderilmez, servis çalışmazsa oyun takılmaz.

## Kazanımlar (Bloom fiilleriyle)
Kazanımlar oyuna (oyuncak, fabrika) bağlı değil, genel ifadelerle yazıldı. Her bölümde fiiller tanımlama/açıklamadan uygulamaya, sonra analiz/karşılaştırmaya ilerler. Oyundaki metinler `LevelDataBuilder` ve `Data/Chapters/ChapterN.asset` içinde.

**Genel amaç:** Öğrenci bir problemi adımlara böler. Sıra, koşul, döngü ve değişken kullanarak algoritma tasarlar ve algoritmadaki hataları ayıklar.

- **Bölüm 1 · Algoritma:** Algoritmayı günlük hayattan bir örnekle tanımlar · Bir problemin girdisini, çıktısını ve adımlarını belirler · Adımları doğru sırayla dizerek bir algoritma oluşturur · Bir algoritmayı akış şemasıyla karşılaştırarak hatalarını bulur ve düzeltir.
- **Bölüm 2 · Koşullar:** Koşul kavramını günlük bir örnekle açıklar · Bir duruma göre farklı adımlar seçen "eğer… ise / değilse" yapısını kullanır · VE / VEYA ile birleşik koşul yazar ve aralarındaki farkı ayırt eder · Koşulların sırasının sonucu nasıl etkilediğini analiz eder.
- **Bölüm 3 · Döngüler:** Bir algoritmada tekrar eden adımları fark eder · Belirli sayıda tekrar eden ve bir koşul sağlanana kadar tekrar eden döngüleri kullanır · Döngü ile koşulu bir arada kullanır · Döngülü ve döngüsüz çözümleri uzunluk ve okunabilirlik açısından karşılaştırır.
- **Bölüm 4 · Değişkenler:** Değişkenin bir değeri saklamak için kullanıldığını açıklar · Bir değişkene değer atar · Bir değişkeni döngünün tekrar sayısını belirlemek için kullanır · Bir algoritmada değişkenin değerini adım adım izler ve sonucu tahmin eder.

**Kazanımın geçtiği yer** (Hub'daki Kazanımlar panelinde her kazanımın altında etiket olarak görünür; veri `OutcomesPanel.Places`):

| Kazanım | Bölüm 1 | Bölüm 2 | Bölüm 3 | Bölüm 4 |
| --- | --- | --- | --- | --- |
| 1 | Video · Test 1 | Video · Test 1 | Video · Aşama 1 · Test 1 | Video · Test 1 |
| 2 | Video · Aşama 2 · Test 2 | Video · Aşama 1 | Aşama 1-2 · Test 2, 3, 4 | Aşama 1 |
| 3 | Aşama 1-2 · Test 3 | Aşama 2-3 · Test 2, 3 | Usta Görevi | Aşama 1-2 · Test 2 |
| 4 | Usta Görevi · Test 4 | Usta Görevi · Test 4 | Aşama 1 | Usta Görevi · Test 3, 4 |

## Ders yönergesiyle ilişki
- **Yöntemler (3):** Doğrudan anlatım (videolar) · Simülasyon ve rol oynama (fabrika, baş mühendis rolü) · Problem tabanlı öğrenme (iş kartları, Usta Görevleri).
- **Fırsat eşitliği:** Kurulumsuz WebGL ve masaüstü sürüm, altyazılı videolar ve PDF özet, renk körü desteği (semboller), kaldığı yerden devam, oyun içi SSS.
- **Materyal:** Videolar kendi üretimimiz (oyun ekran kaydı ve anlatım); hazır video en fazla 1 dk olabilir; YouTube linki verilmez. Telifsiz kaynaklar (Kenney CC0, Poly Haven CC0, OFL fontlar).
- **Soru Panosu:** Asenkron soru-cevap (Padlet ya da Classroom); destek aracı, resmi yöntem değil.

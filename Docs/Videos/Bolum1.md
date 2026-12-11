# Bölüm 1 Videosu · Algoritma

**Süre hedefi:** ~5 dk · **Anlatıcı:** Berkay (ElevenLabs sesi) · **Defne:** yalnızca ekranda yazılı balon, seslendirilmez.

**Kazanımlar:** 1 (algoritmayı günlük bir örnekle tanımlar), 2 (girdi, çıktı ve adımları belirler). 3 ve 4'e zemin hazırlar (sıra, akış şeması).

**Nasıl kullanılır**
- ElevenLabs'e `Bolum1_seslendirme.txt` yapıştırılır, **tek bir ses dosyası** (`Bolum1.mp3`) alınır. Cümle zamanları sesten çıkarılır.
- Yalnızca **"Seslendirme"** kutusundaki metin okunur. *Ekran* ve *Ses efekti* notları kurgu içindir.
- Altyazı bu metinden çıkar, tam cümleler hâlinde.
- Yaklaşık hız: dakikada 120-130 kelime (sakin, çocuklara uygun).

---

## B1-01 · Kanca (~0:00–0:30)
**Ekran:** Siyah ekran → kapı gıcırdayarak açılır, ışık süzülür. Kamera tozlu fabrikanın üstünden geçer (oyun kaydı, Task sahnesi ışıklar sönük). Makineler duruyor.
**Ses efekti:** kapı gıcırtısı, uzaktan rüzgâr.

> Merhaba baş mühendis! Burası Çarkçı Oyuncak Fabrikası. Makineler sağlam, bant yerinde, boya hazır. Ama hiçbiri çalışmıyor. Çünkü makinelerin programları silinmiş. Yani makineler ne yapacaklarını bilmiyorlar.

**Ekran:** Defne balonu belirir: *"Dedemin makineleri! Onlara ne yapacaklarını kim söyleyecek?"*

> İşte bu görev senin. Ama önce makinelere nasıl talimat verildiğini öğrenelim.

---

## B1-02 · Algoritma nedir? (~0:30–1:15)
**Ekran:** Mutfak tezgâhı çizimi; ekmek, peynir, tost makinesi. Soru ekrana yazılır.

> Şimdi bir soru. Bir arkadaşın daha önce hiç tost yapmamış. Ona tost yapmayı nasıl anlatırsın?

**Ekran:** Adımlar tek tek liste hâlinde belirir (her biri söylendiğinde):
1. Tost makinesini aç.
2. İki dilim ekmek al.
3. Ekmeğin arasına peynir koy.
4. Ekmeği makineye yerleştir ve kapağı kapat.
5. Pişince çıkar.

> Muhtemelen adım adım anlatırsın. Önce makineyi açarsın, sonra ekmeği alırsın, sonra peyniri koyarsın. Tebrikler, az önce bir algoritma yazdın!

**Ekran:** Büyük yazı: **ALGORİTMA = Bir işi yapmak için sırayla izlenen adımlar.**

> Algoritma, bir işi yapmak için sırayla izlenen adımlardır. Aslında her gün algoritmalar kullanıyorsun. Dişlerini fırçalarken, ayakkabını bağlarken, hatta okula giderken bile adımları belli bir sırayla yaparsın.

**Ekran:** Diş fırçası, ayakkabı bağı ve okul çantası simgeleri tanımın altında sırayla belirir.

> Bilgisayarlar ve makineler de algoritmalarla çalışır. Ama bir farkla: Onlar sadece söyleneni yapar. Bir adımı unutursan, o adımı asla kendileri tamamlamaz.

---

## B1-03 · Girdi ve çıktı (~1:15–2:00)
**Ekran:** Solda ekmek + peynir → ortada tost makinesi → sağda tost. Okların üstünde "GİRDİ" ve "ÇIKTI" etiketleri.

> Her algoritmanın bir başı ve bir sonu vardır. Başta elimizde olanlara girdi diyoruz. Tost için girdiler ekmek ve peynir. Sonunda elde ettiğimiz şeye de çıktı diyoruz. Burada çıktı, sıcacık bir tost.

**Ekran:** Aynı düzen fabrikaya dönüşür (oyun kaydı): ham plastik → masa ve makineler → kutudaki oyuncak.

> Fabrikamızda da aynısı geçerli. Girdi, beyaz bir ham plastik. Çıktı ise kutuya giden bir oyuncak. Aradaki her şey, bizim yazacağımız algoritma.

---

## B1-04 · Büyük işi küçük adımlara bölmek (~2:00–2:45)
**Ekran:** Tek büyük kutu: **"Oyuncak yap"**. Kutu dört küçük kutuya açılır: **Al → Kalıba dök → Boya → Gönder**.

> "Oyuncak yap" demek, bir makine için çok büyük bir talimat. Makine bunu anlamaz. Ona ne yapacağını tek tek ve açıkça söylememiz gerekir. Bu yüzden büyük işi küçük adımlara bölüyoruz.

> Her program Başla bloğuyla başlar. Başla olmadan makine hiç çalışmaz. Sonra bant üzerindeki sıradaki malzemeyi al. Sonra kalıba dök, mesela araba yap. Sonra boya. En son da doğru kutuya gönder. Bantta üç malzeme varsa, bu adımları her biri için yeniden yazarsın.

**Ekran:** Önce Başla bloğu yerine oturur. Oyun kaydı: aynı dört blok programa dizilir, Çalıştır'a basılır, bant hareket eder, araba kutuya düşer.
**Ses efekti:** bant uğultusu, pres sesi, kutuya düşme.

> Gördün mü? Her adım küçük ve net. Her blok yalnızca tek bir iş yapıyor. Bu yüzden makine hiçbir adımda şaşırmıyor ve artık ne yapacağını biliyor.

---

## B1-05 · Sıra önemli (~2:45–3:30)
**Ekran:** Tost listesine dönülür. "Peynir koy" adımı en sona kayar; çizimde kapalı tost makinesinin üstünde duran şaşkın bir peynir dilimi.
**Ses efekti:** komik "boing".

> Peki adımların sırası değişirse ne olur? Tostu pişirip çıkardıktan sonra peyniri koymaya çalıştığını düşün. Peynir eriyecek mi? Hayır! Adımlar aynı, ama sıra yanlış olunca sonuç da yanlış olur.

**Ekran:** Oyun kaydı: "Boya", "Kalıba dök"ün önüne alınmış program çalıştırılır. Masa boşken boya makinesi iner, Defne balonu: *"Hmm, boyanacak bir şey yok ki!"*

> Fabrikada da öyle. Henüz kalıba dökülmemiş bir şeyi boyayamazsın. Ya da oyuncağı kalıba dökmeden kutuya gönderdiğini düşün. Kutuya oyuncak yerine şekilsiz bir ham plastik gider.

**Ekran:** İkinci yanlış program: Gönder, Kalıba dök'ün önünde; A kutusuna ham plastik düşer.

> Bu yüzden algoritma yazarken kendimize hep şunu soracağız: Bu adım, doğru yerde mi?

---

## B1-06 · Akış şeması (~3:30–4:30)
**Ekran:** Boş beyaz alan. Şekiller söylendikçe tek tek belirir ve tost akış şeması kurulur. Her şeklin yanında küçük etiket.

> Algoritmaları yazının yanında şekillerle de gösterebiliriz. Buna akış şeması diyoruz. Her şeklin bir anlamı var.

**Ekran:** Oval belirir: **Başla**. Altta tekrar oval: **Bitir**.

> Oval şekil başlangıcı ve bitişi gösterir. Her akış şeması "Başla" ile başlar, "Bitir" ile biter. Ama programında Bitir bloğu yok. Program son blokta kendiliğinden biter.

**Ekran:** Paralelkenar: **Ekmek ve peynir al**.

> Paralelkenar girdi ya da çıktıyı gösterir. Ekmek ve peyniri almak bir girdi.

**Ekran:** Dikdörtgenler: **Peyniri koy**, **Makineye yerleştir**, **Pişir**.

> Dikdörtgen bir işlemi, yani yapılacak bir işi gösterir.

**Ekran:** Oklar yukarıdan aşağı çizilir.

> Oklar da hangi adımdan sonra hangisinin geleceğini gösterir.

**Ekran:** Şema yukarıdan aşağı okunur; söylenen şekil sırayla parlar.

> Şimdi şemayı yukarıdan aşağıya, okları takip ederek okuyalım. Başla. Ekmek ve peyniri al. Peyniri koy. Makineye yerleştir. Pişir. Bitir. İşte tost algoritmamız!

**Ekran:** Sağ köşede soluk bir eşkenar dörtgen ve "Bölüm 2" etiketi.

> Bir şekil daha var: Bu eşkenar dörtgen. O, karar vermek için. Onu bir sonraki odada, Kalite Odası'nda kullanacağız.

**Ekran:** Oyun kaydı: görev ekranındaki akış şeması paneli açılır, aynı şekiller fabrika adımlarıyla görünür.

> Fabrikada bazen sana bir akış şeması verilecek. Bloklarını ona bakarak dizeceksin.

---

## B1-07 · Özet (~4:30–4:50)
**Ekran:** Dört kart yan yana belirir: **Algoritma · Girdi/Çıktı · Küçük adımlar · Sıra**.

> Hadi toparlayalım. Algoritma, bir işi yapmak için sırayla izlenen adımlardır. Her algoritmanın bir girdisi ve bir çıktısı vardır. Büyük bir işi küçük adımlara böleriz. Ve adımların sırası çok önemlidir. Bu dört fikir, fabrikanın bütün odalarında işine yarayacak.

---

## B1-08 · Göreve geçiş (~4:50–5:00)
**Ekran:** Kalıp ve Boya Odası'nın ışıkları yanmayı bekliyor. Defne balonu: *"Hazırsan ilk programı birlikte yazalım!"*
**Ses efekti:** yumuşak başarı / başlangıç sesi.

> Bu odada seni iki aşama ve bir Usta Görevi bekliyor. Usta Görevinde, Defne'nin dedesinden kalan bozuk bir programı akış şemasına bakarak düzelteceksin. Usta Görevinde yeni blok ekleyemez, blok silemezsin. Yalnızca blokların yerini ve ayarını değiştirirsin. Takılırsan Adım adım düğmesine bas. Program blok blok çalışır, hatanın nerede olduğunu görürsün.

> Kalıp ve Boya Odası seni bekliyor, baş mühendis. Hadi ilk algoritmanı yazalım!

---

## Kurgu notları
- **Animasyonlar (kodla üretilecek):** B1-02 adım listesi, B1-03 girdi→çıktı, B1-04 kutunun açılması, B1-05 sıra kayması, B1-06 akış şeması. Şekil renkleri ve biçimleri oyundaki akış şeması paneliyle **aynı** olmalı (bkz. `UI.md`).
- **Oyun kayıtları gereken yerler:** B1-01 (sönük fabrika), B1-03 (ham plastik → kutu), B1-04 (doğru program), B1-05 (yanlış sıra + Defne balonu), B1-06 (akış şeması paneli), B1-08 (oda).
- **Renk kuralı:** Oyunda kırmızı/yeşil/mavi veri renkleri; animasyonlarda bu üç rengi baskın kullanma (`GameDesign.md` › Oyuncaklar).
- **Ses efektleri:** earshot ile üretilecek (kapı, bant, pres, boing, başarı).
- **Kelime sayısı:** ~560 seslendirme kelimesi → ~4,5 dk konuşma. Sahne aralarındaki kısa sessiz anlarla toplam ~5 dk.

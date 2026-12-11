# Bölüm 4 Videosu · Değişkenler

**Süre hedefi:** ~5 dk · **Anlatıcı:** Berkay (ElevenLabs sesi) · **Defne:** yalnızca ekranda yazılı balon, seslendirilmez.

**Kazanımlar:** 1 (değişken bir değeri saklar), 2 (değişkene değer atar), 3 (değişkeni döngünün tekrar sayısı için kullanır), 4 (değişkenin değerini adım adım izler, sonucu tahmin eder).

**Nasıl kullanılır**
- ElevenLabs'e `Bolum4_seslendirme.txt` yapıştırılır, tek bir ses dosyası (`Bolum4.mp3`) alınır.
- Yalnızca `> ` ile başlayan satırlar okunur. *Ekran* notları kurgu içindir.
- Ekranda blok yazımı oyundaki gibi: `sayaç = 4`, `sayaç kere tekrarla`. Seslendirmede "sayaç eşittir dört" okunur.

---

## B4-01 · Kanca (~0:00–0:30)
**Ekran:** Seri Üretim Odası'nın ışıkları yanık; kamera Paket ve Sevkiyat Odası'na geçer. Kapıda kamyon. A'nın yerinde açık bir karton. Makine kutuya oyuncak atar, sayamaz: kutu taşar ya da eksik kalır, üstünde "?".

> Hoş geldin baş mühendis! Seri Üretim Odası artık çalışıyor. Şimdi son odadayız: Paket ve Sevkiyat Odası. Kapıda bir kamyon bekliyor. Oyuncaklar kutulara konup kasabaya gidecek. Ama dedenin paketleme makinesinin bir sorunu var: Kutuya kaç oyuncak koyacağını aklında tutamıyor. Defne'ye göre çözüm basit: Makinenin aklında bir sayı tutması lazım.

**Ekran:** Defne balonu: *"Makinenin aklında bir sayı tutması lazım!"*

---

## B4-02 · Günlük örnek: skor (~0:30–1:05)
**Ekran:** Basit bir oyun ekranı; köşede "Skor: 0". Karakter altın topladıkça sayı 1, 2, 3 olur. Sonra sayı, üstünde "skor" etiketi olan bir kutuya dönüşür. Tanım kartı: **DEĞİŞKEN** · İçinde bir değer saklayan kutu.

> Oyun oynarken skorun nerede durur? Ekranın köşesinde, bir sayı olarak. Oyun başlarken sıfırdır. Bir altın toplarsın, bir olur. Bir altın daha, iki olur. Sayı değişir ama hep aynı yerde saklanır.

> Programda da böyle bir yer var. Adı değişken. Değişkeni, üstünde etiket olan bir kutu gibi düşün. Kutunun içinde bir sayı saklanır. İstersen o sayıyı değiştirirsin.

---

## B4-03 · Sayaç ve değer verme (~1:05–1:45)
**Ekran:** Üstünde "sayaç" yazan kutu; paket kutusunun üstünde "Sayaç: 0" tabelası. `sayaç = ( )` bloğu; ovale 4 yazılır, kutuya 4 girer. Sonra 7 yazılır: 4 dışarı uçar, 7 girer. Kutuda hep tek sayı.

> Bizim fabrikamızda tek bir değişken var. Adı: sayaç. Paket kutusunun üstündeki tabelada sayacın değeri her an görünür.

> Sayaca bir sayı vermek için "sayaç eşittir" bloğunu kullanırız. Bloğun içindeki ovale sayıyı sen yazarsın. "Sayaç eşittir dört" dersen, kutunun içine dört konur. Sonra "sayaç eşittir yedi" dersen, dört çıkar, yedi girer. Kutuda aynı anda tek bir sayı durur.

---

## B4-04 · Değişken + döngü (~1:45–2:35)
**Ekran:** Bölüm 3'ten "6 kez tekrarla". Sayının yerine oval "sayaç" bloğu sürüklenir: blok "sayaç kere tekrarla" olur. Tabela 4 → döngü 4 kez döner, sonra 5 → 5 kez. Ardından iki döngülü program: iki döngü de sayaca bağlı oklarla. Tabela 3'ten 4'e değişir, iki döngünün tur sayısı birlikte değişir.

> Peki sayaç ne işe yarar? Seri Üretim Odası'nda tekrarla bloğunun sayısını kendimiz seçiyorduk. Şimdi döngüye "sayaç kere tekrarla" diyebiliriz. Döngü kaç kez döneceğini sayaca sorar. Sayaç dörtse dört kez, beşse beş kez döner.

> Bunun güzel yanı şu: Sayıyı bir kez yazarsın, birçok yerde kullanırsın. Diyelim ki iki döngün var ve ikisi de üç kez dönecek. Yarın sipariş dörde çıkarsa, iki döngüyü tek tek değiştirmezsin. Yalnızca sayacı değiştirirsin, iki döngü de ona uyar.

---

## B4-05 · Önce değer ver, sonra kullan (~2:35–3:15)
**Ekran:** Program: Başla → sayaç kere tekrarla { Al, Gönder → A } → sayaç = 4. Yukarıdan aşağı ilerleyen ok. Döngüye gelince tabela 0; döngü hiç dönmez, kutu boş. Sonra 4 gelir ama ok programın sonunda. Ardından `sayaç = 4` yukarı taşınır; döngü 4 kez döner. Kart: **Önce değer ver, sonra kullan.**

> Dikkat etmen gereken bir şey var: Sayaca değeri ne zaman verdiğin. Program yukarıdan aşağıya çalışır ve sayaç başta sıfırdır. "Sayaç eşittir dört" bloğu döngünün altında kalırsa, döngü çalışırken sayaç hâlâ sıfırdır. Döngü sıfır kez döner, yani hiç çalışmaz! Dört değeri ancak döngü bittikten sonra gelir.

> Bu yüzden kural basit: Önce değer ver, sonra kullan.

---

## B4-06 · Adım adım izle, tahmin et (~3:15–3:50)
**Ekran:** Bantta 7 oyuncak. Program: sayaç = 4 → sayaç kere tekrarla { Al, Gönder → A }. Soru işareti: "Kaç oyuncak A'ya gider?" Tabela 4; turlar 1, 2, 3, 4 sayılır; 4 oyuncak A'ya, 3'ü bantta. Akış şemasında `sayaç = 4` dikdörtgende, altından döngü.

> Bir programın ne yapacağını, çalıştırmadan da tahmin edebilirsin. Sayacın değerini adım adım takip etmen yeter. Bantta yedi oyuncak var. Program şöyle: Sayaç eşittir dört, sonra sayaç kere tekrarla: al, A'ya gönder. Sayaç dört olduğu için döngü dört kez döner. Dört oyuncak A'ya gider, üç oyuncak bantta kalır.

> Akış şemasında değer vermeyi dikdörtgenin içine yazarız: "sayaç eşittir dört". Döngü bu adımın altından başlar.

---

## B4-07 · Özet (~3:50–4:10)
**Ekran:** 4 kart: Değişken = kutu · `sayaç = 4` · sayaç kere tekrarla · Önce değer, sonra kullan.

> Hadi toparlayalım. Değişken, içinde bir değer saklayan kutudur. Bizimkinin adı sayaç. "Sayaç eşittir" bloğuyla ona değer verirsin. Döngü, sayacın değeri kadar döner. Ve değer, kullanılmadan önce verilmelidir.

---

## B4-08 · Göreve geçiş (~4:10–5:00)
**Ekran:** Aşama çipleri (Aşama 1 · Aşama 2 · Usta Görevi). Aşama 1: `sayaç = ( )` bloğuna 4 yazılır, Tekrarla konur, oval "sayaç" bloğu döngüdeki boşluğa sürüklenir; kutu 4 oyuncakla kendiliğinden kapanır. Aşama 2: 6 oyuncak → 3 A'daki kutuya, 3 B'ye; iki döngü tek sayaç. Usta: kural kartı (ilk 5 → A'daki kutu, kalanlar → B), "2 hata!", ✕ blok ekleme/silme ✓ yer ve ayar değiştirme, Adım adım düğmesi ve tabela. Son: kutular kamyona yüklenir, oda ışıkları yanar, Başla düğmesi.

> Bu odada seni iki aşama ve bir Usta Görevi bekliyor. Birinci aşamada kutuya dört oyuncak koyacaksın. "Sayaç eşittir" bloğunu programa koy ve ovale dört yaz. Sonra tekrarla bloğunu koy. Döngüdeki boş ovale, oval "sayaç" bloğunu sürükle. Döngü artık "sayaç kere tekrarla" olur. İş bitince kutu kendiliğinden kapanır.

> İkinci aşamada altı oyuncak gelecek: üçü A'daki kutuya, üçü B'ye. Sayıyı bir kez yaz, iki döngüde de sayacı kullan.

> Usta Görevinde dedenin sevkiyat programını düzelteceksin. Kural şu: İlk beş oyuncak A'daki kutuya, kalanlar B'ye gider. Programda iki hata var. Yine yeni blok ekleyemez, blok silemezsin. Yalnızca blokların yerini ve ayarını değiştirirsin. Takılırsan Adım adım düğmesine bas ve döngü başlarken tabelada sayacın kaç olduğuna bak.

> Kutular dolunca kamyon kasabaya yola çıkacak. Paket ve Sevkiyat Odası seni bekliyor, baş mühendis. Hadi makineye bir sayıyı aklında tutmayı öğretelim!

---

## Kurgu notları
- **Oyunla uyum:** Aşama 1 = 6 oyuncaklı bant, `sayaç = 4`, sayaç kere tekrarla { Al, Gönder → A }; kutu 4 oyuncakla kapanır, 2 oyuncak bantta kalır. Aşama 2 = 6 oyuncak, `sayaç = 3`, iki döngü (A'daki kutuya 3, B'ye 3). Usta (Sevkiyat) = 8 oyuncak; hatalar: `sayaç = 5` döngüden sonra (döngü 0 kez döner) ve ikinci döngü A'ya gönderiyor (B olmalı).
- Bu bölümde koşul ve tarayıcı yok; oyuncaklar bantta hazır gelir.
- **Blok adları oyundaki gibi:** `sayaç = ( )`, oval `sayaç`, `( ) kere tekrarla` → `sayaç kere tekrarla`.
- **Oyun kayıtları gereken yerler:** B4-03 (tabela), B4-05 (sıfır kez dönen döngü), B4-08 (oval sayacı sürükleme, kamyon).

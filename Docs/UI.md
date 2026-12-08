# Arayüz ve Akış

## Uygulamanın akışı
```
Açılış → (ilk giriş: hikâye + kazanım kartı + arayüz turu) → Hub
  → Bölüm: Kazanım kartı → Video → Görev aşamaları → Usta Görevi → Bölüm testi → Hub (oda canlanır)
  → (4 bölüm)
  → Mühendis Karnesi → Bonus görev açılır
```
- İlk açılışta giriş oynar; sonraki açılışlarda doğrudan Hub açılır (son kalınan oda vurgulu, 2 saniyede kaldığı yere dönebilmeli).
- Öğrenci istediği an Hub'a dönebilir; ilerleme her adımın sonunda kaydedilir.
- Her ekranda tek bir ana eylem: Başla, Göreve geç, Çalıştır, Gönder.

## Hub (ana ekran)
Çimenli bir kaidenin üstünde, ağaçların arasında çatısız izometrik fabrika maketi; dört oda dört bölüm. Odaların içinde o odanın makinelerinin az detaylı minyatürleri görünür.

| Bölge | İçerik |
| --- | --- |
| Üst bant | Oyun adı, ilerleme (ör. 1 / 4 bölüm), yıldız sayısı, ayarlar |
| Orta sol | Fabrika maketi |
| Orta sağ | Seçili bölümün paneli: kazanım kartı, video, görev, Usta Görevi, yansıtma; her adımın durumu (tamamlandı / devam ediyor / sırada) ve tek "Devam et" düğmesi |
| Alt sol | Defne'nin portresi ve konuşma balonu ("Boya Odası çalışıyor! Sıradaki: Kalite Odası.") |
| Alt sağ | Kısayollar: Kazanımlar, Karne (Mühendis Karnesi: oda başına yıldız, Usta Görevi ve test puanı, toplam /100, rozetler, doğrulama kodu). Videolar ayrı düğme değil; bölümün içinde. |

- **Oda durumları:** Tamamlanan oda ışıklı ve sıcak; sıradaki oda vurgulu ve "buradasın" işaretli; kilitli odalar loş ve gri ama içleri hafifçe görünür.
- **Oda canlanma anı:** Bölüm bitince Hub'a dönülür, kamera odadan uzaklaşır, oda yaylanır, pencere ve lambalar sırayla yanar, Defne sevinir, konfeti; sonra sıradaki oda seçilir. (İleride: makineler çalışır, müziğe bir enstrüman eklenir.) Bölümün asıl ödülü bu.
- **Etiketler:** Her odanın adı binanın o odaya ait dış köşesinde küçük bir çipte (numara + ad); üst ve alt etiket aynı dikey, sol ve sağ etiket aynı yatay hizada. Seçili odanın duvarlarının üst kenarı mavi parlar (outline), etiketinin kenarı da mavi olur; odaya tıklayınca yalnızca o oda kısa bir an yaylanır; kilitli odanın ortasında kilit, sıradaki odanın üstünde zıplayan "Buradasın" işareti (altında odayı gösteren aşağı bakan ok). Odaya ya da çipine tıklamak paneli o odaya çevirir.

### Hub ↔ Görev geçişi
- **Göreve giriş:** Yeşil düğme → paneller söner → kamera seçili odaya yakınlaşır → iris odanın üstünde kapanır → levhada bölüm ve oda adı → Task açılır, iris açılır, bölüm girişi oynar.
- **Hub'a dönüş:** Görev ekranının sol üstündeki "Fabrika" düğmesi ya da bölüm / test sonundaki "Fabrikaya dön →". İris kapanır, levha "Fabrikaya dönüyoruz", Hub o odaya yakından açılır ve uzaklaşır. Kaldığı yer kaydedilir.

## Bölüm içi ekranlar
Her ekranın üstünde ince bir ilerleme çubuğu: **Kazanım · Video · Görev · Usta · Test.**

1. **Kazanım kartı:** Oda adı, konu, "Bu bölümde neler öğreneceksin" ve 3-4 madde. Arka planda oda loş ve bulanık. Düğme: Başla.
2. **Video:** Tam ekran oynatıcı, altyazı varsayılan açık, PDF özet düğmesi. Bitince "Göreve geç".
3. **Görev aşamaları (Bölüm 1'de 2, Bölüm 2'de 3):** Görev ekranı (aşağıda).
4. **Usta Görevi:** Görev ekranının aynısı, farklarla (aşağıda).
5. **Yansıtma:** Defne'nin portresi, soru, 3-4 satırlık metin kutusu. Düğmeler: Gönder ve Atla (bonus olduğu için atlanabilir). Gönderince: "Güzel düşünmüşsün! +2,5 bonus."

## Görev ekranı
| Bölge | İçerik |
| --- | --- |
| Üst bant | **"Bugünün işi"** kartı (Defne'nin elinden çıkan bir not, ör. "3 ham plastikten araba dök, A kutusuna gönder"). Sağda aşama göstergesi: **● Aşama 1 → ○ Aşama 2 → ◇ Usta**. |
| Sol panel | Üstte bloklar listesi (yalnızca o aşamada açık olanlar, kategori renkleriyle). Altta program alanı; en üstte sabit, şapka biçimli **Başla** bloğu. |
| Orta-sağ | 3D fabrika sahnesi |
| Alt bant | Büyük sarı **Çalıştır**, **Adım adım**, hız (1x / 2x / 4x), **Sıfırla**; sağda **İpucu** |
| Sağ alt köşe | Defne'nin portresi ve konuşma balonu |

- İş kartının başlığı odaya göre değişebilir; varsayılan "Bugünün işi". Gerçek siparişler (çocuk adı ve sınıfıyla) Paket ve Sevkiyat Odası ile bonus görevde gelir.
- **Blok sayısı gösterilmez ve ölçüt değildir** (farklı ama doğru çözümler olabilir).
- **Çalışırken:** Çalışan blok parlar, sahnede ilgili makine hareket eder, program alanı kilitlenir.
- **Hata olunca:** Bant durur, hatalı blok kırmızı çerçeve alır, ilgili makinede kırmızı lamba yanar, Defne düşünceli ifadeyle soru sorar. Ceza ekranı yok; kısa, komik bir arıza.
- **Başla eksikse:** Program alanı kısa sallanır, Defne uyarır: "Makine nereden başlayacağını bilmiyor! Programın en üstüne Başla bloğunu koy."
- **Sonuç kontrolü:** Program bitince fabrikanın son hali hedefle karşılaştırılır. Doğruysa iş kartına "Tamamlandı ✓" damgası; değilse Defne neyin tutmadığını söyler ("Bir ördek hâlâ bantta bekliyor!").
- **Aşama geçişi:** Tam ekran sonuç yok; küçük kutlama, Defne sevinir, "Aşama 1 tamam! Şimdi boya makinesi açılıyor." Yeni açılan blok listede parlayarak belirir.
- **Defne'nin notu:** Aşama bitince (damga ve Defne'nin sevinci göründükten ~1 sn sonra) ekranın ortasında küçük bir kart açılır: **Ne yaptık?** (o aşamada yapılan somut iş) ve **Ne öğrendik?** (genel fikir, vurgulu). "Devam" ile kapanır. Usta Görevi'nde yıldız kartından sonra gelir. Metinler `LevelData.learnedDid / learnedWhat`, ilk sürümleri `Editor/LearnedTexts.cs`.
- **Bölüm sonu özeti:** Test bitip kâğıt kapanınca ortada "Bu bölümde neler öğrendik?" kartı açılır: kazanım sırasıyla 4 satır, her satır "ne yaptık → ne öğrendik"; satırlar tek tek belirir, numaraları yeşil yanar. "Tamam" ile kapanınca Defne bölüm sonu sözünü söyler. Metinler `ChapterData.learned`.
- **İpucu:** 3 kademe: (1) bir soru, (2) ilgili bloğu işaretleme, (3) çözümün ilk adımı. Menüde ayrıca "Videoyu tekrar izle".
- Blok ekleme önce tıklayarak, sonra sürükle-bırak.

### Usta Görevi farkları
- Üst bantta "Usta Görevi" rozeti ve farklı renkli kart.
- Yıldız ölçütleri baştan yazılır: tamamla · en fazla 5 denemede ya da adım adım · ipucusuz ya da yalnızca ilk ipucuyla.
- Defne daha sessiz; kendiliğinden ipucu vermez, yalnızca sorulursa yardım eder.
- Bölüm 1'de açılıp kapanan bir **akış şeması paneli**.
- Bitince sonuç ekranı: yıldızlar tek tek düşer, deneme sayısı görünür.

## Adım adım modu
- "Adım adım"a basınca program başlar ama ilk blokta durur; sıradaki blok çerçeveyle işaretlenir. Düğmenin adı "Sonraki adım" olur; her basışta bir blok çalışır ve durur.
- İstenince "Çalıştır" ile kalan kısım normal hızda biter; "Sıfırla" ile baştan alınır. Hata olursa o blokta durur.
- Bölüm 2: koşul bloğunun yanında kısa "evet / hayır" etiketi. Bölüm 3: "Tekrar 3 / 10". Bölüm 4: A'daki paket kutusunun üstünde "Sayaç: N" tabelası; her değişimde zıplar. Palette "sayaç = ◯" (gri, içinde boş oval) ve turuncu oval "sayaç" bloğu var; döngü "◯ kere tekrarla" olarak gelir, oval sayaç boşluğa sürüklenince boşluk vurgulanır.
- Yeni "eğer" bloğunun sorusu boş gelir: yeşil koşul yuvasında açık renkli "soru seç ▼" çipi. Öğrenci soruyu menüden seçer; seçmeden çalıştırırsa Defne "▼ işaretine tıklayıp bir soru seç" der.
- İlk açılışta Defne tanıtır: "Bu düğmeyle makineleri tek tek çalıştırabiliriz. Her basışta bir adım ilerleriz."

## Defne'nin tepki şiddeti
| An | Şiddet | Örnek |
| --- | --- | --- |
| Program yazılırken | Çok sakin | Hafif gülümseme, neredeyse hareketsiz |
| Görev anlatımı | Sakin | Konuşur, hafifçe gösterir |
| Hata | Sakin, destekleyici | Düşünceli: "Hmm, bakalım..." |
| Aşama başarısı | Orta | Geniş gülümseme, el çırpma |
| Usta Görevi başarısı | Büyük | Kollar havada, zıplıyor |
| Oda canlanınca, final | En büyük | Kahkaha, zıplama, konfeti |

Büyük tepkiler nadir olduğu için değerli; her küçük başarıda zıplamaz. Kodda ifade bir değişkenle yönetilir (ör. `DefneMood.Happy`); görseller sonradan değiştirilir.

## Ses ve hareket
- Blok yapışınca "klak", doğru kutuya düşen oyuncakta "pop", başarıda "ding", hatada komik "boing". Art arda doğru gönderimlerde ses perdesi biraz yükselir.
- Yaylı, hafif abartılı hareketler (squash and stretch), ama hiçbir animasyon öğrenciyi 1 saniyeden fazla bekletmez.
- Arka planda sakin lo-fi müzik; her oda canlandıkça bir enstrüman eklenir.


## Genel puan ekranı
Son bölümün (Bölüm 4) testi bitip bölüm puanı sayıldıktan sonra kâğıttaki düğme **"Genel puanım"** olur. Kâğıtta "GENEL PUANIN" başlığı altında satırlar sırayla belirir: Bölüm 1 · Usta Görevi (x / 15), Bölüm 1 · Test (x / 10), … Bölüm 4 · Test. Her satır gelince puanı "pat" eder ve en alttaki **Toplam** o satırın puanı kadar birer birer artar; sonunda x / 100 yazar. Toplam 60 ve üstündeyse iki yandan konfeti patlar, Defne sevinir. "Tamam" ile kâğıt kapanır.

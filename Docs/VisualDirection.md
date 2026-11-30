# Görsel Yön

Referans: `Docs/References/cozy-workshop.png` (ChatGPT ile üretilmiş vibe referansı; ölçü ve yerleşim için değil, his için).

## Vibe
**Cozy minyatür maket:** Masanın üstünde duran, sevgiyle kurulmuş küçük bir oyuncak atölyesi. Pencereden içeri akşamüstü güneşi giriyor, ortam sıcak ve sakin. Makineler minyatür ve sevimli, oyuncaklar sahnenin en canlı renkleri.

Anahtar kelimeler: sıcak, minyatür, dokunulası, sakin, canlı oyuncaklar.

## Öncelik: az emekle çok fark
Dekor yok denecek kadar az. Vibe'ı ışık, renk ve "maket" hissi taşır. Sıra:

| # | İş | Etki | Ne zaman |
| --- | --- | --- | --- |
| 1 | Sıcak ışık | En büyük | Şimdi |
| 2 | Post-processing | Büyük | Şimdi |
| 3 | Oda kabuğu ve pencere | Büyük | Şimdi |
| 4 | Renk paleti ve iki doku | Orta | Şimdi |
| 5 | Yuvarlak köşeli modeller | Orta | Cila (oyun çalıştıktan sonra) |

### 1. Işık
- **Güneş:** Tek Directional Light, alçak açı, altın-turuncu (yaklaşık 3200 K), yumuşak gölge. Pencereden içeri giriyormuş gibi konumlanır; yerde ışık şeritleri oluşur.
- **Ortam ışığı:** Düz, sıcak, düşük yoğunluklu bir renk; gölgelerin içi soğuk gri değil, ılık kahverengimsi.
- **Arka plan:** Gökyüzü yok; düz, sıcak bir bej.
- **Lambalar:** 1-2 sıcak sarı Point Light, **gölgesiz**. Lamba gövdesi parlayan (emissive) materyal.

### 2. Post-processing (tek global Volume)
- **Color Adjustments:** Hafif sıcak ton, biraz doygunluk.
- **Bloom:** Düşük yoğunluk, High Quality Filtering kapalı.
- **Vignette:** Kenarlarda hafif kararma.
- **Depth of Field:** **Gaussian** (Bokeh değil); hafif kenar bulanıklığı, minyatür maket hissi.

### 3. Oda kabuğu
- İki duvar ve kalınlığı görünen ahşap zemin plakası (kesilmiş maket görünümü).
- Bir pencere boşluğu; güneş buradan girer.
- Bunlar dekor değil, sahnenin çerçevesi. Basit kutularla yapılır.

### 4. Palet ve dokular
| Ne | Renk / doku |
| --- | --- |
| Zemin | Bal rengi ahşap tahta (ücretsiz doku: Poly Haven veya ambientCG, CC0; en fazla 1024 px) |
| Duvar | Düz, sıcak krem |
| Makineler | Adaçayı yeşili ve lacivert boya, hafif yıpranmış |
| Kutular | Açık ahşap |
| Ham plastik | Beyazımsı |
| Oyuncaklar | Sahnenin en doygun renkleri: kırmızı, yeşil, mavi (semboller: üçgen, daire, kare) |
| Vurgular | Güvenlik sarısı (düğmeler, çalışan blok) |

Kural: Arka plan sakin ve sıcak, oyuncaklar canlı. Kırmızı / yeşil / mavi oyunda veri olduğu için sahnede başka yerde baskın kullanılmaz.

### 5. Modeller (cila aşaması)
- Tek kural: **her şeyin köşesi yuvarlatılmış.** Detay şart değil; sade ama yuvarlak bir makine de aynı hissi verir.
- Kaynaklar: Blender'da kendimiz (oyuncaklar ve ham plastik basit), yapay zekâ ile 3D (Meshy, Tripo; temizlik gerekebilir), Asset Store'da lisansı uygun stilize paketler. Kenney tek başına bu tarza yetmez.
- Hareket eden parçalar (piston gövdesi ve itme plakası, kalıp ağzı, boya başlığı) **ayrı parçalar** olmalı.

### Dekor
En fazla bir iki küçük şey, isteğe bağlı: pencere önünde bir saksı, duvarda bir çerçeve. Dekor odanın kenarında kalır; ortadaki oyun alanı (bant, masa, makineler, kutular) her zaman temiz ve net okunur.

## WebGL kısıtları
Kurs tarayıcıda çalışacak; zayıf dizüstü ve tabletlerde de akıcı olmalı. Hedef: ortalama dizüstünde 60 FPS, zayıf cihazlarda en az 30 FPS.

| Konu | Karar |
| --- | --- |
| Gölge veren ışık | Yalnızca 1 (güneş). Shadow distance 15-20, tek cascade, çözünürlük 1024-2048, yumuşak gölge. |
| Point Light | Gölgesiz. |
| Bloom | Açık, düşük yoğunluk, High Quality Filtering kapalı. |
| Depth of Field | Gaussian; Bokeh yok. Mobile seviyede kapalı. |
| MSAA | PC seviyesinde 4x, Mobile seviyesinde 2x. |
| HDR | Açık (Bloom için). |
| Dokular | En fazla 1024 px, sıkıştırılmış. |
| Işık hesaplama | Şimdilik gerçek zamanlı. Performans sorun olursa sabit objeler için bake. |

**Kalite seviyeleri:** Projede `PC_RPAsset` (varsayılan) ve `Mobile_RPAsset` var. Mobile: DoF ve Bloom kapalı, düşük gölge kalitesi, MSAA 2x, render scale 0.8. Menüde ileride bir "Düşük grafik" seçeneği olabilir.

# Teknik Tasarım

## Ortam
- Unity 6.3 LTS (6000.3.8f1), Universal 3D şablonu (URP), hedef WebGL.
- Yeni Input System (`UnityEngine.InputSystem`).
- Kamera: sabit izometrik, ortografik; Rotation (30, 45, 0), odak (-1.4, 0, 0), uzaklık 11, Size 4.6 (`CozyLookBuilder` ayarlar).
- GitHub: `haci-parker/Introduction-to-Algorithmic-Thinking` (public), dal `main`.

## Sahneler
| Sahne | İçerik |
| --- | --- |
| `Assets/_Project/Scenes/Hub.unity` | Ana sahne: çimenli kaide üstünde çatısız fabrika maketi (4 oda, ağaçlar, taş yol), sağda bölüm paneli, solda Defne. Build Settings'te ilk sırada. Kurs ekranları (kazanım kartı, video, yansıtma, karne) sonra panel olarak eklenecek. |
| `Assets/_Project/Scenes/Task.unity` | Fabrika. Bütün görevler ve giriş hikâyesi burada. Build Settings'te ikinci. Hub yoksa eski davranışla (bölümden bölüme) çalışır. |

Her görev için ayrı sahne yok: Task sahnesi açılınca görev verisi (`LevelData`) yüklenir ve sahne ona göre kurulur.

## Klasörler
```
Assets/
├── _Project/
│   ├── Scenes/
│   ├── Scripts/
│   │   ├── Core/          SaveSystem (+ ProgressData, StarRules), ileride GameFlow
│   │   ├── Factory/       Toy, Factory
│   │   ├── Blocks/        Block, BlockType, Condition, BlockProgram
│   │   ├── Interpreter/   Interpreter, ResultChecker, ProgramTestRunner (sahnede değil)
│   │   ├── Levels/        LevelData, ChapterData
│   │   ├── UI/            TaskScreenUI (görev ekranı + blok editörü), StarElement, SceneTransition
│   │   ├── Course/        OutcomeCard, VideoScreen, QuizScreen, ReflectionScreen
│   │   └── Editor/        TaskSceneBuilder, CozyLookBuilder, LevelDataBuilder, BatchRunner
│   ├── Data/              Levels/ (1-1-A1, 1-1-A2, 1-U), Chapters/ (Chapter1)
│   ├── Prefabs/           Toys/, Factory/, UI/
│   ├── Art/               Models/, Materials/, Sprites/, UI/ (TaskScreen.uxml/.uss, PanelSettings, tema)
│   ├── Audio/             SFX/, Music/
│   └── Fonts/
├── StreamingAssets/Videos/   (WebGL'de VideoPlayer URL ile oynatır)
└── ThirdParty/Kenney/
Docs/                          (Unity dışı dokümanlar, Assets dışında)
```

## Mevcut scriptler
- **`Toy`:** `ToyType` (None = ham plastik, Car, Duck, Ball), `ToyColor` (White, Red, Green, Blue), `ToyCondition` (Good, Stained, Broken). `Mold()`, `Paint()`. Her tür için ayrı görsel çocuk obje; yalnızca geçerli olan açık.
- **`Factory`:** Bant kuyruğu, masadaki oyuncak (`OnTable`), A/B/C kutuları. Komutlar coroutine: `Take()`, `Mold(type)`, `Paint(color)`, `Send(bin)`. Geçersiz komutta hareket etmez, `LastError`'a öğrenciye gösterilecek Türkçe mesajı yazar. `Load(rawCount)`, `Clear()`.
- **`Toy` / `ToySpec`:** `ToySpec` banda konacak malzemenin başlangıç hali (tür, renk, durum); `Toy.Setup(spec)`. Boyamak lekeyi kapatır (lekeli → sağlam).
- **`Factory` ek:** `Load(IList<ToySpec>)` hazır oyuncaklarla bant (Bölüm 2+), `SpeedMultiplier` (yorumlayıcının hızı).
- **`Block`, `BlockType`:** Start, Take, Mold, Paint, Send, If (değilse = `elseBody`; "değilse eğer" = `elseBody` içinde tek If), Repeat, RepeatUntilEmpty, SetCounter, CounterValue (Increment, ResetCounter, CloseBox yalnızca eski kayıtlar için; JSON enum'u sayı olarak sakladığı için yeni değerler sona eklenir). Alt bloklar `body` / `elseBody`. `Label` öğrenciye gösterilecek Türkçe ad. `TrNames` enum'ların Türkçe adları.
- **`Condition`, `ConditionTest`:** Test türleri renk, tür, durum, sayaç (=, <, >); işleç yok / VE / VEYA / DEĞİL. Masada oyuncak yokken oyuncak testi hata verir.
- **`BlockProgram`:** Başla ile başlayan blok ağacı. `ToJson` / `FromJson` (JsonUtility iç içe listeyi desteklemediği için düz listeye çevrilerek).
- **`Interpreter`:** Programı coroutine ile çalıştırır. `Run(program, RunOptions)`, `Stop()`, `Speed` (1x/2x/4x), `StepMode` + `Step()` (her bloktan sonra bekler), `Counter`. Olaylar: `OnBlockStarted(Block)`, `OnFinished(RunResult)`. `RunOptions.repeatForEachToy` Bölüm 2'nin otomatik "her oyuncak için" döngüsü; `stepLimit` (500) sonsuz döngü koruması. Başla yoksa çalışmaz. Fabrika hatası (`LastError`) programı durdurur; `RunResult.errorBlock` hatanın çıktığı blok. Döngü turunda bant azalmıyorsa erken uyarır.
- **`ResultChecker`:** `Check(factory, TaskGoal)`. Yol değil sonuç: her kutunun içeriği (tür + renk sayıları) sıradan bağımsız karşılaştırılır; bant ve masa boş mu. Eksik ve fazlaları Türkçe cümle olarak döner. `TaskGoal` / `BinGoal` ileride `LevelData`'ya taşınacak.
- **Bölüm 4 (değişken ve paket):** `BlockType.SetCounter` ("sayaç = ◯", değer `count`'ta, 0-999). Blokta UI Toolkit `TextField` (`number-field`, oval): yalnızca 0-9 rakamları kalır, en çok 3 hane, boş bırakılırsa odaktan çıkınca 0; yazarken program yeniden çizilmez (imleç kaybolmasın), çalışırken kilitli. Sürükleme kodu kutucuğa basışı yok sayar. `BlockType.CounterValue` oval "sayaç" (reporter) bloğu: programa tek başına girmez; sürüklenince `var-slot` boşluklarına isabet testi yapılır, bırakılınca döngünün `countFromVar` alanı true olur (tıklayınca ilk boş yuvaya girer; dolu yuvadaki ovale tıklayınca çıkar). `LevelData.UsesVariable` (palette CounterValue varsa) iken yeni döngü `count = 0` ile gelir ve "◯ kere tekrarla" çizilir; boşluk boşken çalışırsa yorumlayıcı "Döngünün boşluğu boş…" hatası verir. `Block.RepeatVar(...)`. `Factory`: A'nın üstünde açık karton (`packBox`, `SetPackingVisible`), A'ya giden oyuncaklar açık kutuya dizilir; program bitince `Interpreter` açık kutu varsa `CloseBox()` çağırır (kapak iner, kutu `BoxStackPoint`'e dizilir). `ClosedBoxes`, `OpenBoxCount`. `DriveTruck()` Usta Görevi 4 bitince kamyonu getirir, kutuları yükler; giderken her parçaya `Fade_Transparent.mat` (URP Lit, Transparent) kopyası verilir, alfa 1→0 iner, gölge kapatılır; bitince özgün materyaller geri konur. `Interpreter.OnCounterChanged`; `TaskScreenUI` kutunun üstünde dünyaya bağlı "Sayaç: N" tabelası gösterir. `TaskGoal.counter`, `closedBoxes`, `boxSize` (-1 / 0: bakılmaz). `LevelData.UsesCounter`; tarayıcı yalnızca oyuncağa bakan koşul varsa açılır (`UsesScanner`). Duman testi: `Chapter4Smoke` (menü **Bant Ustası → Araçlar → Bölüm 4 otomatik test**), sonuç `Logs/ch4-test.txt`.
- **Boş koşul:** `TestKind.Empty` (enum'un sonuna eklendi), `ConditionTest.Empty()`, `IsEmpty`; `Condition.HasEmpty` (ilk soru ya da VE / VEYA'daki ikinci soru boş). `TaskScreenUI.NewBlock` yeni If / IfElse'i boş soruyla kurar (varsayılan soru çözümü ele vermesin); çip "soru seç ▼" yazar, `cond-empty` sınıfıyla açık renkli yuva olur. Yorumlayıcı boş soruda "Eğer bloğunda soru seçilmemiş…" hatası verir. Dedenin programlarındaki hazır sorular değişmez.
- **Genel puan (`TaskScreenUI.Quiz.cs`):** `ChapterPoints(c)` bir bölümün Usta Görevi (rubrik, 15'e ölçekli) ve test (ilk çözüş) puanını verir. Son bölümde (`!HasNextChapter`) bölüm puanından sonra düğme "Genel puanım" olur; `ShowOverallScore` her bölüm için iki satır (Usta Görevi, Test) ve Toplam kurar, `RevealOverall` satırları sırayla açar, her satırdan sonra Toplam'ı birer birer artırır (x / 100); %60 ve üstünde konfeti. Ortak sayım `CountRows`.
- **`Chapter4Smoke`** (Editor'de, runtime klasöründe): Bölüm 4 duman testi. Menü **Bant Ustası → Araçlar → Bölüm 4 otomatik test**, ya da `Logs/ch4-run.flag` varken Play. Görev ekranını kaldırıp 7 programı gerçek fabrikada çalıştırır, sonucu `Logs/ch4-test.txt`'ye yazar, en sonda kamyonu yavaş sürer.
- **`ProgramTestRunner`** (sahnede değil; regresyon testi için Factory objesine elle eklenir, `factory` ve `interpreter` bağlanır): Play'e basınca 12 hazır senaryo 4x hızda çalışır (Bölüm 1-4 örnekleri, beklenen hatalar, JSON gidiş-dönüş, yanlış kutu); özet Console'a ve `Logs/program-tests.txt`'ye yazılır. Klavye: 1-9 tek senaryo, S adım adım, N sonraki adım, F hız, Esc durdur, T hepsi.
- **`TaskScreenUI`** (UI Toolkit, `Art/UI/TaskScreen.uxml` + `.uss`): Görev ekranı. İş kartı + TAMAMLANDI damgası, aşama göstergesi, blok listesi (aşamada açık bloklar; yeni açılan blok parlar), program alanı, alt bant (Çalıştır, Adım adım / Sonraki adım, Hız, Sıfırla, Sonraki aşama, İpucu), Defne balonu (`DefneMood`). Blok ekleme tıklayarak: seçili bloğun arkasına eklenir; programdaki bloğa tıklamak onu seçer; gövdeli bloklarda "+ buraya blok ekle" yuvası. Çip parametreyi değiştirir (araba → ördek → top, renk, kutu, tekrar sayısı), ▲ ▼ taşır, × siler. Çalışan blok sarı, hatalı blok kırmızı; Başla yoksa program alanı sallanır. İpucu 3 kademe (2. kademede blok parlar). Sol panel ekranın %34'ü; kamera çalışma anında bu kadar sola kaydırılır ki fabrika sağdaki boşluğun ortasında kalsın.
- **`LevelData`** (ScriptableObject, `Data/Levels`): kimlik, aşama adı, Usta mı, iş kartı, bant, hedef (`TaskGoal`), `repeatForEachToy`, adım sınırı, açık bloklar, hazır program (`starterProgramJson`, hata ayıklama görevleri için), Defne'nin giriş / başarı cümleleri, 3 kademeli ipucu + parlayan blok, akış şeması adımları. Bütün metinler burada.
- **`ChapterData`** (ScriptableObject, `Data/Chapters`): bölüm adı, oda, konu, kazanımlar, video dosyası, görevler (aşamalar + en sonda Usta), yansıtma sorusu, bölüm bitiş cümlesi.
- **`LevelDataBuilder`** (Editor): Bölüm 1 verisini üretir (Aşama 1, Aşama 2, Usta Görevi 1 "Bozuk Tarif"). Sahne kurucu çağırır ama **var olan dosyaların üzerine yazmaz**; Inspector'dan yapılan metin düzenlemeleri korunur. Menü: **Bölüm 1 verisini sıfırla (üzerine yaz)**, **İlerleme kaydını sil**.
- **`Rubric`** (`Core`): Usta Görevi rubriğinin ölçüt metinleri, seviyeleri ve puanı (50 → 15). Görev ilk bitince `LevelProgress.rubricRaw` kaydedilir (en iyisi kalır); öğrenciye testten sonra gösterilir.
- **`RubricPanel`** (`UI`): "Puanlama" paneli; `RubricPanel.Show(root)` ile her ekrandan açılır. Görev ekranında üst sağdaki "Puanlama" düğmesi.
- **`SaveSystem`** (`Core`): `ProgressData` → görev başına `LevelProgress` (tamamlandı, yıldız, deneme, en yüksek ipucu kademesi, adım adım kullanıldı mı, son program JSON'u). PlayerPrefs'te JSON (WebGL'de IndexedDB). `StarRules`: ★ tamamla · ★ en fazla 5 deneme ya da adım adım · ★ en fazla 1. kademe ipucu.
- **Görev akışı:** Ekran açılınca ilk tamamlanmamış görev yüklenir; kayıtlı program varsa o açılır, yoksa görevin başlangıç programı. Bir görev öncekiler bitince açılır; aşama göstergesinde bitmiş görevlere tıklanıp dönülebilir. Program düzenlemeleri 0,8 sn gecikmeyle, çalıştırma / ipucu / görev değişiminde hemen kaydedilir.
- **Usta Görevi ekranı:** Turuncu kart ve başlık, "Akış şeması" düğmesi ve sağ üstte açık başlayan panel, deneme sayacı (Çalıştır ve Adım adım sayılır). Bitince sonuç ekranı: yıldızlar (`StarElement`, Painter2D ile çizilir) tek tek düşer, ölçüt satırları ve deneme sayısı; "Tekrar dene" hatalı tarifi geri getirip sayaçları sıfırlar, "Devam" bölüm bitiş cümlesini söyletir.
- **`Interpreter.Abort()`:** Sıfırla ve aşama değişiminde hemen durdurur (fabrika coroutine'leri kesilince yorumlayıcı askıda kalmasın diye).
- **`TaskSceneBuilder`** (Editor): Menü **Bant Ustası → Task sahnesini kur**. Materyalleri, `Toy.prefab`'ı ve Task sahnesini (zemin, bant, masa, makineler, A/B/C kutuları, noktalar, `Interpreter`, `TaskUI` (UIDocument + `TaskScreenUI`, `Art/UI/TaskPanelSettings.asset`, 1920×1080 referans), EventSystem + InputSystemUIInputModule) kurar, sonra `CozyLookBuilder`'ı çağırır. Sahneyi Build Settings'in başına ekler, `runInBackground` açar. Tekrar çalıştırılabilir.
- **`CozyLookBuilder`** (Editor, menüsü yok): Sıcak ışık (gölgeli tek güneş, gölgesiz lamba), global Volume (`Art/CozyVolumeProfile.asset`: Color Adjustments, Bloom, Vignette, Gaussian DoF), oda kabuğu (zemin plakası, iki duvar, pencere), palet, kamera; PC / Mobile RP asset'lerini WebGL kısıtlarına göre ayarlar.
- **Hub ve sahne geçişi:**
  - **`GameFlow`** (`Core`): Sahneler arası statik not defteri. `RequestedChapter` (Hub'ın açtığı bölüm), `ReturnRoom` (Task'tan dönülen oda), `HubAvailable`, `ChapterFinished(c)` (görevler + test), `HasWoken` / `MarkWoken` (oda canlanması bir kez oynar; SaveSystem'de `"oda-"+chapter.id` kaydı, `completed = canlandı`).
  - **`SceneTransition`** (`UI`): `Resources/SceneTransition.prefab` (DontDestroyOnLoad, kendi `TransitionPanelSettings`'i, sortingOrder 100). `SceneTransition.Go(sahne, kapanmaNoktası, üstYazı, başlık, açılmaNoktası)`: Painter2D ile çizilen iris (dikdörtgen + daire, `FillRule.OddEven`) kapanır, ortada levha (ör. "Fabrikaya dönüyoruz") görünür, sahne `LoadSceneAsync` ile yüklenir, iris açılır. Prefab yoksa düz `LoadScene`. `Busy` çift tıklamayı engeller.
  - **`HubRoom`** (`Hub`): Odanın üç hali: Kilitli (bütün renderer'lar gri materyal), Sıradaki (renkli, lambalar sönük), Çalışıyor (ampuller parlak, nokta ışık, pencere yanık). `Wake()`: oda yaylanır, pencere yanar, ampuller sırayla büyüyüp yanar (~1,3 sn).
  - **`HubScreen`** (`Hub`, `Art/UI/Hub.uxml` + `Hub.uss`, TaskScreen.uss'i de yükler): Odaların durumu (`i < sıradaki` çalışıyor, `=` sıradaki, `>` kilitli), maketin üstünde dünyaya bağlı etiket çipleri (binanın dört dış köşesinde, her oda kendi köşesinde; 2 ile 4 ekranda aynı dikey, 1 ile 3 aynı yatay hizada), seçili odada duvarların üst kenarını izleyen parlak mavi şerit (`HubRoom.SetSelected`, builder'da `SelectFrame`; yükseklik değişen köşelerde dikey şerit), kilit (`Art/UI/lock.png`) ve "Buradasın" işareti (`LateUpdate`; altındaki ok `PinArrow` ile Painter2D çizilir, etiketle ok `hub-pin-wrap` kutusunda: çocuğu olan Label yazısına göre boyutlanmaz), odaya tıklayınca seçim ve yalnızca o odanın kısa yaylanması (`HubRoom.Bounce`) (Input System raycast, UI üstündeyse yok sayılır). Panelde bölümün adımları (Video: oynatıcı yokken hep tikli, aşamalar, Usta Görevi, Test); gelinmemiş adımlar kilit simgeli, bitmiş adıma tıklanınca Video'da `VideoPanel` (boş oynatıcı, "yakında"), aşamada Task o aşamayla (`GameFlow.RequestedStage`), Test'te son aşama + giriş sonrası test kâğıdı açılır; sıradaki adım yeşil düğmeyle aynı ve tek düğme (Başla / Devam et / Tekrar oyna / Kilitli). Düğmeye basınca paneller söner, kamera odaya yakınlaşır (ortografik boyut / 2,4), iris kapanır, Task açılır. Dönüşte kamera yakından başlar ve uzaklaşır; bitmiş ama canlanmamış oda varsa `WakeRoom` (Defne sevinir, konfeti, sonra sıradaki oda seçilir). Birden çok oda bekliyorsa (eski kayıt) yalnızca sonuncusu oynar. Kısayollar: Kazanımlar (`OutcomesPanel`: genel amaç + bölüm bölüm `ChapterData.outcomes`, Puanlama paneliyle aynı stil) ve Karne. Ayrı Videolar düğmesi yok; video bölümün içinde.
  - **`ReportPanel`** (`UI`) + **`CourseScore`** (`Core`): Mühendis Karnesi. Her oda için yıldız (Usta Görevi), Usta Görevi (/15), Test (/10), satır toplamı; Toplam /100; konu rozetleri (bitirilen bölüm altın); 6 haneli doğrulama kodu (puanlar ve yıldızlardan FNV-1a, `CourseScore.VerificationCode`). Bitmemiş satırlar "—". Puanlama panelinin kutusunu kullanır, stiller `TaskScreen.uss` içinde `report-` önekli. `CourseScore.ChapterPoints` görev ekranının puan ekranlarıyla ortak.
  - **Task tarafı:** Üst bantta "Fabrika" düğmesi (yalnızca Hub varsa) → `ReturnToHub(false)`; bölüm sonu ve test sonrası düğmeler "Fabrikaya dön →" olur → `ReturnToHub(true)`. Hub'dan gelinince bölüm girişi her seferinde oynar.
  - **`HubSceneBuilder`** (Editor): Menü **Bant Ustası → Hub sahnesini kur**. Kamera (ortografik, Euler 30/45, maket sola kaydırılmış), güneş, ortam ışığı, Task'ın Volume profili; kaide (toprak, çim, taş yol), 4 çatısız oda (dış duvarlar yüksek, iç bölmeler alçak, pencere, odanın makinelerinin minyatürleri, iki sarkık lamba + nokta ışık, oda başına tek BoxCollider), ağaçlar / çamlar / çalılar (`Art/Models/HubCone.asset`), UI ve EventSystem. Materyaller `Art/Materials/Hub/`. Geçiş prefab'ını kurar, Build Settings'i Hub, Task sırasına koyar (`SetBuildOrder`, Task kurucusu da çağırır). Çim rengi oyun verisi olan kırmızı / yeşil / maviyle karışmasın diye soluk zeytin.
- **`BatchRunner`** + **`Tools/unity.sh`:** Unity kapalıyken sahneyi komut satırından kurar (`Tools/unity.sh`, log `Logs/batch.log`).

## Planlanan yapı
- **`LevelData` (ScriptableObject):** Görev kimliği, iş kartı metni, bant içeriği (turlar), hedef (her oyuncağın kutusu / rengi / kutu sayıları), açık bloklar, koşul seçenekleri, hazır program (hata ayıklama görevleri için), 3 kademeli ipucu, Defne'nin replikleri, Usta Görevi mi, akış şeması görseli. Bütün metinler burada; koda yazılmaz.
- **`ChapterData`:** Bölüm adı, oda adı, kazanımlar, video yolu, aşamalar, Usta Görevi, yansıtma sorusu.
- **Görev verileri:** Her bölümde aşamalar + 1 Usta (Bölüm 1: 2 aşama, Bölüm 2: 3 aşama) + 1 bonus. Her bölümün 4 soruluk testi `ChapterData.quiz` içinde.
- **`SaveSystem`:** İlerleme, yıldızlar, programlar, puanlar JSON olarak (PlayerPrefs).

## Yapım katmanları
| # | Katman | Durum |
| --- | --- | --- |
| 1 | Gri kutu Task sahnesi: Toy, Factory, klavye testi | **Tamam** (Unity'de çalışıyor) |
| 1b | Görsel atmosfer: ışık, post-processing, oda kabuğu, palet (`VisualDirection.md` adım 1-4) | **Tamam** |
| 2 | Program ve yorumlayıcı: Başla, Block, Program, Interpreter, adım adım, sonuç kontrolü | **Tamam** (12/12 test senaryosu Unity'de geçti) |
| 3 | Görev ekranı arayüzü ve blok editörü; Görev 1-1 Aşama 1 oynanabilir | **Tamam** (Aşama 1 ve 2 Unity'de fareyle oynandı). Sürükle-bırak ve koşul düzenleme arayüzü sonraki katmanlarda. |
| 4 | Görev verileri (`LevelData`), Bölüm 1'in tamamı, ipuçları, yıldızlar, Defne replikleri | **Tamam** (Bölüm 1 baştan sona Unity'de oynandı; kayıt Play yeniden başlatılınca korundu) |
| 5 | Hub sahnesi ve kurs ekranları (kazanım kartı, video, yansıtma, test, karne) | Hub gri kutusu ve geçiş yapıldı: Unity'de Hub → oda seçimi → iris → Task, "Fabrika" ile dönüş ve oda canlanması denendi. Kilitli oda görünümü (yeni kayıtla) ve bölüm bitince "Fabrikaya dön" yolu henüz elle denenmedi. Kurs ekranları (kazanım kartı, video, yansıtma, karne) yok. |
| 6 | Bölüm 2-4: koşul, döngü, değişken blokları ve görevleri | Bölüm 2 ve 3 yapıldı. Bölüm 4 yapıldı (oval sayaç ve "◯ kere tekrarla" boşluğuyla): duman testi 6/6, Aşama 1 fareyle oynandı, kamyonun saydamlaşması ve genel puan ekranı Unity'de denendi; oval sayacın elle sürüklenmesi ve görevlerin tamamı fareyle baştan sona denenmedi |
| 7 | Cila: modeller, Defne portresi, sesler, efektler | |
| 8 | WebGL build, performans ölçümü, kullanıcı testi | |

## Bilinen notlar
- `PC_RPAsset`: MSAA 4x, gölge 2048, tek cascade, mesafe 20. `Mobile_RPAsset`: MSAA 2x, gölge 1024, render scale 0.8. Mobile'da Bloom/DoF henüz kapanmıyor (tek Volume).
- Usta Görevi 1 tasarımda "iki hatalı program"; tek programda iki hata olarak yapıldı (boya kalıptan önce, son oyuncak yanlış kutuya). Usta Görevi'nde (hazır tarifi olan görevler) yeni blok eklenmez ve tarif blokları silinmez; Bloklar listesi gizlenir, hatalar yalnızca blokların yeri ve ayarıyla düzelir.
- Akış şeması paneli açıkken C kutusunun bir kısmını kapatıyor; panel kapatılabiliyor.
- Görsel açık işler: dokular (ahşap zemin), makineler için ikinci renk (lacivert), oyun alanının kadrajda ortalanması.
- Pencere: denizlik üstü duvar boşluğundan 0.06 yüksekte (z-fighting önlemi), kayıtlar duvara gömülü, güneşin bias'ı düşük.
- `bant-ustasi.html`: Erken HTML prototip (eski yapı: 11 görev, ÇARK karakteri). Referans için duruyor, güncel değil.
- Yayınlandığında GitHub vitrini için hatırlatma: oynanabilir link ve kapak GIF'i, problem / kullanıcı / çözüm, kullanıcı testi ve sonrası değişiklikler, tasarım kararları, kısa teknik özet.

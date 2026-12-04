#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Bölüm 1'in görev verilerini (LevelData) ve bölüm verisini (ChapterData) üretir.
/// "Bant Ustası > Task sahnesini kur" bunu çağırır; var olan dosyaların ÜZERİNE YAZMAZ,
/// böylece Inspector'dan yapılan metin düzenlemeleri korunur.
/// Baştan üretmek için: Bant Ustası > Bölüm 1 verisini sıfırla.
/// </summary>
public static class LevelDataBuilder
{
    const string LevelDir = "Assets/_Project/Data/Levels";
    const string ChapterDir = "Assets/_Project/Data/Chapters";
    public const string Chapter1Path = ChapterDir + "/Chapter1.asset";
    public const string Chapter2Path = ChapterDir + "/Chapter2.asset";
    public const string Chapter3Path = ChapterDir + "/Chapter3.asset";
    public const string Chapter4Path = ChapterDir + "/Chapter4.asset";

    /// <summary>Bütün bölümler, sırayla (yoksa üretilir; varsa dokunulmaz). Sahne kurulurken TaskScreenUI'a verilir.</summary>
    public static List<ChapterData> BuildAll() => new() { BuildChapter1(), BuildChapter2(), BuildChapter3(), BuildChapter4() };

    /// <summary>
    /// Açık sahnedeki TaskScreenUI'a bölüm listesini bağlar (yeni bölüm eklenince sahneyi baştan kurmadan).
    /// Değişiklik olursa sahneyi kaydeder.
    /// </summary>
    public static void WireChaptersInOpenScene()
    {
        var ui = Object.FindFirstObjectByType<TaskScreenUI>();
        if (ui == null) return;
        List<ChapterData> all = BuildAll();
        var so = new SerializedObject(ui);
        SerializedProperty list = so.FindProperty("chapters");
        bool same = list.arraySize == all.Count;
        for (int i = 0; same && i < all.Count; i++) same = list.GetArrayElementAtIndex(i).objectReferenceValue == all[i];
        if (same) return;
        list.arraySize = all.Count;
        for (int i = 0; i < all.Count; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = all[i];
        if (so.FindProperty("chapter").objectReferenceValue == null) so.FindProperty("chapter").objectReferenceValue = all[0];
        so.ApplyModifiedPropertiesWithoutUndo();
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(ui.gameObject.scene);
        UnityEditor.SceneManagement.EditorSceneManager.SaveScene(ui.gameObject.scene);
        Debug.Log("Bölüm listesi Task sahnesine bağlandı (" + all.Count + " bölüm).");
    }

    [MenuItem("Bant Ustası/Araçlar/Bölüm 1 verisini sıfırla (üzerine yaz)", false, 100)]
    public static void ResetChapter1()
    {
        if (!EditorUtility.DisplayDialog("Bant Ustası",
                "Bölüm 1'in görev dosyaları baştan üretilecek. Inspector'dan yaptığın metin değişiklikleri silinir.",
                "Sıfırla", "Vazgeç")) return;
        BuildChapter1(overwrite: true);
    }

    [MenuItem("Bant Ustası/Araçlar/Bölüm 2 verisini sıfırla (üzerine yaz)", false, 100)]
    public static void ResetChapter2()
    {
        if (!EditorUtility.DisplayDialog("Bant Ustası",
                "Bölüm 2'nin görev dosyaları baştan üretilecek. Inspector'dan yaptığın metin değişiklikleri silinir.",
                "Sıfırla", "Vazgeç")) return;
        BuildChapter2(overwrite: true);
    }

    [MenuItem("Bant Ustası/Araçlar/Bölüm 3 verisini sıfırla (üzerine yaz)", false, 100)]
    public static void ResetChapter3()
    {
        if (!EditorUtility.DisplayDialog("Bant Ustası",
                "Bölüm 3'ün görev dosyaları baştan üretilecek. Inspector'dan yaptığın metin değişiklikleri silinir.",
                "Sıfırla", "Vazgeç")) return;
        BuildChapter3(overwrite: true);
    }

    [MenuItem("Bant Ustası/Araçlar/Bölüm 4 verisini sıfırla (üzerine yaz)", false, 100)]
    public static void ResetChapter4()
    {
        if (!EditorUtility.DisplayDialog("Bant Ustası",
                "Bölüm 4'ün görev dosyaları baştan üretilecek. Inspector'dan yaptığın metin değişiklikleri silinir.",
                "Sıfırla", "Vazgeç")) return;
        BuildChapter4(overwrite: true);
    }

    [MenuItem("Bant Ustası/Araçlar/Eksik bölüm verilerini tamamla", false, 99)]
    public static void FillMissing()
    {
        BuildAll();
        WireChaptersInOpenScene();
        Debug.Log("Bölüm verileri tamamlandı (var olan metinlere dokunulmadı).");
    }

    [MenuItem("Bant Ustası/Araçlar/İlerleme kaydını sil", false, 101)]
    public static void ResetProgress()
    {
        if (!EditorUtility.DisplayDialog("Bant Ustası",
                "Bu bilgisayardaki ilerleme, yıldızlar ve kayıtlı programlar silinecek (yalnızca Editor'deki kayıt).",
                "Sil", "Vazgeç")) return;
        SaveSystem.ResetAll();
        Debug.Log("İlerleme kaydı silindi.");
    }

    public static ChapterData BuildChapter1(bool overwrite = false)
    {
        EnsureFolder(LevelDir);
        EnsureFolder(ChapterDir);

        LevelData a1 = Level("1-1-A1", overwrite, Stage1);
        LevelData a2 = Level("1-1-A2", overwrite, Stage2);
        LevelData master = Level("1-U", overwrite, Master1);

        var chapter = AssetDatabase.LoadAssetAtPath<ChapterData>(Chapter1Path);
        bool create = chapter == null;
        if (create) chapter = ScriptableObject.CreateInstance<ChapterData>();
        if (create || overwrite)
        {
            chapter.id = "1";
            chapter.chapterName = "Bölüm 1";
            chapter.roomName = "Kalıp ve Boya Odası";
            chapter.topic = "Algoritma";
            chapter.outcomes = new List<string>
            {
                "Bir işi sıralı adımlara bölerek algoritma yazar.",
                "Adımların sırası değişince sonucun nasıl değiştiğini açıklar.",
                "Akış şemasıyla karşılaştırarak hatalı bir algoritmayı düzeltir.",
            };
            chapter.videoFile = "bolum1.mp4";
            chapter.levels = new List<LevelData> { a1, a2, master };
            chapter.reflectionQuestion =
                "Sabah okula hazırlanırken yaptığın adımları yaz. Hangi iki adımın yeri değişirse sorun çıkar?";
            chapter.completeMessage =
                "Kalıp ve Boya Odası yeniden çalışıyor! Dedem görse çok sevinirdi.";
        }
        // Test sonradan eklendi: eski dosyada yoksa doldur (metin düzenlemelerine dokunmaz).
        if (create || overwrite || QuizOutdated(chapter)) Quiz1(chapter);
        if (create) AssetDatabase.CreateAsset(chapter, Chapter1Path);
        EditorUtility.SetDirty(chapter);
        AssetDatabase.SaveAssets();
        return chapter;
    }

    // ---- Test: Defne'nin "Makine Notlarım" kâğıdı ----

    // 6. sınıf testleri 4 şıklı: eski (boş ya da 3 şıklı) test verisi yeniden yazılır.
    static bool QuizOutdated(ChapterData c) =>
        c.quiz == null || c.quiz.Count == 0 || c.quiz.Exists(q => q.options.Count < 4);

    static void Quiz1(ChapterData c)
    {
        c.quizHandOver = "Bugün çok şey öğrendik! Unutmamak için bir kâğıda not aldım. " +
                         "Doğru cevapları işaretler misin? Makineleri kullanırken bu kâğıda bakacağım.";
        c.quiz = new List<QuizQuestion>
        {
            new()
            {
                prompt = "Tost yaparken adımları sıraya koyduk. Sırayla yapılan bu adımlara ne diyorduk?",
                figure = QuizQuestion.Figure.Steps,
                figureLines = new List<string> { "Ekmeği aç", "Peyniri koy", "Makinede pişir" },
                options = new List<string> { "Algoritma", "Makine", "Oyuncak", "Kutu" },
                correct = 0,
                explanations = new List<string>
                {
                    "Evet! Bir işi yapmak için sıralanmış adımlara algoritma diyoruz.",
                    "Makine işi yapan şey. Adımların sıralı listesine algoritma diyoruz.",
                    "Oyuncak fabrikanın ürettiği şey. Sıralı adımlara algoritma diyoruz.",
                    "Kutu oyuncakların gittiği yer. Sıralı adımlara algoritma diyoruz.",
                },
            },
            new()
            {
                prompt = "Fabrikamıza ne giriyor, fabrikadan ne çıkıyor?",
                options = new List<string>
                {
                    "Oyuncak girer, ham plastik çıkar",
                    "Ham plastik girer, oyuncak çıkar",
                    "Boya girer, kutu çıkar",
                    "Kutu girer, ham plastik çıkar",
                },
                correct = 1,
                explanations = new List<string>
                {
                    "Tam tersi! Bant ham plastik getirir, makinelerden geçince oyuncak olur.",
                    "Doğru! Girdi ham plastik, çıktı oyuncak.",
                    "Boyayı makine kullanır. Girdi ham plastik, çıktı oyuncak.",
                    "Kutular oyuncakların gittiği yer. Girdi ham plastik, çıktı oyuncak.",
                },
            },
            new()
            {
                prompt = "Bu program çalışınca ne olur?",
                figure = QuizQuestion.Figure.Program,
                figureLines = new List<string> { "Start", "Take", "Paint:Red", "Mold:Car", "Send:A" },
                options = new List<string>
                {
                    "Kırmızı araba A kutusuna gider",
                    "Boyasız araba A kutusuna gider",
                    "Kırmızı araba B kutusuna gider",
                    "Boya makinesi durur, çünkü ham plastik boyanamaz",
                },
                correct = 3,
                explanations = new List<string>
                {
                    "Sıra yanlış olunca öyle olmuyor. Boya kalıptan önce gelmiş, ham plastik boyanamaz.",
                    "Program oraya kadar gelemiyor. Boya adımında durur, çünkü ham plastik boyanamaz.",
                    "Programda B yok, Gönder → A yazıyor. Zaten boya adımında durur, çünkü ham plastik boyanamaz.",
                    "Evet! Önce kalıba dökmek gerek. Adımların sırası önemli.",
                },
            },
            new()
            {
                prompt = "Bu akış şemasına uyan program hangisi?",
                figure = QuizQuestion.Figure.Flowchart,
                figureLines = new List<string> { "Başla", "Malzemeyi al", "Kalıba dök: ördek", "Boya: mavi", "Gönder → B" },
                options = new List<string>
                {
                    "Al → Boya: mavi → Kalıba dök: ördek → Gönder → B",
                    "Al → Kalıba dök: ördek → Boya: mavi → Gönder → B",
                    "Al → Kalıba dök: ördek → Gönder → B → Boya: mavi",
                    "Al → Gönder → B → Kalıba dök: ördek → Boya: mavi",
                },
                correct = 1,
                explanations = new List<string>
                {
                    "Şemada önce kalıba dökme var, sonra boya. Bu programda boya önce gelmiş.",
                    "Doğru! Şemadaki adımlar aynı sırayla.",
                    "Bu programda ördek boyanmadan gönderiliyor. Şemada boya, gönderden önce.",
                    "Bu programda malzeme daha oyuncak olmadan gönderiliyor. Şemada gönder en sonda.",
                },
            },
        };
    }

    // ---- Görevler ----

    static void Stage1(LevelData l)
    {
        l.stageName = "Aşama 1";
        l.isMaster = false;
        l.cardTitle = "Bugünün işi";
        l.cardText = "3 ham plastik geldi. Birinden araba, birinden ördek, birinden top dök. " +
                     "Araba A'ya, ördek B'ye, top C'ye gitsin.";
        l.belt = Raw(3);
        l.goal = new TaskGoal(
            new BinGoal(BinId.A, ToyType.Car, ToyColor.White),
            new BinGoal(BinId.B, ToyType.Duck, ToyColor.White),
            new BinGoal(BinId.C, ToyType.Ball, ToyColor.White));
        l.palette = new List<BlockType> { BlockType.Start, BlockType.Take, BlockType.Mold, BlockType.Send };
        l.starterProgramJson = "";
        l.intro = "İşe buradan başlıyoruz: Kalıp ve Boya Odası. Bugün burada oyuncak üreteceğiz.";
        l.introAction = "Blokları sırayla dizip programı yaz, sonra Çalıştır'a bas.";
        l.success = "Aşama 1 tamam! Şimdi boya makinesi açılıyor.";
        l.hints = new[]
        {
            "Ham plastik bantta duruyor. Kalıba dökmeden önce onu nereye getirmemiz gerekir?",
            "Parlayan bloğa bak: malzemeyi banttan masaya o getirir.",
            "İlk adımlar: Başla → Sıradaki malzemeyi al → Kalıba dök: araba → Gönder → A",
        };
        l.hintBlock = BlockType.Take;
        l.flowchart = new List<string>();
    }

    static void Stage2(LevelData l)
    {
        l.stageName = "Aşama 2";
        l.isMaster = false;
        l.cardTitle = "Bugünün işi";
        l.cardText = "4 ham plastik: kırmızı araba A'ya, yeşil ördek B'ye, mavi top C'ye. " +
                     "Sonuncusundan bir araba dök ama boyama, o da C'ye gitsin.";
        l.belt = Raw(4);
        l.goal = new TaskGoal(
            new BinGoal(BinId.A, ToyType.Car, ToyColor.Red),
            new BinGoal(BinId.B, ToyType.Duck, ToyColor.Green),
            new BinGoal(BinId.C, ToyType.Ball, ToyColor.Blue),
            new BinGoal(BinId.C, ToyType.Car, ToyColor.White));
        l.palette = new List<BlockType> { BlockType.Start, BlockType.Take, BlockType.Mold, BlockType.Paint, BlockType.Send };
        l.starterProgramJson = "";
        l.intro = "Boya makinesi çalışıyor! Büyük işi küçük adımlara böl: al, kalıba dök, boya, gönder.";
        l.success = "Harika! Bütün oyuncaklar doğru kutuda. Şimdi Usta Görevi seni bekliyor!";
        l.hints = new[]
        {
            "Bir oyuncak boyanmadan önce hangi makineden geçmeli?",
            "Parlayan blok boya makinesini çalıştırır. Kalıptan sonra kullan.",
            "İlk oyuncak: Al → Kalıba dök: araba → Boya: kırmızı → Gönder → A",
        };
        l.hintBlock = BlockType.Paint;
        l.flowchart = new List<string>();
    }

    // Usta Görevi 1, Bozuk Tarif: akış şemasına göre yazılmış ama iki hatası olan program.
    static void Master1(LevelData l)
    {
        l.stageName = "Usta";
        l.isMaster = true;
        l.cardTitle = "Usta Görevi: Bozuk Tarif";
        l.cardText = "Dedemin tarif defterindeki program bozulmuş! Akış şemasına bak, " +
                     "programdaki iki hatayı bul ve düzelt.";
        l.belt = Raw(3);
        l.goal = new TaskGoal(
            new BinGoal(BinId.A, ToyType.Car, ToyColor.Red),
            new BinGoal(BinId.B, ToyType.Duck, ToyColor.Blue),
            new BinGoal(BinId.C, ToyType.Ball, ToyColor.Green));
        l.palette = new List<BlockType> { BlockType.Start, BlockType.Take, BlockType.Mold, BlockType.Paint, BlockType.Send };

        // Hata 1: ikinci oyuncakta boya kalıptan önce (sıra). Hata 2: son oyuncak yanlış kutuya gidiyor (ayar).
        // Usta Görevi'nde yeni blok eklenmez; iki hata da var olan blokların yeri ya da ayarıyla düzelir.
        var buggy = new BlockProgram(
            Block.Start(),
            Block.Take(), Block.Mold(ToyType.Car), Block.Paint(ToyColor.Red), Block.Send(BinId.A),
            Block.Take(), Block.Paint(ToyColor.Blue), Block.Mold(ToyType.Duck), Block.Send(BinId.B),
            Block.Take(), Block.Mold(ToyType.Ball), Block.Paint(ToyColor.Green), Block.Send(BinId.A));
        l.starterProgramJson = buggy.ToJson();
        l.targetBlockCount = 13; // Başla + 3 × (Al, Kalıba dök, Boya, Gönder)

        l.intro = "Bu tarifi dedem yazmış ama iki yeri karışmış. Akış şemasıyla karşılaştır. Takılırsan İpucu'na basabilirsin.";
        l.success = "Tarif düzeldi! Sen gerçek bir ustasın.";
        l.hints = new[]
        {
            "Programı Adım adım çalıştır. Makine hangi adımda duruyor?",
            "Parlayan bloklardan birinin ayarı yanlış. Hangi oyuncak hangi kutuya gidiyor? Akış şemasıyla karşılaştır.",
            "İkinci oyuncakta 'Boya' ile 'Kalıba dök' yer değiştirmeli.",
        };
        l.hintBlock = BlockType.Send;
        l.flowchart = new List<string>
        {
            "Başla",
            "Malzemeyi al", "Kalıba dök: araba", "Boya: kırmızı", "Gönder → A",
            "Malzemeyi al", "Kalıba dök: ördek", "Boya: mavi", "Gönder → B",
            "Malzemeyi al", "Kalıba dök: top", "Boya: yeşil", "Gönder → C",
            "Bitti",
        };
    }

    // =====================================================================
    // Bölüm 2 · Kalite Odası: Koşullar (Docs/GameDesign.md)
    // Oyuncaklar hazır gelir, sırası karışıktır; program her oyuncak için baştan çalışır.
    // =====================================================================

    public static ChapterData BuildChapter2(bool overwrite = false)
    {
        EnsureFolder(LevelDir);
        EnsureFolder(ChapterDir);

        LevelData a1 = Level("2-1-A1", overwrite, Ch2Stage1);
        LevelData a2 = Level("2-1-A2", overwrite, Ch2Stage2);
        LevelData a3 = Level("2-1-A3", overwrite, Ch2Stage3);
        LevelData master = Level("2-U", overwrite, Master2);
        Master2FlowchartUpgrade(master);

        var chapter = AssetDatabase.LoadAssetAtPath<ChapterData>(Chapter2Path);
        bool create = chapter == null;
        if (create) chapter = ScriptableObject.CreateInstance<ChapterData>();
        if (create || overwrite)
        {
            chapter.id = "2";
            chapter.chapterName = "Bölüm 2";
            chapter.roomName = "Kalite Odası";
            chapter.topic = "Koşullar";
            chapter.outcomes = new List<string>
            {
                "Koşul kavramını açıklar.",
                "Renge, türe ve duruma göre eğer-değilse kurar.",
                "VE / VEYA ile birleşik koşul yazar.",
                "Koşullu bir programın sonucunu tahmin eder.",
            };
            chapter.videoFile = "bolum2.mp4";
            chapter.levels = new List<LevelData> { a1, a2, a3, master };
            chapter.reflectionQuestion = ""; // yansıtma yok
            chapter.completeMessage = "Kalite Odası da çalışıyor! Artık hiçbir bozuk oyuncak kasabaya gitmeyecek.";
            Quiz2(chapter);
        }
        else if (QuizOutdated(chapter) || chapter.quiz.Count != 4) Quiz2(chapter); // test 4 soru, 4 şık
        if (create) AssetDatabase.CreateAsset(chapter, Chapter2Path);
        EditorUtility.SetDirty(chapter);
        AssetDatabase.SaveAssets();
        return chapter;
    }

    static ToySpec T(ToyType t, ToyColor c, ToyCondition k = ToyCondition.Good) => new(t, c, k);

    static List<ConditionTest> Colors() => new()
    {
        ConditionTest.Color(ToyColor.Red), ConditionTest.Color(ToyColor.Green), ConditionTest.Color(ToyColor.Blue),
    };

    static List<BlockType> Ch2Palette() => new()
        { BlockType.Start, BlockType.Take, BlockType.If, BlockType.IfElse, BlockType.Send };

    // Aşama 1: iki renk, tek eğer / değilse. Soru "kırmızı mı?": evet → A, hayır → B.
    static void Ch2Stage1(LevelData l)
    {
        l.stageName = "Aşama 1";
        l.isMaster = false;
        l.repeatForEachToy = true;
        l.cardTitle = "Bugünün işi";
        l.repeatForEachToy = false;
        l.shuffleBelt = true;
        l.cardText = "3 oyuncak geliyor ama sırası her seferinde karışık! Kırmızılar A'ya, yeşiller B'ye gitsin. " +
                     "Her oyuncağı al, eğer ile rengine bak, gönder.";
        l.belt = new List<ToySpec>
        {
            T(ToyType.Car, ToyColor.Red), T(ToyType.Duck, ToyColor.Green), T(ToyType.Ball, ToyColor.Red),
        };
        l.goal = new TaskGoal(
            new BinGoal(BinId.A, ToyType.Car, ToyColor.Red), new BinGoal(BinId.A, ToyType.Ball, ToyColor.Red),
            new BinGoal(BinId.B, ToyType.Duck, ToyColor.Green));
        l.palette = new List<BlockType> { BlockType.Start, BlockType.Take, BlockType.IfElse, BlockType.Send };
        l.conditionOptions = new List<ConditionTest> { ConditionTest.Color(ToyColor.Red), ConditionTest.Color(ToyColor.Green) };
        l.allowLogic = false;
        l.starterProgramJson = "";
        l.targetBlockCount = 13; // Başla + 3 × (Al, eğer/değilse, Gönder, Gönder)
        l.intro = "Burası Kalite Odası! Oyuncaklar karışık sırayla geliyor. " +
                  "Köşedeki tarayıcı her oyuncağa bakıp nereye gideceğine karar vermeli.";
        l.introAction = "Eğer bloğuyla tarayıcıya soru sordur, cevaba göre kutuyu seç.";
        l.success = "Makine artık renkleri ayırt ediyor! Şimdi iki soruyu birlikte soralım.";
        l.hints = new[]
        {
            "Makine her oyuncak için ne sormalı? Önce rengine bak.",
            "Parlayan blok 'eğer … ise / değilse'. Cevap 'evet' ise üst kısım, 'hayır' ise değilse kısmı çalışır.",
            "İlk oyuncak: Al → eğer kırmızı mı? ise Gönder A, değilse Gönder B. Sonra aynısını 2. ve 3. oyuncak için yaz.",
        };
        l.hintBlock = BlockType.IfElse;
        l.flowchart = new List<string>();
    }

    // Aşama 2 ve 3 aynı oyuncaklarla: VE ile A'ya 1 oyuncak gider, VEYA ile 5.
    static List<ToySpec> LogicBelt() => new()
    {
        T(ToyType.Car, ToyColor.Red), T(ToyType.Ball, ToyColor.Red), T(ToyType.Car, ToyColor.Blue),
        T(ToyType.Duck, ToyColor.Green),
    };

    static List<ConditionTest> ColorsAndTypes()
    {
        var list = Colors();
        list.Add(ConditionTest.Type(ToyType.Car));
        list.Add(ConditionTest.Type(ToyType.Duck));
        list.Add(ConditionTest.Type(ToyType.Ball));
        return list;
    }

    static void Ch2Stage2(LevelData l)
    {
        l.stageName = "Aşama 2";
        l.isMaster = false;
        l.repeatForEachToy = false;
        l.shuffleBelt = true;
        l.cardTitle = "Bugünün işi";
        l.cardText = "Yalnızca kırmızı arabalar A'ya gitsin, diğer bütün oyuncaklar B'ye. " +
                     "Tarayıcı iki şeye birden bakacak: rengine VE türüne.";
        l.belt = LogicBelt();
        l.goal = new TaskGoal(
            new BinGoal(BinId.A, ToyType.Car, ToyColor.Red),
            new BinGoal(BinId.B, ToyType.Ball, ToyColor.Red), new BinGoal(BinId.B, ToyType.Car, ToyColor.Blue),
            new BinGoal(BinId.B, ToyType.Duck, ToyColor.Green));
        l.palette = Ch2Palette();
        l.conditionOptions = ColorsAndTypes();
        l.allowLogic = true;
        l.starterProgramJson = "";
        l.targetBlockCount = 17; // Başla + 4 × (Al, eğer/değilse, Gönder, Gönder)
        l.intro = "Bu sefer makine iki şeye birden bakacak: rengine ve türüne.";
        l.introAction = "Eğer bloğundaki 've / veya' çipiyle iki soruyu birleştirebilirsin.";
        l.success = "Yalnızca 1 oyuncak A'ya gitti, çünkü VE'de iki cevap da 'evet' olmalı. " +
                    "Şimdi aynı oyuncaklarla VEYA'yı deneyelim!";
        l.hints = new[]
        {
            "A'ya gidecek oyuncak hem kırmızı hem araba olmalı. Tek soru yetmez.",
            "Eğer bloğundaki 've / veya' çipine bas ve VE'yi seç.",
            "Her oyuncak için: Al → eğer kırmızı mı? VE araba mı? ise Gönder A, değilse Gönder B.",
        };
        l.hintBlock = BlockType.IfElse;
        l.flowchart = new List<string>();
    }

    static void Ch2Stage3(LevelData l)
    {
        l.stageName = "Aşama 3";
        l.isMaster = false;
        l.repeatForEachToy = false;
        l.shuffleBelt = true;
        l.cardTitle = "Bugünün işi";
        l.cardText = "Aynı oyuncaklar! Bu sefer kırmızı olan VEYA araba olan her oyuncak A'ya gitsin, kalanlar B'ye.";
        l.belt = LogicBelt();
        l.goal = new TaskGoal(
            new BinGoal(BinId.A, ToyType.Car, ToyColor.Red), new BinGoal(BinId.A, ToyType.Ball, ToyColor.Red),
            new BinGoal(BinId.A, ToyType.Car, ToyColor.Blue),
            new BinGoal(BinId.B, ToyType.Duck, ToyColor.Green));
        l.palette = Ch2Palette();
        l.conditionOptions = ColorsAndTypes();
        l.allowLogic = true;
        l.starterProgramJson = "";
        l.targetBlockCount = 17;
        l.intro = "Aynı oyuncaklar geri geldi. Tek bir kelimeyi değiştirince ne olacak, bakalım.";
        l.introAction = "";
        l.success = "Gördün mü? VE ile A'ya 1 oyuncak gitti, VEYA ile 3! Tek kelime her şeyi değiştirdi. " +
                    "Şimdi Usta Görevi seni bekliyor!";
        l.hints = new[]
        {
            "VEYA'da iki sorudan biri 'evet' derse yeter.",
            "Eğer bloğundaki VE çipine bas ve VEYA'yı seç.",
            "Her oyuncak için: Al → eğer kırmızı mı? VEYA araba mı? ise Gönder A, değilse Gönder B.",
        };
        l.hintBlock = BlockType.IfElse;
        l.flowchart = new List<string>();
    }

    // Usta Görevi 2, Kalite Hattı: dedenin programında iki hata.
    // Hata 1 (sıra): önce "boyasız mı?" soruluyor; bozuk boyasız araba boyanıp damgalanıp A'ya gidiyor.
    // Hata 2 (ayar): bozuk oyuncak C yerine B'ye gönderiliyor.
    static void Master2(LevelData l)
    {
        l.stageName = "Usta";
        l.isMaster = true;
        l.repeatForEachToy = true;
        l.cardTitle = "Usta Görevi: Kalite Hattı";
        l.cardText = "Kural: bozuklar C'ye. Boyasızlar kırmızıya boyanır, damgalanır, A'ya gider. " +
                     "Kalanlar damgalanıp B'ye gider. Dedemin programında iki hata var!";
        l.belt = new List<ToySpec>
        {
            T(ToyType.Car, ToyColor.Red),
            T(ToyType.Duck, ToyColor.White),
            T(ToyType.Ball, ToyColor.Blue, ToyCondition.Broken),
            T(ToyType.Car, ToyColor.White, ToyCondition.Broken),
            T(ToyType.Ball, ToyColor.Green),
            T(ToyType.Ball, ToyColor.White),
        };
        l.goal = new TaskGoal(
            new BinGoal(BinId.A, ToyType.Duck, ToyColor.Red, stamped: true),
            new BinGoal(BinId.A, ToyType.Ball, ToyColor.Red, stamped: true),
            new BinGoal(BinId.B, ToyType.Car, ToyColor.Red, stamped: true),
            new BinGoal(BinId.B, ToyType.Ball, ToyColor.Green, stamped: true),
            new BinGoal(BinId.C, ToyType.Ball, ToyColor.Blue, condition: ToyCondition.Broken),
            new BinGoal(BinId.C, ToyType.Car, ToyColor.White, condition: ToyCondition.Broken));
        l.palette = new List<BlockType>
            { BlockType.Start, BlockType.Take, BlockType.IfElse, BlockType.Paint, BlockType.Stamp, BlockType.Send };
        l.conditionOptions = new List<ConditionTest>
        {
            ConditionTest.State(ToyCondition.Broken), ConditionTest.Color(ToyColor.White),
            ConditionTest.Color(ToyColor.Red), ConditionTest.Color(ToyColor.Green), ConditionTest.Color(ToyColor.Blue),
        };
        l.allowLogic = false;

        var buggy = new BlockProgram(
            Block.Start(),
            Block.Take(),
            Block.If(Condition.Of(ConditionTest.Color(ToyColor.White)),
                new[] { Block.Paint(ToyColor.Red), Block.Stamp(), Block.Send(BinId.A) },
                new[]
                {
                    Block.If(Condition.Of(ConditionTest.State(ToyCondition.Broken)),
                        new[] { Block.Send(BinId.B) },
                        new[] { Block.Stamp(), Block.Send(BinId.B) }),
                }));
        l.starterProgramJson = buggy.ToJson();
        l.targetBlockCount = 10;

        l.intro = "Dedemin kalite programı burada ama bozuk oyuncaklar müşteriye gidiyordu! " +
                  "Akış şemasıyla karşılaştır: hangi soru önce sorulmalı?";
        l.introAction = "";
        l.success = "Bozuk oyuncaklar artık kaçamıyor! Kalite Odası çalışıyor!";
        l.hints = new[]
        {
            "Adım adım çalıştır. Bozuk ve boyasız araba hangi soruya 'evet' diyor?",
            "Parlayan bloklara bak. Akış şemasında ilk soru 'Bozuk mu?'. Programda ilk soru ne? Bozuklar hangi kutuya gidiyor?",
            "Dıştaki eğer 'bozuk mu?' sorsun, içine Gönder → C gelsin. İçteki eğer 'boyasız mı?' sorsun; boya, damga ve Gönder → A onun içine gitsin.",
        };
        l.hintBlock = BlockType.IfElse;
        l.flowchart = Master2Flowchart();
    }

    // "?Soru|evet dalı": karar kutusu (eşkenar dörtgen), evet sağa, hayır aşağı.
    static List<string> Master2Flowchart() => new()
    {
        "Başla",
        "Oyuncağı al",
        "?Bozuk mu?|C'ye gönder",
        "?Boyasız mı?|Kırmızıya boya, damga vur, A'ya gönder",
        "Damga vur, B'ye gönder",
        "Bitti",
    };

    static void Master2FlowchartUpgrade(LevelData l)
    {
        // Eski düz metin şemayı yeni şekilli biçime çevirir (diğer metinlere dokunmaz).
        if (l.flowchart.Exists(x => x.StartsWith("?"))) return;
        l.flowchart = Master2Flowchart();
        EditorUtility.SetDirty(l);
    }

    static void Quiz2(ChapterData c)
    {
        c.quizHandOver = "Kalite Odası'nda öğrendiklerimi de not aldım. Doğru cevapları işaretler misin?";
        c.quiz = new List<QuizQuestion>
        {
            new()
            {
                prompt = "\"Yağmur yağıyorsa şemsiye al, yağmıyorsa alma.\" Duruma göre verilen bu karara ne denir?",
                options = new List<string> { "Oyuncak", "Kutu", "Koşul", "Damga" },
                correct = 2,
                explanations = new List<string>
                {
                    "Oyuncak fabrikanın ürettiği şey. Duruma göre karar vermeye koşul diyoruz.",
                    "Kutu oyuncakların gittiği yer. Duruma göre karar vermeye koşul diyoruz.",
                    "Evet! 'Eğer … ise' ile duruma göre karar vermeye koşul diyoruz.",
                    "Damga sağlam oyuncaklara vurulan işaret. Duruma göre karar vermeye koşul diyoruz.",
                },
            },
            new()
            {
                prompt = "Programda şu yazıyor: eğer kırmızı mı? VE araba mı? ise A'ya gönder, değilse B'ye gönder. " +
                         "Kırmızı bir top hangi kutuya gider?",
                options = new List<string> { "A", "B", "C", "Hiçbir kutuya" },
                correct = 1,
                explanations = new List<string>
                {
                    "VE'de iki cevap da 'evet' olmalı. Top kırmızı ama araba değil, o yüzden B'ye gider.",
                    "Doğru! Top araba olmadığı için VE 'hayır' der, değilse kısmı çalışır.",
                    "Programda C kutusu yok. Top araba olmadığı için değilse kısmı çalışır, B'ye gider.",
                    "Değilse kısmında Gönder → B var. Top araba olmadığı için B'ye gider.",
                },
            },
            new()
            {
                prompt = "Aynı programda VE yerine VEYA yazsaydı kırmızı top hangi kutuya giderdi?",
                options = new List<string> { "A", "B", "C", "Hiçbir kutuya" },
                correct = 0,
                explanations = new List<string>
                {
                    "Evet! VEYA'da bir cevabın 'evet' olması yeter. Top kırmızı, o yüzden A'ya gider.",
                    "VEYA'da bir cevap 'evet' derse yeter. Top kırmızı, A'ya gider.",
                    "Programda C kutusu yok. VEYA'da top kırmızı olduğu için A'ya gider.",
                    "Her oyuncak bir kutuya gider. VEYA'da top kırmızı olduğu için A'ya gider.",
                },
            },
            new()
            {
                prompt = "Bozuk oyuncakların hiç boyanmadan C'ye gitmesini istiyoruz. Hangi soru önce sorulmalı?",
                options = new List<string> { "Boyasız mı?", "Kırmızı mı?", "Fark etmez", "Bozuk mu?" },
                correct = 3,
                explanations = new List<string>
                {
                    "Önce 'boyasız mı?' sorulursa bozuk ama boyasız oyuncak boyanıp gönderilir. Önce 'bozuk mu?' sorulmalı.",
                    "'Kırmızı mı?' sorusu bozuk oyuncakları yakalamaz. Önce 'bozuk mu?' sorulmalı.",
                    "Fark eder! Koşulların sırası sonucu değiştirir. Önce 'bozuk mu?' sorulmalı.",
                    "Doğru! Bozuk oyuncak en başta yakalanırsa başka bir işe karışmaz.",
                },
            },
        };
    }

    // =====================================================================
    // Bölüm 3 · Seri Üretim Odası: Döngüler (Docs/GameDesign.md)
    // Bandın başında hazne var; aşama 2 ve Usta iki turlu (program iki farklı bantla çalışır).
    // =====================================================================

    public static ChapterData BuildChapter3(bool overwrite = false)
    {
        EnsureFolder(LevelDir);
        EnsureFolder(ChapterDir);

        LevelData a1 = Level("3-1-A1", overwrite, Ch3Stage1);
        LevelData a2 = Level("3-1-A2", overwrite, Ch3Stage2);
        LevelData master = Level("3-U", overwrite, Master3);

        var chapter = AssetDatabase.LoadAssetAtPath<ChapterData>(Chapter3Path);
        bool create = chapter == null;
        if (create) chapter = ScriptableObject.CreateInstance<ChapterData>();
        if (create || overwrite)
        {
            chapter.id = "3";
            chapter.chapterName = "Bölüm 3";
            chapter.roomName = "Seri Üretim Odası";
            chapter.topic = "Döngüler";
            chapter.outcomes = new List<string>
            {
                "Tekrar eden adımları tanır.",
                "Sayılı ve koşullu döngü kullanır.",
                "Döngünün içinde koşul kullanır.",
                "Döngülü ve döngüsüz çözümü karşılaştırır.",
            };
            chapter.videoFile = "bolum3.mp4";
            chapter.levels = new List<LevelData> { a1, a2, master };
            chapter.reflectionQuestion = "";
            chapter.completeMessage = "Seri Üretim Odası da çalışıyor! Sipariş ne kadar büyük olursa olsun makine yorulmaz.";
            Quiz3(chapter);
        }
        else if (QuizOutdated(chapter)) Quiz3(chapter);
        if (create) AssetDatabase.CreateAsset(chapter, Chapter3Path);
        EditorUtility.SetDirty(chapter);
        AssetDatabase.SaveAssets();
        return chapter;
    }

    static BeltRound Round(List<ToySpec> belt, params BinGoal[] goals) => new() { belt = belt, goal = new TaskGoal(goals) };

    // Aşama 1: sayılı döngü. 6 ham plastik → 6 mavi top, A.
    static void Ch3Stage1(LevelData l)
    {
        l.stageName = "Aşama 1";
        l.isMaster = false;
        l.cardTitle = "Bugünün işi";
        l.cardText = "6 ham plastik geliyor, hepsi mavi top olup A'ya gidecek. " +
                     "Aynı dört adımı 6 kez yazmak yerine makineye tekrarlat!";
        l.belt = Raw(6);
        l.goal = new TaskGoal(new BinGoal(BinId.A, ToyType.Ball, ToyColor.Blue, 6));
        l.rounds = new List<BeltRound>();
        l.shuffleBelt = false;
        l.palette = new List<BlockType>
            { BlockType.Start, BlockType.Take, BlockType.Mold, BlockType.Paint, BlockType.Send, BlockType.Repeat };
        l.conditionOptions = new List<ConditionTest>();
        l.allowLogic = false;
        l.starterProgramJson = "";
        l.targetBlockCount = 6; // Başla + Tekrarla { Al, Kalıba dök, Boya, Gönder }
        l.intro = "Burası Seri Üretim Odası! Kasabadan büyük bir sipariş geldi. " +
                  "Bandın başındaki hazne malzemeleri sırayla banda bırakıyor.";
        l.introAction = "Aynı adımları tekrar tekrar yazmak yerine Tekrarla bloğunu kullan. Kaç kez olacağını çipten seç.";
        l.success = "6 top, tek döngü! Döngüsüz yazsaydık 24 blok gerekirdi. Peki ya kaç malzeme geleceğini bilmiyorsak?";
        l.hints = new[]
        {
            "Her malzeme için hangi adımlar tekrarlanıyor? Al, kalıba dök, boya, gönder.",
            "Parlayan blok 'Tekrarla'. Tekrarlanacak adımları içine koy, çipten '6 kez'i seç.",
            "Başla → Tekrarla: 6 kez { Al → Kalıba dök: top → Boya: mavi → Gönder → A }.",
        };
        l.hintBlock = BlockType.Repeat;
        l.flowchart = new List<string>();
    }

    // Aşama 2: koşullu döngü. İki tur (4 ve 7 malzeme): sabit sayı turlardan birinde yanlış çıkar.
    static void Ch3Stage2(LevelData l)
    {
        l.stageName = "Aşama 2";
        l.isMaster = false;
        l.cardTitle = "Bugünün işi";
        l.cardText = "İki sipariş geliyor: önce 4, sonra 7 malzeme. Hepsi kırmızı araba olup B'ye gidecek. " +
                     "Aynı program iki siparişte de doğru çalışmalı!";
        l.belt = Raw(4);
        l.goal = new TaskGoal(new BinGoal(BinId.B, ToyType.Car, ToyColor.Red, 4));
        l.rounds = new List<BeltRound>
        {
            Round(Raw(4), new BinGoal(BinId.B, ToyType.Car, ToyColor.Red, 4)),
            Round(Raw(7), new BinGoal(BinId.B, ToyType.Car, ToyColor.Red, 7)),
        };
        l.shuffleBelt = false;
        l.palette = new List<BlockType>
        {
            BlockType.Start, BlockType.Take, BlockType.Mold, BlockType.Paint, BlockType.Send,
            BlockType.Repeat, BlockType.RepeatUntilEmpty,
        };
        l.conditionOptions = new List<ConditionTest>();
        l.allowLogic = false;
        l.starterProgramJson = "";
        l.targetBlockCount = 6;
        l.intro = "Bu sefer makine kaç malzeme geleceğini önceden bilmiyor. Aynı program iki siparişte çalışacak.";
        l.introAction = "'Bant boşalana kadar tekrarla' bloğu, bantta malzeme kaldıkça döner.";
        l.success = "İki sipariş de tamam! 'Bant boşalana kadar' kaç malzeme gelirse gelsin çalışır. Şimdi Usta Görevi!";
        l.hints = new[]
        {
            "'4 kez' yazarsan ikinci siparişte 3 malzeme kalır. '7 kez' yazarsan ilk siparişte bant biter. Ne yapmalı?",
            "Parlayan blok 'Bant boşalana kadar tekrarla'. Sayı sormaz, bant bitince durur.",
            "Başla → Bant boşalana kadar tekrarla { Al → Kalıba dök: araba → Boya: kırmızı → Gönder → B }.",
        };
        l.hintBlock = BlockType.RepeatUntilEmpty;
        l.flowchart = new List<string>();
    }

    // Usta Görevi 3, Karışık Bant: iki tur, hazır oyuncaklar karışık sırada.
    // Hata 1: "Al" döngünün dışında (bant hiç azalmıyor). Hata 2: önce "kırmızı mı?" soruluyor (bozuk kırmızı A'ya kaçıyor).
    static void Master3(LevelData l)
    {
        l.stageName = "Usta";
        l.isMaster = true;
        l.cardTitle = "Usta Görevi: Karışık Bant";
        l.cardText = "Kural: bozuklar C'ye, kırmızılar A'ya, diğerleri B'ye. İki sipariş gelecek. " +
                     "Dedemin programında iki hata var!";
        var r1 = new List<ToySpec>
        {
            T(ToyType.Car, ToyColor.Red), T(ToyType.Duck, ToyColor.Blue), T(ToyType.Ball, ToyColor.Red, ToyCondition.Broken),
            T(ToyType.Car, ToyColor.Green), T(ToyType.Duck, ToyColor.Red),
        };
        var r2 = new List<ToySpec>
        {
            T(ToyType.Duck, ToyColor.Green, ToyCondition.Broken), T(ToyType.Ball, ToyColor.Red), T(ToyType.Car, ToyColor.Blue),
            T(ToyType.Car, ToyColor.Red, ToyCondition.Broken), T(ToyType.Ball, ToyColor.Green), T(ToyType.Duck, ToyColor.Red),
            T(ToyType.Ball, ToyColor.Blue),
        };
        l.rounds = new List<BeltRound> { SortedRound(r1), SortedRound(r2) };
        l.belt = r1;
        l.goal = l.rounds[0].goal;
        l.shuffleBelt = true;
        l.palette = new List<BlockType>
            { BlockType.Start, BlockType.Take, BlockType.RepeatUntilEmpty, BlockType.IfElse, BlockType.Send };
        l.conditionOptions = new List<ConditionTest>
        {
            ConditionTest.State(ToyCondition.Broken), ConditionTest.Color(ToyColor.Red),
            ConditionTest.Color(ToyColor.Green), ConditionTest.Color(ToyColor.Blue),
        };
        l.allowLogic = false;

        var buggy = new BlockProgram(
            Block.Start(),
            Block.Take(),
            Block.RepeatUntilEmpty(
                Block.If(Condition.Of(ConditionTest.Color(ToyColor.Red)),
                    new[] { Block.Send(BinId.A) },
                    new[]
                    {
                        Block.If(Condition.Of(ConditionTest.State(ToyCondition.Broken)),
                            new[] { Block.Send(BinId.C) },
                            new[] { Block.Send(BinId.B) }),
                    })));
        l.starterProgramJson = buggy.ToJson();
        l.targetBlockCount = 8;

        l.intro = "Dedemin seri üretim programı burada ama bant hep takılıyordu! " +
                  "Akış şemasıyla karşılaştır: döngünün her turunda ne yapılmalı, hangi soru önce sorulmalı?";
        l.introAction = "";
        l.success = "İki sipariş de kusursuz! Döngü her oyuncağı aldı, koşullar doğru kutuyu seçti.";
        l.hints = new[]
        {
            "Adım adım çalıştır. Döngünün ikinci turunda masaya yeni oyuncak geliyor mu?",
            "Parlayan blok döngünün dışında. Her turda yeni oyuncak alınmalı. Sonra akış şemasına bak: ilk soru ne?",
            "'Al'ı döngünün içine, en üste taşı. Dıştaki eğer 'bozuk mu?' sorsun, C'ye göndersin; içteki eğer 'kırmızı mı?' sorsun, A'ya göndersin.",
        };
        l.hintBlock = BlockType.Take;
        l.flowchart = new List<string>
        {
            "Başla",
            "Oyuncağı al",
            "?Bozuk mu?|C'ye gönder",
            "?Kırmızı mı?|A'ya gönder",
            "B'ye gönder",
            "Bant boşalana kadar başa dön",
            "Bitti",
        };
    }

    // Usta 3 kuralı: bozuk → C, kırmızı → A, diğerleri → B.
    static BeltRound SortedRound(List<ToySpec> belt)
    {
        var goals = new List<BinGoal>();
        foreach (ToySpec t in belt)
        {
            BinId bin = t.condition == ToyCondition.Broken ? BinId.C : t.color == ToyColor.Red ? BinId.A : BinId.B;
            goals.Add(new BinGoal(bin, t.type, t.color, 1, t.condition));
        }
        return Round(belt, goals.ToArray());
    }

    static void Quiz3(ChapterData c)
    {
        c.quizHandOver = "Seri Üretim Odası'nda öğrendiklerimi de yazdım. Doğru cevapları işaretler misin?";
        c.quiz = new List<QuizQuestion>
        {
            new()
            {
                prompt = "Merdiven çıkarken 'bir basamak çık' adımını tekrar tekrar yaparız. " +
                         "Programda adımları tekrar tekrar yaptırmaya ne denir?",
                options = new List<string> { "Koşul", "Döngü", "Sıralama", "Damga" },
                correct = 1,
                explanations = new List<string>
                {
                    "Koşul duruma göre karar verir. Adımları tekrar tekrar yaptırmaya döngü diyoruz.",
                    "Evet! Tekrarla blokları birer döngüdür.",
                    "Sıralama adımların hangi sırayla yapılacağıdır. Tekrar tekrar yaptırmaya döngü diyoruz.",
                    "Damga sağlam oyuncaklara vurulan işaret. Tekrar tekrar yaptırmaya döngü diyoruz.",
                },
            },
            new()
            {
                prompt = "Bantta 5 ham plastik var. Program: Başla → Tekrarla: 3 kez { Al → Kalıba dök: top → Gönder → A }. " +
                         "Program bitince A kutusunda kaç top olur?",
                options = new List<string> { "1", "2", "3", "5" },
                correct = 2,
                explanations = new List<string>
                {
                    "Döngü bir kez değil, 3 kez döner. Her turda bir top A'ya gider: 3 top.",
                    "Döngü 3 kez döner, her turda bir top: 3 top.",
                    "Doğru! 3 tur, her turda bir top. Bantta 2 malzeme kalır.",
                    "Döngü 3 kez döner, 5 değil. A'da 3 top olur, bantta 2 malzeme kalır.",
                },
            },
            new()
            {
                prompt = "Bir gün 4, ertesi gün 9 malzeme geliyor. Her gün aynı program çalışacak. Hangi döngü doğru?",
                options = new List<string>
                {
                    "Bant boşalana kadar tekrarla", "Tekrarla: 4 kez", "Tekrarla: 9 kez", "Döngü gerekmez",
                },
                correct = 0,
                explanations = new List<string>
                {
                    "Evet! Kaç malzeme geleceğini bilmiyorsak bant bitene kadar döneriz.",
                    "4 kez, 9 malzemeli günde 5 malzemeyi bantta bırakır.",
                    "9 kez, 4 malzemeli günde bant bitince 'alınacak malzeme kalmadı' hatası verir.",
                    "Döngüsüz her malzemeyi ayrı yazmak gerekir; sayı değişince program da bozulur.",
                },
            },
            new()
            {
                prompt = "Bu programda ne yanlış? Başla → Al → Bant boşalana kadar tekrarla { Kalıba dök: top → Gönder → A }",
                options = new List<string>
                {
                    "Gönder bloğu yanlış kutuda", "Kalıba dök gereksiz", "Döngüye sayı yazılmamış", "'Al' döngünün dışında kalmış",
                },
                correct = 3,
                explanations = new List<string>
                {
                    "Kutuda sorun yok. Asıl sorun: 'Al' döngünün dışında, her turda yeni malzeme alınmıyor.",
                    "Kalıba dökmeden top olmaz. Asıl sorun: 'Al' döngünün dışında.",
                    "'Bant boşalana kadar' sayı istemez. Asıl sorun: 'Al' döngünün dışında.",
                    "Doğru! 'Al' bir kez çalışır, bant hiç azalmaz. 'Al' döngünün içine girmeli.",
                },
            },
        };
    }

    // =====================================================================
    // Bölüm 4 · Paket ve Sevkiyat Odası: Değişkenler (tek sayaç)
    // A'nın üstünde açık paket kutusu; "Kutuyu kapat" kutuyu kapatıp kenara dizer.
    // Usta Görevi bitince kapanan kutular kamyonla kasabaya gider (kursun finali).
    // =====================================================================

    public static ChapterData BuildChapter4(bool overwrite = false)
    {
        EnsureFolder(LevelDir);
        EnsureFolder(ChapterDir);

        // Eski sürüm ("Sayacı sıfırla" bloklu) varsa yeni "sayaç = ___ olsun" sürümüyle baştan üret.
        var oldA2 = AssetDatabase.LoadAssetAtPath<LevelData>(LevelDir + "/4-1-A2.asset");
        if (oldA2 != null && oldA2.palette.Contains(BlockType.ResetCounter)) overwrite = true;

        LevelData a1 = Level("4-1-A1", overwrite, Ch4Stage1);
        LevelData a2 = Level("4-1-A2", overwrite, Ch4Stage2);
        LevelData master = Level("4-U", overwrite, Master4);

        var chapter = AssetDatabase.LoadAssetAtPath<ChapterData>(Chapter4Path);
        bool create = chapter == null;
        if (create) chapter = ScriptableObject.CreateInstance<ChapterData>();
        if (create || overwrite)
        {
            chapter.id = "4";
            chapter.chapterName = "Bölüm 4";
            chapter.roomName = "Paket ve Sevkiyat Odası";
            chapter.topic = "Değişkenler";
            chapter.outcomes = new List<string>
            {
                "Değişkenin bir değeri aklında tuttuğunu açıklar.",
                "Değişkene değer verir ve değerini artırır.",
                "Değişkenin değerine göre karar verir.",
                "Değişkeni döngü ve koşulla birlikte kullanır.",
            };
            chapter.videoFile = "bolum4.mp4";
            chapter.levels = new List<LevelData> { a1, a2, master };
            chapter.reflectionQuestion = ""; // yansıtma şimdilik yok (hocaya sorulacak)
            chapter.completeMessage = "Kamyon yola çıktı! Dedemin fabrikası yeniden çalışıyor: sıra, koşul, döngü ve sayaç. " +
                                      "Hepsini sen programladın. Kasabadaki çocuklar oyuncaklarına kavuşacak. Teşekkürler, usta!";
            Quiz4(chapter);
        }
        else if (QuizOutdated(chapter)) Quiz4(chapter);
        if (create) AssetDatabase.CreateAsset(chapter, Chapter4Path);
        EditorUtility.SetDirty(chapter);
        AssetDatabase.SaveAssets();
        return chapter;
    }

    // Hepsi A'ya: her oyuncak için bir hedef.
    static TaskGoal AllToA(List<ToySpec> belt)
    {
        var goal = new TaskGoal();
        foreach (ToySpec t in belt) goal.bins.Add(new BinGoal(BinId.A, t.type, t.color, 1, t.condition));
        return goal;
    }

    static List<ConditionTest> CounterChoices() => new()
    {
        ConditionTest.Counter(CompareOp.Equal, 2), ConditionTest.Counter(CompareOp.Equal, 3), ConditionTest.Counter(CompareOp.Equal, 4),
    };

    // Aşama 1 · Saymak: 5 oyuncak A'ya, sayaç her oyuncakta 1 artar, sonunda 5.
    static void Ch4Stage1(LevelData l)
    {
        l.stageName = "Aşama 1";
        l.isMaster = false;
        l.cardTitle = "Bugünün işi";
        l.cardText = "5 oyuncak paket kutusuna (A) gidecek. Makine her oyuncakta sayacı 1 artırsın: " +
                     "iş bitince sayaç 5'i göstermeli.";
        l.belt = new List<ToySpec>
        {
            T(ToyType.Duck, ToyColor.Red), T(ToyType.Ball, ToyColor.Blue), T(ToyType.Car, ToyColor.Green),
            T(ToyType.Duck, ToyColor.Blue), T(ToyType.Ball, ToyColor.Red),
        };
        l.goal = AllToA(l.belt);
        l.goal.counter = 5;
        l.rounds = new List<BeltRound>();
        l.shuffleBelt = false;
        l.palette = new List<BlockType>
            { BlockType.Start, BlockType.SetCounter, BlockType.Take, BlockType.Send, BlockType.RepeatUntilEmpty, BlockType.Increment };
        l.conditionOptions = new List<ConditionTest>();
        l.allowLogic = false;
        l.starterProgramJson = "";
        l.targetBlockCount = 6; // Başla, sayaç = 0 olsun, Bant boşalana kadar { Al, Gönder → A, Sayacı artır }
        l.intro = "Son oda: Paket ve Sevkiyat Odası! Kapıda kamyon bekliyor. Oyuncaklar 3'lü kutulara konacak " +
                  "ama dedemin paketleme makinesi kutuya kaç oyuncak koyduğunu aklında tutamıyor.";
        l.introAction = "Makinenin aklında bir sayı tutması lazım. Buna değişken denir, bizimkinin adı sayaç! Kutunun üstündeki tabelada görünüyor. " +
                        "'sayaç = ___ olsun' bloğunda sayıyı sen yazarsın, 'Sayacı artır' sayıya 1 ekler.";
        l.success = "Sayaç 5! Makine her oyuncağı saydı. Sayaç bir değişken: içinde bir sayı saklıyor ve bu sayı değişebiliyor.";
        l.hints = new[]
        {
            "Her oyuncak kutuya girince sayaç kaç artmalı? Adım adım çalıştırıp tabelayı izle.",
            "Parlayan blok 'Sayacı artır'. Onu döngünün içine, Gönder'in arkasına koy.",
            "Başla → sayaç = 0 olsun → Bant boşalana kadar tekrarla { Al → Gönder → A → Sayacı artır }.",
        };
        l.hintBlock = BlockType.Increment;
        l.flowchart = new List<string>();
    }

    // Aşama 2 · 3'lü kutular: 6 oyuncak, 2 kutu. Sayaç 3 olunca kutuyu kapat, sayacı sıfırla.
    static void Ch4Stage2(LevelData l)
    {
        l.stageName = "Aşama 2";
        l.isMaster = false;
        l.cardTitle = "Bugünün işi";
        l.cardText = "6 oyuncak geliyor. Her kutuya 3 oyuncak girecek: sayaç 3 olunca kutuyu kapat. " +
                     "İki kutu da kapanmalı!";
        l.belt = new List<ToySpec>
        {
            T(ToyType.Car, ToyColor.Red), T(ToyType.Car, ToyColor.Blue), T(ToyType.Duck, ToyColor.Green),
            T(ToyType.Ball, ToyColor.Red), T(ToyType.Duck, ToyColor.Blue), T(ToyType.Ball, ToyColor.Green),
        };
        l.goal = AllToA(l.belt);
        l.goal.closedBoxes = 2;
        l.goal.boxSize = 3;
        l.rounds = new List<BeltRound>();
        l.shuffleBelt = false;
        l.palette = new List<BlockType>
        {
            BlockType.Start, BlockType.Take, BlockType.Send, BlockType.RepeatUntilEmpty,
            BlockType.SetCounter, BlockType.Increment, BlockType.If, BlockType.CloseBox,
        };
        l.conditionOptions = CounterChoices();
        l.allowLogic = false;
        l.starterProgramJson = "";
        l.targetBlockCount = 8; // Başla, döngü, Al, Gönder, Artır, Eğer, Kapat, sayaç = 0 olsun
        l.intro = "Şimdi 3'lü kutular! Makine sayaca bakıp karar verecek: 'sayaç = 3 mü?'";
        l.introAction = "Kutu kapanınca yeni boş kutu gelir. Yeni kutuyu baştan saymak için sayaca yeniden 0 ver: 'sayaç = 0 olsun'.";
        l.success = "İki kutu, üçer oyuncak! Sayaç her kutuda 0'dan başladı. Şimdi Usta Görevi: Sevkiyat!";
        l.hints = new[]
        {
            "Birinci kutu kapanınca sayaç kaç olmalı? Yeni kutu için sayaç 0'dan başlamazsa ne olur?",
            "Parlayan blok 'sayaç = ___ olsun'. Kutucuğa 0 yaz, 'Eğer sayaç = 3 mü?' bloğunun içine, 'Kutuyu kapat'ın arkasına koy.",
            "Başla → Bant boşalana kadar { Al → Gönder → A → Sayacı artır → Eğer sayaç = 3 mü? ise { Kutuyu kapat → sayaç = 0 olsun } }.",
        };
        l.hintBlock = BlockType.SetCounter;
        l.flowchart = new List<string>();
    }

    // Usta Görevi 4, Sevkiyat: 8 oyuncak (2'si bozuk). Bozuklar C'ye, sağlamlar A'daki 3'lü kutulara.
    // Hata 1: "Sayacı artır" bozuklar için de çalışıyor (kutu 3 dolmadan kapanır).
    // Hata 2: "sayaç = 0 olsun" yalnızca başta bir kez çalışıyor (ikinci kutu hiç kapanmaz).
    // Bant sabit sırada: ikinci oyuncak bozuk, böylece 1. hata her seferinde görünür.
    static void Master4(LevelData l)
    {
        l.stageName = "Usta";
        l.isMaster = true;
        l.cardTitle = "Usta Görevi: Sevkiyat";
        l.cardText = "Kural: bozuklar C'ye, sağlamlar A'daki 3'lü kutulara. İki kutu kapanınca kamyon yola çıkacak. " +
                     "Dedemin programında iki hata var!";
        l.belt = new List<ToySpec>
        {
            T(ToyType.Car, ToyColor.Red), T(ToyType.Duck, ToyColor.Blue, ToyCondition.Broken), T(ToyType.Ball, ToyColor.Green),
            T(ToyType.Duck, ToyColor.Red), T(ToyType.Car, ToyColor.Green, ToyCondition.Broken), T(ToyType.Ball, ToyColor.Blue),
            T(ToyType.Car, ToyColor.Blue), T(ToyType.Duck, ToyColor.Green),
        };
        var goal = new TaskGoal { closedBoxes = 2, boxSize = 3 };
        foreach (ToySpec t in l.belt)
            goal.bins.Add(new BinGoal(t.condition == ToyCondition.Broken ? BinId.C : BinId.A, t.type, t.color, 1, t.condition));
        l.goal = goal;
        l.rounds = new List<BeltRound>();
        l.shuffleBelt = false;
        l.palette = new List<BlockType>
        {
            BlockType.Start, BlockType.Take, BlockType.RepeatUntilEmpty, BlockType.IfElse, BlockType.If, BlockType.Send,
            BlockType.Increment, BlockType.SetCounter, BlockType.CloseBox,
        };
        var options = new List<ConditionTest> { ConditionTest.State(ToyCondition.Broken) };
        options.AddRange(CounterChoices());
        l.conditionOptions = options;
        l.allowLogic = false;

        var buggy = new BlockProgram(
            Block.Start(),
            Block.SetCounter(0),
            Block.RepeatUntilEmpty(
                Block.Take(),
                Block.Increment(),
                Block.If(Condition.Of(ConditionTest.State(ToyCondition.Broken)),
                    new[] { Block.Send(BinId.C) },
                    new[] { Block.Send(BinId.A) }),
                Block.If(Condition.Of(ConditionTest.Counter(CompareOp.Equal, 3)),
                    new[] { Block.CloseBox() })));
        l.starterProgramJson = buggy.ToJson();
        l.targetBlockCount = 10;

        l.intro = "Dedemin sevkiyat programı burada ama kutular hep yanlış kapanıyordu! " +
                  "Akış şemasıyla karşılaştır: sayaç ne zaman artmalı, ne zaman yeniden 0 olmalı?";
        l.introAction = "";
        l.success = "İki kutu da tam üç oyuncakla kapandı! Kamyon yükleniyor...";
        l.hints = new[]
        {
            "Adım adım çalıştır ve tabelayı izle. Bozuk oyuncak C'ye giderken sayaç artıyor mu? Artmalı mı?",
            "Parlayan blok 'Sayacı artır': yalnızca sağlam oyuncakta çalışmalı. 'sayaç = 0 olsun' da yanlış yerde: her kutu kapanınca çalışmalı.",
            "'Sayacı artır'ı değilse kısmına, 'Gönder → A'nın arkasına taşı. 'sayaç = 0 olsun'u 'Kutuyu kapat'ın arkasına taşı.",
        };
        l.hintBlock = BlockType.Increment;
        l.flowchart = new List<string>
        {
            "Başla",
            "Oyuncağı al",
            "?Bozuk mu?|C'ye gönder",
            "A'ya gönder, sayacı artır",
            "?Sayaç = 3 mü?|Kutuyu kapat, sayaç = 0 olsun",
            "Bant boşalana kadar başa dön",
            "Bitti",
        };
    }

    static void Quiz4(ChapterData c)
    {
        c.quizHandOver = "Son notlarım! Paket ve Sevkiyat Odası'nda öğrendiklerimi yazdım. Doğru cevapları işaretler misin?";
        c.quiz = new List<QuizQuestion>
        {
            new()
            {
                prompt = "Oyun oynarken skorun her puanda artar ve aklında tutulur. " +
                         "Programda bir değeri aklında tutan ve değişebilen şeye ne denir?",
                options = new List<string> { "Döngü", "Değişken", "Koşul", "Akış şeması" },
                correct = 1,
                explanations = new List<string>
                {
                    "Döngü adımları tekrarlar. Bir değeri aklında tutan şeye değişken diyoruz.",
                    "Evet! Sayaç da bir değişken: içinde bir sayı saklar.",
                    "Koşul karar verir. Bir değeri aklında tutan şeye değişken diyoruz.",
                    "Akış şeması programın çizimidir. Bir değeri aklında tutan şeye değişken diyoruz.",
                },
            },
            new()
            {
                prompt = "Program: Başla → sayaç = 0 olsun → Tekrarla: 4 kez { Sayacı artır }. Program bitince sayaç kaç olur?",
                options = new List<string> { "0", "1", "4", "5" },
                correct = 2,
                explanations = new List<string>
                {
                    "Sayaç 0'dan başlar ama döngü onu 4 kez artırır: 4.",
                    "Döngü bir kez değil 4 kez döner, her turda 1 ekler: 4.",
                    "Doğru! 0'dan başlar, 4 kez 1 eklenir: 4.",
                    "Sayaç önce 0 olur, sonra 4 kez artar: 4, 5 değil.",
                },
            },
            new()
            {
                prompt = "Sayaç 3 olunca kutu kapanıyor. Birinci kutu doğru kapanıyor ama ikinci kutu hiç kapanmıyor. Ne unutulmuş?",
                options = new List<string>
                {
                    "Kutu kapanınca 'sayaç = 0 olsun' demek", "Sayacı artırmak", "Kutuyu kapatmak", "Oyuncağı almak",
                },
                correct = 0,
                explanations = new List<string>
                {
                    "Evet! Sayaç yeniden 0 olmazsa 4, 5, 6 diye gider; bir daha hiç 3 olmaz.",
                    "Sayaç artıyor, yoksa birinci kutu da kapanmazdı. Sorun: kutu kapanınca sayaç yeniden 0 olmuyor.",
                    "Birinci kutu kapandığına göre Kutuyu kapat bloğu var. Sorun: sayaç yeniden 0 olmuyor.",
                    "Oyuncaklar kutuya giriyor, alınıyorlar demek. Sorun: sayaç yeniden 0 olmuyor.",
                },
            },
            new()
            {
                prompt = "Program sırayla şunları yapıyor: sayaç = 5 olsun → Sayacı artır → Sayacı artır. Sayaç kaç olur?",
                options = new List<string> { "2", "5", "6", "7" },
                correct = 3,
                explanations = new List<string>
                {
                    "Sayaç 0'dan değil 5'ten başlıyor: 5, sonra 6, sonra 7.",
                    "5 başlangıç değeri; iki kez artınca 7 olur.",
                    "Sayaç iki kez artıyor, bir kez değil: 5 → 6 → 7.",
                    "Doğru! Önce 5 olur, iki kez 1 eklenince 7.",
                },
            },
        };
    }

    // ---- Yardımcılar ----

    static LevelData Level(string id, bool overwrite, System.Action<LevelData> fill)
    {
        string path = $"{LevelDir}/{id}.asset";
        var level = AssetDatabase.LoadAssetAtPath<LevelData>(path);
        bool create = level == null;
        if (create) level = ScriptableObject.CreateInstance<LevelData>();
        if (create || overwrite)
        {
            level.id = id;
            level.stepLimit = 500;
            level.repeatForEachToy = false;
            fill(level);
        }
        if (create) AssetDatabase.CreateAsset(level, path);
        EditorUtility.SetDirty(level);
        return level;
    }

    static List<ToySpec> Raw(int n)
    {
        var list = new List<ToySpec>();
        for (int i = 0; i < n; i++) list.Add(ToySpec.Raw);
        return list;
    }

    static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = System.IO.Path.GetDirectoryName(path).Replace('\\', '/');
        EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, System.IO.Path.GetFileName(path));
    }
}
#endif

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

    [MenuItem("Bant Ustası/Araçlar/Bölüm 1 verisini sıfırla (üzerine yaz)", false, 100)]
    public static void ResetChapter1()
    {
        if (!EditorUtility.DisplayDialog("Bant Ustası",
                "Bölüm 1'in görev dosyaları baştan üretilecek. Inspector'dan yaptığın metin değişiklikleri silinir.",
                "Sıfırla", "Vazgeç")) return;
        BuildChapter1(overwrite: true);
    }

    [MenuItem("Bant Ustası/Araçlar/Eksik bölüm verilerini tamamla", false, 99)]
    public static void FillMissing()
    {
        BuildChapter1();
        Debug.Log("Bölüm 1 verisi tamamlandı (var olan metinlere dokunulmadı).");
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
        if (create || overwrite || chapter.quiz == null || chapter.quiz.Count == 0) Quiz1(chapter);
        if (create) AssetDatabase.CreateAsset(chapter, Chapter1Path);
        EditorUtility.SetDirty(chapter);
        AssetDatabase.SaveAssets();
        return chapter;
    }

    // ---- Test: Defne'nin "Makine Notlarım" kâğıdı ----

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
                options = new List<string> { "Algoritma", "Makine", "Oyuncak" },
                correct = 0,
                explanations = new List<string>
                {
                    "Evet! Bir işi yapmak için sıralanmış adımlara algoritma diyoruz.",
                    "Makine işi yapan şey. Adımların sıralı listesine algoritma diyoruz.",
                    "Oyuncak fabrikanın ürettiği şey. Sıralı adımlara algoritma diyoruz.",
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
                },
                correct = 1,
                explanations = new List<string>
                {
                    "Tam tersi! Bant ham plastik getirir, makinelerden geçince oyuncak olur.",
                    "Doğru! Girdi ham plastik, çıktı oyuncak.",
                    "Boyayı makine kullanır. Girdi ham plastik, çıktı oyuncak.",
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
                    "Boya makinesi durur, çünkü ham plastik boyanamaz",
                },
                correct = 2,
                explanations = new List<string>
                {
                    "Sıra yanlış olunca öyle olmuyor. Boya kalıptan önce gelmiş, ham plastik boyanamaz.",
                    "Program oraya kadar gelemiyor. Boya adımında durur, çünkü ham plastik boyanamaz.",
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
                },
                correct = 1,
                explanations = new List<string>
                {
                    "Şemada önce kalıba dökme var, sonra boya. Bu programda boya önce gelmiş.",
                    "Doğru! Şemadaki adımlar aynı sırayla.",
                    "Bu programda ördek boyanmadan gönderiliyor. Şemada boya, gönderden önce.",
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

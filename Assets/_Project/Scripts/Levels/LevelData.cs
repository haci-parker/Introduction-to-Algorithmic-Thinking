using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Bir görev aşamasının ya da Usta Görevi'nin verisi. Bütün metinler burada; koda yazılmaz.
/// Dosyalar Assets/_Project/Data/Levels altında. İlk sürümü LevelDataBuilder üretir;
/// sonra Inspector'dan düzenlenebilir (builder var olan dosyanın üzerine yazmaz).
/// </summary>
[CreateAssetMenu(menuName = "Bant Ustası/Görev (LevelData)", fileName = "Level")]
public class LevelData : ScriptableObject
{
    [Header("Kimlik")]
    public string id;                 // "1-1-A1", kayıt anahtarı
    public string stageName;          // aşama göstergesinde: "Aşama 1", "Usta"
    public bool isMaster;             // Usta Görevi: yıldızlı, Defne daha sessiz

    [Header("İş kartı")]
    public string cardTitle = "Bugünün işi";
    [TextArea(2, 5)] public string cardText;

    [Header("Fabrika")]
    public List<ToySpec> belt = new();
    public TaskGoal goal = new();
    public bool repeatForEachToy;     // program her oyuncak için baştan çalışır (şu an kullanılmıyor: döngüler Bölüm 3'te)
    [Tooltip("Bant her çalıştırmada karışık sırayla gelir (Bölüm 2: sıra bilinmez, koşul gerekir)")]
    public bool shuffleBelt;

    [Tooltip("Bölüm 3: program aynı görevde birkaç kez, farklı bantlarla çalışır. Boşsa tek tur (belt + goal).")]
    public List<BeltRound> rounds = new();

    public bool HasRounds => rounds != null && rounds.Count > 0;
    public int RoundCount => HasRounds ? rounds.Count : 1;

    /// <summary>Turun hedefi (turlu değilse goal).</summary>
    public TaskGoal GoalFor(int round) => HasRounds ? rounds[Mathf.Clamp(round, 0, rounds.Count - 1)].goal : goal;

    /// <summary>Banda konacak oyuncaklar; shuffleBelt açıksa her çağrıda karışık sırada.</summary>
    public List<ToySpec> BeltForRun(int round = 0)
    {
        var list = new List<ToySpec>(HasRounds ? rounds[Mathf.Clamp(round, 0, rounds.Count - 1)].belt : belt);
        if (!shuffleBelt) return list;
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
        return list;
    }
    public int stepLimit = 500;
    [Tooltip("Rubrik 'Düzenli program': doğru çözümün blok sayısı (Başla dahil). Fazlası 'gereksiz blok' sayılır. 0: bakılmaz.")]
    public int targetBlockCount;

    [Header("Bloklar")]
    public List<BlockType> palette = new();
    [Tooltip("Eğer bloğunun koşul menüsünde çıkan seçenekler (Bölüm 2+). Boşsa üç renk.")]
    public List<ConditionTest> conditionOptions = new();
    [Tooltip("Koşul menüsünde VE / VEYA seçilebilsin mi")]
    public bool allowLogic;
    [Tooltip("Hata ayıklama görevleri için hazır program (BlockProgram.ToJson). Boşsa yalnızca Başla.")]
    [TextArea(3, 10)] public string starterProgramJson;

    [Header("Defne")]
    [TextArea(2, 4)] public string intro;
    [Tooltip("Girişte paneller belirdikten sonra Defne'nin söylediği talimat. Giriş oynamazsa intro'nun arkasına eklenir.")]
    [TextArea(2, 4)] public string introAction;

    /// <summary>Giriş animasyonu yokken söylenecek tam metin.</summary>
    public string FullIntro => string.IsNullOrEmpty(introAction) ? intro : intro + " " + introAction;
    [TextArea(2, 4)] public string success;
    [Tooltip("3 kademe: (1) soru, (2) bloğu işaretleme, (3) çözümün ilk adımı")]
    [TextArea(2, 4)] public string[] hints = new string[0];
    public BlockType hintBlock;       // 2. ipucunda listede parlayan blok

    [Header("Defne'nin notu (aşama bitince ortada açılır)")]
    [Tooltip("Ne yaptık? Öğrencinin bu aşamada yaptığı iş, somut.")]
    [TextArea(2, 4)] public string learnedDid;
    [Tooltip("Ne öğrendik? Bu işten çıkan genel fikir.")]
    [TextArea(2, 4)] public string learnedWhat;

    public bool HasLearned => !string.IsNullOrEmpty(learnedWhat);

    [Header("Akış şeması (Usta Görevi 1)")]
    public List<string> flowchart = new();

    public bool UsesLoops => palette.Contains(BlockType.Repeat) || palette.Contains(BlockType.RepeatUntilEmpty);

    public bool UsesConditions => palette.Contains(BlockType.If) || palette.Contains(BlockType.IfElse);

    /// <summary>Bölüm 4: sayaç ve paket kutusu (tabela ve karton görünür).</summary>
    public bool UsesCounter => palette.Contains(BlockType.Increment) || palette.Contains(BlockType.ResetCounter) ||
                               palette.Contains(BlockType.CloseBox) || palette.Contains(BlockType.SetCounter) || palette.Contains(BlockType.CounterValue);

    /// <summary>Bölüm 4: döngünün sayısı yerine boşluk açılır, oval "sayaç" bloğu oraya sürüklenir.</summary>
    public bool UsesVariable => palette.Contains(BlockType.CounterValue);

    /// <summary>Tarayıcı yalnızca oyuncağa bakan bir koşul seçeneği varsa gerekir ("sayaç = 3 mü?" bakmaz).</summary>
    public bool UsesScanner => UsesConditions && ConditionChoices.Exists(c => c.NeedsToy);

    /// <summary>Koşul menüsü seçenekleri (boşsa üç renk).</summary>
    public List<ConditionTest> ConditionChoices => conditionOptions != null && conditionOptions.Count > 0
        ? conditionOptions
        : new List<ConditionTest> { ConditionTest.Color(ToyColor.Red), ConditionTest.Color(ToyColor.Green), ConditionTest.Color(ToyColor.Blue) };

    public RunOptions Options => new() { repeatForEachToy = repeatForEachToy, stepLimit = stepLimit };

    public bool HasRecipe => !string.IsNullOrEmpty(starterProgramJson);

    /// <summary>Başlangıç programı. Hazır tarifin blokları kilitli gelir: silinmez, yalnızca taşınır ve ayarı değişir.</summary>
    public BlockProgram CreateStarterProgram()
    {
        if (!HasRecipe) return new BlockProgram(Block.Start());
        BlockProgram p = BlockProgram.FromJson(starterProgramJson);
        p.LockAll();
        return p;
    }
}

/// <summary>İki turlu görevlerde bir tur: bant ve o turun hedefi.</summary>
[System.Serializable]
public class BeltRound
{
    public List<ToySpec> belt = new();
    public TaskGoal goal = new();
}

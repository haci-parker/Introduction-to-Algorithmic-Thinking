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
    public bool repeatForEachToy;     // Bölüm 2: program her oyuncak için baştan çalışır
    public int stepLimit = 500;
    [Tooltip("Rubrik 'Düzenli program': doğru çözümün blok sayısı (Başla dahil). Fazlası 'gereksiz blok' sayılır. 0: bakılmaz.")]
    public int targetBlockCount;

    [Header("Bloklar")]
    public List<BlockType> palette = new();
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

    [Header("Akış şeması (Usta Görevi 1)")]
    public List<string> flowchart = new();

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

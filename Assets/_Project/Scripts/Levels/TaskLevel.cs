using System.Collections.Generic;

/// <summary>
/// Bir görev aşamasının verisi. Şimdilik kodda (DemoLevels); Katman 4'te LevelData
/// ScriptableObject'ine taşınacak ve metinler oradan gelecek.
/// </summary>
public class TaskLevel
{
    public string stageName;          // "Aşama 1", "Usta"
    public string cardTitle = "Bugünün işi";
    public string cardText;
    public ToySpec[] belt;
    public TaskGoal goal;
    public BlockType[] palette;       // bu aşamada açık bloklar
    public RunOptions options = new();
    public string intro;              // Defne'nin görev anlatımı
    public string success;            // aşama bitince Defne
    public string[] hints = new string[0]; // 3 kademe: soru, blok işaretleme, ilk adım
    public BlockType hintBlock;       // 2. ipucunda listede parlayan blok
}

/// <summary>Bölüm 1, Görev 1-1'in iki aşaması (geçici, Katman 4'te veriye taşınacak).</summary>
public static class DemoLevels
{
    public static List<TaskLevel> Chapter1()
    {
        var raw3 = new[] { ToySpec.Raw, ToySpec.Raw, ToySpec.Raw };
        var raw4 = new[] { ToySpec.Raw, ToySpec.Raw, ToySpec.Raw, ToySpec.Raw };

        return new List<TaskLevel>
        {
            new TaskLevel
            {
                stageName = "Aşama 1",
                cardText = "3 ham plastik geldi. Birinden araba, birinden ördek, birinden top dök. " +
                           "Araba A'ya, ördek B'ye, top C'ye gitsin.",
                belt = raw3,
                goal = new TaskGoal(
                    new BinGoal(BinId.A, ToyType.Car, ToyColor.White),
                    new BinGoal(BinId.B, ToyType.Duck, ToyColor.White),
                    new BinGoal(BinId.C, ToyType.Ball, ToyColor.White)),
                palette = new[] { BlockType.Start, BlockType.Take, BlockType.Mold, BlockType.Send },
                intro = "Merhaba! Makineler bizim sıramızı bekliyor. Soldan blokları seç, programı yaz, sonra Çalıştır'a bas.",
                success = "Aşama 1 tamam! Şimdi boya makinesi açılıyor.",
                hints = new[]
                {
                    "Ham plastik bantta duruyor. Kalıba dökmeden önce onu nereye getirmemiz gerekir?",
                    "Parlayan bloğa bak: malzemeyi banttan masaya o getirir.",
                    "İlk adımlar: Başla → Sıradaki malzemeyi al → Kalıba dök: araba → Gönder → A",
                },
                hintBlock = BlockType.Take,
            },
            new TaskLevel
            {
                stageName = "Aşama 2",
                cardText = "4 ham plastik: kırmızı araba A'ya, yeşil ördek B'ye, mavi top C'ye. " +
                           "Sonuncusundan bir araba dök ama boyama, o da C'ye gitsin.",
                belt = raw4,
                goal = new TaskGoal(
                    new BinGoal(BinId.A, ToyType.Car, ToyColor.Red),
                    new BinGoal(BinId.B, ToyType.Duck, ToyColor.Green),
                    new BinGoal(BinId.C, ToyType.Ball, ToyColor.Blue),
                    new BinGoal(BinId.C, ToyType.Car, ToyColor.White)),
                palette = new[] { BlockType.Start, BlockType.Take, BlockType.Mold, BlockType.Paint, BlockType.Send },
                intro = "Boya makinesi çalışıyor! Büyük işi küçük adımlara böl: al, kalıba dök, boya, gönder.",
                success = "Harika! Bütün oyuncaklar doğru kutuda. Usta Görevi yakında açılacak.",
                hints = new[]
                {
                    "Bir oyuncak boyanmadan önce hangi makineden geçmeli?",
                    "Parlayan blok boya makinesini çalıştırır. Kalıptan sonra kullan.",
                    "İlk oyuncak: Al → Kalıba dök: araba → Boya: kırmızı → Gönder → A",
                },
                hintBlock = BlockType.Paint,
            },
        };
    }
}

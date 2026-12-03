using UnityEngine;

/// <summary>
/// Usta Görevi rubriği (Docs/GameDesign.md "Değerlendirme"): 50 üzerinden puanlanır, 15'e ölçeklenir.
/// Seviyeler: Usta (tam), Kalfa (yarım), Çırak (çeyrek).
/// Puan öğrenciye testten sonra (karnede) gösterilir; burada yalnızca hesaplanır.
/// Ölçüt metinleri öğrenciye gösterilen rubrik panelinde de kullanılır.
/// </summary>
public static class Rubric
{
    public enum Level { Usta, Kalfa, Cirak }

    public class Criterion
    {
        public string name;
        public int points;
        public string usta, kalfa, cirak; // öğrencinin anlayacağı dille
    }

    public const int MasterRaw = 50;
    public const int MasterPoints = 15;   // 4 Usta Görevi × 15 = 60
    public const int TestPoints = 10;     // bölüm başına; 4 × 10 = 40
    public const int TestQuestions = 4;
    public const float ReflectionBonus = 2.5f;

    public static readonly Criterion Accuracy = new()
    {
        name = "Doğruluk", points = 20,
        usta = "Bütün oyuncaklar doğru kutuda, doğru renkte",
        kalfa = "Oyuncakların çoğu (en az %70) doğru",
        cirak = "Oyuncakların çoğu yanlış",
    };

    public static readonly Criterion Structure = new()
    {
        name = "Düzenli program", points = 15,
        usta = "Bölümün yapısını yerinde kullandın, gereksiz blok yok",
        kalfa = "Yapıyı kullandın ama gereksiz bloklar var",
        cirak = "Bölümün yapısını kullanmadın",
    };

    public static readonly Criterion Independence = new()
    {
        name = "Kendi başına", points = 10,
        usta = "Hiç ipucu almadın",
        kalfa = "1. ya da 2. ipucunu aldın",
        cirak = "3. ipucunu (çözümün ilk adımını) aldın",
    };

    public static readonly Criterion Debugging = new()
    {
        name = "Hata ayıklama", points = 5,
        usta = "En fazla 3 denemede ya da adım adım izleyerek buldun",
        kalfa = "4-6 denemede buldun",
        cirak = "6'dan fazla deneme yaptın",
    };

    public static readonly Criterion[] All = { Accuracy, Structure, Independence, Debugging };

    public static float Factor(Level l) => l switch { Level.Usta => 1f, Level.Kalfa => 0.5f, _ => 0.25f };

    // ---- Seviyeler ----

    /// <summary>correctRatio: doğru giden oyuncakların oranı (görev bitince 1).</summary>
    public static Level AccuracyLevel(float correctRatio) =>
        correctRatio >= 0.999f ? Level.Usta : correctRatio >= 0.7f ? Level.Kalfa : Level.Cirak;

    /// <summary>Bölüm 1 (sıra): doğru program, hedef blok sayısını aşmıyorsa Usta.</summary>
    public static Level StructureLevel(bool completed, int blockCount, int targetBlockCount)
    {
        if (!completed) return Level.Cirak;
        if (targetBlockCount <= 0 || blockCount <= targetBlockCount) return Level.Usta;
        return Level.Kalfa;
    }

    public static Level IndependenceLevel(int maxHintLevel) =>
        maxHintLevel == 0 ? Level.Usta : maxHintLevel <= 2 ? Level.Kalfa : Level.Cirak;

    public static Level DebuggingLevel(int attempts, bool usedStepMode) =>
        attempts <= 3 || usedStepMode ? Level.Usta : attempts <= 6 ? Level.Kalfa : Level.Cirak;

    // ---- Puan ----

    public static float Raw(float correctRatio, bool completed, int blockCount, int targetBlockCount,
                            int maxHintLevel, int attempts, bool usedStepMode) =>
        Accuracy.points * Factor(AccuracyLevel(correctRatio)) +
        Structure.points * Factor(StructureLevel(completed, blockCount, targetBlockCount)) +
        Independence.points * Factor(IndependenceLevel(maxHintLevel)) +
        Debugging.points * Factor(DebuggingLevel(attempts, usedStepMode));

    /// <summary>50 üzerinden ham puanı 15'lik Usta puanına çevirir (yarım puana yuvarlanır).</summary>
    public static float ToMasterPoints(float raw) => Mathf.Round(raw / MasterRaw * MasterPoints * 2f) / 2f;
}

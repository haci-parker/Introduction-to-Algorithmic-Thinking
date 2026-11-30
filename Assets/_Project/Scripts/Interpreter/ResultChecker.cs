using System;
using System.Collections.Generic;

/// <summary>Hedef: bir kutuda şu türden ve renkten kaç oyuncak olmalı.</summary>
[Serializable]
public struct BinGoal
{
    public BinId bin;
    public ToyType type;
    public ToyColor color;
    public int count;

    public BinGoal(BinId bin, ToyType type, ToyColor color, int count = 1)
    {
        this.bin = bin; this.type = type; this.color = color; this.count = count;
    }
}

/// <summary>Görevin hedefi. Kutuların içeriği sıradan bağımsız karşılaştırılır.</summary>
[Serializable]
public class TaskGoal
{
    public List<BinGoal> bins = new();
    /// <summary>Program bitince bantta ve masada malzeme kalmamalı mı?</summary>
    public bool requireEmptyBelt = true;

    public TaskGoal(params BinGoal[] goals) { bins.AddRange(goals); }
}

/// <summary>Sonuç kontrolünün raporu.</summary>
public class CheckReport
{
    public bool success;
    public List<string> problems = new();
}

/// <summary>
/// Program bitince fabrikanın son halini hedefle karşılaştırır.
/// Yol değil sonuç önemlidir: blok sayısı ve sıra ölçüt değil, yalnızca kutuların içeriği.
/// </summary>
public static class ResultChecker
{
    public static CheckReport Check(Factory factory, TaskGoal goal)
    {
        var report = new CheckReport();

        foreach (BinId bin in Enum.GetValues(typeof(BinId)))
        {
            // Beklenen ve gelen oyuncakları (tür, renk) ikililerine göre say.
            var expected = new Dictionary<(ToyType, ToyColor), int>();
            foreach (BinGoal g in goal.bins)
                if (g.bin == bin) Add(expected, (g.type, g.color), g.count);

            var actual = new Dictionary<(ToyType, ToyColor), int>();
            foreach (Toy t in factory.GetBin(bin)) Add(actual, (t.type, t.color), 1);

            foreach (var kv in expected)
            {
                actual.TryGetValue(kv.Key, out int have);
                if (have < kv.Value)
                    report.problems.Add($"{bin} kutusunda {kv.Value - have} tane {Describe(kv.Key)} eksik.");
            }
            foreach (var kv in actual)
            {
                expected.TryGetValue(kv.Key, out int want);
                if (kv.Value > want)
                    report.problems.Add($"{bin} kutusuna yanlışlıkla {kv.Value - want} tane {Describe(kv.Key)} gitti.");
            }
        }

        if (goal.requireEmptyBelt)
        {
            if (factory.OnTable != null) report.problems.Add("Masada bir oyuncak kaldı.");
            if (factory.BeltCount > 0) report.problems.Add($"Bantta {factory.BeltCount} malzeme kaldı.");
        }

        report.success = report.problems.Count == 0;
        return report;
    }

    static void Add(Dictionary<(ToyType, ToyColor), int> d, (ToyType, ToyColor) key, int n)
    {
        d.TryGetValue(key, out int v);
        d[key] = v + n;
    }

    static string Describe((ToyType type, ToyColor color) k) =>
        k.color == ToyColor.White
            ? "boyasız " + TrNames.Of(k.type)
            : TrNames.Of(k.color) + " " + TrNames.Of(k.type);
}

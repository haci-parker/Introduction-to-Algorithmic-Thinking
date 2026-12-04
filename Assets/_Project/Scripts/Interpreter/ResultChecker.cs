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
    public ToyCondition condition;   // Bölüm 2: bozuk mu
    public bool stamped;             // Bölüm 2: damgalı mı

    public BinGoal(BinId bin, ToyType type, ToyColor color, int count = 1,
                   ToyCondition condition = ToyCondition.Good, bool stamped = false)
    {
        this.bin = bin; this.type = type; this.color = color; this.count = count;
        this.condition = condition; this.stamped = stamped;
    }
}

/// <summary>Görevin hedefi. Kutuların içeriği sıradan bağımsız karşılaştırılır.</summary>
[Serializable]
public class TaskGoal
{
    public List<BinGoal> bins = new();
    /// <summary>Program bitince bantta ve masada malzeme kalmamalı mı?</summary>
    public bool requireEmptyBelt = true;
    /// <summary>Bölüm 4: program bitince sayaç bu değerde olmalı. -1: bakılmaz.</summary>
    public int counter = -1;
    /// <summary>Bölüm 4: kaç paket kutusu kapanmış olmalı. -1: bakılmaz.</summary>
    public int closedBoxes = -1;
    /// <summary>Bölüm 4: her kapalı kutuda kaç oyuncak olmalı (0: bakılmaz). Açık kutuda oyuncak kalmamalı.</summary>
    public int boxSize;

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
    public static CheckReport Check(Factory factory, TaskGoal goal, int counter = 0)
    {
        var report = new CheckReport();

        // Bölüm 4: paket kutuları. Önce kutu sayısı ve içerikleri (öğrenciye en anlaşılır hata bu).
        if (goal.boxSize > 0)
        {
            IReadOnlyList<int> closed = factory.ClosedBoxes;
            foreach (int n in closed)
                if (n != goal.boxSize)
                {
                    report.problems.Add($"Kapanan bir kutuda {n} oyuncak var, {goal.boxSize} olmalıydı.");
                    break;
                }
            if (factory.OpenBoxCount > 0)
                report.problems.Add($"A'daki kutuda {factory.OpenBoxCount} oyuncak kaldı, kutu kapanmadı.");
        }

        foreach (BinId bin in Enum.GetValues(typeof(BinId)))
        {
            // Beklenen ve gelen oyuncakları (tür, renk) ikililerine göre say.
            var expected = new Dictionary<Key, int>();
            foreach (BinGoal g in goal.bins)
                if (g.bin == bin) Add(expected, new Key(g.type, g.color, g.condition == ToyCondition.Broken, g.stamped), g.count);

            var actual = new Dictionary<Key, int>();
            foreach (Toy t in factory.GetBin(bin)) Add(actual, new Key(t.type, t.color, t.condition == ToyCondition.Broken, t.stamped), 1);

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

        // Kutu sayısı en sonda: bant hiç işlenmediyse önce "bantta malzeme kaldı" denir.
        if (goal.closedBoxes >= 0 && factory.ClosedBoxes.Count != goal.closedBoxes)
            report.problems.Add($"{factory.ClosedBoxes.Count} kutu kapandı, {goal.closedBoxes} kutu kapanmalıydı.");
        if (goal.counter >= 0 && counter != goal.counter)
            report.problems.Add($"Sayaç {counter} gösteriyor, {goal.counter} olmalıydı.");

        report.success = report.problems.Count == 0;
        return report;
    }

    // Lekeli ile sağlam aynı sayılır (lekeli görevlerde kullanılmıyor); bozuk ayrı.
    readonly struct Key : IEquatable<Key>
    {
        public readonly ToyType type; public readonly ToyColor color; public readonly bool broken, stamped;
        public Key(ToyType type, ToyColor color, bool broken, bool stamped) { this.type = type; this.color = color; this.broken = broken; this.stamped = stamped; }
        public bool Equals(Key o) => type == o.type && color == o.color && broken == o.broken && stamped == o.stamped;
        public override bool Equals(object o) => o is Key k && Equals(k);
        public override int GetHashCode() => HashCode.Combine(type, color, broken, stamped);
    }

    static void Add(Dictionary<Key, int> d, Key key, int n)
    {
        d.TryGetValue(key, out int v);
        d[key] = v + n;
    }

    static string Describe(Key k) =>
        (k.broken ? "bozuk " : "") +
        (k.color == ToyColor.White ? "boyasız " + TrNames.Of(k.type) : TrNames.Of(k.color) + " " + TrNames.Of(k.type)) +
        (k.stamped ? " (damgalı)" : "");
}

using System;

public enum TestKind { ColorIs, TypeIs, ConditionIs, Counter, Empty } // Empty: soru henüz seçilmedi (JSON sayı sakladığı için sona eklendi)
public enum CompareOp { Equal, Less, Greater }
public enum LogicOp { None, And, Or, Not }

/// <summary>Tek bir test: "masadaki oyuncak kırmızı mı?", "sayaç = 3 mü?" gibi.</summary>
[Serializable]
public struct ConditionTest
{
    public TestKind kind;
    public ToyColor color;
    public ToyType toyType;
    public ToyCondition toyCondition;
    public CompareOp compare;
    public int number;

    public static ConditionTest Color(ToyColor c) => new() { kind = TestKind.ColorIs, color = c };
    public static ConditionTest Type(ToyType t) => new() { kind = TestKind.TypeIs, toyType = t };
    public static ConditionTest State(ToyCondition c) => new() { kind = TestKind.ConditionIs, toyCondition = c };
    public static ConditionTest Counter(CompareOp op, int n) => new() { kind = TestKind.Counter, compare = op, number = n };
    public static ConditionTest Empty() => new() { kind = TestKind.Empty };

    public bool IsEmpty => kind == TestKind.Empty;

    public bool NeedsToy => kind is not (TestKind.Counter or TestKind.Empty);

    public bool Evaluate(Toy toy, int counter) => kind switch
    {
        TestKind.ColorIs => toy.color == color,
        TestKind.TypeIs => toy.type == toyType,
        TestKind.ConditionIs => toy.condition == toyCondition,
        TestKind.Counter => compare switch
        {
            CompareOp.Less => counter < number,
            CompareOp.Greater => counter > number,
            _ => counter == number
        },
        _ => false
    };

    /// <summary>Soru biçimi (koşul çipinde): "kırmızı mı?", "top mu?", "bozuk mu?".</summary>
    public string Question => kind switch
    {
        TestKind.Counter => "sayaç " + OpSymbol + " " + TrNames.AskNumber(number),
        TestKind.Empty => "soru seç",
        _ => TrNames.Ask(Label)
    };

    string OpSymbol => compare switch { CompareOp.Less => "<", CompareOp.Greater => ">", _ => "=" };

    public bool SameAs(ConditionTest o) =>
        kind == o.kind && kind switch
        {
            TestKind.ColorIs => color == o.color,
            TestKind.TypeIs => toyType == o.toyType,
            TestKind.ConditionIs => toyCondition == o.toyCondition,
            _ => compare == o.compare && number == o.number
        };

    public string Label => kind switch
    {
        TestKind.ColorIs => TrNames.Of(color),
        TestKind.TypeIs => TrNames.Of(toyType),
        TestKind.ConditionIs => TrNames.Of(toyCondition),
        TestKind.Counter => "sayaç " + OpSymbol + " " + number,
        _ => "?"
    };
}

/// <summary>
/// Koşul: bir test, isteğe bağlı VE / VEYA ile ikinci test, ya da DEĞİL.
/// Örnek: "kırmızı VE araba", "DEĞİL bozuk".
/// </summary>
[Serializable]
public class Condition
{
    public ConditionTest first;
    public LogicOp op;
    public ConditionTest second;

    public static Condition Of(ConditionTest t) => new() { first = t };
    public static Condition And(ConditionTest a, ConditionTest b) => new() { first = a, op = LogicOp.And, second = b };
    public static Condition Or(ConditionTest a, ConditionTest b) => new() { first = a, op = LogicOp.Or, second = b };
    public static Condition Not(ConditionTest t) => new() { first = t, op = LogicOp.Not };

    /// <summary>Öğrenci soruyu (ya da VE / VEYA'daki ikinci soruyu) seçmedi.</summary>
    public bool HasEmpty => first.IsEmpty || (op is LogicOp.And or LogicOp.Or && second.IsEmpty);

    public bool NeedsToy => first.NeedsToy || (op is LogicOp.And or LogicOp.Or && second.NeedsToy);

    public bool Evaluate(Toy toy, int counter) => op switch
    {
        LogicOp.And => first.Evaluate(toy, counter) && second.Evaluate(toy, counter),
        LogicOp.Or => first.Evaluate(toy, counter) || second.Evaluate(toy, counter),
        LogicOp.Not => !first.Evaluate(toy, counter),
        _ => first.Evaluate(toy, counter)
    };

    public string Label => op switch
    {
        LogicOp.And => first.Label + " VE " + second.Label,
        LogicOp.Or => first.Label + " VEYA " + second.Label,
        LogicOp.Not => "DEĞİL " + first.Label,
        _ => first.Label
    };
}

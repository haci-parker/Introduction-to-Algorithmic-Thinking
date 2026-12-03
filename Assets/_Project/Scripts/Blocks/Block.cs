using System;
using System.Collections.Generic;

/// <summary>Blok türleri. Hangi bölümde açıldıkları Docs/GameDesign.md "Bloklar" tablosunda.</summary>
public enum BlockType
{
    Start,           // Başla (şapka). Her programın ilk bloğu, zorunlu.
    Take,            // Sıradaki malzemeyi al
    Mold,            // Kalıba dök: toyType
    Paint,           // Boya: color
    Send,            // Gönder: bin
    If,              // Eğer condition ise { body } değilse { elseBody }. "Değilse eğer" = elseBody içinde tek If.
    Repeat,          // count kez tekrarla { body }
    RepeatUntilEmpty,// Bant boşalana kadar tekrarla { body }
    Increment,       // Sayacı 1 artır
    ResetCounter,    // Sayacı sıfırla
}

/// <summary>
/// Programdaki tek bir blok. Hangi alanların kullanıldığı türe göre değişir.
/// Ağaç yapısı: If ve döngülerin içinde alt bloklar (body / elseBody) bulunur.
/// </summary>
[Serializable]
public class Block
{
    public BlockType type;
    public ToyType toyType;
    public ToyColor color;
    public BinId bin;
    public int count;
    public Condition condition;
    public bool locked;   // görevin verdiği hazır blok (Usta Görevi tarifi): silinmez, taşınır ve ayarı değişir

    [NonSerialized] public List<Block> body = new();
    [NonSerialized] public List<Block> elseBody = new();

    public Block() { }
    public Block(BlockType type) { this.type = type; }

    public bool HasBody => type is BlockType.If or BlockType.Repeat or BlockType.RepeatUntilEmpty;

    // ---- Kısa kurucular (test ve hazır programlar için) ----
    public static Block Start() => new(BlockType.Start);
    public static Block Take() => new(BlockType.Take);
    public static Block Mold(ToyType t) => new(BlockType.Mold) { toyType = t };
    public static Block Paint(ToyColor c) => new(BlockType.Paint) { color = c };
    public static Block Send(BinId b) => new(BlockType.Send) { bin = b };
    public static Block Increment() => new(BlockType.Increment);
    public static Block ResetCounter() => new(BlockType.ResetCounter);

    public static Block Repeat(int n, params Block[] body) =>
        new(BlockType.Repeat) { count = n, body = new List<Block>(body) };

    public static Block RepeatUntilEmpty(params Block[] body) =>
        new(BlockType.RepeatUntilEmpty) { body = new List<Block>(body) };

    public static Block If(Condition c, Block[] then, Block[] otherwise = null) =>
        new(BlockType.If)
        {
            condition = c,
            body = new List<Block>(then),
            elseBody = otherwise != null ? new List<Block>(otherwise) : new List<Block>()
        };

    /// <summary>Öğrenciye gösterilecek kısa Türkçe ad.</summary>
    public string Label => type switch
    {
        BlockType.Start => "Başla",
        BlockType.Take => "Sıradaki malzemeyi al",
        BlockType.Mold => "Kalıba dök: " + TrNames.Of(toyType),
        BlockType.Paint => "Boya: " + TrNames.Of(color),
        BlockType.Send => "Gönder → " + bin,
        BlockType.If => "Eğer " + condition?.Label + " ise",
        BlockType.Repeat => count + " kez tekrarla",
        BlockType.RepeatUntilEmpty => "Bant boşalana kadar tekrarla",
        BlockType.Increment => "Sayacı artır",
        BlockType.ResetCounter => "Sayacı sıfırla",
        _ => type.ToString()
    };
}

/// <summary>Enum değerlerinin oyundaki Türkçe adları.</summary>
public static class TrNames
{
    public static string Of(ToyType t) => t switch
    {
        ToyType.Car => "araba", ToyType.Duck => "ördek", ToyType.Ball => "top", _ => "ham plastik"
    };

    public static string Of(ToyColor c) => c switch
    {
        ToyColor.Red => "kırmızı", ToyColor.Green => "yeşil", ToyColor.Blue => "mavi", _ => "boyasız"
    };

    /// <summary>Renk körlüğü sembolü: kırmızı üçgen, yeşil daire, mavi kare (oyuncakların üstündekiyle aynı).</summary>
    public static string Symbol(ToyColor c) => c switch
    {
        ToyColor.Red => "üçgen", ToyColor.Green => "daire", ToyColor.Blue => "kare", _ => null
    };

    /// <summary>Arayüzde renk + sembol: "kırmızı (üçgen)".</summary>
    public static string WithSymbol(ToyColor c) => Symbol(c) is string s ? Of(c) + " (" + s + ")" : Of(c);

    public static string Of(ToyCondition c) => c switch
    {
        ToyCondition.Stained => "lekeli", ToyCondition.Broken => "bozuk", _ => "sağlam"
    };
}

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
    If,              // Eğer condition ise { body } (tek ağızlı). Üç durum için IfElse'in değilse kısmına yeni bir eğer konur.
    Repeat,          // count kez tekrarla { body }
    RepeatUntilEmpty,// Bant boşalana kadar tekrarla { body }
    Increment,       // Sayacı 1 artır
    ResetCounter,    // Sayacı sıfırla
    Stamp,           // Damga vur (Bölüm 2, kalite onayı). Sıra korunur: yeni türler hep sona eklenir.
    IfElse,          // Eğer condition ise { body } değilse { elseBody } (Scratch'teki iki ağızlı blok)
    CloseBox,        // Kutuyu kapat (Bölüm 4): A'daki paket kutusu kapanır, yerine boş kutu gelir
    SetCounter,      // sayaç = count olsun (Bölüm 4, Scratch'teki "değişkeni ... yap"). Sayıyı öğrenci yazar.
    CounterValue,    // Oval "sayaç" değişken bloğu (Bölüm 4). Programa konmaz; "( ) kere tekrarla" boşluğuna sürüklenir.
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
    public bool countFromVar; // Bölüm 4: Tekrarla'nın sayısı yerine oval "sayaç" bloğu konmuş (tur sayısı = sayacın değeri)
    public bool locked;   // görevin verdiği hazır blok (Usta Görevi tarifi): silinmez, taşınır ve ayarı değişir

    [NonSerialized] public List<Block> body = new();
    [NonSerialized] public List<Block> elseBody = new();

    public Block() { }
    public Block(BlockType type) { this.type = type; }

    public bool HasBody => type is BlockType.If or BlockType.IfElse or BlockType.Repeat or BlockType.RepeatUntilEmpty;
    public bool IsIf => type is BlockType.If or BlockType.IfElse;
    public bool HasElse => type == BlockType.IfElse;

    // ---- Kısa kurucular (test ve hazır programlar için) ----
    public static Block Start() => new(BlockType.Start);
    public static Block Take() => new(BlockType.Take);
    public static Block Mold(ToyType t) => new(BlockType.Mold) { toyType = t };
    public static Block Paint(ToyColor c) => new(BlockType.Paint) { color = c };
    public static Block Send(BinId b) => new(BlockType.Send) { bin = b };
    public static Block Stamp() => new(BlockType.Stamp);
    public static Block Increment() => new(BlockType.Increment);
    public static Block ResetCounter() => new(BlockType.ResetCounter);
    public static Block CloseBox() => new(BlockType.CloseBox);
    public static Block SetCounter(int n) => new(BlockType.SetCounter) { count = n };

    /// <summary>"sayaç = ___ olsun" kutucuğuna yazılabilecek en büyük sayı (3 hane).</summary>
    public const int MaxCounterValue = 999;

    public static Block Repeat(int n, params Block[] body) =>
        new(BlockType.Repeat) { count = n, body = new List<Block>(body) };

    /// <summary>Bölüm 4: "sayaç kere tekrarla" (tur sayısı sayacın değeri).</summary>
    public static Block RepeatVar(params Block[] body) =>
        new(BlockType.Repeat) { countFromVar = true, body = new List<Block>(body) };

    public static Block RepeatUntilEmpty(params Block[] body) =>
        new(BlockType.RepeatUntilEmpty) { body = new List<Block>(body) };

    /// <summary>Değilse kısmı verilirse iki ağızlı (IfElse), verilmezse tek ağızlı (If) blok.</summary>
    public static Block If(Condition c, Block[] then, Block[] otherwise = null) =>
        new(otherwise != null ? BlockType.IfElse : BlockType.If)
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
        BlockType.If or BlockType.IfElse => "Eğer " + condition?.Label + " ise",
        BlockType.Stamp => "Damga vur",
        BlockType.Repeat => countFromVar ? "sayaç kere tekrarla" : count <= 0 ? "( ) kere tekrarla" : count + " kez tekrarla",
        BlockType.RepeatUntilEmpty => "Bant boşalana kadar tekrarla",
        BlockType.Increment => "Sayacı artır",
        BlockType.ResetCounter => "Sayacı sıfırla",
        BlockType.CloseBox => "Kutuyu kapat",
        BlockType.SetCounter => "sayaç = " + count,
        BlockType.CounterValue => "sayaç",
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

    /// <summary>Türkçe soru eki (ünlü uyumu): "kırmızı mı?", "yeşil mi?", "top mu?", "ördek mi?".</summary>
    public static string Ask(string word)
    {
        string ek = "mı";
        for (int i = word.Length - 1; i >= 0; i--)
        {
            char c = char.ToLowerInvariant(word[i]);
            if ("aı".IndexOf(c) >= 0) { ek = "mı"; break; }
            if ("ei".IndexOf(c) >= 0) { ek = "mi"; break; }
            if ("ou".IndexOf(c) >= 0) { ek = "mu"; break; }
            if ("öü".IndexOf(c) >= 0) { ek = "mü"; break; }
        }
        return word + " " + ek + "?";
    }

    /// <summary>Sayının okunuşuna göre soru eki: "3 mü?", "2 mi?", "6 mı?", "9 mu?".</summary>
    public static string AskNumber(int n)
    {
        string[] words = { "sıfır", "bir", "iki", "üç", "dört", "beş", "altı", "yedi", "sekiz", "dokuz" };
        string word = n == 10 ? "on" : n >= 0 && n < 10 ? words[n] : "on";
        string ask = Ask(word);
        return n + ask.Substring(word.Length);
    }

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

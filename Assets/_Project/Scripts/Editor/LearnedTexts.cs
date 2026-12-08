#if UNITY_EDITOR
using System.Collections.Generic;

/// <summary>
/// Defne'nin "ne yaptık → ne öğrendik" metinleri.
///  - Aşama notu: LevelData.learnedDid / learnedWhat (aşama bitince ortada açılır).
///  - Bölüm özeti: ChapterData.learned (test bitince açılır; satırlar kazanımlarla aynı sırada).
/// LevelDataBuilder yalnızca BOŞ alanları doldurur; Inspector'dan yapılan düzenlemeler korunur.
/// </summary>
public static class LearnedTexts
{
    static readonly Dictionary<string, (string did, string what)> Notes = new()
    {
        // ---- Bölüm 1 · Algoritma ----
        ["1-1-A1"] = ("Her ham plastiği önce aldık, sonra kalıba döktük, en son gönderdik.",
                      "Algoritma, bir işi yapmak için sırayla izlenen adımlardır. Ham plastik girdi, oyuncak çıktıydı."),
        ["1-1-A2"] = ("Büyük işi küçük adımlara böldük: al, kalıba dök, boya, gönder.",
                      "Büyük bir problemi küçük adımlara bölünce çözmek kolaylaşır. Adımların sırası da önemlidir."),
        ["1-U"] = ("Dedemin programını akış şemasıyla karşılaştırıp yeri karışmış adımları düzelttik.",
                   "Hata ayıklamak, planla programı adım adım karşılaştırıp farkı bulmaktır."),

        // ---- Bölüm 2 · Koşullar ----
        ["2-1-A1"] = ("Tarayıcıya \"kırmızı mı?\" diye sordurduk, cevaba göre A'yı ya da B'yi seçtik.",
                      "\"Eğer … ise / değilse\" ile program duruma göre farklı yol seçer."),
        ["2-1-A2"] = ("İki soruyu VE ile birleştirdik: yalnızca hem kırmızı hem araba olan A'ya gitti.",
                      "VE'de iki koşulun da doğru olması gerekir."),
        ["2-1-A3"] = ("Aynı oyuncaklarda VE yerine VEYA yazdık; A'ya giden oyuncak sayısı arttı.",
                      "VEYA'da koşullardan biri doğruysa yeter. Tek kelime sonucu değiştirir."),
        ["2-U"] = ("Bozuk oyuncak yanlış kutuya gidiyordu; \"bozuk mu?\" sorusunu en başa aldık.",
                   "Koşulların sırası önemlidir: ilk \"evet\" diyen soru kararı verir."),

        // ---- Bölüm 3 · Döngüler ----
        ["3-1-A1"] = ("Aynı dört adımı 6 kez yazmak yerine \"6 kez tekrarla\" bloğunun içine koyduk.",
                      "Döngü, tekrar eden adımları bir kez yazıp çok kez çalıştırır. Program kısalır."),
        ["3-1-A2"] = ("Önce 4, sonra 7 malzeme geldi; \"bant boşalana kadar tekrarla\" ikisinde de çalıştı.",
                      "Kaç kez tekrar edeceğini bilmiyorsak koşullu döngü kullanırız: koşul bitene kadar döner."),
        ["3-U"] = ("Döngünün içine koşulları koyduk ve dedemin programındaki hataları düzelttik.",
                   "Döngü ile koşul birlikte çalışır: döngü her oyuncağı alır, koşul nereye gideceğine karar verir."),

        // ---- Bölüm 4 · Değişkenler ----
        ["4-1-A1"] = ("Sayaca 4 verdik, döngü \"sayaç\" kere döndü ve kutuya tam 4 oyuncak girdi.",
                      "Değişken, içinde bir değer saklayan bir kutu gibidir. Adını kullanınca değerini verir."),
        ["4-1-A2"] = ("Sayıyı bir kez yazdık, iki döngüde de sayacı kullandık.",
                      "Değişken sayesinde bir değeri bir yerden değiştirirsin, onu kullanan her yer uyar."),
        ["4-U"] = ("Tabeladaki sayacı adım adım izleyip sayaca değerin ne zaman verilmesi gerektiğini bulduk.",
                   "Değişkenin değerini adım adım izlersek programın sonucunu önceden tahmin edebiliriz."),
    };

    static readonly Dictionary<string, LearnedLine[]> Summaries = new()
    {
        ["1"] = new[]
        {
            new LearnedLine("Videoda tost yapmanın adımlarını izledik.", "Algoritma, bir işi yapmak için sırayla izlenen adımlardır."),
            new LearnedLine("Ham plastikten oyuncak yaptık.", "Her algoritmanın bir girdisi, adımları ve bir çıktısı vardır."),
            new LearnedLine("Al, kalıba dök, boya, gönder diye adımları dizdik.", "Adımların sırası değişirse sonuç bozulur."),
            new LearnedLine("Dedemin tarifini akış şemasıyla karşılaştırdık.", "Planla programı karşılaştırarak hataları bulur ve düzeltiriz."),
        },
        ["2"] = new[]
        {
            new LearnedLine("\"Yağmur yağıyorsa şemsiye al\" örneğini düşündük.", "Koşul, cevabı evet ya da hayır olan bir sorudur."),
            new LearnedLine("Kırmızıları A'ya, yeşilleri B'ye ayırdık.", "\"Eğer … ise / değilse\" ile program duruma göre yol seçer."),
            new LearnedLine("Aynı oyuncaklarda VE ile VEYA'yı denedik.", "VE'de iki koşul da doğru olmalı, VEYA'da biri yeter."),
            new LearnedLine("\"Bozuk mu?\" sorusunu en başa aldık.", "Koşulların sırası sonucu değiştirir."),
        },
        ["3"] = new[]
        {
            new LearnedLine("Her oyuncak için aynı blokları yazdığımızı fark ettik.", "Tekrar eden adımları bulmak, döngü kurmanın ilk adımıdır."),
            new LearnedLine("\"6 kez tekrarla\" ve \"bant boşalana kadar tekrarla\" bloklarını kullandık.", "Döngü ya belli sayıda ya da bir koşul sağlanana kadar döner."),
            new LearnedLine("Döngünün içine \"eğer\" bloğu koyduk.", "Döngü ile koşul birlikte her oyuncağa ayrı karar verir."),
            new LearnedLine("24 blokluk işi birkaç blokla yaptık.", "Döngülü program daha kısa ve daha kolay okunur."),
        },
        ["4"] = new[]
        {
            new LearnedLine("Makinenin aklında tutacağı bir sayaç kullandık.", "Değişken, bir değeri saklamak için kullanılır."),
            new LearnedLine("\"sayaç = 4\" bloğuyla sayaca sayı verdik.", "Bir değişkene değer atayabiliriz."),
            new LearnedLine("Döngüyü \"sayaç\" kere döndürdük.", "Değişken, döngünün kaç kez döneceğini belirleyebilir."),
            new LearnedLine("Tabeladaki sayacı adım adım izledik.", "Değişkeni izleyerek programın sonucunu tahmin ederiz."),
        },
    };

    /// <summary>Aşamanın notu boşsa doldurur.</summary>
    public static void Fill(LevelData level)
    {
        if (level == null || level.HasLearned) return;
        if (!Notes.TryGetValue(level.id, out var n)) return;
        level.learnedDid = n.did;
        level.learnedWhat = n.what;
    }

    /// <summary>Bölüm özeti boşsa (ya da overwrite istenirse) doldurur.</summary>
    public static void Fill(ChapterData chapter, bool overwrite = false)
    {
        if (chapter == null) return;
        if (!overwrite && chapter.learned != null && chapter.learned.Count > 0) return;
        if (!Summaries.TryGetValue(chapter.id, out LearnedLine[] lines)) return;
        chapter.learned = new List<LearnedLine>();
        foreach (LearnedLine l in lines) chapter.learned.Add(new LearnedLine(l.did, l.what));
    }
}
#endif

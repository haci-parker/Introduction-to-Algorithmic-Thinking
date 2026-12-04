using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Kursun puanları tek yerde: bölümün Usta Görevi ve test puanı, yıldızlar, karnenin doğrulama kodu.
/// Görev ekranının puan ekranları ve Hub'daki Mühendis Karnesi bunu kullanır.
/// </summary>
public static class CourseScore
{
    /// <summary>Usta Görevi (rubrik, 15'e ölçekli) ve test (ilk çözüş, 10 üzerinden) puanı.</summary>
    public static (float master, float test) ChapterPoints(ChapterData c)
    {
        LevelData master = c.levels.Find(l => l != null && l.isMaster);
        LevelProgress mp = master != null ? SaveSystem.Get(master.id) : null;
        float masterPts = mp != null && mp.rubricRaw >= 0f ? Rubric.ToMasterPoints(mp.rubricRaw) : 0f;
        int correct = Mathf.Max(0, SaveSystem.Get(c.QuizId).testCorrect);
        float testPts = c.quiz != null && c.quiz.Count > 0 ? Rubric.TestPoints * correct / (float)c.quiz.Count : 0f;
        return (masterPts, testPts);
    }

    /// <summary>Bölümün Usta Görevi yıldızı (0-3).</summary>
    public static int Stars(ChapterData c)
    {
        LevelData master = c.levels.Find(l => l != null && l.isMaster);
        return master != null ? SaveSystem.Get(master.id).stars : 0;
    }

    public static bool MasterDone(ChapterData c)
    {
        LevelData master = c.levels.Find(l => l != null && l.isMaster);
        return master != null && SaveSystem.IsCompleted(master.id);
    }

    public static bool TestDone(ChapterData c) => SaveSystem.Get(c.QuizId).testCorrect >= 0;

    /// <summary>
    /// 6 haneli doğrulama kodu: puanlardan ve yıldızlardan üretilir (FNV-1a). Puan değişirse kod da değişir;
    /// öğretmen aynı puanlarla kodu yeniden hesaplayıp karşılaştırabilir. Şifreleme değil, kolay kopyalamayı zorlaştırır.
    /// </summary>
    public static string VerificationCode(IList<ChapterData> chapters)
    {
        var sb = new System.Text.StringBuilder("bant-ustasi");
        foreach (ChapterData c in chapters)
        {
            (float m, float t) = ChapterPoints(c);
            sb.Append('|').Append(c.id).Append(':').Append(Mathf.RoundToInt(m * 10f))
              .Append(':').Append(Mathf.RoundToInt(t * 10f)).Append(':').Append(Stars(c));
        }
        uint h = 2166136261;
        foreach (char ch in sb.ToString()) { h ^= ch; h *= 16777619; }
        int code = (int)(h % 1000000);
        return (code / 1000).ToString("000") + " " + (code % 1000).ToString("000");
    }

    public static string Num(float v) => v % 1f == 0f ? v.ToString("0") : v.ToString("0.0").Replace('.', ',');
}

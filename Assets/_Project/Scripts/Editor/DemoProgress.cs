#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

/// <summary>
/// Gösterim için: bütün bölümleri 100 puanla bitmiş sayar, böylece Hub'da hiçbir oda kilitli kalmaz
/// ve öğretmene istenen görev açılabilir. Yalnızca Editor'deki kaydı değiştirir (WebGL sürümüne dokunmaz).
/// Geri almak için: Bant Ustası > Araçlar > İlerleme kaydını sil.
/// </summary>
public static class DemoProgress
{
    [MenuItem("Bant Ustası/Araçlar/Bütün bölümleri tamamla (100 puan)", false, 102)]
    public static void CompleteAll()
    {
        if (!EditorUtility.DisplayDialog("Bant Ustası",
                "Bütün görevler ve testler tamamlanmış, Usta Görevleri 3 yıldız ve tam puan sayılacak (toplam 100). " +
                "Kayıtlı programlar korunur. Geri almak için \"İlerleme kaydını sil\".",
                "Tamamla", "Vazgeç")) return;

        string[] paths =
        {
            LevelDataBuilder.Chapter1Path, LevelDataBuilder.Chapter2Path,
            LevelDataBuilder.Chapter3Path, LevelDataBuilder.Chapter4Path,
        };

        int chapters = 0;
        foreach (string path in paths)
        {
            var c = AssetDatabase.LoadAssetAtPath<ChapterData>(path);
            if (c == null) continue;
            chapters++;

            foreach (LevelData l in c.levels)
            {
                if (l == null) continue;
                LevelProgress p = SaveSystem.Get(l.id);
                p.completed = true;
                p.attempts = 1;
                p.maxHintLevel = 0;
                if (l.isMaster)
                {
                    p.stars = 3;
                    p.rubricRaw = Rubric.MasterRaw; // 50/50 → 15 puan
                }
            }

            if (c.quiz != null && c.quiz.Count > 0)
            {
                LevelProgress q = SaveSystem.Get(c.QuizId);
                q.completed = true;
                q.testCorrect = c.quiz.Count; // hepsi ilk seferde doğru → 10 puan
                q.attempts = Mathf.Max(1, q.attempts);
            }

            GameFlow.MarkWoken(c); // oda canlanma anı tekrar oynamasın, Hub'da hepsi yanık açılsın
        }

        SaveSystem.Save();
        Debug.Log("Gösterim kaydı: " + chapters + " bölüm tamamlandı, bütün odalar açık (100 puan).");
    }
}
#endif

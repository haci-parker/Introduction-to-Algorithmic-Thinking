using UnityEngine;

/// <summary>
/// Sahneler arası küçük not defteri: Hub hangi bölümü açtı, Task'tan hangi odaya dönülüyor.
/// Statik alanlar sahne değişiminde kaybolmaz. Kalıcı olan (oda canlandı mı) SaveSystem'de.
/// </summary>
public static class GameFlow
{
    public const string HubScene = "Hub";
    public const string TaskScene = "Task";

    /// <summary>Hub'dan Task'a geçerken açılacak bölümün sırası (0'dan). -1: Task kendisi seçer.</summary>
    public static int RequestedChapter = -1;

    /// <summary>Hub'da bitmiş bir adıma tıklanınca açılacak aşama (bölüm içindeki sıra, 0'dan).
    /// -1: Task ilk bitmemiş aşamayı açar. QuizStage: son aşama açılır ve giriş bitince test kâğıdı gelir.</summary>
    public static int RequestedStage = -1;
    public const int QuizStage = -2;

    /// <summary>Task'tan Hub'a dönülürken kameranın yakından başlayacağı oda. -1: Hub uzaktan açılır.</summary>
    public static int ReturnRoom = -1;

    /// <summary>Build Settings'te Hub var mı? Yoksa Task eski davranışla (bölümden bölüme) çalışır.</summary>
    public static bool HubAvailable => Application.CanStreamedLevelBeLoaded(HubScene);

    // Oda canlanması bir kez oynar; kaydı LevelProgress listesinde "oda-N" kimliğiyle tutulur
    // (ayrı bir kayıt yapısı açmamak için: completed = canlandı).
    static string WakeId(ChapterData c) => "oda-" + c.id;
    public static bool HasWoken(ChapterData c) => SaveSystem.IsCompleted(WakeId(c));
    public static void MarkWoken(ChapterData c)
    {
        SaveSystem.Get(WakeId(c)).completed = true;
        SaveSystem.Save();
    }

    /// <summary>Bölümün bütün görevleri ve testi bitti mi (TaskScreenUI ile aynı kural).</summary>
    public static bool ChapterFinished(ChapterData c)
    {
        if (c == null) return false;
        foreach (LevelData l in c.levels)
            if (l != null && !SaveSystem.IsCompleted(l.id)) return false;
        return c.quiz == null || c.quiz.Count == 0 || SaveSystem.Get(c.QuizId).testCorrect >= 0;
    }
}

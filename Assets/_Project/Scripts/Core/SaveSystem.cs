using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Bir görevin ilerlemesi.</summary>
[Serializable]
public class LevelProgress
{
    public string id;
    public bool completed;
    public int stars;            // yalnızca Usta Görevi (0-3), en iyi sonuç
    public int attempts;         // Çalıştır / Adım adım sayısı (tamamlanana kadar)
    public int maxHintLevel;     // kullanılan en yüksek ipucu kademesi (0 = hiç)
    public bool usedStepMode;
    public int testCorrect = -1;   // bölüm testi: ilk seçimde doğru sayısı (-1: yapılmadı)
    public float rubricRaw = -1f;  // Usta Görevi rubriği, 50 üzerinden (-1: hesaplanmadı). Öğrenciye testten sonra gösterilir.
    public string programJson;   // öğrencinin son programı
    public float videoWatched;   // bölüm videosu: izlenen en ileri nokta (sn). İleri sarma buraya kadar serbest.
}

[Serializable]
public class ProgressData
{
    public List<LevelProgress> levels = new();
}

/// <summary>
/// İlerleme, yıldızlar ve programlar JSON olarak PlayerPrefs'te.
/// WebGL'de PlayerPrefs tarayıcının IndexedDB'sine yazılır; sayfa yenilenince kaybolmaz.
/// </summary>
public static class SaveSystem
{
    const string Key = "bant-ustasi/progress/v1";
    static ProgressData data;

    public static ProgressData Data
    {
        get
        {
            if (data == null) Load();
            return data;
        }
    }

    public static LevelProgress Get(string levelId)
    {
        foreach (LevelProgress p in Data.levels)
            if (p.id == levelId) return p;
        var created = new LevelProgress { id = levelId };
        Data.levels.Add(created);
        return created;
    }

    public static bool IsCompleted(string levelId)
    {
        foreach (LevelProgress p in Data.levels)
            if (p.id == levelId) return p.completed;
        return false;
    }

    public static void Load()
    {
        string json = PlayerPrefs.GetString(Key, "");
        data = string.IsNullOrEmpty(json) ? new ProgressData() : JsonUtility.FromJson<ProgressData>(json) ?? new ProgressData();
    }

    public static void Save()
    {
        PlayerPrefs.SetString(Key, JsonUtility.ToJson(Data));
        PlayerPrefs.Save();
    }

    public static void ResetAll()
    {
        data = new ProgressData();
        PlayerPrefs.DeleteKey(Key);
        PlayerPrefs.Save();
    }
}

/// <summary>Usta Görevi yıldızları (Docs/GameDesign.md "Değerlendirme").</summary>
public static class StarRules
{
    public const int MaxAttemptsForSecondStar = 5;
    public const int MaxHintLevelForThirdStar = 1; // ilk ipucu yön gösterir, çözümü vermez

    public static bool FirstStar(bool completed) => completed;
    public static bool SecondStar(int attempts, bool usedStepMode) => attempts <= MaxAttemptsForSecondStar || usedStepMode;
    public static bool ThirdStar(int maxHintLevel) => maxHintLevel <= MaxHintLevelForThirdStar;

    /// <summary>★ işi tamamla · ★ en fazla 5 denemede ya da adım adım modla · ★ ipucusuz ya da yalnızca 1. ipucuyla.</summary>
    public static int Count(int attempts, bool usedStepMode, int maxHintLevel) =>
        1 + (SecondStar(attempts, usedStepMode) ? 1 : 0) + (ThirdStar(maxHintLevel) ? 1 : 0);
}

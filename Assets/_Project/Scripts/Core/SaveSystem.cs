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
    public string programJson;   // öğrencinin son programı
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
    public const int MaxAttemptsForSecondStar = 3;

    public static bool FirstStar(bool completed) => completed;
    public static bool SecondStar(int attempts) => attempts <= MaxAttemptsForSecondStar;
    public static bool ThirdStar(int maxHintLevel) => maxHintLevel == 0;

    /// <summary>★ işi tamamla · ★ en fazla 3 denemede · ★ ipucu kullanmadan.</summary>
    public static int Count(int attempts, int maxHintLevel) =>
        1 + (SecondStar(attempts) ? 1 : 0) + (ThirdStar(maxHintLevel) ? 1 : 0);
}

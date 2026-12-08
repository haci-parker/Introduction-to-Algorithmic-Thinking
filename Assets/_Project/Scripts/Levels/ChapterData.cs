using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Bir bölüm: oda, kazanımlar, video, aşamalar ve Usta Görevi, yansıtma sorusu.
/// Dosyalar Assets/_Project/Data/Chapters altında.
/// </summary>
[CreateAssetMenu(menuName = "Bant Ustası/Bölüm (ChapterData)", fileName = "Chapter")]
public class ChapterData : ScriptableObject
{
    public string id;                  // "1"
    public string chapterName;         // "Bölüm 1"
    public string roomName;            // "Kalıp ve Boya Odası"
    public string topic;               // "Algoritma"
    [TextArea(1, 3)] public List<string> outcomes = new();
    [Tooltip("StreamingAssets/Videos altındaki dosya adı (Katman 5)")]
    public string videoFile;
    [Tooltip("Sırayla: aşamalar, en sonda Usta Görevi")]
    public List<LevelData> levels = new();
    [TextArea(2, 4)] public string reflectionQuestion;
    [TextArea(2, 4)] public string completeMessage;   // Usta Görevi bitince Defne

    [Header("Test: Defne'nin \"Makine Notlarım\" kâğıdı")]
    [TextArea(2, 4)] public string quizHandOver;      // kâğıdı verirken Defne
    public List<QuizQuestion> quiz = new();

    [Header("Bölüm sonu: \"Bu bölümde neler öğrendik?\" (kazanım sırasıyla)")]
    public List<LearnedLine> learned = new();

    public string QuizId => id + "-test";             // kayıt anahtarı
}

/// <summary>Bölüm sonu özetinde bir satır: ne yaptık → ne öğrendik.</summary>
[System.Serializable]
public class LearnedLine
{
    [TextArea(1, 3)] public string did;
    [TextArea(1, 3)] public string what;

    public LearnedLine() { }
    public LearnedLine(string did, string what) { this.did = did; this.what = what; }
}

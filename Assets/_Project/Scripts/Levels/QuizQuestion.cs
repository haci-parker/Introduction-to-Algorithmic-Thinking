using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Bölüm testinin bir sorusu. Defne'nin "Makine Notlarım" kâğıdında çıkar;
/// öğrenci şıkkı işaretler, kâğıt verilince Defne yanlışlar için açıklama yapar.
/// </summary>
[Serializable]
public class QuizQuestion
{
    public enum Figure { None, Steps, Program, Flowchart }

    [TextArea(1, 3)] public string prompt;
    [Tooltip("Soru metninin altında çizilen küçük şekil")]
    public Figure figure;
    [Tooltip("Şeklin satırları. Program için blok adı (BlockType) ve ayarı: \"Paint:Red\", \"Mold:Car\", \"Send:A\"")]
    public List<string> figureLines = new();
    public List<string> options = new();
    public int correct;
    [Tooltip("Her şık için Defne'nin açıklaması (doğru şık için kısa onay)")]
    [TextArea(1, 3)] public List<string> explanations = new();
}

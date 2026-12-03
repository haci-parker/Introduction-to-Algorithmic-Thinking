using System;
using UnityEngine.UIElements;

/// <summary>
/// "Puanlama" paneli: Usta Görevi rubriği, test ve yansıtma puanları.
/// Fabrika, video ve test ekranlarından aynı panel açılır: RubricPanel.Show(kök).
/// Kök, ".root" sınıflı öğe olmalı ki stiller uygulansın.
/// Puanın kendisi burada yok; öğrenci puanını testten sonra karnede görür.
/// </summary>
public static class RubricPanel
{
    public static VisualElement Show(VisualElement root, Action onClose = null)
    {
        var overlay = new VisualElement();
        overlay.AddToClassList("rubric-overlay");

        var box = new VisualElement();
        box.AddToClassList("rubric-box");
        overlay.Add(box);

        void Close()
        {
            overlay.RemoveFromHierarchy();
            onClose?.Invoke();
        }
        // Arka plana basınca kapanır, kutuya basınca kapanmaz.
        overlay.RegisterCallback<ClickEvent>(e => { if (e.target == overlay) Close(); });

        box.Add(Text("PUANLAMA", "rubric-title"));
        box.Add(Text("Her bölümde puanın böyle hesaplanır. Puanını bölümün testinden sonra göreceksin.", "rubric-intro"));

        // ---- Usta Görevi ----
        box.Add(Section("Usta Görevi", Rubric.MasterPoints + " puan"));
        var table = new VisualElement();
        table.AddToClassList("rubric-table");
        table.Add(Row(true, "Ölçüt", "Usta (tam puan)", "Kalfa (yarım puan)", "Çırak (çeyrek puan)"));
        foreach (Rubric.Criterion c in Rubric.All)
            table.Add(Row(false, c.name + "\n" + c.points + " puan", c.usta, c.kalfa, c.cirak));
        box.Add(table);
        box.Add(Text("Bu dört ölçüt toplam " + Rubric.MasterRaw + " puandır; Usta Görevi puanına (" +
                     Rubric.MasterPoints + ") çevrilir.", "rubric-note"));

        // ---- Test ----
        box.Add(Section("Test", Rubric.TestPoints + " puan"));
        box.Add(Text(Rubric.TestQuestions + " soru, her biri " + Num(Rubric.TestPoints / (float)Rubric.TestQuestions) +
                     " puan. Puanın testi ilk çözüşünden gelir; sonra istediğin kadar tekrar çözebilirsin.", "rubric-line"));

        // ---- Yansıtma ----
        box.Add(Section("Yansıtma", "+" + Num(Rubric.ReflectionBonus) + " bonus"));
        box.Add(Text("Defne'nin sorusuna en az 10 kelimelik bir cevap yazarsan bonus puan kazanırsın.", "rubric-line"));

        box.Add(Text("Yıldızlar puana katılmaz; görevi nasıl yaptığını gösterir.", "rubric-note"));

        var close = new Button(Close) { text = "Kapat" };
        close.AddToClassList("btn");
        close.AddToClassList("rubric-close");
        box.Add(close);

        root.Add(overlay);
        return overlay;
    }

    static string Num(float v) => v % 1f == 0f ? v.ToString("0") : v.ToString("0.0").Replace('.', ',');

    static Label Text(string text, string cls)
    {
        var l = new Label(text);
        l.AddToClassList(cls);
        return l;
    }

    static VisualElement Section(string title, string points)
    {
        var row = new VisualElement();
        row.AddToClassList("rubric-section");
        row.Add(Text(title, "rubric-section-title"));
        row.Add(Text(points, "rubric-section-points"));
        return row;
    }

    static VisualElement Row(bool header, params string[] cells)
    {
        var row = new VisualElement();
        row.AddToClassList("rubric-row");
        if (header) row.AddToClassList("header");
        for (int i = 0; i < cells.Length; i++)
        {
            var cell = Text(cells[i], "rubric-cell");
            if (i == 0) cell.AddToClassList("first");
            else cell.AddToClassList(i == 1 ? "usta" : i == 2 ? "kalfa" : "cirak");
            row.Add(cell);
        }
        return row;
    }
}

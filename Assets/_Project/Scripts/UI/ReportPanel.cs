using System.Collections.Generic;
using UnityEngine.UIElements;

/// <summary>
/// Mühendis Karnesi (Docs/GameDesign.md): her oda için yıldız, Usta Görevi ve test puanı, toplam (100),
/// rozetler ve 6 haneli doğrulama kodu. Öğrenci ekran görüntüsünü öğretmenine gönderir.
/// Puanlama panelinin kutusunu ve stillerini kullanır; kök ".root" sınıflı öğe olmalı.
/// </summary>
public static class ReportPanel
{
    public static VisualElement Show(VisualElement root, IList<ChapterData> chapters)
    {
        var overlay = new VisualElement();
        overlay.AddToClassList("rubric-overlay");
        var box = new VisualElement();
        box.AddToClassList("rubric-box");
        box.AddToClassList("report-box");
        overlay.Add(box);

        void Close() => overlay.RemoveFromHierarchy();
        overlay.RegisterCallback<ClickEvent>(e => { if (e.target == overlay) Close(); });

        box.Add(Text("MÜHENDİS KARNESİ", "rubric-title"));
        box.Add(Text("Çarkçı Oyuncak Fabrikası · Bant Ustası", "rubric-intro"));

        // ---- Puan tablosu ----
        var table = new VisualElement();
        table.AddToClassList("rubric-table");
        table.Add(Header("Oda", "Yıldız", "Usta Görevi", "Test", "Toplam"));

        float total = 0f;
        int finished = 0;
        for (int i = 0; i < chapters.Count; i++)
        {
            ChapterData c = chapters[i];
            (float m, float t) = CourseScore.ChapterPoints(c);
            bool masterDone = CourseScore.MasterDone(c), testDone = CourseScore.TestDone(c);
            if (GameFlow.ChapterFinished(c)) finished++;
            total += m + t;

            var row = new VisualElement();
            row.AddToClassList("rubric-row");
            row.AddToClassList("report-row");
            row.Add(Cell((i + 1) + " · " + c.roomName, "first"));
            row.Add(StarsCell(masterDone ? CourseScore.Stars(c) : 0));
            row.Add(Cell(masterDone ? CourseScore.Num(m) + " / " + Rubric.MasterPoints : "—", "num"));
            row.Add(Cell(testDone ? CourseScore.Num(t) + " / " + Rubric.TestPoints : "—", "num"));
            row.Add(Cell(masterDone || testDone ? CourseScore.Num(m + t) + " / " + (Rubric.MasterPoints + Rubric.TestPoints) : "—", "num"));
            table.Add(row);
        }
        int max = (Rubric.MasterPoints + Rubric.TestPoints) * chapters.Count;
        var sum = new VisualElement();
        sum.AddToClassList("rubric-row");
        sum.AddToClassList("report-total");
        sum.Add(Cell("Toplam", "first"));
        sum.Add(Cell(CourseScore.Num(total) + " / " + max, "num"));
        table.Add(sum);
        box.Add(table);

        // ---- Rozetler: bitirilen her oda bir konu rozeti verir ----
        var badges = new VisualElement();
        badges.AddToClassList("report-badges");
        badges.Add(Text("Rozetler", "report-label"));
        foreach (ChapterData c in chapters)
        {
            var b = Text(string.IsNullOrEmpty(c.topic) ? c.roomName : c.topic, "report-badge");
            b.EnableInClassList("earned", GameFlow.ChapterFinished(c));
            badges.Add(b);
        }
        box.Add(badges);

        // ---- Doğrulama kodu ----
        var code = new VisualElement();
        code.AddToClassList("report-code");
        code.Add(Text("Doğrulama kodu", "report-label"));
        code.Add(Text(CourseScore.VerificationCode(chapters), "report-code-value"));
        box.Add(code);

        box.Add(Text(finished == chapters.Count
            ? "Tebrikler, bütün odalar çalışıyor! Bu ekranın görüntüsünü alıp öğretmenine gönder."
            : finished + " / " + chapters.Count + " oda bitti. Bütün odaları bitirince karnen tamamlanır.", "rubric-note"));

        var close = new Button(Close) { text = "Kapat" };
        close.AddToClassList("btn");
        close.AddToClassList("rubric-close");
        box.Add(close);

        root.Add(overlay);
        return overlay;
    }

    static Label Text(string text, string cls)
    {
        var l = new Label(text);
        l.AddToClassList(cls);
        return l;
    }

    static Label Cell(string text, string extra)
    {
        var l = Text(text, "rubric-cell");
        l.AddToClassList("report-cell");
        if (!string.IsNullOrEmpty(extra)) l.AddToClassList(extra);
        return l;
    }

    static VisualElement Header(params string[] cells)
    {
        var row = new VisualElement();
        row.AddToClassList("rubric-row");
        row.AddToClassList("header");
        for (int i = 0; i < cells.Length; i++) row.Add(Cell(cells[i], i == 0 ? "first" : "num"));
        return row;
    }

    static VisualElement StarsCell(int stars)
    {
        var cell = new VisualElement();
        cell.AddToClassList("rubric-cell");
        cell.AddToClassList("report-cell");
        cell.AddToClassList("report-stars");
        for (int s = 0; s < 3; s++)
        {
            var star = new StarElement { Filled = s < stars };
            star.AddToClassList("report-star");
            cell.Add(star);
        }
        return cell;
    }
}

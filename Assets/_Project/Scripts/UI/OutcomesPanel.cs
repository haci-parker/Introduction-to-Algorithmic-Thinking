using System;
using System.Collections.Generic;
using UnityEngine.UIElements;

/// <summary>
/// "Kazanımlar" paneli: kursun genel amacı ve her bölümün kazanımları (ChapterData.outcomes).
/// Puanlama paneliyle aynı görünüm (TaskScreen.uss'teki rubric-* sınıfları).
/// Kök, ".root" sınıflı öğe olmalı ki stiller uygulansın.
/// </summary>
public static class OutcomesPanel
{
    public const string CourseGoal =
        "Bir problemi adımlara bölersin. Sıra, koşul, döngü ve değişken kullanarak algoritma tasarlar, " +
        "algoritmadaki hataları ayıklarsın.";

    public static VisualElement Show(VisualElement root, IList<ChapterData> chapters, Action onClose = null)
    {
        var overlay = new VisualElement();
        overlay.AddToClassList("rubric-overlay");

        var box = new VisualElement();
        box.AddToClassList("rubric-box");
        box.style.maxHeight = Length.Percent(92);
        overlay.Add(box);

        void Close()
        {
            overlay.RemoveFromHierarchy();
            onClose?.Invoke();
        }
        overlay.RegisterCallback<ClickEvent>(e => { if (e.target == overlay) Close(); });

        box.Add(Text("KAZANIMLAR", "rubric-title"));
        box.Add(Text("Bu kursun sonunda: " + CourseGoal, "rubric-intro"));

        // Liste uzarsa kutu ekranı taşmasın, kaydırılsın.
        var scroll = new ScrollView(ScrollViewMode.Vertical);
        scroll.style.flexShrink = 1;
        box.Add(scroll);

        foreach (ChapterData c in chapters)
        {
            if (c == null) continue;
            scroll.Add(Section(c.chapterName + " · " + c.topic, c.roomName));
            if (c.outcomes == null) continue;
            for (int i = 0; i < c.outcomes.Count; i++)
            {
                Label line = Text((i + 1) + ". " + c.outcomes[i], "rubric-line");
                line.style.marginBottom = 3;
                scroll.Add(line);
            }
        }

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

    static VisualElement Section(string title, string right)
    {
        var row = new VisualElement();
        row.AddToClassList("rubric-section");
        row.Add(Text(title, "rubric-section-title"));
        row.Add(Text(right, "rubric-section-points"));
        return row;
    }
}

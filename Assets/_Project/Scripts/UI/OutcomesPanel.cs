using System;
using System.Collections.Generic;
using UnityEngine.UIElements;

/// <summary>
/// "Kazanımlar" paneli: kursun genel amacı ve her bölümün kazanımları (ChapterData.outcomes).
/// Puanlama paneliyle aynı görünüm (TaskScreen.uss'teki rubric-* sınıfları).
/// Her kazanımın altında kursun neresinde çalışıldığı küçük etiketlerle yazılır (Video, Aşama, Usta Görevi, Test).
/// Kök, ".root" sınıflı öğe olmalı ki stiller uygulansın.
/// </summary>
public static class OutcomesPanel
{
    public const string CourseGoal =
        "Bir problemi adımlara bölersin. Sıra, koşul, döngü ve değişken kullanarak algoritma tasarlar, " +
        "algoritmadaki hataları ayıklarsın.";

    // Bölüm id → her kazanım için (ChapterData.outcomes ile aynı sırada) geçtiği yerler.
    // Kazanımlar ya da görevler değişirse burası da güncellenmeli (Docs/GameDesign.md "Kazanımlar").
    static readonly Dictionary<string, string[][]> Places = new()
    {
        ["1"] = new[]
        {
            new[] { "Video", "Test 1. soru" },
            new[] { "Video", "Aşama 2", "Test 2. soru" },
            new[] { "Aşama 1", "Aşama 2", "Test 3. soru" },
            new[] { "Usta Görevi", "Test 4. soru" },
        },
        ["2"] = new[]
        {
            new[] { "Video", "Test 1. soru" },
            new[] { "Video", "Aşama 1" },
            new[] { "Aşama 2", "Aşama 3", "Test 2. soru", "Test 3. soru" },
            new[] { "Usta Görevi", "Test 4. soru" },
        },
        ["3"] = new[]
        {
            new[] { "Video", "Aşama 1", "Test 1. soru" },
            new[] { "Aşama 1", "Aşama 2", "Test 2. soru", "Test 3. soru", "Test 4. soru" },
            new[] { "Usta Görevi" },
            new[] { "Aşama 1" },
        },
        ["4"] = new[]
        {
            new[] { "Video", "Test 1. soru" },
            new[] { "Aşama 1" },
            new[] { "Aşama 1", "Aşama 2", "Test 2. soru" },
            new[] { "Usta Görevi", "Test 3. soru", "Test 4. soru" },
        },
    };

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
                line.style.marginBottom = 2;
                scroll.Add(line);
                if (Places.TryGetValue(c.id ?? "", out string[][] places) && i < places.Length)
                    scroll.Add(PlaceChips(places[i]));
            }
        }

        var close = new Button(Close) { text = "Kapat" };
        close.AddToClassList("btn");
        close.AddToClassList("rubric-close");
        box.Add(close);

        root.Add(overlay);
        return overlay;
    }

    // "Nerede:" + küçük etiketler. Usta Görevi ve Test kendi renginde.
    static VisualElement PlaceChips(string[] places)
    {
        var row = new VisualElement();
        row.AddToClassList("outcome-places");
        row.Add(Text("Nerede:", "outcome-places-label"));
        foreach (string p in places)
        {
            Label chip = Text(p, "outcome-chip");
            if (p.StartsWith("Usta")) chip.AddToClassList("usta");
            else if (p.StartsWith("Test")) chip.AddToClassList("test");
            else if (p == "Video") chip.AddToClassList("video");
            row.Add(chip);
        }
        return row;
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

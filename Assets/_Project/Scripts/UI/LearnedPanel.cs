using System;
using System.Collections.Generic;
using UnityEngine.UIElements;

/// <summary>
/// Defne'nin "ne yaptık → ne öğrendik" kartları. İkisi de ekranın ortasında açılır.
///  - ShowNote: aşama ya da Usta Görevi bitince (LevelData.learnedDid / learnedWhat).
///  - ShowSummary: bölüm sonunda, kazanım sırasıyla (ChapterData.learned).
/// Kök, ".root" sınıflı öğe olmalı ki stiller uygulansın (TaskScreen.uss'teki learned-* sınıfları).
/// </summary>
public static class LearnedPanel
{
    public static VisualElement ShowNote(VisualElement root, LevelData level, Action onClose = null)
    {
        VisualElement overlay = Overlay(root, out VisualElement box, onClose, out Action close);
        box.AddToClassList("note");

        var head = new VisualElement();
        head.AddToClassList("learned-head");
        var portrait = new VisualElement();
        portrait.AddToClassList("learned-portrait");
        head.Add(portrait);
        var headText = new VisualElement();
        headText.AddToClassList("learned-head-text");
        headText.Add(Text("DEFNE'NİN NOTU", "learned-title"));
        headText.Add(Text(level.stageName + " tamam!", "learned-sub"));
        head.Add(headText);
        box.Add(head);

        if (!string.IsNullOrEmpty(level.learnedDid)) box.Add(Part("Ne yaptık?", level.learnedDid, false));
        box.Add(Part("Ne öğrendik?", level.learnedWhat, true));

        box.Add(Button("Devam", close));
        return overlay;
    }

    public static VisualElement ShowSummary(VisualElement root, ChapterData chapter, Action onClose = null)
    {
        VisualElement overlay = Overlay(root, out VisualElement box, onClose, out Action close);
        box.AddToClassList("summary");

        var head = new VisualElement();
        head.AddToClassList("learned-head");
        var portrait = new VisualElement();
        portrait.AddToClassList("learned-portrait");
        portrait.AddToClassList("cheer");
        head.Add(portrait);
        var headText = new VisualElement();
        headText.AddToClassList("learned-head-text");
        headText.Add(Text("BU BÖLÜMDE NELER ÖĞRENDİK?", "learned-title"));
        headText.Add(Text(chapter.chapterName + " · " + chapter.roomName + " · " + chapter.topic, "learned-sub"));
        head.Add(headText);
        box.Add(head);

        var cols = new VisualElement();
        cols.AddToClassList("learned-row");
        cols.AddToClassList("header");
        cols.Add(Text("", "learned-check"));
        cols.Add(Text("Ne yaptık?", "learned-did"));
        cols.Add(Text("", "learned-arrow"));
        cols.Add(Text("Ne öğrendik?", "learned-what"));
        box.Add(cols);

        // Satırlar tek tek belirir; her satırın numarası yeşil yanar (✓ yazı tipinde yok).
        var rows = new List<VisualElement>();
        foreach (LearnedLine line in chapter.learned)
        {
            if (line == null) continue;
            var row = new VisualElement();
            row.AddToClassList("learned-row");
            row.AddToClassList("hidden");
            row.Add(Text((rows.Count + 1).ToString(), "learned-check"));
            row.Add(Text(line.did, "learned-did"));
            row.Add(Text("→", "learned-arrow"));
            row.Add(Text(line.what, "learned-what"));
            box.Add(row);
            rows.Add(row);
        }
        for (int i = 0; i < rows.Count; i++)
        {
            VisualElement r = rows[i];
            box.schedule.Execute(() => r.RemoveFromClassList("hidden")).StartingIn(350 + i * 450);
        }

        box.Add(Button("Tamam", close));
        return overlay;
    }

    static VisualElement Overlay(VisualElement root, out VisualElement box, Action onClose, out Action close)
    {
        var overlay = new VisualElement();
        overlay.AddToClassList("learned-overlay");
        var b = new VisualElement();
        b.AddToClassList("learned-box");
        overlay.Add(b);
        box = b;

        bool closed = false;
        close = () =>
        {
            if (closed) return;
            closed = true;
            overlay.RemoveFromHierarchy();
            onClose?.Invoke();
        };
        root.Add(overlay);
        // Bir kare küçük dursun, sonra yaylanarak büyüsün.
        overlay.schedule.Execute(() => overlay.AddToClassList("visible")).StartingIn(30);
        return overlay;
    }

    static VisualElement Part(string label, string text, bool strong)
    {
        var part = new VisualElement();
        part.AddToClassList("learned-part");
        if (strong) part.AddToClassList("strong");
        part.Add(Text(label, "learned-label"));
        part.Add(Text(text, "learned-text"));
        return part;
    }

    static Button Button(string text, Action onClick)
    {
        var b = new Button(onClick) { text = text };
        b.AddToClassList("btn");
        b.AddToClassList("btn-run");
        b.AddToClassList("learned-close");
        return b;
    }

    static Label Text(string text, string cls)
    {
        var l = new Label(text);
        l.AddToClassList(cls);
        return l;
    }
}

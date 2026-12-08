using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// Bölüm videosunun oynatıcısı. Videolar henüz hazır değil: siyah ekran, oynat simgesi ve
/// "yakında" notu görünür, hiçbir şey oynamaz. Video gelince VideoPlayer + RenderTexture buraya bağlanır.
/// Kök, ".root" sınıflı öğe olmalı ki stiller uygulansın (Hub.uss "video-*").
/// </summary>
public static class VideoPanel
{
    public static VisualElement Show(VisualElement root, string title)
    {
        var overlay = new VisualElement();
        overlay.AddToClassList("rubric-overlay");
        var box = new VisualElement();
        box.AddToClassList("video-box");
        overlay.Add(box);
        overlay.RegisterCallback<ClickEvent>(e => { if (e.target == overlay) overlay.RemoveFromHierarchy(); });

        var t = new Label("Video · " + title);
        t.AddToClassList("video-title");
        box.Add(t);

        var screen = new VisualElement();
        screen.AddToClassList("video-screen");
        var play = new VisualElement();
        play.AddToClassList("video-play");
        play.generateVisualContent += DrawPlay;
        screen.Add(play);
        var note = new Label("Bu bölümün videosu yakında burada olacak.");
        note.AddToClassList("video-note");
        screen.Add(note);
        box.Add(screen);

        var bar = new VisualElement();
        bar.AddToClassList("video-bar");
        var time0 = new Label("0:00");
        time0.AddToClassList("video-time");
        bar.Add(time0);
        var track = new VisualElement();
        track.AddToClassList("video-track");
        bar.Add(track);
        var time1 = new Label("--:--");
        time1.AddToClassList("video-time");
        bar.Add(time1);
        var close = new Button(() => overlay.RemoveFromHierarchy()) { text = "Kapat" };
        close.AddToClassList("btn");
        close.AddToClassList("rubric-close");
        bar.Add(close);
        box.Add(bar);

        root.Add(overlay);
        return overlay;
    }

    // Oynat üçgeni (fontta ▶ olmayabilir).
    static void DrawPlay(MeshGenerationContext ctx)
    {
        Rect r = ctx.visualElement.contentRect;
        if (r.width <= 0f) return;
        var p = ctx.painter2D;
        p.fillColor = new Color(1f, 1f, 1f, 0.85f);
        p.BeginPath();
        p.MoveTo(new Vector2(r.width * 0.38f, r.height * 0.28f));
        p.LineTo(new Vector2(r.width * 0.74f, r.height * 0.5f));
        p.LineTo(new Vector2(r.width * 0.38f, r.height * 0.72f));
        p.ClosePath();
        p.Fill();
    }
}

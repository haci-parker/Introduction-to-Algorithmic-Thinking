using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.Video;

/// <summary>
/// Bölüm videosunun oynatıcısı. Video StreamingAssets/Videos altından URL ile oynar (WebGL'de de çalışır).
/// VideoPlayer bir RenderTexture'a çizer, UI Toolkit o dokuyu ekranda gösterir.
/// Ekrana tıklamak oynat / duraklat, çubuğa tıklamak o noktaya atlar. Dosya yoksa "yakında" notu görünür.
/// Sarma kuralı: geri sarmak her zaman serbest; ileri sarmak yalnızca daha önce izlenen en ileri noktaya kadar.
/// İlk kez izleyen ileri saramaz. İzlenen nokta SaveSystem'e ("video/" + dosya) yazılır, sayfa yenilenince kaybolmaz.
/// Video sonuna kadar izlenince kayıt "completed" olur; Hub'daki Video adımı ancak o zaman tamamlanır.
/// "Tam ekran" düğmesi oynatıcıyı bütün ekrana yayar (WebGL'de tarayıcıyı da tam ekrana alır).
/// Kök, ".root" sınıflı öğe olmalı ki stiller uygulansın (Hub.uss "video-*").
/// </summary>
public static class VideoPanel
{
    public static string SaveId(string file) => "video/" + file;

    public static VisualElement Show(VisualElement root, string title, string file, System.Action onClosed = null)
    {
        var overlay = new VisualElement();
        overlay.AddToClassList("rubric-overlay");
        var box = new VisualElement();
        box.AddToClassList("video-box");
        overlay.Add(box);

        var t = new Label("Video · " + title);
        t.AddToClassList("video-title");
        box.Add(t);

        var screen = new VisualElement();
        screen.AddToClassList("video-screen");
        var image = new VisualElement();
        image.AddToClassList("video-image");
        image.pickingMode = PickingMode.Ignore;
        screen.Add(image);
        var play = new VisualElement();
        play.AddToClassList("video-play");
        play.pickingMode = PickingMode.Ignore;
        play.generateVisualContent += DrawPlay;
        screen.Add(play);
        var note = new Label("Video yükleniyor...");
        note.AddToClassList("video-note");
        note.pickingMode = PickingMode.Ignore;
        screen.Add(note);
        box.Add(screen);

        var bar = new VisualElement();
        bar.AddToClassList("video-bar");
        var time0 = new Label("0:00");
        time0.AddToClassList("video-time");
        bar.Add(time0);
        var track = new VisualElement();
        track.AddToClassList("video-track");
        var seen = new VisualElement();
        seen.AddToClassList("video-seen");
        seen.pickingMode = PickingMode.Ignore;
        track.Add(seen);
        var fill = new VisualElement();
        fill.AddToClassList("video-fill");
        fill.pickingMode = PickingMode.Ignore;
        track.Add(fill);
        bar.Add(track);
        var time1 = new Label("--:--");
        time1.AddToClassList("video-time");
        bar.Add(time1);
        box.Add(bar);

        // Oynatıcı: sahnede görünmeyen bir nesne; panel kapanınca silinir.
        var go = new GameObject("VideoPanelPlayer");
        var rt = new RenderTexture(1920, 1080, 0);
        var vp = go.AddComponent<VideoPlayer>();
        vp.playOnAwake = false;
        vp.source = VideoSource.Url;
        vp.url = Application.streamingAssetsPath + "/Videos/" + file;
        vp.renderMode = VideoRenderMode.RenderTexture;
        vp.targetTexture = rt;
        vp.audioOutputMode = VideoAudioOutputMode.Direct;
        vp.aspectRatio = VideoAspectRatio.FitInside;
        bool failed = string.IsNullOrEmpty(file);
        LevelProgress progress = failed ? null : SaveSystem.Get(SaveId(file));
        float savedAt = progress != null ? progress.videoWatched : 0f;

        // İzlenen en ileri noktayı güncelle; 5 saniyede bir ve kapanırken kaydet.
        void Remember(double t, bool force)
        {
            if (progress == null) return;
            progress.videoWatched = Mathf.Max(progress.videoWatched, (float)t);
            // Sonuna kadar izlendi (son 1,5 saniye sayılmaz): Video adımı tamam.
            if (!progress.completed && vp.length > 0 && progress.videoWatched >= vp.length - 1.5)
            {
                progress.completed = true;
                force = true;
            }
            if (force || progress.videoWatched - savedAt >= 5f)
            {
                savedAt = progress.videoWatched;
                SaveSystem.Save();
            }
        }
        vp.errorReceived += (_, msg) =>
        {
            failed = true;
            // Video açılamazsa öğrenci takılmasın: adım tamam sayılır.
            if (progress != null && !progress.completed)
            {
                progress.completed = true;
                SaveSystem.Save();
            }
            note.text = "Bu bölümün videosu yakında burada olacak.";
            play.style.display = DisplayStyle.Flex;
            Debug.LogWarning("Video açılamadı: " + msg);
        };
        vp.prepareCompleted += p =>
        {
            note.style.display = DisplayStyle.None;
            image.style.backgroundImage = Background.FromRenderTexture(rt);
            time1.text = Clock(p.length);
            p.Play();
        };
        vp.loopPointReached += p => Remember(p.length, true);
        if (failed) note.text = "Bu bölümün videosu yakında burada olacak.";
        else vp.Prepare();

        bool full = false;
        Button fullBtn = null;
        void SetFull(bool on)
        {
            full = on;
            overlay.EnableInClassList("video-full", on);
            if (fullBtn != null) fullBtn.text = on ? "Küçült" : "Tam ekran";
            // WebGL: tarayıcı tam ekranı bir tıklamanın ardından açılır/kapanır.
            if (Screen.fullScreen != on) Screen.fullScreen = on;
        }

        void Close()
        {
            if (full) SetFull(false);
            if (go != null && vp.isPrepared) Remember(vp.time, true);
            if (go != null) Object.Destroy(go);
            rt.Release();
            Object.Destroy(rt);
            overlay.RemoveFromHierarchy();
            onClosed?.Invoke();
        }

        fullBtn = new Button(() => SetFull(!full)) { text = "Tam ekran" };
        fullBtn.AddToClassList("btn");
        fullBtn.AddToClassList("video-full-btn");
        bar.Add(fullBtn);

        var close = new Button(Close) { text = "Kapat" };
        close.AddToClassList("btn");
        close.AddToClassList("rubric-close");
        bar.Add(close);
        overlay.RegisterCallback<ClickEvent>(e => { if (e.target == overlay) Close(); });

        // Ekrana tıkla: oynat / duraklat.
        screen.RegisterCallback<ClickEvent>(_ =>
        {
            if (failed || !vp.isPrepared) return;
            if (vp.isPlaying) vp.Pause();
            else vp.Play();
        });
        // Çubuğa tıkla: o noktaya atla. İzlenmemiş kısma geçilemez; en fazla izlenen yere kadar gider.
        track.RegisterCallback<PointerDownEvent>(e =>
        {
            if (failed || !vp.isPrepared || !vp.canSetTime || track.resolvedStyle.width <= 0f) return;
            float f = Mathf.Clamp01(e.localPosition.x / track.resolvedStyle.width);
            double target = f * vp.length;
            double limit = Mathf.Max(progress.videoWatched, (float)vp.time);
            if (target > limit)
            {
                target = limit;
                note.text = "Henüz izlemediğin kısma geçemezsin.";
                note.style.display = DisplayStyle.Flex;
                note.schedule.Execute(() => note.style.display = DisplayStyle.None).ExecuteLater(1800);
            }
            vp.time = target;
        });

        // Süre, çubuk ve oynat simgesi.
        overlay.schedule.Execute(() =>
        {
            if (failed || go == null || !vp.isPrepared) return;
            double len = vp.length > 0 ? vp.length : 1;
            Remember(vp.time, false);
            time0.text = Clock(vp.time);
            seen.style.width = Length.Percent(Mathf.Clamp01((float)(progress.videoWatched / len)) * 100f);
            fill.style.width = Length.Percent((float)(vp.time / len) * 100f);
            play.style.display = vp.isPlaying ? DisplayStyle.None : DisplayStyle.Flex;
        }).Every(100);

        root.Add(overlay);
        return overlay;
    }

    static string Clock(double sec)
    {
        int s = Mathf.Max(0, Mathf.FloorToInt((float)sec));
        return (s / 60) + ":" + (s % 60).ToString("00");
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

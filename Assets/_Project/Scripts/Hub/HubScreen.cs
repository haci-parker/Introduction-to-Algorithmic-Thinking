using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

/// <summary>
/// Hub (ana ekran, Docs/UI.md "Hub"): masadaki fabrika maketi ve seçili bölümün paneli.
///
/// Odaya tıklamak bölümü seçer; "Devam et" kamerayı odaya yaklaştırır, perde odanın üstünde kapanır
/// ve Task sahnesi o bölümle açılır (SceneTransition). Task'tan dönüşte kamera aynı odaya yakın başlar
/// ve geri çekilir; bölüm yeni bittiyse oda canlanır, "Buradasın" işareti sıradaki odaya geçer.
/// HubSceneBuilder kurar ve alanları bağlar.
/// </summary>
[RequireComponent(typeof(UIDocument))]
public class HubScreen : MonoBehaviour
{
    [SerializeField] List<ChapterData> chapters = new();
    [SerializeField] List<HubRoom> rooms = new();
    [SerializeField] Texture2D lockIcon;
    [Tooltip("Odaya dalarken ortografik boyut bu sayıya bölünür.")]
    [SerializeField] float diveZoom = 2.4f;
    [SerializeField] float diveSeconds = 0.45f;

    Camera cam;
    Vector3 homePos;
    float homeSize;
    VisualElement root, uiRoot, steps, dots, portrait;
    Label chapterLine, status, roomName, defneText, progressText, starsText;
    Button goBtn, reportBtn;
    readonly List<Marker> markers = new();
    int selected, current;
    bool busy;

    class Marker
    {
        public VisualElement chipHolder, chip, lockHolder, pinHolder;
        public Label pin;
    }

    void Start()
    {
        cam = Camera.main;
        homePos = cam.transform.position;
        homeSize = cam.orthographicSize;

        var doc = GetComponent<UIDocument>();
        doc.rootVisualElement.pickingMode = PickingMode.Ignore;
        uiRoot = doc.rootVisualElement.Q("root");
        root = uiRoot;
        steps = root.Q("steps");
        dots = root.Q("progress-dots");
        portrait = root.Q("defne-portrait");
        chapterLine = root.Q<Label>("chapter-line");
        status = root.Q<Label>("status");
        roomName = root.Q<Label>("room-name");
        defneText = root.Q<Label>("defne-text");
        progressText = root.Q<Label>("progress-text");
        starsText = root.Q<Label>("stars-text");
        goBtn = root.Q<Button>("go");
        reportBtn = root.Q<Button>("report");

        root.Q("stars").Insert(0, new StarElement { Filled = true });
        goBtn.clicked += Go;
        root.Q<Button>("rubric-open").clicked += () => RubricPanel.Show(uiRoot);
        root.Q<Button>("outcomes").clicked += () => OutcomesPanel.Show(uiRoot, chapters);
        reportBtn.clicked += () => ReportPanel.Show(uiRoot, chapters);

        BuildMarkers();

        int back = GameFlow.ReturnRoom;
        GameFlow.ReturnRoom = -1;
        current = CurrentChapter();

        // Bitmiş ama henüz canlanmamış oda varsa (az önce bitti) o canlanır. Birden çoksa (Hub'dan
        // önceki eski kayıt) yalnızca sonuncusu oynar; öncekiler sessizce canlanmış sayılır.
        int wake = -1;
        for (int i = 0; i < chapters.Count; i++)
            if (GameFlow.ChapterFinished(chapters[i]) && !GameFlow.HasWoken(chapters[i]))
            {
                if (wake >= 0) GameFlow.MarkWoken(chapters[wake]);
                wake = i;
            }

        RefreshRooms(wake);
        Select(back >= 0 && back < chapters.Count ? back : Mathf.Min(current, chapters.Count - 1), quiet: true);

        if (back >= 0 && back < rooms.Count)
            StartCoroutine(Return(back, wake));
        else if (wake >= 0)
            StartCoroutine(WakeRoom(wake));
        else
            Say(Greeting());
    }

    // ================= Durum =================

    int CurrentChapter()
    {
        for (int i = 0; i < chapters.Count; i++)
            if (!GameFlow.ChapterFinished(chapters[i])) return i;
        return chapters.Count; // hepsi bitti
    }

    bool AllFinished() => CurrentChapter() >= chapters.Count;

    HubRoom.State StateOf(int i) => i < current ? HubRoom.State.Lit : i == current ? HubRoom.State.Next : HubRoom.State.Locked;

    /// <summary>Odaların hâli. pendingWake: bitti ama canlanma anı henüz oynamadı, sönük durur.</summary>
    void RefreshRooms(int pendingWake = -1)
    {
        current = CurrentChapter();
        for (int i = 0; i < rooms.Count; i++)
        {
            HubRoom.State s = i == pendingWake ? HubRoom.State.Next : StateOf(i);
            rooms[i].SetState(s);
            Marker m = markers[i];
            m.chip.EnableInClassList("lit", s == HubRoom.State.Lit);
            m.chip.EnableInClassList("next", s == HubRoom.State.Next);
            m.lockHolder.style.display = s == HubRoom.State.Locked ? DisplayStyle.Flex : DisplayStyle.None;
            m.pinHolder.style.display = i == current && pendingWake < 0 ? DisplayStyle.Flex : DisplayStyle.None;
        }

        dots.Clear();
        int lit = 0;
        for (int i = 0; i < chapters.Count; i++)
        {
            bool on = i < current && i != pendingWake;
            if (on) lit++;
            var d = new VisualElement();
            d.AddToClassList("hub-dot");
            d.EnableInClassList("on", on);
            dots.Add(d);
        }
        progressText.text = lit + " / " + chapters.Count + " oda çalışıyor";

        int stars = 0;
        foreach (ChapterData c in chapters)
            foreach (LevelData l in c.levels)
                if (l != null && l.isMaster) stars += SaveSystem.Get(l.id).stars;
        starsText.text = stars.ToString();
        reportBtn.EnableInClassList("ready", AllFinished());
    }

    // ================= Panel =================

    void Select(int i, bool quiet = false)
    {
        if (i < 0 || i >= chapters.Count) return;
        selected = i;
        for (int k = 0; k < markers.Count; k++) markers[k].chip.EnableInClassList("selected", k == i);
        for (int k = 0; k < rooms.Count; k++) rooms[k].SetSelected(k == i);

        ChapterData c = chapters[i];
        HubRoom.State s = StateOf(i);
        chapterLine.text = c.chapterName + " · " + c.topic;
        roomName.text = c.roomName;
        status.text = s == HubRoom.State.Lit ? "Çalışıyor" : s == HubRoom.State.Next ? "Sıradaki oda" : "Kilitli";
        status.EnableInClassList("lit", s == HubRoom.State.Lit);
        status.EnableInClassList("locked", s == HubRoom.State.Locked);

        steps.Clear();
        string currentStep = null;
        bool anyDone = false;
        bool roomLocked = s == HubRoom.State.Locked;
        foreach (var (name, done, target) in StepsOf(c))
        {
            bool cur = s == HubRoom.State.Next && !done && currentStep == null;
            if (cur) currentStep = name;
            anyDone |= done;
            // Kilit: odanın kendisi kilitliyse ya da adıma henüz gelinmediyse. Bitmiş ve sıradaki adım tıklanır.
            // Video, oda açıksa hep izlenebilir; aşamalar sırayla açılır.
            bool locked = roomLocked || (!done && !cur && target != VideoTarget);
            System.Action click = !locked ? () => OpenStep(i, target, name, done)
                : roomLocked ? () => Say("Bu oda hâlâ karanlık. Önce " + chapters[current].roomName + " çalışmalı.")
                : () => Say("Bu adım kilitli. Önce sıradaki adımı bitirelim.");
            steps.Add(StepRow(name, done && !roomLocked, cur, locked, click));
        }

        goBtn.text = TaskScreenUI.TrUpper(s == HubRoom.State.Lit ? "Tekrar oyna"
            : s == HubRoom.State.Locked ? "Kilitli"
            : !anyDone ? "Başla"
            : "Devam et: " + currentStep);
        goBtn.EnableInClassList("locked", s == HubRoom.State.Locked);

        if (quiet) return;
        if (s == HubRoom.State.Lit) Say(c.roomName + " çalışıyor! İstersen görevleri tekrar oynayabilirsin.");
        else if (s == HubRoom.State.Locked) Say("Bu oda hâlâ karanlık. Önce " + chapters[current].roomName + " çalışmalı.");
        else Say("Hazırsan yeşil düğmeye bas!");
    }

    const int VideoTarget = -3;

    // Video adımı, video sonuna kadar izlenince tamamlanır (VideoPanel kaydeder). Videosu olmayan bölümde tik.
    // target: VideoTarget, aşamanın sırası (0'dan) ya da GameFlow.QuizStage.
    static bool VideoWatched(ChapterData c) => string.IsNullOrEmpty(c.videoFile) || SaveSystem.IsCompleted(VideoPanel.SaveId(c.videoFile));

    static IEnumerable<(string name, bool done, int target)> StepsOf(ChapterData c)
    {
        yield return ("Video", VideoWatched(c), VideoTarget);
        for (int k = 0; k < c.levels.Count; k++)
        {
            LevelData l = c.levels[k];
            if (l != null) yield return (l.isMaster ? "Usta Görevi" : l.stageName, SaveSystem.IsCompleted(l.id), k);
        }
        if (c.quiz != null && c.quiz.Count > 0) yield return ("Test", SaveSystem.Get(c.QuizId).testCorrect >= 0, GameFlow.QuizStage);
    }

    /// <summary>Listedeki bir adıma tıklandı: video oynatıcı açılır ya da Task o aşamayla açılır.</summary>
    void OpenStep(int chapter, int target, string name, bool done)
    {
        if (busy || SceneTransition.Busy) return;
        if (target == VideoTarget)
        {
            OpenVideo(chapter);
            return;
        }
        // Sıradaki adım: yeşil düğmeyle aynı (Task ilk bitmemiş aşamayı açar).
        GameFlow.RequestedStage = done ? target : -1;
        Say(done ? name + " tekrar açılıyor..." : "Hadi başlayalım!");
        StartCoroutine(Dive(chapter));
    }

    // Video oynatıcı; kapanınca adım listesi yenilenir (video bittiyse sıradaki aşama açılır).
    void OpenVideo(int chapter)
    {
        ChapterData c = chapters[chapter];
        bool before = VideoWatched(c);
        VideoPanel.Show(uiRoot, c.chapterName + " · " + c.topic, c.videoFile, () =>
        {
            Select(selected, quiet: true);
            if (!before && VideoWatched(c)) Say("Videoyu izledin! Şimdi sıra " + StageAfterVideo(c) + " aşamasında.");
        });
    }

    static string StageAfterVideo(ChapterData c)
    {
        foreach (LevelData l in c.levels)
            if (l != null) return l.isMaster ? "Usta Görevi" : l.stageName;
        return "ilk";
    }

    VisualElement StepRow(string name, bool done, bool cur, bool locked, System.Action onClick)
    {
        var row = new VisualElement();
        row.AddToClassList("hub-step");
        row.EnableInClassList("done", done);
        row.EnableInClassList("current", cur);
        row.EnableInClassList("locked", locked);
        row.EnableInClassList("clickable", !locked);
        row.RegisterCallback<ClickEvent>(_ => onClick());
        var icon = new VisualElement { pickingMode = PickingMode.Ignore };
        icon.AddToClassList("hub-step-icon");
        var dot = new VisualElement { pickingMode = PickingMode.Ignore };
        dot.AddToClassList("hub-step-dot");
        icon.Add(dot);
        if (done) icon.generateVisualContent += DrawCheck;
        else if (locked) LockIcon.Attach(icon);
        row.Add(icon);
        var n = new Label(name) { pickingMode = PickingMode.Ignore };
        n.AddToClassList("hub-step-name");
        row.Add(n);
        var st = new Label(done ? "Tamam" : cur ? "Devam ediyor" : locked ? "Kilitli" : "Sırada") { pickingMode = PickingMode.Ignore };
        st.AddToClassList("hub-step-state");
        row.Add(st);
        return row;
    }

    // Tik işareti: fontta ✓ olmayabilir, Painter2D ile çizilir.
    static void DrawCheck(MeshGenerationContext ctx)
    {
        Rect r = ctx.visualElement.contentRect;
        var p = ctx.painter2D;
        p.strokeColor = Color.white;
        p.lineWidth = 3.5f;
        p.lineCap = LineCap.Round;
        p.lineJoin = LineJoin.Round;
        p.BeginPath();
        p.MoveTo(new Vector2(r.width * 0.2f, r.height * 0.52f));
        p.LineTo(new Vector2(r.width * 0.42f, r.height * 0.74f));
        p.LineTo(new Vector2(r.width * 0.8f, r.height * 0.3f));
        p.Stroke();
    }

    void Say(string text) => defneText.text = text;

    string Greeting()
    {
        if (AllFinished()) return "Bütün odalar çalışıyor! Bonus siparişler yakında geliyor.";
        ChapterData c = chapters[current];
        foreach (var (name, done, _) in StepsOf(c))
            if (!done)
            {
                bool started = false;
                foreach (var (_, d, _) in StepsOf(c)) started |= d;
                return started
                    ? "Tekrar hoş geldin! Kaldığımız yer: " + c.roomName + ", " + name + "."
                    : current == 0
                        ? "Merhaba! Fabrikanın bütün odaları karanlık. İlk odayı birlikte çalıştıralım mı?"
                        : "Sıradaki: " + c.roomName + ". Işıklarını yakmaya hazır mısın?";
            }
        return "Hazırsan yeşil düğmeye bas!";
    }

    // ================= İşaretler (etiket, kilit, Buradasın) =================

    void BuildMarkers()
    {
        VisualElement layer = root.Q("markers");
        for (int i = 0; i < rooms.Count; i++)
        {
            var m = new Marker();
            m.chipHolder = Holder(layer);
            m.chip = new VisualElement();
            m.chip.AddToClassList("hub-chip");
            var no = new Label((i + 1).ToString());
            no.AddToClassList("hub-chip-no");
            m.chip.Add(no);
            var nm = new Label(i < chapters.Count ? chapters[i].roomName : "");
            nm.AddToClassList("hub-chip-name");
            m.chip.Add(nm);
            m.chipHolder.Add(m.chip);

            m.lockHolder = Holder(layer);
            var img = new Image { image = lockIcon, pickingMode = PickingMode.Ignore };
            img.AddToClassList("hub-lock");
            m.lockHolder.Add(img);

            m.pinHolder = Holder(layer);
            // Etiket ve altındaki ok bir kutuda (çocuğu olan Label yazısına göre boyutlanmaz).
            var pinWrap = new VisualElement { pickingMode = PickingMode.Ignore };
            pinWrap.AddToClassList("hub-pin-wrap");
            m.pin = new Label("Buradasın") { pickingMode = PickingMode.Ignore };
            m.pin.AddToClassList("hub-pin");
            pinWrap.Add(m.pin);
            pinWrap.Add(PinArrow(m.pin));
            m.pinHolder.Add(pinWrap);
            markers.Add(m);
        }
    }

    // "Buradasın" etiketinin altındaki aşağı bakan üçgen (ok). Etiketin alt çizgisinin üstüne biner (USS'te
    // negatif üst boşluk), rengini ve çerçevesini etiketten alır; üstteki dolgu alt çizgiyi o aralıkta örter.
    static VisualElement PinArrow(VisualElement pin)
    {
        var arrow = new VisualElement { pickingMode = PickingMode.Ignore };
        arrow.AddToClassList("hub-pin-arrow");
        arrow.generateVisualContent += ctx =>
        {
            Rect r = arrow.contentRect;
            if (r.width <= 0f || r.height <= 0f) return;
            float bw = pin.resolvedStyle.borderBottomWidth;
            var p = ctx.painter2D;
            p.fillColor = pin.resolvedStyle.backgroundColor;
            p.BeginPath();
            p.MoveTo(new Vector2(0f, -0.5f));
            p.LineTo(new Vector2(r.width, -0.5f));
            p.LineTo(new Vector2(r.width / 2f, r.height - bw));
            p.ClosePath();
            p.Fill();
            p.strokeColor = pin.resolvedStyle.borderBottomColor;
            p.lineWidth = bw;
            p.lineJoin = LineJoin.Round;
            p.BeginPath();
            p.MoveTo(new Vector2(0f, bw / 2f));
            p.LineTo(new Vector2(r.width / 2f, r.height - bw));
            p.LineTo(new Vector2(r.width, bw / 2f));
            p.Stroke();
        };
        return arrow;
    }

    static VisualElement Holder(VisualElement layer)
    {
        var h = new VisualElement { pickingMode = PickingMode.Ignore };
        h.AddToClassList("hub-marker");
        layer.Add(h);
        return h;
    }

    void LateUpdate()
    {
        if (root?.panel == null) return;
        for (int i = 0; i < rooms.Count && i < markers.Count; i++)
        {
            HubRoom r = rooms[i];
            Place(markers[i].lockHolder, r.markerPoint.position);
            Place(markers[i].chipHolder, r.labelPoint.position);
            // Buradasın: odanın üstünde yaylanır.
            float bob = Mathf.Sin(Time.time * 5.5f) * 0.12f;
            Place(markers[i].pinHolder, r.markerPoint.position + Vector3.up * (1.5f + bob));
        }
    }

    void Place(VisualElement e, Vector3 world)
    {
        Vector2 p = RuntimePanelUtils.CameraTransformWorldToPanel(root.panel, world, cam);
        e.style.left = p.x;
        e.style.top = p.y;
    }

    // ================= Giriş (tıklama) =================

    void Update()
    {
        if (busy || SceneTransition.Busy || Pointer.current == null) return;
        if (!Pointer.current.press.wasPressedThisFrame) return;
        Vector2 screen = Pointer.current.position.ReadValue();
        if (OverUI(screen)) return;
        if (Physics.Raycast(cam.ScreenPointToRay(screen), out RaycastHit hit, 200f))
        {
            HubRoom room = hit.collider.GetComponentInParent<HubRoom>();
            if (room != null) { room.Bounce(); Select(room.index); }
        }
    }

    bool OverUI(Vector2 screen)
    {
        IPanel panel = root.panel;
        if (panel == null) return false;
        Vector2 p = RuntimePanelUtils.ScreenToPanel(panel, new Vector2(screen.x, Screen.height - screen.y));
        VisualElement picked = panel.Pick(p);
        return picked != null && picked != GetComponent<UIDocument>().rootVisualElement;
    }

    // ================= Odaya dalış ve dönüş =================

    void Go()
    {
        if (busy || SceneTransition.Busy) return;
        if (StateOf(selected) == HubRoom.State.Locked)
        {
            Say("Bu oda hâlâ karanlık. Önce " + chapters[current].roomName + " çalışmalı.");
            return;
        }
        // Önce video: izlenmediyse yeşil düğme videoyu açar.
        if (StateOf(selected) == HubRoom.State.Next && !VideoWatched(chapters[selected]))
        {
            OpenVideo(selected);
            return;
        }
        GameFlow.RequestedStage = -1;
        StartCoroutine(Dive(selected));
    }

    IEnumerator Dive(int i)
    {
        busy = true;
        root.AddToClassList("diving");
        GameFlow.RequestedChapter = i;
        yield return MoveCamera(homePos, homeSize, ZoomedPos(i), homeSize / diveZoom, diveSeconds);
        ChapterData c = chapters[i];
        // Perde odanın üstünde (ekranın ortası) kapanır, Task'ta fabrikanın ortasından açılır.
        SceneTransition.Go(GameFlow.TaskScene, new Vector2(0.5f, 0.5f), c.chapterName, c.roomName, new Vector2(0.62f, 0.5f));
    }

    IEnumerator Return(int i, int wake)
    {
        busy = true;
        root.AddToClassList("diving");
        cam.transform.position = ZoomedPos(i);
        cam.orthographicSize = homeSize / diveZoom;
        // Perde açılırken kısa bir an odaya yakından bakılır, sonra kamera geri çekilir.
        yield return new WaitForSeconds(0.25f);
        while (SceneTransition.Busy) yield return null;
        yield return MoveCamera(cam.transform.position, cam.orthographicSize, homePos, homeSize, 0.55f);
        root.RemoveFromClassList("diving");
        if (wake >= 0) yield return WakeRoom(wake);
        else
        {
            Say(GameFlow.ChapterFinished(chapters[i]) ? "Yıldızların kaydedildi. Sıradaki odamız seni bekliyor." : "Kaldığın yer kaydedildi. Hazır olunca yeşil düğmeye bas.");
            busy = false;
        }
    }

    IEnumerator WakeRoom(int i)
    {
        busy = true;
        ChapterData c = chapters[i];
        Select(i, quiet: true);
        yield return new WaitForSeconds(0.2f);
        StartCoroutine(Cheer());
        yield return rooms[i].Wake();
        Confetti.Burst(uiRoot, fromLeft: true);
        Confetti.Burst(uiRoot, fromLeft: false);
        Say(!string.IsNullOrEmpty(c.completeMessage) ? c.completeMessage : c.roomName + " çalışıyor!");
        GameFlow.MarkWoken(c);
        RefreshRooms();
        yield return new WaitForSeconds(2.2f);
        Select(Mathf.Min(current, chapters.Count - 1), quiet: true);
        Say(AllFinished()
            ? "Başardık! Dedem bunu görse çok gururlanırdı. Artık sen de bir ustasın."
            : "Sıradaki: " + chapters[current].roomName + ". Işıklarını yakmaya hazır mısın?");
        busy = false;
    }

    // Defne'nin en büyük sevinci: portre üç kez zıplar.
    IEnumerator Cheer()
    {
        for (int k = 0; k < 3; k++)
            for (float t = 0f; t < 1f; t += Time.deltaTime / 0.4f)
            {
                float y = -Mathf.Sin(t * Mathf.PI) * 26f;
                portrait.style.translate = new Translate(0, y);
                portrait.style.scale = new Scale(Vector3.one * (1f + 0.08f * Mathf.Sin(t * Mathf.PI)));
                yield return null;
            }
        portrait.style.translate = new Translate(0, 0);
        portrait.style.scale = new Scale(Vector3.one);
    }

    // Odanın zemin ortası ekranın ortasına gelecek kamera konumu (ortografik: yalnızca kaydırma).
    Vector3 ZoomedPos(int i)
    {
        Vector3 focus = rooms[i].focusPoint.position;
        Vector3 fwd = cam.transform.forward;
        // Ana konumdaki kameranın baktığı, odak yüksekliğindeki nokta.
        float t = (focus.y - homePos.y) / fwd.y;
        Vector3 homeLook = homePos + fwd * t;
        return homePos + (focus - homeLook);
    }

    IEnumerator MoveCamera(Vector3 fromPos, float fromSize, Vector3 toPos, float toSize, float seconds)
    {
        for (float t = 0f; t < 1f; t += Mathf.Min(Time.deltaTime, 1f / 30f) / seconds)
        {
            float e = t < 0.5f ? 4f * t * t * t : 1f - Mathf.Pow(-2f * t + 2f, 3f) / 2f;
            cam.transform.position = Vector3.Lerp(fromPos, toPos, e);
            cam.orthographicSize = Mathf.Lerp(fromSize, toSize, e);
            yield return null;
        }
        cam.transform.position = toPos;
        cam.orthographicSize = toSize;
    }
}

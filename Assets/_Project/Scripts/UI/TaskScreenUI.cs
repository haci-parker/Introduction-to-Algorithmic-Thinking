using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

public enum DefneMood { Calm, Thinking, Happy, Cheer } // Cheer: en büyük kutlama (bölüm sonu)

/// <summary>
/// Görev ekranı (Docs/UI.md "Görev ekranı"): iş kartı, aşama göstergesi, blok listesi,
/// program alanı, alt bant düğmeleri ve Defne'nin konuşma balonu.
///
/// Blok ekleme tıklayarak: listedeki bloğa tıklayınca seçili yerin arkasına eklenir.
/// Programdaki bloğa tıklamak o bloğu seçer (yeni bloklar onun arkasına gelir).
/// Bloğun üstündeki çip parametreyi değiştirir (araba → ördek → top), ▲ ▼ taşır, × siler.
///
/// Görevler ChapterData'dan gelir (aşamalar + Usta Görevi). İlerleme ve programlar SaveSystem'e yazılır;
/// ekran açılınca ilk tamamlanmamış göreve geçilir. Usta Görevi'nde deneme ve ipucu sayılır,
/// bitince yıldızlar sonuç ekranında tek tek düşer.
/// </summary>
[RequireComponent(typeof(UIDocument))]
public partial class TaskScreenUI : MonoBehaviour
{
    [SerializeField] Factory factory;
    [SerializeField] Interpreter interpreter;
    [SerializeField] ChapterData chapter;
    [Tooltip("Sol panelin ekran genişliğine oranı (USS'deki .left-panel ile aynı). Kamera bu kadar kaydırılır.")]
    [SerializeField, Range(0f, 0.6f)] float panelFraction = 0.34f;

    List<LevelData> stages;
    int stageIndex;
    LevelData Level => stages[stageIndex];
    LevelProgress Progress => SaveSystem.Get(Level.id);

    BlockProgram program;
    readonly Dictionary<Block, VisualElement> views = new();

    // Ekleme yeri: bu listenin bu sırasına
    List<Block> insertList;
    int insertIndex;
    VisualElement uiRoot;     // açılır menüler bunun üstüne eklenir
    Block selectedBlock;      // seçili blok (çerçeveli); null ise gövde yuvası ya da program sonu
    List<Block> selectedSlot; // seçili gövde yuvası

    bool running, stepping;
    int hintLevel;
    VisualElement runningView;
    IVisualElementScheduledItem pendingSave;

    // UI
    VisualElement palette, programArea, defne, stagesBar, card;
    VisualElement flowchart, results, resultsStars, resultsRows;
    ScrollView programScroll, flowSteps;
    Label programNote, paletteTitle;

    /// <summary>Tarif görevinde (Usta Görevi) yeni blok eklenmez: yalnızca yer ve ayar değişir.</summary>
    bool CanAddBlocks => Level == null || !Level.HasRecipe; // Usta Görevi: "kilitli bloklar silinmez" notu
    Label cardTitle, cardText, stamp, defneText, resultsTitle, resultsAttempts;
    Button runBtn, stepBtn, speedBtn, resetBtn, hintBtn, nextBtn, flowBtn;

    void Start()
    {
        VisualElement root = GetComponent<UIDocument>().rootVisualElement;
        uiRoot = root.Q<VisualElement>("root") ?? root; // .root içinde olsun ki ".root ..." kuralları menüye de uygulansın
        palette = root.Q("palette");
        paletteTitle = root.Q<Label>("palette-title");
        programArea = root.Q("program");
        programScroll = root.Q<ScrollView>("program-scroll");
        programNote = root.Q<Label>("program-note");
        programScroll.mode = ScrollViewMode.Vertical;
        programScroll.horizontalScrollerVisibility = ScrollerVisibility.Hidden;
        // Esnek kaydırma içeriği sınırın dışına çekebiliyor; sürüklerken imleci yakaladığımız için
        // geri yaylanamayıp bloklar aşağıda kalıyordu. Sınırlara kilitle.
        programScroll.touchScrollBehavior = ScrollView.TouchScrollBehavior.Clamped;
        RegisterDragHandlers();
        defne = root.Q("defne");
        defne.RegisterCallback<ClickEvent>(_ =>
        {
            if (IsTyping) { FinishTyping(); return; }          // yazıyı hemen tamamla
            if (introActive) { introContinue = true; return; } // girişte: devam
            defneCollapse?.Pause();
            defne.ToggleInClassList("collapsed");
        });
        stagesBar = root.Q("stages");
        card = root.Q("card");
        flowchart = root.Q("flowchart");
        flowSteps = root.Q<ScrollView>("flowchart-steps");
        results = root.Q("results");
        resultsStars = root.Q("results-stars");
        resultsRows = root.Q("results-rows");
        resultsTitle = root.Q<Label>("results-title");
        resultsAttempts = root.Q<Label>("results-attempts");
        cardTitle = root.Q<Label>("card-title");
        cardText = root.Q<Label>("card-text");
        stamp = root.Q<Label>("stamp");
        defneText = root.Q<Label>("defne-text");
        runBtn = root.Q<Button>("run");
        stepBtn = root.Q<Button>("step");
        speedBtn = root.Q<Button>("speed");
        resetBtn = root.Q<Button>("reset");
        hintBtn = root.Q<Button>("hint");
        nextBtn = root.Q<Button>("next-stage");
        flowBtn = root.Q<Button>("flow");

        runBtn.clicked += OnRun;
        stepBtn.clicked += OnStep;
        speedBtn.clicked += OnSpeed;
        resetBtn.clicked += OnReset;
        hintBtn.clicked += OnHint;
        nextBtn.clicked += () =>
        {
            if (stageIndex + 1 < stages.Count) LoadStage(stageIndex + 1);
            else if (HasQuiz) OpenQuiz(); // Usta'dan sonra: Test
        };
        flowBtn.clicked += () =>
        {
            flowchart.ToggleInClassList("visible");
            flowBtn.EnableInClassList("active", flowchart.ClassListContains("visible"));
        };
        root.Q<Button>("results-retry").clicked += RetryMaster;
        root.Q<Button>("rubric-open").clicked += () => RubricPanel.Show(uiRoot);
        root.Q<Button>("results-continue").clicked += CloseResults;
        // Program alanının boş yerine tıklamak: ekleme yeri programın sonu olur.
        programScroll.RegisterCallback<ClickEvent>(e =>
        {
            if (running || e.target is Button) return;
            if (e.target == programScroll || e.target == programArea || e.target == programScroll.contentContainer)
                SelectEnd();
        });

        interpreter.OnBlockStarted += OnBlockStarted;
        interpreter.OnFinished += OnFinished;

        ShiftCameraForPanel();
        stages = chapter != null ? chapter.levels : new List<LevelData>();
        if (stages.Count == 0)
        {
            Say("Görev verisi bulunamadı. 'Bant Ustası > Task sahnesini kur' menüsünü çalıştır.", DefneMood.Thinking);
            return;
        }
        LoadStage(FirstUnfinished());
        if (!introPlayed) StartCoroutine(PlayIntro());
    }

    // ================= Giriş =================
    // Task sahnesi oturumda ilk açıldığında: kamera hafifçe yaklaşır, Defne ekranın ortasında
    // harf harf konuşur, öğrenci basınca balon köşesine kayar ve paneller sırayla belirir.
    // Aşama geçişlerinde ve "Tekrar dene"de oynamaz (sıkıcı olmasın).

    static bool introPlayed;
    bool introActive, introContinue;

    // İlk kareler (yükleme) takılabilir: adımı 1/30 sn ile sınırla ki animasyon atlamasın.
    IEnumerator ZoomIn(Camera cam, float seconds)
    {
        float target = cam.orthographicSize, from = target * 1.25f;
        cam.orthographicSize = from;
        for (float t = 0f; t < 1f; t += Mathf.Min(Time.unscaledDeltaTime, 1f / 30f) / seconds)
        {
            float e = 1f - Mathf.Pow(1f - t, 3f); // ease-out
            cam.orthographicSize = Mathf.Lerp(from, target, e);
            yield return null;
        }
        cam.orthographicSize = target;
    }

    IEnumerator PlayIntro()
    {
        introActive = true;
        introContinue = false;
        var root = GetComponent<UIDocument>().rootVisualElement;
        var parts = new List<VisualElement> { root.Q("top-bar"), root.Q("left-panel"), root.Q("bottom-bar"), flowchart };
        parts.RemoveAll(p => p == null);
        foreach (var p in parts) p.AddToClassList("intro-hidden");
        defne.AddToClassList("intro-hidden");
        defne.AddToClassList("intro");

        // 1) Kamera hemen uzaktan başlar ve yaklaşır (boş bekleme yok).
        //    Defne yaklaşma bitmeden ortada belirir.
        Camera cam = Camera.main;
        float zoomTime = 1.0f;
        if (cam != null && cam.orthographic) StartCoroutine(ZoomIn(cam, zoomTime));

        Say(Level.intro, DefneMood.Calm);
        yield return null; // yerleşim otursun
        Rect d = defne.worldBound, r = uiRoot.worldBound;
        defne.style.transitionDuration = new List<TimeValue> { new(0f) }; // ortaya anında
        defne.style.translate = new Translate(r.center.x - d.center.x, r.center.y - d.center.y);
        defne.style.scale = new Scale(new Vector3(1.15f, 1.15f, 1f));
        yield return new WaitForSeconds(zoomTime * 0.6f);
        defne.style.transitionDuration = StyleKeyword.Null;
        Say(Level.intro, DefneMood.Calm); // yazma, balon görününce baştan başlasın
        defne.RemoveFromClassList("intro-hidden");

        while (!introContinue) yield return null;

        // 3) Balon köşesine kayar, paneller sırayla belirir
        defne.RemoveFromClassList("intro");
        defne.style.translate = new Translate(0, 0);
        defne.style.scale = new Scale(Vector3.one);
        yield return new WaitForSeconds(0.45f);
        foreach (var p in parts)
        {
            p.RemoveFromClassList("intro-hidden");
            yield return new WaitForSeconds(0.15f);
        }
        introActive = false;
        introPlayed = true;
        // Paneller artık görünüyor: talimat şimdi anlamlı.
        if (!string.IsNullOrEmpty(Level.introAction)) Say(Level.introAction, DefneMood.Calm);
        else ScheduleCollapse();
    }

    int FirstUnfinished()
    {
        for (int i = 0; i < stages.Count; i++)
            if (!SaveSystem.IsCompleted(stages[i].id)) return i;
        return stages.Count - 1;
    }

    // Bir görev, öncekilerin hepsi bittiyse açıktır.
    bool IsUnlocked(int index)
    {
        for (int i = 0; i < index; i++)
            if (!SaveSystem.IsCompleted(stages[i].id)) return false;
        return true;
    }

    void OnApplicationPause(bool paused) { if (paused) SaveNow(); }
    void OnApplicationQuit() => SaveNow();

    void OnDestroy()
    {
        if (interpreter == null) return;
        interpreter.OnBlockStarted -= OnBlockStarted;
        interpreter.OnFinished -= OnFinished;
    }

    // Sol panel sahnenin solunu kapatıyor: fabrikayı sağdaki boş alanın ortasına kaydır.
    void ShiftCameraForPanel()
    {
        Camera cam = Camera.main;
        if (cam == null || !cam.orthographic) return;
        float halfWidth = cam.orthographicSize * cam.aspect;
        cam.transform.position -= cam.transform.right * (panelFraction * halfWidth);
    }

    // ================= Aşamalar =================

    void LoadStage(int index)
    {
        if (index < 0 || index >= stages.Count || !IsUnlocked(index)) return;
        if (program != null) SaveNow(); // önceki görevin programı
        List<BlockType> previousPalette = index > 0 ? stages[index - 1].palette : null;
        stageIndex = index;
        interpreter.Abort();
        running = stepping = false;
        hintLevel = Progress.maxHintLevel;

        cardTitle.text = TrUpper(Level.cardTitle);
        cardText.text = Level.cardText;
        card.EnableInClassList("master", Level.isMaster);
        stamp.EnableInClassList("visible", Progress.completed);
        if (Progress.completed && HasNextStep) ShowNextButton();
        else SetCornerNext(false); // yeni etkinlik: ipucu büyüyerek geri gelsin
        results.RemoveFromClassList("visible");

        // Kayıtlı program varsa onu aç; yoksa görevin başlangıç programı (Usta: hatalı tarif).
        program = !string.IsNullOrEmpty(Progress.programJson)
            ? BlockProgram.FromJson(Progress.programJson)
            : Level.CreateStarterProgram();
        // Tarif blokları silinemez; kayıtta hepsi yoksa (kilitten önceki eski kayıt) tarifi baştan yükle.
        if (Level.HasRecipe)
        {
            BlockProgram recipe = Level.CreateStarterProgram();
            if (program.CountLocked() < recipe.CountLocked()) program = recipe;
        }
        SelectEnd();
        BuildStages();
        BuildPalette(Progress.completed ? null : previousPalette);
        // Tarif görevi (Usta): yeni blok eklenmez, Bloklar listesi gizlenir.
        palette.EnableInClassList("hidden", !CanAddBlocks);
        paletteTitle?.EnableInClassList("hidden", !CanAddBlocks);
        BuildFlowchart();
        RebuildProgram();
        programScroll.scrollOffset = Vector2.zero; // yeni görev en üstten görünsün
        factory.Load(Level.belt);
        Say(Level.FullIntro, DefneMood.Calm);
        UpdateButtons();
    }

    void BuildStages()
    {
        stagesBar.Clear();
        for (int i = 0; i < stages.Count; i++)
        {
            int index = i;
            var l = new Label(stages[i].stageName);
            l.AddToClassList("stage");
            if (i == stageIndex && quizOverlay == null) l.AddToClassList("current");
            else if (SaveSystem.IsCompleted(stages[i].id)) l.AddToClassList("done");
            if (!IsUnlocked(i)) l.AddToClassList("locked");
            else if (i != stageIndex)
            {
                // Bitmiş ya da açık görevlere dönülebilir.
                l.AddToClassList("clickable");
                l.RegisterCallback<ClickEvent>(_ => { if (!running) LoadStage(index); });
            }
            stagesBar.Add(l);
        }

        // Görevlerden sonra Test: bütün görevler bitince açılır, istenildiği kadar açılabilir.
        if (HasQuiz)
        {
            var t = new Label("Test");
            t.AddToClassList("stage");
            if (quizOverlay != null) t.AddToClassList("current");
            else if (SaveSystem.Get(chapter.QuizId).testCorrect >= 0) t.AddToClassList("done");
            if (!QuizUnlocked) t.AddToClassList("locked");
            else if (quizOverlay == null)
            {
                t.AddToClassList("clickable");
                t.RegisterCallback<ClickEvent>(_ => { if (!running) OpenQuiz(); });
            }
            stagesBar.Add(t);
        }
    }

    void BuildFlowchart()
    {
        flowSteps.Clear();
        bool has = Level.flowchart != null && Level.flowchart.Count > 0;
        flowBtn.EnableInClassList("visible", has);
        flowchart.EnableInClassList("visible", has); // Usta Görevi'nde açık başlar
        flowBtn.EnableInClassList("active", has);
        if (!has) return;
        for (int i = 0; i < Level.flowchart.Count; i++)
        {
            if (i > 0)
            {
                var arrow = new VisualElement();
                arrow.AddToClassList("flow-arrow");
                flowSteps.Add(arrow);
            }
            var step = new Label(Level.flowchart[i]);
            step.AddToClassList("flow-step");
            if (i == 0 || i == Level.flowchart.Count - 1) step.AddToClassList("terminal");
            flowSteps.Add(step);
        }
    }

    // ================= Blok listesi =================

    void BuildPalette(List<BlockType> previous)
    {
        palette.Clear();
        foreach (BlockType type in Level.palette)
        {
            BlockType t = type;
            // Tıklayınca seçili yere eklenir; sürükleyince bırakılan yere (TaskScreenUI.Drag.cs).
            var b = new VisualElement();
            b.AddToClassList("palette-block");
            MakePressable(b, () => new DragInfo { type = t }, () => AddBlock(t));
            // Yazı ayrı Label'da, yapboz dolgusunun üstünde.
            var text = new Label(PaletteText(t)) { pickingMode = PickingMode.Ignore };
            text.AddToClassList("palette-block-text");
            b.Add(text);
            b.AddToClassList(Category(t));
            PuzzleShape.Attach(b, t == BlockType.Start);
            b.userData = t;
            if (previous != null && !previous.Contains(t)) b.AddToClassList("new"); // yeni açılan blok parlar
            palette.Add(b);
        }
    }

    void AddBlock(BlockType type)
    {
        if (running || !CanAddBlocks) return;
        ClearMarks();
        palette.Query(className: "palette-block").ForEach(b => b.RemoveFromClassList("new"));

        if (type == BlockType.Start)
        {
            if (program.blocks.Any(b => b.type == BlockType.Start))
            {
                Say("Programda zaten bir Başla bloğu var. Her programda bir tane olur.", DefneMood.Thinking);
                return;
            }
            program.blocks.Insert(0, Block.Start());
            RebuildProgram();
            return;
        }

        Block nb = NewBlock(type);
        insertIndex = Mathf.Clamp(insertIndex, 0, insertList.Count);
        // Başla her zaman en üstte kalır.
        if (insertList == program.blocks && insertIndex == 0 && program.StartsWithStart) insertIndex = 1;
        insertList.Insert(insertIndex, nb);

        // Yeni bloğu seç: sıradaki blok onun arkasına gelir. Gövdeli blokta içine girilir.
        if (nb.HasBody) SelectSlot(nb.body);
        else SelectBlock(nb, insertList);
        RebuildProgram();
    }

    static Block NewBlock(BlockType t) => t switch
    {
        BlockType.Mold => Block.Mold(ToyType.Car),
        BlockType.Paint => Block.Paint(ToyColor.Red),
        BlockType.Send => Block.Send(BinId.A),
        BlockType.Repeat => Block.Repeat(3),
        BlockType.If => Block.If(Condition.Of(ConditionTest.Color(ToyColor.Red)), new Block[0], new Block[0]),
        _ => new Block(t),
    };

    // ================= Program alanı =================

    void SelectEnd()
    {
        insertList = program.blocks;
        insertIndex = program.blocks.Count;
        selectedBlock = null;
        selectedSlot = null;
        RefreshSelection();
    }

    void SelectBlock(Block b, List<Block> parent)
    {
        insertList = parent;
        insertIndex = parent.IndexOf(b) + 1;
        selectedBlock = b;
        selectedSlot = null;
        RefreshSelection();
    }

    void SelectSlot(List<Block> body)
    {
        insertList = body;
        insertIndex = body.Count;
        selectedBlock = null;
        selectedSlot = body;
        RefreshSelection();
    }

    void RefreshSelection()
    {
        if (programArea == null) return;
        programArea.Query(className: "selected").ForEach(e => e.RemoveFromClassList("selected"));
        if (selectedBlock != null && views.TryGetValue(selectedBlock, out var v)) v.AddToClassList("selected");
        if (selectedSlot != null)
            programArea.Query(className: "drop-slot").ForEach(e => { if (e.userData == selectedSlot) e.AddToClassList("selected"); });
    }

    void RebuildProgram()
    {
        ScheduleSave();
        programArea.Clear();
        views.Clear();
        listViews.Clear();
        runningView = null;
        BuildList(program.blocks, programArea);
        programNote?.EnableInClassList("visible", program.HasLocked);
        RefreshSelection();
    }

    void BuildList(List<Block> list, VisualElement container)
    {
        listViews[list] = container;
        foreach (Block b in list) container.Add(BuildBlock(b, list));
    }

    VisualElement BuildBlock(Block b, List<Block> parent)
    {
        var el = new VisualElement();
        el.AddToClassList("block");
        el.AddToClassList(Category(b.type));
        PuzzleShape.Attach(el, b.type == BlockType.Start);
        views[b] = el;

        var row = new VisualElement();
        row.AddToClassList("block-row");
        el.Add(row);

        var label = new Label(MainText(b));
        label.AddToClassList("block-label");
        row.Add(label);

        string param = ParamText(b);
        if (param != null)
        {
            Button chip = null;
            chip = new Button(() =>
            {
                if (running) return;
                OpenParamMenu(chip, b);
            }) { text = param + "  ▼" };
            chip.AddToClassList("chip");
            if (b.type == BlockType.Paint) chip.AddToClassList("color-" + b.color.ToString().ToLowerInvariant());
            row.Add(chip);
        }

        var tools = new VisualElement();
        tools.AddToClassList("block-tools");
        row.Add(tools);
        if (b.type != BlockType.Start)
        {
            var up = Tool("▲", () => Move(b, parent, -1));
            var down = Tool("▼", () => Move(b, parent, +1));
            up.AddToClassList("tool-move");
            down.AddToClassList("tool-move");
            tools.Add(up);
            tools.Add(down);
        }
        if (CanDelete(b))
        {
            var del = Tool("", () => Delete(b, parent));
            del.AddToClassList("tool-delete");
            tools.Add(del);
        }
        else
        {
            // Tarif bloğu: silinmez. Kilide basınca Defne neden olduğunu söyler.
            var lockTool = Tool("", () => Say(LockedBlockLine, DefneMood.Calm));
            lockTool.AddToClassList("tool-lock");
            LockIcon.Attach(lockTool);
            tools.Add(lockTool);
        }

        // Tıklamak seçer; sürüklemek taşır (Başla sabit, sürüklenmez).
        MakePressable(row,
            b.type == BlockType.Start ? null : () => new DragInfo { type = b.type, block = b, from = parent, source = el },
            () => SelectBlock(b, parent));

        if (b.HasBody)
        {
            el.Add(BuildBody(b.body));
            if (b.type == BlockType.If)
            {
                var elseLabel = new Label("değilse");
                elseLabel.AddToClassList("else-label");
                el.Add(elseLabel);
                el.Add(BuildBody(b.elseBody));
            }
        }
        return el;
    }

    VisualElement BuildBody(List<Block> body)
    {
        var bodyEl = new VisualElement();
        bodyEl.AddToClassList("block-body");
        BuildList(body, bodyEl);
        var slot = new Label(body.Count == 0 ? "+ buraya blok ekle" : "+ sona ekle") { userData = body };
        slot.AddToClassList("drop-slot");
        slot.RegisterCallback<ClickEvent>(e =>
        {
            if (running) return;
            SelectSlot(body);
            e.StopPropagation();
        });
        bodyEl.Add(slot);
        return bodyEl;
    }

    Button Tool(string text, System.Action action)
    {
        var t = new Button(() => { if (!running) { ClearMarks(); action(); } }) { text = text };
        t.AddToClassList("tool");
        return t;
    }

    void Move(Block b, List<Block> parent, int dir)
    {
        int i = parent.IndexOf(b);
        int j = i + dir;
        int min = parent == program.blocks && program.StartsWithStart ? 1 : 0;
        if (j < min || j >= parent.Count) return;
        parent.RemoveAt(i);
        parent.Insert(j, b);
        SelectBlock(b, parent);
        RebuildProgram();
    }

    const string LockedBlockLine =
        "Bu blok tarifin bir parçası, silemeyiz. Yerini sürükleyerek değiştirebilir, ▼ ile ayarını seçebilirsin.";

    /// <summary>Kilitli blok ya da içinde kilitli blok olan blok silinmez.</summary>
    static bool CanDelete(Block b)
    {
        if (b.locked) return false;
        foreach (Block c in b.body) if (!CanDelete(c)) return false;
        foreach (Block c in b.elseBody) if (!CanDelete(c)) return false;
        return true;
    }

    void Delete(Block b, List<Block> parent)
    {
        if (!CanDelete(b)) { Say(LockedBlockLine, DefneMood.Calm); return; }
        int i = parent.IndexOf(b);
        parent.Remove(b);
        if (selectedBlock == b || IsInside(b, insertList))
        {
            if (i > 0) SelectBlock(parent[i - 1], parent);
            else if (parent == program.blocks) { insertList = parent; insertIndex = 0; selectedBlock = null; selectedSlot = null; }
            else SelectSlot(parent);
        }
        else if (insertList == parent && insertIndex > i) insertIndex--;
        RebuildProgram();
    }

    // list, b'nin içindeki (alt bloklarındaki) bir liste mi?
    static bool IsInside(Block b, List<Block> list)
    {
        if (b.body == list || b.elseBody == list) return true;
        foreach (Block c in b.body) if (IsInside(c, list)) return true;
        foreach (Block c in b.elseBody) if (IsInside(c, list)) return true;
        return false;
    }

    // ================= Parametre açılır menüsü =================
    // Çipe basınca altında seçenek listesi açılır; birine basınca blok güncellenir.
    // Dışarı tıklamak menüyü kapatır.

    void OpenParamMenu(Button chip, Block b)
    {
        var options = new List<(string text, string cls, System.Action apply)>();
        switch (b.type)
        {
            case BlockType.Mold:
                foreach (var t in new[] { ToyType.Car, ToyType.Duck, ToyType.Ball })
                    options.Add((TrNames.Of(t), null, () => b.toyType = t));
                break;
            case BlockType.Paint:
                foreach (var c in new[] { ToyColor.Red, ToyColor.Green, ToyColor.Blue })
                    options.Add((TrNames.WithSymbol(c), "color-" + c.ToString().ToLowerInvariant(), () => b.color = c));
                break;
            case BlockType.Send:
                foreach (var bin in new[] { BinId.A, BinId.B, BinId.C })
                    options.Add((bin.ToString(), null, () => b.bin = bin));
                break;
            case BlockType.Repeat:
                for (int n = 2; n <= 10; n++) { int k = n; options.Add((k + " kez", null, () => b.count = k)); }
                break;
            default: return;
        }

        var backdrop = new VisualElement();
        backdrop.AddToClassList("menu-backdrop");
        backdrop.RegisterCallback<PointerDownEvent>(e => { if (e.target == backdrop) backdrop.RemoveFromHierarchy(); });

        var menu = new ScrollView();
        menu.AddToClassList("param-menu");
        Rect r = uiRoot.WorldToLocal(chip.worldBound);
        menu.style.left = r.xMin;
        menu.style.top = r.yMax + 4;
        menu.style.minWidth = r.width;

        string current = ParamText(b);
        foreach (var o in options)
        {
            var opt = o;
            var item = new Button(() =>
            {
                opt.apply();
                backdrop.RemoveFromHierarchy();
                ClearMarks();
                RebuildProgram();
            }) { text = opt.text };
            item.AddToClassList("chip");
            item.AddToClassList("param-option");
            if (opt.cls != null) item.AddToClassList(opt.cls);
            if (opt.text == current) item.AddToClassList("current");
            menu.Add(item);
        }
        backdrop.Add(menu);
        uiRoot.Add(backdrop);
    }

    // ================= Metinler ve renkler =================

    static string PaletteText(BlockType t) => t switch
    {
        BlockType.Start => "Başla",
        BlockType.Take => "Sıradaki malzemeyi al",
        BlockType.Mold => "Kalıba dök",
        BlockType.Paint => "Boya",
        BlockType.Send => "Gönder",
        BlockType.If => "Eğer … ise",
        BlockType.Repeat => "Tekrarla",
        BlockType.RepeatUntilEmpty => "Bant boşalana kadar tekrarla",
        BlockType.Increment => "Sayacı artır",
        BlockType.ResetCounter => "Sayacı sıfırla",
        _ => t.ToString()
    };

    static string MainText(Block b) => b.type switch
    {
        BlockType.Mold => "Kalıba dök:",
        BlockType.Paint => "Boya:",
        BlockType.Send => "Gönder →",
        BlockType.Repeat => "Tekrarla:",
        _ => b.Label
    };

    static string ParamText(Block b) => b.type switch
    {
        BlockType.Mold => TrNames.Of(b.toyType),
        BlockType.Paint => TrNames.WithSymbol(b.color), // renk körlüğü: "kırmızı (üçgen)"
        BlockType.Send => b.bin.ToString(),
        BlockType.Repeat => b.count + " kez",
        _ => null
    };

    static string Category(BlockType t) => t switch
    {
        BlockType.Start => "cat-start",
        BlockType.Take => "cat-belt",
        BlockType.Mold => "cat-mold",
        BlockType.Paint => "cat-paint",
        BlockType.Send => "cat-send",
        BlockType.Increment or BlockType.ResetCounter => "cat-var",
        _ => "cat-control"
    };

    // ================= Alt bant =================

    void OnRun()
    {
        if (stepping)
        {
            // Adım adım sürerken Çalıştır: kalan kısım normal hızda biter.
            stepping = false;
            interpreter.StepMode = false;
            UpdateButtons();
            return;
        }
        if (running) return;
        StartRun(step: false);
    }

    void OnStep()
    {
        if (stepping) { interpreter.Step(); return; }
        if (running) return;
        StartRun(step: true);
    }

    void StartRun(bool step)
    {
        ClearMarks();
        stamp.RemoveFromClassList("visible");
        SetCornerNext(false);
        factory.Load(Level.belt);

        // Deneme sayısı (Usta Görevi yıldızı ve rubrik için). Tamamlanınca sayılmaz.
        if (!Progress.completed)
        {
            Progress.attempts++;
            if (step) Progress.usedStepMode = true;
        }
        SaveNow();

        running = true;
        stepping = step;
        interpreter.StepMode = step;
        UpdateButtons();
        if (step && !Level.isMaster) Say("Bu düğmeyle makineleri tek tek çalıştırabiliriz. Her basışta bir adım ilerleriz.", DefneMood.Calm);
        interpreter.Run(program, Level.Options);
    }

    void OnSpeed()
    {
        interpreter.Speed = interpreter.Speed >= 4f ? 1f : interpreter.Speed * 2f;
        speedBtn.text = "Hız: " + Mathf.RoundToInt(interpreter.Speed) + "x";
    }

    void OnReset()
    {
        interpreter.Abort();
        running = stepping = false;
        ClearMarks();
        stamp.RemoveFromClassList("visible");
        factory.Load(Level.belt);
        UpdateButtons();
    }

    void OnHint()
    {
        if (Level.hints.Length == 0) return;
        int i = Mathf.Min(hintLevel, Level.hints.Length - 1);
        Say(Level.hints[i], DefneMood.Calm);
        if (i == 1)
        {
            palette.Query(className: "palette-block").ForEach(b =>
            {
                if (b.userData is BlockType t && t == Level.hintBlock) b.AddToClassList("hinted");
            });
            // Tarif görevinde liste yok: programdaki o türden bloklar parlar.
            if (!CanAddBlocks)
                foreach (var kv in views)
                    if (kv.Key.type == Level.hintBlock) kv.Value.AddToClassList("hinted");
        }
        hintLevel++;
        if (!Progress.completed) Progress.maxHintLevel = Mathf.Max(Progress.maxHintLevel, hintLevel);
        SaveNow();
    }

    void UpdateButtons()
    {
        stepBtn.text = stepping ? "Sonraki adım" : "Adım adım";
        runBtn.EnableInClassList("disabled", running && !stepping);
        stepBtn.EnableInClassList("disabled", running && !stepping);
        programScroll.EnableInClassList("locked", running);
    }

    // ================= Yorumlayıcı olayları =================

    void OnBlockStarted(Block b)
    {
        runningView?.RemoveFromClassList("running");
        runningView = null;
        if (views.TryGetValue(b, out var el))
        {
            el.AddToClassList("running");
            runningView = el;
            programScroll.ScrollTo(el);
        }
    }

    void OnFinished(RunResult r)
    {
        running = stepping = false;
        interpreter.StepMode = false;
        runningView?.RemoveFromClassList("running");
        runningView = null;
        UpdateButtons();

        if (r.stopped) return;

        if (r.error != null)
        {
            if (r.error == Interpreter.NoStartMessage)
            {
                Shake(programArea);
                Say("Makine nereden başlayacağını bilmiyor! Programın en üstüne Başla bloğunu koy.", DefneMood.Thinking);
            }
            else
            {
                if (r.errorBlock != null && views.TryGetValue(r.errorBlock, out var el)) el.AddToClassList("error");
                Say("Hmm, bakalım... " + r.error, DefneMood.Thinking);
            }
            return;
        }

        CheckReport report = ResultChecker.Check(factory, Level.goal);
        if (report.success)
        {
            bool firstTime = !Progress.completed;
            if (firstTime)
            {
                Progress.completed = true;
                if (Level.isMaster)
                {
                    Progress.stars = Mathf.Max(Progress.stars, StarRules.Count(Progress.attempts, Progress.usedStepMode, Progress.maxHintLevel));
                    // Rubrik puanı yalnızca hesaplanıp kaydedilir; öğrenci testten sonra görür.
                    Progress.rubricRaw = Mathf.Max(Progress.rubricRaw, Rubric.Raw(1f, true, program.CountBlocks(), Level.targetBlockCount,
                                                    Progress.maxHintLevel, Progress.attempts, Progress.usedStepMode));
                }
            }
            SaveNow();
            stamp.AddToClassList("visible");
            BuildStages();
            Say(Level.success, DefneMood.Happy);
            if (Level.isMaster && firstTime) ShowResults();
            else ShowNextButton();
        }
        else
        {
            Say("Hmm, bakalım... " + report.problems[0], DefneMood.Thinking);
        }
    }

    // ================= Usta Görevi sonucu =================

    // Bu görevden sonra gidilecek yer: sonraki görev ya da (son görevden sonra) Test.
    bool HasNextStep => stageIndex + 1 < stages.Count || (HasQuiz && stageIndex == stages.Count - 1);

    void ShowNextButton()
    {
        if (!HasNextStep) return;
        bool toTest = stageIndex + 1 >= stages.Count;
        nextBtn.text = toTest
            ? TrUpper("Test")
            : TrUpper(stages[stageIndex + 1].isMaster ? "Usta Görevi →" : "Sonraki aşama →");
        nextBtn.EnableInClassList("btn-run", toTest); // Test'e geçiş: Çalıştır'daki yeşil düğme
        SetCornerNext(true);
    }

    // Sağ alt köşe: ya İPUCU ya SONRAKİ AŞAMA. Biri küçülüp kaybolur, öteki büyüyerek gelir.
    const int CornerShrinkMs = 200;
    bool cornerNext;
    IVisualElementScheduledItem cornerSwap;

    void SetCornerNext(bool next)
    {
        if (next == cornerNext) return;
        cornerNext = next;
        Button show = next ? nextBtn : hintBtn, hide = next ? hintBtn : nextBtn;
        cornerSwap?.Pause();
        bool hideShown = hide == nextBtn ? hide.ClassListContains("visible") : !hide.ClassListContains("gone");
        hide.AddToClassList("corner-out");
        show.AddToClassList("corner-out");
        cornerSwap = uiRoot.schedule.Execute(() =>
        {
            nextBtn.EnableInClassList("visible", next);
            hintBtn.EnableInClassList("gone", next);
            // Bir kare görünür olsun, sonra küçük hâlinden büyüsün.
            cornerSwap = show.schedule.Execute(() => show.RemoveFromClassList("corner-out")).StartingIn(30);
        }).StartingIn(hideShown ? CornerShrinkMs : 0);
    }

    void ShowResults()
    {
        LevelProgress p = Progress;
        resultsTitle.text = TrUpper("Usta Görevi tamam!");
        resultsAttempts.text = p.attempts + " denemede bitirdin" + (p.usedStepMode ? ", adım adım modunu da kullandın." : ".");

        resultsRows.Clear();
        AddResultRow(true, "İşi tamamladın");
        AddResultRow(StarRules.SecondStar(p.attempts, p.usedStepMode), "En fazla " + StarRules.MaxAttemptsForSecondStar + " denemede bitirdin ya da adım adım izledin");
        AddResultRow(StarRules.ThirdStar(p.maxHintLevel), "İpucu almadın ya da yalnızca ilk ipucunu aldın");

        int earned = StarRules.Count(p.attempts, p.usedStepMode, p.maxHintLevel);
        resultsStars.Clear();
        var stars = new List<StarElement>();
        for (int i = 0; i < 3; i++)
        {
            var s = new StarElement { Filled = i < earned };
            s.AddToClassList("hidden");
            resultsStars.Add(s);
            stars.Add(s);
        }
        results.AddToClassList("visible");

        // Yıldızlar tek tek düşer.
        for (int i = 0; i < stars.Count; i++)
        {
            StarElement s = stars[i];
            results.schedule.Execute(() => s.RemoveFromClassList("hidden")).StartingIn(300 + i * 450);
        }
    }

    void AddResultRow(bool ok, string text)
    {
        var row = new VisualElement();
        row.AddToClassList("results-row");
        var star = new StarElement { Filled = ok };
        star.AddToClassList("small");
        row.Add(star);
        var l = new Label(text);
        l.AddToClassList("results-row-text");
        if (!ok) l.style.opacity = 0.55f;
        row.Add(l);
        resultsRows.Add(row);
    }

    // Daha çok yıldız için baştan: hatalı tarif geri gelir, deneme ve ipucu sıfırlanır.
    void RetryMaster()
    {
        results.RemoveFromClassList("visible");
        LevelProgress p = Progress;
        p.completed = false;
        p.attempts = 0;
        p.maxHintLevel = 0;
        p.usedStepMode = false;
        p.programJson = null;
        SaveNow();
        LoadStage(stageIndex);
    }

    void CloseResults()
    {
        results.RemoveFromClassList("visible");
        // Usta'dan sonra sıra Test'te (görevler arası geçiş gibi, sağ alttaki düğmeyle).
        if (HasQuiz && SaveSystem.Get(chapter.QuizId).testCorrect < 0)
            Say("Usta Görevi tamam! Sırada son bir iş var: Test. Hazır olunca sağ alttaki düğmeye bas.", DefneMood.Happy);
        else if (chapter != null && !string.IsNullOrEmpty(chapter.completeMessage))
            Say(chapter.completeMessage, DefneMood.Cheer);
        ShowNextButton();
    }

    // ================= Kayıt =================

    // Düzenlemeler sık olur; programı kısa bir gecikmeyle yaz.
    void ScheduleSave()
    {
        if (programArea == null) return;
        pendingSave?.Pause();
        pendingSave = programArea.schedule.Execute(SaveNow).StartingIn(800);
    }

    void SaveNow()
    {
        if (program == null || stages == null || stages.Count == 0) return;
        Progress.programJson = program.ToJson();
        SaveSystem.Save();
    }

    // ================= Yardımcılar =================

    /// <summary>
    /// Türkçe büyük harf (i → İ, ı → I). Luckiest Guy küçük harfleri de büyük çizdiği için
    /// o fontla yazılan metinler önceden çevrilir; yoksa "işi" ekranda "IŞI" okunur.
    /// CultureInfo("tr-TR") WebGL'de olmayabilir, bu yüzden elle.
    /// </summary>
    public static string TrUpper(string s) =>
        string.IsNullOrEmpty(s) ? s : s.Replace('i', 'İ').Replace('ı', 'I').ToUpperInvariant();

    IVisualElementScheduledItem defneCollapse, typing;
    string sayFull = "";
    int sayShown;
    DefneMood sayMood;
    const long TypeTickMs = 28; // ~35 harf/sn: 6. sınıf okuma hızına yakın

    bool IsTyping => typing != null && sayShown < sayFull.Length;

    // Defne yalnızca söyleyecek bir şeyi olunca konuşur: balon açılır, metin harf harf yazılır,
    // okuma süresi kadar kalır, sonra küçülüp yalnızca portre kalır. Portreye basınca son söz yeniden açılır.
    // Hata (Düşünceli) mesajları öğrenci düzeltirken lazım olabilir, onlar daha uzun kalır.
    void Say(string text, DefneMood mood)
    {
        sayFull = text ?? "";
        sayShown = 0;
        sayMood = mood;
        defne.RemoveFromClassList("collapsed");
        defne.RemoveFromClassList("done-typing");
        defneCollapse?.Pause();
        typing?.Pause();
        defne.EnableInClassList("thinking", mood == DefneMood.Thinking);
        defne.EnableInClassList("happy", mood == DefneMood.Happy);
        defne.EnableInClassList("cheer", mood == DefneMood.Cheer);
        ShowTyped();
        typing = defne.schedule.Execute(() =>
        {
            sayShown++;
            if (sayShown >= sayFull.Length) FinishTyping(); else ShowTyped();
        }).Every(TypeTickMs);
    }

    // Yazılmamış kısım saydam olarak durur: balonun boyu yazarken zıplamaz.
    void ShowTyped() =>
        defneText.text = sayShown >= sayFull.Length
            ? sayFull
            : sayFull.Substring(0, sayShown) + "<color=#00000000>" + sayFull.Substring(sayShown) + "</color>";

    void FinishTyping()
    {
        typing?.Pause();
        typing = null;
        sayShown = sayFull.Length;
        ShowTyped();
        defne.AddToClassList("done-typing");
        if (!introActive) ScheduleCollapse();
    }

    void ScheduleCollapse()
    {
        defneCollapse?.Pause();
        long ms = 5000 + sayFull.Length * 70L;
        if (sayMood == DefneMood.Thinking) ms *= 2;
        defneCollapse = defne.schedule.Execute(() => defne.AddToClassList("collapsed")).StartingIn(ms);
    }

    void ClearMarks()
    {
        programArea.Query(className: "error").ForEach(e => e.RemoveFromClassList("error"));
        palette.Query(className: "hinted").ForEach(e => e.RemoveFromClassList("hinted"));
        programArea.Query(className: "hinted").ForEach(e => e.RemoveFromClassList("hinted"));
    }

    void Shake(VisualElement el)
    {
        int n = 0;
        el.schedule.Execute(() =>
        {
            n++;
            el.EnableInClassList("shake", n % 2 == 1 && n < 7);
        }).Every(60).Until(() => n >= 7);
    }
}

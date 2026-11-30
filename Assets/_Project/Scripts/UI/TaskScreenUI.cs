using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

public enum DefneMood { Calm, Thinking, Happy }

/// <summary>
/// Görev ekranı (Docs/UI.md "Görev ekranı"): iş kartı, aşama göstergesi, blok listesi,
/// program alanı, alt bant düğmeleri ve Defne'nin konuşma balonu.
///
/// Blok ekleme tıklayarak: listedeki bloğa tıklayınca seçili yerin arkasına eklenir.
/// Programdaki bloğa tıklamak o bloğu seçer (yeni bloklar onun arkasına gelir).
/// Bloğun üstündeki çip parametreyi değiştirir (araba → ördek → top), ▲ ▼ taşır, × siler.
/// </summary>
[RequireComponent(typeof(UIDocument))]
public class TaskScreenUI : MonoBehaviour
{
    [SerializeField] Factory factory;
    [SerializeField] Interpreter interpreter;
    [Tooltip("Sol panelin ekran genişliğine oranı (USS'deki .left-panel ile aynı). Kamera bu kadar kaydırılır.")]
    [SerializeField, Range(0f, 0.6f)] float panelFraction = 0.34f;

    List<TaskLevel> stages;
    int stageIndex;
    TaskLevel Level => stages[stageIndex];

    BlockProgram program;
    readonly Dictionary<Block, VisualElement> views = new();

    // Ekleme yeri: bu listenin bu sırasına
    List<Block> insertList;
    int insertIndex;
    Block selectedBlock;      // seçili blok (çerçeveli); null ise gövde yuvası ya da program sonu
    List<Block> selectedSlot; // seçili gövde yuvası

    bool running, stepping;
    int hintLevel;
    VisualElement runningView;

    // UI
    VisualElement palette, programArea, defne, stagesBar;
    ScrollView programScroll;
    Label cardTitle, cardText, stamp, defneText;
    Button runBtn, stepBtn, speedBtn, resetBtn, hintBtn, nextBtn;

    void Start()
    {
        VisualElement root = GetComponent<UIDocument>().rootVisualElement;
        palette = root.Q("palette");
        programArea = root.Q("program");
        programScroll = root.Q<ScrollView>("program-scroll");
        programScroll.mode = ScrollViewMode.Vertical;
        programScroll.horizontalScrollerVisibility = ScrollerVisibility.Hidden;
        defne = root.Q("defne");
        stagesBar = root.Q("stages");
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

        runBtn.clicked += OnRun;
        stepBtn.clicked += OnStep;
        speedBtn.clicked += OnSpeed;
        resetBtn.clicked += OnReset;
        hintBtn.clicked += OnHint;
        nextBtn.clicked += () => LoadStage(stageIndex + 1);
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
        stages = DemoLevels.Chapter1();
        LoadStage(0);
    }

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
        if (index < 0 || index >= stages.Count) return;
        BlockType[] previousPalette = index > 0 ? stages[index - 1].palette : null;
        stageIndex = index;
        interpreter.Abort();
        running = stepping = false;
        hintLevel = 0;

        cardTitle.text = Level.cardTitle;
        cardText.text = Level.cardText;
        stamp.RemoveFromClassList("visible");
        nextBtn.RemoveFromClassList("visible");

        program = new BlockProgram(Block.Start());
        SelectEnd();
        BuildStages();
        BuildPalette(previousPalette);
        RebuildProgram();
        factory.Load(Level.belt);
        Say(Level.intro, DefneMood.Calm);
        UpdateButtons();
    }

    void BuildStages()
    {
        stagesBar.Clear();
        for (int i = 0; i < stages.Count + 1; i++)
        {
            bool isMaster = i == stages.Count; // Usta Görevi (Katman 4'te gelecek)
            var l = new Label(isMaster ? "Usta" : stages[i].stageName);
            l.AddToClassList("stage");
            if (i == stageIndex) l.AddToClassList("current");
            else if (i < stageIndex) l.AddToClassList("done");
            stagesBar.Add(l);
        }
    }

    // ================= Blok listesi =================

    void BuildPalette(BlockType[] previous)
    {
        palette.Clear();
        foreach (BlockType type in Level.palette)
        {
            BlockType t = type;
            var b = new Button(() => AddBlock(t)) { text = PaletteText(t) };
            b.AddToClassList("palette-block");
            b.AddToClassList(Category(t));
            b.userData = t;
            if (previous != null && !previous.Contains(t)) b.AddToClassList("new"); // yeni açılan blok parlar
            palette.Add(b);
        }
    }

    void AddBlock(BlockType type)
    {
        if (running) return;
        ClearMarks();
        palette.Query<Button>().ForEach(b => b.RemoveFromClassList("new"));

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
        programArea.Clear();
        views.Clear();
        runningView = null;
        BuildList(program.blocks, programArea);
        RefreshSelection();
    }

    void BuildList(List<Block> list, VisualElement container)
    {
        foreach (Block b in list) container.Add(BuildBlock(b, list));
    }

    VisualElement BuildBlock(Block b, List<Block> parent)
    {
        var el = new VisualElement();
        el.AddToClassList("block");
        el.AddToClassList(Category(b.type));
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
            var chip = new Button(() =>
            {
                if (running) return;
                CycleParam(b);
                ClearMarks();
                RebuildProgram();
            }) { text = param };
            chip.AddToClassList("chip");
            if (b.type == BlockType.Paint) chip.AddToClassList("color-" + b.color.ToString().ToLowerInvariant());
            row.Add(chip);
        }

        var tools = new VisualElement();
        tools.AddToClassList("block-tools");
        row.Add(tools);
        if (b.type != BlockType.Start)
        {
            tools.Add(Tool("▲", () => Move(b, parent, -1)));
            tools.Add(Tool("▼", () => Move(b, parent, +1)));
        }
        tools.Add(Tool("×", () => Delete(b, parent)));

        row.RegisterCallback<ClickEvent>(e =>
        {
            if (running || e.target is Button) return;
            SelectBlock(b, parent);
            e.StopPropagation();
        });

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

    void Delete(Block b, List<Block> parent)
    {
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

    static void CycleParam(Block b)
    {
        switch (b.type)
        {
            case BlockType.Mold:
                b.toyType = b.toyType switch { ToyType.Car => ToyType.Duck, ToyType.Duck => ToyType.Ball, _ => ToyType.Car };
                break;
            case BlockType.Paint:
                b.color = b.color switch { ToyColor.Red => ToyColor.Green, ToyColor.Green => ToyColor.Blue, _ => ToyColor.Red };
                break;
            case BlockType.Send:
                b.bin = b.bin switch { BinId.A => BinId.B, BinId.B => BinId.C, _ => BinId.A };
                break;
            case BlockType.Repeat:
                b.count = b.count >= 10 ? 2 : b.count + 1;
                break;
        }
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
        BlockType.Paint => TrNames.Of(b.color),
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
        nextBtn.RemoveFromClassList("visible");
        factory.Load(Level.belt);

        running = true;
        stepping = step;
        interpreter.StepMode = step;
        UpdateButtons();
        if (step) Say("Bu düğmeyle makineleri tek tek çalıştırabiliriz. Her basışta bir adım ilerleriz.", DefneMood.Calm);
        interpreter.Run(program, Level.options);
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
            palette.Query<Button>().ForEach(b =>
            {
                if (b.userData is BlockType t && t == Level.hintBlock) b.AddToClassList("hinted");
            });
        hintLevel++;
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
            stamp.AddToClassList("visible");
            Say(Level.success, DefneMood.Happy);
            if (stageIndex + 1 < stages.Count) nextBtn.AddToClassList("visible");
        }
        else
        {
            Say("Hmm, bakalım... " + report.problems[0], DefneMood.Thinking);
        }
    }

    // ================= Yardımcılar =================

    void Say(string text, DefneMood mood)
    {
        defneText.text = text;
        defne.EnableInClassList("thinking", mood == DefneMood.Thinking);
        defne.EnableInClassList("happy", mood == DefneMood.Happy);
    }

    void ClearMarks()
    {
        programArea.Query(className: "error").ForEach(e => e.RemoveFromClassList("error"));
        palette.Query(className: "hinted").ForEach(e => e.RemoveFromClassList("hinted"));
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

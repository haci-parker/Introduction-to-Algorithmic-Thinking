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
    [Tooltip("Bütün bölümler, sırayla. Boşsa yalnızca 'chapter'.")]
    [SerializeField] List<ChapterData> chapters = new();
    [SerializeField] ChapterData chapter; // şu anki bölüm (sahne kurulurken Bölüm 1)
    [Tooltip("Sol panelin ekran genişliğine oranı (USS'deki .left-panel ile aynı). Kamera bu kadar kaydırılır.")]
    [SerializeField, Range(0f, 0.6f)] float panelFraction = 0.34f;

    List<LevelData> stages;
    int stageIndex;
    List<ChapterData> chapterList;
    int chapterIndex;
    bool unlockAll; // Editor'de "Bu görevden oyna": kilitler yok sayılır

    /// <summary>Editor paneli "Bu görevden oyna" bu anahtara görev kimliğini yazar (yalnızca Editor).</summary>
    public const string DebugStartKey = "bant-ustasi/start-level";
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
    // Bölüm 3, iki turlu görev: şu anki tur (0'dan) ve gecikmeli ikinci turun iptali için sayaç.
    int round;
    int runToken;
    int hintLevel;
    VisualElement runningView;
    IVisualElementScheduledItem pendingSave;

    // UI
    VisualElement palette, programArea, defne, stagesBar, card;
    VisualElement flowchart, results, resultsStars, resultsRows;
    VisualElement learnedOverlay;                 // Defne'nin notu / bölüm özeti (LearnedPanel)
    IVisualElementScheduledItem learnedSchedule;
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
            else if (HasQuiz && !GoesToNextChapter) OpenQuiz(); // Usta'dan sonra: Test
            else if (HasNextChapter)
            {
                if (GameFlow.HubAvailable) ReturnToHub(true); // bölüm bitti: maketine dön, oda canlansın
                else LoadChapter(chapterIndex + 1);
            }
        };
        Button homeBtn = root.Q<Button>("home");
        if (homeBtn != null)
        {
            homeBtn.style.display = GameFlow.HubAvailable ? DisplayStyle.Flex : DisplayStyle.None;
            homeBtn.clicked += () => ReturnToHub(false);
        }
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
        interpreter.OnConditionEvaluated += OnConditionEvaluated;
        interpreter.OnLoopTurn += OnLoopTurn;
        interpreter.OnCounterChanged += OnCounterChanged;

        ShiftCameraForPanel();
        chapterList = chapters.Where(c => c != null && c.levels.Count > 0).ToList();
        if (chapterList.Count == 0 && chapter != null) chapterList.Add(chapter);
        if (chapterList.Count == 0)
        {
            stages = new List<LevelData>();
            Say("Görev verisi bulunamadı. 'Bant Ustası > Task sahnesini kur' menüsünü çalıştır.", DefneMood.Thinking);
            return;
        }

        int startChapter = FirstUnfinishedChapter(), startStage = -1;
        // Hub'dan gelindiyse öğrencinin seçtiği oda; giriş her gelişte oynar (kamera geri çekilir, Defne anlatır).
        bool fromHub = GameFlow.RequestedChapter >= 0 && GameFlow.RequestedChapter < chapterList.Count;
        if (fromHub) startChapter = GameFlow.RequestedChapter;
        int requestedStage = fromHub ? GameFlow.RequestedStage : -1;
        GameFlow.RequestedChapter = -1;
        GameFlow.RequestedStage = -1;
        int startLevels = chapterList[startChapter].levels.Count;
        if (requestedStage >= 0 && requestedStage < startLevels) startStage = requestedStage;
        else if (requestedStage == GameFlow.QuizStage) { startStage = startLevels - 1; openQuizAfterIntro = true; }
#if UNITY_EDITOR
        string debugId = UnityEditor.SessionState.GetString(DebugStartKey, "");
        UnityEditor.SessionState.EraseString(DebugStartKey);
        for (int c = 0; c < chapterList.Count && debugId != ""; c++)
        {
            int i = chapterList[c].levels.FindIndex(l => l != null && l.id == debugId);
            if (i < 0) continue;
            startChapter = c; startStage = i; unlockAll = true;
            break;
        }
#endif
        SetChapter(startChapter);
        LoadStage(startStage >= 0 ? startStage : FirstUnfinished());
        if (!introPlayed || fromHub) StartCoroutine(PlayIntro());
    }

    /// <summary>
    /// Hub'a dön (Docs/UI.md "Geçişler"). Yarıda bırakınca perde Fabrika düğmesinin üstünde,
    /// bölüm bitince ekranın ortasında kapanır; Hub'da kamera odaya yakın başlayıp geri çekilir.
    /// </summary>
    void ReturnToHub(bool chapterDone)
    {
        if (SceneTransition.Busy || !GameFlow.HubAvailable) return;
        if (running) interpreter.Abort();
        SaveNow();
        GameFlow.ReturnRoom = chapterIndex;
        Vector2 at = new(0.5f, 0.5f);
        Button home = uiRoot.Q<Button>("home");
        if (!chapterDone && home != null && uiRoot.panel != null)
        {
            Rect screen = uiRoot.panel.visualTree.layout, b = home.worldBound;
            if (screen.width > 0f && screen.height > 0f)
                at = new Vector2(b.center.x / screen.width, 1f - b.center.y / screen.height);
        }
        SceneTransition.Go(GameFlow.HubScene, at, "Maket masası", "Fabrikaya dönüyoruz", new Vector2(0.5f, 0.5f));
    }

    // ================= Giriş =================
    // Task sahnesi oturumda ilk açıldığında: kamera hafifçe yaklaşır, Defne ekranın ortasında
    // harf harf konuşur, öğrenci basınca balon köşesine kayar ve paneller sırayla belirir.
    // Aşama geçişlerinde ve "Tekrar dene"de oynamaz (sıkıcı olmasın).

    static bool introPlayed;
    bool introActive, introContinue;
    bool openQuizAfterIntro; // Hub'da "Test" adımına tıklandı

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
        introDefneBase = new Vector2(r.center.x - d.center.x, r.center.y - d.center.y);
        defne.style.translate = new Translate(introDefneBase.x, introDefneBase.y);
        defne.style.scale = new Scale(new Vector3(1.15f, 1.15f, 1f));
        yield return new WaitForSeconds(zoomTime * 0.6f);
        defne.style.transitionDuration = StyleKeyword.Null;
        Say(Level.intro, DefneMood.Calm); // yazma, balon görününce baştan başlasın
        defne.RemoveFromClassList("intro-hidden");

        // Bölüm 4'ün ilk görevi: ok paket kutusunu ve sayaç tabelasını gösterir.
        if (stageIndex == 0 && Level.UsesCounter) ShowGuideArrow(factory.PackBoxPoint, 2.1f);
        // Bölümün ilk koşul görevi: Defne "köşedeki tarayıcı" derken bir ok tarayıcıyı gösterir.
        else if (stageIndex == 0 && Level.UsesScanner) ShowGuideArrow(factory.ScannerPoint);
        // Bölümün ilk döngü görevi: "bandın başındaki hazne" derken ok hazneyi gösterir.
        else if (stageIndex == 0 && Level.UsesLoops) ShowGuideArrow(factory.HopperPoint, 2.1f);

        while (!introContinue) yield return null;
        HideGuideArrow();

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
        if (openQuizAfterIntro)
        {
            openQuizAfterIntro = false;
            OpenQuiz();
            yield break;
        }
        // Paneller artık görünüyor: talimat şimdi anlamlı.
        if (!string.IsNullOrEmpty(Level.introAction)) Say(Level.introAction, DefneMood.Calm);
        else ScheduleCollapse();
    }

    // ================= Bölümler =================

    void SetChapter(int index)
    {
        chapterIndex = index;
        chapter = chapterList[index];
        stages = chapter.levels;
    }

    bool ChapterFinished(ChapterData c) =>
        c.levels.All(l => l == null || SaveSystem.IsCompleted(l.id)) &&
        (c.quiz == null || c.quiz.Count == 0 || SaveSystem.Get(c.QuizId).testCorrect >= 0);

    int FirstUnfinishedChapter()
    {
        for (int i = 0; i < chapterList.Count; i++)
            if (!ChapterFinished(chapterList[i])) return i;
        return chapterList.Count - 1;
    }

    bool HasNextChapter => chapterList != null && chapterIndex + 1 < chapterList.Count;

    // Son görevde ve test çözülmüşse sağ alttaki düğme sonraki bölüme götürür.
    bool GoesToNextChapter => HasNextChapter && stageIndex == stages.Count - 1 && ChapterFinished(chapter);

    /// <summary>Sonraki bölüme geç: yeni oda, Defne'nin girişi yeniden oynar.</summary>
    void LoadChapter(int index)
    {
        if (index < 0 || index >= chapterList.Count || running) return;
        SaveNow();
        program = null;
        SetChapter(index);
        stageIndex = 0;
        LoadStage(FirstUnfinished());
        StartCoroutine(PlayIntro());
    }

    // ================= Yön oku (Kicky Soccer tutorial oku) =================
    // Sahnedeki bir noktanın üstünde, aşağıyı gösterir ve yukarı aşağı sallanır.

    VisualElement guideArrow;
    IVisualElementScheduledItem guideArrowTick;
    const float GuideArrowBob = 14f;     // piksel
    const float GuideArrowSpeed = 1.6f;  // saniyede sallanma

    Vector2 introDefneBase; // girişte Defne'nin ortaya taşındığı kayma

    // up: hedefin ne kadar üstünü göstersin (hazne için ağızdan tepeye).
    void ShowGuideArrow(Transform target, float up = 0.25f)
    {
        HideGuideArrow();
        Camera cam = Camera.main;
        if (target == null || cam == null) return;
        guideArrow = new VisualElement { pickingMode = PickingMode.Ignore };
        guideArrow.AddToClassList("guide-arrow");
        uiRoot.Add(guideArrow); // en üstte: Defne'nin balonunun da önünde
        float start = Time.unscaledTime;
        guideArrowTick = guideArrow.schedule.Execute(() =>
        {
            if (target == null || guideArrow.panel == null) return;
            Vector3 sp = cam.WorldToScreenPoint(target.position + Vector3.up * up);
            Vector2 p = RuntimePanelUtils.ScreenToPanel(guideArrow.panel, new Vector2(sp.x, Screen.height - sp.y));
            p = uiRoot.WorldToLocal(p);
            float bob = (Mathf.Sin((Time.unscaledTime - start) * Mathf.PI * 2f * GuideArrowSpeed) * 0.5f + 0.5f) * GuideArrowBob;
            // Ok aşağıyı gösterir: ucu hedefin hemen üstünde.
            Rect r = guideArrow.layout;
            float w = float.IsNaN(r.width) ? 0f : r.width, h = float.IsNaN(r.height) ? 0f : r.height;
            guideArrow.style.left = p.x - w * 0.5f;
            guideArrow.style.top = p.y - h - bob;
            KeepDefneClearOfArrow(new Rect(p.x - w * 0.5f, p.y - h - GuideArrowBob, w, h + GuideArrowBob));
        }).Every(16);
    }

    // Ortadaki balon okun üstüne düşerse balonu okun yanına kaydır (hazne balonun arkasında kalıyordu).
    // Ok soldaysa balon sağa, sağdaysa sola kayar; çakışma yoksa balon ortada kalır.
    void KeepDefneClearOfArrow(Rect arrow)
    {
        if (!defne.ClassListContains("intro")) return;
        // Balonun ortadaki (temel kaymalı) yeri: şu anki konumdan uygulanan kaymayı çıkarıp temel kaymayı ekle.
        Rect now = uiRoot.WorldToLocal(defne.worldBound);
        Translate t = defne.resolvedStyle.translate;
        var b = new Rect(now.x - t.x.value + introDefneBase.x, now.y - t.y.value + introDefneBase.y, now.width, now.height);
        float want = introDefneBase.x;
        if (b.Overlaps(arrow))
            want += arrow.center.x < b.center.x ? arrow.xMax + 24f - b.xMin : -(b.xMax + 24f - arrow.xMin);
        if (Mathf.Abs(defne.style.translate.value.x.value - want) < 2f) return;
        defne.style.translate = new Translate(want, introDefneBase.y);
    }

    void HideGuideArrow()
    {
        guideArrowTick?.Pause();
        guideArrowTick = null;
        guideArrow?.RemoveFromHierarchy();
        guideArrow = null;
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
        if (unlockAll) return true;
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
        interpreter.OnConditionEvaluated -= OnConditionEvaluated;
        interpreter.OnLoopTurn -= OnLoopTurn;
        interpreter.OnCounterChanged -= OnCounterChanged;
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
        round = 0;
        runToken++;
        hintLevel = Progress.maxHintLevel;

        cardTitle.text = TrUpper(Level.cardTitle);
        cardText.text = Level.cardText;
        card.EnableInClassList("master", Level.isMaster);
        stamp.EnableInClassList("visible", Progress.completed);
        if (Progress.completed && HasNextStep) ShowNextButton();
        else SetCornerNext(false); // yeni etkinlik: ipucu büyüyerek geri gelsin
        results.RemoveFromClassList("visible");
        CloseLearned();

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
        factory.SetScannerVisible(Level.UsesScanner);
        factory.SetHopperVisible(Level.UsesLoops);
        factory.SetPackingVisible(Level.UsesCounter);
        SetupCounterSign();
        factory.Load(Level.BeltForRun());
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
        // Karar kutusu varsa evet dalı sağa açılır: panel genişler.
        flowchart.EnableInClassList("wide", has && Level.flowchart.Exists(x => x.StartsWith("?")));
        if (!has) return;
        // Şekiller (Docs, video ile aynı dil): oval = Başla / son, dikdörtgen = işlem, eşkenar dörtgen = karar.
        // Karar satırı veride "?Soru|evet dalındaki işler" biçiminde: evet sağa, hayır aşağı gider.
        bool afterDecision = false;
        for (int i = 0; i < Level.flowchart.Count; i++)
        {
            string line = Level.flowchart[i];
            if (i > 0) flowSteps.Add(FlowRow(FlowArrow(), afterDecision ? FlowSmall("hayır") : null));
            bool last = i == Level.flowchart.Count - 1;

            if (line.StartsWith("?"))
            {
                string[] parts = line.Substring(1).Split('|');
                var side = new VisualElement();
                side.AddToClassList("flow-branch");
                side.Add(FlowSmall("evet →"));
                if (parts.Length > 1) side.Add(FlowStep(parts[1], false));
                flowSteps.Add(FlowRow(new FlowDiamond(parts[0]), side));
                afterDecision = true;
            }
            else
            {
                flowSteps.Add(FlowRow(FlowStep(line, i == 0 || last), null));
                afterDecision = false;
            }
        }
    }

    // Akış şeması satırı: solda ana akış sütunu, sağda (varsa) evet dalı.
    static VisualElement FlowRow(VisualElement main, VisualElement side)
    {
        var row = new VisualElement();
        row.AddToClassList("flow-row");
        var cell = new VisualElement();
        cell.AddToClassList("flow-main");
        cell.Add(main);
        row.Add(cell);
        var right = new VisualElement();
        right.AddToClassList("flow-side");
        if (side != null) right.Add(side);
        row.Add(right);
        return row;
    }

    static Label FlowStep(string text, bool terminal)
    {
        var l = new Label(text);
        l.AddToClassList("flow-step");
        if (terminal) l.AddToClassList("terminal");
        return l;
    }

    static VisualElement FlowArrow()
    {
        var a = new VisualElement();
        a.AddToClassList("flow-arrow");
        return a;
    }

    static Label FlowSmall(string text)
    {
        var l = new Label(text);
        l.AddToClassList("flow-small");
        return l;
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
            b.AddToClassList(Category(t));
            if (t == BlockType.CounterValue)
            {
                // Scratch'teki gibi oval değişken: yapboz değil, döngünün boşluğuna oturur.
                b.AddToClassList("palette-reporter");
                b.Add(ReporterPill());
            }
            else
            {
                // Yazı ayrı Label'da, yapboz dolgusunun üstünde.
                var text = new Label(t == BlockType.SetCounter ? "sayaç =" : PaletteText(t)) { pickingMode = PickingMode.Ignore };
                text.AddToClassList("palette-block-text");
                b.Add(text);
                if (t == BlockType.SetCounter)
                {
                    b.AddToClassList("palette-inline");
                    b.Add(EmptyOval()); // "sayaç = ◯": sayı ovale yazılır
                }
                PuzzleShape.Attach(b, t == BlockType.Start);
            }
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

        if (type == BlockType.CounterValue)
        {
            // Tıklayınca: programdaki ilk boş döngü boşluğuna oturur.
            Block hole = program.All().FirstOrDefault(b => b.type == BlockType.Repeat && !b.countFromVar && b.count <= 0);
            if (hole == null)
            {
                Say("Sayaç bloğu döngünün boşluğuna girer. Önce programa bir '( ) kere tekrarla' koy, sonra sayacı boşluğa sürükle.", DefneMood.Calm);
                return;
            }
            hole.countFromVar = true;
            RebuildProgram();
            return;
        }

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

    Block NewBlock(BlockType t) => t switch
    {
        BlockType.Mold => Block.Mold(ToyType.Car),
        BlockType.Paint => Block.Paint(ToyColor.Red),
        BlockType.Send => Block.Send(BinId.A),
        BlockType.Stamp => Block.Stamp(),
        BlockType.Repeat => Level.UsesVariable ? new Block(BlockType.Repeat) { count = 0 } : Block.Repeat(3), // Bölüm 4: boşluklu döngü
        BlockType.SetCounter => Block.SetCounter(0),
        // Soru boş gelir: varsayılan bir soru (ör. "bozuk mu?") çözümü ele vermesin, öğrenci kendisi seçsin.
        BlockType.If => Block.If(Condition.Of(ConditionTest.Empty()), new Block[0]),
        BlockType.IfElse => Block.If(Condition.Of(ConditionTest.Empty()), new Block[0], new Block[0]),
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

        if (b.IsIf)
        {
            row.AddToClassList("if-row");
            AddConditionChips(row, b);
        }
        if (b.type == BlockType.SetCounter) AddNumberField(row, b);
        if (IsSlotRepeat(b))
        {
            label.text = "kere tekrarla";
            row.Insert(0, VarSlot(b)); // ( ) kere tekrarla
        }

        string param = IsSlotRepeat(b) ? null : ParamText(b);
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
            if (b.HasElse)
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
        OpenMenu(chip, options, ParamText(b));
    }

    void OpenMenu(VisualElement chip, List<(string text, string cls, System.Action apply)> options, string current)
    {
        var backdrop = new VisualElement();
        backdrop.AddToClassList("menu-backdrop");
        backdrop.RegisterCallback<PointerDownEvent>(e => { if (e.target == backdrop) backdrop.RemoveFromHierarchy(); });

        var menu = new ScrollView();
        menu.AddToClassList("param-menu");
        Rect r = uiRoot.WorldToLocal(chip.worldBound);
        menu.style.left = r.xMin;
        menu.style.top = r.yMax + 4;
        menu.style.minWidth = r.width;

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

    // ================= Sayı kutucuğu (sayaç = ___ olsun) =================
    // Öğrenci sayıyı kendisi yazar. Yalnızca rakam girilir (eksi, virgül, harf, özel karakter yok), en çok 3 hane.
    // Boş bırakılırsa kutucuktan çıkınca 0 olur.

    void AddNumberField(VisualElement row, Block b)
    {
        var field = new TextField { value = b.count.ToString(), maxLength = 3, isDelayed = false };
        field.AddToClassList("number-field");
        field.SetEnabled(!running);
        field.RegisterValueChangedCallback(e =>
        {
            if (running) { field.SetValueWithoutNotify(b.count.ToString()); return; }
            string digits = OnlyDigits(e.newValue);
            if (digits != e.newValue) field.SetValueWithoutNotify(digits); // yapıştırılan / yazılan geçersiz karakterler silinir
            if (digits.Length > 0 && int.TryParse(digits, out int n))
            {
                b.count = Mathf.Clamp(n, 0, Block.MaxCounterValue);
                ClearMarks();
                ScheduleSave(); // programı baştan çizme: yazarken imleç kaybolmasın
            }
        });
        field.RegisterCallback<FocusOutEvent>(_ =>
        {
            if (OnlyDigits(field.value).Length == 0) b.count = 0;
            field.SetValueWithoutNotify(b.count.ToString()); // "007" → "7", boş → "0"
            ScheduleSave();
        });
        row.Add(field);
    }

    // ================= Oval değişken ve döngü boşluğu (Bölüm 4) =================
    // "( ) kere tekrarla": döngüde boşluk açılır, oval "sayaç" bloğu oraya sürüklenir.
    // Boşluktaki sayaca tıklamak onu çıkarır (boşluk yeniden açılır).

    static bool IsSlotRepeat(Block b) => b.type == BlockType.Repeat && (b.countFromVar || b.count <= 0);

    static Label ReporterPill()
    {
        var pill = new Label("sayaç") { pickingMode = PickingMode.Ignore };
        pill.AddToClassList("reporter");
        return pill;
    }

    static VisualElement EmptyOval()
    {
        var o = new VisualElement { pickingMode = PickingMode.Ignore };
        o.AddToClassList("empty-oval");
        return o;
    }

    VisualElement VarSlot(Block b)
    {
        var slot = new VisualElement { userData = b };
        slot.AddToClassList("var-slot");
        if (b.countFromVar)
        {
            slot.AddToClassList("filled");
            var pill = new Button(() =>
            {
                if (running) return;
                b.countFromVar = false;
                ClearMarks();
                RebuildProgram();
            }) { text = "sayaç" };
            pill.AddToClassList("reporter");
            pill.tooltip = "Çıkarmak için tıkla";
            slot.Add(pill);
        }
        return slot;
    }

    static string OnlyDigits(string s)
    {
        if (string.IsNullOrEmpty(s)) return "";
        var sb = new System.Text.StringBuilder(s.Length);
        foreach (char c in s) if (c >= '0' && c <= '9') sb.Append(c); // char.IsDigit Arapça vb. rakamları da kabul eder
        return sb.ToString();
    }

    // ================= Koşul (Eğer bloğu) =================
    // Scratch'teki gibi: eğer ⟨ kırmızı mı? ⟩ ise. Koşul menüden seçilir;
    // görev izin veriyorsa ortadaki çiple VE / VEYA ve ikinci soru eklenir.

    void AddConditionChips(VisualElement row, Block b)
    {
        b.condition ??= Condition.Of(ConditionTest.Empty());
        var cond = new VisualElement();
        cond.AddToClassList("cond");
        row.Add(cond);

        cond.Add(TestChip(b, second: false));
        bool logic = b.condition.op is LogicOp.And or LogicOp.Or;
        if (Level.allowLogic || logic)
        {
            Button op = null;
            op = new Button(() =>
            {
                if (running) return;
                var opts = new List<(string, string, System.Action)>
                {
                    ("tek soru", null, () => b.condition.op = LogicOp.None),
                    ("VE", null, () => SetLogic(b, LogicOp.And)),
                    ("VEYA", null, () => SetLogic(b, LogicOp.Or)),
                };
                OpenMenu(op, opts, OpText(b.condition.op));
            }) { text = (logic ? OpText(b.condition.op) : "ve / veya") + "  ▼" };
            op.AddToClassList("chip");
            op.AddToClassList("op-chip");
            if (!logic) op.AddToClassList("op-empty");
            cond.Add(op);
            if (logic) cond.Add(TestChip(b, second: true));
        }
        var ise = new Label("ise");
        ise.AddToClassList("block-label");
        row.Add(ise);
    }

    static string OpText(LogicOp op) => op switch { LogicOp.And => "VE", LogicOp.Or => "VEYA", _ => "tek soru" };

    void SetLogic(Block b, LogicOp op)
    {
        bool hadSecond = b.condition.op is LogicOp.And or LogicOp.Or;
        b.condition.op = op;
        if (hadSecond) return;
        if (b.condition.first.IsEmpty) { b.condition.second = ConditionTest.Empty(); return; }
        // İkinci soru: ilkinden farklı türde bir seçenek varsa o (kırmızı VE araba), yoksa ilkinden farklı herhangi biri.
        List<ConditionTest> choices = Level.ConditionChoices;
        ConditionTest pick = choices.FirstOrDefault(c => c.kind != b.condition.first.kind);
        if (pick.kind == b.condition.first.kind) pick = choices.FirstOrDefault(c => !c.SameAs(b.condition.first));
        b.condition.second = pick;
    }

    Button TestChip(Block b, bool second)
    {
        ConditionTest cur = second ? b.condition.second : b.condition.first;
        Button chip = null;
        chip = new Button(() =>
        {
            if (running) return;
            var opts = new List<(string, string, System.Action)>();
            foreach (ConditionTest c in Level.ConditionChoices)
            {
                ConditionTest t = c;
                opts.Add((t.Question, TestClass(t), () => { if (second) b.condition.second = t; else b.condition.first = t; }));
            }
            OpenMenu(chip, opts, cur.Question);
        }) { text = cur.Question + "  ▼" };
        chip.AddToClassList("chip");
        chip.AddToClassList("cond-chip");
        if (cur.IsEmpty) chip.AddToClassList("cond-empty");
        string cls = TestClass(cur);
        if (cls != null) chip.AddToClassList(cls);
        return chip;
    }

    static string TestClass(ConditionTest t) =>
        t.kind == TestKind.ColorIs && t.color != ToyColor.White ? "color-" + t.color.ToString().ToLowerInvariant() : null;

    // Koşul hesaplanınca bloğun yanında kısa "evet" / "hayır" etiketi (Docs/UI.md, Bölüm 2).
    void OnConditionEvaluated(Block b, bool ok)
    {
        if (!views.TryGetValue(b, out var el)) return;
        VisualElement row = el.Q(className: "block-row");
        if (row == null) return;
        row.Q(className: "cond-result")?.RemoveFromHierarchy();
        var tag = new Label(ok ? "evet" : "hayır"); // ✓ ✗ yazı tipinde yok; renk anlatır
        tag.AddToClassList("cond-result");
        tag.AddToClassList(ok ? "yes" : "no");
        var tools = row.Q(className: "block-tools");
        if (tools != null) row.Insert(row.IndexOf(tools), tag); else row.Add(tag);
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
        BlockType.IfElse => "Eğer … ise / değilse",
        BlockType.Stamp => "Damga vur",
        BlockType.Repeat => "Tekrarla",
        BlockType.RepeatUntilEmpty => "Bant boşalana kadar tekrarla",
        BlockType.Increment => "Sayacı artır",
        BlockType.ResetCounter => "Sayacı sıfırla",
        BlockType.CloseBox => "Kutuyu kapat",
        BlockType.SetCounter => "sayaç = ( )",
        BlockType.CounterValue => "sayaç",
        _ => t.ToString()
    };

    static string MainText(Block b) => b.type switch
    {
        BlockType.Mold => "Kalıba dök:",
        BlockType.Paint => "Boya:",
        BlockType.Send => "Gönder →",
        BlockType.Repeat => b.countFromVar ? "sayaç kere tekrarla" : b.count <= 0 ? "( ) kere tekrarla" : "Tekrarla:",
        BlockType.If or BlockType.IfElse => "eğer",
        BlockType.SetCounter => "sayaç =",
        _ => b.Label
    };

    static string ParamText(Block b) => b.type switch
    {
        BlockType.Mold => TrNames.Of(b.toyType),
        BlockType.Paint => TrNames.WithSymbol(b.color), // renk körlüğü: "kırmızı (üçgen)"
        BlockType.Send => b.bin.ToString(),
        BlockType.Repeat => b.countFromVar || b.count <= 0 ? null : b.count + " kez",
        _ => null
    };

    static string Category(BlockType t) => t switch
    {
        BlockType.Start => "cat-start",
        BlockType.Take => "cat-belt",
        BlockType.Mold or BlockType.Stamp => "cat-mold", // damga, kalıp presiyle aynı makine
        BlockType.Paint => "cat-paint",
        BlockType.Send => "cat-send",
        BlockType.Increment or BlockType.ResetCounter or BlockType.SetCounter or BlockType.CounterValue => "cat-var",
        BlockType.CloseBox => "cat-send", // paket kutusu A'da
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
        round = 0;
        runToken++;
        factory.Load(Level.BeltForRun(0));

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
        round = 0;
        runToken++; // bekleyen ikinci tur başlamasın
        ClearMarks();
        stamp.RemoveFromClassList("visible");
        factory.Load(Level.BeltForRun());
        SetCounterText(0);
        // Usta Görevi: tarif de ilk haline (dedenin hatalı programı) döner.
        if (Level.HasRecipe)
        {
            program = Level.CreateStarterProgram();
            SelectEnd();
            RebuildProgram();
            programScroll.scrollOffset = Vector2.zero;
            SaveNow();
        }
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
        programArea?.Query<TextField>(className: "number-field").ForEach(f => f.SetEnabled(!running)); // çalışırken sayı değişmesin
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
        bool wasStepping = stepping;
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
                Say("Hmm, bakalım... " + RoundPrefix + r.error, DefneMood.Thinking);
            }
            return;
        }

        CheckReport report = ResultChecker.Check(factory, Level.GoalFor(round), interpreter.Counter);
        if (report.success && round + 1 < Level.RoundCount)
        {
            NextRound(wasStepping);
            return;
        }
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
            // Bölüm 4 finali: kapanan kutular kamyona yüklenir, kamyon kasabaya gider.
            bool truck = Level.isMaster && Level.UsesCounter;
            if (truck) factory.StartCoroutine(factory.DriveTruck());
            // Kamyon görünsün diye sonuç kartı kamyon yola çıkınca gelir.
            if (Level.isMaster && firstTime && truck) uiRoot.schedule.Execute(ShowResults).StartingIn(5500);
            else if (Level.isMaster && firstTime) ShowResults();
            else
            {
                ShowNextButton();
                // Damga ve Defne'nin sevinci görünsün, sonra not ortada açılır (Usta'da ilk kez: yıldız kartından sonra).
                ShowLearnedNote(truck ? 5500 : 1100);
            }
        }
        else
        {
            Say("Hmm, bakalım... " + RoundPrefix + report.problems[0], DefneMood.Thinking);
        }
    }

    // ================= Turlar (Bölüm 3) =================
    // Program aynı görevde farklı bantlarla yeniden çalışır; hepsi doğruysa görev biter.

    // Program turu "sipariş" diye anılır; "tur" döngünün turları için (karışmasın).
    string RoundPrefix => Level.HasRounds ? (round + 1) + ". siparişte: " : "";

    void NextRound(bool step)
    {
        round++;
        int token = ++runToken;
        int n = Level.rounds[round].belt.Count;
        Say(round + ". sipariş tamam! Şimdi " + (round + 1) + ". sipariş: bu sefer " + n + " malzeme geliyor. Aynı program yeniden çalışacak.",
            DefneMood.Happy);
        running = true; // ara sırada program düzenlenmesin
        stepping = step;
        UpdateButtons();
        programArea.schedule.Execute(() =>
        {
            if (token != runToken) return; // bu arada Sıfırla'ya basıldı ya da görev değişti
            ClearMarks();
            factory.Load(Level.BeltForRun(round));
            interpreter.StepMode = stepping;
            interpreter.Run(program, Level.Options);
        }).StartingIn(1800);
    }

    // Döngünün yanında tur sayacı: "3 / 6" ya da "3. tur" (Docs/UI.md, Bölüm 3).
    void OnLoopTurn(Block b, int turn, int total)
    {
        if (!views.TryGetValue(b, out var el)) return;
        VisualElement row = el.Q(className: "block-row");
        if (row == null) return;
        row.Q(className: "loop-turn")?.RemoveFromHierarchy();
        var tag = new Label(total > 0 ? turn + " / " + total : turn + ". tur");
        tag.AddToClassList("loop-turn");
        var tools = row.Q(className: "block-tools");
        if (tools != null) row.Insert(row.IndexOf(tools), tag); else row.Add(tag);
    }

    // ================= Sayaç tabelası (Bölüm 4) =================
    // Paket kutusunun üstünde büyük sayı: "Sayaç 2". Her değişimde zıplar.

    Label counterSign;
    IVisualElementScheduledItem counterSignTick;

    void SetupCounterSign()
    {
        counterSignTick?.Pause();
        counterSign?.RemoveFromHierarchy();
        counterSign = null;
        Transform target = factory.PackBoxPoint;
        Camera cam = Camera.main;
        if (!Level.UsesCounter || target == null || cam == null) return;

        counterSign = new Label { pickingMode = PickingMode.Ignore };
        counterSign.AddToClassList("counter-sign");
        uiRoot.Insert(0, counterSign); // panellerin arkasında kalsın
        SetCounterText(0);
        counterSignTick = counterSign.schedule.Execute(() =>
        {
            if (target == null || counterSign?.panel == null) return;
            Vector3 sp = cam.WorldToScreenPoint(target.position + Vector3.up * 1.3f);
            Vector2 p = RuntimePanelUtils.ScreenToPanel(counterSign.panel, new Vector2(sp.x, Screen.height - sp.y));
            p = uiRoot.WorldToLocal(p);
            Rect r = counterSign.layout;
            float w = float.IsNaN(r.width) ? 0f : r.width, h = float.IsNaN(r.height) ? 0f : r.height;
            counterSign.style.left = p.x - w * 0.5f;
            counterSign.style.top = p.y - h;
        }).Every(16);
    }

    void SetCounterText(int value)
    {
        if (counterSign != null) counterSign.text = "Sayaç: " + value;
    }

    void OnCounterChanged(int value)
    {
        if (counterSign == null) return;
        bool changed = counterSign.text != "Sayaç: " + value;
        SetCounterText(value);
        if (!changed) return;
        counterSign.AddToClassList("bump");
        counterSign.schedule.Execute(() => counterSign?.RemoveFromClassList("bump")).StartingIn(160);
    }

    // ================= Usta Görevi sonucu =================

    // Bu görevden sonra gidilecek yer: sonraki görev ya da (son görevden sonra) Test.
    bool HasNextStep => stageIndex + 1 < stages.Count || ((HasQuiz || GoesToNextChapter) && stageIndex == stages.Count - 1);

    void ShowNextButton()
    {
        if (!HasNextStep) return;
        bool last = stageIndex + 1 >= stages.Count;
        bool toChapter = last && GoesToNextChapter;
        bool toTest = last && !toChapter;
        nextBtn.text = toChapter
            ? TrUpper(GameFlow.HubAvailable ? "Fabrikaya dön →" : chapterList[chapterIndex + 1].chapterName + " →")
            : toTest
                ? TrUpper("Test")
                : TrUpper(stages[stageIndex + 1].isMaster ? "Usta Görevi →" : "Sonraki aşama →");
        nextBtn.AddToClassList("btn-run"); // her geçiş Çalıştır'daki yeşil düğmeyle aynı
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
        if (Level.HasLearned)
        {
            ShowLearnedNote(0, AfterMasterResults);
            return;
        }
        AfterMasterResults();
    }

    void AfterMasterResults()
    {
        // Usta'dan sonra sıra Test'te (görevler arası geçiş gibi, sağ alttaki düğmeyle).
        if (HasQuiz && SaveSystem.Get(chapter.QuizId).testCorrect < 0)
            Say("Usta Görevi tamam! Sırada son bir iş var: Test. Hazır olunca sağ alttaki düğmeye bas.", DefneMood.Happy);
        else if (chapter != null && !string.IsNullOrEmpty(chapter.completeMessage))
            Say(chapter.completeMessage, DefneMood.Cheer);
        ShowNextButton();
    }

    // ================= Defne'nin notu: ne yaptık → ne öğrendik =================

    /// <summary>Aşama bitince ortada açılan not. Not yazılmamışsa yalnızca onClose çalışır.</summary>
    void ShowLearnedNote(int delayMs, System.Action onClose = null)
    {
        CloseLearned();
        if (!Level.HasLearned) { onClose?.Invoke(); return; }
        LevelData level = Level;
        learnedSchedule = uiRoot.schedule.Execute(() =>
        {
            learnedSchedule = null;
            if (level != Level) return; // bu arada başka aşamaya geçildi
            learnedOverlay = LearnedPanel.ShowNote(uiRoot, level, () => { learnedOverlay = null; onClose?.Invoke(); });
        });
        learnedSchedule.StartingIn(delayMs);
    }

    /// <summary>Bölüm sonu: "Bu bölümde neler öğrendik?" Özet yazılmamışsa yalnızca onClose çalışır.</summary>
    void ShowChapterSummary(System.Action onClose = null)
    {
        CloseLearned();
        if (chapter == null || chapter.learned == null || chapter.learned.Count == 0) { onClose?.Invoke(); return; }
        learnedOverlay = LearnedPanel.ShowSummary(uiRoot, chapter, () => { learnedOverlay = null; onClose?.Invoke(); });
    }

    void CloseLearned()
    {
        learnedSchedule?.Pause();
        learnedSchedule = null;
        learnedOverlay?.RemoveFromHierarchy();
        learnedOverlay = null;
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
        programArea.Query(className: "cond-result").ToList().ForEach(e => e.RemoveFromHierarchy());
        programArea.Query(className: "loop-turn").ToList().ForEach(e => e.RemoveFromHierarchy());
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

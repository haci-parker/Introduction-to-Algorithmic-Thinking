using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// Bölüm testi: Defne'nin "Makine Notlarım" kâğıdı.
/// Usta Görevi'nin sonuç ekranından "Devam"a basınca Defne öğrencinin eline bir kâğıt verir.
/// Öğrenci şıkları işaretler, kâğıdı Defne'ye verir; Defne yanlışlar için açıklama yazar.
/// Ardından bölüm puanı (Usta Görevi rubriği + test) ilk kez burada gösterilir.
/// Puan her sorudaki ilk (verilen) seçimden gelir; kâğıt verildikten sonra değişmez.
/// </summary>
public partial class TaskScreenUI
{
    VisualElement quizOverlay, quizPaperContent, quizDefnePortrait;
    Label quizDefneText;
    Button quizSubmit;
    int[] quizAnswers;
    readonly List<QuizRowView> quizRows = new();

    class QuizRowView
    {
        public QuizQuestion q;
        public List<VisualElement> options = new();
        public Label explain;
    }

    bool HasQuiz => chapter != null && chapter.quiz != null && chapter.quiz.Count > 0;

    /// <summary>Test, bölümün bütün görevleri (Usta dahil) bitince açılır.</summary>
    bool QuizUnlocked
    {
        get
        {
            foreach (LevelData l in stages) if (!SaveSystem.IsCompleted(l.id)) return false;
            return true;
        }
    }

    // ---------- Açılış ----------

    void OpenQuiz()
    {
        if (!HasQuiz || !QuizUnlocked) return;
        quizOverlay?.RemoveFromHierarchy();
        quizSubmitted = false;
        quizRows.Clear();
        quizAnswers = new int[chapter.quiz.Count];
        for (int i = 0; i < quizAnswers.Length; i++) quizAnswers[i] = -1;

        quizOverlay = new VisualElement();
        quizOverlay.AddToClassList("quiz-overlay");

        // Defne: kâğıdı veren
        var defneBox = new VisualElement();
        defneBox.AddToClassList("quiz-defne");
        quizDefnePortrait = new VisualElement();
        quizDefnePortrait.AddToClassList("quiz-defne-portrait");
        defneBox.Add(quizDefnePortrait);
        quizDefneText = new Label(chapter.quizHandOver);
        quizDefneText.AddToClassList("quiz-defne-text");
        defneBox.Add(quizDefneText);
        quizOverlay.Add(defneBox);

        // Kâğıt
        var paper = new VisualElement();
        paper.AddToClassList("quiz-paper");
        quizOverlay.Add(paper);

        var title = new Label("Makine Notlarım");
        title.AddToClassList("quiz-title");
        paper.Add(title);
        var sub = new Label("Defne'nin notları · Doğru cevabı işaretle");
        sub.AddToClassList("quiz-sub");
        paper.Add(sub);

        var scroll = new ScrollView(ScrollViewMode.Vertical);
        scroll.AddToClassList("quiz-scroll");
        scroll.horizontalScrollerVisibility = ScrollerVisibility.Hidden;
        scroll.touchScrollBehavior = ScrollView.TouchScrollBehavior.Clamped;
        paper.Add(scroll);
        quizPaperContent = scroll.contentContainer;

        for (int i = 0; i < chapter.quiz.Count; i++) quizPaperContent.Add(BuildQuestion(i, chapter.quiz[i]));

        // Alt düğmeler
        var buttons = new VisualElement();
        buttons.AddToClassList("quiz-buttons");
        var back = new Button(CloseQuiz) { text = "Görevlere dön" };
        back.AddToClassList("btn");
        buttons.Add(back);
        var spacer = new VisualElement { pickingMode = PickingMode.Ignore };
        spacer.AddToClassList("flex-spacer");
        buttons.Add(spacer);
        var rubric = new Button(() => RubricPanel.Show(uiRoot)) { text = "Puanlama" };
        rubric.AddToClassList("btn");
        buttons.Add(rubric);
        quizSubmit = new Button(SubmitQuiz) { text = TrUpper("Tamamla") };
        quizSubmit.AddToClassList("btn");
        quizSubmit.AddToClassList("quiz-submit");
        buttons.Add(quizSubmit);
        paper.Add(buttons);

        bool retake = SaveSystem.Get(chapter.QuizId).testCorrect >= 0;
        if (retake)
            quizDefneText.text = "Notlarıma tekrar mı bakıyoruz? İstediğin kadar çözebilirsin. " +
                                 "Puanın ilk çözüşünden geliyor, bu sefer alıştırma.";
        SetQuizMood(DefneMood.Calm);
        UpdateQuizSubmit();
        uiRoot.Add(quizOverlay);
        BuildStages(); // "Test" şu anki aşama
        SetCornerNext(false);
    }

    VisualElement BuildQuestion(int index, QuizQuestion q)
    {
        var view = new QuizRowView { q = q };
        quizRows.Add(view);

        var box = new VisualElement();
        box.AddToClassList("quiz-question");

        var prompt = new Label((index + 1) + ". " + q.prompt);
        prompt.AddToClassList("quiz-prompt");
        box.Add(prompt);

        VisualElement fig = BuildFigure(q);
        if (fig != null) box.Add(fig);

        for (int o = 0; o < q.options.Count; o++)
        {
            int option = o;
            var row = new VisualElement();
            row.AddToClassList("quiz-option");
            var mark = new VisualElement { pickingMode = PickingMode.Ignore };
            mark.AddToClassList("quiz-mark");
            row.Add(mark);
            var letter = new Label((char)('a' + o) + ")") { pickingMode = PickingMode.Ignore };
            letter.AddToClassList("quiz-letter");
            row.Add(letter);
            var text = new Label(q.options[o]) { pickingMode = PickingMode.Ignore };
            text.AddToClassList("quiz-option-text");
            row.Add(text);
            row.RegisterCallback<ClickEvent>(_ => SelectAnswer(index, option));
            view.options.Add(row);
            box.Add(row);
        }

        view.explain = new Label();
        view.explain.AddToClassList("quiz-explain");
        box.Add(view.explain);
        return box;
    }

    /// <summary>Sorunun altındaki küçük şekil: adımlar, blok programı ya da akış şeması.</summary>
    VisualElement BuildFigure(QuizQuestion q)
    {
        if (q.figure == QuizQuestion.Figure.None || q.figureLines == null || q.figureLines.Count == 0) return null;
        var fig = new VisualElement();
        fig.AddToClassList("quiz-figure");

        switch (q.figure)
        {
            case QuizQuestion.Figure.Steps:
                fig.AddToClassList("steps");
                for (int i = 0; i < q.figureLines.Count; i++)
                {
                    if (i > 0) fig.Add(SmallLabel("→", "quiz-step-arrow"));
                    fig.Add(SmallLabel(q.figureLines[i], "quiz-step"));
                }
                break;

            case QuizQuestion.Figure.Program:
                fig.AddToClassList("program");
                foreach (string line in q.figureLines)
                {
                    Block b = ParseFigureBlock(line);
                    if (b == null) continue;
                    var el = new VisualElement();
                    el.AddToClassList("quiz-block");
                    el.AddToClassList(Category(b.type));
                    PuzzleShape.Attach(el, b.type == BlockType.Start);
                    string p = ParamText(b);
                    el.Add(SmallLabel(p == null ? MainText(b) : MainText(b) + " " + p, "quiz-block-text"));
                    fig.Add(el);
                }
                break;

            case QuizQuestion.Figure.Flowchart:
                fig.AddToClassList("flow");
                for (int i = 0; i < q.figureLines.Count; i++)
                {
                    if (i > 0)
                    {
                        var arrow = new VisualElement();
                        arrow.AddToClassList("flow-arrow");
                        fig.Add(arrow);
                    }
                    var step = SmallLabel(q.figureLines[i], "flow-step");
                    if (i == 0) step.AddToClassList("terminal");
                    fig.Add(step);
                }
                break;
        }
        return fig;
    }

    static Label SmallLabel(string text, string cls)
    {
        var l = new Label(text) { pickingMode = PickingMode.Ignore };
        l.AddToClassList(cls);
        return l;
    }

    /// <summary>"Paint:Red", "Mold:Car", "Send:A", "Take", "Start" → Block.</summary>
    static Block ParseFigureBlock(string line)
    {
        string[] parts = line.Split(':');
        if (!Enum.TryParse(parts[0].Trim(), out BlockType type)) return null;
        var b = new Block(type);
        if (parts.Length > 1)
        {
            string arg = parts[1].Trim();
            if (type == BlockType.Mold && Enum.TryParse(arg, out ToyType t)) b.toyType = t;
            else if (type == BlockType.Paint && Enum.TryParse(arg, out ToyColor c)) b.color = c;
            else if (type == BlockType.Send && Enum.TryParse(arg, out BinId bin)) b.bin = bin;
        }
        return b;
    }

    // ---------- İşaretleme ----------

    bool quizSubmitted;
    int lastQuizCorrect;

    void SelectAnswer(int question, int option)
    {
        if (quizSubmitted) return;
        quizAnswers[question] = option;
        List<VisualElement> opts = quizRows[question].options;
        for (int i = 0; i < opts.Count; i++) opts[i].EnableInClassList("chosen", i == option);
        UpdateQuizSubmit();
    }

    void UpdateQuizSubmit()
    {
        bool all = Array.TrueForAll(quizAnswers, a => a >= 0);
        quizSubmit.SetEnabled(all);
        quizSubmit.EnableInClassList("disabled", !all);
    }

    void SetQuizMood(DefneMood mood)
    {
        quizDefnePortrait.EnableInClassList("thinking", mood == DefneMood.Thinking);
        quizDefnePortrait.EnableInClassList("happy", mood == DefneMood.Happy);
        quizDefnePortrait.EnableInClassList("cheer", mood == DefneMood.Cheer);
    }

    // ---------- Kâğıdı verme ----------

    void SubmitQuiz()
    {
        if (quizSubmitted || !Array.TrueForAll(quizAnswers, a => a >= 0)) return;
        quizSubmitted = true;

        int correct = 0;
        for (int i = 0; i < quizRows.Count; i++)
        {
            QuizRowView v = quizRows[i];
            int chosen = quizAnswers[i];
            bool ok = chosen == v.q.correct;
            if (ok) correct++;
            for (int o = 0; o < v.options.Count; o++)
            {
                v.options[o].AddToClassList("locked");
                v.options[o].EnableInClassList("right", o == v.q.correct);
                v.options[o].EnableInClassList("wrong", o == chosen && !ok);
            }
            if (v.q.explanations != null && chosen < v.q.explanations.Count)
            {
                v.explain.text = "Defne: " + v.q.explanations[chosen];
                v.explain.AddToClassList("visible");
                v.explain.EnableInClassList("ok", ok);
            }
        }

        // Puan ilk çözüşten gelir; sonrakiler alıştırma (Usta Görevi'ndeki "Tekrar dene" gibi tekrar açılabilir).
        LevelProgress p = SaveSystem.Get(chapter.QuizId);
        p.attempts++;
        if (p.testCorrect < 0) p.testCorrect = correct;
        lastQuizCorrect = correct;
        p.completed = true;
        SaveSystem.Save();

        int total = quizRows.Count;
        if (correct == total)
        {
            quizDefneText.text = "Hepsi doğru! Bu kâğıtla makineleri hiç unutmam. Teşekkürler!";
            SetQuizMood(DefneMood.Cheer);
        }
        else
        {
            quizDefneText.text = total + " sorudan " + correct + " tanesini doğru işaretledin. " +
                                 "Yanlışların yanına not düştüm, onlara birlikte bakalım.";
            SetQuizMood(correct * 2 >= total ? DefneMood.Happy : DefneMood.Thinking);
        }

        quizSubmit.text = TrUpper("Puanımı gör");
        quizSubmit.clicked -= SubmitQuiz;
        quizSubmit.clicked += ShowChapterScore;
    }

    // ---------- Bölüm puanı (ilk kez burada görünür) ----------

    void ShowChapterScore()
    {
        quizSubmit.clicked -= ShowChapterScore;
        quizPaperContent.Clear();

        LevelData master = stages.Find(l => l.isMaster);
        LevelProgress mp = master != null ? SaveSystem.Get(master.id) : null;
        float masterPts = mp != null && mp.rubricRaw >= 0f ? Rubric.ToMasterPoints(mp.rubricRaw) : 0f;
        int correct = Mathf.Max(0, SaveSystem.Get(chapter.QuizId).testCorrect);
        float testPts = Rubric.TestPoints * correct / (float)Mathf.Max(1, chapter.quiz.Count);
        float total = masterPts + testPts;

        var box = new VisualElement();
        box.AddToClassList("score-box");
        box.Add(SmallLabel(TrUpper(chapter.chapterName + " puanın"), "score-title"));

        if (mp != null && mp.stars > 0)
        {
            var stars = new VisualElement();
            stars.AddToClassList("score-stars");
            for (int i = 0; i < 3; i++)
            {
                var s = new StarElement { Filled = i < mp.stars };
                s.AddToClassList("small");
                stars.Add(s);
            }
            box.Add(stars);
        }

        box.Add(ScoreRow("Usta Görevi", masterPts, Rubric.MasterPoints));
        box.Add(ScoreRow("Test (ilk çözüşte " + correct + " / " + chapter.quiz.Count + " doğru)", testPts, Rubric.TestPoints));
        var sum = ScoreRow("Toplam", total, Rubric.MasterPoints + Rubric.TestPoints);
        sum.AddToClassList("total");
        box.Add(sum);
        if (SaveSystem.Get(chapter.QuizId).attempts > 1)
            box.Add(SmallLabel("Bu çözüşte " + lastQuizCorrect + " / " + chapter.quiz.Count + " doğru. Tekrar çözüşler puanı değiştirmez.",
                               "score-note"));
        box.Add(SmallLabel("Yansıtma sorusuna cevap verirsen +" + Num(Rubric.ReflectionBonus) + " bonus puan da eklenecek.",
                           "score-note"));
        quizPaperContent.Add(box);

        quizDefneText.text = "İşte bu bölümün puanı! Nasıl hesaplandığını \"Puanlama\"ya basıp görebilirsin.";
        SetQuizMood(DefneMood.Happy);

        quizSubmit.text = TrUpper("Tamam");
        quizSubmit.clicked += CloseQuiz;
    }

    VisualElement ScoreRow(string name, float points, int max)
    {
        var row = new VisualElement();
        row.AddToClassList("score-row");
        row.Add(SmallLabel(name, "score-name"));
        row.Add(SmallLabel(Num(points) + " / " + max, "score-points"));
        return row;
    }

    static string Num(float v) => v % 1f == 0f ? v.ToString("0") : v.ToString("0.0").Replace('.', ',');

    void CloseQuiz()
    {
        bool finished = quizSubmitted;
        quizOverlay?.RemoveFromHierarchy();
        quizOverlay = null;
        quizSubmitted = false;
        BuildStages();
        if (finished && !string.IsNullOrEmpty(chapter.completeMessage)) Say(chapter.completeMessage, DefneMood.Cheer);
        if (Progress.completed) ShowNextButton(); // "Test →" yerinde kalır, tekrar açılabilir
        else SetCornerNext(false);
    }
}

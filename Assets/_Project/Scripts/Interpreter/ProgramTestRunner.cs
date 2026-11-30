using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Katman 2 için geçici test: hazır programları yorumlayıcıyla çalıştırır ve sonucu kontrol eder.
/// Katman 3'te blok editörü gelince silinecek.
///
/// Play'e basınca bütün senaryolar sırayla 4x hızda çalışır; özet Console'a ve
/// Logs/program-tests.txt dosyasına yazılır.
/// Klavye: 1-9 senaryoyu tek başına çalıştır · S adım adım aç/kapa · N sonraki adım
/// · F hız (1x/2x/4x) · Esc durdur · T hepsini yeniden çalıştır
/// </summary>
public class ProgramTestRunner : MonoBehaviour
{
    [SerializeField] Factory factory;
    [SerializeField] Interpreter interpreter;
    [SerializeField] bool runAllOnStart = true;

    class Scenario
    {
        public string name;
        public ToySpec[] belt;
        public BlockProgram program;
        public RunOptions options = new();
        public TaskGoal goal;
        public bool expectError; // hatalı program: yorumlayıcı hata vermeli
        public bool expectWrongResult; // hatasız çalışır ama hedef tutmaz: kontrol bunu yakalamalı
    }

    List<Scenario> scenarios;
    RunResult lastResult;
    bool busy;

    void Start()
    {
        scenarios = BuildScenarios();
        interpreter.OnBlockStarted += b => { if (interpreter.StepMode) Debug.Log("▶ " + b.Label); };
        interpreter.OnFinished += r => lastResult = r;
        if (runAllOnStart) StartCoroutine(RunAll());
    }

    void Update()
    {
        Keyboard k = Keyboard.current;
        if (k == null) return;

        if (k.escapeKey.wasPressedThisFrame) interpreter.Stop();
        if (k.nKey.wasPressedThisFrame) interpreter.Step();
        if (k.sKey.wasPressedThisFrame)
        {
            interpreter.StepMode = !interpreter.StepMode;
            Debug.Log("Adım adım: " + (interpreter.StepMode ? "açık (N ile ilerle)" : "kapalı"));
        }
        if (k.fKey.wasPressedThisFrame)
        {
            interpreter.Speed = interpreter.Speed >= 4f ? 1f : interpreter.Speed * 2f;
            Debug.Log("Hız: " + interpreter.Speed + "x");
        }
        if (busy) return;
        if (k.tKey.wasPressedThisFrame) StartCoroutine(RunAll());

        for (int i = 0; i < Mathf.Min(9, scenarios.Count); i++)
        {
            var key = k[Key.Digit1 + i];
            if (key.wasPressedThisFrame) { StartCoroutine(RunOne(scenarios[i], null)); break; }
        }
    }

    IEnumerator RunAll()
    {
        float oldSpeed = interpreter.Speed;
        interpreter.Speed = 4f;
        var summary = new StringBuilder();
        int passed = 0;
        foreach (Scenario s in scenarios)
        {
            yield return RunOne(s, summary);
            if (summary.ToString().EndsWith("BAŞARILI\n")) passed++;
            yield return new WaitForSeconds(0.2f);
        }
        summary.Insert(0, $"[ProgramTest] {passed}/{scenarios.Count} senaryo başarılı\n");
        interpreter.Speed = oldSpeed;

        string text = summary.ToString();
        Debug.Log(text);
#if UNITY_EDITOR
        System.IO.File.WriteAllText(System.IO.Path.Combine(Application.dataPath, "../Logs/program-tests.txt"), text);
#endif
    }

    IEnumerator RunOne(Scenario s, StringBuilder summary)
    {
        busy = true;
        factory.Load(s.belt);
        lastResult = null;
        interpreter.Run(s.program, s.options);
        while (lastResult == null) yield return null;

        bool ok;
        string detail;
        if (s.expectError)
        {
            ok = lastResult.error != null;
            detail = ok ? "beklenen hata: " + lastResult.error : "hata bekleniyordu ama program bitti";
        }
        else if (lastResult.error != null)
        {
            ok = false;
            detail = "hata: " + lastResult.error;
        }
        else
        {
            CheckReport report = ResultChecker.Check(factory, s.goal);
            ok = report.success != s.expectWrongResult;
            detail = report.success ? $"{lastResult.stepsRun} adım" : string.Join(" ", report.problems);
        }

        string line = $"- {s.name}: {detail} → {(ok ? "BAŞARILI" : "BAŞARISIZ")}";
        if (ok) Debug.Log(line); else Debug.LogWarning(line);
        summary?.Append(line).Append('\n');
        busy = false;
    }

    // ---- Senaryolar ----

    static ToySpec[] Raw(int n)
    {
        var a = new ToySpec[n];
        for (int i = 0; i < n; i++) a[i] = ToySpec.Raw;
        return a;
    }

    static ToySpec T(ToyType t, ToyColor c, ToyCondition k = ToyCondition.Good) => new(t, c, k);

    static List<Scenario> BuildScenarios()
    {
        var list = new List<Scenario>();

        // 1-1 Aşama 1: kalıba dök ve gönder.
        list.Add(new Scenario
        {
            name = "1-1 A1 sıralı program",
            belt = Raw(3),
            program = new BlockProgram(
                Block.Start(),
                Block.Take(), Block.Mold(ToyType.Car), Block.Send(BinId.A),
                Block.Take(), Block.Mold(ToyType.Duck), Block.Send(BinId.B),
                Block.Take(), Block.Mold(ToyType.Ball), Block.Send(BinId.C)),
            goal = new TaskGoal(
                new BinGoal(BinId.A, ToyType.Car, ToyColor.White),
                new BinGoal(BinId.B, ToyType.Duck, ToyColor.White),
                new BinGoal(BinId.C, ToyType.Ball, ToyColor.White)),
        });

        // 1-1 Aşama 2: dök, boya, gönder; biri boyasız.
        list.Add(new Scenario
        {
            name = "1-1 A2 boya dahil",
            belt = Raw(4),
            program = new BlockProgram(
                Block.Start(),
                Block.Take(), Block.Mold(ToyType.Car), Block.Paint(ToyColor.Red), Block.Send(BinId.A),
                Block.Take(), Block.Mold(ToyType.Duck), Block.Paint(ToyColor.Green), Block.Send(BinId.B),
                Block.Take(), Block.Mold(ToyType.Ball), Block.Paint(ToyColor.Blue), Block.Send(BinId.C),
                Block.Take(), Block.Mold(ToyType.Car), Block.Send(BinId.C)),
            goal = new TaskGoal(
                new BinGoal(BinId.A, ToyType.Car, ToyColor.Red),
                new BinGoal(BinId.B, ToyType.Duck, ToyColor.Green),
                new BinGoal(BinId.C, ToyType.Ball, ToyColor.Blue),
                new BinGoal(BinId.C, ToyType.Car, ToyColor.White)),
        });

        list.Add(new Scenario
        {
            name = "Başla yok",
            belt = Raw(1),
            program = new BlockProgram(Block.Take(), Block.Mold(ToyType.Car), Block.Send(BinId.A)),
            expectError = true,
        });

        list.Add(new Scenario
        {
            name = "Almadan kalıba dökme",
            belt = Raw(1),
            program = new BlockProgram(Block.Start(), Block.Mold(ToyType.Car)),
            expectError = true,
        });

        // Bölüm 2: değilse eğer zinciri, her oyuncak için otomatik tekrar.
        var colorChain = new BlockProgram(
            Block.Start(),
            Block.Take(),
            Block.If(Condition.Of(ConditionTest.Color(ToyColor.Red)),
                new[] { Block.Send(BinId.A) },
                new[]
                {
                    Block.If(Condition.Of(ConditionTest.Color(ToyColor.Green)),
                        new[] { Block.Send(BinId.B) },
                        new[] { Block.Send(BinId.C) })
                }));
        var mixedBelt = new[]
        {
            T(ToyType.Car, ToyColor.Red), T(ToyType.Duck, ToyColor.Green),
            T(ToyType.Ball, ToyColor.Blue), T(ToyType.Ball, ToyColor.Red),
        };
        list.Add(new Scenario
        {
            name = "2-1 A1 renk zinciri",
            belt = mixedBelt,
            program = colorChain,
            options = new RunOptions { repeatForEachToy = true },
            goal = new TaskGoal(
                new BinGoal(BinId.A, ToyType.Car, ToyColor.Red),
                new BinGoal(BinId.A, ToyType.Ball, ToyColor.Red),
                new BinGoal(BinId.B, ToyType.Duck, ToyColor.Green),
                new BinGoal(BinId.C, ToyType.Ball, ToyColor.Blue)),
        });

        list.Add(new Scenario
        {
            name = "2-1 A2 kırmızı VE araba",
            belt = mixedBelt,
            program = new BlockProgram(
                Block.Start(), Block.Take(),
                Block.If(Condition.And(ConditionTest.Color(ToyColor.Red), ConditionTest.Type(ToyType.Car)),
                    new[] { Block.Send(BinId.A) }, new[] { Block.Send(BinId.B) })),
            options = new RunOptions { repeatForEachToy = true },
            goal = new TaskGoal(
                new BinGoal(BinId.A, ToyType.Car, ToyColor.Red),
                new BinGoal(BinId.B, ToyType.Duck, ToyColor.Green),
                new BinGoal(BinId.B, ToyType.Ball, ToyColor.Blue),
                new BinGoal(BinId.B, ToyType.Ball, ToyColor.Red)),
        });

        // Bölüm 3: döngüler.
        list.Add(new Scenario
        {
            name = "3-1 A1 10 kez tekrarla",
            belt = Raw(10),
            program = new BlockProgram(
                Block.Start(),
                Block.Repeat(10, Block.Take(), Block.Mold(ToyType.Ball), Block.Paint(ToyColor.Blue), Block.Send(BinId.A))),
            goal = new TaskGoal(new BinGoal(BinId.A, ToyType.Ball, ToyColor.Blue, 10)),
        });

        list.Add(new Scenario
        {
            name = "3-1 A2 bant boşalana kadar",
            belt = Raw(5),
            program = new BlockProgram(
                Block.Start(),
                Block.RepeatUntilEmpty(Block.Take(), Block.Mold(ToyType.Duck), Block.Send(BinId.B))),
            goal = new TaskGoal(new BinGoal(BinId.B, ToyType.Duck, ToyColor.White, 5)),
        });

        list.Add(new Scenario
        {
            name = "Bitmeyen döngü (Al yok)",
            belt = Raw(2),
            program = new BlockProgram(Block.Start(), Block.RepeatUntilEmpty(Block.Increment())),
            expectError = true,
        });

        // Bölüm 4: sayaç. Her 3. oyuncak C'ye, diğerleri A'ya.
        list.Add(new Scenario
        {
            name = "4 sayaç = 3",
            belt = Raw(6),
            program = new BlockProgram(
                Block.Start(),
                Block.RepeatUntilEmpty(
                    Block.Take(), Block.Mold(ToyType.Car), Block.Increment(),
                    Block.If(Condition.Of(ConditionTest.Counter(CompareOp.Equal, 3)),
                        new[] { Block.Send(BinId.C), Block.ResetCounter() },
                        new[] { Block.Send(BinId.A) }))),
            goal = new TaskGoal(
                new BinGoal(BinId.A, ToyType.Car, ToyColor.White, 4),
                new BinGoal(BinId.C, ToyType.Car, ToyColor.White, 2)),
        });

        // JSON'a kaydedip geri okunan program aynı sonucu vermeli.
        list.Add(new Scenario
        {
            name = "JSON gidiş-dönüş (renk zinciri)",
            belt = mixedBelt,
            program = BlockProgram.FromJson(colorChain.ToJson()),
            options = new RunOptions { repeatForEachToy = true },
            goal = list[4].goal,
        });

        // Yanlış sonuç: kontrol bunu yakalamalı (hatasız çalışır ama hedef tutmaz).
        list.Add(new Scenario
        {
            name = "Yanlış kutu (kontrol yakalamalı)",
            belt = Raw(1),
            program = new BlockProgram(Block.Start(), Block.Take(), Block.Mold(ToyType.Car), Block.Send(BinId.B)),
            goal = new TaskGoal(new BinGoal(BinId.A, ToyType.Car, ToyColor.White)),
            expectWrongResult = true,
        });

        return list;
    }
}

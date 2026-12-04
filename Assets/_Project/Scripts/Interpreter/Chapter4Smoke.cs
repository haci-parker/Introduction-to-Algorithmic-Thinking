#if UNITY_EDITOR
using System.Collections;
using System.Text;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Bölüm 4 duman testi. Menü: Bant Ustası/Araçlar/Bölüm 4 otomatik test (ya da Logs/ch4-run.flag dosyası varken Play).
/// Unity arka plandayken menü Play'i başlatamıyor; o durumda bayrak dosyası + Play kullanılır.
/// Play'de görev ekranını kaldırır, doğru ve hatalı programları gerçek fabrikada çalıştırır,
/// sonucu Logs/ch4-test.txt'ye yazar. En sonda kamyon gider.
/// </summary>
public class Chapter4Smoke : MonoBehaviour
{
    const string Key = "bant-ustasi/ch4-smoke";

    [MenuItem("Bant Ustası/Araçlar/Bölüm 4 otomatik test", false, 120)]
    static void Begin()
    {
        SessionState.SetBool(Key, true);
        EditorApplication.isPlaying = true;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        bool flag = System.IO.File.Exists("Logs/ch4-run.flag");
        if (!SessionState.GetBool(Key, false) && !flag) return;
        SessionState.EraseBool(Key);
        if (flag) System.IO.File.Delete("Logs/ch4-run.flag");
        new GameObject("Chapter4Smoke").AddComponent<Chapter4Smoke>();
    }

    static LevelData L(string id) => AssetDatabase.LoadAssetAtPath<LevelData>("Assets/_Project/Data/Levels/" + id + ".asset");

    IEnumerator Start()
    {
        var ui = FindFirstObjectByType<TaskScreenUI>();
        if (ui != null) Destroy(ui.gameObject);
        yield return null;
        var factory = FindFirstObjectByType<Factory>();
        var interp = FindFirstObjectByType<Interpreter>();
        interp.Speed = 4f;
        var log = new StringBuilder();
        RunResult last = null;
        interp.OnFinished += r => last = r;

        Condition c3 = Condition.Of(ConditionTest.Counter(CompareOp.Equal, 3));
        Condition broken = Condition.Of(ConditionTest.State(ToyCondition.Broken));
        var cases = new (string id, string name, BlockProgram p, bool expect)[]
        {
            ("4-1-A1", "A1 doğru", new BlockProgram(Block.Start(), Block.SetCounter(0), Block.RepeatUntilEmpty(Block.Take(), Block.Send(BinId.A), Block.Increment())), true),
            ("4-1-A1", "A1 sayaç = 2 ile başlıyor", new BlockProgram(Block.Start(), Block.SetCounter(2), Block.RepeatUntilEmpty(Block.Take(), Block.Send(BinId.A), Block.Increment())), false),
            ("4-1-A1", "A1 artırsız", new BlockProgram(Block.Start(), Block.RepeatUntilEmpty(Block.Take(), Block.Send(BinId.A))), false),
            ("4-1-A2", "A2 doğru", new BlockProgram(Block.Start(), Block.RepeatUntilEmpty(Block.Take(), Block.Send(BinId.A), Block.Increment(),
                Block.If(c3, new[] { Block.CloseBox(), Block.SetCounter(0) }))), true),
            ("4-1-A2", "A2 sıfırlamasız", new BlockProgram(Block.Start(), Block.RepeatUntilEmpty(Block.Take(), Block.Send(BinId.A), Block.Increment(),
                Block.If(c3, new[] { Block.CloseBox() }))), false),
            ("4-U", "Usta dedenin programı", L("4-U").CreateStarterProgram(), false),
            ("4-U", "Usta düzeltilmiş", new BlockProgram(Block.Start(), Block.RepeatUntilEmpty(Block.Take(),
                Block.If(broken, new[] { Block.Send(BinId.C) }, new[] { Block.Send(BinId.A), Block.Increment() }),
                Block.If(c3, new[] { Block.CloseBox(), Block.SetCounter(0) })), Block.SetCounter(0)), true),
        };

        int pass = 0;
        foreach (var k in cases)
        {
            LevelData level = L(k.id);
            factory.SetScannerVisible(level.UsesScanner);
            factory.SetHopperVisible(level.UsesLoops);
            factory.SetPackingVisible(level.UsesCounter);
            factory.Load(level.BeltForRun());
            last = null;
            interp.Run(k.p, level.Options);
            while (last == null) yield return null;
            string outcome;
            bool ok;
            if (last.error != null) { ok = false; outcome = "HATA: " + last.error; }
            else
            {
                CheckReport rep = ResultChecker.Check(factory, level.GoalFor(0), interp.Counter);
                ok = rep.success;
                outcome = ok ? "başarılı" : rep.problems[0];
            }
            bool good = ok == k.expect;
            if (good) pass++;
            log.AppendLine($"{(good ? "GEÇTİ" : "KALDI")} | {k.name} | sayaç {interp.Counter} | kutular [{string.Join(",", factory.ClosedBoxes)}] açık {factory.OpenBoxCount} | {outcome}");
            if (k.name == "Usta düzeltilmiş") { interp.Speed = 0.4f; System.IO.File.WriteAllText("Logs/ch4-truck.now", "1"); yield return new WaitForSeconds(3f); yield return factory.DriveTruck(); interp.Speed = 4f; }
            yield return new WaitForSeconds(0.5f);
        }
        log.Insert(0, $"Bölüm 4 duman testi: {pass}/{cases.Length}\n");
        System.IO.File.WriteAllText("Logs/ch4-test.txt", log.ToString());
        Debug.Log(log.ToString());
        EditorApplication.isPlaying = false;
    }
}
#endif

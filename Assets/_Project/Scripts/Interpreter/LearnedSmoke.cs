#if UNITY_EDITOR
using System.Collections;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Defne'nin notu ve bölüm özeti için otomatik deneme. Menü: Bant Ustası/Araçlar/Defne'nin notu otomatik test.
/// Play'de Task sahnesini açar, Bölüm 1 Aşama 1'i doğru programla gerçek görev ekranında çalıştırır,
/// açılan notun ve bölüm özetinin ekran görüntüsünü Logs/learned-*.png'ye kaydeder, sonucu Logs/learned-test.txt'ye yazar.
/// </summary>
public class LearnedSmoke : MonoBehaviour
{
    const string Key = "bant-ustasi/learned-smoke";
    const BindingFlags F = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;

    [MenuItem("Bant Ustası/Araçlar/Defne'nin notu otomatik test", false, 121)]
    public static void Begin()
    {
        SessionState.SetBool(Key, true);
        EditorApplication.isPlaying = true;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        if (!SessionState.GetBool(Key, false)) return;
        var go = new GameObject("LearnedSmoke");
        DontDestroyOnLoad(go);
        go.AddComponent<LearnedSmoke>();
    }

    static object Get(object o, string name) => o.GetType().GetField(name, F).GetValue(o);
    static void Set(object o, string name, object v) => o.GetType().GetField(name, F).SetValue(o, v);
    static object Call(object o, string name, params object[] args) => o.GetType().GetMethod(name, F).Invoke(o, args);

    IEnumerator Start()
    {
        SessionState.EraseBool(Key);
        string log = "";
        if (SceneManager.GetActiveScene().name != "Task")
        {
            SceneManager.LoadScene("Task");
            yield return null;
        }
        TaskScreenUI ui = null;
        while ((ui = FindFirstObjectByType<TaskScreenUI>()) == null) yield return null;
        yield return new WaitForSeconds(0.5f);

        // Girişi geç.
        for (float t = 0; t < 4f && (bool)Get(ui, "introActive"); t += 0.1f)
        {
            Set(ui, "introContinue", true);
            yield return new WaitForSeconds(0.1f);
        }

        Call(ui, "LoadChapter", 0);
        yield return null;
        Call(ui, "LoadStage", 0);
        yield return null;
        var level = (LevelData)ui.GetType().GetProperty("Level", F).GetValue(ui);
        log += "Görev: " + level.id + " | not: " + level.learnedWhat + "\n";

        Set(ui, "program", new BlockProgram(Block.Start(),
            Block.Take(), Block.Mold(ToyType.Car), Block.Send(BinId.A),
            Block.Take(), Block.Mold(ToyType.Duck), Block.Send(BinId.B),
            Block.Take(), Block.Mold(ToyType.Ball), Block.Send(BinId.C)));
        Call(ui, "RebuildProgram");
        FindFirstObjectByType<Interpreter>().Speed = 4f;
        Call(ui, "StartRun", false);

        float wait = 0;
        while (Get(ui, "learnedOverlay") == null && wait < 40f) { wait += Time.unscaledDeltaTime; yield return null; }
        bool note = Get(ui, "learnedOverlay") != null;
        log += (note ? "GEÇTİ" : "KALDI") + " | aşama notu açıldı (" + wait.ToString("0.0") + " sn)\n";
        yield return new WaitForSeconds(1f);
        ScreenCapture.CaptureScreenshot("Logs/learned-note.png");
        yield return new WaitForSeconds(8f); // izleyen görsün
        yield return new WaitForSeconds(0.5f);

        Call(ui, "ShowChapterSummary", new object[] { null });
        yield return new WaitForSeconds(3f);
        bool summary = Get(ui, "learnedOverlay") != null;
        log += (summary ? "GEÇTİ" : "KALDI") + " | bölüm özeti açıldı\n";
        ScreenCapture.CaptureScreenshot("Logs/learned-summary.png");
        yield return new WaitForSeconds(10f); // izleyen görsün

        System.IO.File.WriteAllText("Logs/learned-test.txt", log);
        Debug.Log(log);
        EditorApplication.isPlaying = false;
    }
}
#endif

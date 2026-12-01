#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Geliştirme paneli: sık kullanılan işler büyük butonlarla, kayıtlı ilerleme bir bakışta.
/// Menü: Bant Ustası > Paneli aç. Inspector gibi bir kenara yerleştirilebilir.
/// (Menüler yerinde kalır: Claude Unity arka plandayken işleri menüden çalıştırır.)
/// </summary>
public class BantUstasiPanel : EditorWindow
{
    const string TaskScenePath = "Assets/_Project/Scenes/Task.unity";
    Vector2 scroll;

    [MenuItem("Bant Ustası/Paneli aç", false, 0)]
    public static void Open()
    {
        var w = GetWindow<BantUstasiPanel>("Bant Ustası");
        w.minSize = new Vector2(240, 260);
    }

    void OnFocus() => SaveSystem.Load(); // Play'de değişen kaydı tazele

    void OnEnable()
    {
        EditorApplication.playModeStateChanged += OnPlayModeChanged;
    }

    void OnDisable()
    {
        EditorApplication.playModeStateChanged -= OnPlayModeChanged;
    }

    void OnPlayModeChanged(PlayModeStateChange _)
    {
        SaveSystem.Load();
        Repaint();
    }

    void OnGUI()
    {
        scroll = EditorGUILayout.BeginScrollView(scroll);
        var big = new GUIStyle(GUI.skin.button) { fontSize = 14, fontStyle = FontStyle.Bold, fixedHeight = 36 };

        GUILayout.Space(6);
        using (new EditorGUI.DisabledScope(EditorApplication.isPlayingOrWillChangePlaymode))
        {
            if (GUILayout.Button("Sahneyi kur", big))
                EditorApplication.delayCall += TaskSceneBuilder.Build;
            EditorGUILayout.LabelField("Task sahnesini, arayüzü ve görünümü baştan kurar.", EditorStyles.miniLabel);

            GUILayout.Space(8);
            GUI.backgroundColor = new Color(1f, 0.85f, 0.35f);
            if (GUILayout.Button("Baştan oyna", big))
                EditorApplication.delayCall += PlayFromScratch;
            GUI.backgroundColor = Color.white;
            EditorGUILayout.LabelField("İlerleme kaydını siler ve Play'e basar.", EditorStyles.miniLabel);

            GUILayout.Space(8);
            if (GUILayout.Button("Kaldığı yerden oyna", big))
                EditorApplication.delayCall += () => Play(resetProgress: false);
        }

        GUILayout.Space(14);
        EditorGUILayout.LabelField("Kayıtlı ilerleme", EditorStyles.boldLabel);
        DrawProgress();

        GUILayout.Space(14);
        EditorGUILayout.LabelField("Araçlar", EditorStyles.boldLabel);
        using (new EditorGUI.DisabledScope(EditorApplication.isPlayingOrWillChangePlaymode))
        {
            if (GUILayout.Button("İlerleme kaydını sil")) LevelDataBuilder.ResetProgress();
            if (GUILayout.Button("Bölüm 1 verisini sıfırla (üzerine yaz)")) LevelDataBuilder.ResetChapter1();
        }

        EditorGUILayout.EndScrollView();
    }

    void DrawProgress()
    {
        var chapter = AssetDatabase.LoadAssetAtPath<ChapterData>(LevelDataBuilder.Chapter1Path);
        if (chapter == null)
        {
            EditorGUILayout.HelpBox("Bölüm verisi yok. Önce 'Sahneyi kur'.", MessageType.Info);
            return;
        }
        EditorGUILayout.LabelField(chapter.chapterName + " · " + chapter.roomName, EditorStyles.miniBoldLabel);
        foreach (LevelData l in chapter.levels)
        {
            if (l == null) continue;
            LevelProgress p = SaveSystem.Get(l.id);
            string state = p.completed ? "bitti" : (p.attempts > 0 ? "devam ediyor" : "-");
            if (l.isMaster && p.completed) state += "  " + new string('★', p.stars) + new string('☆', 3 - p.stars);
            string extra = p.attempts > 0 ? $"  ({p.attempts} deneme, ipucu {p.maxHintLevel})" : "";
            EditorGUILayout.LabelField(l.stageName, state + extra);
        }
    }

    static void PlayFromScratch() => Play(resetProgress: true);

    static void Play(bool resetProgress)
    {
        if (EditorApplication.isPlaying) return;
        if (resetProgress) SaveSystem.ResetAll();

        if (EditorSceneManager.GetActiveScene().path != TaskScenePath)
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(TaskScenePath) == null)
            {
                EditorUtility.DisplayDialog("Bant Ustası", "Task sahnesi yok. Önce 'Sahneyi kur'.", "Tamam");
                return;
            }
            EditorSceneManager.OpenScene(TaskScenePath);
        }
        EditorApplication.isPlaying = true;
    }
}
#endif

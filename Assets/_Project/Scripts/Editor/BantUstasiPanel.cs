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
    int pickedLevel;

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

            // Bölüm 1'i oynamadan istenen göreve atla (kilitler yok sayılır, kayda dokunulmaz).
            GUILayout.Space(8);
            var (ids, names) = AllLevels();
            if (ids.Count > 0)
            {
                pickedLevel = Mathf.Clamp(pickedLevel, 0, ids.Count - 1);
                pickedLevel = EditorGUILayout.Popup("Görev", pickedLevel, names.ToArray());
                string id = ids[pickedLevel];
                if (GUILayout.Button("Bu görevden oyna", big))
                    EditorApplication.delayCall += () =>
                    {
                        SessionState.SetString(TaskScreenUI.DebugStartKey, id);
                        Play(resetProgress: false);
                    };
                EditorLabelMini("Seçilen görev doğrudan açılır. Yalnızca Editor'de; oyunun kendisine girmez.");
            }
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
            if (GUILayout.Button("Bölüm 2 verisini sıfırla (üzerine yaz)")) LevelDataBuilder.ResetChapter2();
            if (GUILayout.Button("Bölüm 3 verisini sıfırla (üzerine yaz)")) LevelDataBuilder.ResetChapter3();
            if (GUILayout.Button("Bölüm 4 verisini sıfırla (üzerine yaz)")) LevelDataBuilder.ResetChapter4();
        }

        EditorGUILayout.EndScrollView();
    }

    static void EditorLabelMini(string text) => EditorGUILayout.LabelField(text, EditorStyles.wordWrappedMiniLabel);

    // Bütün bölümlerin görevleri: "Bölüm 2 · Aşama 1 (2-1-A1)".
    static (System.Collections.Generic.List<string> ids, System.Collections.Generic.List<string> names) AllLevels()
    {
        var ids = new System.Collections.Generic.List<string>();
        var names = new System.Collections.Generic.List<string>();
        foreach (ChapterData c in Chapters())
            foreach (LevelData l in c.levels)
            {
                if (l == null) continue;
                ids.Add(l.id);
                names.Add($"{c.chapterName} · {l.stageName}  ({l.id})");
            }
        return (ids, names);
    }

    static System.Collections.Generic.List<ChapterData> Chapters()
    {
        var list = new System.Collections.Generic.List<ChapterData>();
        foreach (string guid in AssetDatabase.FindAssets("t:ChapterData"))
        {
            var c = AssetDatabase.LoadAssetAtPath<ChapterData>(AssetDatabase.GUIDToAssetPath(guid));
            if (c != null) list.Add(c);
        }
        list.Sort((a, b) => string.CompareOrdinal(a.id, b.id));
        return list;
    }

    void DrawProgress()
    {
        var all = Chapters();
        if (all.Count == 0)
        {
            EditorGUILayout.HelpBox("Bölüm verisi yok. Önce 'Sahneyi kur'.", MessageType.Info);
            return;
        }
        foreach (ChapterData chapter in all) DrawChapterProgress(chapter);
    }

    static void DrawChapterProgress(ChapterData chapter)
    {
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
        LevelDataBuilder.WireChaptersInOpenScene(); // yeni bölüm eklendiyse sahneye bağla
        EditorApplication.isPlaying = true;
    }
}
#endif

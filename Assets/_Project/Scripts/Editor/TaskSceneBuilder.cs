#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Katman 1: Task sahnesini gri kutularla kurar.
/// Unity menüsünden: Bant Ustası > Task sahnesini kur
/// Gri kutu sahneyi kurar, ardından CozyLookBuilder ile ışık, post, oda ve paleti ekler.
///
/// Yaptıkları:
/// - Assets/_Project/Art/Materials altında materyalleri oluşturur (varsa yeniden kullanır)
/// - Assets/_Project/Prefabs/Toys/Toy.prefab oyuncak prefab'ını oluşturur
/// - Assets/_Project/Scenes/Task.unity sahnesini kurar ve kaydeder
/// - Sahneyi Build Settings'te ilk sıraya ekler
///
/// Tekrar çalıştırılabilir: sahneyi ve prefab'ı baştan oluşturur.
/// </summary>
public static class TaskSceneBuilder
{
    const string MaterialDir = "Assets/_Project/Art/Materials";
    const string ToyPrefabPath = "Assets/_Project/Prefabs/Toys/Toy.prefab";
    const string ScenePath = "Assets/_Project/Scenes/Task.unity";

    [MenuItem("Bant Ustası/Task sahnesini kur", false, 1)]
    public static void Build()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        // Unity odakta değilken de Play modu ilerlesin (otomatik testler ve arka planda deneme için).
        PlayerSettings.runInBackground = true;

        Dictionary<string, Material> m = CreateMaterials();
        CreateToyPrefab(m);

        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        // Prefab'ı sahne açıldıktan sonra diskten yükle; önceki referans sahne değişince kaybolabiliyor.
        AssetDatabase.SaveAssets();
        AssetDatabase.ImportAsset(ToyPrefabPath);
        Toy toyPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(ToyPrefabPath).GetComponent<Toy>();

        // ---- Kamera: sabit izometrik ----
        Camera cam = Camera.main;
        cam.orthographic = true;
        cam.orthographicSize = 6f;
        cam.transform.SetPositionAndRotation(new Vector3(-10f, 10f, -10f), Quaternion.Euler(30f, 45f, 0f));
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.93f, 0.90f, 0.84f);

        // ---- Zemin ----
        Primitive(PrimitiveType.Plane, "Floor", null, Vector3.zero, new Vector3(3f, 1f, 3f), m["Floor"]);

        // ---- Fabrika ----
        var factoryRoot = new GameObject("Factory");

        Primitive(PrimitiveType.Cube, "Belt", factoryRoot.transform, new Vector3(-4f, 0.25f, 0f), new Vector3(6f, 0.3f, 1.2f), m["Belt"]);
        Primitive(PrimitiveType.Cylinder, "Table", factoryRoot.transform, new Vector3(0f, 0.25f, 0f), new Vector3(1.6f, 0.25f, 1.6f), m["Machine"]);
        Primitive(PrimitiveType.Cube, "MoldMachine", factoryRoot.transform, new Vector3(0f, 1.6f, 1.2f), new Vector3(1.2f, 1f, 0.6f), m["Machine"]);
        Primitive(PrimitiveType.Cylinder, "PaintMachine", factoryRoot.transform, new Vector3(0f, 1.8f, -1.2f), new Vector3(0.5f, 0.2f, 0.5f), m["Machine"]);

        Primitive(PrimitiveType.Cube, "BinA", factoryRoot.transform, new Vector3(0f, 0.4f, 3f), new Vector3(1.4f, 0.8f, 1.4f), m["Bin"]);
        Primitive(PrimitiveType.Cube, "BinB", factoryRoot.transform, new Vector3(0f, 0.4f, -3f), new Vector3(1.4f, 0.8f, 1.4f), m["Bin"]);
        Primitive(PrimitiveType.Cube, "BinC", factoryRoot.transform, new Vector3(3.5f, 0.4f, 0f), new Vector3(1.4f, 0.8f, 1.4f), m["Bin"]);

        // ---- Noktalar ----
        Transform beltStart = Point("BeltStart", factoryRoot.transform, new Vector3(-1.6f, 0.6f, 0f), Quaternion.Euler(0f, 90f, 0f));
        Transform tablePoint = Point("TablePoint", factoryRoot.transform, new Vector3(0f, 0.7f, 0f), Quaternion.identity);
        Transform binAPoint = Point("BinAPoint", factoryRoot.transform, new Vector3(0f, 1f, 3f), Quaternion.identity);
        Transform binBPoint = Point("BinBPoint", factoryRoot.transform, new Vector3(0f, 1f, -3f), Quaternion.identity);
        Transform binCPoint = Point("BinCPoint", factoryRoot.transform, new Vector3(3.5f, 1f, 0f), Quaternion.identity);

        // ---- Bileşenler ----
        Factory factory = factoryRoot.AddComponent<Factory>();
        var so = new SerializedObject(factory);
        so.FindProperty("beltStart").objectReferenceValue = beltStart;
        so.FindProperty("tablePoint").objectReferenceValue = tablePoint;
        so.FindProperty("binAPoint").objectReferenceValue = binAPoint;
        so.FindProperty("binBPoint").objectReferenceValue = binBPoint;
        so.FindProperty("binCPoint").objectReferenceValue = binCPoint;
        so.FindProperty("toyPrefab").objectReferenceValue = toyPrefab;
        so.ApplyModifiedPropertiesWithoutUndo();

        Interpreter interpreter = factoryRoot.AddComponent<Interpreter>();
        var intSo = new SerializedObject(interpreter);
        intSo.FindProperty("factory").objectReferenceValue = factory;
        intSo.ApplyModifiedPropertiesWithoutUndo();

        // ---- Görev ekranı (UI Toolkit) ----
        BuildTaskUI(factory, interpreter);

        EditorSceneManager.SaveScene(scene, ScenePath);
        AddSceneToBuildSettingsFirst(ScenePath);

        Selection.activeGameObject = factoryRoot;
        Debug.Log("Task sahnesi kuruldu: " + ScenePath);

        // Görsel katman: ışık, post-processing, oda, palet.
        CozyLookBuilder.Build();
    }

    // ---- Görev ekranı ----

    const string UiDir = "Assets/_Project/Art/UI";

    static void BuildTaskUI(Factory factory, Interpreter interpreter)
    {
        FontAssetBuilder.EnsureFontAssets();

        string panelPath = UiDir + "/TaskPanelSettings.asset";
        var panel = AssetDatabase.LoadAssetAtPath<UnityEngine.UIElements.PanelSettings>(panelPath);
        if (panel == null)
        {
            panel = ScriptableObject.CreateInstance<UnityEngine.UIElements.PanelSettings>();
            AssetDatabase.CreateAsset(panel, panelPath);
        }
        panel.themeStyleSheet = AssetDatabase.LoadAssetAtPath<UnityEngine.UIElements.ThemeStyleSheet>(UiDir + "/DefaultRuntimeTheme.tss");
        panel.scaleMode = UnityEngine.UIElements.PanelScaleMode.ScaleWithScreenSize;
        panel.referenceResolution = new Vector2Int(1920, 1080);
        panel.screenMatchMode = UnityEngine.UIElements.PanelScreenMatchMode.MatchWidthOrHeight;
        panel.match = 0.5f;
        EditorUtility.SetDirty(panel);

        var uiGo = new GameObject("TaskUI");
        var doc = uiGo.AddComponent<UnityEngine.UIElements.UIDocument>();
        doc.panelSettings = panel;
        doc.visualTreeAsset = AssetDatabase.LoadAssetAtPath<UnityEngine.UIElements.VisualTreeAsset>(UiDir + "/TaskScreen.uxml");

        TaskScreenUI ui = uiGo.AddComponent<TaskScreenUI>();
        var uiSo = new SerializedObject(ui);
        uiSo.FindProperty("factory").objectReferenceValue = factory;
        uiSo.FindProperty("interpreter").objectReferenceValue = interpreter;
        // Bölüm 1 verisi (yoksa üretilir; varsa dokunulmaz).
        uiSo.FindProperty("chapter").objectReferenceValue = LevelDataBuilder.BuildChapter1();
        uiSo.ApplyModifiedPropertiesWithoutUndo();

        // Yeni Input System ile UI girişi.
        new GameObject("EventSystem",
            typeof(UnityEngine.EventSystems.EventSystem),
            typeof(UnityEngine.InputSystem.UI.InputSystemUIInputModule));
    }

    // ---- Materyaller ----

    static Dictionary<string, Material> CreateMaterials()
    {
        EnsureFolder(MaterialDir);
        return new Dictionary<string, Material>
        {
            { "Toy_White", Mat("Toy_White", new Color(0.93f, 0.93f, 0.92f)) },
            { "Toy_Red", Mat("Toy_Red", new Color(0.78f, 0.20f, 0.18f)) },
            { "Toy_Green", Mat("Toy_Green", new Color(0.25f, 0.81f, 0.64f)) },
            { "Toy_Blue", Mat("Toy_Blue", new Color(0.23f, 0.42f, 0.88f)) },
            { "Raw_Plastic", Mat("Raw_Plastic", new Color(0.45f, 0.45f, 0.43f)) },
            { "Belt", Mat("Belt", new Color(0.22f, 0.22f, 0.22f)) },
            { "Machine", Mat("Machine", new Color(0.55f, 0.55f, 0.52f)) },
            { "Bin", Mat("Bin", new Color(0.85f, 0.69f, 0.49f)) },
            { "Floor", Mat("Floor", new Color(0.86f, 0.89f, 0.87f)) },
        };
    }

    static Material Mat(string name, Color color)
    {
        string path = $"{MaterialDir}/{name}.mat";
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat == null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            mat = new Material(shader);
            AssetDatabase.CreateAsset(mat, path);
        }
        if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
        mat.color = color;
        EditorUtility.SetDirty(mat);
        return mat;
    }

    // ---- Oyuncak prefab'ı ----

    static Toy CreateToyPrefab(Dictionary<string, Material> m)
    {
        EnsureFolder("Assets/_Project/Prefabs/Toys");

        var root = new GameObject("Toy");
        GameObject raw = Visual(PrimitiveType.Cube, "Raw", root.transform, new Vector3(0.6f, 0.4f, 0.6f), m["Raw_Plastic"]);
        GameObject car = Visual(PrimitiveType.Cube, "Car", root.transform, new Vector3(0.8f, 0.35f, 0.5f), m["Toy_White"]);
        GameObject duck = Visual(PrimitiveType.Capsule, "Duck", root.transform, new Vector3(0.45f, 0.35f, 0.45f), m["Toy_White"]);
        GameObject ball = Visual(PrimitiveType.Sphere, "Ball", root.transform, new Vector3(0.55f, 0.55f, 0.55f), m["Toy_White"]);

        Toy toy = root.AddComponent<Toy>();
        var so = new SerializedObject(toy);
        so.FindProperty("rawVisual").objectReferenceValue = raw;
        so.FindProperty("carVisual").objectReferenceValue = car;
        so.FindProperty("duckVisual").objectReferenceValue = duck;
        so.FindProperty("ballVisual").objectReferenceValue = ball;
        so.FindProperty("white").objectReferenceValue = m["Toy_White"];
        so.FindProperty("red").objectReferenceValue = m["Toy_Red"];
        so.FindProperty("green").objectReferenceValue = m["Toy_Green"];
        so.FindProperty("blue").objectReferenceValue = m["Toy_Blue"];
        so.ApplyModifiedPropertiesWithoutUndo();

        // Prefab'da yalnızca ham plastik görünsün.
        car.SetActive(false);
        duck.SetActive(false);
        ball.SetActive(false);

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, ToyPrefabPath);
        Object.DestroyImmediate(root);
        return prefab.GetComponent<Toy>();
    }

    // ---- Yardımcılar ----

    static GameObject Primitive(PrimitiveType type, string name, Transform parent, Vector3 position, Vector3 scale, Material mat)
    {
        GameObject go = GameObject.CreatePrimitive(type);
        go.name = name;
        if (parent != null) go.transform.SetParent(parent, false);
        go.transform.position = position;
        go.transform.localScale = scale;
        go.GetComponent<Renderer>().sharedMaterial = mat;
        return go;
    }

    static GameObject Visual(PrimitiveType type, string name, Transform parent, Vector3 scale, Material mat)
    {
        GameObject go = GameObject.CreatePrimitive(type);
        go.name = name;
        Object.DestroyImmediate(go.GetComponent<Collider>());
        go.transform.SetParent(parent, false);
        go.transform.localScale = scale;
        go.GetComponent<Renderer>().sharedMaterial = mat;
        return go;
    }

    static Transform Point(string name, Transform parent, Vector3 position, Quaternion rotation)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.SetPositionAndRotation(position, rotation);
        return go.transform;
    }

    static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = System.IO.Path.GetDirectoryName(path).Replace('\\', '/');
        EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, System.IO.Path.GetFileName(path));
    }

    static void AddSceneToBuildSettingsFirst(string path)
    {
        var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        scenes.RemoveAll(s => s.path == path);
        scenes.Insert(0, new EditorBuildSettingsScene(path, true));
        EditorBuildSettings.scenes = scenes.ToArray();
    }
}
#endif

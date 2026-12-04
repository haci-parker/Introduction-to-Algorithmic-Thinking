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

        // Bant: Kenney Factory Kit'in uzun bant parçası, 6 x 1.2'lik alana döşenir (yoksa gri kutu).
        if (!TileModel(ConveyorModel, "Belt", factoryRoot.transform, new Vector3(-4f, 0f, 0f), 6f, 1.2f, 0.4f))
            Primitive(PrimitiveType.Cube, "Belt", factoryRoot.transform, new Vector3(-4f, 0.25f, 0f), new Vector3(6f, 0.3f, 1.2f), m["Belt"]);

        // Dekor: pencerenin yanında bir saksı (oyun alanının dışında).
        GameObject plant = Model(PlantModel, "Plant", null);
        if (plant != null) { FitHeight(plant, 0.9f); PlaceOnFloor(plant, new Vector3(-3.6f, 0f, 4.3f)); }
        Primitive(PrimitiveType.Cylinder, "Table", factoryRoot.transform, new Vector3(0f, 0.25f, 0f), new Vector3(1.6f, 0.25f, 1.6f), m["Machine"]);
        Primitive(PrimitiveType.Cube, "MoldMachine", factoryRoot.transform, new Vector3(0f, 1.6f, 1.2f), new Vector3(1.2f, 1f, 0.6f), m["Machine"]);

        // Kalıp presi: makineden masanın üstüne uzanan kol ve aşağı inip kalkan başlık.
        // Başlık dinlenirken alt yüzü y=1.75'te; Factory.Mold onu pressDepth (0.8) kadar indirir.
        var press = new GameObject("MoldPress");
        press.transform.SetParent(factoryRoot.transform, false);
        Primitive(PrimitiveType.Cube, "PressArm", press.transform, new Vector3(0f, 2.2f, 0.6f), new Vector3(0.35f, 0.22f, 1.3f), m["Machine"]);
        var moldHead = new GameObject("MoldHead").transform;
        moldHead.SetParent(press.transform, false);
        moldHead.position = new Vector3(0f, 1.9f, 0f);
        Primitive(PrimitiveType.Cylinder, "PressRod", moldHead, new Vector3(0f, 2.45f, 0f), new Vector3(0.12f, 0.45f, 0.12f), m["Belt"]);
        Primitive(PrimitiveType.Cylinder, "PressPlate", moldHead, new Vector3(0f, 1.9f, 0f), new Vector3(0.75f, 0.15f, 0.75f), m["Machine"]);
        // Boya makinesi: masanın arkasında gövde, ondan uzanan kol ve ucunda boya memesi.
        // Meme, boyarken oyuncağa doğru eğilir (Factory.paintReach); ucu sıkılan boyanın rengini alır.
        Primitive(PrimitiveType.Cube, "PaintMachine", factoryRoot.transform, new Vector3(0f, 1.0f, -1.45f), new Vector3(0.9f, 1.3f, 0.55f), m["Machine"]);
        var painter = new GameObject("PaintArm");
        painter.transform.SetParent(factoryRoot.transform, false);
        Primitive(PrimitiveType.Cube, "PaintArmBar", painter.transform, new Vector3(0f, 1.75f, -1.0f), new Vector3(0.22f, 0.18f, 0.6f), m["Machine"]);
        var paintHead = new GameObject("PaintHead").transform;
        paintHead.SetParent(painter.transform, false);
        paintHead.position = new Vector3(0f, 1.6f, -0.65f);
        Primitive(PrimitiveType.Cylinder, "PaintNozzle", paintHead, new Vector3(0f, 1.62f, -0.65f), new Vector3(0.22f, 0.14f, 0.22f), m["Belt"]);
        GameObject paintTip = Primitive(PrimitiveType.Sphere, "PaintTip", paintHead, new Vector3(0f, 1.45f, -0.65f), new Vector3(0.16f, 0.16f, 0.16f), m["Toy_White"]);
        ParticleSystem spray = CreatePaintSpray(paintHead, new Vector3(0f, 1.42f, -0.62f));

        Primitive(PrimitiveType.Cube, "BinA", factoryRoot.transform, new Vector3(0f, 0.4f, 3f), new Vector3(1.4f, 0.8f, 1.4f), m["Bin"]);
        Primitive(PrimitiveType.Cube, "BinB", factoryRoot.transform, new Vector3(0f, 0.4f, -3f), new Vector3(1.4f, 0.8f, 1.4f), m["Bin"]);
        Primitive(PrimitiveType.Cube, "BinC", factoryRoot.transform, new Vector3(3.5f, 0.4f, 0f), new Vector3(1.4f, 0.8f, 1.4f), m["Bin"]);

        // ---- Noktalar ----
        Transform beltStart = Point("BeltStart", factoryRoot.transform, new Vector3(-1.6f, 0.6f, 0f), Quaternion.Euler(0f, 90f, 0f));
        Transform tablePoint = Point("TablePoint", factoryRoot.transform, new Vector3(0f, 0.7f, 0f), Quaternion.identity);
        Transform binAPoint = Point("BinAPoint", factoryRoot.transform, new Vector3(0f, 1f, 3f), Quaternion.identity);
        Transform binBPoint = Point("BinBPoint", factoryRoot.transform, new Vector3(0f, 1f, -3f), Quaternion.identity);
        Transform binCPoint = Point("BinCPoint", factoryRoot.transform, new Vector3(3.5f, 1f, 0f), Quaternion.identity);

        // Bölüm 2: tarayıcı (güneydoğu köşesi). Koşul kullanan görevlerde açılır (Factory.SetScannerVisible).
        var (scanner, scanBeam, scanLamp) = BuildScanner(factoryRoot.transform, tablePoint.position, m);
        // Bölüm 3: malzeme haznesi (bandın batı ucu). Döngü görevlerinde açılır (Factory.SetHopperVisible).
        var (hopper, hopperMouth) = BuildHopper(factoryRoot.transform, m);
        // Bölüm 4: A'nın üstünde açık karton, kapanan kutuların yeri ve kamyon. Sayaç görevlerinde açılır.
        GameObject packBox = BuildPackBox(factoryRoot.transform, m);
        Transform boxStack = Point("BoxStackPoint", factoryRoot.transform, new Vector3(-1.75f, 0f, 3f), Quaternion.Euler(0f, 180f, 0f));
        var (truck, truckBed) = BuildTruck(factoryRoot.transform, m);

        // ---- Bileşenler ----
        Factory factory = factoryRoot.AddComponent<Factory>();
        var so = new SerializedObject(factory);
        so.FindProperty("beltStart").objectReferenceValue = beltStart;
        so.FindProperty("tablePoint").objectReferenceValue = tablePoint;
        so.FindProperty("binAPoint").objectReferenceValue = binAPoint;
        so.FindProperty("binBPoint").objectReferenceValue = binBPoint;
        so.FindProperty("binCPoint").objectReferenceValue = binCPoint;
        so.FindProperty("toyPrefab").objectReferenceValue = toyPrefab;
        so.FindProperty("moldHead").objectReferenceValue = moldHead;
        so.FindProperty("paintHead").objectReferenceValue = paintHead;
        so.FindProperty("paintTip").objectReferenceValue = paintTip.GetComponent<Renderer>();
        so.FindProperty("paintSpray").objectReferenceValue = spray;
        so.FindProperty("scanner").objectReferenceValue = scanner;
        so.FindProperty("scanBeam").objectReferenceValue = scanBeam;
        so.FindProperty("scanLamp").objectReferenceValue = scanLamp;
        so.FindProperty("hopper").objectReferenceValue = hopper;
        so.FindProperty("hopperMouth").objectReferenceValue = hopperMouth;
        so.FindProperty("packBox").objectReferenceValue = packBox;
        so.FindProperty("boxStackPoint").objectReferenceValue = boxStack;
        so.FindProperty("boxMaterial").objectReferenceValue = m["Carton"];
        so.FindProperty("tapeMaterial").objectReferenceValue = m["Tape"];
        so.FindProperty("truck").objectReferenceValue = truck;
        so.FindProperty("truckBed").objectReferenceValue = truckBed;
        so.FindProperty("fadeMaterial").objectReferenceValue = FadeMat();
        so.ApplyModifiedPropertiesWithoutUndo();

        Interpreter interpreter = factoryRoot.AddComponent<Interpreter>();
        var intSo = new SerializedObject(interpreter);
        intSo.FindProperty("factory").objectReferenceValue = factory;
        intSo.ApplyModifiedPropertiesWithoutUndo();

        // ---- Görev ekranı (UI Toolkit) ----
        BuildTaskUI(factory, interpreter);

        EditorSceneManager.SaveScene(scene, ScenePath);
        LevelDataBuilder.WireChaptersInOpenScene(); // Bölüm 1, 2, … listesi
        AddSceneToBuildSettingsFirst(ScenePath);
        HubSceneBuilder.SetBuildOrder(); // Hub kurulduysa oyun ondan açılır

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

    // ---- Tarayıcı (Bölüm 2) ----
    // Ayak üstünde kamera, masaya ~45° çapraz bakar. Koşul sorulunca masaya konik bir ışın gönderir;
    // ışın ve lamba sonuca göre yeşil (evet) / kırmızı (hayır) yanar. Damganın inişini, boya kolunu
    // ve C kutusuna giden yolu kesmez.

    const string ScanConePath = "Assets/_Project/Art/Models/ScanCone.asset";

    // Bandın batı ucunda dört ayaklı hazne: üstte geniş gövde, altta banda inen dar ağız.
    // Bantta yer kalmayınca malzemeler haznede bekler, ağızdan sırayla iner.
    static (GameObject root, Transform mouth) BuildHopper(Transform parent, Dictionary<string, Material> m)
    {
        var root = new GameObject("Hopper");
        root.transform.SetParent(parent, false);
        var c = new Vector3(-7.35f, 0f, 0f);

        foreach (var (dx, dz) in new[] { (-0.5f, -0.5f), (0.5f, -0.5f), (-0.5f, 0.5f), (0.5f, 0.5f) })
            Primitive(PrimitiveType.Cylinder, "HopperLeg", root.transform, c + new Vector3(dx, 0.85f, dz), new Vector3(0.09f, 0.85f, 0.09f), m["Belt"]);
        Primitive(PrimitiveType.Cube, "HopperBody", root.transform, c + new Vector3(0f, 2.05f, 0f), new Vector3(1.25f, 0.7f, 1.25f), m["Machine"]);
        Primitive(PrimitiveType.Cube, "HopperChute", root.transform, c + new Vector3(0f, 1.45f, 0f), new Vector3(0.75f, 0.5f, 0.75f), m["Machine"]);
        // Üstte bekleyen ham plastikler görünsün.
        foreach (var (dx, dz) in new[] { (-0.25f, -0.2f), (0.22f, 0.15f), (-0.05f, 0.3f), (0.25f, -0.28f) })
            Primitive(PrimitiveType.Sphere, "HopperRaw", root.transform, c + new Vector3(dx, 2.45f, dz), Vector3.one * 0.38f, m["Toy_White"]);

        Transform mouth = Point("HopperMouth", root.transform, c + new Vector3(0.2f, 0.6f, 0f), Quaternion.identity);
        root.SetActive(false); // Bölüm 1 ve 2'de görünmez
        return (root, mouth);
    }

    // Açık karton: A kutusunun üstünde dört alçak duvar. Kök, kutunun üst yüzünde (y = 0.8);
    // Factory kutuyu kapatınca kökü küçültüp "yeni kutu" diye büyütür.
    static GameObject BuildPackBox(Transform parent, Dictionary<string, Material> m)
    {
        var root = new GameObject("PackBox");
        root.transform.SetParent(parent, false);
        root.transform.position = new Vector3(0f, 0.8f, 3f);
        const float half = 0.65f, wall = 0.06f, h = 0.45f;
        Primitive(PrimitiveType.Cube, "PackFloor", root.transform, root.transform.position + new Vector3(0f, 0.02f, 0f), new Vector3(1.3f, 0.04f, 1.3f), m["Carton"]);
        Primitive(PrimitiveType.Cube, "PackWallN", root.transform, root.transform.position + new Vector3(0f, h / 2f, half), new Vector3(1.3f, h, wall), m["Carton"]);
        Primitive(PrimitiveType.Cube, "PackWallS", root.transform, root.transform.position + new Vector3(0f, h / 2f, -half), new Vector3(1.3f, h, wall), m["Carton"]);
        Primitive(PrimitiveType.Cube, "PackWallE", root.transform, root.transform.position + new Vector3(half, h / 2f, 0f), new Vector3(wall, h, 1.3f), m["Carton"]);
        Primitive(PrimitiveType.Cube, "PackWallW", root.transform, root.transform.position + new Vector3(-half, h / 2f, 0f), new Vector3(wall, h, 1.3f), m["Carton"]);
        root.SetActive(false); // Bölüm 1-3'te görünmez
        return root;
    }

    // Gri kutu kamyon: bandın önündeki boş alanda (güneybatı). Kabini -X'e bakar; geri geri gelir, ileri gider.
    static (GameObject root, Transform bed) BuildTruck(Transform parent, Dictionary<string, Material> m)
    {
        var root = new GameObject("Truck");
        root.transform.SetParent(parent, false);
        var c = new Vector3(-3.4f, 0f, -3.1f);
        root.transform.position = c;
        Primitive(PrimitiveType.Cube, "TruckChassis", root.transform, c + new Vector3(0f, 0.45f, 0f), new Vector3(1.4f, 0.3f, 3.2f), m["Belt"]);
        Primitive(PrimitiveType.Cube, "TruckCab", root.transform, c + new Vector3(0f, 1.05f, 1.15f), new Vector3(1.4f, 0.9f, 0.9f), m["Truck"]);
        Primitive(PrimitiveType.Cube, "TruckWindow", root.transform, c + new Vector3(0f, 1.25f, 1.61f), new Vector3(1.1f, 0.35f, 0.02f), m["Belt"]);
        Primitive(PrimitiveType.Cube, "TruckBedFloor", root.transform, c + new Vector3(0f, 0.65f, -0.45f), new Vector3(1.4f, 0.1f, 2.2f), m["Truck"]);
        foreach (var (dx, dz) in new[] { (-0.72f, 1.0f), (0.72f, 1.0f), (-0.72f, -1.0f), (0.72f, -1.0f) })
        {
            GameObject w = Primitive(PrimitiveType.Cylinder, "TruckWheel", root.transform, c + new Vector3(dx, 0.3f, dz), new Vector3(0.6f, 0.08f, 0.6f), m["Tire"]);
            w.transform.rotation = Quaternion.Euler(0f, 0f, 90f);
        }
        Transform bed = Point("TruckBed", root.transform, c + new Vector3(0f, 0.7f, -0.45f), Quaternion.identity);
        root.transform.rotation = Quaternion.Euler(0f, -90f, 0f); // yerel +Z (kabin) → dünya -X
        root.SetActive(false); // Usta Görevi 4 bitince gelir
        return (root, bed);
    }

    static (GameObject root, Renderer beam, Renderer lamp) BuildScanner(Transform parent, Vector3 table, Dictionary<string, Material> m)
    {
        var root = new GameObject("Scanner");
        root.transform.SetParent(parent, false);
        var basePos = new Vector3(1.55f, 0f, -1.55f);

        Primitive(PrimitiveType.Cylinder, "ScannerFoot", root.transform, basePos + new Vector3(0f, 0.04f, 0f), new Vector3(0.5f, 0.04f, 0.5f), m["Machine"]);
        Primitive(PrimitiveType.Cylinder, "ScannerPole", root.transform, basePos + new Vector3(0f, 0.85f, 0f), new Vector3(0.1f, 0.8f, 0.1f), m["Belt"]);

        // Kamera gövdesi masadaki oyuncağa bakar.
        Vector3 headPos = basePos + new Vector3(0f, 1.75f, 0f);
        Vector3 target = table + new Vector3(0f, 0.2f, 0f);
        var head = new GameObject("ScannerHead").transform;
        head.SetParent(root.transform, false);
        head.position = headPos;
        head.rotation = Quaternion.LookRotation(target - headPos);
        GameObject body = Primitive(PrimitiveType.Cube, "ScannerBody", head, headPos, new Vector3(0.34f, 0.3f, 0.5f), m["Machine"]);
        body.transform.rotation = head.rotation;
        Vector3 lensPos = headPos + head.forward * 0.28f;
        GameObject lens = Primitive(PrimitiveType.Cylinder, "ScannerLens", head, lensPos, new Vector3(0.22f, 0.04f, 0.22f), m["Belt"]);
        lens.transform.rotation = head.rotation * Quaternion.Euler(90f, 0f, 0f);

        GameObject lamp = Primitive(PrimitiveType.Sphere, "ScannerLamp", root.transform, headPos + Vector3.up * 0.22f, Vector3.one * 0.16f,
                                    UnlitMat("Scan_Lamp", new Color(1f, 0.85f, 0.45f), transparent: false));

        // Işın: tepesi mercekte, tabanı masada. Mesh +Z yönünde 0..1 uzunlukta, ölçekle mesafeye uzatılır.
        var beamGo = new GameObject("ScanBeam");
        beamGo.transform.SetParent(root.transform, false);
        beamGo.transform.position = lensPos;
        beamGo.transform.rotation = Quaternion.LookRotation(target - lensPos);
        beamGo.transform.localScale = new Vector3(1f, 1f, Vector3.Distance(lensPos, target));
        beamGo.AddComponent<MeshFilter>().sharedMesh = ScanCone();
        var beam = beamGo.AddComponent<MeshRenderer>();
        beam.sharedMaterial = UnlitMat("Scan_Beam", new Color(1f, 0.85f, 0.45f, 0.35f), transparent: true);
        beam.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        beam.receiveShadows = false;
        beam.enabled = false;

        root.SetActive(false); // Bölüm 1'de görünmez
        return (root, beam, lamp.GetComponent<Renderer>());
    }

    // Tepesi orijinde, +Z boyunca 1 birim, taban yarıçapı 0.42 (yüksekliğe göre) olan açık uçlu koni.
    static Mesh ScanCone()
    {
        var old = AssetDatabase.LoadAssetAtPath<Mesh>(ScanConePath);
        if (old != null) return old;
        EnsureFolder("Assets/_Project/Art/Models");
        const int seg = 24;
        const float r = 0.42f;
        var verts = new List<Vector3> { Vector3.zero };
        for (int i = 0; i < seg; i++)
        {
            float a = i * Mathf.PI * 2f / seg;
            verts.Add(new Vector3(Mathf.Cos(a) * r, Mathf.Sin(a) * r, 1f));
        }
        var tris = new List<int>();
        for (int i = 0; i < seg; i++)
        {
            int a = 1 + i, b = 1 + (i + 1) % seg;
            tris.AddRange(new[] { 0, a, b }); // materyalde Cull Off: içeriden de görünür
        }
        var mesh = new Mesh { name = "ScanCone" };
        mesh.SetVertices(verts);
        mesh.SetTriangles(tris, 0);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        AssetDatabase.CreateAsset(mesh, ScanConePath);
        return mesh;
    }

    // URP Unlit materyal; transparent ise alfa karışımlı, derinliğe yazmaz (ışın için).
    // Kamyon kaybolurken kullanılan saydam Lit materyal. Asset olarak durur ki WebGL derlemesinde
    // saydam Lit shader varyantı silinmesin (çalışırken yalnızca kopyası kullanılır).
    static Material FadeMat()
    {
        string path = $"{MaterialDir}/Fade_Transparent.mat";
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        Shader lit = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        if (mat == null)
        {
            mat = new Material(lit);
            AssetDatabase.CreateAsset(mat, path);
        }
        mat.SetColor("_BaseColor", new Color(1f, 1f, 1f, 0.5f));
        mat.SetFloat("_Surface", 1f);
        mat.SetFloat("_Blend", 0f);
        mat.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
        mat.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        mat.SetFloat("_ZWrite", 0f);
        mat.SetOverrideTag("RenderType", "Transparent");
        mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        mat.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
        EditorUtility.SetDirty(mat);
        return mat;
    }

    static Material UnlitMat(string name, Color color, bool transparent)
    {
        string path = $"{MaterialDir}/{name}.mat";
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        Shader unlit = Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Unlit/Color");
        if (mat == null)
        {
            mat = new Material(unlit);
            AssetDatabase.CreateAsset(mat, path);
        }
        else if (mat.shader != unlit) mat.shader = unlit;
        if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
        mat.color = color;
        if (transparent)
        {
            mat.SetFloat("_Surface", 1f);   // Transparent
            mat.SetFloat("_Blend", 0f);     // Alpha
            mat.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
            mat.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            mat.SetFloat("_ZWrite", 0f);
            mat.SetFloat("_Cull", 0f);      // iki yüz
            mat.SetOverrideTag("RenderType", "Transparent");
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
        }
        EditorUtility.SetDirty(mat);
        return mat;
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
            { "Tire", Mat("Tire", new Color(0.12f, 0.11f, 0.11f)) },                 // araba lastikleri (boyanmaz)
            { "Symbol_Badge", Mat("Symbol_Badge", new Color(0.98f, 0.96f, 0.90f)) }, // sembol rozetinin zemini
            { "Symbol_Mark", Mat("Symbol_Mark", new Color(0.03f, 0.025f, 0.02f)) },   // sembolün kendisi
            { "Raw_Plastic", Mat("Raw_Plastic", new Color(0.45f, 0.45f, 0.43f)) },
            { "Belt", Mat("Belt", new Color(0.22f, 0.22f, 0.22f)) },
            { "Machine", Mat("Machine", new Color(0.55f, 0.55f, 0.52f)) },
            { "Bin", Mat("Bin", new Color(0.85f, 0.69f, 0.49f)) },
            { "Floor", Mat("Floor", new Color(0.86f, 0.89f, 0.87f)) },
            { "Carton", Mat("Carton", new Color(0.78f, 0.58f, 0.36f)) },   // Bölüm 4 paket kutusu
            { "Tape", Mat("Tape", new Color(0.55f, 0.38f, 0.22f)) },       // kutu bandı
            { "Truck", Mat("Truck", new Color(0.80f, 0.32f, 0.25f)) },     // kamyon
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
        // Hazır modeller tek renk plastik olarak kullanılır; rengini oyun verir (kalıptan beyaz çıkar, boyanır).
        // Araba: Kenney Toy Car Kit "vehicle-suv" (CC0). Ördek: Poly Pizza "Ducky" (CC0). Model yoksa gri kutu.
        GameObject car = ToyModel(CarModel, "Car", root.transform, 0.85f, m["Toy_White"], m["Tire"])
                         ?? Visual(PrimitiveType.Cube, "Car", root.transform, new Vector3(0.8f, 0.35f, 0.5f), m["Toy_White"]);
        GameObject duck = ToyModel(DuckModel, "Duck", root.transform, 0.6f, m["Toy_White"], m["Tire"])
                          ?? Visual(PrimitiveType.Capsule, "Duck", root.transform, new Vector3(0.45f, 0.35f, 0.45f), m["Toy_White"]);
        GameObject ball = Visual(PrimitiveType.Sphere, "Ball", root.transform, new Vector3(0.55f, 0.55f, 0.55f), m["Toy_White"]);

        // Renk sembolü rozeti (renk körlüğü için): beyaz zemin + kırmızı üçgen / yeşil daire / mavi kare.
        // Semboller ışıktan etkilenmesin (unlit): parlama koyu şekli açıp kontrastı düşürüyordu.
        foreach (string key in new[] { "Symbol_Badge", "Symbol_Mark" })
        {
            Material sm = m[key];
            Color c = sm.HasProperty("_BaseColor") ? sm.GetColor("_BaseColor") : sm.color;
            Shader unlit = Shader.Find("Universal Render Pipeline/Unlit");
            if (unlit != null && sm.shader != unlit) sm.shader = unlit;
            if (sm.HasProperty("_BaseColor")) sm.SetColor("_BaseColor", c);
            EditorUtility.SetDirty(sm);
        }
        var meshes = SymbolMeshBuilder.Build();
        var symbol = new GameObject("Symbol");
        symbol.transform.SetParent(root.transform, false);
        FlatMesh("Badge", symbol.transform, meshes.badge, m["Symbol_Badge"], 0f);
        GameObject tri = FlatMesh("Triangle", symbol.transform, meshes.triangle, m["Symbol_Mark"], 0.004f);
        GameObject circ = FlatMesh("Circle", symbol.transform, meshes.circle, m["Symbol_Mark"], 0.004f);
        GameObject sq = FlatMesh("Square", symbol.transform, meshes.square, m["Symbol_Mark"], 0.004f);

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
        so.FindProperty("symbolRoot").objectReferenceValue = symbol;
        so.FindProperty("symbolTriangle").objectReferenceValue = tri;
        so.FindProperty("symbolCircle").objectReferenceValue = circ;
        so.FindProperty("symbolSquare").objectReferenceValue = sq;
        so.ApplyModifiedPropertiesWithoutUndo();

        // Prefab'da yalnızca ham plastik görünsün.
        car.SetActive(false);
        duck.SetActive(false);
        ball.SetActive(false);
        symbol.SetActive(false);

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

    // ---- Hazır modeller (Assets/ThirdParty, lisanslar klasörlerinde) ----

    const string ConveyorModel = "Assets/ThirdParty/Kenney/FactoryKit/conveyor-long.fbx";
    const string PlantModel = "Assets/ThirdParty/Kenney/FurnitureKit/pottedPlant.fbx";
    const string DuckModel = "Assets/ThirdParty/PolyPizza/Ducky/Ducky.fbx";
    const string CarModel = "Assets/ThirdParty/Kenney/ToyCarKit/vehicle-suv.fbx";

    /// <summary>
    /// Oyuncak görseli: modeli en uzun kenarı maxSize olacak şekilde ölçekler, önü bant yönüne (+X)
    /// bakacak şekilde döndürür, oyuncak noktasına ortalar ve bütün materyallerini tek renge çevirir.
    /// </summary>
    /// <summary>
    /// Boya spreyi: memenin ucundan oyuncağa doğru saçılan küçük damlalar.
    /// Damlalar küçük küre mesh'leri (saydamlık gerekmez, WebGL'de ucuz); rengini Factory boyaya göre verir.
    /// </summary>
    static ParticleSystem CreatePaintSpray(Transform parent, Vector3 worldPos)
    {
        var go = new GameObject("PaintSpray");
        go.transform.SetParent(parent, false);
        go.transform.position = worldPos;
        // Meme oyuncağa eğildiğinde uç yaklaşık (0, 1.05, -0.35), oyuncak (0, 0.75, 0): o yöne sık.
        go.transform.rotation = Quaternion.LookRotation(new Vector3(0f, -0.3f, 0.35f));

        var ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        var main = ps.main;
        main.playOnAwake = false;
        main.loop = true;
        main.duration = 1f;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.14f, 0.22f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(1.8f, 2.8f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.035f, 0.07f);
        main.gravityModifier = 0.4f;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = 80;

        var emission = ps.emission;
        emission.rateOverTime = 160f;

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = 16f;
        shape.radius = 0.02f;

        var size = ps.sizeOverLifetime;
        size.enabled = true;
        size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0.3f));

        var r = go.GetComponent<ParticleSystemRenderer>();
        r.renderMode = ParticleSystemRenderMode.Mesh;
        r.mesh = Resources.GetBuiltinResource<Mesh>("New-Sphere.fbx");
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        r.sharedMaterial = SprayMaterial();
        return ps;
    }

    static Material SprayMaterial()
    {
        string path = $"{MaterialDir}/PaintSpray.mat";
        var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat == null)
        {
            Shader sh = Shader.Find("Universal Render Pipeline/Particles/Unlit") ?? Shader.Find("Universal Render Pipeline/Unlit");
            mat = new Material(sh);
            AssetDatabase.CreateAsset(mat, path);
        }
        if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", Color.white); // rengi parçacık verir
        EditorUtility.SetDirty(mat);
        return mat;
    }

    static GameObject FlatMesh(string name, Transform parent, Mesh mesh, Material mat, float y)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = new Vector3(0f, y, 0f);
        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        var r = go.AddComponent<MeshRenderer>();
        r.sharedMaterial = mat;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        return go;
    }

    static GameObject ToyModel(string path, string name, Transform parent, float maxSize, Material mat, Material keepMat)
    {
        GameObject go = Model(path, name, parent);
        if (go == null) return null;
        foreach (var c in go.GetComponentsInChildren<Collider>()) Object.DestroyImmediate(c);
        go.transform.localRotation = Quaternion.Euler(0f, 90f, 0f); // modellerin önü +Z; banda (+X) çevir
        Bounds b = WorldBounds(go);
        float max = Mathf.Max(b.size.x, b.size.y, b.size.z);
        if (max > 0.0001f) go.transform.localScale *= maxSize / max;
        CenterOnOrigin(go, parent);
        foreach (var r in go.GetComponentsInChildren<Renderer>())
        {
            var mats = r.sharedMaterials;
            // Lastik gibi sabit renkli parçalar (Toy.KeepColorPrefix) boyanmaz.
            Material use = r.name.StartsWith(Toy.KeepColorPrefix) ? keepMat : mat;
            for (int i = 0; i < mats.Length; i++) mats[i] = use;
            r.sharedMaterials = mats;
        }
        return go;
    }

    static GameObject Model(string path, string name, Transform parent)
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (prefab == null) { Debug.LogWarning("Model bulunamadı, gri kutu kullanılıyor: " + path); return null; }
        var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        go.name = name;
        if (parent != null) go.transform.SetParent(parent, false);
        return go;
    }

    static Bounds WorldBounds(GameObject go)
    {
        var rends = go.GetComponentsInChildren<Renderer>();
        if (rends.Length == 0) return new Bounds(go.transform.position, Vector3.zero);
        Bounds b = rends[0].bounds;
        foreach (var r in rends) b.Encapsulate(r.bounds);
        return b;
    }

    static void FitHeight(GameObject go, float height)
    {
        float h = WorldBounds(go).size.y;
        if (h > 0.0001f) go.transform.localScale *= height / h;
    }

    static void PlaceOnFloor(GameObject go, Vector3 pos)
    {
        Bounds b = WorldBounds(go);
        go.transform.position += new Vector3(pos.x - b.center.x, pos.y - b.min.y, pos.z - b.center.z);
    }

    // Modelin merkezi ebeveynin merkezine (oyuncak noktasına) gelsin.
    static void CenterOnOrigin(GameObject go, Transform parent)
    {
        Bounds b = WorldBounds(go);
        go.transform.position += parent.position - b.center;
    }

    /// <summary>
    /// Bir model parçasını X ekseni boyunca döşer: genişliği width'e, toplam uzunluğu length'e oturur,
    /// üst yüzü topY yüksekliğinde olur. Model yoksa false döner.
    /// </summary>
    static bool TileModel(string path, string name, Transform parent, Vector3 center, float length, float width, float topY)
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (prefab == null) { Debug.LogWarning("Model bulunamadı, gri kutu kullanılıyor: " + path); return false; }

        var root = new GameObject(name);
        root.transform.SetParent(parent, false);

        // Parçanın ölçüsü: uzun kenarı X'e gelecek şekilde döndür.
        GameObject probe = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        Bounds pb = WorldBounds(probe);
        bool alongZ = pb.size.z > pb.size.x;
        Object.DestroyImmediate(probe);
        float pieceLen = alongZ ? pb.size.z : pb.size.x;
        float pieceWid = alongZ ? pb.size.x : pb.size.z;
        float s = width / pieceWid;
        int count = Mathf.Max(1, Mathf.RoundToInt(length / (pieceLen * s)));
        float stretch = length / (count * pieceLen * s); // boşluk kalmasın diye uzunlukta hafif esneme

        for (int i = 0; i < count; i++)
        {
            var piece = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            piece.name = $"{name}_{i}";
            piece.transform.SetParent(root.transform, false);
            piece.transform.localRotation = Quaternion.Euler(0f, alongZ ? 90f : 0f, 0f);
            piece.transform.localScale = alongZ ? new Vector3(s, s, s * stretch) : new Vector3(s * stretch, s, s);
            float x = center.x - length * 0.5f + (i + 0.5f) * length / count;
            Bounds b = WorldBounds(piece);
            piece.transform.position += new Vector3(x - b.center.x, topY - b.max.y, center.z - b.center.z);
        }
        return true;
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

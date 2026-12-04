#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.TextCore.Text;
using UnityEngine.UIElements;

/// <summary>
/// Hub sahnesini gri kutu olarak kurar (Docs/UI.md "Hub", Docs/TechnicalDesign.md).
/// Unity menüsünden: Bant Ustası > Hub sahnesini kur
///
/// Çimenli bir kaidenin üstünde dört odalı fabrika maketi: çatısız (kesit), yalnızca binanın arka
/// iki dış duvarı yüksek, odaların arası alçak bölme. Her odada bölümün eşyalarının küçük, sade hâli
/// (bant, masa, A/B/C kutuları, bölüme özel makineler) ve tavandan sarkan iki lamba. Çevrede ağaçlar,
/// çalılar ve ön odadan kaidenin kenarına inen taş yol.
///
/// Ayrıca: Hub arayüzü (Art/UI/Hub.uxml + HubScreen), sahne geçişi için
/// Resources/SceneTransition prefab'ı, Build Settings'te Hub ilk sırada, Task ikinci.
/// Tekrar çalıştırılabilir: sahneyi baştan kurar.
/// </summary>
public static class HubSceneBuilder
{
    const string ScenePath = "Assets/_Project/Scenes/Hub.unity";
    const string TaskScenePath = "Assets/_Project/Scenes/Task.unity";
    const string MatDir = "Assets/_Project/Art/Materials/Hub";
    const string UiDir = "Assets/_Project/Art/UI";
    const string ResDir = "Assets/_Project/Resources";
    const string ConePath = "Assets/_Project/Art/Models/HubCone.asset";
    const string ProfilePath = "Assets/_Project/Art/CozyVolumeProfile.asset";

    // Oda yerleşimi (dünya). Kamera +X +Z yönüne bakar: +X+Z köşesi ekranın üstü (arka).
    // Bölüm sırası maketin çevresinde döner: sol → üst → sağ → ön (kamyonun çıktığı oda).
    static readonly Vector3[] RoomCenters = { new(-2, 0, 2), new(2, 0, 2), new(2, 0, -2), new(-2, 0, -2) };
    // Oda adı etiketleri binanın dört dış köşesinde, her oda kendi köşesinde. Arka köşe (2) yüksek duvarların
    // üstünde, öbürleri alçak duvar boyunda. Hiza: 2 ve 4 ekranda aynı dikey, 1 ve 3 aynı yatay (aynı yükseklik).
    static readonly Vector3[] LabelPoints = { new(-4f, LowWallH, 4f), new(4f, WallH, 4f), new(4f, LowWallH, -4f), new(-4f, LowWallH, -4f) };
    const float RoomSize = 4f, BaseSize = 12f, WallH = 1.6f, LowWallH = 0.3f, WallT = 0.14f, FloorTop = 0.2f;

    [MenuItem("Bant Ustası/Hub sahnesini kur", false, 0)]
    public static void Build()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        FontAssetBuilder.EnsureFontAssets();
        Dictionary<string, Material> m = Materials();

        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        SetupCameraAndLight();

        var diorama = new GameObject("Diorama");
        BuildBase(diorama.transform, m);
        var rooms = new List<HubRoom>();
        for (int i = 0; i < 4; i++) rooms.Add(BuildRoom(i, diorama.transform, m));
        BuildNature(diorama.transform, m);

        BuildUI(rooms);
        EnsureTransitionPrefab();

        EditorSceneManager.SaveScene(scene, ScenePath);
        SetBuildOrder();
        AssetDatabase.SaveAssets();
        Debug.Log("Hub sahnesi kuruldu: " + ScenePath + ". Play'e bas, bir odaya tıkla, yeşil düğmeyle göreve geç.");
    }

    // ================= Kamera, ışık, post =================

    static void SetupCameraAndLight()
    {
        Camera cam = Camera.main;
        Quaternion rot = Quaternion.Euler(30f, 45f, 0f);
        // Sağdaki panel ekranın ~üçte birini kaplar: kamera sağa kayar ki maket soldaki boşluğa otursun.
        Vector3 right = rot * Vector3.right;
        Vector3 focus = right * 4.0f;
        cam.orthographic = true;
        cam.orthographicSize = 7.8f;
        cam.nearClipPlane = 0.3f;
        cam.farClipPlane = 60f;
        cam.transform.SetPositionAndRotation(focus - rot * Vector3.forward * 16f, rot);
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = CozyLookBuilder.Background;
        var data = cam.GetUniversalAdditionalCameraData();
        data.renderPostProcessing = true;
        data.antialiasing = AntialiasingMode.None;

        Light sun = null;
        foreach (Light l in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
            if (l.type == LightType.Directional) { sun = l; break; }
        if (sun == null) sun = new GameObject("Sun").AddComponent<Light>();
        sun.name = "Sun";
        sun.type = LightType.Directional;
        sun.color = CozyLookBuilder.SunColor;
        sun.intensity = 1.5f;
        sun.shadows = LightShadows.Soft;
        sun.shadowStrength = 0.6f;
        sun.GetUniversalAdditionalLightData().usePipelineSettings = false;
        sun.shadowBias = 0.2f;
        sun.shadowNormalBias = 0.3f;
        // Yüksekçe, sol arkadan: duvar gölgeleri odaların içine az düşsün.
        sun.transform.rotation = Quaternion.Euler(55f, 150f, 0f);

        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = CozyLookBuilder.Ambient * 1.15f;
        RenderSettings.skybox = null;
        RenderSettings.fog = false;

        var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(ProfilePath);
        if (profile != null)
        {
            var v = new GameObject("CozyVolume").AddComponent<Volume>();
            v.isGlobal = true;
            v.sharedProfile = profile;
        }
    }

    // ================= Kaide ve yol =================

    static void BuildBase(Transform parent, Dictionary<string, Material> m)
    {
        var b = new GameObject("Base").transform;
        b.SetParent(parent, false);
        Box("Soil", b, new Vector3(0f, -0.55f, 0f), new Vector3(BaseSize, 0.9f, BaseSize), m["Soil"]);
        Box("Grass", b, new Vector3(0f, -0.05f, 0f), new Vector3(BaseSize, 0.1f, BaseSize), m["Grass"]);
        Box("GrassEdge", b, new Vector3(0f, -0.13f, 0f), new Vector3(BaseSize + 0.04f, 0.08f, BaseSize + 0.04f), m["GrassDark"]);
        // Binanın çevresinde biraz koyu çim: maketin oturduğu yer.
        Box("Yard", b, new Vector3(0f, 0.0f, 0f), new Vector3(RoomSize * 2 + 1.2f, 0.02f, RoomSize * 2 + 1.2f), m["GrassDark"]);

        // Taş yol: ön odanın önünden kaidenin kenarına (kamyon finalde buradan gider).
        var road = new GameObject("Road").transform;
        road.SetParent(b, false);
        Box("RoadBed", road, new Vector3(-1.4f, 0.02f, -5.0f), new Vector3(1.5f, 0.04f, 2.0f), m["Road"]);
        for (int i = 0; i < 5; i++)
        {
            float z = -4.4f - i * 0.38f;
            float x = -1.4f + (i % 2 == 0 ? -0.32f : 0.3f);
            GameObject s = Cyl("Stone", road, new Vector3(x, 0.06f, z), new Vector3(0.42f, 0.03f, 0.36f), m["Stone"]);
            s.transform.rotation = Quaternion.Euler(0f, i * 37f, 0f);
        }
    }

    // ================= Odalar =================

    static HubRoom BuildRoom(int i, Transform parent, Dictionary<string, Material> m)
    {
        var go = new GameObject($"Room{i + 1}");
        go.transform.SetParent(parent, false);
        go.transform.position = RoomCenters[i];
        Transform t = go.transform;
        float h = RoomSize / 2f;

        Box("Floor", t, new Vector3(0f, FloorTop / 2f, 0f), new Vector3(RoomSize - 0.06f, FloorTop, RoomSize - 0.06f), m["Floor"]);

        // Duvarlar: binanın arka dış duvarları (+X kenarı x=4, +Z kenarı z=4) yüksek; odalar arası bölme
        // ve binanın ön kenarı alçak. Böylece hiçbir oda ötekinin içini kapatmaz.
        bool outerX = RoomCenters[i].x > 0, outerZ = RoomCenters[i].z > 0;
        Renderer window = null;
        float hx = outerX ? WallH : LowWallH, hz = outerZ ? WallH : LowWallH;
        Box("WallX", t, new Vector3(h - WallT / 2f, FloorTop + hx / 2f, 0f), new Vector3(WallT, hx, RoomSize), outerX ? m["Wall"] : m["WallLow"]);
        Box("WallZ", t, new Vector3(0f, FloorTop + hz / 2f, h - WallT / 2f), new Vector3(RoomSize, hz, WallT), outerZ ? m["Wall"] : m["WallLow"]);
        if (RoomCenters[i].x < 0) Box("CurbX", t, new Vector3(-h + WallT / 2f, FloorTop + 0.1f, 0f), new Vector3(WallT, 0.2f, RoomSize), m["WallLow"]);
        if (RoomCenters[i].z < 0) Box("CurbZ", t, new Vector3(0f, FloorTop + 0.1f, -h + WallT / 2f), new Vector3(RoomSize, 0.2f, WallT), m["WallLow"]);
        if (outerZ)
            window = Box("Window", t, new Vector3(-0.5f, FloorTop + 0.95f, h - WallT - 0.005f), new Vector3(1.3f, 0.7f, 0.02f), m["WindowOff"]).GetComponent<Renderer>();
        else if (outerX)
            window = Box("Window", t, new Vector3(h - WallT - 0.005f, FloorTop + 0.95f, 0.5f), new Vector3(0.02f, 0.7f, 1.3f), m["WindowOff"]).GetComponent<Renderer>();

        BuildFurniture(i, t, m);

        // Tavandan sarkan iki lamba ve gölgesiz bir sıcak ışık.
        var bulbs = new List<Renderer>();
        foreach (Vector3 p in new[] { new Vector3(0.9f, 1.75f, -0.9f), new Vector3(-0.9f, 1.75f, 0.9f) })
        {
            Cyl("LampWire", t, p + new Vector3(0f, 0.55f, 0f), new Vector3(0.025f, 0.45f, 0.025f), m["Dark"]);
            Cyl("LampShade", t, p + new Vector3(0f, 0.12f, 0f), new Vector3(0.36f, 0.06f, 0.36f), m["Dark"]);
            GameObject bulb = Sphere("LampBulb", t, p, Vector3.one * 0.22f, m["BulbOff"]);
            bulb.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
            bulbs.Add(bulb.GetComponent<Renderer>());
        }
        var lightGo = new GameObject("RoomLight");
        lightGo.transform.SetParent(t, false);
        lightGo.transform.localPosition = new Vector3(0f, 1.6f, 0f);
        Light light = lightGo.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = CozyLookBuilder.LampColor;
        light.intensity = 2.2f;
        light.range = 3.6f;
        light.shadows = LightShadows.None;

        Transform marker = Point("MarkerPoint", t, new Vector3(0f, 1.1f, 0f));
        Transform focus = Point("FocusPoint", t, new Vector3(0f, FloorTop, 0f));
        Transform label = Point("LabelPoint", parent, LabelPoints[i] + Vector3.up * FloorTop);
        label.name = $"Room{i + 1}Label";

        GameObject frame = SelectFrame(t, m["Select"], hx, hz, RoomCenters[i].x < 0, RoomCenters[i].z < 0);

        // Tıklama: odanın tamamını kaplayan tek kutu (eşyaların kendi çarpıştırıcıları yok).
        foreach (Collider c in go.GetComponentsInChildren<Collider>()) Object.DestroyImmediate(c);
        var box = go.AddComponent<BoxCollider>();
        box.center = new Vector3(0f, 0.8f, 0f);
        box.size = new Vector3(RoomSize, 1.6f, RoomSize);

        HubRoom room = go.AddComponent<HubRoom>();
        room.index = i;
        room.markerPoint = marker;
        room.focusPoint = focus;
        room.labelPoint = label;
        var so = new SerializedObject(room);
        so.FindProperty("lockedMaterial").objectReferenceValue = m["Locked"];
        so.FindProperty("bulbOff").objectReferenceValue = m["BulbOff"];
        so.FindProperty("bulbOn").objectReferenceValue = m["BulbOn"];
        so.FindProperty("window").objectReferenceValue = window;
        so.FindProperty("windowOn").objectReferenceValue = m["WindowOn"];
        so.FindProperty("windowOff").objectReferenceValue = m["WindowOff"];
        so.FindProperty("selectFrame").objectReferenceValue = frame;
        SetList(so.FindProperty("bulbs"), bulbs);
        SetList(so.FindProperty("lights"), new List<Light> { light });
        so.ApplyModifiedPropertiesWithoutUndo();
        return room;
    }

    static void SetList<T>(SerializedProperty list, List<T> items) where T : Object
    {
        list.arraySize = items.Count;
        for (int k = 0; k < items.Count; k++) list.GetArrayElementAtIndex(k).objectReferenceValue = items[k];
    }

    // Odanın eşyaları, prototipteki (u, v) yerleşimiyle: u arka köşeden sağ köşeye (-Z),
    // v arka köşeden sol köşeye (-X). 0..1 aralığı odanın bir kenarı.
    static void BuildFurniture(int i, Transform t, Dictionary<string, Material> m)
    {
        var f = new GameObject("Furniture").transform;
        f.SetParent(t, false);

        // Ortak: masa, bant (üstünde iki ham plastik), masadaki oyuncak, A/B/C kutuları.
        Cyl("Table", f, UV(0.52f, 0.52f, FloorTop + 0.22f), new Vector3(0.85f, 0.22f, 0.85f), m["Table"]);
        Box("Toy", f, UV(0.52f, 0.52f, FloorTop + 0.55f), Vector3.one * 0.22f, m["White"]);
        Block(f, 0.46f, 0.58f, 0.64f, 1.0f, 0.22f, 0f, m["Belt"], "Belt");
        Block(f, 0.48f, 0.56f, 0.72f, 0.79f, 0.16f, 0.22f, m["White"], "Raw");
        Block(f, 0.48f, 0.56f, 0.85f, 0.92f, 0.16f, 0.22f, m["White"], "Raw");
        Block(f, 0.72f, 0.88f, 0.12f, 0.28f, 0.5f, 0f, m["Crate"], "BinA");
        Block(f, 0.76f, 0.92f, 0.44f, 0.60f, 0.5f, 0f, m["Crate"], "BinB");
        Block(f, 0.66f, 0.82f, 0.74f, 0.90f, 0.5f, 0f, m["Crate"], "BinC");

        switch (i)
        {
            case 0: // Kalıp ve Boya: kalıp presi, boya makinesi
                Press(f, m["Sage"], m, 1.1f);
                Paint(f, m["Navy"], m);
                break;
            case 1: // Kalite: damga makinesi, boya makinesi, ayaklı tarayıcı
                Press(f, m["Navy"], m, 1.25f);
                Paint(f, m["Sage"], m);
                Cyl("ScannerPole", f, UV(0.69f, 0.655f, FloorTop + 0.5f), new Vector3(0.08f, 0.5f, 0.08f), m["Metal"]);
                Box("ScannerHead", f, UV(0.69f, 0.655f, FloorTop + 1.1f), new Vector3(0.32f, 0.24f, 0.32f), m["Navy"]);
                break;
            case 2: // Seri Üretim: pres, boya, bandın başında malzeme haznesi
                Press(f, m["Sage"], m, 1.1f);
                Paint(f, m["Navy"], m);
                Block(f, 0.44f, 0.60f, 0.86f, 1.0f, 0.85f, 0f, m["Metal"], "Hopper");
                break;
            default: // Paket ve Sevkiyat: paket makinesi, kartonlar, A'nın üstünde açık karton
                Press(f, m["Sage"], m, 0.9f);
                Block(f, 0.38f, 0.52f, 0.10f, 0.24f, 0.42f, 0f, m["Carton"], "Carton");
                Block(f, 0.54f, 0.66f, 0.12f, 0.24f, 0.42f, 0f, m["Carton"], "Carton");
                Block(f, 0.44f, 0.58f, 0.12f, 0.24f, 0.36f, 0.42f, m["Carton"], "Carton");
                Block(f, 0.74f, 0.86f, 0.14f, 0.26f, 0.2f, 0.5f, m["Carton"], "OpenBox");
                break;
        }
    }

    static void Press(Transform f, Material body, Dictionary<string, Material> m, float height)
    {
        Block(f, 0.12f, 0.32f, 0.38f, 0.58f, height, 0f, body, "Press");
        Block(f, 0.17f, 0.27f, 0.43f, 0.53f, 0.2f, height, m["Metal"], "PressHead");
    }

    static void Paint(Transform f, Material body, Dictionary<string, Material> m)
    {
        Block(f, 0.38f, 0.58f, 0.10f, 0.28f, 0.9f, 0f, body, "Paint");
        Block(f, 0.43f, 0.51f, 0.15f, 0.23f, 0.25f, 0.9f, m["Metal"], "PaintCap");
    }

    static Vector3 UV(float u, float v, float y) => new(RoomSize / 2f - RoomSize * v, y, RoomSize / 2f - RoomSize * u);

    static void Block(Transform f, float u0, float u1, float v0, float v1, float height, float elev, Material mat, string name)
    {
        Vector3 c = UV((u0 + u1) / 2f, (v0 + v1) / 2f, FloorTop + elev + height / 2f);
        Box(name, f, c, new Vector3(RoomSize * (v1 - v0), height, RoomSize * (u1 - u0)), mat);
    }

    // ================= Doğa: ağaçlar, çam, çalı =================

    static void BuildNature(Transform parent, Dictionary<string, Material> m)
    {
        var n = new GameObject("Nature").transform;
        n.SetParent(parent, false);
        Mesh cone = Cone();
        // Binanın çevresinde, kaidenin içinde; yolun (x ≈ -1.4, z < -4) üstüne gelmez.
        var trees = new (float x, float z, bool pine, float s)[]
        {
            (5.4f, 4.9f, false, 1.1f), (5.5f, 1.4f, true, 1f), (5.3f, -2.2f, false, 0.95f), (4.9f, -5.5f, true, 0.9f),
            (1.6f, 5.4f, true, 1.05f), (-2.0f, 5.5f, false, 1f), (-5.4f, 5.2f, true, 1.1f),
            (-5.5f, 1.6f, false, 0.9f), (-5.3f, -2.4f, true, 0.95f), (-4.6f, -5.6f, false, 1f),
            (1.9f, -5.5f, false, 0.85f), (3.6f, -5.0f, true, 0.8f),
        };
        foreach (var (x, z, pine, s) in trees)
        {
            var tr = new GameObject(pine ? "Pine" : "Tree").transform;
            tr.SetParent(n, false);
            tr.position = new Vector3(x, 0f, z);
            tr.localScale = Vector3.one * s;
            if (pine)
            {
                Cyl("Trunk", tr, new Vector3(0f, 0.2f, 0f), new Vector3(0.18f, 0.2f, 0.18f), m["Trunk"]);
                var c = new GameObject("Needles");
                c.transform.SetParent(tr, false);
                c.transform.localPosition = new Vector3(0f, 0.35f, 0f);
                c.transform.localScale = new Vector3(1.1f, 1.9f, 1.1f);
                c.AddComponent<MeshFilter>().sharedMesh = cone;
                c.AddComponent<MeshRenderer>().sharedMaterial = m["LeafDark"];
            }
            else
            {
                Cyl("Trunk", tr, new Vector3(0f, 0.35f, 0f), new Vector3(0.2f, 0.35f, 0.2f), m["Trunk"]);
                Sphere("Crown", tr, new Vector3(0f, 1.15f, 0f), Vector3.one * 1.2f, m["LeafDark"]);
                Sphere("CrownTop", tr, new Vector3(-0.15f, 1.4f, -0.15f), Vector3.one * 0.8f, m["Leaf"]);
            }
        }
        foreach (var (x, z) in new[] { (-3.2f, -4.7f), (0.4f, -4.8f), (4.7f, -3.8f), (-4.8f, 3.5f), (4.6f, 3.2f), (-4.7f, -0.5f) })
            Sphere("Bush", n, new Vector3(x, 0.18f, z), new Vector3(0.7f, 0.5f, 0.7f), m["Leaf"]);

        foreach (Collider c in n.GetComponentsInChildren<Collider>()) Object.DestroyImmediate(c);
    }

    // Tabanı orijinde, yarıçapı 0.5, yüksekliği 1 olan koni (çam ağacı).
    static Mesh Cone()
    {
        var old = AssetDatabase.LoadAssetAtPath<Mesh>(ConePath);
        if (old != null) return old;
        const int seg = 10;
        var v = new List<Vector3>();
        var tris = new List<int>();
        for (int i = 0; i < seg; i++)
        {
            float a0 = i * Mathf.PI * 2f / seg, a1 = (i + 1) * Mathf.PI * 2f / seg;
            int k = v.Count;
            v.Add(new Vector3(Mathf.Cos(a0) * 0.5f, 0f, Mathf.Sin(a0) * 0.5f));
            v.Add(new Vector3(0f, 1f, 0f));
            v.Add(new Vector3(Mathf.Cos(a1) * 0.5f, 0f, Mathf.Sin(a1) * 0.5f));
            tris.AddRange(new[] { k, k + 1, k + 2 }); // düz gölgeli yüzler (low-poly)
        }
        var mesh = new Mesh { name = "HubCone" };
        mesh.SetVertices(v);
        mesh.SetTriangles(tris, 0);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        EnsureFolder("Assets/_Project/Art/Models");
        AssetDatabase.CreateAsset(mesh, ConePath);
        return mesh;
    }

    // ================= Arayüz ve geçiş =================

    static void BuildUI(List<HubRoom> rooms)
    {
        var panel = AssetDatabase.LoadAssetAtPath<PanelSettings>(UiDir + "/TaskPanelSettings.asset");
        if (panel == null) Debug.LogWarning("TaskPanelSettings bulunamadı: önce 'Task sahnesini kur' çalıştırılmalı.");

        var go = new GameObject("HubUI");
        var doc = go.AddComponent<UIDocument>();
        doc.panelSettings = panel;
        doc.visualTreeAsset = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(UiDir + "/Hub.uxml");
        HubScreen hub = go.AddComponent<HubScreen>();
        var so = new SerializedObject(hub);
        var chapters = new List<ChapterData>();
        for (int i = 1; i <= 4; i++)
        {
            var c = AssetDatabase.LoadAssetAtPath<ChapterData>($"Assets/_Project/Data/Chapters/Chapter{i}.asset");
            if (c != null) chapters.Add(c);
        }
        SetList(so.FindProperty("chapters"), chapters);
        SetList(so.FindProperty("rooms"), rooms);
        so.FindProperty("lockIcon").objectReferenceValue = LockTexture();
        so.ApplyModifiedPropertiesWithoutUndo();

        new GameObject("EventSystem",
            typeof(UnityEngine.EventSystems.EventSystem),
            typeof(UnityEngine.InputSystem.UI.InputSystemUIInputModule));
    }

    static Texture2D LockTexture()
    {
        string path = UiDir + "/lock.png";
        if (AssetImporter.GetAtPath(path) is TextureImporter ti)
        {
            bool dirty = ti.mipmapEnabled || !ti.alphaIsTransparency || ti.maxTextureSize != 256;
            ti.mipmapEnabled = false;
            ti.alphaIsTransparency = true;
            ti.maxTextureSize = 256;
            if (dirty) ti.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }

    // Sahne geçiş perdesi: kendi panelinde (her şeyin üstünde), sahneler arasında yaşayan prefab.
    static void EnsureTransitionPrefab()
    {
        EnsureFolder(ResDir);
        string panelPath = ResDir + "/TransitionPanelSettings.asset";
        var panel = AssetDatabase.LoadAssetAtPath<PanelSettings>(panelPath);
        if (panel == null)
        {
            panel = ScriptableObject.CreateInstance<PanelSettings>();
            AssetDatabase.CreateAsset(panel, panelPath);
        }
        panel.themeStyleSheet = AssetDatabase.LoadAssetAtPath<ThemeStyleSheet>(UiDir + "/DefaultRuntimeTheme.tss");
        panel.scaleMode = PanelScaleMode.ScaleWithScreenSize;
        panel.referenceResolution = new Vector2Int(1920, 1080);
        panel.screenMatchMode = PanelScreenMatchMode.MatchWidthOrHeight;
        panel.match = 0.5f;
        panel.sortingOrder = 100;
        EditorUtility.SetDirty(panel);

        var go = new GameObject("SceneTransition");
        go.AddComponent<UIDocument>().panelSettings = panel;
        var st = go.AddComponent<SceneTransition>();
        var so = new SerializedObject(st);
        so.FindProperty("titleFont").objectReferenceValue = AssetDatabase.LoadAssetAtPath<FontAsset>("Assets/_Project/Fonts/LuckiestGuy-Regular SDF.asset");
        so.FindProperty("bodyFont").objectReferenceValue = AssetDatabase.LoadAssetAtPath<FontAsset>("Assets/_Project/Fonts/Nunito-Bold SDF.asset");
        so.ApplyModifiedPropertiesWithoutUndo();
        PrefabUtility.SaveAsPrefabAsset(go, ResDir + "/SceneTransition.prefab");
        Object.DestroyImmediate(go);
    }

    // Hub ilk sırada (oyun buradan açılır), Task ikinci.
    public static void SetBuildOrder()
    {
        var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        scenes.RemoveAll(s => s.path == ScenePath || s.path == TaskScenePath);
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(TaskScenePath) != null) scenes.Insert(0, new EditorBuildSettingsScene(TaskScenePath, true));
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) != null) scenes.Insert(0, new EditorBuildSettingsScene(ScenePath, true));
        EditorBuildSettings.scenes = scenes.ToArray();
    }

    // ================= Materyaller =================

    static Dictionary<string, Material> Materials()
    {
        EnsureFolder(MatDir);
        var d = new Dictionary<string, Material>
        {
            { "Grass", Mat("Grass", Hex(0x9CAE62)) },        // soluk zeytin: oyuncakların yeşiliyle karışmasın
            { "GrassDark", Mat("GrassDark", Hex(0x86994F)) },
            { "Soil", Mat("Soil", Hex(0x8A6A42)) },
            { "Road", Mat("Road", Hex(0xD9C49A)) },
            { "Stone", Mat("Stone", Hex(0xC9BFAE)) },
            { "Floor", Mat("Floor", Hex(0xD8B485)) },
            { "Wall", Mat("Wall", Hex(0xF3E3C6)) },
            { "WallLow", Mat("WallLow", Hex(0xE3CFA8)) },
            { "Table", Mat("Table", Hex(0xC99A63)) },
            { "Crate", Mat("Crate", Hex(0xE6C592)) },
            { "Belt", Mat("Belt", Hex(0x4F4740)) },
            { "White", Mat("White", Hex(0xF4F0E8)) },
            { "Sage", Mat("Sage", Hex(0x86A382)) },
            { "Navy", Mat("Navy", Hex(0x4F6491)) },
            { "Metal", Mat("Metal", Hex(0xAEAAA1)) },
            { "Carton", Mat("Carton", Hex(0xC9A36B)) },
            { "Dark", Mat("Dark", Hex(0x5D5248)) },
            { "Trunk", Mat("Trunk", Hex(0x7A5229)) },
            { "Leaf", Mat("Leaf", Hex(0x86A35A)) },
            { "LeafDark", Mat("LeafDark", Hex(0x5F7D42)) },
            { "Locked", Mat("Locked", Hex(0xB9B3A8)) },
            { "BulbOff", Mat("BulbOff", Hex(0x8F887D)) },
            { "WindowOff", Mat("WindowOff", Hex(0x9C958A)) },
            { "BulbOn", Glow("BulbOn", Hex(0xFFD65C), 2.2f) },
            { "WindowOn", Glow("WindowOn", Hex(0xFFE39A), 1.2f) },
            { "Select", Glow("Select", Hex(0x4A86E8), 1.3f) },
        };
        return d;
    }

    static Color Hex(int rgb) => new(((rgb >> 16) & 255) / 255f, ((rgb >> 8) & 255) / 255f, (rgb & 255) / 255f);

    static Material Mat(string name, Color color)
    {
        string path = $"{MatDir}/Hub_{name}.mat";
        var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat == null)
        {
            mat = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"));
            AssetDatabase.CreateAsset(mat, path);
        }
        if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
        if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", 0.15f);
        mat.color = color;
        EditorUtility.SetDirty(mat);
        return mat;
    }

    // Kendi ışığı olan (emissive) materyal: lamba ve pencere. Bloom hafifçe parlatır.
    static Material Glow(string name, Color color, float intensity)
    {
        Material mat = Mat(name, color);
        mat.EnableKeyword("_EMISSION");
        mat.SetColor("_EmissionColor", color * intensity);
        mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
        EditorUtility.SetDirty(mat);
        return mat;
    }

    // Seçili odanın kenar çizgisi (outline): odanın dört duvarının üst kenarında parlak ince şerit, odanın kendi
    // şeklini izler (yüksek dış duvarlar, alçak bölmeler); yükseklik değişen köşelerde dikey şerit. Bloom hafifçe parlatır.
    static GameObject SelectFrame(Transform room, Material mat, float hx, float hz, bool curbX, bool curbZ)
    {
        var f = new GameObject("SelectFrame").transform;
        f.SetParent(room, false);
        const float T = 0.06f;              // şeridin kalınlığı
        float w = WallT + 0.05f;            // duvardan biraz geniş
        float h = RoomSize / 2f;
        const float CurbH = 0.2f;
        // Her kenarın duvar merkezi ve üst yüksekliği. Eksi kenarlar: bina kenarında bordür, içeride komşunun alçak bölmesi.
        float xP = h - WallT / 2f, xM = curbX ? -h + WallT / 2f : -h - WallT / 2f;
        float zP = h - WallT / 2f, zM = curbZ ? -h + WallT / 2f : -h - WallT / 2f;
        float yXP = hx, yZP = hz, yXM = curbX ? CurbH : LowWallH, yZM = curbZ ? CurbH : LowWallH;

        void Edge(string n, Vector3 c, Vector3 size) => Box(n, f, c, size, mat);
        float lenZ = zP - zM + w, lenX = xP - xM + w;
        Edge("EdgeX+", new Vector3(xP, FloorTop + yXP + T / 2f, (zP + zM) / 2f), new Vector3(w, T, lenZ));
        Edge("EdgeX-", new Vector3(xM, FloorTop + yXM + T / 2f, (zP + zM) / 2f), new Vector3(w, T, lenZ));
        Edge("EdgeZ+", new Vector3((xP + xM) / 2f, FloorTop + yZP + T / 2f, zP), new Vector3(lenX, T, w));
        Edge("EdgeZ-", new Vector3((xP + xM) / 2f, FloorTop + yZM + T / 2f, zM), new Vector3(lenX, T, w));

        // Köşede iki kenarın yüksekliği farklıysa aradaki dikey şerit (yüksek duvarın ucu boyunca).
        void Corner(float x, float z, float ya, float yb)
        {
            if (Mathf.Abs(ya - yb) < 0.01f) return;
            float lo = Mathf.Min(ya, yb), hi = Mathf.Max(ya, yb);
            Edge("Post", new Vector3(x, FloorTop + (lo + hi) / 2f + T / 2f, z), new Vector3(w, hi - lo + T, w));
        }
        Corner(xP, zP, yXP, yZP);
        Corner(xP, zM, yXP, yZM);
        Corner(xM, zP, yXM, yZP);
        Corner(xM, zM, yXM, yZM);

        foreach (Renderer r in f.GetComponentsInChildren<Renderer>()) r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        f.gameObject.SetActive(false);
        return f.gameObject;
    }

    // ================= Yardımcılar =================

    static GameObject Box(string name, Transform parent, Vector3 localPos, Vector3 scale, Material mat) =>
        Prim(PrimitiveType.Cube, name, parent, localPos, scale, mat);

    static GameObject Cyl(string name, Transform parent, Vector3 localPos, Vector3 scale, Material mat) =>
        Prim(PrimitiveType.Cylinder, name, parent, localPos, scale, mat);

    static GameObject Sphere(string name, Transform parent, Vector3 localPos, Vector3 scale, Material mat) =>
        Prim(PrimitiveType.Sphere, name, parent, localPos, scale, mat);

    static GameObject Prim(PrimitiveType type, string name, Transform parent, Vector3 localPos, Vector3 scale, Material mat)
    {
        GameObject go = GameObject.CreatePrimitive(type);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        go.transform.localScale = scale;
        go.GetComponent<Renderer>().sharedMaterial = mat;
        return go;
    }

    static Transform Point(string name, Transform parent, Vector3 localPos)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        return go.transform;
    }

    static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = System.IO.Path.GetDirectoryName(path).Replace('\\', '/');
        EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, System.IO.Path.GetFileName(path));
    }
}
#endif

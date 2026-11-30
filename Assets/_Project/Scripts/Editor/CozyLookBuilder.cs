#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// <summary>
/// Task sahnesine cozy görünümü kurar (Docs/VisualDirection.md, öncelik 1-4).
/// Menüsü yok; "Bant Ustası > Task sahnesini kur" bunu en sonda çağırır.
///
/// Yaptıkları:
/// 1. Sıcak ışık: tek gölgeli güneş (alçak, ~3200 K), ılık düz ortam ışığı, sıcak bej arka plan,
///    1 gölgesiz sarı Point Light + emissive ampul.
/// 2. Post-processing: tek global Volume (Color Adjustments, Bloom, Vignette, Gaussian DoF).
/// 3. Oda kabuğu: kalın ahşap zemin plakası, iki krem duvar, pencere boşluğu.
/// 4. Palet: mevcut materyallerin renklerini günceller.
/// Ayrıca PC / Mobile RP asset'lerini WebGL kısıtlarına göre ayarlar.
///
/// Fabrika objelerine (bant, masa, makineler, kutular) dokunmaz. Tekrar çalıştırılabilir:
/// önceki "CozyRoom", "CozyLighting", "CozyVolume" objelerini silip yeniden kurar.
/// Önce "Task sahnesini kur (Katman 1)" çalıştırılmış olmalı.
/// </summary>
public static class CozyLookBuilder
{
    const string ScenePath = "Assets/_Project/Scenes/Task.unity";
    const string MaterialDir = "Assets/_Project/Art/Materials";
    const string ProfilePath = "Assets/_Project/Art/CozyVolumeProfile.asset";

    // Oda ölçüleri (dünya birimi). Oyun alanı x: -7..4.2, z: -3.7..3.7
    const float RoomMinX = -8.5f, RoomMaxX = 5.5f;
    const float RoomMinZ = -5f, RoomMaxZ = 5f;
    const float SlabThickness = 0.6f;
    const float WallHeight = 5f;
    const float WallThickness = 0.3f;

    // ---- Palet ----
    public static readonly Color Background = new Color(0.93f, 0.86f, 0.74f);  // sıcak bej
    public static readonly Color Ambient = new Color(0.50f, 0.42f, 0.34f);     // ılık kahverengimsi
    public static readonly Color SunColor = new Color(1.00f, 0.76f, 0.52f);    // ~3200 K
    public static readonly Color LampColor = new Color(1.00f, 0.82f, 0.50f);

        public static void Build()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) == null)
        {
            EditorUtility.DisplayDialog("Bant Ustası", "Önce 'Task sahnesini kur (Katman 1)' menüsünü çalıştır.", "Tamam");
            return;
        }

        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

        foreach (string n in new[] { "CozyRoom", "CozyLighting", "CozyVolume" })
        {
            GameObject old = GameObject.Find(n);
            if (old != null) Object.DestroyImmediate(old);
        }

        var mats = ApplyPalette();
        SetupLighting(mats);
        SetupVolume();
        BuildRoom(mats);
        ConfigureRenderAssets();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        Debug.Log("Cozy görünüm kuruldu. Play'e basmadan Game görünümünde kontrol edebilirsin.");
    }

    // ================= 4. Palet =================

    struct Mats { public Material Floor, Wall, WindowFrame, LampBulb; }

    static Mats ApplyPalette()
    {
        // Mevcut materyaller (TaskSceneBuilder ile aynı isimler)
        SetColor("Toy_White", new Color(0.95f, 0.93f, 0.89f));
        SetColor("Toy_Red", new Color(0.88f, 0.18f, 0.16f));
        SetColor("Toy_Green", new Color(0.16f, 0.74f, 0.32f));
        SetColor("Toy_Blue", new Color(0.13f, 0.40f, 0.92f));
        SetColor("Raw_Plastic", new Color(0.90f, 0.88f, 0.83f));   // beyazımsı
        SetColor("Belt", new Color(0.30f, 0.27f, 0.25f));          // sıcak koyu gri
        SetColor("Machine", new Color(0.55f, 0.66f, 0.55f));       // adaçayı yeşili
        SetColor("Bin", new Color(0.86f, 0.72f, 0.52f));           // açık ahşap

        var m = new Mats
        {
            Floor = SetColor("Floor", new Color(0.78f, 0.64f, 0.46f)),        // bal rengi ahşap (sakin, oyuncaklardan soluk)
            Wall = SetColor("Wall", new Color(0.96f, 0.91f, 0.80f)),          // sıcak krem
            WindowFrame = SetColor("WindowFrame", new Color(0.20f, 0.27f, 0.42f)), // lacivert
            LampBulb = SetColor("LampBulb", LampColor),
        };
        foreach (var mat in new[] { m.Floor, m.Wall, m.WindowFrame }) SetSmoothness(mat, 0.15f);

        m.LampBulb.EnableKeyword("_EMISSION");
        m.LampBulb.SetColor("_EmissionColor", LampColor * 2.5f); // Bloom eşiğini aşsın
        m.LampBulb.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
        EditorUtility.SetDirty(m.LampBulb);
        return m;
    }

    static Material SetColor(string name, Color color)
    {
        string path = $"{MaterialDir}/{name}.mat";
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat == null)
        {
            mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(mat, path);
        }
        if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
        mat.color = color;
        SetSmoothness(mat, 0.25f);
        EditorUtility.SetDirty(mat);
        return mat;
    }

    static void SetSmoothness(Material mat, float s)
    {
        if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", s);
        EditorUtility.SetDirty(mat);
    }

    // ================= 1. Işık =================

    static void SetupLighting(Mats m)
    {
        var root = new GameObject("CozyLighting");

        // Varsayılan Directional Light'ı güneşe çevir (yoksa oluştur).
        Light sun = null;
        foreach (Light l in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
            if (l.type == LightType.Directional) { sun = l; break; }
        if (sun == null) sun = new GameObject("Sun").AddComponent<Light>();
        sun.gameObject.name = "Sun";
        sun.transform.SetParent(root.transform, true);
        sun.type = LightType.Directional;
        sun.color = SunColor;
        sun.intensity = 1.6f;
        sun.shadows = LightShadows.Soft;
        sun.shadowStrength = 0.75f;
        // URP varsayılan bias değerleri ince parçalarda gölgeyi objeden koparıyor (peter-panning).
        // Daha düşük bias ile gölge, kaydın dibine yapışık kalır.
        var sunData = sun.GetUniversalAdditionalLightData();
        sunData.usePipelineSettings = false;
        sun.shadowBias = 0.2f;
        sun.shadowNormalBias = 0.3f;
        // Pencere arka duvarda (z+). Güneş pencereden alçak açıyla, biraz yandan girer.
        sun.transform.rotation = Quaternion.Euler(32f, 200f, 0f);

        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = Ambient;
        RenderSettings.skybox = null;
        RenderSettings.fog = false;

        Camera cam = Camera.main;
        if (cam != null)
        {
            // Kamerayı oyun alanına odakla ve yaklaştır. Ortografik olduğu için mesafe görüntüyü
            // değiştirmez; ama yakın kamera, gölge mesafesi (20) içinde tüm odayı tutar.
            Vector3 focus = new Vector3(-1.4f, 0f, 0f);
            Quaternion rot = Quaternion.Euler(30f, 45f, 0f);
            cam.orthographic = true;
            cam.orthographicSize = 4.6f;
            cam.nearClipPlane = 0.3f;
            cam.farClipPlane = 40f;
            cam.transform.SetPositionAndRotation(focus - rot * Vector3.forward * 11f, rot);
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Background;
            var data = cam.GetUniversalAdditionalCameraData();
            data.renderPostProcessing = true;
            data.antialiasing = AntialiasingMode.None; // MSAA RP asset'ten
        }

        // Gölgesiz sıcak lamba: sol duvarın yanında, oyun alanının kenarında.
        var lampGo = new GameObject("Lamp");
        lampGo.transform.SetParent(root.transform, false);
        lampGo.transform.position = new Vector3(RoomMaxX - 0.6f, 3.2f, -3.5f);
        Light lamp = lampGo.AddComponent<Light>();
        lamp.type = LightType.Point;
        lamp.color = LampColor;
        lamp.intensity = 2.5f;
        lamp.range = 6f;
        lamp.shadows = LightShadows.None;

        GameObject bulb = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        bulb.name = "LampBulb";
        Object.DestroyImmediate(bulb.GetComponent<Collider>());
        bulb.transform.SetParent(lampGo.transform, false);
        bulb.transform.localScale = Vector3.one * 0.35f;
        var r = bulb.GetComponent<MeshRenderer>();
        r.sharedMaterial = m.LampBulb;
        r.shadowCastingMode = ShadowCastingMode.Off;
    }

    // ================= 2. Post-processing =================

    static void SetupVolume()
    {
        VolumeProfile profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(ProfilePath);
        if (profile == null)
        {
            profile = ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(profile, ProfilePath);
        }
        // Eski bileşenleri temizle (tekrar çalıştırılabilirlik)
        foreach (var c in profile.components.ToArray()) Object.DestroyImmediate(c, true);
        profile.components.Clear();

        var color = Add<ColorAdjustments>(profile);
        color.colorFilter.Override(new Color(1f, 0.95f, 0.88f));
        color.saturation.Override(12f);
        color.contrast.Override(5f);

        var bloom = Add<Bloom>(profile);
        bloom.intensity.Override(0.35f);
        bloom.threshold.Override(1.0f);
        bloom.scatter.Override(0.6f);
        bloom.highQualityFiltering.Override(false);

        var vignette = Add<Vignette>(profile);
        vignette.intensity.Override(0.25f);
        vignette.smoothness.Override(0.5f);
        vignette.color.Override(new Color(0.25f, 0.15f, 0.08f));

        // Kamera merkezden ~17 birim uzakta; uzak duvar ve köşeler hafif bulanık.
        var dof = Add<DepthOfField>(profile);
        dof.mode.Override(DepthOfFieldMode.Gaussian);
        dof.gaussianStart.Override(21f);
        dof.gaussianEnd.Override(32f);
        dof.gaussianMaxRadius.Override(0.8f);
        dof.highQualitySampling.Override(false);

        EditorUtility.SetDirty(profile);

        var go = new GameObject("CozyVolume");
        Volume v = go.AddComponent<Volume>();
        v.isGlobal = true;
        v.priority = 0;
        v.sharedProfile = profile;
    }

    static T Add<T>(VolumeProfile profile) where T : VolumeComponent
    {
        T c = profile.Add<T>(true);
        c.name = typeof(T).Name;
        AssetDatabase.AddObjectToAsset(c, profile);
        return c;
    }

    // ================= 3. Oda kabuğu =================

    static void BuildRoom(Mats m)
    {
        var root = new GameObject("CozyRoom");
        float sizeX = RoomMaxX - RoomMinX, sizeZ = RoomMaxZ - RoomMinZ;
        float cx = (RoomMinX + RoomMaxX) * 0.5f, cz = (RoomMinZ + RoomMaxZ) * 0.5f;

        // Eski geniş zemin düzlemini odaya sığdır (TaskSceneBuilder'daki "Floor").
        GameObject floor = GameObject.Find("Floor");
        if (floor != null)
        {
            floor.transform.position = new Vector3(cx, 0f, cz);
            floor.transform.localScale = new Vector3(sizeX / 10f, 1f, sizeZ / 10f);
            floor.GetComponent<Renderer>().sharedMaterial = m.Floor;
        }

        // Kalınlığı görünen zemin plakası (üstü y=0'da, düzlemle çakışmasın diye çok az altta).
        Box("FloorSlab", root, new Vector3(cx, -SlabThickness * 0.5f - 0.005f, cz),
            new Vector3(sizeX, SlabThickness, sizeZ), m.Floor, true);

        // Kameraya göre arka iki duvar: x+ (sağ arka) ve z+ (sol arka, pencereli).
        float wallY = WallHeight * 0.5f - SlabThickness;
        float h = WallHeight + 0;
        Box("Wall_Right", root, new Vector3(RoomMaxX + WallThickness * 0.5f, wallY, cz),
            new Vector3(WallThickness, h, sizeZ + WallThickness * 2f), m.Wall, false);

        // Pencereli duvar: boşluk etrafında 4 parça.
        float wz = RoomMaxZ + WallThickness * 0.5f;
        float bottom = -SlabThickness, top = WallHeight - SlabThickness;
        float winMinX = -2.5f, winMaxX = 2.5f, winMinY = 1.4f, winMaxY = 3.8f;
        float leftEdge = RoomMinX, rightEdge = RoomMaxX + WallThickness;

        WallPiece(root, "Wall_Back_Left", leftEdge, winMinX, bottom, top, wz, m.Wall);
        WallPiece(root, "Wall_Back_Right", winMaxX, rightEdge, bottom, top, wz, m.Wall);
        WallPiece(root, "Wall_Back_Below", winMinX, winMaxX, bottom, winMinY, wz, m.Wall);
        WallPiece(root, "Wall_Back_Above", winMinX, winMaxX, winMaxY, top, wz, m.Wall);

        // Pencere kayıtları: gölgeleri yerde ışık şeritleri oluşturur.
        float fx = (winMinX + winMaxX) * 0.5f, fy = (winMinY + winMaxY) * 0.5f;
        // Kayıtlar denizlik ve duvarlara 0.15 gömülür: temas noktasında gölge kopukluğu (ışık sızması) olmaz.
        float ft = 0.12f;
        Box("Window_Mullion_V", root, new Vector3(fx, fy, wz), new Vector3(ft, winMaxY - winMinY + 0.3f, ft), m.WindowFrame, true);
        Box("Window_Mullion_H", root, new Vector3(fx, fy, wz), new Vector3(winMaxX - winMinX + 0.3f, ft, ft), m.WindowFrame, true);
        // Denizlik üstü duvar boşluğunun tabanından 0.06 yukarıda: aynı düzlemde iki yüzey olursa
        // z-fighting (titreşen, testere dişli şerit) oluşur.
        Box("Window_Sill", root, new Vector3(fx, winMinY + 0.01f, wz - 0.15f), new Vector3(winMaxX - winMinX + 0.3f, 0.1f, WallThickness + 0.3f), m.WindowFrame, true);
    }

    static void WallPiece(GameObject root, string name, float x0, float x1, float y0, float y1, float z, Material mat)
    {
        Box(name, root, new Vector3((x0 + x1) * 0.5f, (y0 + y1) * 0.5f, z),
            new Vector3(x1 - x0, y1 - y0, WallThickness), mat, true);
    }

    static GameObject Box(string name, GameObject parent, Vector3 pos, Vector3 scale, Material mat, bool castShadows)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        Object.DestroyImmediate(go.GetComponent<Collider>());
        go.transform.SetParent(parent.transform, false);
        go.transform.position = pos;
        go.transform.localScale = scale;
        go.isStatic = true;
        var r = go.GetComponent<MeshRenderer>();
        r.sharedMaterial = mat;
        r.shadowCastingMode = castShadows ? ShadowCastingMode.On : ShadowCastingMode.Off;
        return go;
    }

    // ================= WebGL kalite ayarları =================

    static void ConfigureRenderAssets()
    {
        SetRp("Assets/Settings/PC_RPAsset.asset", msaa: 4, scale: 1f, shadowRes: 2048, cascades: 1, distance: 20f, soft: true);
        SetRp("Assets/Settings/Mobile_RPAsset.asset", msaa: 2, scale: 0.8f, shadowRes: 1024, cascades: 1, distance: 20f, soft: false);
    }

    static void SetRp(string path, int msaa, float scale, int shadowRes, int cascades, float distance, bool soft)
    {
        var asset = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(path);
        if (asset == null) { Debug.LogWarning("RP asset bulunamadı: " + path); return; }
        var so = new SerializedObject(asset);
        void I(string p, int v) { var sp = so.FindProperty(p); if (sp != null) sp.intValue = v; else Debug.LogWarning(p + " yok"); }
        void F(string p, float v) { var sp = so.FindProperty(p); if (sp != null) sp.floatValue = v; else Debug.LogWarning(p + " yok"); }
        void B(string p, bool v) { var sp = so.FindProperty(p); if (sp != null) sp.boolValue = v; else Debug.LogWarning(p + " yok"); }

        B("m_SupportsHDR", true);
        I("m_MSAA", msaa);
        F("m_RenderScale", scale);
        I("m_MainLightShadowmapResolution", shadowRes);
        I("m_ShadowCascadeCount", cascades);
        F("m_ShadowDistance", distance);
        B("m_SoftShadowsSupported", soft);
        B("m_AdditionalLightShadowsSupported", false); // Point Light'lar gölgesiz
        so.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(asset);
    }
}
#endif

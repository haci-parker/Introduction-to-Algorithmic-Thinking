#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

/// <summary>
/// Açık sahnenin ana kamerasını doğrudan bir PNG'ye çizer (Logs/scene-capture.png).
/// Unity odakta olmasa da çalışır; arayüz (UI Toolkit) görüntüye girmez, yalnızca 3D sahne.
/// Menü: Bant Ustası > Araçlar > Kamera görüntüsü al
/// </summary>
public static class CameraCapture
{
    public const string DefaultPath = "Logs/scene-capture.png";

    [MenuItem("Bant Ustası/Araçlar/Kamera görüntüsü al", false, 110)]
    public static void CaptureMain()
    {
        Camera cam = Camera.main;
        if (cam == null) { Debug.LogWarning("Sahnede ana kamera yok."); return; }
        RenderToPng(cam, DefaultPath, 1920, 1080);
        Debug.Log("Kamera görüntüsü: " + DefaultPath);
    }

    /// <summary>Oyuncak prefab'ını her tür ve renkte yan yana dizip Logs/toys-capture.png'ye çizer.</summary>
    [MenuItem("Bant Ustası/Araçlar/Oyuncak görüntüsü al", false, 111)]
    public static void CaptureToys()
    {
        if (!UnityEditor.SceneManagement.EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        string previous = UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene().path;
        var prefab = AssetDatabase.LoadAssetAtPath<Toy>("Assets/_Project/Prefabs/Toys/Toy.prefab");
        if (prefab == null) { Debug.LogWarning("Toy.prefab yok. Önce sahneyi kur."); return; }

        UnityEditor.SceneManagement.EditorSceneManager.NewScene(
            UnityEditor.SceneManagement.NewSceneSetup.EmptyScene, UnityEditor.SceneManagement.NewSceneMode.Single);
        var sun = new GameObject("Sun").AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.color = CozyLookBuilder.SunColor;
        sun.intensity = 1.5f;
        sun.shadows = LightShadows.Soft;
        sun.transform.rotation = Quaternion.Euler(40f, 150f, 0f);
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = CozyLookBuilder.Ambient;

        var specs = new[]
        {
            ToySpec.Raw,
            new ToySpec(ToyType.Car, ToyColor.White), new ToySpec(ToyType.Car, ToyColor.Red),
            new ToySpec(ToyType.Duck, ToyColor.Green), new ToySpec(ToyType.Duck, ToyColor.Blue),
            new ToySpec(ToyType.Ball, ToyColor.Red),
        };
        for (int i = 0; i < specs.Length; i++)
        {
            var toy = (Toy)PrefabUtility.InstantiatePrefab(prefab);
            toy.transform.position = new Vector3(i * 1.1f, 0.4f, 0f);
            toy.Setup(specs[i]);
        }
        var floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
        floor.transform.position = new Vector3((specs.Length - 1) * 0.55f, -0.05f, 0f);
        floor.transform.localScale = new Vector3(specs.Length * 1.2f, 0.1f, 3f);
        floor.GetComponent<Renderer>().sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Art/Materials/Floor.mat");

        var cam = new GameObject("Cam").AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 1.4f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = CozyLookBuilder.Background;
        cam.transform.rotation = Quaternion.Euler(30f, -20f, 0f);
        cam.transform.position = floor.transform.position + new Vector3(0f, 0.4f, 0f) - cam.transform.forward * 10f;
        RenderToPng(cam, "Logs/toys-capture.png", 1800, 700);
        Debug.Log("Oyuncak görüntüsü: Logs/toys-capture.png");

        if (!string.IsNullOrEmpty(previous)) UnityEditor.SceneManagement.EditorSceneManager.OpenScene(previous);
    }

    public static void RenderToPng(Camera cam, string path, int w, int h)
    {
        bool async = ShaderUtil.allowAsyncCompilation;
        ShaderUtil.allowAsyncCompilation = false; // derlenmemiş shader camgöbeği görünmesin
        var rt = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32) { antiAliasing = 4 };
        RenderTexture prevTarget = cam.targetTexture;
        cam.targetTexture = rt;
        cam.aspect = (float)w / h;
        cam.Render();
        var prev = RenderTexture.active;
        RenderTexture.active = rt;
        var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
        tex.Apply();
        RenderTexture.active = prev;
        cam.targetTexture = prevTarget;
        cam.ResetAspect();
        System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(path));
        System.IO.File.WriteAllBytes(path, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
        rt.Release();
        Object.DestroyImmediate(rt);
        ShaderUtil.allowAsyncCompilation = async;
    }
}
#endif

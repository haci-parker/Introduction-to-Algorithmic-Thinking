using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TextCore.Text;
using UnityEngine.UIElements;

/// <summary>
/// Sahneler arası "iris" geçişi (Docs/UI.md "Geçişler"): ekran koyu bir perdeyle kapanır, perdedeki
/// daire delik bir noktanın üstünde küçülerek kaybolur; ortada oda adının yazdığı kart belirir,
/// yeni sahne arkada yüklenir, sonra delik başka bir noktadan büyüyerek açılır.
///
/// Sahnede durmaz: ilk çağrıda Resources/SceneTransition prefab'ından kurulur ve sahne değişse de kalır
/// (prefab'ı "Bant Ustası > Hub sahnesini kur" üretir). Prefab yoksa sahne doğrudan yüklenir.
/// Perde, Painter2D ile çizilen tek bir dikdörtgen eksi daire: tam ekran efekt yok, WebGL'de ucuz.
/// </summary>
[RequireComponent(typeof(UIDocument))]
public class SceneTransition : MonoBehaviour
{
    [SerializeField] FontAsset titleFont;
    [SerializeField] FontAsset bodyFont;
    [SerializeField] Color curtain = new(0.23f, 0.17f, 0.125f);
    [SerializeField] float closeSeconds = 0.36f;
    [SerializeField] float openSeconds = 0.42f;
    [SerializeField] float minHoldSeconds = 0.3f;

    static SceneTransition instance;

    /// <summary>Geçiş sürerken true: sahneler bu sırada tıklamaları yok saymalı.</summary>
    public static bool Busy { get; private set; }

    VisualElement iris, plate;
    Label topLabel, titleLabel;
    Vector2 center;
    float radius = -1f; // < 0: perde yok

    static SceneTransition Get()
    {
        if (instance != null) return instance;
        var prefab = Resources.Load<GameObject>("SceneTransition");
        if (prefab == null) return null;
        GameObject go = Instantiate(prefab);
        go.name = "SceneTransition";
        DontDestroyOnLoad(go);
        instance = go.GetComponent<SceneTransition>();
        return instance;
    }

    void OnEnable()
    {
        VisualElement root = GetComponent<UIDocument>().rootVisualElement;
        root.pickingMode = PickingMode.Ignore;
        root.style.flexGrow = 1;

        iris = new VisualElement { pickingMode = PickingMode.Ignore };
        iris.style.position = Position.Absolute;
        iris.style.left = 0; iris.style.top = 0; iris.style.right = 0; iris.style.bottom = 0;
        iris.generateVisualContent += DrawCurtain;
        root.Add(iris);

        // Ortadaki kart: koyu zemin, sarı çerçeve; üstte küçük satır, altta oda adı.
        var holder = new VisualElement { pickingMode = PickingMode.Ignore };
        holder.style.position = Position.Absolute;
        holder.style.left = 0; holder.style.top = 0; holder.style.right = 0; holder.style.bottom = 0;
        holder.style.alignItems = Align.Center;
        holder.style.justifyContent = Justify.Center;
        root.Add(holder);

        plate = new VisualElement { pickingMode = PickingMode.Ignore };
        plate.style.backgroundColor = curtain;
        plate.style.borderTopWidth = plate.style.borderBottomWidth = plate.style.borderLeftWidth = plate.style.borderRightWidth = 4;
        Color yellow = new(0.95f, 0.76f, 0.31f);
        plate.style.borderTopColor = plate.style.borderBottomColor = plate.style.borderLeftColor = plate.style.borderRightColor = yellow;
        SetRadius(plate, 24);
        plate.style.paddingTop = plate.style.paddingBottom = 22;
        plate.style.paddingLeft = plate.style.paddingRight = 48;
        plate.style.alignItems = Align.Center;
        plate.style.opacity = 0;
        plate.style.transitionProperty = new StyleList<StylePropertyName>(new System.Collections.Generic.List<StylePropertyName> { "opacity" });
        plate.style.transitionDuration = new StyleList<TimeValue>(new System.Collections.Generic.List<TimeValue> { new(0.16f) });

        topLabel = new Label { pickingMode = PickingMode.Ignore };
        topLabel.style.color = yellow;
        topLabel.style.fontSize = 24;
        if (bodyFont != null) topLabel.style.unityFontDefinition = FontDefinition.FromSDFFont(bodyFont);
        titleLabel = new Label { pickingMode = PickingMode.Ignore };
        titleLabel.style.color = new Color(0.99f, 0.96f, 0.89f);
        titleLabel.style.fontSize = 58;
        titleLabel.style.marginTop = 6;
        if (titleFont != null) titleLabel.style.unityFontDefinition = FontDefinition.FromSDFFont(titleFont);
        plate.Add(topLabel);
        plate.Add(titleLabel);
        holder.Add(plate);
    }

    static void SetRadius(VisualElement e, float r)
    {
        e.style.borderTopLeftRadius = e.style.borderTopRightRadius = r;
        e.style.borderBottomLeftRadius = e.style.borderBottomRightRadius = r;
    }

    /// <summary>
    /// Sahne değiştir. closeAt ve openAt ekran içinde 0-1 (sol alt 0,0; Camera viewport ile aynı).
    /// top ve title perdedeki kartta yazar (Luckiest Guy büyük harf çizer).
    /// </summary>
    public static void Go(string scene, Vector2 closeAt, string top, string title, Vector2 openAt)
    {
        if (Busy) return;
        SceneTransition t = Get();
        if (t == null) { SceneManager.LoadScene(scene); return; }
        t.StartCoroutine(t.Run(scene, closeAt, top, title, openAt));
    }

    IEnumerator Run(string scene, Vector2 closeAt, string top, string title, Vector2 openAt)
    {
        Busy = true;
        iris.pickingMode = PickingMode.Position; // geçişte tıklamalar alttaki sahneye gitmesin

        yield return Animate(closeAt, 1f, 0f, closeSeconds);

        topLabel.text = TaskScreenUI.TrUpper(top);
        titleLabel.text = TaskScreenUI.TrUpper(title);
        plate.style.opacity = 1;
        float shown = Time.realtimeSinceStartup;

        AsyncOperation op = SceneManager.LoadSceneAsync(scene);
        while (!op.isDone) yield return null;
        // Kart okunacak kadar dursun; yeni sahnenin Start'ı da bu arada çalışsın.
        while (Time.realtimeSinceStartup - shown < minHoldSeconds) yield return null;

        plate.style.opacity = 0;
        yield return Animate(openAt, 0f, 1f, openSeconds);

        radius = -1f;
        iris.MarkDirtyRepaint();
        iris.pickingMode = PickingMode.Ignore;
        Busy = false;
    }

    // from / to: 1 = tam açık (bütün ekran görünür), 0 = kapalı.
    IEnumerator Animate(Vector2 at01, float from, float to, float seconds)
    {
        for (float t = 0f; ; t += Mathf.Min(Time.unscaledDeltaTime, 1f / 30f) / seconds)
        {
            float k = Mathf.Clamp01(t);
            float e = k < 0.5f ? 4f * k * k * k : 1f - Mathf.Pow(-2f * k + 2f, 3f) / 2f; // ease-in-out
            SetIris(at01, Mathf.Lerp(from, to, e));
            if (k >= 1f) yield break;
            yield return null;
        }
    }

    void SetIris(Vector2 at01, float open)
    {
        Rect r = iris.contentRect;
        center = new Vector2(at01.x * r.width, (1f - at01.y) * r.height);
        float far = 0f;
        foreach (var c in new[] { Vector2.zero, new Vector2(r.width, 0), new Vector2(0, r.height), new Vector2(r.width, r.height) })
            far = Mathf.Max(far, Vector2.Distance(center, c));
        radius = open * (far + 4f);
        iris.MarkDirtyRepaint();
    }

    void DrawCurtain(MeshGenerationContext ctx)
    {
        if (radius < 0f) return;
        Rect r = iris.contentRect;
        Painter2D p = ctx.painter2D;
        p.fillColor = curtain;
        p.BeginPath();
        p.MoveTo(new Vector2(0, 0));
        p.LineTo(new Vector2(r.width, 0));
        p.LineTo(new Vector2(r.width, r.height));
        p.LineTo(new Vector2(0, r.height));
        p.ClosePath();
        if (radius > 0.5f)
        {
            // Delik: aynı yola eklenen daire, tek-çift kuralıyla boş kalır.
            p.MoveTo(center + new Vector2(radius, 0));
            p.Arc(center, radius, 0f, 180f);
            p.Arc(center, radius, 180f, 360f);
            p.ClosePath();
        }
        p.Fill(FillRule.OddEven);
    }
}

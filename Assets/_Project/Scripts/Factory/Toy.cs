using UnityEngine;

/// <summary>Oyuncağın türü. None = henüz kalıba dökülmemiş ham plastik.</summary>
public enum ToyType { None, Car, Duck, Ball }

public enum ToyColor { White, Red, Green, Blue }

/// <summary>Bölüm 2'deki kalite kontrol için: sağlam ya da bozuk. (Lekeli kodda duruyor, görevlerde kullanılmıyor.)</summary>
public enum ToyCondition { Good, Stained, Broken }

/// <summary>Banda konacak bir malzemenin başlangıç hali (görev verisinden gelir).</summary>
[System.Serializable]
public struct ToySpec
{
    public ToyType type;
    public ToyColor color;
    public ToyCondition condition;

    public ToySpec(ToyType type, ToyColor color, ToyCondition condition = ToyCondition.Good)
    {
        this.type = type; this.color = color; this.condition = condition;
    }

    public static ToySpec Raw => new ToySpec(ToyType.None, ToyColor.White);
}

/// <summary>
/// Bantta ilerleyen tek bir malzeme / oyuncak.
/// Ham plastik olarak başlar; kalıba dökülünce türü, boyanınca rengi değişir.
/// Her tür için ayrı bir görsel çocuk obje vardır; yalnızca geçerli olan açıktır.
/// </summary>
public class Toy : MonoBehaviour
{
    [Header("Durum")]
    public ToyType type = ToyType.None;
    public ToyColor color = ToyColor.White;
    public ToyCondition condition = ToyCondition.Good;
    public bool stamped;              // Bölüm 2: kalite onay damgası vuruldu

    [Header("Görseller")]
    [SerializeField] GameObject rawVisual;
    [SerializeField] GameObject carVisual;
    [SerializeField] GameObject duckVisual;
    [SerializeField] GameObject ballVisual;

    [Header("Materyaller")]
    [SerializeField] Material white;
    [SerializeField] Material red;
    [SerializeField] Material green;
    [SerializeField] Material blue;

    [Header("Renk sembolü (renk körlüğü için)")]
    [Tooltip("Oyuncağın üstündeki rozet: beyaz zemin + şekil. Kırmızı üçgen, yeşil daire, mavi kare.")]
    [SerializeField] GameObject symbolRoot;
    [SerializeField] GameObject symbolTriangle;
    [SerializeField] GameObject symbolCircle;
    [SerializeField] GameObject symbolSquare;

    /// <summary>Adı bu önekle başlayan parçalar boyanmaz (ör. arabanın lastikleri).</summary>
    public const string KeepColorPrefix = "wheel";

    public bool IsRaw => type == ToyType.None;

    /// <summary>Bir rengin oyuncak materyali (boya memesinin ucu da bunu alır).</summary>
    public Material ColorMaterial(ToyColor c) => c switch
    {
        ToyColor.Red => red,
        ToyColor.Green => green,
        ToyColor.Blue => blue,
        _ => white
    };

    void Awake() => Refresh();

    public void Setup(ToySpec spec)
    {
        type = spec.type;
        color = spec.color;
        condition = spec.condition;
        stamped = false;
        Refresh();
    }

    public void Mold(ToyType newType)
    {
        type = newType;
        color = ToyColor.White;
        Refresh();
    }

    public void Paint(ToyColor newColor)
    {
        color = newColor;
        if (condition == ToyCondition.Stained) condition = ToyCondition.Good; // boya lekeyi kapatır
        Refresh();
    }

    public void Stamp()
    {
        stamped = true;
        Refresh();
    }

    void Refresh()
    {
        if (rawVisual != null) rawVisual.SetActive(type == ToyType.None);
        if (carVisual != null) carVisual.SetActive(type == ToyType.Car);
        if (duckVisual != null) duckVisual.SetActive(type == ToyType.Duck);
        if (ballVisual != null) ballVisual.SetActive(type == ToyType.Ball);

        GameObject active = type switch
        {
            ToyType.Car => carVisual,
            ToyType.Duck => duckVisual,
            ToyType.Ball => ballVisual,
            _ => null
        };
        RefreshSymbol(active);
        RefreshMarks(active);
        if (active == null) return;

        // Görsel tek bir mesh de olabilir, alt parçalı bir model de (ör. ördek FBX'i): hepsi aynı renge boyanır.
        // Lastik gibi sabit renkli parçalar (adı "wheel" ile başlayanlar) hariç.
        Renderer[] renderers = active.GetComponentsInChildren<Renderer>(true);
        if (renderers.Length == 0) return;

        Material m = color switch
        {
            ToyColor.Red => red,
            ToyColor.Green => green,
            ToyColor.Blue => blue,
            _ => white
        };
        if (m == null) return;
        foreach (Renderer r in renderers)
        {
            if (r.name.StartsWith(KeepColorPrefix)) continue;
            var mats = r.sharedMaterials;
            for (int i = 0; i < mats.Length; i++) mats[i] = m;
            r.sharedMaterials = mats;
        }
    }

    // Boyalı oyuncağın üstünde rengin sembolü durur; ham ve boyasız oyuncakta sembol yok.
    void RefreshSymbol(GameObject active)
    {
        if (symbolRoot == null) return;
        GameObject shape = color switch
        {
            ToyColor.Red => symbolTriangle,
            ToyColor.Green => symbolCircle,
            ToyColor.Blue => symbolSquare,
            _ => null
        };
        bool show = active != null && shape != null;
        symbolRoot.SetActive(show);
        if (!show) return;
        if (symbolTriangle != null) symbolTriangle.SetActive(shape == symbolTriangle);
        if (symbolCircle != null) symbolCircle.SetActive(shape == symbolCircle);
        if (symbolSquare != null) symbolSquare.SetActive(shape == symbolSquare);

        // Rozet, görselin tepesinin hemen üstünde, ortada dursun.
        Renderer[] rs = active.GetComponentsInChildren<Renderer>();
        if (rs.Length == 0) return;
        Bounds b = rs[0].bounds;
        foreach (Renderer r in rs) b.Encapsulate(r.bounds);
        symbolRoot.transform.position = new Vector3(b.center.x, b.max.y + 0.03f, b.center.z);
    }

    // ---- Bölüm 2 işaretleri (gri kutu): damga ve çatlak ----
    // Prefab'a dokunmamak için ilk gerektiğinde kodla oluşturulur.
    GameObject stampMark, crackMark;

    void RefreshMarks(GameObject active)
    {
        bool showStamp = active != null && stamped;
        bool showCrack = active != null && condition == ToyCondition.Broken;
        if (!showStamp && !showCrack)
        {
            if (stampMark != null) stampMark.SetActive(false);
            if (crackMark != null) crackMark.SetActive(false);
            return;
        }

        Renderer[] rs = active.GetComponentsInChildren<Renderer>();
        if (rs.Length == 0) return;
        Bounds b = rs[0].bounds;
        foreach (Renderer r in rs) b.Encapsulate(r.bounds);

        if (showCrack && crackMark == null) crackMark = BuildCrack();
        if (crackMark != null)
        {
            crackMark.SetActive(showCrack);
            // Oyuncağın kameraya bakan yüzünde (-X, -Z tarafı), ortada.
            crackMark.transform.position = new Vector3(b.min.x - 0.01f, b.center.y, b.center.z);
        }

        if (showStamp && stampMark == null) stampMark = BuildStamp();
        if (stampMark != null)
        {
            stampMark.SetActive(showStamp);
            // Üstte, renk rozetinin yanında (rozet ortada durur).
            stampMark.transform.position = new Vector3(b.center.x, b.max.y + 0.02f, b.center.z - 0.22f);
        }
    }

    Material MarkMaterial(Color c)
    {
        Shader unlit = Shader.Find("Universal Render Pipeline/Unlit");
        var m = unlit != null ? new Material(unlit) : new Material(white);
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
        m.color = c;
        return m;
    }

    static GameObject Part(PrimitiveType type, string name, Transform parent, Vector3 localPos, Vector3 scale, Quaternion rot, Material m)
    {
        GameObject g = GameObject.CreatePrimitive(type);
        g.name = name;
        Destroy(g.GetComponent<Collider>());
        g.transform.SetParent(parent, false);
        g.transform.localPosition = localPos;
        g.transform.localRotation = rot;
        g.transform.localScale = scale;
        g.GetComponent<Renderer>().sharedMaterial = m;
        return g;
    }

    // Yeşil yuvarlak onay damgası, ortasında koyu bir tik.
    GameObject BuildStamp()
    {
        var root = new GameObject("StampMark");
        root.transform.SetParent(transform, false);
        Material green = MarkMaterial(new Color(0.16f, 0.62f, 0.30f));
        Material ink = MarkMaterial(new Color(0.97f, 0.97f, 0.92f));
        Part(PrimitiveType.Cylinder, "Disc", root.transform, Vector3.zero, new Vector3(0.24f, 0.01f, 0.24f), Quaternion.identity, green);
        Part(PrimitiveType.Cube, "TickShort", root.transform, new Vector3(-0.035f, 0.012f, -0.01f), new Vector3(0.025f, 0.005f, 0.07f), Quaternion.Euler(0f, -45f, 0f), ink);
        Part(PrimitiveType.Cube, "TickLong", root.transform, new Vector3(0.02f, 0.012f, 0.02f), new Vector3(0.025f, 0.005f, 0.13f), Quaternion.Euler(0f, 40f, 0f), ink);
        return root;
    }

    // Koyu zikzak çatlak: üç kısa çubuk.
    GameObject BuildCrack()
    {
        var root = new GameObject("CrackMark");
        root.transform.SetParent(transform, false);
        Material dark = MarkMaterial(new Color(0.08f, 0.06f, 0.05f));
        var size = new Vector3(0.03f, 0.13f, 0.035f);
        Part(PrimitiveType.Cube, "C1", root.transform, new Vector3(0f, 0.09f, -0.03f), size, Quaternion.Euler(35f, 0f, 0f), dark);
        Part(PrimitiveType.Cube, "C2", root.transform, new Vector3(0f, 0f, 0.02f), size, Quaternion.Euler(-35f, 0f, 0f), dark);
        Part(PrimitiveType.Cube, "C3", root.transform, new Vector3(0f, -0.09f, -0.03f), size, Quaternion.Euler(35f, 0f, 0f), dark);
        return root;
    }
}

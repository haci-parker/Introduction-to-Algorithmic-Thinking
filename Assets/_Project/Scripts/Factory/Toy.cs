using UnityEngine;

/// <summary>Oyuncağın türü. None = henüz kalıba dökülmemiş ham plastik.</summary>
public enum ToyType { None, Car, Duck, Ball }

public enum ToyColor { White, Red, Green, Blue }

/// <summary>Bölüm 2'deki kalite kontrol için: sağlam, lekeli, bozuk.</summary>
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
}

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

    public bool IsRaw => type == ToyType.None;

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
        if (active == null) return;

        Renderer r = active.GetComponent<Renderer>();
        if (r == null) return;

        Material m = color switch
        {
            ToyColor.Red => red,
            ToyColor.Green => green,
            ToyColor.Blue => blue,
            _ => white
        };
        if (m != null) r.sharedMaterial = m;
    }
}

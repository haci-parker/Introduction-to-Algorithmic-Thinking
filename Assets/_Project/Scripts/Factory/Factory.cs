using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum BinId { A, B, C }

/// <summary>
/// Fabrikanın durumu ve komutları: bant kuyruğu, masadaki malzeme, kutular.
/// Her komut bir coroutine'dir; hareket bitince tamamlanır.
/// Komut geçersizse hiçbir şey yapmaz ve LastError'a öğrenciye gösterilecek mesajı yazar.
/// </summary>
public class Factory : MonoBehaviour
{
    [Header("Noktalar")]
    [SerializeField] Transform beltStart;
    [SerializeField] Transform tablePoint;
    [SerializeField] Transform binAPoint;
    [SerializeField] Transform binBPoint;
    [SerializeField] Transform binCPoint;

    [Header("Oyuncak")]
    [SerializeField] Toy toyPrefab;
    [SerializeField] float spacing = 1.1f;
    [SerializeField] float moveSpeed = 5f;
    [SerializeField] float machineDelay = 0.4f;
    [SerializeField] float sendArcHeight = 2.2f;   // kutuya giderken makinelerin üstünden aşsın diye kavis yüksekliği

    [Header("Kalıp presi")]
    [Tooltip("Masanın üstünde aşağı inip kalkan pres başlığı. Boşsa yalnızca bekleme yapılır.")]
    [SerializeField] Transform moldHead;
    [SerializeField] float pressDepth = 0.8f;      // başlığın ineceği mesafe
    [SerializeField] float pressDownTime = 0.16f;  // 1x hızda saniye
    [SerializeField] float pressUpTime = 0.22f;
    Vector3 moldHeadRest;

    [Header("Boya başlığı")]
    [Tooltip("Kolun ucundaki boya memesi; boyarken oyuncağa doğru eğilir. Boşsa yalnızca bekleme yapılır.")]
    [SerializeField] Transform paintHead;
    [Tooltip("Memenin ucu: boyanacak rengi alır (hangi boyanın sıkıldığı görünsün).")]
    [SerializeField] Renderer paintTip;
    [SerializeField] Vector3 paintReach = new(0f, -0.4f, 0.3f); // dinlenme yerinden oyuncağa doğru (yerel)
    [SerializeField] float paintMoveTime = 0.15f;
    [SerializeField] float paintSprayTime = 0.3f;
    [Tooltip("Memeden oyuncağa sıkılan boya damlaları. Boşsa efekt yok.")]
    [SerializeField] ParticleSystem paintSpray;
    Vector3 paintHeadRest;
    Material paintTipRest;

    readonly List<Toy> belt = new();
    readonly Dictionary<BinId, List<Toy>> bins = new()
    {
        { BinId.A, new List<Toy>() },
        { BinId.B, new List<Toy>() },
        { BinId.C, new List<Toy>() },
    };

    /// <summary>Yorumlayıcının hız ayarı (1x / 2x / 4x).</summary>
    public float SpeedMultiplier { get; set; } = 1f;

    public Toy OnTable { get; private set; }
    public string LastError { get; private set; }
    public int BeltCount => belt.Count;
    public IReadOnlyList<Toy> GetBin(BinId id) => bins[id];

    void Awake()
    {
        if (moldHead != null) moldHeadRest = moldHead.localPosition;
        if (paintHead != null) paintHeadRest = paintHead.localPosition;
        if (paintTip != null) paintTipRest = paintTip.sharedMaterial;
    }

    /// <summary>Bandı belirtilen sayıda ham plastikle doldurur.</summary>
    public void Load(int rawCount)
    {
        var specs = new List<ToySpec>();
        for (int i = 0; i < rawCount; i++) specs.Add(ToySpec.Raw);
        Load(specs);
    }

    /// <summary>Bandı verilen malzemelerle doldurur (ham plastik ya da hazır oyuncak).</summary>
    public void Load(IList<ToySpec> specs)
    {
        Clear();
        for (int i = 0; i < specs.Count; i++)
        {
            Toy toy = Instantiate(toyPrefab, BeltSlot(i), Quaternion.identity, transform);
            toy.name = $"Toy {i + 1}";
            toy.Setup(specs[i]);
            belt.Add(toy);
        }
    }

    public void Clear()
    {
        StopAllCoroutines();
        if (moldHead != null) moldHead.localPosition = moldHeadRest; // pres yarıda kaldıysa yukarı al
        if (paintHead != null) paintHead.localPosition = paintHeadRest;
        if (paintTip != null && paintTipRest != null) paintTip.sharedMaterial = paintTipRest;
        if (paintSpray != null) paintSpray.Clear();
        foreach (Toy t in belt) Destroy(t.gameObject);
        belt.Clear();
        if (OnTable != null) Destroy(OnTable.gameObject);
        OnTable = null;
        foreach (var list in bins.Values)
        {
            foreach (Toy t in list) Destroy(t.gameObject);
            list.Clear();
        }
        LastError = null;
    }

    // ---- Komutlar ----

    public IEnumerator Take()
    {
        LastError = null;
        if (OnTable != null) { LastError = "Masa dolu. Önce masadakini gönder."; yield break; }
        if (belt.Count == 0) { LastError = "Bant boş, alınacak malzeme kalmadı."; yield break; }

        OnTable = belt[0];
        belt.RemoveAt(0);
        for (int i = 0; i < belt.Count; i++)
            StartCoroutine(MoveTo(belt[i].transform, BeltSlot(i)));
        yield return MoveTo(OnTable.transform, tablePoint.position);
    }

    public IEnumerator Mold(ToyType type)
    {
        LastError = null;
        if (OnTable == null) { LastError = "Masada malzeme yok. Önce malzemeyi al."; yield break; }
        if (!OnTable.IsRaw) { LastError = "Bu oyuncak zaten kalıptan çıkmış."; yield break; }

        if (moldHead == null)
        {
            yield return new WaitForSeconds(machineDelay / SpeedMultiplier);
            OnTable.Mold(type);
            yield break;
        }

        // Pres iner, plastik ezilir ve oyuncağa dönüşür, pres kalkarken oyuncak esneyerek eski boyuna döner.
        Toy toy = OnTable;
        Vector3 down = moldHeadRest + Vector3.down * pressDepth;
        yield return Tween(pressDownTime, t => moldHead.localPosition = Vector3.Lerp(moldHeadRest, down, t * t));
        toy.Mold(type);
        yield return Tween(pressUpTime, t =>
        {
            moldHead.localPosition = Vector3.Lerp(down, moldHeadRest, 1f - (1f - t) * (1f - t));
            // squash & stretch: 0.65 → 1.08 → 1.0
            float y = t < 0.5f ? Mathf.Lerp(0.65f, 1.08f, t * 2f) : Mathf.Lerp(1.08f, 1f, (t - 0.5f) * 2f);
            float xz = 1f + (1f - y) * 0.5f;
            if (toy != null) toy.transform.localScale = new Vector3(xz, y, xz);
        });
        if (toy != null) toy.transform.localScale = Vector3.one;
    }

    public IEnumerator Paint(ToyColor color)
    {
        LastError = null;
        if (OnTable == null) { LastError = "Masada boyanacak bir şey yok."; yield break; }
        if (OnTable.IsRaw) { LastError = "Ham plastik boyanamaz. Önce kalıba dök."; yield break; }

        if (paintHead == null)
        {
            yield return new WaitForSeconds(machineDelay / SpeedMultiplier);
            OnTable.Paint(color);
            yield break;
        }

        // Meme boyanın rengini alır, oyuncağa eğilir, kısa bir fıs (meme titrer, oyuncak hafifçe büyür), geri döner.
        Toy toy = OnTable;
        if (paintTip != null) paintTip.sharedMaterial = toy.ColorMaterial(color);
        Vector3 near = paintHeadRest + paintReach;
        yield return Tween(paintMoveTime, t => paintHead.localPosition = Vector3.Lerp(paintHeadRest, near, t * (2f - t)));
        StartSpray(toy.ColorMaterial(color));
        toy.Paint(color);
        yield return Tween(paintSprayTime, t =>
        {
            paintHead.localPosition = near + Vector3.up * Mathf.Sin(t * Mathf.PI * 6f) * 0.02f;
            float pop = 1f + Mathf.Sin(t * Mathf.PI) * 0.08f;
            if (toy != null) toy.transform.localScale = Vector3.one * pop;
        });
        if (toy != null) toy.transform.localScale = Vector3.one;
        if (paintSpray != null) paintSpray.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        yield return Tween(paintMoveTime, t => paintHead.localPosition = Vector3.Lerp(near, paintHeadRest, t * t));
        if (paintTip != null && paintTipRest != null) paintTip.sharedMaterial = paintTipRest;
    }

    public IEnumerator Send(BinId bin)
    {
        LastError = null;
        if (OnTable == null) { LastError = "Masada gönderilecek bir şey yok."; yield break; }
        if (OnTable.IsRaw) { LastError = "Ham plastik gönderilemez. Önce kalıba dök."; yield break; }

        Toy toy = OnTable;
        OnTable = null;
        List<Toy> list = bins[bin];
        Vector3 target = BinPoint(bin).position + Vector3.up * 0.3f * list.Count;
        list.Add(toy);
        yield return JumpTo(toy.transform, target, sendArcHeight);
    }

    // ---- Yardımcılar ----

    // Bantta i. sıradaki yer. BeltStart'ın ileri yönü (mavi ok) masaya bakar;
    // kuyruk bu yönün tersine doğru dizilir.
    Vector3 BeltSlot(int index) =>
        beltStart.position - beltStart.forward * spacing * index;

    Transform BinPoint(BinId id) => id switch
    {
        BinId.A => binAPoint,
        BinId.B => binBPoint,
        _ => binCPoint
    };

    void StartSpray(Material paint)
    {
        if (paintSpray == null) return;
        var main = paintSpray.main;
        Color c = paint != null && paint.HasProperty("_BaseColor") ? paint.GetColor("_BaseColor") : Color.white;
        main.startColor = c;
        main.simulationSpeed = SpeedMultiplier; // 2x / 4x'te damlalar da hızlansın
        paintSpray.Clear();
        paintSpray.Play();
    }

    // 0..1 arası ilerleyen basit animasyon; hız ayarına uyar.
    IEnumerator Tween(float seconds, System.Action<float> step)
    {
        float duration = seconds / Mathf.Max(0.1f, SpeedMultiplier);
        for (float e = 0f; e < duration; e += Time.deltaTime)
        {
            step(e / duration);
            yield return null;
        }
        step(1f);
    }

    // Kavisli atlama: düz çizgide makinelerin içinden geçmesin, üstünden aşsın.
    IEnumerator JumpTo(Transform t, Vector3 target, float height)
    {
        if (t == null) yield break;
        Vector3 start = t.position;
        float seconds = Mathf.Max(0.35f, Vector3.Distance(start, target) / moveSpeed);
        yield return Tween(seconds, k =>
        {
            if (t == null) return;
            float e = k * k * (3f - 2f * k); // yumuşak başla, yumuşak dur
            Vector3 p = Vector3.Lerp(start, target, e);
            p.y += Mathf.Sin(e * Mathf.PI) * height;
            t.position = p;
        });
    }

    IEnumerator MoveTo(Transform t, Vector3 target)
    {
        while (t != null && (t.position - target).sqrMagnitude > 0.0001f)
        {
            t.position = Vector3.MoveTowards(t.position, target, moveSpeed * SpeedMultiplier * Time.deltaTime);
            yield return null;
        }
        if (t != null) t.position = target;
    }
}

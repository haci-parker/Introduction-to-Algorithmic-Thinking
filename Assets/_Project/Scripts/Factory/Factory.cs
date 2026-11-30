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

        yield return new WaitForSeconds(machineDelay / SpeedMultiplier);
        OnTable.Mold(type);
    }

    public IEnumerator Paint(ToyColor color)
    {
        LastError = null;
        if (OnTable == null) { LastError = "Masada boyanacak bir şey yok."; yield break; }
        if (OnTable.IsRaw) { LastError = "Ham plastik boyanamaz. Önce kalıba dök."; yield break; }

        yield return new WaitForSeconds(machineDelay / SpeedMultiplier);
        OnTable.Paint(color);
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
        yield return MoveTo(toy.transform, target);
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

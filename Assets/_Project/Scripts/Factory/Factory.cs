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

    [Header("Tarayıcı (Bölüm 2)")]
    [Tooltip("Güneydoğu köşesindeki kamera ayağı. Koşul kullanan görevlerde açılır.")]
    [SerializeField] GameObject scanner;
    [Tooltip("Kameradan masaya uzanan konik ışın (saydam). Tarama sırasında görünür.")]
    [SerializeField] Renderer scanBeam;
    [Tooltip("Kameranın lambası: evet yeşil, hayır kırmızı yanar.")]
    [SerializeField] Renderer scanLamp;
    [SerializeField] float scanTime = 0.55f;
    static readonly Color ScanIdle = new(1f, 0.85f, 0.45f);
    static readonly Color ScanYes = new(0.25f, 0.85f, 0.35f);
    static readonly Color ScanNo = new(0.92f, 0.25f, 0.2f);
    MaterialPropertyBlock scanProps;

    [Header("Malzeme haznesi (Bölüm 3)")]
    [Tooltip("Bandın batı ucundaki hazne. Döngü görevlerinde açılır.")]
    [SerializeField] GameObject hopper;
    [Tooltip("Haznenin ağzı: bekleyen malzemeler buradan banda iner.")]
    [SerializeField] Transform hopperMouth;
    [Tooltip("Bantta aynı anda görünen en fazla malzeme; fazlası haznede bekler.")]
    [SerializeField] int visibleSlots = 5;

    [Header("Paket kutusu ve kamyon (Bölüm 4)")]
    [Tooltip("A'nın üstündeki açık karton (duvarlar). Sayaç / kutu görevlerinde açılır.")]
    [SerializeField] GameObject packBox;
    [Tooltip("Kapanan kutuların dizildiği ilk yer; sonrakiler +X yönünde.")]
    [SerializeField] Transform boxStackPoint;
    [SerializeField] float boxStackSpacing = 1.5f;
    [SerializeField] Material boxMaterial;
    [SerializeField] Material tapeMaterial;
    [Tooltip("Usta Görevi 4 bitince kutuları alıp giden kamyon. Kasası: truckBed.")]
    [SerializeField] GameObject truck;
    [SerializeField] Transform truckBed;
    [Tooltip("Kamyon giderken saydamlaşsın diye: URP Lit, Transparent (Fade_Transparent.mat). Boşsa küçülerek kaybolur.")]
    [SerializeField] Material fadeMaterial;
    Vector3 truckRest;
    readonly Dictionary<Renderer, Material> fadedOriginals = new();

    readonly List<Toy> belt = new();
    readonly List<Toy> openBox = new();                // A'daki açık kutudaki oyuncaklar
    readonly List<int> closedBoxes = new();            // kapanan her kutudaki oyuncak sayısı
    readonly List<GameObject> closedBoxObjects = new();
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

    /// <summary>Bölüm 4: kapanan kutular (her birindeki oyuncak sayısı).</summary>
    public IReadOnlyList<int> ClosedBoxes => closedBoxes;
    /// <summary>Bölüm 4: A'daki açık kutuda bekleyen oyuncak sayısı.</summary>
    public int OpenBoxCount => openBox.Count;
    bool Packing => packBox != null && packBox.activeInHierarchy;

    /// <summary>Paket kutusunu göster / gizle (sayaç görevlerinde açık).</summary>
    public void SetPackingVisible(bool visible)
    {
        if (packBox != null) packBox.SetActive(visible);
    }

    /// <summary>Paket kutusunun üstü (sayaç tabelası buraya bağlanır). Gizliyse null.</summary>
    public Transform PackBoxPoint => Packing ? packBox.transform : null;

    void Awake()
    {
        if (moldHead != null) moldHeadRest = moldHead.localPosition;
        if (paintHead != null) paintHeadRest = paintHead.localPosition;
        if (paintTip != null) paintTipRest = paintTip.sharedMaterial;
        if (truck != null) { truckRest = truck.transform.position; truck.SetActive(false); }
        ResetScanner();
    }

    /// <summary>Tarayıcının tepesi (girişte ok burayı gösterir). Tarayıcı yoksa ya da gizliyse null.</summary>
    public Transform ScannerPoint => scanner != null && scanner.activeInHierarchy && scanLamp != null ? scanLamp.transform : null;

    /// <summary>Malzeme haznesini göster / gizle (döngü görevlerinde açık).</summary>
    public void SetHopperVisible(bool visible)
    {
        if (hopper != null) hopper.SetActive(visible);
    }

    /// <summary>Haznenin ağzı (girişte ok haznenin üstünü gösterir). Hazne gizliyse null.</summary>
    public Transform HopperPoint => HopperActive ? hopperMouth : null;

    bool HopperActive => hopper != null && hopperMouth != null && hopper.activeInHierarchy;

    // Bu sıradaki malzeme bantta mı görünür, yoksa haznede mi bekler?
    bool InHopper(int index) => HopperActive && index >= visibleSlots;

    /// <summary>Tarayıcıyı göster / gizle (koşul bloğu olan görevlerde açık).</summary>
    public void SetScannerVisible(bool visible)
    {
        if (scanner != null) scanner.SetActive(visible);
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
            // Bantta yer yoksa haznede bekler (görünmez); sırası gelince haznenin ağzından iner.
            if (InHopper(i))
            {
                toy.transform.position = hopperMouth.position;
                toy.gameObject.SetActive(false);
            }
        }
    }

    public void Clear()
    {
        StopAllCoroutines();
        if (moldHead != null) moldHead.localPosition = moldHeadRest; // pres yarıda kaldıysa yukarı al
        if (paintHead != null) paintHead.localPosition = paintHeadRest;
        if (paintTip != null && paintTipRest != null) paintTip.sharedMaterial = paintTipRest;
        if (paintSpray != null) paintSpray.Clear();
        ResetScanner();
        foreach (Toy t in belt) Destroy(t.gameObject);
        belt.Clear();
        if (OnTable != null) Destroy(OnTable.gameObject);
        OnTable = null;
        foreach (var list in bins.Values)
        {
            foreach (Toy t in list) if (t != null) Destroy(t.gameObject);
            list.Clear();
        }
        openBox.Clear();
        closedBoxes.Clear();
        foreach (GameObject b in closedBoxObjects) if (b != null) Destroy(b);
        closedBoxObjects.Clear();
        if (packBox != null) packBox.transform.localScale = Vector3.one;
        if (truck != null) { RestoreFaded(); truck.transform.localScale = Vector3.one; truck.transform.position = truckRest; truck.SetActive(false); }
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
        {
            if (InHopper(i)) continue;
            if (!belt[i].gameObject.activeSelf)
            {
                belt[i].transform.position = hopperMouth.position;
                belt[i].gameObject.SetActive(true);
            }
            StartCoroutine(MoveTo(belt[i].transform, BeltSlot(i)));
        }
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
        yield return Press(toy => toy.Mold(type), squash: true);
    }

    /// <summary>Bölüm 2: onay damgası. Kalıp presi iner, oyuncağın üstüne damga basılır.</summary>
    public IEnumerator Stamp()
    {
        LastError = null;
        if (OnTable == null) { LastError = "Masada damga vurulacak oyuncak yok. Önce malzemeyi al."; yield break; }
        if (OnTable.IsRaw) { LastError = "Ham plastik damgalanamaz. Önce kalıba dök."; yield break; }

        if (moldHead == null)
        {
            yield return new WaitForSeconds(machineDelay / SpeedMultiplier);
            OnTable.Stamp();
            yield break;
        }
        yield return Press(toy => toy.Stamp(), squash: false);
    }

    // Pres başlığı iner, en altta işi yapar, kalkar. squash: oyuncak ezilip esneyerek boyuna döner.
    IEnumerator Press(System.Action<Toy> atBottom, bool squash)
    {
        Toy toy = OnTable;
        Vector3 down = moldHeadRest + Vector3.down * (squash ? pressDepth : pressDepth * 0.75f);
        yield return Tween(pressDownTime, t => moldHead.localPosition = Vector3.Lerp(moldHeadRest, down, t * t));
        if (toy != null) atBottom(toy);
        yield return Tween(pressUpTime, t =>
        {
            moldHead.localPosition = Vector3.Lerp(down, moldHeadRest, 1f - (1f - t) * (1f - t));
            if (!squash) return;
            // squash & stretch: 0.65 → 1.08 → 1.0
            float y = t < 0.5f ? Mathf.Lerp(0.65f, 1.08f, t * 2f) : Mathf.Lerp(1.08f, 1f, (t - 0.5f) * 2f);
            float xz = 1f + (1f - y) * 0.5f;
            if (toy != null) toy.transform.localScale = new Vector3(xz, y, xz);
        });
        if (toy != null) toy.transform.localScale = Vector3.one;
    }

    /// <summary>
    /// Bölüm 2: tarayıcı masadaki oyuncağa ışın gönderir; sonuç lambada ve ışında yeşil (evet) / kırmızı (hayır).
    /// Koşulu yorumlayıcı hesaplar; burası yalnızca gösterir. Tarayıcı yoksa kısa bir bekleme.
    /// </summary>
    public IEnumerator Scan(bool result)
    {
        LastError = null;
        if (scanner == null || !scanner.activeInHierarchy || scanBeam == null)
        {
            yield return new WaitForSeconds(machineDelay / SpeedMultiplier);
            yield break;
        }
        // Işın açılır (sarı), kısa bir tarama, sonra sonucun rengine döner ve biraz kalır.
        scanBeam.enabled = true;
        SetScanColor(ScanIdle);
        Vector3 full = scanBeam.transform.localScale;
        yield return Tween(scanTime * 0.4f, t =>
            scanBeam.transform.localScale = new Vector3(full.x * Mathf.Lerp(0.2f, 1f, t), full.y * Mathf.Lerp(0.2f, 1f, t), full.z));
        SetScanColor(result ? ScanYes : ScanNo);
        yield return Tween(scanTime * 0.6f, _ => { });
        scanBeam.transform.localScale = full;
        scanBeam.enabled = false;
        // Lamba sonucu bir süre daha gösterir; bir sonraki taramada ya da sıfırlamada söner.
    }

    void SetScanColor(Color c)
    {
        scanProps ??= new MaterialPropertyBlock();
        foreach (Renderer r in new[] { scanBeam, scanLamp })
        {
            if (r == null) continue;
            r.GetPropertyBlock(scanProps);
            // Işın saydam: alfayı materyalden koru.
            Color col = c;
            if (r == scanBeam) col.a = 0.35f;
            scanProps.SetColor("_BaseColor", col);
            r.SetPropertyBlock(scanProps);
        }
    }

    void ResetScanner()
    {
        if (scanBeam != null) scanBeam.enabled = false;
        if (scanLamp != null) { scanProps ??= new MaterialPropertyBlock(); scanLamp.GetPropertyBlock(scanProps); scanProps.SetColor("_BaseColor", ScanIdle * 0.6f); scanLamp.SetPropertyBlock(scanProps); }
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
        // Bölüm 4: A'da paket kutusu var; oyuncaklar açık kutuya dizilir (kapanan kutular kenarda).
        bool toBox = bin == BinId.A && Packing;
        Vector3 target = BinPoint(bin).position + BinOffset(toBox ? openBox.Count : list.Count);
        list.Add(toy);
        if (toBox) openBox.Add(toy);
        yield return JumpTo(toy.transform, target, sendArcHeight);
    }

    /// <summary>
    /// Bölüm 4: A'daki kutunun kapağı kapanır, kutu kenara dizilir, yerine boş kutu gelir.
    /// Kutudaki oyuncaklar kapanan kutunun içinde kalır (görünmez), sayımda A'da sayılır.
    /// </summary>
    public IEnumerator CloseBox()
    {
        LastError = null;
        if (!Packing) { LastError = "Burada kapatılacak paket kutusu yok."; yield break; }
        if (openBox.Count == 0) { LastError = "Kutu boş! Önce içine oyuncak koy."; yield break; }

        // Kapalı kutu: açık kutunun yerinde, kapak (bant şeridi) yukarıdan iner.
        Vector3 at = packBox.transform.position;
        var box = new GameObject("ClosedBox " + (closedBoxes.Count + 1));
        box.transform.SetParent(transform, false);
        box.transform.position = at;
        RuntimeCube("Body", box.transform, new Vector3(0f, 0.25f, 0f), new Vector3(1.3f, 0.5f, 1.3f), boxMaterial);
        Transform lid = RuntimeCube("Lid", box.transform, new Vector3(0f, 1.3f, 0f), new Vector3(1.34f, 0.08f, 1.34f), boxMaterial).transform;
        RuntimeCube("Tape", lid, new Vector3(0f, 0.6f, 0f), new Vector3(0.25f, 0.3f, 1.02f), tapeMaterial);
        Vector3 lidUp = lid.localPosition, lidDown = new(0f, 0.54f, 0f);
        yield return Tween(0.3f, t => lid.localPosition = Vector3.Lerp(lidUp, lidDown, t * t));

        foreach (Toy t in openBox) { t.transform.SetParent(box.transform, true); t.gameObject.SetActive(false); }
        closedBoxes.Add(openBox.Count);
        openBox.Clear();
        closedBoxObjects.Add(box);

        // Kapalı kutu kenara zıplar; açık kutunun yerine yenisi "pop" ile gelir.
        // Kutular dizi noktasının sağ yönünde (BoxStackPoint'in +X'i) yan yana dizilir.
        Vector3 slot = (boxStackPoint != null ? boxStackPoint.position + boxStackPoint.right * boxStackSpacing * (closedBoxes.Count - 1)
                                              : at + Vector3.left * (1.8f + boxStackSpacing * (closedBoxes.Count - 1)));
        packBox.transform.localScale = Vector3.zero;
        yield return JumpTo(box.transform, slot, 1.2f);
        yield return Tween(0.25f, t =>
        {
            float s = t < 0.7f ? Mathf.Lerp(0f, 1.1f, t / 0.7f) : Mathf.Lerp(1.1f, 1f, (t - 0.7f) / 0.3f);
            packBox.transform.localScale = Vector3.one * s;
        });
    }

    /// <summary>Bölüm 4 finali: kamyon gelir, kapanan kutular kasaya atlar, kamyon yola çıkar.</summary>
    public IEnumerator DriveTruck()
    {
        if (truck == null) yield break;
        // Kamyon geri geri gelir (kabin önde, arkası bize dönük), yüklenir, ileri gider.
        Vector3 away = truckRest + truck.transform.forward * 7f;
        truck.transform.position = away;
        truck.SetActive(true);
        yield return Tween(0.9f, t => truck.transform.position = Vector3.Lerp(away, truckRest, 1f - (1f - t) * (1f - t)));
        Transform bed = truckBed != null ? truckBed : truck.transform;
        for (int i = 0; i < closedBoxObjects.Count; i++)
        {
            GameObject b = closedBoxObjects[i];
            if (b == null) continue;
            b.transform.SetParent(bed, true);
            Vector3 slot = bed.position + Vector3.up * (0.05f + 0.45f * (i / 2)) + bed.forward * (i % 2 == 0 ? -0.55f : 0.55f);
            StartCoroutine(Shrink(b.transform, 0.8f));
            yield return JumpTo(b.transform, slot, 1.4f);
        }
        yield return Tween(0.4f, _ => { });
        Vector3 from = truck.transform.position;
        // Yola çıkarken saydamlaşarak kaybolur (kutular kasada, onlar da birlikte).
        Vector3 dir = truck.transform.forward;
        var fading = BeginFade(truck);
        yield return Tween(1.8f, t =>
        {
            truck.transform.position = from + dir * 5f * t * t;
            SetFade(fading, 1f - t);
        });
        truck.SetActive(false);
        RestoreFaded();
        foreach (GameObject b in closedBoxObjects) if (b != null) b.SetActive(false); // kasadaki kutular da gitti
    }

    // Saydamlaşma: her parçanın materyali, aynı renkte saydam bir kopyayla değişir; bitince eskisi geri gelir.
    List<(Material mat, Color color)> BeginFade(GameObject root)
    {
        var list = new List<(Material, Color)>();
        foreach (Renderer r in root.GetComponentsInChildren<Renderer>())
        {
            Material src = r.sharedMaterial;
            Color c = src != null && src.HasProperty("_BaseColor") ? src.GetColor("_BaseColor") : Color.white;
            if (fadeMaterial == null) continue;
            if (!fadedOriginals.ContainsKey(r)) fadedOriginals[r] = src;
            var m = new Material(fadeMaterial);
            m.SetColor("_BaseColor", c);
            r.material = m;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; // saydamlaşırken gölge ortada kalmasın
            list.Add((m, c));
        }
        return list;
    }

    void SetFade(List<(Material mat, Color color)> list, float alpha)
    {
        if (fadeMaterial == null) { truck.transform.localScale = Vector3.one * Mathf.Max(0.01f, alpha); return; }
        foreach (var (mat, color) in list)
        {
            if (mat == null) continue;
            Color c = color;
            c.a = alpha;
            mat.SetColor("_BaseColor", c);
        }
    }

    void RestoreFaded()
    {
        foreach (var kv in fadedOriginals)
        {
            if (kv.Key == null) continue;
            Material inst = kv.Key.material;
            kv.Key.sharedMaterial = kv.Value;
            kv.Key.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
            if (inst != null && inst != kv.Value) Destroy(inst);
        }
        fadedOriginals.Clear();
    }

    IEnumerator Shrink(Transform t, float to)
    {
        Vector3 s = t.localScale;
        yield return Tween(0.3f, k => { if (t != null) t.localScale = Vector3.Lerp(s, s * to, k); });
    }

    // Çalışırken üretilen basit küp (kapalı kutu). Çarpıştırıcı gerekmez.
    static GameObject RuntimeCube(string name, Transform parent, Vector3 localPos, Vector3 scale, Material mat)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        Destroy(go.GetComponent<Collider>());
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        go.transform.localScale = scale;
        if (mat != null) go.GetComponent<Renderer>().sharedMaterial = mat;
        return go;
    }

    // ---- Yardımcılar ----

    // Bantta i. sıradaki yer. BeltStart'ın ileri yönü (mavi ok) masaya bakar;
    // kuyruk bu yönün tersine doğru dizilir.
    Vector3 BeltSlot(int index) =>
        beltStart.position - beltStart.forward * spacing * index;

    // Kutuda n. oyuncağın yeri: her katta 2 x 2, katlar üst üste (Bölüm 3'te 7 oyuncak kule olmasın).
    static readonly Vector2[] BinGrid = { new(-0.3f, -0.3f), new(0.3f, 0.3f), new(0.3f, -0.3f), new(-0.3f, 0.3f) };

    static Vector3 BinOffset(int n)
    {
        Vector2 g = BinGrid[n % BinGrid.Length];
        return new Vector3(g.x, 0.35f * (n / BinGrid.Length), g.y);
    }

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

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Hub maketindeki bir oda (Docs/UI.md "Hub"). Üç hâli var:
/// Kilitli: her şey gri, ışık sönük. Sıradaki: renkli ama lambalar sönük. Çalışıyor: lambalar ve pencere yanar.
/// Canlanma (Wake): bölüm bitince lambalar sırayla yanar, oda hafifçe zıplar.
/// HubSceneBuilder kurar ve alanları bağlar.
/// </summary>
public class HubRoom : MonoBehaviour
{
    public enum State { Locked, Next, Lit }

    [Tooltip("Bölümün sırası (0'dan).")]
    public int index;
    [Tooltip("Etiket, kilit ve 'Buradasın' işaretinin durduğu nokta (odanın ortası, biraz yukarıda).")]
    public Transform markerPoint;
    [Tooltip("Oda adının yazdığı etiketin durduğu nokta (odanın ön kenarı).")]
    public Transform labelPoint;
    [Tooltip("Kamera yakınlaşırken bakacağı nokta (zeminin ortası).")]
    public Transform focusPoint;
    [SerializeField] Material lockedMaterial;
    [SerializeField] Material bulbOff;
    [SerializeField] Material bulbOn;
    [SerializeField] List<Renderer> bulbs = new();
    [SerializeField] List<Light> lights = new();
    [SerializeField] Renderer window;
    [SerializeField] Material windowOn;
    [SerializeField] Material windowOff;
    [Tooltip("Seçili odanın çerçevesi (outline). Kilitliyken de gri olmaz.")]
    [SerializeField] GameObject selectFrame;

    readonly Dictionary<Renderer, Material[]> original = new();
    float[] lightIntensity;
    public State Current { get; private set; } = State.Lit;

    Vector3 restScale;

    void Awake()
    {
        restScale = transform.localScale;
        foreach (Renderer r in GetComponentsInChildren<Renderer>(true))
            if (!bulbs.Contains(r) && r != window && (selectFrame == null || !r.transform.IsChildOf(selectFrame.transform)))
                original[r] = r.sharedMaterials;
        lightIntensity = new float[lights.Count];
        for (int i = 0; i < lights.Count; i++) lightIntensity[i] = lights[i].intensity;
    }

    public void SetSelected(bool on)
    {
        if (selectFrame != null) selectFrame.SetActive(on);
    }

    public void SetState(State s)
    {
        Current = s;
        foreach (var kv in original)
        {
            if (s == State.Locked)
            {
                var mats = new Material[kv.Value.Length];
                for (int i = 0; i < mats.Length; i++) mats[i] = lockedMaterial;
                kv.Key.sharedMaterials = mats;
            }
            else kv.Key.sharedMaterials = kv.Value;
        }
        bool on = s == State.Lit;
        foreach (Renderer b in bulbs) { b.sharedMaterial = on ? bulbOn : bulbOff; b.transform.localScale = Vector3.one * BulbSize; }
        for (int i = 0; i < lights.Count; i++) { lights[i].enabled = on; lights[i].intensity = lightIntensity[i]; }
        if (window != null) window.sharedMaterial = on ? windowOn : (s == State.Locked ? lockedMaterial : windowOff);
    }

    const float BulbSize = 0.22f;

    /// <summary>Oda canlanır: renk gelir, pencere ve lambalar sırayla yanar, oda yaylanır. ~1,3 sn.</summary>
    public IEnumerator Wake()
    {
        waking = true;
        if (bounce != null) { StopCoroutine(bounce); bounce = null; transform.localScale = restScale; }
        SetState(State.Next);
        Vector3 baseScale = transform.localScale;

        // Hafif yaylanma (squash and stretch): önce basılır, sonra biraz taşar, yerine oturur.
        yield return Squash(baseScale, 0.32f);

        if (window != null) window.sharedMaterial = windowOn;
        yield return new WaitForSeconds(0.12f);

        for (int i = 0; i < bulbs.Count; i++)
        {
            StartCoroutine(PopBulb(bulbs[i]));
            if (i < lights.Count) StartCoroutine(FadeLight(lights[i], lightIntensity[i]));
            yield return new WaitForSeconds(0.22f);
        }
        for (int i = bulbs.Count; i < lights.Count; i++) StartCoroutine(FadeLight(lights[i], lightIntensity[i]));
        yield return new WaitForSeconds(0.3f);
        SetState(State.Lit);
        waking = false;
    }

    Coroutine bounce;
    bool waking;

    /// <summary>Tıklanınca oda kısa bir an yaylanır (yalnızca bu oda). Üst üste basılırsa yeniden başlamaz.</summary>
    public void Bounce()
    {
        if (bounce != null || waking) return;
        bounce = StartCoroutine(BounceRoutine());
    }

    IEnumerator BounceRoutine()
    {
        yield return Squash(restScale, 0.28f);
        bounce = null;
    }

    IEnumerator Squash(Vector3 baseScale, float seconds)
    {
        for (float t = 0f; t < 1f; t += Time.deltaTime / seconds)
        {
            float y = 1f - 0.12f * Mathf.Sin(t * Mathf.PI) + 0.06f * Mathf.Sin(t * Mathf.PI * 2f);
            float xz = 1f + 0.05f * Mathf.Sin(t * Mathf.PI);
            transform.localScale = Vector3.Scale(baseScale, new Vector3(xz, y, xz));
            yield return null;
        }
        transform.localScale = baseScale;
    }

    IEnumerator PopBulb(Renderer b)
    {
        b.sharedMaterial = bulbOn;
        for (float t = 0f; t < 1f; t += Time.deltaTime / 0.35f)
        {
            float s = t < 0.7f ? Mathf.Lerp(0.2f, 1.5f, t / 0.7f) : Mathf.Lerp(1.5f, 1f, (t - 0.7f) / 0.3f);
            b.transform.localScale = Vector3.one * BulbSize * s;
            yield return null;
        }
        b.transform.localScale = Vector3.one * BulbSize;
    }

    static IEnumerator FadeLight(Light l, float target)
    {
        l.enabled = true;
        for (float t = 0f; t < 1f; t += Time.deltaTime / 0.4f)
        {
            l.intensity = target * t;
            yield return null;
        }
        l.intensity = target;
    }
}

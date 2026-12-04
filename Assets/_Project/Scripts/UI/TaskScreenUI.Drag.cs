using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// Blok sürükle-bırak (Docs/UI.md: "önce tıklayarak, sonra sürükle-bırak").
/// - Listeden (palet) sürüklenen blok bırakılan yere eklenir; programdaki blok sürüklenince taşınır.
/// - Sürüklerken en yakın bırakma yerinde yarı saydam bir yapboz gölgesi (önizleme) açılır.
/// - Kısa basıp bırakmak eskisi gibi tıklama sayılır (palet: seçili yere ekle, program: seç).
/// Başla bloğu sürüklenmez ve hep en üstte kalır; blok kendi gövdesinin içine bırakılamaz.
/// </summary>
public partial class TaskScreenUI
{
    class DragInfo
    {
        public BlockType type;
        public Block block;            // programdan taşınıyorsa
        public List<Block> from;       // taşınan bloğun listesi
        public VisualElement source;   // taşınan bloğun görünümü
    }

    struct DropSpot
    {
        public List<Block> list;
        public int index;
        public float y; // programArea yerel koordinatı, önizleme yokken
    }

    const float DragThreshold = 8f;
    const float PreviewHeight = 44f;
    const float PreviewMargin = 2f;

    readonly Dictionary<List<Block>, VisualElement> listViews = new();
    readonly List<DropSpot> dropSpots = new();

    bool pressed;
    VisualElement pressedEl;
    Vector2 pressPos, grabOffset;
    System.Func<DragInfo> pendingDrag;
    System.Action pendingClick;

    DragInfo drag;
    VisualElement dragGhost, dropPreview;
    DropSpot? dropTarget;
    Vector2 lastPointer;
    VisualElement slotTarget; // oval sayaç sürüklenirken üzerinde durulan döngü boşluğu

    void RegisterDragHandlers()
    {
        uiRoot.RegisterCallback<PointerMoveEvent>(OnPointerMove, TrickleDown.TrickleDown);
        uiRoot.RegisterCallback<PointerUpEvent>(OnPointerUp, TrickleDown.TrickleDown);
        uiRoot.RegisterCallback<PointerCaptureOutEvent>(_ => { if (pressed) { pressed = false; EndDrag(); } });
        programScroll.RegisterCallback<PointerUpEvent>(_ => ClampScroll(), TrickleDown.TrickleDown);
    }

    /// <summary>Basılınca tıklama ya da sürükleme başlatabilen öğe. makeDrag null ise yalnızca tıklanır.</summary>
    void MakePressable(VisualElement el, System.Func<DragInfo> makeDrag, System.Action onClick)
    {
        el.RegisterCallback<PointerDownEvent>(e =>
        {
            if (running || e.button != 0) return;
            if (e.target is Button) return; // çip, ▲ ▼ ×: kendi işleri var
            // Sayı kutucuğu (sayaç = ___ olsun): tıklayınca yazı imleci girsin, blok sürüklenmesin.
            if (e.target is VisualElement t && (t is TextField || t.GetFirstAncestorOfType<TextField>() != null)) return;
            pressed = true;
            pressedEl = el;
            pressPos = e.position;
            pendingDrag = makeDrag;
            pendingClick = onClick;
            el.AddToClassList("pressed");
            uiRoot.CapturePointer(e.pointerId); // imleç sahneye çıksa da olayları alalım
            e.StopPropagation();
        });
    }

    void OnPointerMove(PointerMoveEvent e)
    {
        if (!pressed) return;
        Vector2 pos = e.position;
        lastPointer = pos;
        if (drag == null)
        {
            if (pendingDrag == null || (pos - pressPos).magnitude < DragThreshold) return;
            BeginDrag(pendingDrag());
        }
        MoveGhost(pos);
        AutoScroll(pos);
        UpdateDropTarget(pos);
    }

    void OnPointerUp(PointerUpEvent e)
    {
        if (!pressed) return;
        pressed = false;
        pressedEl?.RemoveFromClassList("pressed");
        if (uiRoot.HasPointerCapture(e.pointerId)) uiRoot.ReleasePointer(e.pointerId);
        if (drag == null) { pendingClick?.Invoke(); return; }
        Drop(e.position);
        EndDrag();
    }

    // ---------- Sürükleme ----------

    void BeginDrag(DragInfo info)
    {
        drag = info;
        pressedEl?.RemoveFromClassList("pressed");
        ClearMarks();

        Rect src = (info.source ?? pressedEl).worldBound;
        grabOffset = pressPos - src.position;

        dragGhost = new VisualElement { pickingMode = PickingMode.Ignore };
        dragGhost.AddToClassList("drag-ghost");
        dragGhost.AddToClassList(Category(info.type));
        if (info.type == BlockType.CounterValue)
        {
            // Oval sayaç: yapboz gölgesi yok, yalnızca oval.
            dragGhost.AddToClassList("reporter-ghost");
            dragGhost.Add(ReporterPill());
            uiRoot.Add(dragGhost);
            dropSpots.Clear();
            return;
        }
        PuzzleShape.Attach(dragGhost, info.type == BlockType.Start);
        string text = info.block != null
            ? (MainText(info.block) + " " + (ParamText(info.block) ?? "")).Trim()
            : PaletteText(info.type);
        var label = new Label(text) { pickingMode = PickingMode.Ignore };
        label.AddToClassList("palette-block-text");
        dragGhost.Add(label);
        uiRoot.Add(dragGhost);

        if (info.source != null)
        {
            // Taşınan blok elimizde: eski yerinden kalksın, bloklar kapansın.
            // Bırakma yerleri yeni yerleşim hesaplanınca toplanır.
            info.source.AddToClassList("drag-source");
            dropSpots.Clear();
            void OnLayout(GeometryChangedEvent _)
            {
                programArea.UnregisterCallback<GeometryChangedEvent>(OnLayout);
                if (drag != info) return;
                CollectDropSpots();
                UpdateDropTarget(lastPointer);
            }
            programArea.RegisterCallback<GeometryChangedEvent>(OnLayout);
        }
        else CollectDropSpots();
    }

    void MoveGhost(Vector2 pos)
    {
        Vector2 p = uiRoot.WorldToLocal(pos - grabOffset);
        dragGhost.style.left = p.x;
        dragGhost.style.top = p.y;
    }

    void AutoScroll(Vector2 pos)
    {
        Rect r = programScroll.worldBound;
        if (pos.x < r.xMin || pos.x > r.xMax) return;
        Vector2 o = programScroll.scrollOffset;
        if (pos.y < r.yMin + 40f) o.y -= 10f;
        else if (pos.y > r.yMax - 40f) o.y += 10f;
        else return;
        // Sınırların dışına kaydırma: en üstteyken (Başla'nın üstünde) içerik aşağı kayıyordu.
        float max = Mathf.Max(0f, programScroll.contentContainer.layout.height - programScroll.contentViewport.layout.height);
        o.y = Mathf.Clamp(o.y, 0f, max);
        if (o == programScroll.scrollOffset) return;
        programScroll.scrollOffset = o;
    }

    void EndDrag()
    {
        dragGhost?.RemoveFromHierarchy();
        dropPreview?.RemoveFromHierarchy();
        drag?.source?.RemoveFromClassList("drag-source");
        pressedEl?.RemoveFromClassList("pressed");
        dragGhost = null;
        dropTarget = null;
        SetSlotTarget(null);
        ClampScroll();
        drag = null;
        pressedEl = null;
    }

    /// <summary>Kaydırma konumunu içerik sınırlarına çeker (yerleşim güncellendikten sonra).</summary>
    void ClampScroll()
    {
        programScroll.schedule.Execute(() =>
        {
            float max = Mathf.Max(0f, programScroll.contentContainer.layout.height - programScroll.contentViewport.layout.height);
            Vector2 o = programScroll.scrollOffset;
            o.y = Mathf.Clamp(o.y, 0f, max);
            programScroll.scrollOffset = o;
        });
    }

    // ---------- Bırakma yerleri ----------

    void CollectDropSpots()
    {
        dropSpots.Clear();
        if (drag.type == BlockType.Start)
        {
            // Başla yalnızca en üste ve programda yoksa.
            if (!program.StartsWithStart)
                dropSpots.Add(new DropSpot { list = program.blocks, index = 0, y = 0f });
            return;
        }
        CollectList(program.blocks);
    }

    void CollectList(List<Block> list)
    {
        if (!listViews.TryGetValue(list, out VisualElement container)) return;
        // Taşınan blok gizli: konumlar onu saymadan hesaplanır, indeks yine asıl listeye göre.
        int hidden = drag.block != null ? list.IndexOf(drag.block) : -1;
        var visible = new List<Block>(list);
        if (hidden >= 0) visible.RemoveAt(hidden);
        int start = list == program.blocks && program.StartsWithStart ? 1 : 0;
        for (int k = start; k <= visible.Count; k++)
        {
            float y = k == 0
                ? (visible.Count > 0 ? LocalY(views[visible[0]].worldBound.yMin) : LocalY(container.worldBound.yMin) + 4f)
                : LocalY(views[visible[k - 1]].worldBound.yMax);
            int index = hidden >= 0 && k > hidden ? k + 1 : k;
            dropSpots.Add(new DropSpot { list = list, index = index, y = y });
        }
        foreach (Block b in list)
        {
            if (b == drag.block || !b.HasBody) continue; // kendi içine bırakılmasın
            CollectList(b.body);
            if (b.HasElse) CollectList(b.elseBody);
        }
    }

    float LocalY(float worldY) => programArea.WorldToLocal(new Vector2(0f, worldY)).y;

    void UpdateDropTarget(Vector2 pos)
    {
        if (drag.type == BlockType.CounterValue)
        {
            // Oval sayaç yalnızca döngü boşluklarına bırakılır: imlecin altındaki (biraz payla) boşluk.
            VisualElement hit = null;
            programArea.Query(className: "var-slot").ForEach(s =>
            {
                Rect r = s.worldBound;
                r.xMin -= 14f; r.xMax += 14f; r.yMin -= 12f; r.yMax += 12f;
                if (hit == null && r.Contains(pos)) hit = s;
            });
            SetSlotTarget(hit);
            return;
        }
        Rect area = programScroll.worldBound;
        bool over = pos.x > area.xMin - 30f && pos.x < area.xMax + 30f && pos.y > area.yMin - 30f && pos.y < area.yMax + 30f;
        if (!over || dropSpots.Count == 0) { SetDropTarget(null); return; }

        // İmlecin yerini önizleme yokmuş gibi hesapla: önizleme altındaki blokları bir blok aşağı itiyor.
        float y = LocalY(pos.y);
        if (dropTarget is DropSpot cur)
        {
            float h = PreviewHeight + 2f * PreviewMargin;
            if (y > cur.y + h) y -= h;
            else if (y > cur.y) y = cur.y;
        }

        DropSpot best = dropSpots[0];
        float bestD = float.MaxValue;
        foreach (DropSpot s in dropSpots)
        {
            float d = Mathf.Abs(s.y - y);
            if (d < bestD) { bestD = d; best = s; }
        }
        // Sınırda gidip gelmesin: yeni yer, eskisinden belirgin şekilde yakın değilse önizleme yerinde kalır.
        if (dropTarget is DropSpot keep && dropSpots.Exists(x => x.list == keep.list && x.index == keep.index)
            && Mathf.Abs(keep.y - y) < bestD + 8f) return;
        SetDropTarget(best);
    }

    void SetDropTarget(DropSpot? spot)
    {
        if (spot is DropSpot a && dropTarget is DropSpot b && a.list == b.list && a.index == b.index) return;
        dropTarget = spot;
        dropPreview?.RemoveFromHierarchy();
        if (spot is not DropSpot s || !listViews.TryGetValue(s.list, out VisualElement container)) return;

        // Bırakılacak yere yarı saydam yapboz gölgesi girer; altındaki bloklar bir blok aşağı kayar.
        if (dropPreview == null)
        {
            dropPreview = new VisualElement { pickingMode = PickingMode.Ignore };
            dropPreview.AddToClassList("drop-preview");
            PuzzleShape.Attach(dropPreview, false);
            var text = new Label { pickingMode = PickingMode.Ignore };
            text.AddToClassList("palette-block-text");
            dropPreview.Add(text);
        }
        dropPreview.EnableInClassList("puzzle-hat", drag.type == BlockType.Start);
        foreach (VisualElement ch in dropPreview.Children())
            if (ch is Label l) l.text = drag.block != null ? (MainText(drag.block) + " " + (ParamText(drag.block) ?? "")).Trim() : PaletteText(drag.type);
        container.Insert(Mathf.Min(s.index, container.childCount), dropPreview);
    }

    void SetSlotTarget(VisualElement slot)
    {
        if (slotTarget == slot) return;
        slotTarget?.RemoveFromClassList("slot-hover");
        slotTarget = slot;
        slotTarget?.AddToClassList("slot-hover");
    }

    void Drop(Vector2 pos)
    {
        if (drag.type == BlockType.CounterValue)
        {
            if (slotTarget?.userData is Block loop)
            {
                loop.countFromVar = true;
                ClearMarks();
                RebuildProgram();
            }
            else if (programScroll.worldBound.Contains(pos))
                Say("Sayaç bloğunu döngüdeki boş ovale bırak.", DefneMood.Calm);
            return;
        }
        if (dropTarget is not DropSpot s)
        {
            // Programda Başla varken bir Başla daha bırakıldıysa Defne açıklasın.
            if (drag.block == null && drag.type == BlockType.Start && programScroll.worldBound.Contains(pos))
                AddBlock(BlockType.Start);
            return;
        }
        dropPreview?.RemoveFromHierarchy();

        if (drag.block != null)
        {
            int old = drag.from.IndexOf(drag.block);
            int index = s.index;
            if (s.list == drag.from && index > old) index--;
            drag.from.RemoveAt(old);
            s.list.Insert(index, drag.block);
            ClearMarks();
            SelectBlock(drag.block, s.list);
            RebuildProgram();
        }
        else
        {
            insertList = s.list;
            insertIndex = s.index;
            AddBlock(drag.type);
        }
    }
}

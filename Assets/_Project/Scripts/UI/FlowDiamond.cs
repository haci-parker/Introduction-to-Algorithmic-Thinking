using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// Akış şemasında karar (koşul) kutusu: eşkenar dörtgen, içinde soru.
/// Painter2D ile çizilir; renkler USS'den (background yerine --diamond-fill, kenar border-color).
/// </summary>
public class FlowDiamond : VisualElement
{
    static readonly CustomStyleProperty<Color> FillProp = new("--diamond-fill");
    Color fill = new(1f, 0.93f, 0.75f);

    public FlowDiamond(string text)
    {
        AddToClassList("flow-diamond");
        var l = new Label(text) { pickingMode = PickingMode.Ignore };
        l.AddToClassList("flow-diamond-text");
        Add(l);
        generateVisualContent += Draw;
        RegisterCallback<CustomStyleResolvedEvent>(e =>
        {
            if (e.customStyle.TryGetValue(FillProp, out Color c)) fill = c;
            MarkDirtyRepaint();
        });
    }

    void Draw(MeshGenerationContext ctx)
    {
        Rect r = new(Vector2.zero, layout.size);
        if (r.width <= 0 || r.height <= 0) return;
        float m = 2f;
        var p = ctx.painter2D;
        p.BeginPath();
        p.MoveTo(new Vector2(r.center.x, m));
        p.LineTo(new Vector2(r.width - m, r.center.y));
        p.LineTo(new Vector2(r.center.x, r.height - m));
        p.LineTo(new Vector2(m, r.center.y));
        p.ClosePath();
        p.fillColor = fill;
        p.Fill();
        p.strokeColor = resolvedStyle.borderTopColor;
        p.lineWidth = 2f;
        p.lineJoin = LineJoin.Round;
        p.Stroke();
    }
}

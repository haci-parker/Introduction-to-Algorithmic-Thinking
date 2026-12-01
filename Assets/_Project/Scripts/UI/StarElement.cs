using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// Beş köşeli yıldız. Font'ta ★ karakteri olmayabileceği için Painter2D ile çizilir.
/// Dolu / boş hali "filled" sınıfıyla; renkler USS'den (color = dolgu, border-color = kenar).
/// </summary>
public class StarElement : VisualElement
{
    bool filled;

    public bool Filled
    {
        get => filled;
        set { filled = value; EnableInClassList("filled", value); MarkDirtyRepaint(); }
    }

    public StarElement()
    {
        AddToClassList("star");
        generateVisualContent += Draw;
        RegisterCallback<CustomStyleResolvedEvent>(_ => MarkDirtyRepaint());
    }

    void Draw(MeshGenerationContext ctx)
    {
        Rect r = contentRect;
        if (r.width <= 0 || r.height <= 0) return;

        var p = ctx.painter2D;
        Vector2 c = r.center;
        float outer = Mathf.Min(r.width, r.height) * 0.5f;
        float inner = outer * 0.45f;

        p.BeginPath();
        for (int i = 0; i < 10; i++)
        {
            float rad = (i % 2 == 0) ? outer : inner;
            float ang = Mathf.Deg2Rad * (-90f + i * 36f);
            var pt = new Vector2(c.x + Mathf.Cos(ang) * rad, c.y + Mathf.Sin(ang) * rad + outer * 0.06f);
            if (i == 0) p.MoveTo(pt); else p.LineTo(pt);
        }
        p.ClosePath();

        p.fillColor = filled ? resolvedStyle.color : new Color(0, 0, 0, 0);
        p.Fill();
        p.strokeColor = resolvedStyle.borderTopColor;
        p.lineWidth = Mathf.Max(2f, outer * 0.08f);
        p.lineJoin = LineJoin.Round;
        p.Stroke();
    }
}

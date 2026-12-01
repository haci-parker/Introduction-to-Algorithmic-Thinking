using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// Blokları yapboz parçası gibi çizer: üstte girinti (yuva), altta çıkıntı (diş).
/// Alt alta dizilen bloklarda bir bloğun dişi bir sonrakinin yuvasına oturur.
/// Başla bloğu "şapka": üstü yuvarlak, yuvası yok, yalnızca dişi var.
///
/// Renkler USS'ten gelir:
///   --block-fill   dolgu rengi (kategori, çalışıyor, hata)
///   --block-stroke kenar çizgisi (seçili, ipucu, hata); saydamsa çizilmez
/// Bu yüzden yapboz bloklarında background-color ve border kullanılmaz.
/// </summary>
public static class PuzzleShape
{
    public const float Radius = 8f;
    public const float HatRadius = 22f;
    public const float NotchX = 18f;    // yuvanın soldan uzaklığı
    public const float NotchW = 30f;    // üst genişlik
    public const float NotchSlope = 7f; // eğik kenarın yatay payı
    public const float NotchDepth = 8f;

    static readonly CustomStyleProperty<Color> FillProp = new("--block-fill");
    static readonly CustomStyleProperty<Color> StrokeProp = new("--block-stroke");

    class State
    {
        public bool hat;
        public Color fill = Color.gray;
        public Color stroke = Color.clear;
    }

    public static void Attach(VisualElement el, bool hat)
    {
        var s = new State { hat = hat };
        el.AddToClassList("puzzle");
        if (hat) el.AddToClassList("puzzle-hat");
        el.RegisterCallback<CustomStyleResolvedEvent>(e =>
        {
            if (e.customStyle.TryGetValue(FillProp, out var f)) s.fill = f;
            s.stroke = e.customStyle.TryGetValue(StrokeProp, out var st) ? st : Color.clear;
            el.MarkDirtyRepaint();
        });
        el.generateVisualContent += ctx => Draw(ctx, el.layout.width, el.layout.height, s);
    }

    static void Draw(MeshGenerationContext ctx, float w, float h, State s)
    {
        if (w <= 0 || h <= 0) return;
        var p = ctx.painter2D;
        float r = Radius;
        float top = s.hat ? HatRadius : r;
        float a = NotchX, b = NotchX + NotchSlope, c = NotchX + NotchW - NotchSlope, d = NotchX + NotchW;

        p.BeginPath();
        p.MoveTo(new Vector2(0, top));
        p.ArcTo(new Vector2(0, 0), new Vector2(top, 0), top);
        if (!s.hat)
        {
            // üst yuva (içeri girinti)
            p.LineTo(new Vector2(a, 0));
            p.LineTo(new Vector2(b, NotchDepth));
            p.LineTo(new Vector2(c, NotchDepth));
            p.LineTo(new Vector2(d, 0));
        }
        p.LineTo(new Vector2(w - top, 0));
        p.ArcTo(new Vector2(w, 0), new Vector2(w, top), top);
        p.LineTo(new Vector2(w, h - r));
        p.ArcTo(new Vector2(w, h), new Vector2(w - r, h), r);
        // alt diş (dışarı çıkıntı)
        p.LineTo(new Vector2(d, h));
        p.LineTo(new Vector2(c, h + NotchDepth));
        p.LineTo(new Vector2(b, h + NotchDepth));
        p.LineTo(new Vector2(a, h));
        p.LineTo(new Vector2(r, h));
        p.ArcTo(new Vector2(0, h), new Vector2(0, h - r), r);
        p.ClosePath();

        p.fillColor = s.fill;
        p.Fill();
        if (s.stroke.a > 0.01f)
        {
            p.strokeColor = s.stroke;
            p.lineWidth = 3f;
            p.lineJoin = LineJoin.Round;
            p.Stroke();
        }
    }
}

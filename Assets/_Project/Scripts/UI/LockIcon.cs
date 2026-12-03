using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// Küçük asma kilit simgesi (Painter2D). Usta Görevi'nde tarifin verdiği blokların
/// silme düğmesi yerine çizilir: blok silinmez, ama taşınır ve ayarı değişir.
/// Emoji yerine çizim: WebGL fontunda kilit karakteri olmayabilir.
/// </summary>
public static class LockIcon
{
    public static void Attach(VisualElement el)
    {
        el.generateVisualContent += ctx =>
        {
            float w = el.layout.width, h = el.layout.height;
            if (w <= 0 || h <= 0) return;
            var p = ctx.painter2D;
            float cx = w * 0.5f;
            float bodyW = 16f, bodyH = 12f;
            float bodyX = cx - bodyW * 0.5f, bodyY = h * 0.5f - 1f;
            Color ink = new(1f, 1f, 1f, 0.95f);

            // Halka
            p.strokeColor = ink;
            p.lineWidth = 2.6f;
            p.lineCap = LineCap.Round;
            p.BeginPath();
            p.MoveTo(new Vector2(cx - 5f, bodyY));
            p.LineTo(new Vector2(cx - 5f, bodyY - 4f));
            p.Arc(new Vector2(cx, bodyY - 4f), 5f, 180f, 360f);
            p.LineTo(new Vector2(cx + 5f, bodyY));
            p.Stroke();

            // Gövde
            float r = 3f;
            p.fillColor = ink;
            p.BeginPath();
            p.MoveTo(new Vector2(bodyX + r, bodyY));
            p.LineTo(new Vector2(bodyX + bodyW - r, bodyY));
            p.ArcTo(new Vector2(bodyX + bodyW, bodyY), new Vector2(bodyX + bodyW, bodyY + r), r);
            p.LineTo(new Vector2(bodyX + bodyW, bodyY + bodyH - r));
            p.ArcTo(new Vector2(bodyX + bodyW, bodyY + bodyH), new Vector2(bodyX + bodyW - r, bodyY + bodyH), r);
            p.LineTo(new Vector2(bodyX + r, bodyY + bodyH));
            p.ArcTo(new Vector2(bodyX, bodyY + bodyH), new Vector2(bodyX, bodyY + bodyH - r), r);
            p.LineTo(new Vector2(bodyX, bodyY + r));
            p.ArcTo(new Vector2(bodyX, bodyY), new Vector2(bodyX + r, bodyY), r);
            p.ClosePath();
            p.Fill();

            // Anahtar deliği
            p.fillColor = new Color(0.35f, 0.25f, 0.15f, 0.9f);
            p.BeginPath();
            p.Arc(new Vector2(cx, bodyY + bodyH * 0.45f), 1.8f, 0f, 360f);
            p.Fill();
        };
    }
}

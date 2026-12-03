using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// Ekranın sol ya da sağ alt köşesinden yukarı doğru patlayan konfeti (UI Toolkit, parçacık sistemi yok).
/// Her parça küçük bir renkli kutu: hız, yerçekimi, hava direnci, dönme ve sonda solma.
/// WebGL için hafif: tek bir zamanlayıcı, yanda ~70 parça, birkaç saniyede kendini temizler.
/// Renkler oyunun sıcak paletinden; oyuncak renkleri (kırmızı/yeşil/mavi) veri olduğu için baskın değil.
/// </summary>
public static class Confetti
{
    static readonly Color[] Colors =
    {
        new(0.95f, 0.76f, 0.31f), // hardal
        new(0.89f, 0.47f, 0.24f), // turuncu
        new(0.59f, 0.38f, 0.59f), // mor
        new(0.41f, 0.55f, 0.43f), // adaçayı
        new(0.20f, 0.27f, 0.43f), // lacivert
        new(1.00f, 0.94f, 0.80f), // krem
        new(0.93f, 0.55f, 0.60f), // pembe
    };

    class Piece
    {
        public VisualElement el;
        public Vector2 pos, vel;
        public float rot, spin, flip, flipSpeed;
    }

    const float Gravity = 2300f;
    const float Drag = 0.9f;
    const float Life = 3.2f;          // benzetim süresi; gerçek süre Life / Speed
    const float Speed = 2f;           // bütün hareketi hızlandırır (yörünge aynı kalır)
    const float FadeTime = 0.6f;

    public static void Burst(VisualElement root, bool fromLeft, int count = 90)
    {
        float w = root.layout.width, h = root.layout.height;
        if (w <= 0 || h <= 0) return;

        var layer = new VisualElement { pickingMode = PickingMode.Ignore };
        layer.style.position = Position.Absolute;
        layer.style.left = 0; layer.style.top = 0; layer.style.right = 0; layer.style.bottom = 0;
        root.Add(layer);

        var pieces = new List<Piece>(count);
        Vector2 origin = new(fromLeft ? -10f : w + 10f, h * 0.85f);
        for (int i = 0; i < count; i++)
        {
            // Yukarı ve içeri doğru, geniş bir yelpazeyle (20°-85°): ekranın büyük kısmını kaplar.
            float ang = Random.Range(20f, 85f) * Mathf.Deg2Rad;
            float speed = Random.Range(1500f, 2800f);
            var v = new Vector2(Mathf.Cos(ang) * speed * (fromLeft ? 1f : -1f), -Mathf.Sin(ang) * speed);

            var el = new VisualElement { pickingMode = PickingMode.Ignore };
            el.style.position = Position.Absolute;
            el.style.width = Random.Range(14f, 24f);
            el.style.height = Random.Range(22f, 36f);
            el.style.backgroundColor = Colors[Random.Range(0, Colors.Length)];
            el.style.borderTopLeftRadius = el.style.borderTopRightRadius =
                el.style.borderBottomLeftRadius = el.style.borderBottomRightRadius = 2f;
            layer.Add(el);

            pieces.Add(new Piece
            {
                el = el, pos = origin, vel = v,
                rot = Random.Range(0f, 360f), spin = Random.Range(-720f, 720f),
                flip = Random.Range(0f, 6.28f), flipSpeed = Random.Range(8f, 18f),
            });
        }

        float age = 0f;
        IVisualElementScheduledItem tick = null;
        tick = layer.schedule.Execute(() =>
        {
            float dt = Mathf.Min(Time.unscaledDeltaTime, 1f / 30f) * Speed;
            age += dt;
            float alpha = age > Life - FadeTime ? Mathf.Clamp01((Life - age) / FadeTime) : 1f;
            foreach (Piece p in pieces)
            {
                p.vel.y += Gravity * dt;
                p.vel *= 1f / (1f + Drag * dt);
                p.pos += p.vel * dt;
                p.rot += p.spin * dt;
                p.flip += p.flipSpeed * dt;
                p.el.style.left = p.pos.x;
                p.el.style.top = p.pos.y;
                p.el.style.rotate = new Rotate(p.rot);
                // Kağıt gibi dönüp parlasın: yatay ölçek gidip gelir.
                p.el.style.scale = new Scale(new Vector2(Mathf.Cos(p.flip), 1f));
                p.el.style.opacity = alpha;
            }
            if (age >= Life)
            {
                tick.Pause();
                layer.RemoveFromHierarchy();
            }
        }).Every(16);
    }
}

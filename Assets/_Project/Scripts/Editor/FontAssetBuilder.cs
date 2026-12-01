#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.Text;

/// <summary>
/// Assets/_Project/Fonts altındaki TTF'lerden UI Toolkit'in kullandığı dinamik Font Asset'leri üretir.
/// Dinamik: karakterler ihtiyaç oldukça atlasa eklenir, Türkçe karakterler için ayrıca ayar gerekmez.
/// Var olan Font Asset'e dokunmaz. "Bant Ustası > Task sahnesini kur" bunu çağırır.
///
/// Fontlar: Nunito (gövde metni, Regular + Bold, SIL OFL) ve Luckiest Guy (başlıklar, Apache 2.0).
/// </summary>
public static class FontAssetBuilder
{
    const string FontDir = "Assets/_Project/Fonts";
    static readonly string[] Fonts = { "Nunito-Regular", "Nunito-Bold", "LuckiestGuy-Regular" };

    const string FallbackPath = FontDir + "/Fallback SDF.asset";

    public static void EnsureFontAssets()
    {
        bool created = false;

        // Yedek font: Nunito ve Luckiest Guy'da olmayan işaretler (▲ ▼ →) için Unity'nin yerleşik fontu.
        FontAsset fallback = AssetDatabase.LoadAssetAtPath<FontAsset>(FallbackPath);
        if (fallback == null)
        {
            Font builtin = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (builtin != null)
            {
                fallback = Create(builtin, "Fallback", FallbackPath);
                created = true;
            }
        }

        foreach (string name in Fonts)
        {
            string assetPath = $"{FontDir}/{name} SDF.asset";
            if (AssetDatabase.LoadAssetAtPath<FontAsset>(assetPath) != null) continue;

            var font = AssetDatabase.LoadAssetAtPath<Font>($"{FontDir}/{name}.ttf");
            if (font == null) { Debug.LogWarning("Font bulunamadı: " + name); continue; }

            Create(font, name, assetPath);
            created = true;
        }

        // Her ana fonta yedeği bağla (var olan asset'lerde de).
        if (fallback != null)
        {
            foreach (string name in Fonts)
            {
                var fa = AssetDatabase.LoadAssetAtPath<FontAsset>($"{FontDir}/{name} SDF.asset");
                if (fa == null) continue;
                fa.fallbackFontAssetTable ??= new System.Collections.Generic.List<FontAsset>();
                if (fa.fallbackFontAssetTable.Contains(fallback)) continue;
                fa.fallbackFontAssetTable.Add(fallback);
                EditorUtility.SetDirty(fa);
                created = true;
            }
        }

        if (!created) return;
        AssetDatabase.SaveAssets();
        // USS, font dosyaları oluşmadan import edildiyse referansları çözülsün.
        AssetDatabase.ImportAsset("Assets/_Project/Art/UI/TaskScreen.uss", ImportAssetOptions.ForceUpdate);
    }

    static FontAsset Create(Font font, string name, string assetPath)
    {
        FontAsset fa = FontAsset.CreateFontAsset(font);
        fa.name = name + " SDF";
        AssetDatabase.CreateAsset(fa, assetPath);

        // Atlas dokusu ve materyal asset'in içine kaydedilmezse bir sonraki açılışta kaybolur.
        for (int i = 0; i < fa.atlasTextures.Length; i++)
        {
            Texture2D tex = fa.atlasTextures[i];
            if (tex == null) continue;
            tex.name = name + " Atlas" + (i > 0 ? " " + i : "");
            AssetDatabase.AddObjectToAsset(tex, fa);
        }
        if (fa.material != null)
        {
            fa.material.name = name + " Material";
            AssetDatabase.AddObjectToAsset(fa.material, fa);
        }
        EditorUtility.SetDirty(fa);
        return fa;
    }
}
#endif

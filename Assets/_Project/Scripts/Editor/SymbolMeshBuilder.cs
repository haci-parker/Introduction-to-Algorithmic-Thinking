#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Renk körlüğü için oyuncak sembolleri (Docs/GameDesign.md "Oyuncaklar"):
/// kırmızı = üçgen, yeşil = daire, mavi = kare.
/// Sembol, oyuncağın üstünde yatay duran küçük bir rozettir: beyaz yuvarlak zemin + koyu şekil.
/// Mesh'ler Assets/_Project/Art/Models/ToySymbols.asset içine kaydedilir.
/// </summary>
public static class SymbolMeshBuilder
{
    const string AssetPath = "Assets/_Project/Art/Models/ToySymbols.asset";
    public const float BadgeRadius = 0.17f;

    public static (Mesh badge, Mesh triangle, Mesh circle, Mesh square) Build()
    {
        var holder = AssetDatabase.LoadAssetAtPath<Mesh>(AssetPath);
        if (holder != null) AssetDatabase.DeleteAsset(AssetPath);

        Mesh badge = Disc("Badge", BadgeRadius, 32);
        Mesh triangle = Polygon("Triangle", 0.12f, 3, 90f);
        Mesh circle = Disc("Circle", 0.095f, 28);
        Mesh square = Polygon("Square", 0.115f, 4, 45f);

        AssetDatabase.CreateAsset(badge, AssetPath);
        AssetDatabase.AddObjectToAsset(triangle, AssetPath);
        AssetDatabase.AddObjectToAsset(circle, AssetPath);
        AssetDatabase.AddObjectToAsset(square, AssetPath);
        AssetDatabase.SaveAssets();
        return (badge, triangle, circle, square);
    }

    static Mesh Disc(string name, float r, int seg) => Polygon(name, r, seg, 0f);

    // XZ düzleminde, yukarı (+Y) bakan düzgün çokgen. Üçgende bir köşe bant yönüne (+X) bakar.
    static Mesh Polygon(string name, float r, int sides, float startDeg)
    {
        var verts = new List<Vector3> { Vector3.zero };
        for (int i = 0; i < sides; i++)
        {
            float a = Mathf.Deg2Rad * (startDeg - i * 360f / sides);
            verts.Add(new Vector3(Mathf.Cos(a) * r, 0f, Mathf.Sin(a) * r));
        }
        var tris = new List<int>();
        for (int i = 0; i < sides; i++)
        {
            tris.Add(0);
            tris.Add(1 + i);
            tris.Add(1 + (i + 1) % sides);
        }
        var mesh = new Mesh { name = name };
        mesh.SetVertices(verts);
        mesh.SetTriangles(tris, 0);
        var normals = new Vector3[verts.Count];
        for (int i = 0; i < normals.Length; i++) normals[i] = Vector3.up;
        mesh.normals = normals;
        mesh.RecalculateBounds();
        return mesh;
    }
}
#endif

#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

/// <summary>
/// Komut satırından (Tools/unity.sh) çalıştırılan giriş noktaları.
/// Hata olursa Unity'yi 1 koduyla kapatır, böylece script hatayı görür.
/// </summary>
public static class BatchRunner
{
    public static void BuildAll()
    {
        try
        {
            TaskSceneBuilder.Build();
            AssetDatabase.SaveAssets();
        }
        catch (System.Exception e)
        {
            Debug.LogException(e);
            EditorApplication.Exit(1);
        }
    }
}
#endif

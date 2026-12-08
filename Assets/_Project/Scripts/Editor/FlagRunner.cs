#if UNITY_EDITOR
using System;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Unity açıkken dışarıdan (Claude, terminal) bir editor metodunu çalıştırmak için.
/// Logs/run.flag dosyasına "SinifAdi.Metot" yazılır; Unity kodu yeniden yükleyince ya da
/// pencere odaklanınca (birkaç saniyede bir kontrol) metodu çalıştırır, dosyayı siler,
/// sonucu Logs/run.result dosyasına yazar.
/// </summary>
[InitializeOnLoad]
public static class FlagRunner
{
    const string FlagPath = "Logs/run.flag";
    const string ResultPath = "Logs/run.result";
    static double nextCheck;

    static FlagRunner() => EditorApplication.update += Tick;

    static void Tick()
    {
        if (EditorApplication.timeSinceStartup < nextCheck) return;
        nextCheck = EditorApplication.timeSinceStartup + 2;
        if (!File.Exists(FlagPath) || EditorApplication.isCompiling || EditorApplication.isUpdating) return;
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;

        string method = File.ReadAllText(FlagPath).Trim();
        File.Delete(FlagPath);
        string result;
        try
        {
            int dot = method.LastIndexOf('.');
            Type type = null;
            foreach (Assembly a in AppDomain.CurrentDomain.GetAssemblies())
                if ((type = a.GetType(method.Substring(0, dot))) != null) break;
            MethodInfo m = type?.GetMethod(method.Substring(dot + 1), BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
            if (m == null) throw new MissingMethodException(method);
            m.Invoke(null, null);
            result = "OK " + method;
        }
        catch (Exception e)
        {
            result = "HATA " + method + "\n" + (e.InnerException ?? e);
        }
        File.WriteAllText(ResultPath, result);
        Debug.Log("FlagRunner: " + result);
    }
}
#endif

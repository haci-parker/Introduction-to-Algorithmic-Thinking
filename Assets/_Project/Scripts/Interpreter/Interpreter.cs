using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Çalıştırma ayarları (görev verisinden ve arayüzden gelir).</summary>
public class RunOptions
{
    /// <summary>Bölüm 2: program her oyuncak için baştan çalışır (bant boşalana kadar).</summary>
    public bool repeatForEachToy;
    /// <summary>Sonsuz döngü koruması: en fazla bu kadar blok çalışır.</summary>
    public int stepLimit = 500;
}

/// <summary>Bir çalıştırmanın sonucu.</summary>
public class RunResult
{
    public bool finished;        // program sonuna kadar çalıştı (hata ya da durdurma yok)
    public bool stopped;         // kullanıcı durdurdu
    public string error;         // öğrenciye gösterilecek mesaj
    public Block errorBlock;     // hatanın çıktığı blok (editör kırmızı gösterir)
    public int stepsRun;
}

/// <summary>
/// Programı blok blok çalıştırır. Her blok fabrikada bir coroutine'dir; hareket bitince sıradakine geçilir.
/// Hız 1x / 2x / 4x, adım adım modu (her bloktan sonra Step() bekler), adım sınırı.
/// Başla yoksa çalışmaz.
/// </summary>
public class Interpreter : MonoBehaviour
{
    [SerializeField] Factory factory;

    /// <summary>Bir blok başlarken (editör bu bloğu parlatır).</summary>
    public event Action<Block> OnBlockStarted;
    /// <summary>Program bittiğinde (başarılı, hatalı ya da durdurulmuş).</summary>
    public event Action<RunResult> OnFinished;

    public bool IsRunning { get; private set; }
    public bool StepMode { get; set; }
    public bool IsWaitingForStep { get; private set; }
    public int Counter { get; private set; }

    public float Speed
    {
        get => factory.SpeedMultiplier;
        set => factory.SpeedMultiplier = Mathf.Max(0.1f, value);
    }

    RunOptions options;
    RunResult result;
    bool stepRequested;
    bool stopRequested;

    public const string NoStartMessage = "Programın başında Başla bloğu yok. Başla'yı en üste koy.";

    /// <summary>Programı çalıştırır. Zaten çalışıyorsa hiçbir şey yapmaz.</summary>
    public bool Run(BlockProgram program, RunOptions runOptions = null)
    {
        if (IsRunning) return false;
        options = runOptions ?? new RunOptions();
        result = new RunResult();
        Counter = 0;
        stepRequested = stopRequested = false;

        if (program == null || !program.StartsWithStart)
        {
            result.error = NoStartMessage;
            OnFinished?.Invoke(result);
            return false;
        }

        StartCoroutine(RunRoutine(program));
        return true;
    }

    /// <summary>Adım adım modunda bir sonraki bloğa geç.</summary>
    public void Step() => stepRequested = true;

    /// <summary>Çalışmayı durdurur. Fabrikanın durumu olduğu gibi kalır.</summary>
    public void Stop()
    {
        if (!IsRunning) return;
        stopRequested = true;
    }

    /// <summary>
    /// Hemen durdurur (Sıfırla, aşama değişimi). Fabrika Load/Clear ile kendi coroutine'lerini
    /// durdurduğunda yorumlayıcı beklemede kalmasın diye kendi coroutine'lerini de keser.
    /// </summary>
    public void Abort()
    {
        StopAllCoroutines();
        if (!IsRunning) return;
        IsRunning = false;
        IsWaitingForStep = false;
        StepMode = false;
        result.stopped = true;
        OnFinished?.Invoke(result);
    }

    bool Aborted => result.error != null || stopRequested;

    IEnumerator RunRoutine(BlockProgram program)
    {
        IsRunning = true;
        // Başla'yı da göster (adım adım modunda öğrenci başlangıcı görür).
        yield return Execute(program.blocks[0]);

        var rest = program.blocks.GetRange(1, program.blocks.Count - 1);
        if (options.repeatForEachToy)
        {
            while (!Aborted && (factory.BeltCount > 0 || factory.OnTable != null))
            {
                int before = factory.BeltCount + (factory.OnTable != null ? 1 : 0);
                yield return RunList(rest);
                int after = factory.BeltCount + (factory.OnTable != null ? 1 : 0);
                if (!Aborted && after >= before)
                {
                    // Program hiçbir oyuncağı işlemedi: sonsuza kadar dönerdi.
                    Fail(null, "Program bir tur çalıştı ama hiçbir oyuncak kutuya gitmedi. Gönder bloğun var mı?");
                }
            }
        }
        else
        {
            yield return RunList(rest);
        }

        result.stopped = stopRequested;
        result.finished = !Aborted;
        IsRunning = false;
        IsWaitingForStep = false;
        OnFinished?.Invoke(result);
    }

    IEnumerator RunList(List<Block> list)
    {
        foreach (Block b in list)
        {
            if (Aborted) yield break;
            yield return Execute(b);
        }
    }

    IEnumerator Execute(Block b)
    {
        if (Aborted) yield break;
        if (++result.stepsRun > options.stepLimit)
        {
            Fail(b, "Program çok uzun sürdü. Döngün hiç bitmiyor olabilir.");
            yield break;
        }

        OnBlockStarted?.Invoke(b);

        switch (b.type)
        {
            case BlockType.Start:
                yield return null;
                break;

            case BlockType.Take: yield return Command(b, factory.Take()); break;
            case BlockType.Mold: yield return Command(b, factory.Mold(b.toyType)); break;
            case BlockType.Paint: yield return Command(b, factory.Paint(b.color)); break;
            case BlockType.Send: yield return Command(b, factory.Send(b.bin)); break;

            case BlockType.Increment:
                Counter++;
                yield return null;
                break;

            case BlockType.ResetCounter:
                Counter = 0;
                yield return null;
                break;

            case BlockType.If:
            {
                if (b.condition == null) { Fail(b, "Eğer bloğunun koşulu boş."); yield break; }
                if (b.condition.NeedsToy && factory.OnTable == null)
                {
                    Fail(b, "Masada bakılacak oyuncak yok. Önce malzemeyi al.");
                    yield break;
                }
                bool ok = b.condition.Evaluate(factory.OnTable, Counter);
                yield return WaitStep();
                yield return RunList(ok ? b.body : b.elseBody);
                yield break; // alt bloklar kendi adımlarını bekledi
            }

            case BlockType.Repeat:
                yield return WaitStep();
                for (int i = 0; i < b.count && !Aborted; i++)
                {
                    yield return RunList(b.body);
                    yield return null; // boş gövdede bile her turda bir kare bekle
                }
                yield break;

            case BlockType.RepeatUntilEmpty:
                yield return WaitStep();
                while (!Aborted && factory.BeltCount > 0)
                {
                    int before = factory.BeltCount;
                    yield return RunList(b.body);
                    if (!Aborted && factory.BeltCount >= before)
                    {
                        Fail(b, "Bant hiç azalmıyor, döngü bitmez. Döngünün içine 'Sıradaki malzemeyi al' koy.");
                        yield break;
                    }
                }
                yield break;
        }

        yield return WaitStep();
    }

    IEnumerator Command(Block b, IEnumerator command)
    {
        yield return factory.StartCoroutine(command);
        if (factory.LastError != null) Fail(b, factory.LastError);
    }

    IEnumerator WaitStep()
    {
        if (!StepMode || Aborted) yield break;
        IsWaitingForStep = true;
        stepRequested = false;
        while (!stepRequested && !stopRequested && StepMode) yield return null;
        IsWaitingForStep = false;
    }

    void Fail(Block b, string message)
    {
        if (result.error != null) return;
        result.error = message;
        result.errorBlock = b;
    }
}

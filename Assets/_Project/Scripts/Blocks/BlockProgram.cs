using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Öğrencinin programı: Başla ile başlayan blok listesi (ağaç).
/// JSON'a kaydedilebilir. JsonUtility iç içe listeleri desteklemediği için
/// ağaç kaydedilirken düz listeye çevrilir (her blok ebeveyninin sırasını tutar).
/// </summary>
public class BlockProgram
{
    public List<Block> blocks = new();

    public BlockProgram(params Block[] blocks) { this.blocks.AddRange(blocks); }

    public bool StartsWithStart => blocks.Count > 0 && blocks[0].type == BlockType.Start;

    /// <summary>Ağaçtaki bütün blokların sayısı (Başla dahil).</summary>
    public int CountBlocks()
    {
        int n = 0;
        void Walk(List<Block> list) { foreach (Block b in list) { n++; Walk(b.body); Walk(b.elseBody); } }
        Walk(blocks);
        return n;
    }

    // ---- JSON ----

    [Serializable]
    class FlatBlock
    {
        public Block block;
        public int parent = -1;   // -1: kök
        public bool inElse;       // ebeveynin değilse kısmında mı
    }

    [Serializable]
    class FlatProgram { public List<FlatBlock> items = new(); }

    public string ToJson(bool pretty = false)
    {
        var flat = new FlatProgram();
        void Walk(List<Block> list, int parent, bool inElse)
        {
            foreach (Block b in list)
            {
                int index = flat.items.Count;
                flat.items.Add(new FlatBlock { block = b, parent = parent, inElse = inElse });
                Walk(b.body, index, false);
                Walk(b.elseBody, index, true);
            }
        }
        Walk(blocks, -1, false);
        return JsonUtility.ToJson(flat, pretty);
    }

    public static BlockProgram FromJson(string json)
    {
        var flat = JsonUtility.FromJson<FlatProgram>(json);
        var program = new BlockProgram();
        if (flat?.items == null) return program;

        foreach (FlatBlock f in flat.items)
        {
            f.block.body ??= new List<Block>();
            f.block.elseBody ??= new List<Block>();
        }
        foreach (FlatBlock f in flat.items)
        {
            if (f.parent < 0) program.blocks.Add(f.block);
            else if (f.inElse) flat.items[f.parent].block.elseBody.Add(f.block);
            else flat.items[f.parent].block.body.Add(f.block);
        }
        return program;
    }
}

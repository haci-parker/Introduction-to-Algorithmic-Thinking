import alignJson from "../../public/audio/Bolum2.align.json";
import raw from "./bolum2.json";
import { Align, applyAlign, AudioChunk, buildTimeline, Segment, Timeline } from "../timeline";

// Cümleler bolum2.json'da; metin Docs/Videos/Bolum2_seslendirme.txt ile birebir aynı olmalı.
const RAW: Segment[] = (raw as { id: string; sentences: [string, string][] }[]).map((s) => ({
  id: s.id,
  sentences: s.sentences.map(([id, text]) => ({ id, text })),
  tail: s.id === "B2-09" ? 3 : undefined,
}));

// Sese eklenen sessizlikler (sn): videoyu ~5 dakikaya tamamlar, animasyonlara nefes aldırır.
export const PAUSES: Record<string, number> = {
  "B2-01/merhaba": 2,
  "B2-01/tarayici": 1.5,
  "B2-01/karar": 1.5,
  "B2-02/sabah": 3.5,
  "B2-02/verdin": 1.5,
  "B2-02/tanim": 2,
  "B2-03/eger": 3.5,
  "B2-03/fabrika": 2,
  "B2-03/degilse": 1.5,
  "B2-03/sira": 1.5,
  "B2-03/dogru": 2,
  "B2-04/yetmez": 3.5,
  "B2-04/park": 1,
  "B2-04/hayir": 1,
  "B2-04/fabrika": 2,
  "B2-04/mavi": 1.5,
  "B2-04/yalniz": 1.5,
  "B2-05/veya": 3.5,
  "B2-05/yok": 1,
  "B2-05/deneyelim": 2,
  "B2-05/buSefer": 1.5,
  "B2-05/gordun": 2.5,
  "B2-06/daha": 3.5,
  "B2-06/bozuk": 1.5,
  "B2-06/musteri": 1.5,
  "B2-06/yukaridan": 2.5,
  "B2-07/hatirla": 3.5,
  "B2-07/ok": 1.5,
  "B2-08/toparla": 3.5,
  "B2-09/asamalar": 3.5,
  "B2-09/usta": 2,
  "B2-09/adim": 1.5,
  "B2-09/oda": 2,
};

export const ALIGN = alignJson as unknown as Align;
const aligned = applyAlign(RAW, ALIGN, PAUSES);
export const SEGMENTS: Segment[] = aligned.segments;
export const AUDIO_CHUNKS: AudioChunk[] = aligned.chunks;
export const TL: Record<string, Timeline> = Object.fromEntries(SEGMENTS.map((s) => [s.id, buildTimeline(s)]));

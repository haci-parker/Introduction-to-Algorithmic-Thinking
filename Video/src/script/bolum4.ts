import alignJson from "../../public/audio/Bolum4.align.json";
import raw from "./bolum4.json";
import { Align, applyAlign, AudioChunk, buildTimeline, Segment, Timeline } from "../timeline";

// Cümleler bolum4.json'da; metin Docs/Videos/Bolum4_seslendirme.txt ile birebir aynı olmalı.
const RAW: Segment[] = (raw as { id: string; sentences: [string, string][] }[]).map((s) => ({
  id: s.id,
  sentences: s.sentences.map(([id, text]) => ({ id, text })),
  tail: s.id === "B4-08" ? 3 : undefined,
}));

// Sese eklenen sessizlikler (sn): videoyu ~5 dakikaya tamamlar, animasyonlara nefes aldırır.
export const PAUSES: Record<string, number> = {
  "B4-01/merhaba": 2,
  "B4-01/son": 1.5,
  "B4-01/kamyon": 1.5,
  "B4-01/sorun": 1.5,
  "B4-01/defne": 2,
  "B4-02/skor": 3.5,
  "B4-02/bir": 0.5,
  "B4-02/iki": 1.5,
  "B4-02/ayni": 1.5,
  "B4-02/ad": 1.5,
  "B4-02/kutu": 1.5,
  "B4-02/degis": 2,
  "B4-03/tek": 3.5,
  "B4-03/tabela": 2,
  "B4-03/blok": 1.5,
  "B4-03/dort": 2,
  "B4-03/yedi": 2,
  "B4-03/tekSayi": 1,
  "B4-04/peki": 3.5,
  "B4-04/kere": 2,
  "B4-04/dortBes": 2.5,
  "B4-04/guzel": 0.5,
  "B4-04/iki": 2,
  "B4-04/yarin": 1.5,
  "B4-04/yalniz": 2.5,
  "B4-05/dikkat": 3.5,
  "B4-05/yukari": 2,
  "B4-05/altinda": 2.5,
  "B4-05/sifirKez": 2,
  "B4-05/sonra": 0.5,
  "B4-05/kural": 2.5,
  "B4-06/tahmin": 3.5,
  "B4-06/yedi": 1,
  "B4-06/program": 2,
  "B4-06/dortKez": 3,
  "B4-06/sonuc": 2.5,
  "B4-06/akis": 2,
  "B4-06/alt": 0.5,
  "B4-07/toparla": 3.5,
  "B4-08/asamalar": 3.5,
  "B4-08/surukle": 1.5,
  "B4-08/usta": 1.5,
  "B4-08/adim": 1.5,
  "B4-08/oda": 2,
};

export const ALIGN = alignJson as unknown as Align;
const aligned = applyAlign(RAW, ALIGN, PAUSES);
export const SEGMENTS: Segment[] = aligned.segments;
export const AUDIO_CHUNKS: AudioChunk[] = aligned.chunks;
export const TL: Record<string, Timeline> = Object.fromEntries(SEGMENTS.map((s) => [s.id, buildTimeline(s)]));

import alignJson from "../../public/audio/Bolum1.align.json";
import raw from "./bolum1.json";
import { Align, applyAlign, AudioChunk, buildTimeline, Segment, Timeline } from "../timeline";

// Cümleler bolum1.json'da; metin Docs/Videos/Bolum1_seslendirme.txt ile birebir aynı olmalı.
const RAW: Segment[] = (raw as { id: string; sentences: [string, string][] }[]).map((s) => ({
  id: s.id,
  sentences: s.sentences.map(([id, text]) => ({ id, text })),
  tail: s.id === "B1-08" ? 3 : undefined,
}));

// Sese eklenen sessizlikler (sn): videoyu ~5 dakikaya tamamlar, animasyonlara nefes aldırır.
// Bir sahnenin ilk cümlesine yazılan sessizlik sahne geçişine düşer.
export const PAUSES: Record<string, number> = {
  "B1-01/merhaba": 2,
  "B1-02/soru1": 3.5,
  "B1-02/adim": 1.5,
  "B1-02/tanim": 1.5,
  "B1-03/bas": 3.5,
  "B1-03/fabrika": 2,
  "B1-04/buyuk": 3.5,
  "B1-04/basla": 1.5,
  "B1-04/gordun": 2,
  "B1-05/degisirse": 3.5,
  "B1-05/hayir": 1,
  "B1-05/fabrika": 1.5,
  "B1-05/plastik": 1.5,
  "B1-06/giris1": 3.5,
  "B1-06/oval1": 1.5,
  "B1-06/oku": 1,
  "B1-06/kare1": 1.5,
  "B1-06/fab1": 1.5,
  "B1-07/toparla": 3.5,
  "B1-07/dort": 1,
  "B1-08/asamalar": 3.5,
  "B1-08/oda": 2,
};

export const ALIGN = alignJson as unknown as Align;
const aligned = applyAlign(RAW, ALIGN, PAUSES);
export const SEGMENTS: Segment[] = aligned.segments;
export const AUDIO_CHUNKS: AudioChunk[] = aligned.chunks;
export const TL: Record<string, Timeline> = Object.fromEntries(SEGMENTS.map((s) => [s.id, buildTimeline(s)]));

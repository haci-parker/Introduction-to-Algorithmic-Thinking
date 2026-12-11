import alignJson from "../../public/audio/Bolum3.align.json";
import raw from "./bolum3.json";
import { Align, applyAlign, AudioChunk, buildTimeline, Segment, Timeline } from "../timeline";

// Cümleler bolum3.json'da; metin Docs/Videos/Bolum3_seslendirme.txt ile birebir aynı olmalı.
const RAW: Segment[] = (raw as { id: string; sentences: [string, string][] }[]).map((s) => ({
  id: s.id,
  sentences: s.sentences.map(([id, text]) => ({ id, text })),
  tail: s.id === "B3-09" ? 3 : undefined,
}));

// Sese eklenen sessizlikler (sn): videoyu ~5 dakikaya tamamlar, animasyonlara nefes aldırır.
export const PAUSES: Record<string, number> = {
  "B3-01/merhaba": 2,
  "B3-01/siparis": 1.5,
  "B3-01/hatirla": 1.5,
  "B3-01/fikir": 1.5,
  "B3-02/merdiven": 3.5,
  "B3-02/bas1": 1,
  "B3-02/bas2": 1,
  "B3-02/bas3": 1,
  "B3-02/ayri": 1.5,
  "B3-02/tanim": 2,
  "B3-03/alti": 3.5,
  "B3-03/yirmidort": 2,
  "B3-03/icine": 1.5,
  "B3-03/bukadar": 2,
  "B3-03/tur": 2,
  "B3-03/durur": 1.5,
  "B3-04/bilemeyiz": 3.5,
  "B3-04/dortKez": 1.5,
  "B3-04/yediKez": 1.5,
  "B3-04/yeni": 2.5,
  "B3-04/doner": 2,
  "B3-04/yemek": 1.5,
  "B3-05/hangisi": 3.5,
  "B3-05/bilmiyorsan": 1.5,
  "B3-06/birlestir": 3.5,
  "B3-06/eger": 1.5,
  "B3-06/herTur": 1.5,
  "B3-06/secer": 1.5,
  "B3-07/dikkat": 3.5,
  "B3-07/azalmaz": 2,
  "B3-07/ok": 2.5,
  "B3-07/herTurda": 2,
  "B3-08/toparla": 3.5,
  "B3-09/asamalar": 3.5,
  "B3-09/ikinci": 1.5,
  "B3-09/usta": 2,
  "B3-09/adim": 1.5,
  "B3-09/oda": 2,
};

export const ALIGN = alignJson as unknown as Align;
const aligned = applyAlign(RAW, ALIGN, PAUSES);
export const SEGMENTS: Segment[] = aligned.segments;
export const AUDIO_CHUNKS: AudioChunk[] = aligned.chunks;
export const TL: Record<string, Timeline> = Object.fromEntries(SEGMENTS.map((s) => [s.id, buildTimeline(s)]));

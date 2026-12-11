import { FPS } from "./theme";

// Bir video parçası (B1-02 gibi) cümlelerden oluşur. Animasyonlar saniyeye değil cümleye bağlanır:
// "oval" cümlesi başlayınca oval belirir.
//
// Ses yokken süreler metin uzunluğundan tahmin edilir. Bütün bölüm tek ses dosyası olunca
// (public/audio/Bolum1.mp3) Whisper'dan çıkan cümle başlangıçları public/audio/Bolum1.align.json'a
// yazılır; applyAlign her parçanın sesin hangi saniyesinde başladığını ve cümle zamanlarını doldurur.

export type Sentence = {
  id: string; // animasyonların bağlandığı ad
  text: string; // seslendirme metni = altyazı
};

export type Segment = {
  id: string; // "B1-02"
  sentences: Sentence[];
  tail?: number; // tahmin modunda son cümleden sonra bırakılan süre (sn)
  // Hizalama (ses gelince):
  times?: number[]; // her cümlenin başlangıcı, parçanın başından itibaren (sn)
  ends?: number[]; // her cümlenin bitişi, parçanın başından itibaren (sn)
  length?: number; // parçanın toplam süresi (sn)
};

const SEC_PER_CHAR = 0.068; // ~125 kelime/dk, sakin anlatım
const GAP = 0.45; // cümleler arası nefes
const LEAD = 0.6; // parçanın başında ilk cümleden önceki süre

export type Timeline = {
  start: (id: string) => number; // cümlenin başladığı kare
  end: (id: string) => number; // cümlenin bittiği kare
  at: (id: string, offsetSec?: number) => number;
  spans: { id: string; text: string; from: number; to: number }[];
  duration: number; // kare
};

export const buildTimeline = (seg: Segment): Timeline => {
  const spans: Timeline["spans"] = [];
  let t = LEAD;
  seg.sentences.forEach((s, i) => {
    let from: number;
    let to: number;
    if (seg.times && seg.ends) {
      from = seg.times[i];
      to = seg.ends[i];
    } else {
      from = t;
      to = from + s.text.length * SEC_PER_CHAR;
      t = to + GAP;
    }
    spans.push({ id: s.id, text: s.text, from: Math.round(from * FPS), to: Math.round(to * FPS) });
  });
  const last = spans[spans.length - 1];
  const duration = seg.length !== undefined ? Math.round(seg.length * FPS) : last.to + Math.round((seg.tail ?? 1.5) * FPS);
  const find = (id: string) => {
    const s = spans.find((x) => x.id === id);
    if (!s) throw new Error(`Cümle yok: ${seg.id}/${id}`);
    return s;
  };
  return {
    start: (id) => find(id).from,
    end: (id) => find(id).to,
    at: (id, offsetSec = 0) => find(id).from + Math.round(offsetSec * FPS),
    spans,
    duration,
  };
};

// Hizalama dosyası: { audio, duration, sentences: { "B1-02/soru1": [başlangıç, bitiş], ... } } (saniye, sesin başından).
export type Align = {
  audio: string | null;
  duration?: number;
  sentences: Record<string, [number, number]>;
};

// Sesin parçası: orijinal sesin [from, to] aralığı, videoda `at` saniyesinde çalar.
export type AudioChunk = { from: number; to: number; at: number };

// Parçaları sesin zamanlarına oturtur.
// pauses: { "B1-02/adim": 1.5 } → o cümleden önce sese 1,5 sn sessizlik eklenir (video 5 dk olsun,
// animasyonlar nefes alsın). Ses, sessizlik noktalarından kesilip parça parça yerleştirilir (chunks).
// Bir parçanın ilk cümlesinden önceki sessizliğin yarısı önceki sahnenin sonuna, yarısı yeni sahnenin
// başına düşer.
export const applyAlign = (
  segs: Segment[],
  align: Align,
  pauses: Record<string, number> = {},
  tail = 4,
): { segments: Segment[]; chunks: AudioChunk[] } => {
  if (!align.audio) return { segments: segs, chunks: [] };
  const get = (key: string) => {
    const v = align.sentences[key];
    if (!v) throw new Error(`Hizalama eksik: ${key}`);
    return v;
  };

  // Cümlelerin yeni zamanları ve sesin kesileceği yerler.
  const keys = segs.flatMap((seg) => seg.sentences.map((s) => `${seg.id}/${s.id}`));
  const moved: Record<string, [number, number]> = {};
  const chunks: AudioChunk[] = [];
  let shift = 0;
  let cutFrom = 0; // şu anki ses parçasının orijinal başlangıcı
  let cutAt = 0; // o parçanın videodaki yeri
  let prevEnd = 0;
  keys.forEach((key) => {
    const [s, e] = get(key);
    const p = pauses[key] ?? 0;
    if (p > 0) {
      const cut = prevEnd > 0 ? (prevEnd + s) / 2 : 0;
      if (cut > cutFrom) chunks.push({ from: cutFrom, to: cut, at: cutAt });
      shift += p;
      cutFrom = cut;
      cutAt = cut + shift;
    }
    moved[key] = [s + shift, e + shift];
    prevEnd = e;
  });
  chunks.push({ from: cutFrom, to: align.duration ?? prevEnd + 1, at: cutAt });

  const starts = segs.map((seg, i) => {
    if (i === 0) return 0;
    const key = `${seg.id}/${seg.sentences[0].id}`;
    return Math.max(0, moved[key][0] - LEAD - (pauses[key] ?? 0) / 2);
  });
  const total = (align.duration ?? prevEnd) + shift + tail;
  const segments = segs.map((seg, i) => {
    const s0 = starts[i];
    const next = i + 1 < segs.length ? starts[i + 1] : total;
    const pair = seg.sentences.map((s) => moved[`${seg.id}/${s.id}`]);
    return { ...seg, times: pair.map((p) => p[0] - s0), ends: pair.map((p) => p[1] - s0), length: next - s0 };
  });
  return { segments, chunks };
};

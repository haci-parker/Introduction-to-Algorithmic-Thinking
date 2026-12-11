import React from "react";
import { AbsoluteFill, interpolate, useCurrentFrame } from "remotion";
import { Background, Card, Pop, Subtitles, fadeOut, usePop } from "../components/common";
import { CondChip, GameBlock, IfBlock } from "../components/blocks";
import { Item, ItemKind, ToyColor } from "../components/factory";
import { OpPill, YesNo } from "../components/quality";
import { TL } from "../script/bolum2";
import { Timeline } from "../timeline";
import { C, F, upper } from "../theme";

const clamp = { extrapolateLeft: "clamp" as const, extrapolateRight: "clamp" as const };

type Toy = { kind: ItemKind; color: ToyColor; name: string };
const TOYS: Toy[] = [
  { kind: "car", color: "red", name: "Kırmızı araba" },
  { kind: "ball", color: "red", name: "Kırmızı top" },
  { kind: "car", color: "blue", name: "Mavi araba" },
  { kind: "duck", color: "green", name: "Yeşil ördek" },
];
const isRed = (t: Toy) => t.color === "red";
const isCar = (t: Toy) => t.kind === "car";

type Cfg = {
  seg: "B2-04" | "B2-05";
  op: "VE" | "VEYA";
  title: { id: string; text: string };
  cards: { id: string; q1: string; q2: string }; // iki soru kartı
  answers: string; // cevapların geldiği cümle (1. evet, 2. hayır)
  result: { askId: string; ask: string; id: string; text: string; yes: boolean };
  rule: { id: string; text: string };
  phase2: string; // fabrika kısmının başladığı cümle
  reveal: { toy: number; at: number }[]; // kare
  compare?: { id: string; glowId: string };
};

const QCard: React.FC<{ q: string; yes: boolean; ansAt: number; from: number }> = ({ q, yes, ansAt, from }) => {
  const p = usePop(ansAt, 10);
  return (
    <Pop from={from}>
      <Card style={{ padding: "22px 30px", display: "flex", alignItems: "center", gap: 20, minWidth: 440 }}>
        <div style={{ fontSize: 44, fontWeight: 800, flex: 1 }}>{q}</div>
        <div style={{ width: 64, height: 64 }}>{useCurrentFrame() >= ansAt && <YesNo yes={yes} size={64} p={p} />}</div>
      </Card>
    </Pop>
  );
};

const LogicScene: React.FC<{ cfg: Cfg }> = ({ cfg }) => {
  const frame = useCurrentFrame();
  const tl: Timeline = TL[cfg.seg];
  const p2 = tl.start(cfg.phase2);
  const p1Out = fadeOut(frame, p2 - 10, 12);
  const resPop = usePop(tl.start(cfg.result.id), 10);
  const rulePop = usePop(tl.start(cfg.rule.id));
  const pass = (t: Toy) => (cfg.op === "VE" ? isRed(t) && isCar(t) : isRed(t) || isCar(t));

  return (
    <Background>
      {frame < p2 + 4 && (
        <AbsoluteFill style={{ opacity: p1Out }}>
          <Pop from={tl.start(cfg.title.id)} style={{ position: "absolute", left: 0, right: 0, top: 70, textAlign: "center" }}>
            <div style={{ fontFamily: F.title, fontSize: 80, color: C.brown }}>{upper(cfg.title.text)}</div>
          </Pop>
          <div style={{ position: "absolute", left: 0, right: 0, top: 240, display: "flex", justifyContent: "center", alignItems: "center", gap: 30 }}>
            <QCard q={cfg.cards.q1} yes ansAt={tl.at(cfg.answers, 0.2)} from={tl.at(cfg.cards.id, 0.8)} />
            <Pop from={tl.at(cfg.cards.id, 1.4)}>
              <OpPill text={cfg.op} size={56} />
            </Pop>
            <QCard q={cfg.cards.q2} yes={false} ansAt={tl.at(cfg.answers, 1.3)} from={tl.at(cfg.cards.id, 2.0)} />
          </div>
          <Pop from={tl.start(cfg.result.askId)} style={{ position: "absolute", left: 0, right: 0, top: 430, display: "flex", justifyContent: "center" }}>
            <div style={{ display: "flex", alignItems: "center", gap: 24, padding: "16px 36px", borderRadius: 24, backgroundColor: C.lilac, border: `5px solid ${C.brown}` }}>
              <div style={{ fontSize: 46, fontWeight: 800 }}>{cfg.result.ask}</div>
              {frame >= tl.start(cfg.result.id) && (
                <div style={{ display: "flex", alignItems: "center", gap: 14, transform: `scale(${0.6 + 0.4 * resPop})` }}>
                  <YesNo yes={cfg.result.yes} size={64} />
                  <div style={{ fontFamily: F.title, fontSize: 56, color: C.ink }}>{upper(cfg.result.text)}</div>
                </div>
              )}
            </div>
          </Pop>
          <div style={{ position: "absolute", left: 0, right: 0, top: 610, display: "flex", justifyContent: "center", opacity: Math.min(1, rulePop * 1.4), transform: `scale(${0.8 + 0.2 * rulePop})` }}>
            <Card style={{ padding: "18px 40px", display: "flex", alignItems: "center", gap: 24, border: `5px solid ${C.ink}` }}>
              <OpPill text={cfg.op} size={48} />
              <div style={{ fontSize: 46, fontWeight: 800 }}>{cfg.rule.text}</div>
            </Card>
          </div>
        </AbsoluteFill>
      )}

      {frame >= p2 - 2 && <FactoryPart cfg={cfg} pass={pass} />}
      <Subtitles tl={tl} />
    </Background>
  );
};

const FactoryPart: React.FC<{ cfg: Cfg; pass: (t: Toy) => boolean }> = ({ cfg, pass }) => {
  const frame = useCurrentFrame();
  const tl = TL[cfg.seg];
  const p2 = tl.start(cfg.phase2);
  const inA = cfg.reveal.filter((r) => pass(TOYS[r.toy]) && frame >= r.at + 40).length;
  const cmp = cfg.compare ? usePopSafe(tl.start(cfg.compare.id)) : 0;
  const glow = cfg.compare ? interpolate(frame, [tl.start(cfg.compare.glowId), tl.start(cfg.compare.glowId) + 8], [0, 1], clamp) : 0;
  const gridOut = cfg.compare ? fadeOut(frame, tl.start(cfg.compare.id) - 8, 10) : 1;

  return (
    <AbsoluteFill>
      <Pop from={p2} style={{ position: "absolute", left: 60, top: 150 }}>
        <IfBlock
          width={640}
          cond={
            <>
              <CondChip text="kırmızı mı?" />
              <CondChip text={cfg.op} kind="op" />
              <CondChip text="araba mı?" />
            </>
          }
          then={<GameBlock cat="send" label="Gönder → A" width={380} />}
          otherwise={<GameBlock cat="send" label="Gönder → B" width={380} />}
          glowHead={interpolate(frame, [p2 + 6, p2 + 14, tl.end(cfg.phase2), tl.end(cfg.phase2) + 10], [0, 1, 1, 0], clamp)}
        />
      </Pop>

      <div style={{ position: "absolute", left: 740, top: 120, display: "grid", gridTemplateColumns: "330px 330px", gap: 24, opacity: gridOut }}>
        {TOYS.map((t, i) => {
          const r = cfg.reveal.find((x) => x.toy === i)!;
          return <ToyCheck key={i} t={t} at={r.at} op={cfg.op} pass={pass(t)} />;
        })}
      </div>

      <Pop from={p2 + 10} style={{ position: "absolute", left: 1490, top: 220, opacity: gridOut }}>
        <Card style={{ width: 330, padding: "24px 20px", textAlign: "center", border: `5px solid ${C.navy}` }}>
          <div style={{ fontFamily: F.title, fontSize: 46, color: C.navy }}>{upper("A kutusu")}</div>
          <div style={{ fontFamily: F.title, fontSize: 150, color: C.ink, lineHeight: 1.1 }}>{inA}</div>
          <div style={{ fontSize: 32, fontWeight: 800 }}>oyuncak</div>
        </Card>
      </Pop>

      {cfg.compare && frame >= tl.start(cfg.compare.id) - 4 && (
        <div style={{ position: "absolute", left: 720, right: 60, top: 230, display: "flex", justifyContent: "center", gap: 40, opacity: Math.min(1, cmp * 1.4), transform: `scale(${0.8 + 0.2 * cmp})` }}>
          {[
            { op: "VE", n: 1 },
            { op: "VEYA", n: 3 },
          ].map((c) => (
            <Card key={c.op} style={{ width: 420, padding: "30px 20px", display: "flex", flexDirection: "column", alignItems: "center", gap: 14 }}>
              <OpPill text={c.op} size={60} glow={glow} />
              <div style={{ fontSize: 40, fontWeight: 800, marginTop: 10 }}>A kutusuna</div>
              <div style={{ fontFamily: F.title, fontSize: 140, lineHeight: 1, color: C.ink }}>{c.n}</div>
              <div style={{ fontSize: 40, fontWeight: 800 }}>oyuncak</div>
            </Card>
          ))}
        </div>
      )}
    </AbsoluteFill>
  );
};

// usePop koşullu çağrılmasın diye: her zaman çağrılır.
const usePopSafe = (from: number) => usePop(from);

const ToyCheck: React.FC<{ t: Toy; at: number; op: string; pass: boolean }> = ({ t, at, op, pass }) => {
  const frame = useCurrentFrame();
  const p1 = usePop(at + 10, 10);
  const p2 = usePop(at + 24, 10);
  const pr = usePop(at + 40, 10);
  const lit = frame >= at && frame < at + 70;
  return (
    <Pop from={TL_FIRST(at)}>
      <Card
        style={{
          padding: "14px 20px 18px",
          display: "flex",
          flexDirection: "column",
          gap: 8,
          border: `4px solid ${lit ? C.safety : C.paperEdge}`,
          boxShadow: lit ? "0 0 30px rgba(255,196,46,0.8)" : "0 10px 0 rgba(150,105,55,0.18)",
        }}
      >
        <div style={{ display: "flex", alignItems: "center", gap: 10 }}>
          <svg width={110} height={74} viewBox="-75 -90 150 100" style={{ overflow: "visible" }}>
            <Item kind={t.kind} color={t.color} x={0} y={0} />
          </svg>
          <div style={{ fontSize: 28, fontWeight: 800 }}>{t.name}</div>
        </div>
        <Row q="kırmızı mı?" yes={isRed(t)} p={frame >= at + 10 ? p1 : 0} />
        <Row q="araba mı?" yes={isCar(t)} p={frame >= at + 24 ? p2 : 0} />
        <div style={{ display: "flex", alignItems: "center", justifyContent: "space-between", marginTop: 4, opacity: frame >= at + 40 ? Math.min(1, pr * 1.5) : 0 }}>
          <div style={{ fontSize: 28, fontWeight: 800 }}>{op} →</div>
          <div style={{ padding: "4px 20px", borderRadius: 12, backgroundColor: pass ? C.navy : C.inkSoft, color: "#fff", fontFamily: F.title, fontSize: 40 }}>{pass ? "A" : "B"}</div>
        </div>
      </Card>
    </Pop>
  );
};
// Kartlar fabrika kısmı başlayınca soluk görünür, sırası gelince parlar.
const TL_FIRST = (at: number) => at - 30;

const Row: React.FC<{ q: string; yes: boolean; p: number }> = ({ q, yes, p }) => (
  <div style={{ display: "flex", alignItems: "center", justifyContent: "space-between", fontSize: 28, fontWeight: 700 }}>
    {q}
    <div style={{ width: 40, height: 40 }}>{p > 0 && <YesNo yes={yes} size={40} p={p} />}</div>
  </div>
);

// ---- B2-04 · VE ----
export const B2_04_Ve: React.FC = () => {
  const tl = TL["B2-04"];
  const cfg: Cfg = {
    seg: "B2-04",
    op: "VE",
    title: { id: "yetmez", text: "Bazen tek soru yetmez" },
    cards: { id: "anne", q1: "Ödevin bitti mi?", q2: "Hava güzel mi?" },
    answers: "yagiyor",
    result: { askId: "park", ask: "Parka gidebilir misin?", id: "hayir", text: "Hayır!", yes: false },
    rule: { id: "ve", text: "İki cevap da evet olmalı." },
    phase2: "fabrika",
    reveal: [
      { toy: 1, at: tl.at("top", 0.1) },
      { toy: 2, at: tl.at("mavi", 0.1) },
      { toy: 0, at: tl.at("yalniz", 0.1) },
      { toy: 3, at: tl.at("yalniz", 1.6) },
    ],
  };
  return <LogicScene cfg={cfg} />;
};

// ---- B2-05 · VEYA ----
export const B2_05_Veya: React.FC = () => {
  const tl = TL["B2-05"];
  const cfg: Cfg = {
    seg: "B2-05",
    op: "VEYA",
    title: { id: "veya", text: "Ve yerine veya" },
    cards: { id: "cumartesi", q1: "Cumartesi mi?", q2: "Pazar mı?" },
    answers: "bugun",
    result: { askId: "bugun", ask: "Okul var mı?", id: "yok", text: "Yok!", yes: false },
    rule: { id: "yeter", text: "Bir cevabın evet olması yeter." },
    phase2: "deneyelim",
    reveal: [
      { toy: 0, at: tl.at("buSefer", 0.0) },
      { toy: 1, at: tl.at("buSefer", 1.4) },
      { toy: 2, at: tl.at("buSefer", 2.8) },
      { toy: 3, at: tl.end("buSefer") + 15 },
    ],
    compare: { id: "fark", glowId: "kelime" },
  };
  return <LogicScene cfg={cfg} />;
};

import React from "react";
import { AbsoluteFill, interpolate, useCurrentFrame } from "remotion";
import { Background, Card, DefneBubble, Pop, PlaceholderTag, Subtitles, fadeOut, usePop } from "../components/common";
import { Blk, CondChip, GameBlock, IfBlock, LoopBlock } from "../components/blocks";
import { FlowShape } from "../components/flow";
import { Factory, FX, Item, ItemKind, ToyColor } from "../components/factory";
import { toyRun, YesNo } from "../components/quality";
import { BeltRaw, Turn, TurnItem, turnState } from "../components/serial";
import { TL } from "../script/bolum3";
import { C, F, upper } from "../theme";

const clamp = { extrapolateLeft: "clamp" as const, extrapolateRight: "clamp" as const };

// ---- B3-05 · Hangisi ne zaman? ----
export const B3_05_Hangisi: React.FC = () => {
  const tl = TL["B3-05"];
  const cols = [
    { id: "biliyorsan", head: "Kaç kez olacağını biliyorum", loop: <LoopBlock width={460} count={6}><div style={{ height: 30 }} /></LoopBlock> },
    { id: "bilmiyorsan", head: "Kaç kez olacağını bilmiyorum", loop: <LoopBlock width={560} label="Bant boşalana kadar tekrarla"><div style={{ height: 30 }} /></LoopBlock> },
  ];
  return (
    <Background>
      <Pop from={tl.start("hangisi")} style={{ position: "absolute", left: 0, right: 0, top: 80, textAlign: "center" }}>
        <div style={{ fontFamily: F.title, fontSize: 84, color: C.brown }}>{upper("Hangisi ne zaman?")}</div>
      </Pop>
      <div style={{ position: "absolute", left: 0, right: 0, top: 280, display: "flex", justifyContent: "center", gap: 60 }}>
        {cols.map((c) => (
          <Pop key={c.id} from={tl.start(c.id)} rise={40}>
            <Card style={{ width: 700, height: 440, padding: "34px 40px", display: "flex", flexDirection: "column", alignItems: "center", gap: 40 }}>
              <div style={{ fontSize: 44, fontWeight: 800, textAlign: "center" }}>{c.head}</div>
              <div style={{ fontFamily: F.title, fontSize: 60, color: C.brown }}>↓</div>
              {c.loop}
            </Card>
          </Pop>
        ))}
      </div>
      <Subtitles tl={tl} />
    </Background>
  );
};

// ---- B3-06 · Döngünün içinde koşul ----
type Toy = { kind: ItemKind; color: ToyColor; broken?: boolean; box: "A" | "B" | "C" };
const MIXED: Toy[] = [
  { kind: "car", color: "red", box: "A" },
  { kind: "duck", color: "blue", box: "B" },
  { kind: "ball", color: "red", broken: true, box: "C" },
  { kind: "car", color: "green", box: "B" },
  { kind: "duck", color: "red", box: "A" },
];

const LoopIfProgram: React.FC<{ scale: number; counter: string | null; branch: "A" | "B" | "C" | null; takeOutside?: boolean; takeGlow?: number; s2?: boolean }> = ({
  scale,
  counter,
  branch,
}) => (
  <div style={{ transform: `scale(${scale})`, transformOrigin: "0 0" }}>
    <GameBlock cat="start" label="Başla" width={520} />
    <LoopBlock width={700} label="Bant boşalana kadar tekrarla" counter={counter}>
      <Blk cat="belt" label="Sıradaki malzemeyi al" width={460} />
      <IfBlock
        width={620}
        cond={<CondChip text="bozuk mu?" />}
        then={<GameBlock cat="send" label="Gönder → C" width={320} state={branch === "C" ? "running" : "normal"} />}
        glowThen={branch === "C" ? 1 : 0}
        otherwise={
          <IfBlock
            width={540}
            cond={<CondChip text="kırmızı mı?" />}
            then={<GameBlock cat="send" label="Gönder → A" width={320} state={branch === "A" ? "running" : "normal"} />}
            otherwise={<GameBlock cat="send" label="Gönder → B" width={320} state={branch === "B" ? "running" : "normal"} />}
            glowThen={branch === "A" ? 1 : 0}
            glowElse={branch === "B" ? 1 : 0}
          />
        }
      />
    </LoopBlock>
  </div>
);

export const B3_06_DonguKosul: React.FC = () => {
  const frame = useCurrentFrame();
  const tl = TL["B3-06"];
  const r0 = tl.at("herTur", 0.0);
  const gap = Math.max(60, Math.floor((tl.duration - 20 - r0) / MIXED.length));
  const runs = MIXED.map((t, i) => ({ t, start: r0 + i * gap, s: toyRun(frame, r0 + i * gap, t.box) }));
  const active = runs.findIndex((r) => r.s.showResult);
  const turn = runs.filter((r) => frame >= r.start).length;
  const scan = Math.max(...runs.map((r) => r.s.scan));
  const progPop = tl.start("eger");
  return (
    <Background>
      <Pop from={tl.start("birlestir")} style={{ position: "absolute", left: 0, right: 0, top: 50, textAlign: "center" }}>
        <div style={{ fontFamily: F.title, fontSize: 64, color: C.brown }}>{upper("Döngü + koşul")}</div>
      </Pop>
      <Pop from={tl.start("kural")} style={{ position: "absolute", left: 1020, top: 150, display: "flex", gap: 24 }}>
        {[
          { t: "Bozuk → C", toy: <Item kind="ball" color="blue" broken x={0} y={0} /> },
          { t: "Kırmızı → A", toy: <Item kind="car" color="red" x={0} y={0} /> },
          { t: "Diğer → B", toy: <Item kind="duck" color="green" x={0} y={0} /> },
        ].map((r) => (
          <Card key={r.t} style={{ padding: "8px 16px", display: "flex", alignItems: "center", gap: 8 }}>
            <svg width={70} height={48} viewBox="-75 -90 150 100" style={{ overflow: "visible" }}>
              {r.toy}
            </svg>
            <div style={{ fontSize: 28, fontWeight: 800 }}>{r.t}</div>
          </Card>
        ))}
      </Pop>
      <Pop from={progPop} style={{ position: "absolute", left: 60, top: 140 }}>
        <LoopIfProgram scale={0.72} counter={frame >= r0 ? `${active >= 0 ? active + 1 : Math.max(1, turn)}. tur` : null} branch={active >= 0 ? runs[active].t.box : null} />
      </Pop>
      <Pop from={tl.start("karisik")} style={{ position: "absolute", left: 640, top: 330 }}>
        <div style={{ transform: "scale(0.78)", transformOrigin: "0 0" }}>
          <Factory room="serial" scan={scan}>
            {/* Bantta bekleyen karışık oyuncaklar */}
            {MIXED.map((t, i) =>
              frame < runs[i].start ? <Item key={`w${i}`} kind={t.kind} color={t.color} broken={t.broken} x={FX.beltX0 + 200 + (i - turn) * 90} y={FX.beltY} scale={0.8} /> : null,
            )}
            {runs.map((r, i) => (frame >= r.start ? <Item key={i} kind={r.t.kind} color={r.t.color} broken={r.t.broken} x={r.s.x} y={r.s.y} /> : null))}
          </Factory>
        </div>
      </Pop>
      <PlaceholderTag />
      <Subtitles tl={tl} />
    </Background>
  );
};

// ---- B3-07 · İçinde mi, dışında mı? ----
export const B3_07_Icinde: React.FC = () => {
  const frame = useCurrentFrame();
  const tl = TL["B3-07"];
  const ok = tl.start("ok");
  const p1Out = fadeOut(frame, ok - 8, 10);
  const t1 = tl.at("disinda", 0.8);
  const T = 66;
  const turn1: Turn = { start: t1, T, kind: "ball", color: "blue", box: "A" };
  const s1 = turnState(frame, turn1);
  const t2 = tl.start("azalmaz");
  const empty = frame >= t2;
  const turnNo = frame >= t2 ? 2 : frame >= t1 ? 1 : 0;

  return (
    <Background>
      {frame < ok + 4 && (
        <AbsoluteFill style={{ opacity: p1Out }}>
          <Pop from={tl.start("dikkat")} style={{ position: "absolute", left: 0, right: 0, top: 50, textAlign: "center" }}>
            <div style={{ fontFamily: F.title, fontSize: 64, color: C.brown }}>{upper("İçinde mi, dışında mı?")}</div>
          </Pop>
          <Pop from={tl.at("dikkat", 1.0)} style={{ position: "absolute", left: 80, top: 170 }}>
            <div style={{ transform: "scale(0.85)", transformOrigin: "0 0" }}>
              <GameBlock cat="start" label="Başla" width={520} />
              <Blk cat="belt" label="Sıradaki malzemeyi al" width={480} state={frame >= tl.start("disinda") ? "error" : "normal"} />
              <LoopBlock width={600} label="Bant boşalana kadar tekrarla" counter={turnNo ? `${turnNo}. tur` : null}>
                <Blk cat="mold" label="Kalıba dök: top" width={440} state={empty ? "error" : "normal"} />
                <Blk cat="paint" label="Boya: mavi" width={440} />
                <Blk cat="send" label="Gönder → A" width={440} />
              </LoopBlock>
            </div>
          </Pop>
          {frame >= tl.start("disinda") && (
            <Pop from={tl.start("disinda")} style={{ position: "absolute", left: 520, top: 244 }}>
              <div style={{ padding: "8px 18px", borderRadius: 12, backgroundColor: "#C2452D", color: "#fff", fontSize: 30, fontWeight: 800 }}>← döngünün dışında!</div>
            </Pop>
          )}
          <Pop from={tl.at("dikkat", 1.0)} style={{ position: "absolute", left: 660, top: 420 }}>
            <div style={{ transform: "scale(0.75)", transformOrigin: "0 0" }}>
              <Factory room="serial" press={s1.press} spray={s1.spray} paintColor="blue" highlight={empty ? "belt" : null}>
                <BeltRaw n={frame >= t1 ? 4 : 5} />
                <TurnItem frame={frame} t={turn1} />
              </Factory>
            </div>
          </Pop>
          {empty && (
            <Pop from={t2} style={{ position: "absolute", left: 1120, top: 380 }}>
              <div style={{ padding: "8px 18px", borderRadius: 12, backgroundColor: "#C2452D", color: "#fff", fontSize: 30, fontWeight: 800 }}>Masa boş!</div>
            </Pop>
          )}
          <DefneBubble from={t2 + 30} to={ok - 6} text="Bant hiç azalmıyor! 'Al' her turda çalışmalı." x={1080} y={150} />
        </AbsoluteFill>
      )}
      {frame >= ok - 4 && <LoopFlow />}
      <Subtitles tl={tl} />
    </Background>
  );
};

// Akış şeması: Başla → Al → Kalıba dök, boya, gönder → Bant boş mu? (evet → Bitir, hayır → Al'a geri dön)
const LoopFlow: React.FC = () => {
  const frame = useCurrentFrame();
  const tl = TL["B3-07"];
  const ok = tl.start("ok");
  const back = interpolate(frame, [tl.at("ok", 0.8), tl.at("ok", 2.2)], [0, 1], clamp);
  const glowBack = interpolate(frame, [tl.start("okDoner"), tl.start("okDoner") + 8], [0, 1], clamp);
  const glowAl = interpolate(frame, [tl.at("okDoner", 1.6), tl.at("okDoner", 2.0)], [0, 1], clamp);
  // Her turda Al'dan başlayan küçük oyuncak
  const lap = tl.start("herTurda");
  const lapP = (Math.max(0, frame - lap) % 60) / 60;
  const showLap = frame >= lap;
  const X = 760;
  const nodes = [
    { kind: "oval" as const, label: "Başla", y: 130, h: 80 },
    { kind: "para" as const, label: "Oyuncağı al", y: 260, h: 90 },
    { kind: "rect" as const, label: "Kalıba dök, boya, gönder", y: 400, h: 90 },
    { kind: "diamond" as const, label: "Bant boş mu?", y: 540, h: 170 },
  ];
  const w = 440;
  // Geri dönen okun yolu: elmasın solundan sola, yukarı, Al'ın soluna
  const pathD = `M${X - w / 2 + 10} 625 L${X - w / 2 - 90} 625 L${X - w / 2 - 90} 305 L${X - w / 2 + 30} 305`;
  const len = 120 + 320 + 120;
  // Tur oyuncağının konumu (Al → aşağı → elmas → sola → yukarı → Al)
  const lp = (p: number) => {
    const pts: [number, number][] = [
      [X, 305],
      [X, 445],
      [X, 625],
      [X - w / 2 - 90, 625],
      [X - w / 2 - 90, 305],
      [X - 60, 305],
    ];
    const seg = pts.length - 1;
    const f = p * seg;
    const i = Math.min(seg - 1, Math.floor(f));
    const t = f - i;
    return [pts[i][0] + (pts[i + 1][0] - pts[i][0]) * t, pts[i][1] + (pts[i + 1][1] - pts[i][1]) * t];
  };
  const [lx, ly] = lp(lapP);
  return (
    <AbsoluteFill>
      <Pop from={ok} style={{ position: "absolute", left: 0, right: 0, top: 40, textAlign: "center" }}>
        <div style={{ fontFamily: F.title, fontSize: 60, color: C.brown }}>{upper("Akış şemasında döngü")}</div>
      </Pop>
      {nodes.map((n, i) => (
        <Pop key={n.label} from={ok + 4 + i * 6} style={{ position: "absolute", left: X - w / 2, top: n.y }}>
          <FlowShape kind={n.kind} w={w} h={n.h} label={n.label} fontSize={34} glow={i === 1 ? glowAl : 0} />
        </Pop>
      ))}
      <svg width={1920} height={1080} style={{ position: "absolute", inset: 0, overflow: "visible" }}>
        {[
          [210, 260],
          [350, 400],
          [490, 540],
        ].map(([a, b], i) => (
          <g key={i} opacity={frame >= ok + 10 + i * 6 ? 1 : 0}>
            <line x1={X} y1={a} x2={X} y2={b - 8} stroke={C.brown} strokeWidth={6} strokeLinecap="round" />
            <path d={`M${X - 12} ${b - 18} L${X} ${b - 4} L${X + 12} ${b - 18}`} fill="none" stroke={C.brown} strokeWidth={6} strokeLinecap="round" strokeLinejoin="round" />
          </g>
        ))}
        {/* evet → Bitir */}
        <g opacity={frame >= ok + 30 ? 1 : 0}>
          <line x1={X + w / 2 - 10} y1={625} x2={X + w / 2 + 110} y2={625} stroke={C.brown} strokeWidth={6} strokeLinecap="round" />
          <path d={`M${X + w / 2 + 96} 612 L${X + w / 2 + 112} 625 L${X + w / 2 + 96} 638`} fill="none" stroke={C.brown} strokeWidth={6} strokeLinecap="round" />
          <text x={X + w / 2 + 50} y={605} textAnchor="middle" fontSize={30} fontWeight={800} fill={C.ink}>
            evet
          </text>
        </g>
        {/* hayır → geri dönen ok */}
        <path
          d={pathD}
          fill="none"
          stroke={glowBack > 0.5 ? "#E39A1E" : C.brown}
          strokeWidth={glowBack > 0.5 ? 9 : 6}
          strokeLinecap="round"
          strokeLinejoin="round"
          strokeDasharray={len}
          strokeDashoffset={len * (1 - back)}
          style={{ filter: glowBack > 0 ? `drop-shadow(0 0 ${10 * glowBack}px rgba(255,196,46,0.9))` : "none" }}
        />
        {back > 0.95 && (
          <path d={`M${X - w / 2 + 16} 292 L${X - w / 2 + 32} 305 L${X - w / 2 + 16} 318`} fill="none" stroke={glowBack > 0.5 ? "#E39A1E" : C.brown} strokeWidth={7} strokeLinecap="round" />
        )}
        {back > 0.3 && (
          <text x={X - w / 2 - 110} y={480} textAnchor="end" fontSize={30} fontWeight={800} fill={C.ink}>
            hayır
          </text>
        )}
        {showLap && <circle cx={lx} cy={ly} r={18} fill={C.safety} stroke={C.ink} strokeWidth={4} />}
      </svg>
      <Pop from={ok + 30} style={{ position: "absolute", left: X + w / 2 + 120, top: 585 }}>
        <FlowShape kind="oval" w={200} h={80} label="Bitir" fontSize={34} />
      </Pop>
    </AbsoluteFill>
  );
};

// ---- B3-08 · Özet ----
export const B3_08_Ozet: React.FC = () => {
  const tl = TL["B3-08"];
  const mini = (node: React.ReactNode, w = 200, h = 150, s = 0.45) => (
    <div style={{ position: "relative", width: w, height: h }}>
      <div style={{ position: "absolute", left: 0, top: 0, transform: `scale(${s})`, transformOrigin: "0 0" }}>{node}</div>
    </div>
  );
  const cards = [
    { id: "dongu", title: "Döngü", text: "Aynı adımları tekrar çalıştırır", icon: mini(<LoopBlock label="Tekrarla" width={440}><Blk cat="belt" label="Bir basamak çık" width={360} /></LoopBlock>, 200, 120) },
    {
      id: "kez",
      title: "Kez / boşalana kadar",
      text: "Sayıyı biliyor musun?",
      icon: (
        <div style={{ display: "flex", flexDirection: "column", gap: 10, alignItems: "center", fontSize: 28, fontWeight: 800 }}>
          <div style={{ padding: "6px 16px", borderRadius: 12, backgroundColor: "#CE803C", color: "#fff" }}>6 kez tekrarla</div>
          <div style={{ padding: "6px 16px", borderRadius: 12, backgroundColor: "#CE803C", color: "#fff" }}>Bant boşalana kadar</div>
        </div>
      ),
    },
    {
      id: "kosul",
      title: "Döngü + koşul",
      text: "Her turda yeni karar",
      icon: (
        <div style={{ display: "flex", gap: 10 }}>
          <YesNo yes size={60} />
          <YesNo yes={false} size={60} />
          <div style={{ fontFamily: F.title, fontSize: 60, color: C.brown }}>↻</div>
        </div>
      ),
    },
    {
      id: "icinde",
      title: "İçinde mi?",
      text: "Tekrar edecek blok döngünün içinde",
      icon: mini(<LoopBlock label="Tekrarla" width={440}><Blk cat="belt" label="Sıradaki malzemeyi al" width={380} /></LoopBlock>, 200, 120),
    },
  ];
  return (
    <Background>
      <Pop from={tl.start("toparla")} style={{ position: "absolute", left: 0, right: 0, top: 70, textAlign: "center" }}>
        <div style={{ fontFamily: F.title, fontSize: 96, color: C.brown, letterSpacing: 2 }}>{upper("Hadi toparlayalım")}</div>
      </Pop>
      <div style={{ position: "absolute", left: 0, right: 0, top: 290, display: "flex", justifyContent: "center", gap: 36 }}>
        {cards.map((c) => (
          <Pop key={c.id} from={tl.start(c.id)} rise={40}>
            <Card style={{ width: 380, height: 460, padding: "30px 26px", display: "flex", flexDirection: "column", alignItems: "center", textAlign: "center", gap: 18 }}>
              <div style={{ height: 180, display: "flex", alignItems: "center", justifyContent: "center" }}>{c.icon}</div>
              <div style={{ fontFamily: F.title, fontSize: 44, color: C.brown, lineHeight: 1.05 }}>{upper(c.title)}</div>
              <div style={{ fontSize: 32, fontWeight: 700, lineHeight: 1.2 }}>{c.text}</div>
            </Card>
          </Pop>
        ))}
      </div>
      <Subtitles tl={tl} />
    </Background>
  );
};

// ---- B3-09 · Göreve geçiş ----
export const B3_09_Gecis: React.FC = () => {
  const frame = useCurrentFrame();
  const tl = TL["B3-09"];
  const oda = tl.start("oda");
  const usta = tl.start("usta");
  const ikinci = tl.start("ikinci");
  const infoOut = fadeOut(frame, oda - 10, 12);
  const roomIn = interpolate(frame, [oda - 6, oda + 6], [0, 1], clamp);
  const lights = interpolate(frame, [tl.at("oda", 0.3), tl.at("oda", 2.0)], [0.15, 1], clamp);
  const btn = usePop(tl.start("hadi"), 9);
  const pulse = 1 + 0.04 * Math.sin(frame / 4) * (btn > 0.95 ? 1 : 0);
  const out = fadeOut(frame, tl.duration - 14, 14);
  return (
    <Background>
      {frame < oda + 4 && (
        <AbsoluteFill style={{ opacity: infoOut }}>
          <StageChips />
          {frame < ikinci + 4 && (
            <AbsoluteFill style={{ opacity: fadeOut(frame, ikinci - 8, 10) }}>
              <CountDemo />
            </AbsoluteFill>
          )}
          {frame >= ikinci - 4 && frame < usta + 4 && (
            <AbsoluteFill style={{ opacity: fadeOut(frame, usta - 8, 10) }}>
              <Orders />
            </AbsoluteFill>
          )}
          {frame >= usta - 4 && <UstaPart />}
        </AbsoluteFill>
      )}
      {frame >= oda - 8 && (
        <AbsoluteFill style={{ opacity: roomIn * out }}>
          <Pop from={oda} style={{ position: "absolute", left: 0, right: 0, top: 60, display: "flex", justifyContent: "center" }}>
            <div style={{ padding: "16px 50px", backgroundColor: C.navy, color: C.paper, borderRadius: 20, border: `5px solid ${C.ink}`, fontFamily: F.title, fontSize: 64 }}>
              {upper("Seri Üretim Odası")}
            </div>
          </Pop>
          <div style={{ position: "absolute", left: 160, top: 170 }}>
            <Factory room="serial" lights={lights}>
              <BeltRaw n={5} />
            </Factory>
          </div>
          <DefneBubble from={tl.at("oda", 1.2)} to={tl.duration} text="Hazırsan makineye tekrar etmeyi öğretelim!" x={140} y={210} />
          <div style={{ position: "absolute", left: 0, right: 0, top: 780, display: "flex", justifyContent: "center", opacity: Math.min(1, btn * 1.5), transform: `scale(${(0.6 + 0.4 * btn) * pulse})` }}>
            <div style={{ padding: "18px 70px", borderRadius: 24, backgroundColor: C.safety, border: `6px solid ${C.ink}`, fontFamily: F.title, fontSize: 72, color: C.ink, boxShadow: "0 10px 0 rgba(58,44,32,0.35)" }}>
              {upper("Başla →")}
            </div>
          </div>
          <PlaceholderTag />
        </AbsoluteFill>
      )}
      <Subtitles tl={tl} />
    </Background>
  );
};

const StageChips: React.FC = () => {
  const frame = useCurrentFrame();
  const tl = TL["B3-09"];
  const chips = [
    { name: "Aşama 1", note: "6 kez tekrarla", at: tl.at("birinci", 0.4) },
    { name: "Aşama 2", note: "Bant boşalana kadar", at: tl.at("ikinci", 0.4) },
    { name: "Usta Görevi", note: "", at: 0 },
  ];
  const ustaGlow = interpolate(frame, [tl.start("usta"), tl.start("usta") + 8], [0, 1], clamp);
  return (
    <div style={{ position: "absolute", left: 0, right: 0, top: 60, display: "flex", justifyContent: "center", alignItems: "flex-start", gap: 26 }}>
      {chips.map((c, i) => {
        const usta = i === 2;
        return (
          <React.Fragment key={c.name}>
            {i > 0 && (
              <Pop from={tl.at("asamalar", 0.4 + i * 0.5)}>
                <div style={{ fontFamily: F.title, fontSize: 46, color: C.brown, marginTop: 12 }}>→</div>
              </Pop>
            )}
            <Pop from={tl.at("asamalar", 0.3 + i * 0.6)} style={{ display: "flex", flexDirection: "column", alignItems: "center", gap: 12 }}>
              <div
                style={{
                  padding: "14px 30px",
                  borderRadius: 18,
                  backgroundColor: usta ? C.navy : C.paper,
                  color: usta ? C.paper : C.ink,
                  border: `5px solid ${usta && ustaGlow > 0.5 ? C.safety : C.ink}`,
                  fontFamily: F.title,
                  fontSize: 44,
                  boxShadow: usta ? `0 0 ${40 * ustaGlow}px rgba(255,196,46,${0.9 * ustaGlow})` : "none",
                }}
              >
                {upper(c.name)}
              </div>
              {c.note && (
                <Pop from={c.at}>
                  <div style={{ padding: "4px 14px", borderRadius: 12, backgroundColor: "#CE803C", color: "#fff", fontSize: 26, fontWeight: 800 }}>{c.note}</div>
                </Pop>
              )}
            </Pop>
          </React.Fragment>
        );
      })}
    </div>
  );
};

// Tekrarla bloğu: sayı çipi boş gelir → menüden 6 seçilir.
const CountDemo: React.FC = () => {
  const frame = useCurrentFrame();
  const tl = TL["B3-09"];
  const d = tl.start("dugme");
  const menuP = usePop(d + 20, 12);
  const picked = frame >= d + 56;
  const menuOn = frame >= d + 20 && frame < d + 62;
  const nums = [2, 3, 4, 5, 6, 7, 8, 9, 10];
  return (
    <AbsoluteFill>
      <Pop from={tl.start("birinci")} style={{ position: "absolute", left: 140, top: 330, display: "flex", alignItems: "center", gap: 20 }}>
        <Card style={{ padding: "16px 30px", display: "flex", alignItems: "center", gap: 16, fontSize: 40, fontWeight: 800 }}>
          6 ×
          <svg width={80} height={60} viewBox="-75 -90 150 100" style={{ overflow: "visible" }}>
            <Item kind="ball" color="blue" x={0} y={0} />
          </svg>
          → A
        </Card>
      </Pop>
      <Pop from={d} style={{ position: "absolute", left: 760, top: 300 }}>
        <div style={{ transform: "scale(1.2)", transformOrigin: "0 0", position: "relative" }}>
          <LoopBlock width={560} count={picked ? 6 : null} countGlow={interpolate(frame, [d + 4, d + 12, d + 56, d + 64], [0, 1, 1, 0], clamp)}>
            <div style={{ height: 50 }} />
          </LoopBlock>
          {menuOn && (
            <div style={{ position: "absolute", left: 18, top: 64, opacity: Math.min(1, menuP * 1.4), display: "grid", gridTemplateColumns: "repeat(3, 70px)", gap: 6, padding: 10, backgroundColor: C.paper, border: `4px solid ${C.ink}`, borderRadius: 14, zIndex: 5 }}>
              {nums.map((n) => (
                <div key={n} style={{ textAlign: "center", padding: "6px 0", borderRadius: 10, fontSize: 30, fontWeight: 800, backgroundColor: frame >= d + 44 && n === 6 ? C.safety : "transparent" }}>
                  {n}
                </div>
              ))}
            </div>
          )}
        </div>
      </Pop>
    </AbsoluteFill>
  );
};

const Orders: React.FC = () => {
  const tl = TL["B3-09"];
  return (
    <AbsoluteFill>
      <div style={{ position: "absolute", left: 0, right: 0, top: 300, display: "flex", justifyContent: "center", gap: 40 }}>
        {[
          { t: "1. sipariş", n: 4, at: tl.at("ikinci", 1.6) },
          { t: "2. sipariş", n: 7, at: tl.at("ikinci", 3.0) },
        ].map((o) => (
          <Pop key={o.t} from={o.at}>
            <Card style={{ width: 420, padding: "24px 30px", textAlign: "center" }}>
              <div style={{ fontSize: 40, fontWeight: 800 }}>{o.t}</div>
              <div style={{ fontFamily: F.title, fontSize: 110, color: C.brown, lineHeight: 1.1 }}>{o.n}</div>
              <div style={{ fontSize: 34, fontWeight: 700 }}>malzeme</div>
            </Card>
          </Pop>
        ))}
      </div>
      <Pop from={tl.start("siparis")} style={{ position: "absolute", left: 0, right: 0, top: 640, display: "flex", justifyContent: "center", gap: 30 }}>
        <Card style={{ padding: "16px 34px", display: "flex", gap: 40, fontSize: 36, fontWeight: 800, border: `4px solid ${C.navy}` }}>
          <span>
            Sipariş = programın bir çalışması
          </span>
          <span style={{ color: C.brown }}>Tur = döngünün bir tekrarı</span>
        </Card>
      </Pop>
    </AbsoluteFill>
  );
};

const UstaPart: React.FC = () => {
  const frame = useCurrentFrame();
  const tl = TL["B3-09"];
  const hata = usePop(tl.start("hata"), 10);
  const rules = [
    { toy: <Item kind="ball" color="blue" broken x={0} y={0} />, text: "Bozuk → C", at: tl.at("kural", 0.6) },
    { toy: <Item kind="car" color="red" x={0} y={0} />, text: "Kırmızı → A", at: tl.at("kural", 1.6) },
    { toy: <Item kind="duck" color="green" x={0} y={0} />, text: "Diğerleri → B", at: tl.at("kural", 2.6) },
  ];
  const can = [
    { ok: false, text: "Yeni blok ekleme", at: tl.at("ekleme", 0.3) },
    { ok: false, text: "Blok silme", at: tl.at("ekleme", 1.5) },
    { ok: true, text: "Yerini değiştir", at: tl.at("degistir", 0.5) },
    { ok: true, text: "Ayarını değiştir", at: tl.at("degistir", 1.4) },
  ];
  const step = tl.start("adim");
  const pressed = frame >= step + 20 && frame < step + 26;
  const turn = Math.max(1, Math.floor((frame - step - 30) / 30) + 1);
  return (
    <AbsoluteFill>
      <Pop from={tl.start("usta")} style={{ position: "absolute", left: 90, top: 290, width: 820 }}>
        <Card style={{ padding: "24px 34px" }}>
          <div style={{ display: "flex", alignItems: "center", justifyContent: "space-between" }}>
            <div style={{ fontFamily: F.title, fontSize: 44, color: C.brown }}>{upper("Dedenin kuralı")}</div>
            {frame >= tl.start("hata") && (
              <div style={{ padding: "6px 18px", borderRadius: 14, backgroundColor: "#C2452D", color: "#fff", fontFamily: F.title, fontSize: 36, transform: `scale(${0.6 + 0.4 * hata})` }}>
                {upper("2 hata!")}
              </div>
            )}
          </div>
          {rules.map((r) => (
            <Pop key={r.text} from={r.at} rise={10} style={{ display: "flex", alignItems: "center", gap: 18, marginTop: 14 }}>
              <svg width={96} height={66} viewBox="-75 -90 150 100" style={{ overflow: "visible" }}>
                {r.toy}
              </svg>
              <div style={{ fontSize: 38, fontWeight: 800 }}>{r.text}</div>
            </Pop>
          ))}
        </Card>
      </Pop>
      <Pop from={tl.start("ekleme")} style={{ position: "absolute", left: 980, top: 290, width: 560 }}>
        <Card style={{ padding: "24px 34px" }}>
          {can.map((r) => (
            <Pop key={r.text} from={r.at} rise={10} style={{ display: "flex", alignItems: "center", gap: 18, margin: "10px 0" }}>
              <YesNo yes={r.ok} size={50} />
              <div style={{ fontSize: 36, fontWeight: 800 }}>{r.text}</div>
            </Pop>
          ))}
        </Card>
      </Pop>
      <Pop from={step} style={{ position: "absolute", left: 980, top: 640, display: "flex", alignItems: "center", gap: 24 }}>
        <div
          style={{
            padding: "16px 26px",
            borderRadius: 18,
            backgroundColor: C.safety,
            border: `5px solid ${C.ink}`,
            fontFamily: F.title,
            fontSize: 40,
            transform: `scale(${pressed ? 0.9 : 1})`,
            boxShadow: pressed ? "none" : "0 8px 0 rgba(58,44,32,0.35)",
            whiteSpace: "nowrap",
          }}
        >
          {upper("Adım adım")} ▶|
        </div>
        {frame >= step + 30 && <div style={{ fontSize: 32, fontWeight: 800 }}>{turn}. tur: masada yeni oyuncak var mı?</div>}
      </Pop>
    </AbsoluteFill>
  );
};

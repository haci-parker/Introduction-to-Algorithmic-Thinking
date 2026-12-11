import React from "react";
import { AbsoluteFill, Easing, interpolate, useCurrentFrame } from "remotion";
import { Background, Card, Pop, Subtitles, fadeOut, usePop } from "../components/common";
import { DownArrow, FlowShape, ShapeKind } from "../components/flow";
import { TL } from "../script/bolum1";
import { C, F, upper } from "../theme";


export const tl06 = TL["B1-06"];

const clamp = { extrapolateLeft: "clamp" as const, extrapolateRight: "clamp" as const };
const ease = { ...clamp, easing: Easing.inOut(Easing.cubic) };

const NODE_W = 470;
const NODE_H = 88;
const COL_X = 540; // sütun ortası
const TOP = 150;
const STEP = 124;

type Node = { kind: ShapeKind; label: string };
const TOST: Node[] = [
  { kind: "oval", label: "Başla" },
  { kind: "para", label: "Ekmek ve peynir al" },
  { kind: "rect", label: "Peyniri koy" },
  { kind: "rect", label: "Makineye yerleştir" },
  { kind: "rect", label: "Pişir" },
  { kind: "oval", label: "Bitir" },
];
const FABRIKA: Node[] = [
  { kind: "oval", label: "Başla" },
  { kind: "para", label: "Sıradaki malzemeyi al" },
  { kind: "rect", label: "Kalıba dök: araba" },
  { kind: "rect", label: "Boya" },
  { kind: "para", label: "Gönder → A" },
  { kind: "oval", label: "Bitir" },
];

export const B1_06_AkisSemasi: React.FC = () => {
  const frame = useCurrentFrame();
  const tl = tl06;

  // Şekillerin belirdiği kareler: anlatım sırasıyla (oval → paralelkenar → dikdörtgen).
  const appear: number[] = [
    tl.at("oval2", 0.3), // Başla
    tl.at("para2", 0.2), // Ekmek ve peynir al
    tl.at("rect", 0.8),
    tl.at("rect", 1.5),
    tl.at("rect", 2.2),
    tl.at("oval2", 1.8), // Bitir
  ];
  const ovalFirst = tl.at("oval1", 0.2); // iki oval önce soluk görünür, sonra adlarını alır
  const arrowsFrom = tl.at("ok", 0.4);
  const fab = tl.start("fab1");
  const swap = interpolate(frame, [fab, fab + 18], [0, 1], ease);

  // Vurgu: anlatılan şekil türü parlar.
  const glowFor = (kind: ShapeKind) => {
    const ranges: Record<ShapeKind, [number, number]> = {
      oval: [tl.start("oval1"), tl.end("oval2")],
      para: [tl.start("para1"), tl.end("para2")],
      rect: [tl.start("rect"), tl.end("rect")],
      diamond: [0, 0],
    };
    const [a, b] = ranges[kind];
    return interpolate(frame, [a, a + 8, b, b + 10], [0, 1, 1, 0], clamp);
  };

  // Şemayı okuma: "Başla. Ekmek ve peyniri al. ..." söylenen şekil parlar; "İşte tost algoritmamız" hepsi.
  const readGlow = (i: number) => {
    const id = `oku${i + 1}`;
    const a = tl.start(id);
    const b = tl.end(id);
    const one = interpolate(frame, [a - 2, a + 4, b, b + 8], [0, 1, 1, 0], clamp);
    const all = interpolate(frame, [tl.start("okuSon"), tl.start("okuSon") + 8, tl.end("okuSon"), tl.end("okuSon") + 10], [0, 1, 1, 0], clamp);
    return Math.max(one, all);
  };
  const noEnd = usePop(tl.start("bitirYok"));
  const noEndOut = fadeOut(frame, tl.end("sonBlok") + 10, 12);

  const titleOut = fadeOut(frame, tl.start("oval1") - 6, 12);

  return (
    <Background>
      {/* Giriş başlığı */}
      <Pop from={tl.at("giris2", 0)} style={{ position: "absolute", left: 0, right: 0, top: 330, display: "flex", justifyContent: "center", opacity: titleOut }}>
        <div style={{ fontFamily: F.title, fontSize: 150, color: C.brown, letterSpacing: 4 }}>AKIŞ ŞEMASI</div>
      </Pop>
      <div style={{ position: "absolute", left: 0, right: 0, top: 540, display: "flex", justifyContent: "center", gap: 60, opacity: titleOut }}>
        {(["oval", "para", "rect", "diamond"] as ShapeKind[]).map((k, i) => (
          <Pop key={k} from={tl.at("giris3", 0.15 * i)}>
            <FlowShape kind={k} w={k === "diamond" ? 150 : 220} h={k === "diamond" ? 150 : 100} />
          </Pop>
        ))}
      </div>

      {/* Sütun başlığı: Tost → Fabrika */}
      <div style={{ position: "absolute", left: COL_X - 300, width: 600, top: 46, textAlign: "center", fontFamily: F.title, fontSize: 64, color: C.brown }}>
        <div style={{ position: "absolute", width: "100%", opacity: interpolate(frame, [tl.start("oval1"), tl.start("oval1") + 10], [0, 1], clamp) * (1 - swap) }}>{upper("Tost")}</div>
        <div style={{ position: "absolute", width: "100%", opacity: swap }}>{upper("Fabrika")}</div>
      </div>

      {/* Akış şeması sütunu */}
      {[TOST, FABRIKA].map((nodes, set) => (
        <AbsoluteFill key={set} style={{ opacity: set === 0 ? 1 - swap : swap, transform: `translateX(${set === 0 ? -40 * swap : 40 * (1 - swap)}px)` }}>
          {nodes.map((n, i) => {
            const isOval = n.kind === "oval";
            const from = set === 1 ? fab : isOval ? ovalFirst : appear[i];
            const named = set === 1 || !isOval || frame >= appear[i];
            return (
              <Pop key={i} from={from} style={{ position: "absolute", left: COL_X - NODE_W / 2, top: TOP + i * STEP }}>
                <FlowShape kind={n.kind} w={NODE_W} h={NODE_H} label={named ? n.label : ""} glow={set === 0 ? Math.max(glowFor(n.kind), readGlow(i)) : 0} />
              </Pop>
            );
          })}
          {nodes.slice(0, -1).map((_, i) => {
            const start = set === 1 ? fab + 8 : arrowsFrom + i * 6;
            const p = interpolate(frame, [start, start + 10], [0, 1], clamp);
            return <DownArrow key={i} x={COL_X} y={TOP + i * STEP + NODE_H + 2} len={STEP - NODE_H - 4} progress={p} />;
          })}
        </AbsoluteFill>
      ))}

      {/* Programda Bitir bloğu yok */}
      <div style={{ position: "absolute", left: 960, top: 690, opacity: Math.min(1, noEnd * 1.5) * noEndOut, transform: `scale(${0.7 + 0.3 * noEnd})` }}>
        <Card style={{ padding: "22px 30px", display: "flex", alignItems: "center", gap: 24, border: `4px solid ${C.navy}` }}>
          <div style={{ position: "relative" }}>
            <div style={{ padding: "14px 26px", borderRadius: 10, backgroundColor: "#B8B0A6", color: C.white, fontSize: 34, fontWeight: 700 }}>Bitir</div>
            <svg style={{ position: "absolute", inset: -6 }} width="calc(100% + 12px)" height="calc(100% + 12px)" viewBox="0 0 100 60" preserveAspectRatio="none">
              <line x1={4} y1={56} x2={96} y2={4} stroke="#A04A26" strokeWidth={6} strokeLinecap="round" />
            </svg>
          </div>
          <div style={{ fontSize: 34, fontWeight: 700, lineHeight: 1.2 }}>
            Programda Bitir bloğu yok.
            <br />
            Program son blokta biter.
          </div>
        </Card>
      </div>

      {/* Şekil sözlüğü */}
      <Pop from={tl.start("oval1")} style={{ position: "absolute", left: 960, top: 130, width: 860 }}>
        <Card style={{ padding: "30px 40px" }}>
          <div style={{ fontFamily: F.title, fontSize: 52, color: C.brown, marginBottom: 14 }}>{upper("Şekiller ne anlatır?")}</div>
          <LegendRow from={tl.start("oval1")} shape={<FlowShape kind="oval" w={170} h={66} />} text="Başla / Bitir" />
          <LegendRow from={tl.start("para1")} shape={<FlowShape kind="para" w={170} h={66} />} text="Girdi / Çıktı" />
          <LegendRow from={tl.start("rect")} shape={<FlowShape kind="rect" w={170} h={66} />} text="İşlem (yapılacak iş)" />
          <LegendRow from={tl.start("ok")} shape={<Arrow />} text="Akışın yönü" />
          <Diamond />
        </Card>
      </Pop>

      <Subtitles tl={tl} />
    </Background>
  );
};

const LegendRow: React.FC<{ from: number; shape: React.ReactNode; text: string; dim?: number; tag?: string }> = ({ from, shape, text, dim = 1, tag }) => (
  <Pop from={from} rise={12} style={{ display: "flex", alignItems: "center", gap: 30, margin: "12px 0", opacity: dim }}>
    <div style={{ width: 180, display: "flex", justifyContent: "center" }}>{shape}</div>
    <div style={{ fontSize: 42, fontWeight: 700 }}>{text}</div>
    {tag && (
      <div style={{ marginLeft: "auto", padding: "6px 16px", borderRadius: 12, backgroundColor: C.navy, color: C.white, fontSize: 28, fontWeight: 700 }}>{tag}</div>
    )}
  </Pop>
);

// Eşkenar dörtgen: önce büyük tanıtılır, "Bölüm 2" etiketiyle soluklaşır.
const Diamond: React.FC = () => {
  const frame = useCurrentFrame();
  const tl = tl06;
  const later = interpolate(frame, [tl.start("kare3"), tl.start("kare3") + 14], [1, 0.55], clamp);
  const glow = interpolate(frame, [tl.start("kare1"), tl.start("kare1") + 8, tl.end("kare2"), tl.end("kare2") + 10], [0, 1, 1, 0], clamp);
  const tagPop = usePop(tl.start("kare3"));
  return (
    <LegendRow
      from={tl.at("kare1", 0.8)}
      dim={later}
      shape={<FlowShape kind="diamond" w={110} h={110} glow={glow} />}
      text="Karar"
      tag={tagPop > 0.05 ? "Bölüm 2" : undefined}
    />
  );
};

const Arrow: React.FC = () => (
  <svg width={170} height={50} viewBox="0 0 170 50">
    <line x1={20} y1={25} x2={140} y2={25} stroke={C.brown} strokeWidth={6} strokeLinecap="round" />
    <path d="M124 11 L144 25 L124 39" fill="none" stroke={C.brown} strokeWidth={6} strokeLinecap="round" strokeLinejoin="round" />
  </svg>
);

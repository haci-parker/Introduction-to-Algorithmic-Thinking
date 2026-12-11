import React from "react";
import { interpolate, useCurrentFrame } from "remotion";
import { Background, Card, Pop, Subtitles, usePop } from "../components/common";
import { Item } from "../components/factory";
import { Bread, Cheese, Toaster } from "../components/kitchen";
import { TL } from "../script/bolum1";
import { C, F, upper } from "../theme";

const clamp = { extrapolateLeft: "clamp" as const, extrapolateRight: "clamp" as const };

// Girdi → algoritma → çıktı: önce tost, sonra fabrika.
export const B1_03_GirdiCikti: React.FC = () => {
  const frame = useCurrentFrame();
  const tl = TL["B1-03"];
  const glow = interpolate(frame, [tl.start("arada"), tl.start("arada") + 10], [0, 1], clamp);

  return (
    <Background>
      <Row
        top={110}
        from={tl.start("bas")}
        inLabel={tl.start("girdi")}
        outLabel={tl.start("cikti")}
        glow={glow}
        input={
          <Pop from={tl.at("tostGirdi", 0.5)} style={{ display: "flex", alignItems: "flex-end", gap: 10 }}>
            <Bread size={120} />
            <Cheese size={110} />
          </Pop>
        }
        middle={<Toaster size={230} />}
        output={
          <Pop from={tl.at("tostCikti", 0.6)}>
            <Bread size={130} toasted />
          </Pop>
        }
      />
      <Row
        top={500}
        from={tl.start("fabrika")}
        inLabel={tl.start("plastik")}
        outLabel={tl.start("oyuncak")}
        glow={glow}
        input={
          <Pop from={tl.at("plastik", 0.6)}>
            <svg width={160} height={110} viewBox="-80 -90 160 110">
              <Item kind="raw" x={0} y={10} scale={1.4} />
            </svg>
          </Pop>
        }
        middle={<Mystery />}
        output={
          <Pop from={tl.at("oyuncak", 0.8)}>
            <svg width={200} height={130} viewBox="-100 -95 200 130">
              <Item kind="car" color="blue" x={0} y={10} scale={1.5} />
            </svg>
          </Pop>
        }
      />
      <Subtitles tl={tl} />
    </Background>
  );
};

const Row: React.FC<{
  top: number;
  from: number;
  inLabel: number;
  outLabel: number;
  glow: number;
  input: React.ReactNode;
  middle: React.ReactNode;
  output: React.ReactNode;
}> = ({ top, from, inLabel, outLabel, glow, input, middle, output }) => (
  <Pop from={from} style={{ position: "absolute", left: 0, right: 0, top, display: "flex", justifyContent: "center", alignItems: "center", gap: 30 }}>
    <Slot label="Girdi" labelFrom={inLabel}>
      {input}
    </Slot>
    <Arrow />
    <Slot label="Algoritma" labelFrom={-1} glow={glow} wide>
      {middle}
    </Slot>
    <Arrow />
    <Slot label="Çıktı" labelFrom={outLabel}>
      {output}
    </Slot>
  </Pop>
);

const Slot: React.FC<{ label: string; labelFrom: number; glow?: number; wide?: boolean; children: React.ReactNode }> = ({
  label,
  labelFrom,
  glow = 0,
  wide,
  children,
}) => {
  const p = usePop(labelFrom);
  const show = labelFrom < 0 ? glow : p;
  return (
    <div style={{ position: "relative" }}>
      <div
        style={{
          position: "absolute",
          left: 0,
          right: 0,
          top: -58,
          textAlign: "center",
          fontFamily: F.title,
          fontSize: 48,
          color: labelFrom < 0 ? C.navy : C.brown,
          opacity: show,
          transform: `scale(${0.7 + 0.3 * show})`,
        }}
      >
        {upper(label)}
      </div>
      <Card
        style={{
          width: wide ? 400 : 330,
          height: 250,
          display: "flex",
          alignItems: "center",
          justifyContent: "center",
          boxShadow: `0 10px 0 rgba(150,105,55,0.18), 0 0 ${40 * glow}px rgba(255,196,46,${0.9 * glow})`,
          borderColor: glow > 0.5 ? C.safety : C.paperEdge,
        }}
      >
        {children}
      </Card>
    </div>
  );
};

const Arrow: React.FC = () => (
  <svg width={90} height={50} viewBox="0 0 90 50">
    <line x1={6} y1={25} x2={70} y2={25} stroke={C.brown} strokeWidth={8} strokeLinecap="round" />
    <path d="M56 9 L78 25 L56 41" fill="none" stroke={C.brown} strokeWidth={8} strokeLinecap="round" strokeLinejoin="round" />
  </svg>
);

// Fabrikada ortadaki iş henüz yazılmadı: soru işaretli program kutusu.
const Mystery: React.FC = () => (
  <div style={{ display: "flex", flexDirection: "column", alignItems: "center", gap: 6 }}>
    <div style={{ fontFamily: F.title, fontSize: 120, color: C.defne, WebkitTextStroke: `5px ${C.ink}`, lineHeight: 1 }}>?</div>
    <div style={{ fontSize: 30, fontWeight: 700, color: C.inkSoft }}>senin programın</div>
  </div>
);

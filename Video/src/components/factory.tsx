import React from "react";
import { interpolate, useCurrentFrame } from "remotion";
import { C, F } from "../theme";

// Oyun kaydı gelene kadar fabrikanın yandan görünüşlü 2B yer tutucusu.
// Sahne 1600 x 560 piksellik bir kutu; koordinatlar FX ile dışarı açılır ki sahneler oyuncağı yönetebilsin.

export const FX = {
  w: 1600,
  h: 560,
  beltY: 380, // bandın üst yüzeyi
  beltX0: 40,
  beltX1: 640,
  tableX0: 640,
  tableX1: 960,
  tableY: 370, // masanın üst yüzeyi
  pressX: 730,
  paintX: 880,
  boxes: { A: 1120, B: 1300, C: 1480 } as Record<"A" | "B" | "C", number>,
  boxY: 470, // kutunun içi (oyuncağın düştüğü yer)
};

const s = { stroke: C.ink, strokeWidth: 5, strokeLinejoin: "round" as const, strokeLinecap: "round" as const };

export type ToyColor = "white" | "red" | "green" | "blue";
const TOY_FILL: Record<ToyColor, string> = { white: "#F4F1EA", red: "#B8322A", green: "#5CC9A7", blue: "#2E6FD1" };

// Renk körlüğü için semboller: kırmızı üçgen, yeşil daire, mavi kare.
const Symbol: React.FC<{ color: ToyColor; x: number; y: number }> = ({ color, x, y }) => {
  if (color === "red") return <path d={`M${x} ${y - 11} L${x + 11} ${y + 8} L${x - 11} ${y + 8} Z`} fill="#fff" />;
  if (color === "green") return <circle cx={x} cy={y} r={9} fill="#fff" />;
  if (color === "blue") return <rect x={x - 8} y={y - 8} width={16} height={16} fill="#fff" />;
  return null;
};

// Oyuncak ya da ham plastik. (x, y) alt orta noktası.
export const Item: React.FC<{ kind: "raw" | "car"; color?: ToyColor; x: number; y: number; scale?: number; opacity?: number }> = ({
  kind,
  color = "white",
  x,
  y,
  scale = 1,
  opacity = 1,
}) => {
  if (kind === "raw") {
    return (
      <g transform={`translate(${x} ${y}) scale(${scale})`} opacity={opacity}>
        <rect x={-34} y={-56} width={68} height={56} rx={18} fill={TOY_FILL.white} {...s} />
        <path d="M-18 -40 Q-6 -46 6 -40" stroke="#D8D2C4" strokeWidth={5} fill="none" strokeLinecap="round" />
      </g>
    );
  }
  return (
    <g transform={`translate(${x} ${y}) scale(${scale})`} opacity={opacity}>
      <path d="M-52 -18 L-52 -34 Q-50 -42 -40 -42 L-26 -42 L-14 -62 L22 -62 L36 -42 L46 -42 Q54 -40 54 -32 L54 -18 Z" fill={TOY_FILL[color]} {...s} />
      <path d="M-8 -56 L18 -56 L26 -44 L-16 -44 Z" fill="#DCE6EE" stroke="none" />
      <circle cx={-30} cy={-14} r={13} fill={C.ink} />
      <circle cx={32} cy={-14} r={13} fill={C.ink} />
      <circle cx={-30} cy={-14} r={5} fill="#9AA" />
      <circle cx={32} cy={-14} r={5} fill="#9AA" />
      <Symbol color={color} x={2} y={-28} />
    </g>
  );
};

export type FactoryState = {
  lights?: number; // 0 karanlık → 1 aydınlık
  beltRunning?: boolean;
  press?: number; // 0 yukarıda → 1 masada
  spray?: number; // 0 kapalı → 1 boya püskürtüyor
  paintColor?: ToyColor;
  highlight?: "belt" | "press" | "paint" | "boxes" | null;
  boxCounts?: Partial<Record<"A" | "B" | "C", number>>;
  children?: React.ReactNode; // oyuncaklar (FX koordinatlarında <Item/>)
};

export const Factory: React.FC<FactoryState & { style?: React.CSSProperties }> = ({
  lights = 1,
  beltRunning,
  press = 0,
  spray = 0,
  paintColor = "blue",
  highlight,
  children,
  style,
}) => {
  const frame = useCurrentFrame();
  const shift = beltRunning ? (frame * 4) % 60 : 0;
  const hl = (k: FactoryState["highlight"]) => (highlight === k ? { filter: "drop-shadow(0 0 14px rgba(255,196,46,0.95))" } : {});
  const pressY = interpolate(press, [0, 1], [120, FX.tableY - 74]);

  return (
    <div style={{ position: "relative", width: FX.w, height: FX.h, ...style }}>
      <svg width={FX.w} height={FX.h} viewBox={`0 0 ${FX.w} ${FX.h}`} style={{ overflow: "visible" }}>
        {/* Zemin */}
        <rect x={0} y={500} width={FX.w} height={40} rx={16} fill={C.wood} {...s} />

        {/* Bant */}
        <g style={hl("belt")}>
          <rect x={FX.beltX0} y={FX.beltY} width={FX.beltX1 - FX.beltX0} height={44} rx={22} fill="#5B5048" {...s} />
          <clipPath id="beltClip">
            <rect x={FX.beltX0 + 6} y={FX.beltY + 4} width={FX.beltX1 - FX.beltX0 - 12} height={36} rx={18} />
          </clipPath>
          <g clipPath="url(#beltClip)">
            {Array.from({ length: 13 }).map((_, i) => (
              <rect key={i} x={FX.beltX0 - 60 + i * 60 + shift} y={FX.beltY + 4} width={10} height={36} fill="#776A60" />
            ))}
          </g>
          {[100, 340, 580].map((x) => (
            <rect key={x} x={x - 12} y={FX.beltY + 44} width={24} height={56} rx={6} fill={C.navy} {...s} />
          ))}
        </g>

        {/* Masa */}
        <rect x={FX.tableX0} y={FX.tableY} width={FX.tableX1 - FX.tableX0} height={34} rx={12} fill={C.wood} {...s} />
        <rect x={FX.tableX0 + 24} y={FX.tableY + 34} width={26} height={96} rx={8} fill={C.woodDark} {...s} />
        <rect x={FX.tableX1 - 50} y={FX.tableY + 34} width={26} height={96} rx={8} fill={C.woodDark} {...s} />

        {/* Kalıp presi */}
        <g style={hl("press")}>
          <rect x={FX.pressX - 80} y={30} width={160} height={60} rx={18} fill={C.navy} {...s} />
          <rect x={FX.pressX - 10} y={88} width={20} height={Math.max(0, pressY - 88)} fill="#8A8F96" {...s} strokeWidth={3} />
          <rect x={FX.pressX - 56} y={pressY} width={112} height={44} rx={12} fill={C.sage} {...s} />
        </g>

        {/* Boya makinesi: tavandan inen kol ve başlık */}
        <g style={hl("paint")}>
          <rect x={FX.paintX - 14} y={0} width={28} height={150} rx={8} fill="#8A8F96" {...s} strokeWidth={3} />
          <path d={`M${FX.paintX - 40} 150 L${FX.paintX + 40} 150 L${FX.paintX + 22} 196 L${FX.paintX - 22} 196 Z`} fill={C.sage} {...s} />
          <circle cx={FX.paintX} cy={124} r={16} fill={TOY_FILL[paintColor]} {...s} strokeWidth={4} />
          {spray > 0 && (
            <path
              d={`M${FX.paintX - 16} 200 L${FX.paintX - 70} ${FX.tableY - 8} L${FX.paintX + 70} ${FX.tableY - 8} L${FX.paintX + 16} 200 Z`}
              fill={TOY_FILL[paintColor]}
              opacity={0.35 * spray}
            />
          )}
        </g>

        {/* Kutular */}
        <g style={hl("boxes")}>
          {(["A", "B", "C"] as const).map((k) => {
            const x = FX.boxes[k];
            return (
              <g key={k}>
                <path d={`M${x - 70} 400 L${x + 70} 400 L${x + 60} 500 L${x - 60} 500 Z`} fill={C.wood} {...s} />
                <text x={x} y={472} textAnchor="middle" fontFamily={F.title} fontSize={46} fill={C.woodDark}>
                  {k}
                </text>
              </g>
            );
          })}
        </g>

        {children}

        {/* Kutuların ön kenarı oyuncağın önünde kalsın */}
        {(["A", "B", "C"] as const).map((k) => (
          <path key={k} d={`M${FX.boxes[k] - 66} 436 L${FX.boxes[k] + 66} 436`} stroke={C.woodDark} strokeWidth={6} strokeLinecap="round" />
        ))}
      </svg>

      {/* Işıklar sönükken karartma */}
      <div style={{ position: "absolute", inset: -40, backgroundColor: "#1E1712", opacity: 0.78 * (1 - lights), borderRadius: 30 }} />
    </div>
  );
};

// Kare aralığında doğrusal yol boyunca hareket: [[kare, x, y], ...]
export const path = (frame: number, keys: [number, number, number][]) => {
  const fs = keys.map((k) => k[0]);
  const opts = { extrapolateLeft: "clamp" as const, extrapolateRight: "clamp" as const };
  return { x: interpolate(frame, fs, keys.map((k) => k[1]), opts), y: interpolate(frame, fs, keys.map((k) => k[2]), opts) };
};

import React from "react";
import { C } from "../theme";

// Oyundaki program blokları (renkler TaskScreen.uss .cat-* sınıflarından).
export type BlockCat = "start" | "belt" | "mold" | "paint" | "send";
const FILL: Record<BlockCat, string> = {
  start: "#E2A028",
  belt: "#B07848",
  mold: "#688C6E",
  paint: "#966096",
  send: "#34466E",
};

export const GameBlock: React.FC<{
  cat: BlockCat;
  label: string;
  width?: number;
  state?: "normal" | "running" | "error";
  style?: React.CSSProperties;
}> = ({ cat, label, width = 420, state = "normal", style }) => {
  const h = cat === "start" ? 78 : 64;
  const fill = state === "running" ? "#FFC42E" : state === "error" ? "#784032" : FILL[cat];
  const strokeC = state === "running" ? "#FFF0AA" : state === "error" ? "#DC3232" : "rgba(30,22,16,0.55)";
  const text = state === "running" ? C.ink : C.white;
  // Yapboz biçimi: üstte girinti, altta çıkıntı. Başla bloğunun üstü şapka.
  const n = 28; // çentiğin sol kenarı
  const top =
    cat === "start"
      ? `M0 26 Q0 14 12 12 Q60 -6 120 12 L${width - 12} 12 Q${width} 12 ${width} 24`
      : `M0 10 Q0 0 10 0 L${n} 0 L${n + 8} 9 L${n + 32} 9 L${n + 40} 0 L${width - 10} 0 Q${width} 0 ${width} 10`;
  const d = `${top} L${width} ${h - 10} Q${width} ${h} ${width - 10} ${h} L${n + 40} ${h} L${n + 32} ${h + 9} L${n + 8} ${h + 9} L${n} ${h} L10 ${h} Q0 ${h} 0 ${h - 10} Z`;
  return (
    <div style={{ position: "relative", width, height: h + 9, ...style }}>
      <svg width={width} height={h + 9} style={{ position: "absolute", inset: 0, overflow: "visible" }}>
        <path d={d} fill={fill} stroke={strokeC} strokeWidth={state === "normal" ? 3 : 5} strokeLinejoin="round" />
      </svg>
      <div
        style={{
          position: "absolute",
          left: 22,
          right: 16,
          top: cat === "start" ? 14 : 0,
          height: h - (cat === "start" ? 14 : 0),
          display: "flex",
          alignItems: "center",
          color: text,
          fontWeight: 700,
          fontSize: 32,
          whiteSpace: "nowrap",
        }}
      >
        {label}
      </div>
    </div>
  );
};

import React from "react";
import { C } from "../theme";

// Akış şeması şekilleri. Oyundaki akış şeması paneliyle aynı anlamlar:
// oval = Başla/Bitir, paralelkenar = girdi/çıktı, dikdörtgen = işlem, eşkenar dörtgen = karar.
export type ShapeKind = "oval" | "para" | "rect" | "diamond";

export const SHAPE_FILL: Record<ShapeKind, string> = {
  oval: C.yellow,
  para: C.peach,
  rect: C.white,
  diamond: C.lilac,
};

export const FlowShape: React.FC<{
  kind: ShapeKind;
  w: number;
  h: number;
  label?: string;
  fontSize?: number;
  glow?: number; // 0-1, vurgu halkası
  style?: React.CSSProperties;
}> = ({ kind, w, h, label, fontSize = 36, glow = 0, style }) => {
  const sw = 5;
  const p = sw / 2 + 4;
  let shape: React.ReactNode;
  const common = { fill: SHAPE_FILL[kind], stroke: C.brown, strokeWidth: sw, strokeLinejoin: "round" as const };
  if (kind === "oval") shape = <rect x={p} y={p} width={w - 2 * p} height={h - 2 * p} rx={(h - 2 * p) / 2} {...common} />;
  else if (kind === "rect") shape = <rect x={p} y={p} width={w - 2 * p} height={h - 2 * p} rx={8} {...common} />;
  else if (kind === "para") {
    const k = h * 0.35;
    shape = <path d={`M${p + k} ${p} L${w - p} ${p} L${w - p - k} ${h - p} L${p} ${h - p} Z`} {...common} />;
  } else {
    shape = <path d={`M${w / 2} ${p} L${w - p} ${h / 2} L${w / 2} ${h - p} L${p} ${h / 2} Z`} {...common} />;
  }
  return (
    <div style={{ position: "relative", width: w, height: h, ...style }}>
      {glow > 0 && (
        <div
          style={{
            position: "absolute",
            inset: -14,
            borderRadius: 30,
            boxShadow: `0 0 0 ${6 * glow}px rgba(255,196,46,${0.9 * glow}), 0 0 ${40 * glow}px rgba(255,196,46,${0.7 * glow})`,
            clipPath: "none",
          }}
        />
      )}
      <svg width={w} height={h} style={{ position: "absolute", inset: 0, overflow: "visible" }}>
        {shape}
      </svg>
      {label && (
        <div
          style={{
            position: "absolute",
            inset: 0,
            display: "flex",
            alignItems: "center",
            justifyContent: "center",
            textAlign: "center",
            fontWeight: 700,
            fontSize,
            color: C.ink,
            padding: kind === "para" ? "0 40px" : "0 16px",
            lineHeight: 1.1,
          }}
        >
          {label}
        </div>
      )}
    </div>
  );
};

// Aşağı doğru ok; progress 0→1 çizilerek uzar.
export const DownArrow: React.FC<{ x: number; y: number; len: number; progress: number }> = ({ x, y, len, progress }) => {
  const l = Math.max(0, len * progress);
  if (progress <= 0.02) return null;
  return (
    <svg style={{ position: "absolute", left: x - 20, top: y, overflow: "visible" }} width={40} height={len}>
      <line x1={20} y1={0} x2={20} y2={Math.max(0, l - 6)} stroke={C.brown} strokeWidth={6} strokeLinecap="round" />
      {progress > 0.6 && <path d={`M8 ${l - 16} L20 ${l} L32 ${l - 16}`} fill="none" stroke={C.brown} strokeWidth={6} strokeLinecap="round" strokeLinejoin="round" />}
    </svg>
  );
};

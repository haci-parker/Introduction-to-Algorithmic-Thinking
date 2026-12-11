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

// ---- Eğer bloğu (Bölüm 2): iki ağızlı C biçimi. Renkler oyundaki .cat-control ve .cond ----
const IF_FILL = "#CE803C";
const COND_FILL = "#4EA05C";
const COND_EDGE = "rgba(40,90,50,0.9)";

// Koşul yuvasındaki çip: soru ("kırmızı mı?"), boş soru ("soru seç ▼") ya da VE / VEYA.
export const CondChip: React.FC<{ text: string; kind?: "q" | "empty" | "op" | "opEmpty"; glow?: number; size?: number }> = ({
  text,
  kind = "q",
  glow = 0,
  size = 28,
}) => {
  const bg = kind === "q" ? "rgba(255,255,255,0.94)" : kind === "empty" ? "rgba(255,255,255,0.3)" : kind === "op" ? "#285A32" : "rgba(40,90,50,0.45)";
  const col = kind === "q" ? C.ink : "#fff";
  return (
    <div
      style={{
        padding: "4px 14px",
        borderRadius: 14,
        backgroundColor: bg,
        color: col,
        fontWeight: 800,
        fontSize: kind === "opEmpty" ? size * 0.75 : size,
        border: kind === "empty" ? "3px solid rgba(255,255,255,0.95)" : "3px solid transparent",
        whiteSpace: "nowrap",
        boxShadow: glow > 0 ? `0 0 0 ${5 * glow}px rgba(255,196,46,${glow}), 0 0 ${26 * glow}px rgba(255,196,46,${0.8 * glow})` : "none",
      }}
    >
      {text}
    </div>
  );
};

export const IfBlock: React.FC<{
  cond: React.ReactNode; // CondChip'ler
  then?: React.ReactNode;
  otherwise?: React.ReactNode; // yoksa yalnızca "eğer … ise"
  width?: number;
  glowThen?: number; // 0-1: üst ağız parlar
  glowElse?: number;
  glowHead?: number;
  state?: "normal" | "running" | "error";
  scale?: number;
}> = ({ cond, then, otherwise, width = 560, glowThen = 0, glowElse = 0, glowHead = 0, state = "normal", scale = 1 }) => {
  const fill = state === "running" ? "#FFC42E" : state === "error" ? "#784032" : IF_FILL;
  const text = state === "running" ? C.ink : C.white;
  const edge = state === "error" ? "#DC3232" : "rgba(30,22,16,0.55)";
  const arm = 34; // sol kol genişliği
  const bar: React.CSSProperties = {
    backgroundColor: fill,
    border: `3px solid ${edge}`,
    display: "flex",
    alignItems: "center",
    gap: 12,
    color: text,
    fontWeight: 800,
    fontSize: 32 * 1,
    padding: "10px 18px",
  };
  const mouth = (g: number, content: React.ReactNode) => (
    <div style={{ display: "flex" }}>
      <div style={{ width: arm, backgroundColor: fill, borderLeft: `3px solid ${edge}`, borderRight: `3px solid ${edge}` }} />
      <div
        style={{
          flex: 1,
          minHeight: 74,
          padding: "6px 0 6px 6px",
          borderRadius: 10,
          backgroundColor: g > 0 ? `rgba(255,196,46,${0.28 * g})` : "transparent",
          boxShadow: g > 0 ? `inset 0 0 0 ${4 * g}px rgba(255,196,46,${g})` : "none",
        }}
      >
        {content}
      </div>
    </div>
  );
  return (
    <div style={{ width, transform: `scale(${scale})`, transformOrigin: "0 0" }}>
      <div
        style={{
          ...bar,
          borderRadius: "14px 14px 14px 0",
          boxShadow: glowHead > 0 ? `0 0 ${30 * glowHead}px rgba(255,196,46,${glowHead})` : "none",
        }}
      >
        eğer
        <div style={{ display: "flex", alignItems: "center", gap: 6, padding: "4px 8px", borderRadius: 22, backgroundColor: COND_FILL, border: `3px solid ${COND_EDGE}` }}>
          {cond}
        </div>
        ise
      </div>
      {mouth(glowThen, then)}
      {otherwise !== undefined && (
        <>
          <div style={{ ...bar, borderRadius: "0 12px 12px 0", padding: "6px 18px" }}>değilse</div>
          {mouth(glowElse, otherwise)}
        </>
      )}
      <div style={{ ...bar, height: 30, padding: 0, borderRadius: "0 12px 12px 12px" }} />
    </div>
  );
};

// ---- Döngü blokları (Bölüm 3): "6 kez tekrarla" ve "Bant boşalana kadar tekrarla" ----
// count: sayı çipi (null → "( )" boş çip). counter: yanındaki tur sayacı ("3 / 6" ya da "3. tur").
export const LoopBlock: React.FC<{
  label?: React.ReactNode; // verilirse sayı çipi yerine bu yazılır (ör. "Bant boşalana kadar tekrarla")
  count?: number | null;
  countGlow?: number;
  children?: React.ReactNode;
  width?: number;
  counter?: string | null;
  state?: "normal" | "running" | "error";
  glowBody?: number;
}> = ({ label, count = 6, countGlow = 0, children, width = 560, counter, state = "normal", glowBody = 0 }) => {
  const fill = state === "running" ? "#FFC42E" : state === "error" ? "#784032" : "#CE803C";
  const text = state === "running" ? C.ink : C.white;
  const edge = state === "error" ? "#DC3232" : "rgba(30,22,16,0.55)";
  const arm = 34;
  const bar: React.CSSProperties = { backgroundColor: fill, border: `3px solid ${edge}`, display: "flex", alignItems: "center", gap: 12, color: text, fontWeight: 800, fontSize: 32, padding: "10px 18px" };
  return (
    <div style={{ width, position: "relative" }}>
      <div style={{ ...bar, borderRadius: "14px 14px 14px 0" }}>
        {label ?? (
          <>
            <div
              style={{
                padding: "2px 16px",
                borderRadius: 14,
                backgroundColor: count == null ? "rgba(255,255,255,0.3)" : "rgba(255,255,255,0.94)",
                border: count == null ? "3px solid #fff" : "3px solid transparent",
                color: count == null ? "#fff" : C.ink,
                boxShadow: countGlow > 0 ? `0 0 0 ${5 * countGlow}px rgba(255,196,46,${countGlow}), 0 0 ${26 * countGlow}px rgba(255,196,46,${0.8 * countGlow})` : "none",
              }}
            >
              {count == null ? "( ) ▼" : `${count} ▼`}
            </div>
            kez tekrarla
          </>
        )}
      </div>
      <div style={{ display: "flex" }}>
        <div style={{ width: arm, backgroundColor: fill, borderLeft: `3px solid ${edge}`, borderRight: `3px solid ${edge}` }} />
        <div
          style={{
            flex: 1,
            minHeight: 74,
            padding: "6px 0 6px 6px",
            borderRadius: 10,
            backgroundColor: glowBody > 0 ? `rgba(255,196,46,${0.25 * glowBody})` : "transparent",
            boxShadow: glowBody > 0 ? `inset 0 0 0 ${4 * glowBody}px rgba(255,196,46,${glowBody})` : "none",
          }}
        >
          {children}
        </div>
      </div>
      <div style={{ ...bar, height: 30, padding: 0, borderRadius: "0 12px 12px 12px" }} />
      {counter && (
        <div
          style={{
            position: "absolute",
            right: -14,
            top: -24,
            padding: "6px 18px",
            borderRadius: 16,
            backgroundColor: C.navy,
            color: "#fff",
            border: `4px solid ${C.ink}`,
            fontWeight: 900,
            fontSize: 34,
          }}
        >
          {counter}
        </div>
      )}
    </div>
  );
};

// Program blokları için kısa yol.
export const Blk: React.FC<{ cat: BlockCat; label: string; width?: number; state?: "normal" | "running" | "error" }> = ({ cat, label, width = 400, state }) => (
  <GameBlock cat={cat} label={label} width={width} state={state} style={{ marginTop: -2 }} />
);

import React from "react";
import { interpolate } from "remotion";
import { C, F } from "../theme";
import { FX, ItemKind, ToyColor } from "./factory";

// Bölüm 4 parçaları: sayaç blokları (oyundaki .cat-var rengi), sayaç kutusu, kamyon ve oyuncak yolu.
export const VAR_FILL = "#6E6E82";
const clamp = { extrapolateLeft: "clamp" as const, extrapolateRight: "clamp" as const };
const glowShadow = (g: number) => (g > 0 ? `0 0 0 ${5 * g}px rgba(255,196,46,${g}), 0 0 ${26 * g}px rgba(255,196,46,${0.8 * g})` : "none");

// Oval "sayaç" değişken bloğu.
export const VarOval: React.FC<{ glow?: number; size?: number }> = ({ glow = 0, size = 32 }) => (
  <div
    style={{
      display: "inline-block",
      padding: "2px 22px",
      borderRadius: 999,
      backgroundColor: VAR_FILL,
      border: "3px solid #fff",
      color: "#fff",
      fontWeight: 900,
      fontSize: size,
      boxShadow: glowShadow(glow),
    }}
  >
    sayaç
  </div>
);

// Döngüdeki boş oval yuva.
export const EmptyOval: React.FC<{ glow?: number }> = ({ glow = 0 }) => (
  <div style={{ width: 90, height: 40, borderRadius: 999, backgroundColor: "rgba(255,255,255,0.3)", border: "3px solid #fff", boxShadow: glowShadow(glow) }} />
);

// "sayaç kere tekrarla" ya da "( ) kere tekrarla" başlığı (LoopBlock label olarak).
export const VarLoopLabel: React.FC<{ filled: boolean; glow?: number }> = ({ filled, glow = 0 }) => (
  <>
    {filled ? <VarOval glow={glow} /> : <EmptyOval glow={glow} />}
    kere tekrarla
  </>
);

// "sayaç = ( )" bloğu: ovale sayıyı öğrenci yazar.
export const SetBlock: React.FC<{ value: string | number | null; width?: number; glow?: number; state?: "normal" | "running" | "error" }> = ({
  value,
  width = 360,
  glow = 0,
  state = "normal",
}) => {
  const fill = state === "running" ? "#FFC42E" : state === "error" ? "#784032" : VAR_FILL;
  const text = state === "running" ? C.ink : "#fff";
  return (
    <div
      style={{
        width,
        height: 64,
        borderRadius: 12,
        backgroundColor: fill,
        border: `3px solid ${state === "error" ? "#DC3232" : "rgba(30,22,16,0.55)"}`,
        display: "flex",
        alignItems: "center",
        gap: 14,
        padding: "0 18px",
        color: text,
        fontWeight: 800,
        fontSize: 32,
        boxSizing: "border-box",
        marginTop: -2,
      }}
    >
      sayaç =
      <div
        style={{
          minWidth: 64,
          padding: "0 16px",
          height: 42,
          borderRadius: 999,
          backgroundColor: value == null ? "rgba(255,255,255,0.3)" : "#fff",
          border: "3px solid #fff",
          color: C.ink,
          display: "flex",
          alignItems: "center",
          justifyContent: "center",
          fontWeight: 900,
          boxShadow: glowShadow(glow),
        }}
      >
        {value ?? ""}
      </div>
    </div>
  );
};

// Üstünde "sayaç" etiketi olan kutu. Yeni sayı yukarıdan düşer, eskisi uçup gider.
// t: 0 → 1 geçiş (prev'den value'ya).
export const VarBox: React.FC<{ value: number | string; prev?: number | string | null; t?: number; label?: string; size?: number; glow?: number }> = ({
  value,
  prev = null,
  t = 1,
  label = "sayaç",
  size = 1,
  glow = 0,
}) => {
  const inY = interpolate(t, [0, 1], [-170, 0], clamp);
  const outX = interpolate(t, [0, 1], [0, 180], clamp);
  const outY = interpolate(t, [0, 1], [0, -200], clamp);
  return (
    <div style={{ width: 300 * size, height: 300 * size, position: "relative" }}>
      <svg width={300 * size} height={300 * size} viewBox="0 0 300 300" style={{ overflow: "visible" }}>
        <clipPath id={`vb-${label}`}>
          <rect x={-200} y={-400} width={700} height={640} />
        </clipPath>
        {/* arka kenar */}
        <path d="M40 110 L260 110 L250 280 L50 280 Z" fill="#C9965A" stroke={C.ink} strokeWidth={6} strokeLinejoin="round" />
        <g clipPath={`url(#vb-${label})`}>
          {prev !== null && t < 1 && (
            <text x={150 + outX} y={220 + outY} textAnchor="middle" fontFamily={F.title} fontSize={120} fill={C.brown} opacity={1 - t}>
              {prev}
            </text>
          )}
          <text x={150} y={220 + inY} textAnchor="middle" fontFamily={F.title} fontSize={120} fill={C.brown} opacity={t > 0 ? 1 : 0}>
            {value}
          </text>
        </g>
        {/* ön kenar */}
        <path d="M44 170 L256 170 L250 280 L50 280 Z" fill="#D9AA6E" stroke={C.ink} strokeWidth={6} strokeLinejoin="round" opacity={0.0} />
        {/* etiket */}
        <g transform="translate(150 70)" style={{ filter: glow > 0 ? `drop-shadow(0 0 ${14 * glow}px rgba(255,196,46,0.95))` : "none" }}>
          <rect x={-90} y={-34} width={180} height={62} rx={16} fill={VAR_FILL} stroke={C.ink} strokeWidth={5} />
          <text y={12} textAnchor="middle" fontFamily={F.body} fontWeight={900} fontSize={36} fill="#fff">
            {label}
          </text>
          <line x1={0} y1={28} x2={0} y2={40} stroke={C.ink} strokeWidth={5} />
        </g>
      </svg>
    </div>
  );
};

// Kamyon (sahne koordinatında, sol alt köşe x,y).
export const Truck: React.FC<{ x: number; y: number; boxes?: number; scale?: number }> = ({ x, y, boxes = 0, scale = 1 }) => (
  <svg width={560 * scale} height={300 * scale} viewBox="0 0 560 300" style={{ position: "absolute", left: x, top: y - 300 * scale, overflow: "visible" }}>
    <rect x={10} y={60} width={340} height={180} rx={16} fill={C.paper} stroke={C.ink} strokeWidth={6} />
    {Array.from({ length: boxes }).map((_, i) => (
      <g key={i} transform={`translate(${40 + (i % 3) * 100} ${150 - Math.floor(i / 3) * 80})`}>
        <rect width={88} height={74} rx={6} fill="#C9965A" stroke={C.ink} strokeWidth={5} />
        <rect x={36} width={16} height={74} fill="#E8C98A" />
      </g>
    ))}
    <path d="M350 110 L460 110 L530 170 L530 240 L350 240 Z" fill={C.navy} stroke={C.ink} strokeWidth={6} strokeLinejoin="round" />
    <path d="M375 130 L450 130 L495 170 L375 170 Z" fill="#9FD6F0" stroke={C.ink} strokeWidth={5} strokeLinejoin="round" />
    {[100, 260, 450].map((cx) => (
      <g key={cx}>
        <circle cx={cx} cy={250} r={36} fill="#3A2C20" stroke={C.ink} strokeWidth={5} />
        <circle cx={cx} cy={250} r={14} fill="#8A8F96" />
      </g>
    ))}
  </svg>
);

// Bölüm 4 oyuncağı: bant → masa ("Al") → kutu ("Gönder"). start'tan itibaren T karede.
export type PackTurn = { start: number; T: number; kind: ItemKind; color: ToyColor; box: "A" | "B" };
export const packPos = (frame: number, t: PackTurn, slot: number) => {
  const k = t.T / 40;
  const f = frame - t.start;
  const bx = FX.beltX0 + 120 + slot * 80;
  const tx = (FX.tableX0 + FX.tableX1) / 2;
  const box = FX.boxes[t.box];
  if (f < 0) return { x: bx, y: FX.beltY, onTable: false, done: false };
  const a = interpolate(f, [0, 14 * k], [0, 1], clamp);
  if (f < 18 * k) return { x: bx + (tx - bx) * a, y: FX.beltY - Math.sin(a * Math.PI) * 50 + (FX.tableY - FX.beltY) * a, onTable: a >= 1, done: false };
  const b = interpolate(f, [20 * k, 36 * k], [0, 1], clamp);
  return { x: tx + (box - tx) * b, y: FX.tableY + (FX.boxY - FX.tableY) * b - Math.sin(b * Math.PI) * 110, onTable: b === 0, done: b >= 1 };
};

export const MIX: { kind: ItemKind; color: ToyColor }[] = [
  { kind: "duck", color: "red" },
  { kind: "ball", color: "blue" },
  { kind: "car", color: "green" },
  { kind: "duck", color: "blue" },
  { kind: "ball", color: "red" },
  { kind: "car", color: "blue" },
  { kind: "duck", color: "green" },
  { kind: "ball", color: "green" },
];

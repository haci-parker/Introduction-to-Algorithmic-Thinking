import React from "react";
import { interpolate } from "remotion";
import { C, F } from "../theme";
import { FX, Item, ItemKind, ToyColor, path } from "./factory";

// Bölüm 2 ortak parçaları: tek başına oyuncak, evet/hayır rozeti, tarayıcıdan geçen oyuncak.

export const ToySvg: React.FC<{ kind: ItemKind; color?: ToyColor; broken?: boolean; stamped?: boolean; size?: number }> = ({
  kind,
  color,
  broken,
  stamped,
  size = 1,
}) => (
  <svg width={150 * size} height={100 * size} viewBox="-75 -90 150 100" style={{ overflow: "visible" }}>
    <Item kind={kind} color={color} x={0} y={0} broken={broken} stamped={stamped} />
  </svg>
);

// Yeşil tik / kırmızımsı çarpı (oyundaki tarayıcı sonucu gibi). p: 0-1 belirme.
export const YesNo: React.FC<{ yes: boolean; size?: number; p?: number }> = ({ yes, size = 54, p = 1 }) => (
  <div
    style={{
      width: size,
      height: size,
      borderRadius: size / 2,
      backgroundColor: yes ? "#3FA45B" : "#C2452D",
      border: `4px solid ${C.ink}`,
      display: "flex",
      alignItems: "center",
      justifyContent: "center",
      flexShrink: 0,
      opacity: Math.min(1, p * 1.5),
      transform: `scale(${0.5 + 0.5 * p})`,
    }}
  >
    <svg width={size * 0.6} height={size * 0.6} viewBox="-20 -20 40 40">
      {yes ? (
        <path d="M-12 1 L-3 10 L13 -9" fill="none" stroke="#fff" strokeWidth={6} strokeLinecap="round" strokeLinejoin="round" />
      ) : (
        <path d="M-10 -10 L10 10 M10 -10 L-10 10" stroke="#fff" strokeWidth={6} strokeLinecap="round" />
      )}
    </svg>
  </div>
);

// Bandın başından masaya gelir, tarayıcı bakar, kutuya gider.
// Döndürür: konum, ışın (0-1) ve tarayıcı cevabının görünüp görünmediği.
export const toyRun = (frame: number, start: number, box: "A" | "B" | "C") => {
  const atTable = start + 24;
  const leave = start + 56;
  const pos = path(frame, [
    [start, FX.beltX0 + 60, FX.beltY],
    [atTable, (FX.pressX + FX.paintX) / 2, FX.tableY],
    [leave, (FX.pressX + FX.paintX) / 2, FX.tableY],
    [leave + 12, FX.boxes[box] - 40, FX.tableY - 90],
    [leave + 26, FX.boxes[box], FX.boxY],
  ]);
  const scan = interpolate(frame, [atTable, atTable + 6, leave - 4, leave], [0, 1, 1, 0], { extrapolateLeft: "clamp", extrapolateRight: "clamp" });
  return { ...pos, scan, showResult: frame >= atTable + 10 && frame < leave + 20, visible: frame >= start - 2 };
};

// "VE" / "VEYA" yazılı koyu yeşil hap (oyundaki op-chip).
export const OpPill: React.FC<{ text: string; size?: number; glow?: number }> = ({ text, size = 44, glow = 0 }) => (
  <div
    style={{
      padding: "6px 22px",
      borderRadius: 18,
      backgroundColor: "#285A32",
      color: "#fff",
      fontFamily: F.title,
      fontSize: size,
      letterSpacing: 1,
      border: `4px solid ${C.ink}`,
      boxShadow: glow > 0 ? `0 0 0 ${6 * glow}px rgba(255,196,46,${glow}), 0 0 ${30 * glow}px rgba(255,196,46,${0.8 * glow})` : "none",
    }}
  >
    {text}
  </div>
);

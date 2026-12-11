import React from "react";
import { interpolate } from "remotion";
import { FX, Item, ItemKind, ToyColor, path } from "./factory";

// Bölüm 3: döngünün bir turu = bir malzemenin üretimi. Ham plastik bantan masaya gelir,
// pres iner (oyuncak olur), boya püskürür, oyuncak kutuya gider. T: turun kare sayısı.
const clamp = { extrapolateLeft: "clamp" as const, extrapolateRight: "clamp" as const };
const TX = (FX.pressX + FX.paintX) / 2;

export type Turn = { start: number; T: number; kind: ItemKind; color: ToyColor; box: "A" | "B" | "C" };

export const turnState = (frame: number, t: Turn) => {
  const k = t.T / 72;
  const at = (f: number) => t.start + f * k;
  const pos = path(frame, [
    [at(0), FX.beltX0 + 200, FX.beltY],
    [at(18), TX, FX.tableY],
    [at(48), TX, FX.tableY],
    [at(58), FX.boxes[t.box] - 40, FX.tableY - 90],
    [at(70), FX.boxes[t.box], FX.boxY],
  ]);
  const press = interpolate(frame, [at(20), at(26), at(30), at(36)], [0, 1, 1, 0], clamp);
  const spray = interpolate(frame, [at(36), at(39), at(44), at(47)], [0, 1, 1, 0], clamp);
  const molded = frame >= at(27);
  const painted = frame >= at(41);
  return { ...pos, press, spray, molded, painted, active: frame >= t.start && frame < at(72), visible: frame >= t.start, done: frame >= at(70) };
};

export const TurnItem: React.FC<{ frame: number; t: Turn }> = ({ frame, t }) => {
  const s = turnState(frame, t);
  if (!s.visible) return null;
  return <Item kind={s.molded ? t.kind : "raw"} color={s.painted ? t.color : "white"} x={s.x} y={s.y} />;
};

// Bantta sırada bekleyen ham plastikler (en fazla 5 görünür).
export const BeltRaw: React.FC<{ n: number }> = ({ n }) => (
  <>
    {Array.from({ length: Math.min(5, Math.max(0, n)) }).map((_, i) => (
      <Item key={i} kind="raw" x={FX.beltX0 + 200 + i * 90} y={FX.beltY} scale={0.8} />
    ))}
  </>
);

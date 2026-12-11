import React from "react";
import { AbsoluteFill, interpolate, spring, useCurrentFrame, useVideoConfig } from "remotion";
import { C, F } from "../theme";
import type { Timeline } from "../timeline";

// Sıcak bej zemin, kenarlarda hafif kararma (oyundaki vignette gibi).
export const Background: React.FC<{ children?: React.ReactNode }> = ({ children }) => (
  <AbsoluteFill style={{ backgroundColor: C.bg, fontFamily: F.body, color: C.ink }}>
    <AbsoluteFill
      style={{ background: "radial-gradient(ellipse at 50% 45%, rgba(255,250,235,0.9) 0%, rgba(243,230,204,0) 60%, rgba(150,105,55,0.18) 100%)" }}
    />
    {children}
  </AbsoluteFill>
);

// 0→1 arası yaylı giriş. `from` karesinde başlar.
export const usePop = (from: number, damping = 14) => {
  const frame = useCurrentFrame();
  const { fps } = useVideoConfig();
  return spring({ frame: frame - from, fps, config: { damping, stiffness: 140, mass: 0.7 } });
};

// Belirip hafif büyüyerek yerine oturan kutu.
export const Pop: React.FC<{ from: number; style?: React.CSSProperties; children: React.ReactNode; rise?: number }> = ({
  from,
  style,
  children,
  rise = 24,
}) => {
  const p = usePop(from);
  return (
    <div
      style={{
        ...style,
        opacity: Math.min(1, p * 1.4) * Number(style?.opacity ?? 1),
        transform: `translateY(${(1 - p) * rise}px) scale(${0.85 + 0.15 * p})`,
      }}
    >
      {children}
    </div>
  );
};

export const fadeOut = (frame: number, at: number, len = 10) =>
  interpolate(frame, [at, at + len], [1, 0], { extrapolateLeft: "clamp", extrapolateRight: "clamp" });

// Tam cümle altyazı, okunabilir hızda (2 kelimelik parçalar yok).
export const Subtitles: React.FC<{ tl: Timeline }> = ({ tl }) => {
  const frame = useCurrentFrame();
  const cur = tl.spans.find((s) => frame >= s.from && frame < s.to + 6);
  if (!cur) return null;
  const a = interpolate(frame, [cur.from, cur.from + 5], [0, 1], { extrapolateRight: "clamp" });
  return (
    <AbsoluteFill style={{ justifyContent: "flex-end", alignItems: "center", paddingBottom: 54 }}>
      <div
        style={{
          opacity: a,
          maxWidth: 1500,
          padding: "14px 30px",
          borderRadius: 14,
          backgroundColor: "rgba(40,30,20,0.78)",
          color: C.white,
          fontFamily: F.body,
          fontWeight: 700,
          fontSize: 44,
          lineHeight: 1.25,
          textAlign: "center",
        }}
      >
        {cur.text}
      </div>
    </AbsoluteFill>
  );
};

// Defne'nin yer tutucusu (hardal sarısı daire, "D") ve yazılı balonu. Seslendirilmez.
export const DefneBubble: React.FC<{ from: number; to: number; text: string; x?: number; y?: number }> = ({
  from,
  to,
  text,
  x = 1300,
  y = 120,
}) => {
  const frame = useCurrentFrame();
  const p = usePop(from, 12);
  if (frame < from || frame > to + 12) return null;
  const out = fadeOut(frame, to);
  return (
    <div style={{ position: "absolute", left: x, top: y, display: "flex", alignItems: "flex-start", gap: 18, opacity: Math.min(1, p) * out }}>
      <div
        style={{
          width: 96,
          height: 96,
          borderRadius: 48,
          backgroundColor: C.defne,
          border: `5px solid ${C.ink}`,
          display: "flex",
          alignItems: "center",
          justifyContent: "center",
          fontFamily: F.title,
          fontSize: 54,
          color: C.ink,
          transform: `scale(${0.6 + 0.4 * p})`,
          flexShrink: 0,
        }}
      >
        D
      </div>
      <div
        style={{
          maxWidth: 440,
          padding: "18px 24px",
          borderRadius: 22,
          backgroundColor: C.white,
          border: `4px solid ${C.ink}`,
          fontSize: 34,
          fontWeight: 700,
          lineHeight: 1.25,
          transform: `scale(${0.8 + 0.2 * p})`,
          transformOrigin: "left center",
        }}
      >
        {text}
      </div>
    </div>
  );
};

// Oyun kaydı yerine 2B çizim kullanılan sahnelerde köşede küçük not (kayıt gelince kalkar).
export const PlaceholderTag: React.FC = () => (
  <div
    style={{
      position: "absolute",
      left: 24,
      top: 20,
      padding: "6px 14px",
      borderRadius: 10,
      border: `3px dashed ${C.brown}`,
      color: C.brown,
      fontSize: 22,
      fontWeight: 700,
      backgroundColor: "rgba(253,246,228,0.85)",
    }}
  >
    Yer tutucu · oyun kaydı gelecek
  </div>
);

// Kâğıt kart (oyundaki paneller gibi).
export const Card: React.FC<{ style?: React.CSSProperties; children: React.ReactNode }> = ({ style, children }) => (
  <div
    style={{
      backgroundColor: C.paper,
      border: `4px solid ${C.paperEdge}`,
      borderRadius: 24,
      boxShadow: "0 10px 0 rgba(150,105,55,0.18)",
      ...style,
    }}
  >
    {children}
  </div>
);

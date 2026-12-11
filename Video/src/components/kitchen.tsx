import React from "react";
import { C } from "../theme";

// Basit, yuvarlak köşeli mutfak çizimleri (oyunun "her şey yuvarlak" kuralı).
const stroke = { stroke: C.ink, strokeWidth: 6, strokeLinejoin: "round" as const, strokeLinecap: "round" as const };

export const Bread: React.FC<{ size?: number; toasted?: boolean }> = ({ size = 160, toasted }) => (
  <svg width={size} height={size} viewBox="0 0 160 160">
    <path
      d="M30 70 C10 70 10 25 45 25 L115 25 C150 25 150 70 130 70 L130 140 Q130 145 125 145 L35 145 Q30 145 30 140 Z"
      fill={toasted ? "#C98B45" : C.woodDark}
      {...stroke}
    />
    <path
      d="M42 74 C28 74 26 40 52 40 L108 40 C134 40 132 74 118 74 L118 132 L42 132 Z"
      fill={toasted ? "#E3A85C" : "#F7E2B5"}
      stroke="none"
    />
    {toasted && <path d="M55 70 L105 70 M55 95 L105 95 M55 120 L105 120" stroke="#A86A2C" strokeWidth={8} strokeLinecap="round" />}
  </svg>
);

export const Cheese: React.FC<{ size?: number }> = ({ size = 150 }) => (
  <svg width={size} height={size} viewBox="0 0 150 150">
    <path d="M15 120 L135 120 L135 60 L15 100 Z" fill={C.yellow} {...stroke} />
    <path d="M15 100 L135 60 L120 40 Z" fill="#F8DB8A" {...stroke} />
    <circle cx="55" cy="105" r="8" fill="#D9A21B" />
    <circle cx="95" cy="98" r="10" fill="#D9A21B" />
    <circle cx="115" cy="80" r="6" fill="#D9A21B" />
  </svg>
);

// Tost makinesi: makine boyası (lacivert gövde, adaçayı kapak). open: 0 kapalı → 1 açık.
export const Toaster: React.FC<{ size?: number; open?: number; on?: boolean }> = ({ size = 320, open = 0, on }) => (
  <svg width={size} height={size * 0.8} viewBox="0 0 320 256">
    <rect x="30" y="130" width="260" height="100" rx="26" fill={C.navy} {...stroke} />
    <g transform={`rotate(${-open * 40} 40 130)`}>
      <rect x="30" y="76" width="260" height="62" rx="26" fill={C.sage} {...stroke} />
      <rect x="250" y="94" width="58" height="22" rx="11" fill={C.ink} />
    </g>
    <circle cx="80" cy="182" r="14" fill={on ? C.safety : "#5E7088"} {...stroke} strokeWidth={4} />
    <rect x="120" y="172" width="140" height="18" rx="9" fill="#26405E" />
    <rect x="50" y="226" width="30" height="16" rx="6" fill={C.ink} />
    <rect x="240" y="226" width="30" height="16" rx="6" fill={C.ink} />
  </svg>
);

export const Counter: React.FC<{ width?: number }> = ({ width = 1000 }) => (
  <svg width={width} height={70} viewBox={`0 0 ${width} 70`}>
    <rect x="3" y="3" width={width - 6} height="40" rx="14" fill={C.wood} {...stroke} />
    <rect x="30" y="40" width={width - 60} height="26" rx="8" fill={C.woodDark} {...stroke} />
  </svg>
);

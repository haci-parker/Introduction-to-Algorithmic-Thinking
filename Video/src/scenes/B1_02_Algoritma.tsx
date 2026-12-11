import React from "react";
import { AbsoluteFill, Easing, interpolate, useCurrentFrame } from "remotion";
import { Background, Card, Pop, Subtitles, fadeOut, usePop } from "../components/common";
import { Bread, Cheese, Counter, Toaster } from "../components/kitchen";
import { TL } from "../script/bolum1";
import { C, F, FPS, upper } from "../theme";


export const tl02 = TL["B1-02"];

const STEPS = ["Tost makinesini aç.", "İki dilim ekmek al.", "Ekmeğin arasına peynir koy.", "Ekmeği makineye yerleştir, kapağı kapat.", "Pişince çıkar."];

const ease = { easing: Easing.inOut(Easing.cubic), extrapolateLeft: "clamp" as const, extrapolateRight: "clamp" as const };

export const B1_02_Algoritma: React.FC = () => {
  const frame = useCurrentFrame();
  const tl = tl02;

  const phaseB = tl.start("adim");
  const phaseC = tl.start("tanim");

  // Adımların belirdiği kareler: "sıra" cümlesine yayılır, son ikisi hemen ardından.
  const sira0 = tl.start("sira");
  const siraLen = tl.end("sira") - sira0;
  const stepAt = [sira0, sira0 + siraLen * 0.4, sira0 + siraLen * 0.75, tl.end("sira") + 6, tl.end("sira") + 22];

  // Mutfak: A'da ortada, B'de sola kayar ve küçülür, C'de kaybolur.
  const k = interpolate(frame, [phaseB, phaseB + 24], [0, 1], ease);
  const kitchenX = interpolate(k, [0, 1], [0, -470]);
  const kitchenS = interpolate(k, [0, 1], [1, 0.78]);
  const abOut = fadeOut(frame, phaseC - 8, 14);

  const lid = interpolate(frame, [stepAt[0], stepAt[0] + 12, stepAt[3], stepAt[3] + 12], [0, 1, 1, 0], ease);
  const toasted = frame >= stepAt[4];

  const qPop = usePop(tl.start("soru3"));
  const markPop = usePop(tl.start("soru1"));
  const stamp = usePop(tl.start("tebrik"), 9);

  return (
    <Background>
      {/* ---- A + B: mutfak ve tarif ---- */}
      <AbsoluteFill style={{ opacity: abOut }}>
        {/* Büyük soru işareti, soru kartı gelince küçülüp kartın yanına geçer */}
        <div
          style={{
            position: "absolute",
            left: 960 - 70,
            top: 70,
            fontFamily: F.title,
            fontSize: 190,
            color: C.defne,
            WebkitTextStroke: `6px ${C.ink}`,
            opacity: markPop * (1 - k),
            transform: `translate(${-qPop * 470}px, ${-qPop * 20}px) scale(${(0.5 + 0.5 * markPop) * (1 - 0.45 * qPop)}) rotate(${-8 + 8 * qPop}deg)`,
          }}
        >
          ?
        </div>
        <Pop from={tl.start("soru3")} style={{ position: "absolute", left: 0, right: 0, top: 120, display: "flex", justifyContent: "center", opacity: 1 - k }}>
          <Card style={{ padding: "22px 48px" }}>
            <div style={{ fontFamily: F.title, fontSize: 76, color: C.ink, letterSpacing: 1 }}>{upper("Tost nasıl yapılır?")}</div>
          </Card>
        </Pop>

        <div style={{ position: "absolute", left: 0, right: 0, top: 360, transform: `translateX(${kitchenX}px) scale(${kitchenS})`, transformOrigin: "50% 60%" }}>
          <div style={{ display: "flex", justifyContent: "center", alignItems: "flex-end", gap: 50, height: 300 }}>
            <Pop from={tl.at("soru2", 0.6)}>
              <Bread size={180} toasted={toasted} />
            </Pop>
            <Pop from={tl.at("soru2", 0.2)}>
              <Toaster size={380} open={lid} on={frame >= stepAt[0] && !toasted} />
            </Pop>
            <Pop from={tl.at("soru2", 1.0)}>
              <Cheese size={170} />
            </Pop>
          </div>
          <Pop from={tl.at("soru2", 0)} style={{ display: "flex", justifyContent: "center", marginTop: -6 }}>
            <Counter width={1000} />
          </Pop>
        </div>

        {/* Tarif kartı */}
        <Pop from={phaseB + 10} style={{ position: "absolute", left: 980, top: 150, width: 820 }}>
          <Card style={{ padding: "34px 44px 30px 44px", position: "relative" }}>
            <div style={{ fontFamily: F.title, fontSize: 60, color: C.brown, marginBottom: 18 }}>{upper("Tost tarifi")}</div>
            {STEPS.map((s, i) => (
              <Pop key={i} from={stepAt[i]} rise={14} style={{ display: "flex", alignItems: "center", gap: 22, margin: "14px 0" }}>
                <div
                  style={{
                    width: 62,
                    height: 62,
                    borderRadius: 31,
                    backgroundColor: C.yellow,
                    border: `4px solid ${C.ink}`,
                    display: "flex",
                    alignItems: "center",
                    justifyContent: "center",
                    fontFamily: F.title,
                    fontSize: 36,
                    flexShrink: 0,
                  }}
                >
                  {i + 1}
                </div>
                <div style={{ fontSize: 40, fontWeight: 700, lineHeight: 1.15 }}>{s}</div>
              </Pop>
            ))}
            {/* "Bu bir algoritma!" damgası */}
            <div
              style={{
                position: "absolute",
                right: -40,
                top: -50,
                padding: "12px 26px",
                border: `6px solid ${C.navy}`,
                borderRadius: 16,
                color: C.navy,
                backgroundColor: "rgba(253,246,228,0.92)",
                fontFamily: F.title,
                fontSize: 50,
                opacity: Math.min(1, stamp * 2),
                transform: `rotate(10deg) scale(${2.2 - 1.2 * stamp})`,
              }}
            >
              {upper("Bu bir algoritma!")}
            </div>
          </Card>
        </Pop>
      </AbsoluteFill>

      {/* ---- C: tanım ---- */}
      {frame >= phaseC - 4 && <Definition />}

      <Subtitles tl={tl} />
    </Background>
  );
};

const Definition: React.FC = () => {
  const frame = useCurrentFrame();
  const tl = tl02;
  const unut = tl.start("unut");
  const forget = interpolate(frame, [unut + 6, unut + 20], [0, 1], ease);
  const chips = ["Ekmek al", "Peynir koy", "Pişir"];

  return (
    <AbsoluteFill>
      <Pop from={tl.start("tanim")} style={{ position: "absolute", left: 0, right: 0, top: 70, display: "flex", justifyContent: "center" }}>
        <Card style={{ padding: "30px 60px", textAlign: "center", maxWidth: 1400 }}>
          <div style={{ fontFamily: F.title, fontSize: 110, color: C.brown, letterSpacing: 3, lineHeight: 1 }}>ALGORİTMA</div>
          <div style={{ fontSize: 50, fontWeight: 700, marginTop: 16 }}>Bir işi yapmak için sırayla izlenen adımlar.</div>
        </Card>
      </Pop>

      {/* Günlük hayattan algoritmalar: diş fırçalamak, ayakkabı bağlamak, okula gitmek */}
      <div
        style={{
          position: "absolute",
          left: 0,
          right: 0,
          top: 400,
          display: "flex",
          justifyContent: "center",
          gap: 70,
          opacity: fadeOut(frame, tl.start("makine") - 6, 12),
        }}
      >
        {DAILY.map((d, i) => (
          <Pop key={d.label} from={tl.at("ornek", [0, 1.7, 3.4][i])}>
            <Card style={{ width: 400, padding: "26px 20px", display: "flex", flexDirection: "column", alignItems: "center", gap: 14 }}>
              {d.icon}
              <div style={{ fontSize: 38, fontWeight: 700 }}>{d.label}</div>
            </Card>
          </Pop>
        ))}
      </div>

      {/* Makineler de algoritmayla çalışır */}
      <div style={{ position: "absolute", left: 160, top: 430, display: "flex", gap: 40, alignItems: "flex-end" }}>
        <Pop from={tl.at("makine", 0.2)}>
          <Laptop />
        </Pop>
        <Pop from={tl.at("makine", 1.2)}>
          <Press />
        </Pop>
      </div>
      <Pop from={tl.start("fark")} style={{ position: "absolute", left: 140, top: 760, width: 640, textAlign: "center" }}>
        <div style={{ fontSize: 46, fontWeight: 700, color: C.navy }}>Makine yalnızca söyleneni yapar.</div>
      </Pop>

      {/* Unutulan adım */}
      <Pop from={tl.at("fark", 0.4)} style={{ position: "absolute", left: 900, top: 430, width: 880 }}>
        <Card style={{ padding: "28px 34px" }}>
          <div style={{ display: "flex", alignItems: "center", gap: 14 }}>
            {chips.map((c, i) => {
              const missing = i === 1;
              return (
                <React.Fragment key={c}>
                  {i > 0 && <div style={{ fontFamily: F.title, fontSize: 44, color: C.brown }}>→</div>}
                  <div
                    style={{
                      padding: "14px 20px",
                      borderRadius: 12,
                      border: `4px ${missing && forget > 0.5 ? "dashed" : "solid"} ${C.brown}`,
                      backgroundColor: missing ? `rgba(255,255,255,${1 - forget})` : C.white,
                      color: missing ? `rgba(58,44,32,${1 - 0.75 * forget})` : C.ink,
                      fontSize: 38,
                      fontWeight: 700,
                      position: "relative",
                    }}
                  >
                    {c}
                    {missing && (
                      <div style={{ position: "absolute", left: "50%", top: -64, transform: `translateX(-50%) scale(${forget})`, fontFamily: F.title, fontSize: 60, color: C.defne, WebkitTextStroke: `3px ${C.ink}` }}>
                        ?
                      </div>
                    )}
                  </div>
                </React.Fragment>
              );
            })}
          </div>
          <div style={{ display: "flex", alignItems: "center", gap: 26, marginTop: 26, opacity: forget }}>
            <Bread size={130} toasted />
            <div style={{ fontSize: 44, fontWeight: 700 }}>Peynirsiz tost!</div>
          </div>
        </Card>
      </Pop>
    </AbsoluteFill>
  );
};

const s = { stroke: C.ink, strokeWidth: 6, strokeLinejoin: "round" as const };

const Laptop: React.FC = () => (
  <svg width={260} height={200} viewBox="0 0 260 200">
    <rect x="40" y="20" width="180" height="125" rx="16" fill={C.navy} {...s} />
    <rect x="58" y="38" width="144" height="88" rx="8" fill="#DCE6EE" />
    <path d="M75 60 L120 60 M75 82 L150 82 M75 104 L110 104" stroke={C.navy} strokeWidth={8} strokeLinecap="round" />
    <path d="M15 150 L245 150 L230 180 L30 180 Z" fill={C.sage} {...s} />
  </svg>
);

// Fabrikadaki kalıp presine benzer makine.
const Press: React.FC = () => {
  const frame = useCurrentFrame();
  const y = Math.max(0, Math.sin((frame / FPS) * Math.PI * 1.2)) * 26;
  return (
    <svg width={260} height={240} viewBox="0 0 260 240">
      <rect x="30" y="20" width="200" height="50" rx="16" fill={C.navy} {...s} />
      <rect x="45" y="70" width="24" height="120" rx="8" fill={C.sage} {...s} />
      <rect x="191" y="70" width="24" height="120" rx="8" fill={C.sage} {...s} />
      <rect x="95" y={70 + y} width="70" height="50" rx="12" fill={C.yellow} {...s} />
      <rect x="20" y="185" width="220" height="40" rx="14" fill={C.wood} {...s} />
    </svg>
  );
};

// Günlük hayat simgeleri (sade, yuvarlak çizgiler).
const DAILY: { label: string; icon: React.ReactNode }[] = [
  {
    label: "Diş fırçalamak",
    icon: (
      <svg width={180} height={140} viewBox="0 0 180 140">
        <rect x={20} y={80} width={140} height={26} rx={13} fill={C.sage} {...s} />
        <rect x={110} y={52} width={50} height={30} rx={6} fill={C.white} {...s} />
        {[118, 130, 142, 154].map((x) => (
          <line key={x} x1={x} y1={56} x2={x} y2={78} stroke={C.inkSoft} strokeWidth={3} />
        ))}
        <path d="M112 40 Q122 26 136 40 Q150 26 158 42" fill="none" stroke="#9CC5D9" strokeWidth={8} strokeLinecap="round" />
      </svg>
    ),
  },
  {
    label: "Ayakkabı bağlamak",
    icon: (
      <svg width={180} height={140} viewBox="0 0 180 140">
        <path d="M20 110 L20 60 Q20 46 34 46 L70 46 Q84 46 92 62 L104 80 Q160 84 164 104 L164 112 Q164 118 158 118 L26 118 Q20 118 20 110 Z" fill={C.navy} {...s} />
        <path d="M60 52 L96 80 M76 50 L104 74" stroke={C.white} strokeWidth={5} strokeLinecap="round" />
        <path d="M88 60 Q70 30 92 34 Q110 38 96 62 Q120 44 122 62 Q118 74 96 64" fill="none" stroke={C.white} strokeWidth={5} strokeLinecap="round" />
      </svg>
    ),
  },
  {
    label: "Okula gitmek",
    icon: (
      <svg width={180} height={140} viewBox="0 0 180 140">
        <path d="M66 34 Q66 14 90 14 Q114 14 114 34" fill="none" stroke={C.ink} strokeWidth={7} strokeLinecap="round" />
        <rect x={40} y={30} width={100} height={100} rx={24} fill={C.wood} {...s} />
        <rect x={58} y={74} width={64} height={40} rx={10} fill={C.woodDark} {...s} />
        <line x1={58} y1={88} x2={122} y2={88} stroke={C.ink} strokeWidth={4} />
      </svg>
    ),
  },
];

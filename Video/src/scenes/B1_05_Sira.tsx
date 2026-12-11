import React from "react";
import { AbsoluteFill, Easing, interpolate, useCurrentFrame } from "remotion";
import { Background, Card, DefneBubble, Pop, PlaceholderTag, Subtitles, fadeOut, usePop } from "../components/common";
import { GameBlock, BlockCat } from "../components/blocks";
import { Factory, FX, Item, path } from "../components/factory";
import { Bread } from "../components/kitchen";
import { TL } from "../script/bolum1";
import { C, F, upper } from "../theme";

const clamp = { extrapolateLeft: "clamp" as const, extrapolateRight: "clamp" as const };
const ease = { ...clamp, easing: Easing.inOut(Easing.cubic) };

const TOST = ["Tost makinesini aç.", "İki dilim ekmek al.", "Ekmeğin arasına peynir koy.", "Ekmeği makineye yerleştir.", "Pişince çıkar."];
const ROW = 92;

// Sıra önemli: peynir sona kayar (soğuk peynirli tost), fabrikada boya kalıptan önce gelir.
export const B1_05_Sira: React.FC = () => {
  const frame = useCurrentFrame();
  const tl = TL["B1-05"];
  const fab = tl.start("fabrika");
  const tostOut = fadeOut(frame, fab - 6, 12);

  // "Peynir koy" 3. sıradan en sona kayar, alttakiler bir yukarı çıkar.
  const mv = interpolate(frame, [tl.at("peynir", 0.8), tl.at("peynir", 2.0)], [0, 1], ease);
  const rowY = (i: number) => {
    if (i === 2) return interpolate(mv, [0, 1], [2, 4]) * ROW;
    if (i > 2) return (i - mv) * ROW;
    return i * ROW;
  };
  const lift = Math.sin(mv * Math.PI) * 30;
  const result = usePop(tl.at("peynir", 2.3));
  const q = usePop(tl.start("eriyecek"));
  const no = usePop(tl.start("hayir"), 8);
  const rule = usePop(tl.start("yanlis"));

  return (
    <Background>
      {/* ---- Tost ---- */}
      <AbsoluteFill style={{ opacity: tostOut }}>
        <Pop from={tl.start("degisirse")} style={{ position: "absolute", left: 120, top: 110, width: 820 }}>
          <Card style={{ padding: "30px 40px", height: 600, position: "relative" }}>
            <div style={{ fontFamily: F.title, fontSize: 56, color: C.brown }}>{upper("Tost tarifi")}</div>
            {TOST.map((t, i) => (
              <div
                key={i}
                style={{
                  position: "absolute",
                  left: 40,
                  top: 120 + rowY(i),
                  display: "flex",
                  alignItems: "center",
                  gap: 20,
                  transform: i === 2 ? `translateX(${lift}px)` : undefined,
                }}
              >
                <div
                  style={{
                    width: 58,
                    height: 58,
                    borderRadius: 29,
                    backgroundColor: i === 2 && mv > 0.02 ? "#F6A27A" : C.yellow,
                    border: `4px solid ${C.ink}`,
                    display: "flex",
                    alignItems: "center",
                    justifyContent: "center",
                    fontFamily: F.title,
                    fontSize: 32,
                  }}
                >
                  {i === 2 ? Math.round(3 + 2 * mv) : i > 2 ? Math.round(i + 1 - mv) : i + 1}
                </div>
                <div style={{ fontSize: 40, fontWeight: 700, color: i === 2 && mv > 0.02 ? "#A04A26" : C.ink }}>{t}</div>
              </div>
            ))}
          </Card>
        </Pop>

        {/* Sonuç: üstünde soğuk peynir duran tost */}
        <div style={{ position: "absolute", left: 1080, top: 170, opacity: result, transform: `scale(${0.7 + 0.3 * result})` }}>
          <div style={{ position: "relative", width: 360, height: 360 }}>
            <div style={{ position: "absolute", left: 60, top: 90 }}>
              <Bread size={240} toasted />
            </div>
            <svg style={{ position: "absolute", left: 95, top: 40, transform: `rotate(-12deg)` }} width={170} height={110} viewBox="0 0 170 110">
              <rect x={8} y={8} width={154} height={90} rx={6} fill={C.yellow} stroke={C.ink} strokeWidth={6} />
              <circle cx={50} cy={50} r={10} fill="#D9A21B" />
              <circle cx={110} cy={40} r={8} fill="#D9A21B" />
              <circle cx={95} cy={75} r={6} fill="#D9A21B" />
            </svg>
            <div style={{ position: "absolute", right: -10, top: 0, fontFamily: F.title, fontSize: 110, color: C.defne, WebkitTextStroke: `5px ${C.ink}`, opacity: q * (1 - no) }}>?</div>
            <div
              style={{
                position: "absolute",
                left: 30,
                top: 300,
                padding: "8px 30px",
                border: `7px solid #A04A26`,
                borderRadius: 16,
                color: "#A04A26",
                fontFamily: F.title,
                fontSize: 70,
                backgroundColor: "rgba(253,246,228,0.9)",
                opacity: Math.min(1, no * 2),
                transform: `rotate(-8deg) scale(${2 - no})`,
              }}
            >
              {upper("Hayır!")}
            </div>
          </div>
        </div>
        <div style={{ position: "absolute", left: 0, right: 0, top: 760, display: "flex", justifyContent: "center", opacity: rule, transform: `translateY(${(1 - rule) * 20}px)` }}>
          <div style={{ fontSize: 48, fontWeight: 700, color: C.navy }}>Aynı adımlar + yanlış sıra = yanlış sonuç</div>
        </div>
      </AbsoluteFill>

      {frame >= fab - 4 && <FactoryPart />}
      <Subtitles tl={tl} />
    </Background>
  );
};

// İki yanlış program: önce boya kalıptan önce, sonra gönder kalıptan önce.
const PROGRAM_1: { cat: BlockCat; label: string }[] = [
  { cat: "start", label: "Başla" },
  { cat: "paint", label: "Boya: mavi" },
  { cat: "belt", label: "Sıradaki malzemeyi al" },
  { cat: "mold", label: "Kalıba dök: araba" },
  { cat: "send", label: "Gönder → A" },
];
const PROGRAM_2: { cat: BlockCat; label: string }[] = [
  { cat: "start", label: "Başla" },
  { cat: "belt", label: "Sıradaki malzemeyi al" },
  { cat: "send", label: "Gönder → A" },
  { cat: "mold", label: "Kalıba dök: araba" },
];

const FactoryPart: React.FC = () => {
  const frame = useCurrentFrame();
  const tl = TL["B1-05"];
  // 1. hata: masa boşken boya.
  const run = tl.at("boyayamaz", 0.3);
  const spray = interpolate(frame, [run + 8, run + 14, run + 40, run + 46], [0, 1, 1, 0], clamp);
  const err = frame >= run + 20;
  // 2. hata: kalıba dökmeden gönder → kutuya ham plastik düşer.
  const second = tl.start("gonder2");
  const two = frame >= second;
  const swap = interpolate(frame, [second, second + 10], [0, 1], clamp);
  const p0 = tl.at("gonder2", 0.6);
  const p1 = tl.start("plastik");
  const raw = path(frame, [
    [p0, FX.beltX0 + 60, FX.beltY],
    [p0 + 40, FX.pressX, FX.tableY],
    [p1, FX.pressX, FX.tableY],
    [p1 + 14, FX.pressX + 200, FX.tableY - 120],
    [p1 + 30, FX.boxes.A, FX.boxY],
  ]);
  const blockState = (i: number) => {
    if (!two) return i === 1 && frame >= run ? (err ? "error" : "running") : "normal";
    if (i === 1 && frame >= p0 && frame < p1) return "running";
    if (i === 2 && frame >= p1) return frame >= p1 + 30 ? "error" : "running";
    return "normal";
  };
  const program = two ? PROGRAM_2 : PROGRAM_1;
  const qCard = usePop(tl.start("soru"));
  return (
    <AbsoluteFill>
      <Pop from={tl.start("fabrika")} style={{ position: "absolute", left: 70, top: 120, width: 560 }}>
        <Card style={{ padding: "26px 30px 34px 30px", height: 470 }}>
          <div style={{ fontFamily: F.title, fontSize: 44, color: C.brown, marginBottom: 14 }}>{upper("Program")}</div>
          <div style={{ opacity: two ? swap : 1 }}>
            {program.map((b, i) => (
              <div key={`${two}-${i}`} style={{ marginTop: i ? -2 : 0 }}>
                <GameBlock cat={b.cat} label={b.label} width={480} state={blockState(i)} />
              </div>
            ))}
          </div>
        </Card>
      </Pop>
      <Pop from={tl.start("fabrika")} style={{ position: "absolute", left: 650, top: 300 }}>
        <div style={{ transform: "scale(0.78)", transformOrigin: "0 0" }}>
          <Factory spray={two ? 0 : spray} paintColor="blue" highlight={two ? (frame >= p1 ? "boxes" : null) : frame >= run ? "paint" : null}>
            {two ? <Item kind="raw" x={raw.x} y={raw.y} /> : <Item kind="raw" x={FX.beltX0 + 60} y={FX.beltY} />}
          </Factory>
        </div>
      </Pop>
      <DefneBubble from={run + 22} to={second - 4} text="Hmm, boyanacak bir şey yok ki!" x={1180} y={110} />
      <DefneBubble from={p1 + 32} to={tl.start("soru") + 20} text="Kutuya oyuncak değil, ham plastik düştü!" x={1180} y={110} />
      <div style={{ position: "absolute", left: 0, right: 0, top: 690, display: "flex", justifyContent: "center", opacity: Math.min(1, qCard * 1.5), transform: `scale(${0.6 + 0.4 * qCard})` }}>
        <Card style={{ padding: "26px 56px", border: `6px solid ${C.ink}` }}>
          <div style={{ fontFamily: F.title, fontSize: 80, color: C.brown }}>{upper("Bu adım doğru yerde mi?")}</div>
        </Card>
      </div>
      <PlaceholderTag />
    </AbsoluteFill>
  );
};

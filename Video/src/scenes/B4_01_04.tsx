import React from "react";
import { AbsoluteFill, interpolate, useCurrentFrame } from "remotion";
import { Background, Card, DefneBubble, Pop, PlaceholderTag, Subtitles, fadeOut, usePop } from "../components/common";
import { Blk, GameBlock, LoopBlock } from "../components/blocks";
import { Factory, Item } from "../components/factory";
import { YesNo } from "../components/quality";
import { MIX, PackTurn, SetBlock, Truck, VarBox, VarLoopLabel, VarOval, packPos } from "../components/pack";
import { TL } from "../script/bolum4";
import { C, F, upper } from "../theme";

const clamp = { extrapolateLeft: "clamp" as const, extrapolateRight: "clamp" as const };

// n oyuncak art arda: bant → masa → kutu. Kaçıncı turda olunduğunu ve biten sayısını verir.
export const runTurns = (frame: number, start: number, T: number, n: number, box: (i: number) => "A" | "B", total = n) => {
  const turns: PackTurn[] = Array.from({ length: n }).map((_, i) => ({ start: start + i * T, T, kind: MIX[i % MIX.length].kind, color: MIX[i % MIX.length].color, box: box(i) }));
  const items = Array.from({ length: total }).map((_, i) => {
    const t = turns[i];
    if (!t) return <Item key={i} kind={MIX[i % MIX.length].kind} color={MIX[i % MIX.length].color} x={160 + i * 80} y={380} scale={0.8} />;
    const p = packPos(frame, t, i);
    return <Item key={i} kind={t.kind} color={t.color} x={p.x} y={p.y} scale={frame < t.start ? 0.8 : 1} />;
  });
  const started = turns.filter((t) => frame >= t.start).length;
  const done = turns.filter((t) => frame >= t.start + t.T * 0.9).length;
  return { items, turn: started, done, finished: frame >= start + n * T };
};

// ---- B4-01 · Kanca: Paket ve Sevkiyat Odası ----
export const B4_01_Kanca: React.FC = () => {
  const frame = useCurrentFrame();
  const tl = TL["B4-01"];
  const lights = interpolate(frame, [tl.start("son"), tl.start("son") + 30], [0.2, 1], clamp);
  const truckIn = interpolate(frame, [tl.start("kamyon"), tl.start("kamyon") + 30], [2200, 1340], clamp);
  // Makine sayamıyor: oyuncakları kutuya atıyor, tabelada "?"
  const s0 = tl.start("sorun");
  const run = runTurns(frame, s0, 34, 6, () => "A");
  const out = fadeOut(frame, tl.duration - 10, 10);
  return (
    <Background>
      <AbsoluteFill style={{ opacity: out }}>
        <Pop from={tl.at("seri", 0.2)} style={{ position: "absolute", left: 0, right: 0, top: 50, display: "flex", justifyContent: "center", opacity: fadeOut(frame, tl.start("son") - 6, 8) }}>
          <div style={{ display: "flex", alignItems: "center", gap: 18, padding: "14px 36px", borderRadius: 20, backgroundColor: C.paper, border: `5px solid ${C.ink}`, fontFamily: F.title, fontSize: 52, color: C.brown }}>
            {upper("Seri Üretim Odası")}
            <YesNo yes size={56} />
          </div>
        </Pop>
        <Pop from={tl.start("son")} style={{ position: "absolute", left: 0, right: 0, top: 50, display: "flex", justifyContent: "center" }}>
          <div style={{ padding: "16px 50px", backgroundColor: C.navy, color: C.paper, borderRadius: 20, border: `5px solid ${C.ink}`, fontFamily: F.title, fontSize: 60 }}>
            {upper("Paket ve Sevkiyat Odası")}
          </div>
        </Pop>
        <div style={{ position: "absolute", left: 40, top: 270, transform: "scale(0.8)", transformOrigin: "0 0" }}>
          <Factory room="pack" lights={lights} counter={frame >= s0 ? "?" : null} highlight={frame >= s0 && frame < tl.start("defne") ? "boxes" : null}>
            {frame >= s0 ? run.items : null}
          </Factory>
        </div>
        {frame >= tl.start("kamyon") && <Truck x={truckIn} y={720} boxes={0} scale={0.9} />}
        {frame >= s0 + 70 && (
          <Pop from={s0 + 70} style={{ position: "absolute", left: 860, top: 200 }}>
            <div style={{ padding: "10px 22px", borderRadius: 14, backgroundColor: "#C2452D", color: "#fff", fontSize: 36, fontWeight: 800 }}>Kaç tane oldu?</div>
          </Pop>
        )}
        <DefneBubble from={tl.start("defne")} to={tl.duration} text="Makinenin aklında bir sayı tutması lazım!" x={1240} y={170} />
        <PlaceholderTag />
      </AbsoluteFill>
      <Subtitles tl={tl} />
    </Background>
  );
};

// ---- B4-02 · Günlük örnek: skor → değişken ----
const Coin: React.FC<{ x: number; y: number; o: number }> = ({ x, y, o }) => (
  <g opacity={o}>
    <circle cx={x} cy={y} r={22} fill="#F2C230" stroke={C.ink} strokeWidth={5} />
    <circle cx={x} cy={y} r={10} fill="none" stroke="#C99A16" strokeWidth={4} />
  </g>
);

export const B4_02_Skor: React.FC = () => {
  const frame = useCurrentFrame();
  const tl = TL["B4-02"];
  const yer = tl.start("yer");
  const g1 = tl.start("bir");
  const g2 = tl.start("iki");
  const score = frame >= g2 + 16 ? 2 : frame >= g1 + 16 ? 1 : 0;
  // Karakter sağa yürür, altınlara değer
  const px = interpolate(frame, [g1 - 20, g1 + 16, g2 - 10, g2 + 16], [160, 420, 420, 640], clamp);
  const bump = (at: number) => interpolate(frame, [at + 16, at + 22, at + 30], [1, 1.35, 1], clamp);
  const sc = frame >= g2 ? bump(g2) : bump(g1);
  const p1Out = fadeOut(frame, yer - 8, 10);
  const def = usePop(tl.start("kutu"));
  const changeAt = tl.start("degis");
  const t = interpolate(frame, [changeAt + 10, changeAt + 30], [0, 1], clamp);
  return (
    <Background>
      {frame < yer + 4 && (
        <AbsoluteFill style={{ opacity: p1Out }}>
          <Pop from={tl.start("skor")} style={{ position: "absolute", left: 360, top: 170 }}>
            <div style={{ width: 1200, height: 560, borderRadius: 30, backgroundColor: "#9FD6F0", border: `8px solid ${C.ink}`, position: "relative", overflow: "hidden" }}>
              <svg width={1200} height={560} viewBox="0 0 1200 560">
                <rect x={0} y={430} width={1200} height={130} fill="#6FB46A" stroke={C.ink} strokeWidth={6} />
                <Coin x={460} y={380} o={frame < g1 + 16 ? 1 : 0} />
                <Coin x={680} y={380} o={frame < g2 + 16 ? 1 : 0} />
                <Coin x={900} y={380} o={1} />
                <g transform={`translate(${px} 430)`}>
                  <circle cx={0} cy={-120} r={30} fill="#F2C9A0" stroke={C.ink} strokeWidth={5} />
                  <rect x={-28} y={-90} width={56} height={60} rx={16} fill={C.navy} stroke={C.ink} strokeWidth={5} />
                  <line x1={-12} y1={-30} x2={-16} y2={0} stroke={C.ink} strokeWidth={10} strokeLinecap="round" />
                  <line x1={12} y1={-30} x2={18} y2={0} stroke={C.ink} strokeWidth={10} strokeLinecap="round" />
                </g>
              </svg>
              <div
                style={{
                  position: "absolute",
                  left: 30,
                  top: 26,
                  padding: "10px 26px",
                  borderRadius: 16,
                  backgroundColor: C.paper,
                  border: `5px solid ${C.ink}`,
                  fontFamily: F.title,
                  fontSize: 56,
                  color: C.brown,
                  transform: `scale(${sc})`,
                  transformOrigin: "0 0",
                  boxShadow: frame >= tl.start("kose") && frame < tl.end("kose") + 10 ? "0 0 0 8px rgba(255,196,46,0.9)" : "none",
                }}
              >
                {upper("Skor")}: {score}
              </div>
            </div>
          </Pop>
        </AbsoluteFill>
      )}
      {frame >= yer - 4 && (
        <AbsoluteFill>
          <Pop from={yer} style={{ position: "absolute", left: 300, top: 260 }}>
            <VarBox value={frame >= changeAt + 10 ? 5 : 2} prev={frame >= changeAt + 10 ? 2 : null} t={frame >= changeAt + 10 ? t : 1} label={frame >= tl.start("ad") ? "skor" : "skor"} size={1.4} glow={interpolate(frame, [tl.start("kutu"), tl.start("kutu") + 8, tl.end("kutu"), tl.end("kutu") + 10], [0, 1, 1, 0], clamp)} />
          </Pop>
          <div style={{ position: "absolute", left: 900, top: 330, opacity: Math.min(1, def * 1.4), transform: `scale(${0.85 + 0.15 * def})`, transformOrigin: "0 50%" }}>
            <Card style={{ padding: "26px 50px", textAlign: "center" }}>
              <div style={{ fontFamily: F.title, fontSize: 96, color: C.brown, lineHeight: 1 }}>{upper("Değişken")}</div>
              <div style={{ fontSize: 42, fontWeight: 700, marginTop: 14 }}>İçinde bir değer saklayan kutu.</div>
            </Card>
          </div>
          {frame >= tl.start("ad") && frame < tl.start("kutu") && (
            <Pop from={tl.start("ad")} style={{ position: "absolute", left: 900, top: 380 }}>
              <div style={{ fontFamily: F.title, fontSize: 110, color: C.brown }}>{upper("Değişken")}</div>
            </Pop>
          )}
        </AbsoluteFill>
      )}
      <Subtitles tl={tl} />
    </Background>
  );
};

// ---- B4-03 · Sayaç ve değer verme ----
export const B4_03_Sayac: React.FC = () => {
  const frame = useCurrentFrame();
  const tl = TL["B4-03"];
  const d4 = tl.at("dort", 0.8);
  const d7 = tl.at("yedi", 1.4);
  const value: number | null = frame >= d7 ? 7 : frame >= d4 ? 4 : null;
  const box = frame >= d7 ? { v: 7, prev: 4, t: interpolate(frame, [d7 + 10, d7 + 30], [0, 1], clamp) } : frame >= d4 ? { v: 4, prev: null, t: interpolate(frame, [d4 + 10, d4 + 30], [0, 1], clamp) } : { v: 0, prev: null, t: 1 };
  const signOn = frame >= tl.start("tabela");
  const typing = (at: number) => interpolate(frame, [at - 6, at, at + 10, at + 20], [0, 1, 1, 0], clamp);
  const ovalGlow = Math.max(interpolate(frame, [tl.start("oval"), tl.start("oval") + 8, tl.end("oval"), tl.end("oval") + 10], [0, 1, 1, 0], clamp), typing(d4), typing(d7));
  return (
    <Background>
      <Pop from={tl.start("tek")} style={{ position: "absolute", left: 220, top: 200 }}>
        <VarBox value={box.v} prev={box.prev} t={box.t} size={1.3} />
      </Pop>
      {signOn && (
        <Pop from={tl.start("tabela")} style={{ position: "absolute", left: 980, top: 170 }}>
          <div style={{ display: "flex", flexDirection: "column", alignItems: "center" }}>
            <div style={{ padding: "18px 44px", borderRadius: 22, backgroundColor: C.navy, color: "#fff", border: `6px solid ${C.ink}`, fontWeight: 900, fontSize: 60 }}>Sayaç: {box.v}</div>
            <div style={{ width: 10, height: 50, backgroundColor: "#8A8F96" }} />
            <svg width={240} height={130} viewBox="-120 -20 240 130">
              <path d="M-100 0 L100 0 L92 108 L-92 108 Z" fill="#C9965A" stroke={C.ink} strokeWidth={6} strokeLinejoin="round" />
              <text y={80} textAnchor="middle" fontFamily={F.title} fontSize={54} fill="#8A5E2E">
                A
              </text>
            </svg>
            <div style={{ fontSize: 30, fontWeight: 800, marginTop: 8 }}>Paket kutusunun tabelası</div>
          </div>
        </Pop>
      )}
      <Pop from={tl.start("blok")} style={{ position: "absolute", left: 980, top: 640 }}>
        <div style={{ transform: "scale(1.4)", transformOrigin: "0 0" }}>
          <SetBlock value={value} glow={ovalGlow} />
        </div>
      </Pop>
      {frame >= tl.start("tekSayi") && (
        <Pop from={tl.start("tekSayi")} style={{ position: "absolute", left: 160, top: 640 }}>
          <Card style={{ padding: "14px 30px", fontSize: 38, fontWeight: 800 }}>Kutuda aynı anda tek bir sayı</Card>
        </Pop>
      )}
      <Subtitles tl={tl} />
    </Background>
  );
};

// ---- B4-04 · Değişken + döngü ----
export const B4_04_DonguSayac: React.FC = () => {
  const frame = useCurrentFrame();
  const tl = TL["B4-04"];
  const kere = tl.start("kere");
  const guzel = tl.start("guzel");
  const p1Out = fadeOut(frame, guzel - 8, 10);
  // Oval sayaç bloğu sayı çipinin yerine sürüklenir
  const drag = interpolate(frame, [kere + 10, kere + 40], [0, 1], clamp);
  const filled = frame >= kere + 40;
  const db = tl.start("dortBes");
  const val = frame >= db + 50 ? 5 : 4;
  const T = 12;
  const r1 = db + 8;
  const r2 = db + 64;
  const turnNo = (start: number, n: number) => Math.min(n, Math.max(1, Math.floor((frame - start) / T) + 1));
  const counter = frame >= r2 ? `${turnNo(r2, 5)} / 5` : frame >= r1 ? `${turnNo(r1, 4)} / 4` : null;

  const y = tl.start("yarin");
  const twoVal = frame >= y + 20 ? 4 : 3;
  const tVal = interpolate(frame, [y + 20, y + 40], [0, 1], clamp);
  const wire = interpolate(frame, [tl.start("iki"), tl.start("iki") + 30], [0, 1], clamp);
  const flash = interpolate(frame, [tl.start("yalniz"), tl.start("yalniz") + 8, tl.end("yalniz"), tl.end("yalniz") + 10], [0, 1, 1, 0], clamp);
  return (
    <Background>
      {frame < guzel + 4 && (
        <AbsoluteFill style={{ opacity: p1Out }}>
          <Pop from={tl.start("once")} style={{ position: "absolute", left: 160, top: 260 }}>
            <div style={{ transform: "scale(1.2)", transformOrigin: "0 0" }}>
              {filled ? (
                <LoopBlock width={600} label={<VarLoopLabel filled glow={interpolate(frame, [kere + 40, kere + 50, kere + 70], [1, 1, 0], clamp)} />} counter={counter}>
                  <Blk cat="belt" label="Sıradaki malzemeyi al" width={460} />
                  <Blk cat="send" label="Gönder → A" width={460} />
                </LoopBlock>
              ) : (
                <LoopBlock width={600} count={6} countGlow={interpolate(frame, [kere - 4, kere + 6], [0, 1], clamp)}>
                  <Blk cat="belt" label="Sıradaki malzemeyi al" width={460} />
                  <Blk cat="send" label="Gönder → A" width={460} />
                </LoopBlock>
              )}
            </div>
          </Pop>
          {frame >= kere && !filled && (
            <div style={{ position: "absolute", left: interpolate(drag, [0, 1], [900, 200]), top: interpolate(drag, [0, 1], [700, 276]) }}>
              <VarOval glow={1} />
            </div>
          )}
          {frame >= kere && frame < kere + 14 && <div style={{ position: "absolute", left: 870, top: 760, fontSize: 30, fontWeight: 800 }}>sürükle</div>}
          <Pop from={tl.start("sorar")} style={{ position: "absolute", left: 1180, top: 220 }}>
            <VarBox value={val} prev={val === 5 ? 4 : null} t={val === 5 ? interpolate(frame, [db + 50, db + 62], [0, 1], clamp) : 1} size={1.1} glow={interpolate(frame, [tl.start("sorar"), tl.start("sorar") + 8, tl.end("sorar")], [0, 1, 0], clamp)} />
          </Pop>
          {frame >= tl.start("sorar") && (
            <svg width={1920} height={1080} style={{ position: "absolute", inset: 0 }}>
              <path d="M1190 400 Q1040 320 900 312" fill="none" stroke="#E39A1E" strokeWidth={6} strokeDasharray="14 12" strokeLinecap="round" opacity={0.8} />
            </svg>
          )}
          {frame >= r1 && (
            <Pop from={r1} style={{ position: "absolute", left: 1210, top: 600 }}>
              <div style={{ fontSize: 42, fontWeight: 800 }}>
                sayaç {val} → döngü <span style={{ color: C.brown }}>{val} kez</span>
              </div>
            </Pop>
          )}
        </AbsoluteFill>
      )}
      {frame >= guzel - 4 && (
        <AbsoluteFill>
          <Pop from={guzel} style={{ position: "absolute", left: 0, right: 0, top: 60, textAlign: "center" }}>
            <div style={{ fontFamily: F.title, fontSize: 60, color: C.brown }}>{upper("Bir kez yaz, her yerde kullan")}</div>
          </Pop>
          <Pop from={tl.start("iki")} style={{ position: "absolute", left: 120, top: 190 }}>
            <div style={{ transform: "scale(0.85)", transformOrigin: "0 0" }}>
              <GameBlock cat="start" label="Başla" width={420} />
              <SetBlock value={twoVal} glow={flash} />
              <div style={{ marginTop: 6 }}>
                <LoopBlock width={560} label={<VarLoopLabel filled glow={flash} />}>
                  <Blk cat="belt" label="Sıradaki malzemeyi al" width={440} />
                  <Blk cat="send" label="Gönder → A" width={440} />
                </LoopBlock>
              </div>
              <div style={{ marginTop: 6 }}>
                <LoopBlock width={560} label={<VarLoopLabel filled glow={flash} />}>
                  <Blk cat="belt" label="Sıradaki malzemeyi al" width={440} />
                  <Blk cat="send" label="Gönder → B" width={440} />
                </LoopBlock>
              </div>
            </div>
          </Pop>
          <Pop from={tl.start("iki")} style={{ position: "absolute", left: 1200, top: 260 }}>
            <VarBox value={twoVal} prev={twoVal === 4 ? 3 : null} t={twoVal === 4 ? tVal : 1} size={1.1} glow={flash} />
          </Pop>
          {wire > 0 && (
            <svg width={1920} height={1080} style={{ position: "absolute", inset: 0 }}>
              {[[318, 360], [318, 620]].map(([x, yy], i) => (
                <path key={i} d={`M1210 ${430 + i * 30} Q900 ${yy - 40} ${x + 130} ${yy}`} fill="none" stroke="#E39A1E" strokeWidth={6} strokeDasharray="1400" strokeDashoffset={1400 * (1 - wire)} strokeLinecap="round" />
              ))}
            </svg>
          )}
          {frame >= tl.start("iki") + 20 && (
            <div style={{ position: "absolute", left: 640, top: 340, display: "flex", flexDirection: "column", gap: 220 }}>
              {[0, 1].map((i) => (
                <div key={i} style={{ padding: "6px 18px", borderRadius: 14, backgroundColor: C.navy, color: "#fff", fontSize: 32, fontWeight: 900, boxShadow: flash > 0 ? `0 0 ${20 * flash}px rgba(255,196,46,0.9)` : "none" }}>
                  {twoVal} kez
                </div>
              ))}
            </div>
          )}
        </AbsoluteFill>
      )}
      <Subtitles tl={tl} />
    </Background>
  );
};

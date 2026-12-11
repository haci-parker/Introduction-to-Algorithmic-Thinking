import React from "react";
import { AbsoluteFill, interpolate, useCurrentFrame } from "remotion";
import { Background, Card, DefneBubble, Pop, PlaceholderTag, Subtitles, fadeOut, usePop } from "../components/common";
import { Blk, GameBlock, LoopBlock } from "../components/blocks";
import { FlowShape } from "../components/flow";
import { Factory, Item } from "../components/factory";
import { YesNo } from "../components/quality";
import { SetBlock, Truck, VarBox, VarLoopLabel, VarOval } from "../components/pack";
import { TL } from "../script/bolum4";
import { C, F, upper } from "../theme";
import { runTurns } from "./B4_01_04";

const clamp = { extrapolateLeft: "clamp" as const, extrapolateRight: "clamp" as const };
const H = 64; // blok yüksekliği (yaklaşık)

// ---- B4-05 · Önce değer ver, sonra kullan ----
export const B4_05_Once: React.FC = () => {
  const frame = useCurrentFrame();
  const tl = TL["B4-05"];
  const yuk = tl.start("yukari");
  const alt = tl.start("altinda");
  const son = tl.start("sonra");
  const kural = tl.start("kural");
  // Çalışan bloğu gösteren ok: Başla → döngü → sayaç = 4
  const step = frame >= son ? 2 : frame >= alt ? 1 : frame >= yuk + 20 ? 0 : -1;
  const value = frame >= son + 20 ? 4 : 0;
  // Kural: "sayaç = 4" yukarı taşınır
  const move = interpolate(frame, [kural + 20, kural + 50], [0, 1], clamp);
  const loopY = 90 + H * move; // döngü aşağı kayar
  const setY = interpolate(move, [0, 1], [90 + 262, 90]);
  const card = usePop(kural + 50);
  const arrowY = [40, 120, setY + 30][Math.max(0, step)];
  return (
    <Background>
      <Pop from={tl.start("dikkat")} style={{ position: "absolute", left: 0, right: 0, top: 50, textAlign: "center" }}>
        <div style={{ fontFamily: F.title, fontSize: 62, color: C.brown }}>{upper("Sayaca ne zaman değer verdin?")}</div>
      </Pop>
      <Pop from={tl.at("dikkat", 1.2)} style={{ position: "absolute", left: 230, top: 200 }}>
        <div style={{ position: "relative", width: 700, height: 520 }}>
          <div style={{ position: "absolute", left: 0, top: 0 }}>
            <GameBlock cat="start" label="Başla" width={420} state={step === 0 ? "running" : "normal"} />
          </div>
          <div style={{ position: "absolute", left: 0, top: loopY }}>
            <LoopBlock width={560} label={<VarLoopLabel filled />} state={step === 1 ? "error" : "normal"}>
              <Blk cat="belt" label="Sıradaki malzemeyi al" width={440} />
              <Blk cat="send" label="Gönder → A" width={440} />
            </LoopBlock>
          </div>
          <div style={{ position: "absolute", left: 0, top: setY, filter: move > 0 && move < 1 ? "drop-shadow(0 10px 10px rgba(0,0,0,0.3))" : "none" }}>
            <SetBlock value={4} state={step === 2 && move === 0 ? "running" : "normal"} glow={move > 0 && move < 1 ? 1 : 0} />
          </div>
          {step >= 0 && move === 0 && (
            <div style={{ position: "absolute", left: -90, top: arrowY - 30, fontFamily: F.title, fontSize: 64, color: "#E39A1E" }}>▶</div>
          )}
          {frame >= alt + 30 && move === 0 && (
            <Pop from={alt + 30} style={{ position: "absolute", left: 590, top: 100 }}>
              <div style={{ padding: "8px 20px", borderRadius: 14, backgroundColor: "#C2452D", color: "#fff", fontSize: 34, fontWeight: 800 }}>0 kez döner!</div>
            </Pop>
          )}
          {frame >= son + 20 && move === 0 && (
            <Pop from={son + 20} style={{ position: "absolute", left: 400, top: 340 }}>
              <div style={{ padding: "8px 20px", borderRadius: 14, backgroundColor: "#C2452D", color: "#fff", fontSize: 34, fontWeight: 800 }}>Çok geç!</div>
            </Pop>
          )}
        </div>
      </Pop>
      <Pop from={yuk} style={{ position: "absolute", left: 1180, top: 200 }}>
        <VarBox value={value} prev={value === 4 ? 0 : null} t={value === 4 ? interpolate(frame, [son + 20, son + 40], [0, 1], clamp) : 1} size={1.1} />
      </Pop>
      {frame >= tl.start("sifirKez") && frame < kural && (
        <Pop from={tl.start("sifirKez")} style={{ position: "absolute", left: 1150, top: 580, display: "flex", alignItems: "center", gap: 20 }}>
          <svg width={200} height={130} viewBox="-100 -20 200 130">
            <path d="M-90 0 L90 0 L84 100 L-84 100 Z" fill="#C9965A" stroke={C.ink} strokeWidth={6} strokeLinejoin="round" />
            <text y={74} textAnchor="middle" fontFamily={F.title} fontSize={50} fill="#8A5E2E">
              A
            </text>
          </svg>
          <div style={{ fontSize: 38, fontWeight: 800 }}>Kutu boş!</div>
        </Pop>
      )}
      <div style={{ position: "absolute", left: 0, right: 0, top: 790, display: "flex", justifyContent: "center", opacity: Math.min(1, card * 1.4), transform: `scale(${0.85 + 0.15 * card})` }}>
        <Card style={{ padding: "18px 50px", fontFamily: F.title, fontSize: 60, color: C.brown, border: `5px solid ${C.ink}` }}>{upper("Önce değer ver, sonra kullan")}</Card>
      </div>
      <Subtitles tl={tl} />
    </Background>
  );
};

// ---- B4-06 · Adım adım izle, tahmin et ----
export const B4_06_Tahmin: React.FC = () => {
  const frame = useCurrentFrame();
  const tl = TL["B4-06"];
  const akis = tl.start("akis");
  const p1Out = fadeOut(frame, akis - 8, 10);
  const r0 = tl.at("dortKez", 0.3);
  const T = Math.max(24, Math.floor((tl.start("sonuc") - r0) / 4));
  const run = runTurns(frame, r0, T, 4, () => "A", 7);
  const counter = frame >= r0 ? (run.finished ? "4 / 4 ✓" : `${Math.max(1, run.turn)} / 4`) : null;
  return (
    <Background>
      {frame < akis + 4 && (
        <AbsoluteFill style={{ opacity: p1Out }}>
          <Pop from={tl.start("tahmin")} style={{ position: "absolute", left: 0, right: 0, top: 40, textAlign: "center" }}>
            <div style={{ fontFamily: F.title, fontSize: 60, color: C.brown }}>{upper("Çalıştırmadan tahmin et")}</div>
          </Pop>
          <Pop from={tl.start("program")} style={{ position: "absolute", left: 80, top: 170 }}>
            <div style={{ transform: "scale(0.9)", transformOrigin: "0 0" }}>
              <GameBlock cat="start" label="Başla" width={420} />
              <SetBlock value={4} glow={interpolate(frame, [tl.start("takip"), tl.start("takip") + 8, tl.end("takip")], [0, 1, 0], clamp)} />
              <div style={{ marginTop: 6 }}>
                <LoopBlock width={560} label={<VarLoopLabel filled />} counter={counter}>
                  <Blk cat="belt" label="Sıradaki malzemeyi al" width={440} />
                  <Blk cat="send" label="Gönder → A" width={440} />
                </LoopBlock>
              </div>
            </div>
          </Pop>
          <Pop from={tl.start("yedi")} style={{ position: "absolute", left: 640, top: 330 }}>
            <div style={{ transform: "scale(0.8)", transformOrigin: "0 0" }}>
              <Factory room="pack" counter={4} beltRunning={frame >= r0 && !run.finished}>
                {run.items}
              </Factory>
            </div>
          </Pop>
          {frame >= tl.start("yedi") && frame < tl.start("sonuc") && (
            <Pop from={tl.at("program", 1.0)} style={{ position: "absolute", left: 1180, top: 170 }}>
              <Card style={{ padding: "14px 28px", fontSize: 38, fontWeight: 800, border: `4px solid ${C.navy}` }}>A'ya kaç oyuncak gider?</Card>
            </Pop>
          )}
          {frame >= tl.start("sonuc") && (
            <Pop from={tl.start("sonuc")} style={{ position: "absolute", left: 1060, top: 170, display: "flex", gap: 24 }}>
              <Card style={{ padding: "12px 26px", fontSize: 40, fontWeight: 800 }}>
                A: <span style={{ fontFamily: F.title, color: C.brown }}>4</span>
              </Card>
              <Card style={{ padding: "12px 26px", fontSize: 40, fontWeight: 800 }}>
                Bantta: <span style={{ fontFamily: F.title, color: C.brown }}>3</span>
              </Card>
            </Pop>
          )}
          <PlaceholderTag />
        </AbsoluteFill>
      )}
      {frame >= akis - 4 && <VarFlow />}
      <Subtitles tl={tl} />
    </Background>
  );
};

// Akış şeması: Başla → sayaç = 4 → Oyuncağı al, A'ya gönder (sayaç kadar, geri dönen ok) → Bitir
const VarFlow: React.FC = () => {
  const frame = useCurrentFrame();
  const tl = TL["B4-06"];
  const akis = tl.start("akis");
  const alt = tl.start("alt");
  const X = 800;
  const w = 460;
  const glowSet = interpolate(frame, [akis + 20, akis + 30, alt - 4, alt + 6], [0, 1, 1, 0], clamp);
  const back = interpolate(frame, [alt, alt + 30], [0, 1], clamp);
  const nodes = [
    { kind: "oval" as const, label: "Başla", y: 150, h: 80 },
    { kind: "rect" as const, label: "sayaç = 4", y: 290, h: 90 },
    { kind: "rect" as const, label: "Oyuncağı al, A'ya gönder", y: 450, h: 90 },
    { kind: "oval" as const, label: "Bitir", y: 640, h: 80 },
  ];
  return (
    <AbsoluteFill>
      <Pop from={akis} style={{ position: "absolute", left: 0, right: 0, top: 40, textAlign: "center" }}>
        <div style={{ fontFamily: F.title, fontSize: 60, color: C.brown }}>{upper("Akış şemasında değer verme")}</div>
      </Pop>
      {nodes.map((n, i) => (
        <Pop key={n.label} from={akis + 4 + i * 6} style={{ position: "absolute", left: X - w / 2, top: n.y }}>
          <FlowShape kind={n.kind} w={w} h={n.h} label={n.label} fontSize={36} glow={i === 1 ? glowSet : i === 2 ? back : 0} />
        </Pop>
      ))}
      <svg width={1920} height={1080} style={{ position: "absolute", inset: 0, overflow: "visible" }}>
        {[
          [230, 290],
          [380, 450],
          [540, 640],
        ].map(([a, b], i) => (
          <g key={i} opacity={frame >= akis + 10 + i * 6 ? 1 : 0}>
            <line x1={X} y1={a} x2={X} y2={b - 8} stroke={C.brown} strokeWidth={6} strokeLinecap="round" />
            <path d={`M${X - 12} ${b - 18} L${X} ${b - 4} L${X + 12} ${b - 18}`} fill="none" stroke={C.brown} strokeWidth={6} strokeLinecap="round" strokeLinejoin="round" />
          </g>
        ))}
        {/* Döngü: kutunun sağından çıkıp tekrar üstüne dönen ok */}
        {back > 0 && (
          <g opacity={back}>
            <path d={`M${X + w / 2} 510 L${X + w / 2 + 90} 510 L${X + w / 2 + 90} 420 L${X + 60} 420 L${X + 60} 442`} fill="none" stroke="#E39A1E" strokeWidth={7} strokeLinecap="round" strokeLinejoin="round" />
            <path d={`M${X + 48} 430 L${X + 60} 446 L${X + 72} 430`} fill="none" stroke="#E39A1E" strokeWidth={7} strokeLinecap="round" strokeLinejoin="round" />
            <text x={X + w / 2 + 110} y={470} fontSize={34} fontWeight={800} fill={C.ink}>
              sayaç kadar
            </text>
          </g>
        )}
      </svg>
    </AbsoluteFill>
  );
};

// ---- B4-07 · Özet ----
export const B4_07_Ozet: React.FC = () => {
  const tl = TL["B4-07"];
  const cards = [
    { id: "degisken", title: "Değişken", text: "İçinde bir değer saklayan kutu", icon: <VarBox value={4} size={0.55} /> },
    { id: "deger", title: "Değer ver", text: "\"sayaç =\" bloğuyla", icon: <SetBlock value={4} width={280} /> },
    {
      id: "doner",
      title: "Sayaç kadar",
      text: "Döngü sayacın değeri kadar döner",
      icon: (
        <div style={{ transform: "scale(0.7)" }}>
          <LoopBlock width={420} label={<VarLoopLabel filled />}>
            <div style={{ height: 20 }} />
          </LoopBlock>
        </div>
      ),
    },
    { id: "once", title: "Önce değer", text: "Kullanmadan önce değer ver", icon: (
        <div style={{ transform: "scale(0.6)", display: "flex", flexDirection: "column", alignItems: "flex-start" }}>
          <div style={{ display: "flex", alignItems: "center", gap: 10 }}>
            <div style={{ fontFamily: F.title, fontSize: 50, color: C.brown, width: 50 }}>1</div>
            <SetBlock value={4} width={300} />
          </div>
          <div style={{ display: "flex", alignItems: "center", gap: 10, marginTop: 10 }}>
            <div style={{ fontFamily: F.title, fontSize: 50, color: C.brown, width: 50 }}>2</div>
            <LoopBlock width={400} label={<VarLoopLabel filled />}>
              <div style={{ height: 10 }} />
            </LoopBlock>
          </div>
        </div>
      ) },
  ];
  return (
    <Background>
      <Pop from={tl.start("toparla")} style={{ position: "absolute", left: 0, right: 0, top: 70, textAlign: "center" }}>
        <div style={{ fontFamily: F.title, fontSize: 96, color: C.brown, letterSpacing: 2 }}>{upper("Hadi toparlayalım")}</div>
      </Pop>
      <div style={{ position: "absolute", left: 0, right: 0, top: 290, display: "flex", justifyContent: "center", gap: 36 }}>
        {cards.map((c) => (
          <Pop key={c.id} from={tl.start(c.id)} rise={40}>
            <Card style={{ width: 380, height: 460, padding: "30px 26px", display: "flex", flexDirection: "column", alignItems: "center", textAlign: "center", gap: 18 }}>
              <div style={{ height: 180, display: "flex", alignItems: "center", justifyContent: "center" }}>{c.icon}</div>
              <div style={{ fontFamily: F.title, fontSize: 44, color: C.brown, lineHeight: 1.05 }}>{upper(c.title)}</div>
              <div style={{ fontSize: 32, fontWeight: 700, lineHeight: 1.2 }}>{c.text}</div>
            </Card>
          </Pop>
        ))}
      </div>
      <Subtitles tl={tl} />
    </Background>
  );
};

// ---- B4-08 · Göreve geçiş ----
export const B4_08_Gecis: React.FC = () => {
  const frame = useCurrentFrame();
  const tl = TL["B4-08"];
  const kamyon = tl.start("kamyon");
  const ikinci = tl.start("ikinci");
  const usta = tl.start("usta");
  const infoOut = fadeOut(frame, kamyon - 10, 12);
  const drive = interpolate(frame, [tl.at("kamyon", 1.2), tl.start("oda")], [0, 1], clamp);
  const lights = interpolate(frame, [tl.at("oda", 0.2), tl.at("oda", 1.8)], [0.15, 1], clamp);
  const btn = usePop(tl.start("hadi"), 9);
  const pulse = 1 + 0.04 * Math.sin(frame / 4) * (btn > 0.95 ? 1 : 0);
  const out = fadeOut(frame, tl.duration - 14, 14);
  return (
    <Background>
      {frame < kamyon + 4 && (
        <AbsoluteFill style={{ opacity: infoOut }}>
          <StageChips />
          {frame < ikinci + 4 && (
            <AbsoluteFill style={{ opacity: fadeOut(frame, ikinci - 8, 10) }}>
              <Stage1Demo />
            </AbsoluteFill>
          )}
          {frame >= ikinci - 4 && frame < usta + 4 && (
            <AbsoluteFill style={{ opacity: fadeOut(frame, usta - 8, 10) }}>
              <Stage2Card />
            </AbsoluteFill>
          )}
          {frame >= usta - 4 && <UstaPart />}
        </AbsoluteFill>
      )}
      {frame >= kamyon - 8 && (
        <AbsoluteFill style={{ opacity: interpolate(frame, [kamyon - 6, kamyon + 6], [0, 1], clamp) * out }}>
          {frame >= tl.start("oda") && (
            <Pop from={tl.start("oda")} style={{ position: "absolute", left: 0, right: 0, top: 50, display: "flex", justifyContent: "center" }}>
              <div style={{ padding: "16px 50px", backgroundColor: C.navy, color: C.paper, borderRadius: 20, border: `5px solid ${C.ink}`, fontFamily: F.title, fontSize: 60 }}>
                {upper("Paket ve Sevkiyat Odası")}
              </div>
            </Pop>
          )}
          {/* Yol ve kamyon */}
          <div style={{ position: "absolute", left: 0, right: 0, top: 700, height: 120, backgroundColor: "#8A7F74", borderTop: `6px solid ${C.ink}`, borderBottom: `6px solid ${C.ink}`, opacity: 1 - lights * 0.9 }} />
          {frame < tl.start("oda") + 10 && (
            <div style={{ opacity: fadeOut(frame, tl.start("oda") - 4, 12) }}>
              <Truck x={interpolate(drive, [0, 1], [640, 2100])} y={760} boxes={2} />
            </div>
          )}
          {frame >= tl.start("oda") - 4 && (
            <div style={{ position: "absolute", left: 160, top: 200, opacity: interpolate(frame, [tl.start("oda") - 4, tl.start("oda") + 8], [0, 1], clamp) }}>
              <Factory room="pack" lights={lights} counter={0} />
            </div>
          )}
          <DefneBubble from={tl.at("oda", 1.0)} to={tl.duration} text="Hazırsan makineye saymayı öğretelim!" x={140} y={190} />
          <div style={{ position: "absolute", left: 0, right: 0, top: 800, display: "flex", justifyContent: "center", opacity: Math.min(1, btn * 1.5), transform: `scale(${(0.6 + 0.4 * btn) * pulse})` }}>
            <div style={{ padding: "18px 70px", borderRadius: 24, backgroundColor: C.safety, border: `6px solid ${C.ink}`, fontFamily: F.title, fontSize: 72, color: C.ink, boxShadow: "0 10px 0 rgba(58,44,32,0.35)" }}>
              {upper("Başla →")}
            </div>
          </div>
          <PlaceholderTag />
        </AbsoluteFill>
      )}
      <Subtitles tl={tl} />
    </Background>
  );
};

const StageChips: React.FC = () => {
  const frame = useCurrentFrame();
  const tl = TL["B4-08"];
  const chips = [
    { name: "Aşama 1", note: "sayaç = 4", at: tl.at("birinci", 0.4) },
    { name: "Aşama 2", note: "İki döngü, tek sayaç", at: tl.at("ikinci", 0.4) },
    { name: "Usta Görevi", note: "", at: 0 },
  ];
  const ustaGlow = interpolate(frame, [tl.start("usta"), tl.start("usta") + 8], [0, 1], clamp);
  return (
    <div style={{ position: "absolute", left: 0, right: 0, top: 60, display: "flex", justifyContent: "center", alignItems: "flex-start", gap: 26 }}>
      {chips.map((c, i) => {
        const usta = i === 2;
        return (
          <React.Fragment key={c.name}>
            {i > 0 && (
              <Pop from={tl.at("asamalar", 0.4 + i * 0.5)}>
                <div style={{ fontFamily: F.title, fontSize: 46, color: C.brown, marginTop: 12 }}>→</div>
              </Pop>
            )}
            <Pop from={tl.at("asamalar", 0.3 + i * 0.6)} style={{ display: "flex", flexDirection: "column", alignItems: "center", gap: 12 }}>
              <div
                style={{
                  padding: "14px 30px",
                  borderRadius: 18,
                  backgroundColor: usta ? C.navy : C.paper,
                  color: usta ? C.paper : C.ink,
                  border: `5px solid ${usta && ustaGlow > 0.5 ? C.safety : C.ink}`,
                  fontFamily: F.title,
                  fontSize: 44,
                  boxShadow: usta ? `0 0 ${40 * ustaGlow}px rgba(255,196,46,${0.9 * ustaGlow})` : "none",
                }}
              >
                {upper(c.name)}
              </div>
              {c.note && (
                <Pop from={c.at}>
                  <div style={{ padding: "4px 14px", borderRadius: 12, backgroundColor: "#6E6E82", color: "#fff", fontSize: 26, fontWeight: 800 }}>{c.note}</div>
                </Pop>
              )}
            </Pop>
          </React.Fragment>
        );
      })}
    </div>
  );
};

// Aşama 1: ovale 4 yazılır, döngü konur, oval sayaç boşluğa sürüklenir, kutu kapanır.
const Stage1Demo: React.FC = () => {
  const frame = useCurrentFrame();
  const tl = TL["B4-08"];
  const yaz = tl.at("yaz", 1.6);
  const tek = tl.start("tekrar");
  const sur = tl.start("surukle");
  const drag = interpolate(frame, [sur + 20, sur + 60], [0, 1], clamp);
  const filled = frame >= sur + 60;
  const lid = interpolate(frame, [tl.at("kapanir", 0.8), tl.at("kapanir", 1.8)], [0, 1], clamp);
  return (
    <AbsoluteFill>
      <Pop from={tl.start("birinci")} style={{ position: "absolute", left: 160, top: 260 }}>
        <div style={{ transform: "scale(1.1)", transformOrigin: "0 0" }}>
          <GameBlock cat="start" label="Başla" width={420} />
          <SetBlock value={frame >= yaz ? 4 : null} glow={interpolate(frame, [yaz - 20, yaz - 10, yaz + 10, yaz + 20], [0, 1, 1, 0], clamp)} />
          {frame >= tek && (
            <Pop from={tek} style={{ marginTop: 6 }}>
              <LoopBlock width={560} label={<VarLoopLabel filled={filled} glow={!filled && frame >= sur ? 1 : filled ? interpolate(frame, [sur + 60, sur + 80], [1, 0], clamp) : 0} />}>
                <Blk cat="belt" label="Sıradaki malzemeyi al" width={440} />
                <Blk cat="send" label="Gönder → A" width={440} />
              </LoopBlock>
            </Pop>
          )}
        </div>
      </Pop>
      {/* Palet: oval sayaç bloğu */}
      <Pop from={tl.start("surukle")} style={{ position: "absolute", left: 1000, top: 280 }}>
        <Card style={{ padding: "16px 26px" }}>
          <div style={{ fontSize: 28, fontWeight: 800, marginBottom: 10 }}>Bloklar</div>
          <div style={{ opacity: frame >= sur + 20 && !filled ? 0.35 : 1 }}>
            <VarOval />
          </div>
        </Card>
      </Pop>
      {frame >= sur + 20 && !filled && (
        <div style={{ position: "absolute", left: interpolate(drag, [0, 1], [1028, 205]), top: interpolate(drag, [0, 1], [338, 440]) }}>
          <VarOval glow={1} />
        </div>
      )}
      {frame >= tl.start("kapanir") && (
        <Pop from={tl.start("kapanir")} style={{ position: "absolute", left: 1200, top: 520 }}>
          <svg width={300} height={240} viewBox="-150 -110 300 240" style={{ overflow: "visible" }}>
            <path d="M-110 0 L110 0 L100 120 L-100 120 Z" fill="#C9965A" stroke={C.ink} strokeWidth={6} strokeLinejoin="round" />
            <g transform={`rotate(${-130 * (1 - lid)} -110 0)`}>
              <rect x={-110} y={-10} width={110} height={18} rx={4} fill="#B7834A" stroke={C.ink} strokeWidth={5} />
            </g>
            <g transform={`rotate(${130 * (1 - lid)} 110 0)`}>
              <rect x={0} y={-10} width={110} height={18} rx={4} fill="#B7834A" stroke={C.ink} strokeWidth={5} />
            </g>
            <text y={90} textAnchor="middle" fontFamily={F.title} fontSize={54} fill="#8A5E2E">
              4
            </text>
          </svg>
        </Pop>
      )}
    </AbsoluteFill>
  );
};

const Stage2Card: React.FC = () => {
  const tl = TL["B4-08"];
  return (
    <AbsoluteFill>
      <Pop from={tl.at("ikinci", 0.8)} style={{ position: "absolute", left: 0, right: 0, top: 290, display: "flex", justifyContent: "center", alignItems: "center", gap: 40 }}>
        <Card style={{ padding: "20px 30px", display: "flex", alignItems: "center", gap: 6 }}>
          <svg width={540} height={90} viewBox="0 -80 540 90" style={{ overflow: "visible" }}>
            {Array.from({ length: 6 }).map((_, i) => (
              <Item key={i} kind={(["duck", "ball", "car"] as const)[i % 3]} color={(["red", "blue", "green"] as const)[i % 3]} x={45 + i * 90} y={0} scale={0.75} />
            ))}
          </svg>
        </Card>
        <div style={{ display: "flex", flexDirection: "column", gap: 16, fontSize: 40, fontWeight: 800 }}>
          <div>3 → A'daki kutu</div>
          <div>3 → B</div>
        </div>
      </Pop>
      <Pop from={tl.start("birKez")} style={{ position: "absolute", left: 0, right: 0, top: 560, display: "flex", justifyContent: "center", gap: 24, alignItems: "center" }}>
        <SetBlock value={3} />
        <div style={{ fontFamily: F.title, fontSize: 50, color: C.brown }}>→</div>
        {[0, 1].map((i) => (
          <div key={i} style={{ transform: "scale(0.8)" }}>
            <LoopBlock width={420} label={<VarLoopLabel filled />}>
              <div style={{ height: 20 }} />
            </LoopBlock>
          </div>
        ))}
      </Pop>
    </AbsoluteFill>
  );
};

const UstaPart: React.FC = () => {
  const frame = useCurrentFrame();
  const tl = TL["B4-08"];
  const hata = usePop(tl.start("hata"), 10);
  const can = [
    { ok: false, text: "Yeni blok ekleme", at: tl.at("ekleme", 0.3) },
    { ok: false, text: "Blok silme", at: tl.at("ekleme", 1.5) },
    { ok: true, text: "Yerini değiştir", at: tl.at("degistir", 0.5) },
    { ok: true, text: "Ayarını değiştir", at: tl.at("degistir", 1.4) },
  ];
  const step = tl.start("adim");
  const pressed = frame >= step + 20 && frame < step + 26;
  return (
    <AbsoluteFill>
      <Pop from={tl.start("usta")} style={{ position: "absolute", left: 90, top: 290, width: 820 }}>
        <Card style={{ padding: "24px 34px" }}>
          <div style={{ display: "flex", alignItems: "center", justifyContent: "space-between" }}>
            <div style={{ fontFamily: F.title, fontSize: 44, color: C.brown }}>{upper("Sevkiyat kuralı")}</div>
            {frame >= tl.start("hata") && (
              <div style={{ padding: "6px 18px", borderRadius: 14, backgroundColor: "#C2452D", color: "#fff", fontFamily: F.title, fontSize: 36, transform: `scale(${0.6 + 0.4 * hata})` }}>
                {upper("2 hata!")}
              </div>
            )}
          </div>
          {[
            { text: "İlk 5 oyuncak → A'daki kutu", at: tl.at("kural", 0.6) },
            { text: "Kalanlar → B", at: tl.at("kural", 2.4) },
          ].map((r) => (
            <Pop key={r.text} from={r.at} rise={10} style={{ display: "flex", alignItems: "center", gap: 18, marginTop: 16 }}>
              <svg width={70} height={56} viewBox="-60 -70 120 80" style={{ overflow: "visible" }}>
                <Item kind="ball" color="blue" x={0} y={0} scale={0.9} />
              </svg>
              <div style={{ fontSize: 38, fontWeight: 800 }}>{r.text}</div>
            </Pop>
          ))}
        </Card>
      </Pop>
      <Pop from={tl.start("ekleme")} style={{ position: "absolute", left: 980, top: 290, width: 560 }}>
        <Card style={{ padding: "24px 34px" }}>
          {can.map((r) => (
            <Pop key={r.text} from={r.at} rise={10} style={{ display: "flex", alignItems: "center", gap: 18, margin: "10px 0" }}>
              <YesNo yes={r.ok} size={50} />
              <div style={{ fontSize: 36, fontWeight: 800 }}>{r.text}</div>
            </Pop>
          ))}
        </Card>
      </Pop>
      <Pop from={step} style={{ position: "absolute", left: 980, top: 640, display: "flex", alignItems: "center", gap: 24 }}>
        <div
          style={{
            padding: "16px 26px",
            borderRadius: 18,
            backgroundColor: C.safety,
            border: `5px solid ${C.ink}`,
            fontFamily: F.title,
            fontSize: 40,
            transform: `scale(${pressed ? 0.9 : 1})`,
            boxShadow: pressed ? "none" : "0 8px 0 rgba(58,44,32,0.35)",
            whiteSpace: "nowrap",
          }}
        >
          {upper("Adım adım")} ▶|
        </div>
        {frame >= step + 30 && (
          <div style={{ padding: "10px 22px", borderRadius: 16, backgroundColor: C.navy, color: "#fff", border: `4px solid ${C.ink}`, fontWeight: 900, fontSize: 36 }}>Sayaç: ?</div>
        )}
      </Pop>
    </AbsoluteFill>
  );
};

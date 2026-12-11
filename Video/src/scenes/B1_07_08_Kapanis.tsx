import React from "react";
import { AbsoluteFill, interpolate, useCurrentFrame } from "remotion";
import { Background, Card, DefneBubble, Pop, PlaceholderTag, Subtitles, fadeOut, usePop } from "../components/common";
import { BlockCat, GameBlock } from "../components/blocks";
import { Factory } from "../components/factory";
import { TL } from "../script/bolum1";
import { C, F, upper } from "../theme";

const clamp = { extrapolateLeft: "clamp" as const, extrapolateRight: "clamp" as const };

// ---- B1-07 · Özet: dört kart ----
export const B1_07_Ozet: React.FC = () => {
  const tl = TL["B1-07"];
  const cards: { id: string; title: string; text: string; icon: React.ReactNode }[] = [
    { id: "tanim", title: "Algoritma", text: "Sırayla izlenen adımlar", icon: <ListIcon /> },
    { id: "girdi", title: "Girdi / Çıktı", text: "Ne girer, ne çıkar?", icon: <IoIcon /> },
    { id: "kucuk", title: "Küçük adımlar", text: "Büyük işi parçalara böl", icon: <BlocksIcon /> },
    { id: "sira", title: "Sıra", text: "Her adım doğru yerde", icon: <OrderIcon /> },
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
              <div style={{ height: 180, display: "flex", alignItems: "center" }}>{c.icon}</div>
              <div style={{ fontFamily: F.title, fontSize: 50, color: C.brown, lineHeight: 1.05 }}>{upper(c.title)}</div>
              <div style={{ fontSize: 36, fontWeight: 700, lineHeight: 1.2 }}>{c.text}</div>
            </Card>
          </Pop>
        ))}
      </div>
      <Subtitles tl={tl} />
    </Background>
  );
};

const st = { stroke: C.ink, strokeWidth: 5, strokeLinejoin: "round" as const, strokeLinecap: "round" as const };

const ListIcon: React.FC = () => (
  <svg width={170} height={170} viewBox="0 0 170 170">
    <rect x={20} y={10} width={130} height={150} rx={16} fill={C.paper} {...st} />
    {[0, 1, 2].map((i) => (
      <g key={i}>
        <circle cx={50} cy={50 + i * 40} r={13} fill={C.yellow} {...st} strokeWidth={4} />
        <line x1={75} y1={50 + i * 40} x2={128} y2={50 + i * 40} stroke={C.ink} strokeWidth={8} strokeLinecap="round" />
      </g>
    ))}
  </svg>
);
const IoIcon: React.FC = () => (
  <svg width={260} height={120} viewBox="0 0 260 120">
    <path d="M10 30 L80 30 L60 90 L-10 90 Z" transform="translate(14 0)" fill={C.peach} {...st} />
    <line x1={100} y1={60} x2={150} y2={60} stroke={C.brown} strokeWidth={8} strokeLinecap="round" />
    <path d="M140 46 L156 60 L140 74" fill="none" stroke={C.brown} strokeWidth={8} strokeLinecap="round" strokeLinejoin="round" />
    <path d="M180 30 L250 30 L230 90 L160 90 Z" fill={C.peach} {...st} />
  </svg>
);
const BlocksIcon: React.FC = () => (
  <div style={{ transform: "scale(0.55)", transformOrigin: "50% 50%", display: "flex", flexDirection: "column", width: 300 }}>
    <GameBlock cat="belt" label="Al" width={300} />
    <GameBlock cat="mold" label="Kalıba dök" width={300} style={{ marginTop: -2 }} />
    <GameBlock cat="paint" label="Boya" width={300} style={{ marginTop: -2 }} />
  </div>
);
const OrderIcon: React.FC = () => (
  <svg width={260} height={100} viewBox="0 0 260 100">
    {[0, 1, 2].map((i) => (
      <g key={i}>
        <circle cx={40 + i * 90} cy={50} r={32} fill={C.yellow} {...st} />
        <text x={40 + i * 90} y={64} textAnchor="middle" fontFamily={F.title} fontSize={40} fill={C.ink}>
          {i + 1}
        </text>
        {i < 2 && <path d={`M${78 + i * 90} 50 L${92 + i * 90} 50`} stroke={C.brown} strokeWidth={7} strokeLinecap="round" />}
      </g>
    ))}
  </svg>
);

// ---- B1-08 · Göreve geçiş: önce bu odada neler var (aşamalar, Usta Görevi kuralları, Adım adım),
// sonra oda ışıkları yanar ----
export const B1_08_Gecis: React.FC = () => {
  const frame = useCurrentFrame();
  const tl = TL["B1-08"];
  const oda = tl.start("oda");
  const infoOut = fadeOut(frame, oda - 10, 12);
  const roomIn = interpolate(frame, [oda - 6, oda + 6], [0, 1], clamp);
  const lights = interpolate(frame, [tl.at("oda", 0.3), tl.at("oda", 2.0)], [0.15, 1], clamp);
  const btn = usePop(tl.start("hadi"), 9);
  const pulse = 1 + 0.04 * Math.sin(frame / 4) * (btn > 0.95 ? 1 : 0);
  const out = fadeOut(frame, tl.duration - 14, 14);
  return (
    <Background>
      {frame < oda + 4 && (
        <AbsoluteFill style={{ opacity: infoOut }}>
          <StageChips />
          <UstaRules />
          <StepMode />
        </AbsoluteFill>
      )}
      {frame >= oda - 8 && (
        <AbsoluteFill style={{ opacity: roomIn * out }}>
          <Pop from={oda} style={{ position: "absolute", left: 0, right: 0, top: 60, display: "flex", justifyContent: "center" }}>
            <div style={{ padding: "16px 50px", backgroundColor: C.navy, color: C.paper, borderRadius: 20, border: `5px solid ${C.ink}`, fontFamily: F.title, fontSize: 64 }}>
              {upper("Kalıp ve Boya Odası")}
            </div>
          </Pop>
          <div style={{ position: "absolute", left: 160, top: 170 }}>
            <Factory lights={lights} />
          </div>
          <DefneBubble from={tl.at("oda", 1.2)} to={tl.duration} text="Hazırsan ilk programı birlikte yazalım!" x={140} y={210} />
          <div style={{ position: "absolute", left: 0, right: 0, top: 780, display: "flex", justifyContent: "center", opacity: Math.min(1, btn * 1.5), transform: `scale(${(0.6 + 0.4 * btn) * pulse})` }}>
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

// "İki aşama ve bir Usta Görevi"
const StageChips: React.FC = () => {
  const frame = useCurrentFrame();
  const tl = TL["B1-08"];
  const glow = interpolate(frame, [tl.start("usta"), tl.start("usta") + 8], [0, 1], clamp);
  const chips = ["Aşama 1", "Aşama 2", "Usta Görevi"];
  return (
    <div style={{ position: "absolute", left: 0, right: 0, top: 80, display: "flex", justifyContent: "center", alignItems: "center", gap: 26 }}>
      {chips.map((c, i) => {
        const usta = i === 2;
        return (
          <React.Fragment key={c}>
            {i > 0 && (
              <Pop from={tl.at("asamalar", 0.5 + i * 0.5)}>
                <div style={{ fontFamily: F.title, fontSize: 50, color: C.brown }}>→</div>
              </Pop>
            )}
            <Pop from={tl.at("asamalar", 0.3 + i * 0.6)}>
              <div
                style={{
                  padding: "18px 40px",
                  borderRadius: 20,
                  backgroundColor: usta ? C.navy : C.paper,
                  color: usta ? C.paper : C.ink,
                  border: `5px solid ${usta && glow > 0.5 ? C.safety : C.ink}`,
                  fontFamily: F.title,
                  fontSize: 52,
                  boxShadow: usta ? `0 0 ${40 * glow}px rgba(255,196,46,${0.9 * glow})` : "none",
                }}
              >
                {upper(c)}
              </div>
            </Pop>
          </React.Fragment>
        );
      })}
    </div>
  );
};

// Usta Görevi kuralları: eklenmez, silinmez; yer ve ayar değişir.
const UstaRules: React.FC = () => {
  const tl = TL["B1-08"];
  const rows: { ok: boolean; text: string; from: number }[] = [
    { ok: false, text: "Yeni blok ekleme", from: tl.at("kural1", 0.3) },
    { ok: false, text: "Blok silme", from: tl.at("kural1", 1.6) },
    { ok: true, text: "Bloğun yerini değiştir", from: tl.at("kural2", 0.5) },
    { ok: true, text: "Bloğun ayarını değiştir", from: tl.at("kural2", 1.6) },
  ];
  return (
    <Pop from={tl.start("kural1")} style={{ position: "absolute", left: 130, top: 300, width: 760 }}>
      <Card style={{ padding: "28px 40px" }}>
        <div style={{ fontFamily: F.title, fontSize: 48, color: C.brown, marginBottom: 10 }}>{upper("Usta Görevinde")}</div>
        {rows.map((r) => (
          <Pop key={r.text} from={r.from} rise={10} style={{ display: "flex", alignItems: "center", gap: 20, margin: "14px 0" }}>
            <svg width={54} height={54} viewBox="0 0 54 54">
              <circle cx={27} cy={27} r={24} fill={r.ok ? C.sage : "#A04A26"} stroke={C.ink} strokeWidth={4} />
              {r.ok ? (
                <path d="M15 28 L23 36 L39 19" fill="none" stroke="#fff" strokeWidth={6} strokeLinecap="round" strokeLinejoin="round" />
              ) : (
                <path d="M18 18 L36 36 M36 18 L18 36" stroke="#fff" strokeWidth={6} strokeLinecap="round" />
              )}
            </svg>
            <div style={{ fontSize: 40, fontWeight: 700 }}>{r.text}</div>
          </Pop>
        ))}
      </Card>
    </Pop>
  );
};

// Adım adım düğmesi ve blok blok çalışan küçük program.
const StepMode: React.FC = () => {
  const frame = useCurrentFrame();
  const tl = TL["B1-08"];
  const press = tl.at("adimadim", 1.0);
  const pressed = frame >= press && frame < press + 6;
  const b0 = tl.start("blokblok");
  const step = Math.floor((frame - b0) / 16); // her blok ~0,5 sn
  const blocks: { cat: BlockCat; label: string }[] = [
    { cat: "start", label: "Başla" },
    { cat: "belt", label: "Sıradaki malzemeyi al" },
    { cat: "mold", label: "Kalıba dök: araba" },
    { cat: "send", label: "Gönder → A" },
  ];
  return (
    <Pop from={tl.start("adimadim")} style={{ position: "absolute", left: 990, top: 300, width: 800 }}>
      <Card style={{ padding: "28px 40px", display: "flex", gap: 34, alignItems: "flex-start" }}>
        <div style={{ display: "flex", flexDirection: "column", alignItems: "center", gap: 12, paddingTop: 20 }}>
          <div
            style={{
              padding: "18px 26px",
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
        </div>
        <div style={{ transform: "scale(0.72)", transformOrigin: "0 0", width: 360, height: 240 }}>
          {blocks.map((b, i) => (
            <div key={i} style={{ marginTop: i ? -2 : 0 }}>
              <GameBlock cat={b.cat} label={b.label} width={480} state={frame >= b0 && step % blocks.length === i ? "running" : "normal"} />
            </div>
          ))}
        </div>
      </Card>
    </Pop>
  );
};

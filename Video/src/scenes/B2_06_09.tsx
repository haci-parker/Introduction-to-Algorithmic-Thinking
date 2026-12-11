import React from "react";
import { AbsoluteFill, interpolate, useCurrentFrame } from "remotion";
import { Background, Card, DefneBubble, Pop, PlaceholderTag, Subtitles, fadeOut, usePop } from "../components/common";
import { CondChip, GameBlock, IfBlock } from "../components/blocks";
import { FlowShape } from "../components/flow";
import { Factory, Item } from "../components/factory";
import { OpPill, YesNo } from "../components/quality";
import { TL } from "../script/bolum2";
import { C, F, upper } from "../theme";

const clamp = { extrapolateLeft: "clamp" as const, extrapolateRight: "clamp" as const };

// ---- B2-06 · Soruların sırası: bozuk kırmızı araba ----
const Q_VE = (
  <>
    <CondChip text="kırmızı mı?" size={26} />
    <CondChip text="VE" kind="op" size={26} />
    <CondChip text="araba mı?" size={26} />
  </>
);
const Q_BOZUK = <CondChip text="bozuk mu?" size={26} />;

export const B2_06_Sira: React.FC = () => {
  const frame = useCurrentFrame();
  const tl = TL["B2-06"];
  const once = tl.start("once");
  const mus = tl.start("musteri");
  const swap0 = tl.at("yukaridan", 1.2);
  const swap = interpolate(frame, [swap0, swap0 + 24], [0, 1], clamp);
  const fixed = frame >= swap0 + 24;
  const bm = tl.start("bozukMu");

  // Blok yükseklikleri: iki "eğer ise" üst üste; yer değiştirirken kayarlar.
  const H = 225;
  const yVe = swap * H;
  const yBozuk = (1 - swap) * H;

  // Oyuncağın yolculuğu: yanlış sırada A'ya, doğru sırada C'ye.
  const toA = interpolate(frame, [mus + 4, mus + 30], [0, 1], clamp);
  const toC = interpolate(frame, [tl.at("bozukMu", 1.6), tl.at("bozukMu", 2.6)], [0, 1], clamp);
  const wrongRun = frame < swap0;
  const boxX = { A: 1180, B: 1450, C: 1720 };
  const startX = 1450;
  const startY = 330;
  const x = wrongRun ? startX + (boxX.A - startX) * toA : startX + (boxX.C - startX) * toC;
  const y = wrongRun ? startY + (640 - startY) * toA : startY + (640 - startY) * toC;

  const veState = !fixed && frame >= once && frame < swap0 - 10 ? "running" : "normal";
  const bozukState = fixed && frame >= bm && frame < bm + 90 ? "running" : "normal";
  const skipped = fixed && frame >= bm + 20 ? 0.35 : 1;

  return (
    <Background>
      <Pop from={tl.start("daha")} style={{ position: "absolute", left: 80, top: 70 }}>
        <div style={{ fontFamily: F.title, fontSize: 60, color: C.brown }}>{upper("Program")}</div>
      </Pop>
      <Pop from={tl.at("daha", 0.6)} style={{ position: "absolute", left: 80, top: 160, width: 720, height: 600 }}>
        <div style={{ position: "absolute", top: yVe, opacity: fixed ? skipped : 1 }}>
          <IfBlock width={640} cond={Q_VE} then={<GameBlock cat="send" label="Gönder → A" width={340} />} state={veState} />
        </div>
        <div style={{ position: "absolute", top: yBozuk }}>
          <IfBlock width={640} cond={Q_BOZUK} then={<GameBlock cat="send" label="Gönder → C" width={340} />} state={bozukState} />
        </div>
        <div style={{ position: "absolute", top: 2 * H + 10 }}>
          <GameBlock cat="send" label="Gönder → B" width={380} />
        </div>
      </Pop>
      {/* Yukarıdan aşağıya oku */}
      <div style={{ position: "absolute", left: 750, top: 170, opacity: interpolate(frame, [tl.start("yukaridan"), tl.start("yukaridan") + 10], [0, 1], clamp) * fadeOut(frame, tl.end("bozukMu"), 10) }}>
        <svg width={60} height={540}>
          <line x1={30} y1={0} x2={30} y2={520} stroke={C.brown} strokeWidth={8} strokeLinecap="round" />
          <path d="M12 500 L30 530 L48 500" fill="none" stroke={C.brown} strokeWidth={8} strokeLinecap="round" strokeLinejoin="round" />
        </svg>
      </div>
      {fixed && frame >= bm + 20 && frame < tl.start("basa") + 20 && (
        <div style={{ position: "absolute", left: 820, top: 160 + H + 30, fontSize: 32, fontWeight: 800, color: C.inkSoft }}>sıra gelmez</div>
      )}

      {/* Bozuk kırmızı araba ve kutular */}
      <Pop from={tl.start("bozuk")} style={{ position: "absolute", left: 0, top: 0, width: 1920, height: 1080 }}>
        <svg width={1920} height={1080} style={{ position: "absolute", inset: 0, overflow: "visible" }}>
          <Item kind="car" color="red" broken x={x} y={y} scale={1.5} />
        </svg>
      </Pop>
      <Pop from={tl.start("bozuk")} style={{ position: "absolute", left: 1080, top: 600, display: "flex", gap: 70 }}>
        {(["A", "B", "C"] as const).map((k) => {
          const bad = k === "A" && frame >= mus + 30 && wrongRun;
          const good = k === "C" && frame >= tl.at("bozukMu", 2.6);
          return (
            <div key={k} style={{ display: "flex", flexDirection: "column", alignItems: "center", gap: 10 }}>
              <div
                style={{
                  width: 200,
                  height: 120,
                  borderRadius: "10px 10px 24px 24px",
                  backgroundColor: C.wood,
                  border: `5px solid ${bad ? "#DC3232" : good ? "#3FA45B" : C.ink}`,
                  display: "flex",
                  alignItems: "flex-end",
                  justifyContent: "center",
                  fontFamily: F.title,
                  fontSize: 60,
                  color: C.woodDark,
                  boxShadow: bad ? "0 0 30px rgba(220,50,50,0.7)" : good ? "0 0 30px rgba(63,164,91,0.7)" : "none",
                }}
              >
                {k}
              </div>
              <div style={{ fontSize: 28, fontWeight: 800, color: C.inkSoft }}>{k === "A" ? "müşteriye" : k === "C" ? "bozuklar" : "diğerleri"}</div>
            </div>
          );
        })}
      </Pop>
      {/* Tarayıcı cevabı */}
      {frame >= tl.at("once", 2.2) && frame < swap0 - 10 && (
        <div style={{ position: "absolute", left: 1530, top: 170 }}>
          <YesNo yes size={70} />
        </div>
      )}
      {fixed && frame >= tl.at("bozukMu", 0.8) && frame < tl.at("bozukMu", 3) && (
        <div style={{ position: "absolute", left: 1530, top: 170 }}>
          <YesNo yes size={70} />
        </div>
      )}
      <DefneBubble from={mus + 30} to={swap0 - 4} text="Eyvah, bozuk araba müşteriye gitti!" x={1060} y={110} />
      <Pop from={tl.start("basa")} style={{ position: "absolute", left: 80, top: 760 }}>
        <Card style={{ padding: "14px 30px", border: `5px solid ${C.ink}`, fontFamily: F.title, fontSize: 46, color: C.brown }}>
          {upper("En önemli soru en başa!")}
        </Card>
      </Pop>
      <Subtitles tl={tl} />
    </Background>
  );
};

// ---- B2-07 · Akış şemasında karar ----
const RightArrow: React.FC<{ len: number; p: number; label: string }> = ({ len, p, label }) => (
  <div style={{ position: "relative", width: len, height: 60, opacity: p > 0.02 ? 1 : 0 }}>
    <svg width={len} height={60} style={{ position: "absolute", inset: 0 }}>
      <line x1={0} y1={30} x2={Math.max(0, len * p - 6)} y2={30} stroke={C.brown} strokeWidth={7} strokeLinecap="round" />
      {p > 0.6 && <path d={`M${len * p - 18} 16 L${len * p} 30 L${len * p - 18} 44`} fill="none" stroke={C.brown} strokeWidth={7} strokeLinecap="round" strokeLinejoin="round" />}
    </svg>
    <div style={{ position: "absolute", top: -40, left: 0, right: 0, textAlign: "center", fontSize: 34, fontWeight: 800, opacity: p }}>{label}</div>
  </div>
);
const DownArrowL: React.FC<{ len: number; p: number; label: string }> = ({ len, p, label }) => (
  <div style={{ position: "relative", width: 60, height: len, opacity: p > 0.02 ? 1 : 0 }}>
    <svg width={60} height={len} style={{ position: "absolute", inset: 0 }}>
      <line x1={30} y1={0} x2={30} y2={Math.max(0, len * p - 6)} stroke={C.brown} strokeWidth={7} strokeLinecap="round" />
      {p > 0.6 && <path d={`M16 ${len * p - 18} L30 ${len * p} L44 ${len * p - 18}`} fill="none" stroke={C.brown} strokeWidth={7} strokeLinecap="round" strokeLinejoin="round" />}
    </svg>
    <div style={{ position: "absolute", left: 50, top: len / 2 - 22, fontSize: 34, fontWeight: 800, opacity: p }}>{label}</div>
  </div>
);

export const B2_07_Karar: React.FC = () => {
  const frame = useCurrentFrame();
  const tl = TL["B2-07"];
  const pYes = interpolate(frame, [tl.at("ok", 1.0), tl.at("ok", 1.6)], [0, 1], clamp);
  const pNo = interpolate(frame, [tl.at("ok", 1.9), tl.at("ok", 2.5)], [0, 1], clamp);
  const label = frame >= tl.start("icine");
  // "Hangi oku izleyeceğini cevap belirler": önce evet, sonra hayır yolu parlar.
  const b = tl.start("belirler");
  const gYes = interpolate(frame, [b, b + 8, b + 40, b + 48], [0, 1, 1, 0], clamp);
  const gNo = interpolate(frame, [b + 48, b + 56], [0, 1], clamp);
  return (
    <Background>
      <Pop from={tl.start("hatirla")} style={{ position: "absolute", left: 0, right: 0, top: 60, textAlign: "center" }}>
        <div style={{ fontFamily: F.title, fontSize: 76, color: C.brown }}>{upper("Akış şemasında karar")}</div>
      </Pop>
      <Pop from={tl.at("hatirla", 1.0)} style={{ position: "absolute", left: 360, top: 220 }}>
        <FlowShape kind="diamond" w={420} h={250} label={label ? "Bozuk mu?" : ""} fontSize={46} glow={Math.max(gYes, gNo) * 0.6} />
      </Pop>
      <Pop from={tl.start("eskenar")} style={{ position: "absolute", left: 90, top: 300 }}>
        <div style={{ padding: "10px 20px", borderRadius: 14, backgroundColor: C.paper, border: `4px solid ${C.paperEdge}`, fontSize: 32, fontWeight: 800, lineHeight: 1.2 }}>
          Eşkenar dörtgen
          <br />= karar
        </div>
      </Pop>
      <div style={{ position: "absolute", left: 780, top: 315 }}>
        <RightArrow len={300} p={pYes} label="evet" />
      </div>
      <div style={{ position: "absolute", left: 1090, top: 290, opacity: pYes }}>
        <FlowShape kind="rect" w={380} h={110} label="C'ye gönder" fontSize={40} glow={gYes} />
      </div>
      <div style={{ position: "absolute", left: 540, top: 470 }}>
        <DownArrowL len={150} p={pNo} label="hayır" />
      </div>
      <div style={{ position: "absolute", left: 380, top: 630, opacity: pNo }}>
        <FlowShape kind="rect" w={380} h={110} label="Diğer sorular" fontSize={40} glow={gNo} />
      </div>
      <Subtitles tl={tl} />
    </Background>
  );
};

// ---- B2-08 · Özet ----
export const B2_08_Ozet: React.FC = () => {
  const tl = TL["B2-08"];
  const cards: { id: string; title: string; text: string; icon: React.ReactNode }[] = [
    {
      id: "kosul",
      title: "Koşul",
      text: "Cevabı evet ya da hayır",
      icon: (
        <div style={{ display: "flex", gap: 14 }}>
          <YesNo yes size={70} />
          <YesNo yes={false} size={70} />
        </div>
      ),
    },
    {
      id: "eger",
      title: "Eğer / değilse",
      text: "Cevaba göre farklı bloklar",
      icon: (
        <div style={{ position: "relative", width: 200, height: 150 }}>
          <div style={{ position: "absolute", left: 0, top: 0, transform: "scale(0.5)", transformOrigin: "0 0" }}>
            <IfBlock width={400} cond={<CondChip text="soru?" />} then={<div style={{ height: 40 }} />} otherwise={<div style={{ height: 40 }} />} />
          </div>
        </div>
      ),
    },
    {
      id: "veVeya",
      title: "Ve / veya",
      text: "Ve: ikisi de · Veya: biri yeter",
      icon: (
        <div style={{ display: "flex", flexDirection: "column", gap: 12, alignItems: "center" }}>
          <OpPill text="VE" size={44} />
          <OpPill text="VEYA" size={44} />
        </div>
      ),
    },
    {
      id: "sira",
      title: "Soruların sırası",
      text: "Önemli soru en başta",
      icon: (
        <div style={{ display: "flex", flexDirection: "column", gap: 10 }}>
          {["1. bozuk mu?", "2. kırmızı mı?"].map((t) => (
            <div key={t} style={{ padding: "8px 18px", borderRadius: 14, backgroundColor: "#4EA05C", color: "#fff", fontSize: 30, fontWeight: 800 }}>
              {t}
            </div>
          ))}
        </div>
      ),
    },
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
              <div style={{ fontFamily: F.title, fontSize: 48, color: C.brown, lineHeight: 1.05 }}>{upper(c.title)}</div>
              <div style={{ fontSize: 34, fontWeight: 700, lineHeight: 1.2 }}>{c.text}</div>
            </Card>
          </Pop>
        ))}
      </div>
      <Subtitles tl={tl} />
    </Background>
  );
};

// ---- B2-09 · Göreve geçiş ----
export const B2_09_Gecis: React.FC = () => {
  const frame = useCurrentFrame();
  const tl = TL["B2-09"];
  const oda = tl.start("oda");
  const usta = tl.start("usta");
  const infoOut = fadeOut(frame, oda - 10, 12);
  const demoOut = fadeOut(frame, usta - 10, 12);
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
          {frame < usta + 4 && (
            <AbsoluteFill style={{ opacity: demoOut }}>
              <IfDemo />
            </AbsoluteFill>
          )}
          {frame >= usta - 4 && <UstaPart />}
        </AbsoluteFill>
      )}
      {frame >= oda - 8 && (
        <AbsoluteFill style={{ opacity: roomIn * out }}>
          <Pop from={oda} style={{ position: "absolute", left: 0, right: 0, top: 60, display: "flex", justifyContent: "center" }}>
            <div style={{ padding: "16px 50px", backgroundColor: C.navy, color: C.paper, borderRadius: 20, border: `5px solid ${C.ink}`, fontFamily: F.title, fontSize: 64 }}>
              {upper("Kalite Odası")}
            </div>
          </Pop>
          <div style={{ position: "absolute", left: 160, top: 170 }}>
            <Factory room="quality" lights={lights} />
          </div>
          <DefneBubble from={tl.at("oda", 1.2)} to={tl.duration} text="Hazırsan tarayıcıya karar vermeyi öğretelim!" x={140} y={210} />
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

const StageChips: React.FC = () => {
  const frame = useCurrentFrame();
  const tl = TL["B2-09"];
  const chips: { name: string; note: string; noteAt: number }[] = [
    { name: "Aşama 1", note: "kırmızı → A · yeşil → B", noteAt: tl.at("birinci", 0.5) },
    { name: "Aşama 2", note: "VE", noteAt: tl.at("ikinci", 0.4) },
    { name: "Aşama 3", note: "VEYA", noteAt: tl.at("ikinci", 2.2) },
    { name: "Usta Görevi", note: "", noteAt: 0 },
  ];
  const ustaGlow = interpolate(frame, [tl.start("usta"), tl.start("usta") + 8], [0, 1], clamp);
  return (
    <div style={{ position: "absolute", left: 0, right: 0, top: 60, display: "flex", justifyContent: "center", alignItems: "flex-start", gap: 22 }}>
      {chips.map((c, i) => {
        const usta = i === 3;
        return (
          <React.Fragment key={c.name}>
            {i > 0 && (
              <Pop from={tl.at("asamalar", 0.4 + i * 0.4)}>
                <div style={{ fontFamily: F.title, fontSize: 46, color: C.brown, marginTop: 12 }}>→</div>
              </Pop>
            )}
            <Pop from={tl.at("asamalar", 0.3 + i * 0.5)} style={{ display: "flex", flexDirection: "column", alignItems: "center", gap: 12 }}>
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
                <Pop from={c.noteAt}>
                  {c.note === "VE" || c.note === "VEYA" ? <OpPill text={c.note} size={34} /> : <div style={{ fontSize: 28, fontWeight: 800 }}>{c.note}</div>}
                </Pop>
              )}
            </Pop>
          </React.Fragment>
        );
      })}
    </div>
  );
};

// Eğer bloğu: soru boş gelir → soru seç → ve / veya → ikinci soru.
const Menu: React.FC<{ items: string[]; pick: number; from: number; to: number }> = ({ items, pick, from, to }) => {
  const frame = useCurrentFrame();
  const p = usePop(from, 12);
  if (frame < from || frame > to) return null;
  const chosen = frame >= from + 30;
  return (
    <div style={{ position: "absolute", top: "100%", left: 0, marginTop: 8, zIndex: 5, opacity: Math.min(1, p * 1.4), transform: `scale(${0.85 + 0.15 * p})`, transformOrigin: "0 0" }}>
      <div style={{ backgroundColor: C.paper, border: `4px solid ${C.ink}`, borderRadius: 16, padding: 8, boxShadow: "0 10px 20px rgba(0,0,0,0.25)" }}>
        {items.map((t, i) => (
          <div key={t} style={{ padding: "8px 22px", borderRadius: 10, fontSize: 30, fontWeight: 800, color: C.ink, backgroundColor: chosen && i === pick ? C.safety : "transparent", whiteSpace: "nowrap" }}>
            {t}
          </div>
        ))}
      </div>
    </div>
  );
};

const IfDemo: React.FC = () => {
  const frame = useCurrentFrame();
  const tl = TL["B2-09"];
  const bos = tl.start("bos");
  const sec = tl.start("sec");
  const bir = tl.start("birlestir");
  const iki = tl.start("ikinciSoru");
  const q1Done = frame >= sec + 32;
  const opDone = frame >= bir + 50;
  const g = (a: number, b: number) => interpolate(frame, [a, a + 8, b, b + 8], [0, 1, 1, 0], clamp);
  return (
    <Pop from={bos} style={{ position: "absolute", left: 330, top: 330 }}>
      <div style={{ transform: "scale(1.35)", transformOrigin: "0 0" }}>
        <IfBlock
          width={860}
          cond={
            <>
              <div style={{ position: "relative" }}>
                <CondChip text={q1Done ? "kırmızı mı? ▼" : "soru seç ▼"} kind={q1Done ? "q" : "empty"} glow={g(bos + 10, sec + 30)} />
                <Menu items={["kırmızı mı?", "yeşil mi?", "araba mı?"]} pick={0} from={sec + 6} to={sec + 34} />
              </div>
              {frame >= bir - 10 && (
                <div style={{ position: "relative" }}>
                  <CondChip text={opDone ? "VE ▼" : "ve / veya ▼"} kind={opDone ? "op" : "opEmpty"} glow={g(bir + 10, bir + 48)} />
                  <Menu items={["tek soru", "VE", "VEYA"]} pick={1} from={bir + 24} to={bir + 52} />
                </div>
              )}
              {frame >= iki && <CondChip text="soru seç ▼" kind="empty" glow={g(iki, iki + 40)} />}
            </>
          }
          then={<div style={{ height: 50 }} />}
          otherwise={<div style={{ height: 50 }} />}
        />
      </div>
    </Pop>
  );
};

const UstaPart: React.FC = () => {
  const frame = useCurrentFrame();
  const tl = TL["B2-09"];
  const hata = usePop(tl.start("hata"), 10);
  const rules: { toy: React.ReactNode; text: string; at: number }[] = [
    {
      toy: <Item kind="ball" color="blue" broken x={0} y={0} />,
      text: "Bozuk → C",
      at: tl.at("kural", 0.6),
    },
    {
      toy: <Item kind="duck" color="white" x={0} y={0} />,
      text: "Boyasız → boya, damga → A",
      at: tl.at("boyasiz", 0.2),
    },
    {
      toy: <Item kind="ball" color="green" stamped x={0} y={0} />,
      text: "Kalanlar → damga → B",
      at: tl.at("kalan", 0.2),
    },
  ];
  const can: { ok: boolean; text: string; at: number }[] = [
    { ok: false, text: "Yeni blok ekleme", at: tl.at("ekleme", 0.3) },
    { ok: false, text: "Blok silme", at: tl.at("ekleme", 1.5) },
    { ok: true, text: "Yerini değiştir", at: tl.at("degistir", 0.5) },
    { ok: true, text: "Ayarını değiştir", at: tl.at("degistir", 1.4) },
  ];
  const step = tl.start("adim");
  const pressed = frame >= step + 20 && frame < step + 26;
  const ans = Math.floor((frame - step - 30) / 24);
  return (
    <AbsoluteFill>
      <Pop from={tl.start("usta")} style={{ position: "absolute", left: 90, top: 290, width: 820 }}>
        <Card style={{ padding: "24px 34px" }}>
          <div style={{ display: "flex", alignItems: "center", justifyContent: "space-between" }}>
            <div style={{ fontFamily: F.title, fontSize: 44, color: C.brown }}>{upper("Dedenin kuralı")}</div>
            {frame >= tl.start("hata") && (
              <div style={{ padding: "6px 18px", borderRadius: 14, backgroundColor: "#C2452D", color: "#fff", fontFamily: F.title, fontSize: 36, transform: `scale(${0.6 + 0.4 * hata})` }}>
                {upper("2 hata!")}
              </div>
            )}
          </div>
          {rules.map((r) => (
            <Pop key={r.text} from={r.at} rise={10} style={{ display: "flex", alignItems: "center", gap: 18, marginTop: 14 }}>
              <svg width={96} height={66} viewBox="-75 -90 150 100" style={{ overflow: "visible" }}>
                {r.toy}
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
          <div style={{ display: "flex", alignItems: "center", gap: 12, fontSize: 32, fontWeight: 800 }}>
            {ans % 2 === 0 ? "bozuk mu?" : "boyasız mı?"}
            <YesNo yes={ans % 3 === 1} size={50} />
          </div>
        )}
      </Pop>
    </AbsoluteFill>
  );
};

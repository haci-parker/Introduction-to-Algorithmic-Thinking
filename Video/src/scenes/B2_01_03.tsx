import React from "react";
import { AbsoluteFill, interpolate, useCurrentFrame } from "remotion";
import { Background, Card, DefneBubble, Pop, PlaceholderTag, Subtitles, fadeOut, usePop } from "../components/common";
import { CondChip, GameBlock, IfBlock } from "../components/blocks";
import { Factory, FX, Item, ItemKind, ToyColor } from "../components/factory";
import { toyRun, YesNo } from "../components/quality";
import { TL } from "../script/bolum2";
import { C, F, upper } from "../theme";

const clamp = { extrapolateLeft: "clamp" as const, extrapolateRight: "clamp" as const };

type Toy = { kind: ItemKind; color: ToyColor; broken?: boolean };
const BELT_SLOTS = [140, 320, 500];

// Bantta bekleyen oyuncaklar; order değişince yerleri yumuşakça kayar (karışık sıra).
const BeltToys: React.FC<{ toys: Toy[]; orders: { at: number; order: number[] }[] }> = ({ toys, orders }) => {
  const frame = useCurrentFrame();
  return (
    <>
      {toys.map((t, i) => {
        let x = BELT_SLOTS[orders[0].order.indexOf(i)];
        let lift = 0;
        for (let k = 1; k < orders.length; k++) {
          const a = orders[k].at;
          const from = BELT_SLOTS[orders[k - 1].order.indexOf(i)];
          const to = BELT_SLOTS[orders[k].order.indexOf(i)];
          if (frame >= a) {
            const p = interpolate(frame, [a, a + 14], [0, 1], clamp);
            x = from + (to - from) * p;
            lift = from !== to ? Math.sin(p * Math.PI) * 70 : 0;
          }
        }
        return <Item key={i} kind={t.kind} color={t.color} broken={t.broken} x={x} y={FX.beltY - lift} />;
      })}
    </>
  );
};

// ---- B2-01 · Kanca: Kalite Odası, her şeyi gören ama karar veremeyen tarayıcı ----
export const B2_01_Kanca: React.FC = () => {
  const frame = useCurrentFrame();
  const tl = TL["B2-01"];
  const lights = interpolate(frame, [tl.start("yeniOda"), tl.start("yeniOda") + 30], [0.2, 1], clamp);
  const scanOn = interpolate(frame, [tl.at("tarayici", 0.3), tl.at("tarayici", 0.6)], [0, 1], clamp);
  const k0 = tl.start("karisik");
  const titleOut = fadeOut(frame, tl.start("karar") - 8, 10);
  const karar = usePop(tl.start("karar"));
  const out = fadeOut(frame, tl.duration - 10, 10);
  const sees = ["Rengi", "Türü", "Bozuk mu?"];

  return (
    <Background>
      <AbsoluteFill style={{ opacity: out }}>
        <Pop from={tl.at("calisiyor", 0.2)} style={{ position: "absolute", left: 0, right: 0, top: 60, display: "flex", justifyContent: "center", opacity: fadeOut(frame, tl.start("yeniOda") - 6, 8) }}>
          <div style={{ display: "flex", alignItems: "center", gap: 18, padding: "14px 36px", borderRadius: 20, backgroundColor: C.paper, border: `5px solid ${C.ink}`, fontFamily: F.title, fontSize: 52, color: C.brown }}>
            {upper("Kalıp ve Boya Odası")}
            <YesNo yes size={56} />
          </div>
        </Pop>
        <Pop from={tl.start("yeniOda")} style={{ position: "absolute", left: 0, right: 0, top: 60, display: "flex", justifyContent: "center", opacity: titleOut }}>
          <div style={{ padding: "16px 50px", backgroundColor: C.navy, color: C.paper, borderRadius: 20, border: `5px solid ${C.ink}`, fontFamily: F.title, fontSize: 64 }}>
            {upper("Kalite Odası")}
          </div>
        </Pop>

        <div style={{ position: "absolute", left: (1920 - FX.w) / 2, top: 220 }}>
          <Factory
            room="quality"
            lights={lights}
            beltRunning={frame >= tl.start("yeniOda") && frame < tl.start("tarayici")}
            highlight={frame >= tl.start("tarayici") && frame < tl.end("goruyor") ? "scanner" : null}
            scan={scanOn}
            scanResult={frame >= tl.start("bilmiyor") ? "?" : null}
          >
            <BeltToys
              toys={[
                { kind: "duck", color: "green" },
                { kind: "ball", color: "blue", broken: true },
                { kind: "car", color: "blue" },
              ]}
              orders={[
                { at: 0, order: [0, 1, 2] },
                { at: k0 + 10, order: [2, 0, 1] },
                { at: k0 + 40, order: [1, 2, 0] },
                { at: k0 + 70, order: [0, 2, 1] },
              ]}
            />
            <Item kind="car" color="red" x={(FX.pressX + FX.paintX) / 2} y={FX.tableY} />
          </Factory>
        </div>

        {/* Tarayıcının gördükleri */}
        <div style={{ position: "absolute", left: 1290, top: 250, display: "flex", flexDirection: "column", gap: 14, opacity: fadeOut(frame, tl.start("karisik"), 10) }}>
          {sees.map((t, i) => (
            <Pop key={t} from={tl.at("goruyor", i * 0.75)}>
              <div style={{ padding: "10px 24px", borderRadius: 16, backgroundColor: C.paper, border: `4px solid ${C.navy}`, fontSize: 36, fontWeight: 800 }}>{t}</div>
            </Pop>
          ))}
        </div>

        <DefneBubble from={tl.at("bilmiyor", 0.4)} to={tl.end("karisik")} text="Dedemin tarayıcısı her şeyi görüyor ama ne yapacağını bilmiyor!" x={120} y={190} />

        {/* Sıra değil, karar */}
        <div style={{ position: "absolute", left: 0, right: 0, top: 60, display: "flex", justifyContent: "center", opacity: Math.min(1, karar * 1.5), transform: `scale(${0.7 + 0.3 * karar})` }}>
          <Card style={{ padding: "18px 44px", display: "flex", alignItems: "center", gap: 30, border: `5px solid ${C.ink}` }}>
            <div style={{ fontFamily: F.title, fontSize: 60, color: C.inkSoft, textDecoration: "line-through", textDecorationThickness: 6 }}>{upper("Sıra")}</div>
            <div style={{ fontFamily: F.title, fontSize: 60, color: C.brown }}>→</div>
            <div style={{ fontFamily: F.title, fontSize: 72, color: C.brown }}>{upper("Karar")}</div>
          </Card>
        </div>
        <PlaceholderTag />
      </AbsoluteFill>
      <Subtitles tl={tl} />
    </Background>
  );
};

// ---- B2-02 · Koşul: yağmur yağıyor mu? ----
const Window: React.FC<{ rain: number }> = ({ rain }) => {
  const frame = useCurrentFrame();
  return (
    <svg width={460} height={420} viewBox="0 0 460 420">
      <rect x={10} y={10} width={440} height={400} rx={24} fill={C.wood} stroke={C.ink} strokeWidth={6} />
      <clipPath id="glass">
        <rect x={40} y={40} width={380} height={340} rx={12} />
      </clipPath>
      <g clipPath="url(#glass)">
        <rect x={40} y={40} width={380} height={340} fill={interpolateColor(rain)} />
        {/* güneş */}
        <circle cx={330} cy={120} r={50} fill="#F6CF57" opacity={1 - rain} />
        {/* bulut */}
        <g opacity={0.4 + 0.6 * rain}>
          <ellipse cx={180} cy={110} rx={90} ry={44} fill="#EDEDED" />
          <ellipse cx={240} cy={90} rx={70} ry={50} fill="#F4F4F4" />
        </g>
        {/* yağmur */}
        {Array.from({ length: 22 }).map((_, i) => {
          const x = 60 + ((i * 53) % 360);
          const y = 140 + ((frame * 14 + i * 47) % 260);
          return <line key={i} x1={x} y1={y} x2={x - 8} y2={y + 26} stroke="#7FB4D8" strokeWidth={5} strokeLinecap="round" opacity={rain} />;
        })}
      </g>
      <line x1={230} y1={40} x2={230} y2={380} stroke={C.ink} strokeWidth={8} />
      <line x1={40} y1={210} x2={420} y2={210} stroke={C.ink} strokeWidth={8} />
    </svg>
  );
};
const interpolateColor = (rain: number) => (rain > 0.5 ? "#9DB3C4" : "#BFE3F5");

const Branch: React.FC<{ yes: boolean; text: string; glow: number; from: number }> = ({ yes, text, glow, from }) => (
  <Pop from={from}>
    <div
      style={{
        display: "flex",
        alignItems: "center",
        gap: 20,
        padding: "16px 26px",
        borderRadius: 20,
        backgroundColor: C.paper,
        border: `4px solid ${glow > 0.5 ? C.safety : C.paperEdge}`,
        boxShadow: glow > 0 ? `0 0 ${36 * glow}px rgba(255,196,46,${0.9 * glow})` : "none",
        width: 520,
      }}
    >
      <YesNo yes={yes} size={58} />
      <div style={{ fontSize: 40, fontWeight: 800 }}>
        {yes ? "Evet" : "Hayır"} → {text}
      </div>
    </div>
  </Pop>
);

export const B2_02_Kosul: React.FC = () => {
  const frame = useCurrentFrame();
  const tl = TL["B2-02"];
  const rain = interpolate(frame, [tl.start("yagmiyorsa") - 4, tl.start("yagmiyorsa") + 14], [1, 0], clamp);
  const g1 = interpolate(frame, [tl.start("yagiyorsa"), tl.start("yagiyorsa") + 8, tl.start("yagmiyorsa") - 4, tl.start("yagmiyorsa")], [0, 1, 1, 0], clamp);
  const g2 = interpolate(frame, [tl.start("yagmiyorsa"), tl.start("yagmiyorsa") + 8, tl.start("tanim") - 10, tl.start("tanim")], [0, 1, 1, 0], clamp);
  const p1 = fadeOut(frame, tl.start("tanim") - 10, 12);
  const def = usePop(tl.start("tanim"));
  const gy = interpolate(frame, [tl.start("farkli"), tl.start("farkli") + 8], [0, 1], clamp);

  return (
    <Background>
      {frame < tl.start("tanim") + 4 && (
        <AbsoluteFill style={{ opacity: p1 }}>
          <Pop from={tl.start("sabah")} style={{ position: "absolute", left: 170, top: 170 }}>
            <Window rain={rain} />
          </Pop>
          <div style={{ position: "absolute", left: 790, top: 190, display: "flex", flexDirection: "column", gap: 34 }}>
            <Pop from={tl.at("sabah", 1.2)}>
              <div style={{ alignSelf: "flex-start", display: "inline-block", padding: "16px 34px", borderRadius: 40, backgroundColor: C.lilac, border: `5px solid ${C.brown}`, fontSize: 50, fontWeight: 800 }}>
                Yağmur yağıyor mu?
              </div>
            </Pop>
            <Branch yes text="Şemsiyeni al" glow={g1} from={tl.start("yagiyorsa")} />
            <Branch yes={false} text="Alma" glow={g2} from={tl.start("yagmiyorsa")} />
          </div>
          <Pop from={tl.start("verdin")} style={{ position: "absolute", left: 790, top: 640 }}>
            <div style={{ fontFamily: F.title, fontSize: 56, color: C.brown }}>{upper("Koşula göre karar verdin!")}</div>
          </Pop>
        </AbsoluteFill>
      )}

      {frame >= tl.start("tanim") - 2 && (
        <AbsoluteFill>
          <div style={{ position: "absolute", left: 0, right: 0, top: 90, display: "flex", justifyContent: "center", opacity: Math.min(1, def * 1.4), transform: `scale(${0.85 + 0.15 * def})` }}>
            <Card style={{ padding: "30px 60px", textAlign: "center" }}>
              <div style={{ fontFamily: F.title, fontSize: 110, color: C.brown, lineHeight: 1 }}>{upper("Koşul")}</div>
              <div style={{ fontSize: 50, fontWeight: 700, marginTop: 16 }}>Cevabı evet ya da hayır olan soru.</div>
            </Card>
          </div>
          <Pop from={tl.start("soru")} style={{ position: "absolute", left: 0, right: 0, top: 470, display: "flex", justifyContent: "center" }}>
            <div style={{ padding: "16px 40px", borderRadius: 40, backgroundColor: C.lilac, border: `5px solid ${C.brown}`, fontSize: 52, fontWeight: 800 }}>Yağmur yağıyor mu?</div>
          </Pop>
          <div style={{ position: "absolute", left: 0, right: 0, top: 610, display: "flex", justifyContent: "center", gap: 60 }}>
            {[true, false].map((y, i) => (
              <Pop key={i} from={tl.at("evetHayir", i * 0.6)}>
                <div style={{ display: "flex", alignItems: "center", gap: 16, padding: "12px 28px", borderRadius: 20, backgroundColor: C.paper, border: `4px solid ${C.paperEdge}` }}>
                  <YesNo yes={y} size={58} />
                  <div style={{ fontSize: 42, fontWeight: 800 }}>
                    {y ? "Evet" : "Hayır"}
                    <span style={{ opacity: gy, color: C.brown }}>{y ? " → şemsiye al" : " → alma"}</span>
                  </div>
                </div>
              </Pop>
            ))}
          </div>
        </AbsoluteFill>
      )}
      <Subtitles tl={tl} />
    </Background>
  );
};

// ---- B2-03 · Eğer / değilse ----
const SendBlock: React.FC<{ box: string; state?: "normal" | "running" }> = ({ box, state = "normal" }) => (
  <GameBlock cat="send" label={`Gönder → ${box}`} width={380} state={state} />
);

export const B2_03_Eger: React.FC = () => {
  const frame = useCurrentFrame();
  const tl = TL["B2-03"];
  const f0 = tl.start("fabrika");
  const phase1 = frame < f0;
  const big = interpolate(frame, [f0 - 10, f0 + 6], [1, 0], clamp); // 1: büyük ortada, 0: solda küçük

  // Fabrika gösterimi: kırmızı araba (evet → A), yeşil ördek (hayır → B), kırmızı top (evet → A).
  const runs: { t: Toy; start: number; box: "A" | "B"; yes: boolean }[] = [
    { t: { kind: "car", color: "red" }, start: tl.at("fabrika", 0.4), box: "A", yes: true },
    { t: { kind: "duck", color: "green" }, start: tl.at("degilse", 0.0) - 10, box: "B", yes: false },
    { t: { kind: "ball", color: "red" }, start: tl.at("tik", 0.2), box: "A", yes: true },
  ];
  const states = runs.map((r) => toyRun(frame, r.start, r.box));
  const active = states.findIndex((s, i) => s.showResult && frame < runs[i].start + 70);
  const scan = Math.max(...states.map((s) => s.scan));
  const result = active >= 0 ? (runs[active].yes ? "yes" : "no") : null;

  const gThen1 = interpolate(frame, [tl.start("evet"), tl.start("evet") + 8, tl.end("evet"), tl.end("evet") + 8], [0, 1, 1, 0], clamp);
  const gElse1 = interpolate(frame, [tl.start("hayir"), tl.start("hayir") + 8, tl.end("hayir"), tl.end("hayir") + 8], [0, 1, 1, 0], clamp);
  const gThen = phase1 ? gThen1 : active >= 0 && runs[active].yes ? 1 : 0;
  const gElse = phase1 ? gElse1 : active >= 0 && !runs[active].yes ? 1 : 0;
  const s0 = tl.start("sira");
  const factoryOut = fadeOut(frame, s0 - 8, 10);

  const ifX = interpolate(big, [0, 1], [70, 560]);
  const ifY = interpolate(big, [0, 1], [150, 180]);
  const ifScale = interpolate(big, [0, 1], [0.95, 1.3]);

  return (
    <Background>
      {frame < s0 + 4 && (
        <AbsoluteFill style={{ opacity: factoryOut }}>
          <Pop from={tl.start("eger")} style={{ position: "absolute", left: ifX, top: ifY }}>
            <div style={{ transform: `scale(${ifScale})`, transformOrigin: "0 0" }}>
              <IfBlock
                width={560}
                cond={<CondChip text="kırmızı mı? ▼" />}
                then={<SendBlock box="A" state={!phase1 && gThen > 0 ? "running" : "normal"} />}
                otherwise={<SendBlock box="B" state={!phase1 && gElse > 0 ? "running" : "normal"} />}
                glowThen={gThen}
                glowElse={gElse}
                glowHead={interpolate(frame, [tl.start("agiz"), tl.start("agiz") + 8, tl.end("agiz"), tl.end("agiz") + 8], [0, 1, 1, 0], clamp)}
              />
            </div>
          </Pop>
          {/* Ağızların etiketleri */}
          <div style={{ position: "absolute", left: 1330, top: 290, opacity: big }}>
            <Pop from={tl.start("evet")}>
              <div style={{ display: "flex", alignItems: "center", gap: 14, fontSize: 44, fontWeight: 800 }}>
                <YesNo yes size={56} /> evet ise
              </div>
            </Pop>
          </div>
          <div style={{ position: "absolute", left: 1330, top: 510, opacity: big }}>
            <Pop from={tl.start("hayir")}>
              <div style={{ display: "flex", alignItems: "center", gap: 14, fontSize: 44, fontWeight: 800 }}>
                <YesNo yes={false} size={56} /> hayır ise
              </div>
            </Pop>
          </div>

          {!phase1 && (
            <Pop from={f0} style={{ position: "absolute", left: 640, top: 300 }}>
              <div style={{ transform: "scale(0.78)", transformOrigin: "0 0" }}>
                <Factory room="quality" scan={scan} scanResult={result}>
                  {runs.map((r, i) =>
                    states[i].visible ? <Item key={i} kind={r.t.kind} color={r.t.color} x={states[i].x} y={states[i].y} /> : null,
                  )}
                </Factory>
              </div>
            </Pop>
          )}
        </AbsoluteFill>
      )}

      {/* Sıra her seferinde değişir: her oyuncak için ayrı soru */}
      {frame >= s0 - 4 && <ShuffleProof />}
      {!phase1 && frame < s0 && <PlaceholderTag />}
      <Subtitles tl={tl} />
    </Background>
  );
};

const ShuffleProof: React.FC = () => {
  const frame = useCurrentFrame();
  const tl = TL["B2-03"];
  const s0 = tl.start("sira");
  const ok = usePop(tl.at("dogru", 0.4), 10);
  const toys: Toy[] = [
    { kind: "car", color: "red" },
    { kind: "duck", color: "green" },
    { kind: "ball", color: "red" },
  ];
  // Üç farklı geliş sırası, her birinde sonuç aynı: kırmızılar A, yeşil B.
  const orders = [
    [0, 1, 2],
    [1, 2, 0],
    [2, 0, 1],
  ];
  const which = Math.min(2, Math.max(0, Math.floor((frame - s0) / 50)));
  const order = orders[which];
  return (
    <AbsoluteFill>
      <Pop from={s0} style={{ position: "absolute", left: 0, right: 0, top: 70, display: "flex", justifyContent: "center" }}>
        <Card style={{ padding: "20px 40px", display: "flex", alignItems: "center", gap: 18, fontSize: 40, fontWeight: 800 }}>
          Her oyuncak için:
          <span style={{ padding: "6px 18px", borderRadius: 12, backgroundColor: "#B07848", color: "#fff" }}>Al</span>→
          <span style={{ padding: "6px 18px", borderRadius: 12, backgroundColor: "#CE803C", color: "#fff" }}>eğer … ise</span>→
          <span style={{ padding: "6px 18px", borderRadius: 12, backgroundColor: "#34466E", color: "#fff" }}>Gönder</span>
        </Card>
      </Pop>
      <div style={{ position: "absolute", left: 0, right: 0, top: 300, display: "flex", justifyContent: "center", gap: 50 }}>
        {order.map((ti, slot) => {
          const t = toys[ti];
          const yes = t.color === "red";
          return (
            <Pop key={`${which}-${slot}`} from={s0 + which * 50 + slot * 6}>
              <Card style={{ width: 300, padding: "20px 0 24px", display: "flex", flexDirection: "column", alignItems: "center", gap: 14 }}>
                <div style={{ fontSize: 30, fontWeight: 800, color: C.inkSoft }}>{slot + 1}. oyuncak</div>
                <svg width={150} height={100} viewBox="-75 -90 150 100" style={{ overflow: "visible" }}>
                  <Item kind={t.kind} color={t.color} x={0} y={0} />
                </svg>
                <div style={{ display: "flex", alignItems: "center", gap: 14, fontSize: 40, fontWeight: 800 }}>
                  <YesNo yes={yes} size={50} /> → {yes ? "A" : "B"}
                </div>
              </Card>
            </Pop>
          );
        })}
      </div>
      <div style={{ position: "absolute", left: 0, right: 0, top: 690, display: "flex", justifyContent: "center", opacity: Math.min(1, ok * 1.4), transform: `scale(${0.7 + 0.3 * ok})` }}>
        <div style={{ display: "flex", alignItems: "center", gap: 18, padding: "14px 36px", borderRadius: 20, backgroundColor: C.paper, border: `5px solid ${C.ink}`, fontFamily: F.title, fontSize: 50, color: C.brown }}>
          <YesNo yes size={56} />
          {upper("Her sırada doğru")}
        </div>
      </div>
    </AbsoluteFill>
  );
};

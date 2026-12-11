import React from "react";
import { AbsoluteFill, interpolate, useCurrentFrame } from "remotion";
import { Background, Card, DefneBubble, Pop, PlaceholderTag, Subtitles, fadeOut, usePop } from "../components/common";
import { Blk, CondChip, GameBlock, IfBlock, LoopBlock } from "../components/blocks";
import { Factory, FX, Item } from "../components/factory";
import { YesNo } from "../components/quality";
import { BeltRaw, Turn, TurnItem, turnState } from "../components/serial";
import { TL } from "../script/bolum3";
import { C, F, upper } from "../theme";

const clamp = { extrapolateLeft: "clamp" as const, extrapolateRight: "clamp" as const };

// ---- B3-01 · Kanca: Seri Üretim Odası, hazne, uzayan program ----
export const B3_01_Kanca: React.FC = () => {
  const frame = useCurrentFrame();
  const tl = TL["B3-01"];
  const lights = interpolate(frame, [tl.start("sirada"), tl.start("sirada") + 30], [0.2, 1], clamp);
  const h0 = tl.start("hazne");
  const onBelt = Math.min(5, Math.max(0, Math.floor((frame - h0) / 12) + 1));
  const progIn = tl.start("hatirla");
  const factoryOut = fadeOut(frame, progIn - 8, 12);
  // Bölüm 2'deki gibi her oyuncak için aynı bloklar: yukarı kayan uzun program.
  const scroll = interpolate(frame, [tl.start("tekrar"), tl.end("yuz") + 20], [0, -900], clamp);
  const yuz = usePop(tl.start("yuz"), 10);
  const out = fadeOut(frame, tl.duration - 10, 10);

  return (
    <Background>
      <AbsoluteFill style={{ opacity: out }}>
        {frame < progIn + 4 && (
          <AbsoluteFill style={{ opacity: factoryOut }}>
            <Pop from={tl.at("kalite", 0.2)} style={{ position: "absolute", left: 0, right: 0, top: 60, display: "flex", justifyContent: "center", opacity: fadeOut(frame, tl.start("sirada") - 6, 8) }}>
              <div style={{ display: "flex", alignItems: "center", gap: 18, padding: "14px 36px", borderRadius: 20, backgroundColor: C.paper, border: `5px solid ${C.ink}`, fontFamily: F.title, fontSize: 52, color: C.brown }}>
                {upper("Kalite Odası")}
                <YesNo yes size={56} />
              </div>
            </Pop>
            <Pop from={tl.start("sirada")} style={{ position: "absolute", left: 0, right: 0, top: 60, display: "flex", justifyContent: "center" }}>
              <div style={{ padding: "16px 50px", backgroundColor: C.navy, color: C.paper, borderRadius: 20, border: `5px solid ${C.ink}`, fontFamily: F.title, fontSize: 64 }}>
                {upper("Seri Üretim Odası")}
              </div>
            </Pop>
            <Pop from={tl.start("siparis")} style={{ position: "absolute", left: 1380, top: 210 }}>
              <Card style={{ padding: "16px 28px", border: `4px solid ${C.navy}`, fontSize: 36, fontWeight: 800, lineHeight: 1.3 }}>
                Yeni sipariş:
                <br />
                <span style={{ fontFamily: F.title, fontSize: 56, color: C.brown }}>×20 ×50 ×100</span>
              </Card>
            </Pop>
            <div style={{ position: "absolute", left: (1920 - FX.w) / 2, top: 230 }}>
              <Factory room="serial" lights={lights} highlight={frame >= h0 && frame < tl.end("hazne") ? "belt" : null} beltRunning={frame >= h0 && frame < tl.end("hazne")}>
                {frame >= h0 && <BeltRaw n={onBelt} />}
              </Factory>
            </div>
          </AbsoluteFill>
        )}

        {frame >= progIn - 4 && (
          <AbsoluteFill>
            <Pop from={progIn} style={{ position: "absolute", left: 140, top: 60, bottom: 160, width: 620, overflow: "hidden" }}>
              <Card style={{ padding: "20px 28px", height: "100%", overflow: "hidden" }}>
                <div style={{ transform: `translateY(${scroll}px)` }}>
                  <GameBlock cat="start" label="Başla" width={520} />
                  {Array.from({ length: 8 }).map((_, i) => (
                    <div key={i} style={{ transform: "scale(0.82)", transformOrigin: "0 0", height: 270, marginTop: 2 }}>
                      <Blk cat="belt" label="Sıradaki malzemeyi al" width={560} />
                      <IfBlock width={560} cond={<CondChip text="kırmızı mı?" />} then={<GameBlock cat="send" label="Gönder → A" width={340} />} />
                    </div>
                  ))}
                </div>
              </Card>
            </Pop>
            <div style={{ position: "absolute", left: 900, top: 260, opacity: Math.min(1, yuz * 1.4), transform: `scale(${0.6 + 0.4 * yuz})`, transformOrigin: "0 50%" }}>
              <div style={{ fontFamily: F.title, fontSize: 150, color: C.brown, lineHeight: 1 }}>×100?</div>
              <div style={{ fontSize: 44, fontWeight: 800, marginTop: 10 }}>Aynı bloklar 100 kez mi?</div>
            </div>
            <DefneBubble from={tl.start("fikir")} to={tl.duration} text="Makineye 'tekrarla' diyebilsek?" x={900} y={560} />
          </AbsoluteFill>
        )}
        {frame < progIn && <PlaceholderTag />}
      </AbsoluteFill>
      <Subtitles tl={tl} />
    </Background>
  );
};

// ---- B3-02 · Döngü: merdiven ----
const Stairs: React.FC<{ step: number }> = ({ step }) => {
  const sw = 110;
  const sh = 70;
  const n = 6;
  const px = 40 + step * sw + sw / 2;
  const py = 460 - step * sh;
  return (
    <svg width={760} height={520} viewBox="0 0 760 520">
      {Array.from({ length: n }).map((_, i) => (
        <rect key={i} x={40 + i * sw} y={460 - i * sh} width={sw * (n - i)} height={sh} fill={i % 2 ? C.wood : "#EBC994"} stroke={C.ink} strokeWidth={5} />
      ))}
      {/* Çocuk */}
      <g transform={`translate(${px} ${py})`}>
        <circle cx={0} cy={-120} r={26} fill="#F2C9A0" stroke={C.ink} strokeWidth={5} />
        <rect x={-24} y={-94} width={48} height={60} rx={14} fill={C.navy} stroke={C.ink} strokeWidth={5} />
        <line x1={-10} y1={-34} x2={-14} y2={0} stroke={C.ink} strokeWidth={10} strokeLinecap="round" />
        <line x1={10} y1={-34} x2={16} y2={0} stroke={C.ink} strokeWidth={10} strokeLinecap="round" />
      </g>
    </svg>
  );
};

export const B3_02_Dongu: React.FC = () => {
  const frame = useCurrentFrame();
  const tl = TL["B3-02"];
  const steps = [tl.start("bas1"), tl.start("bas2"), tl.start("bas3"), tl.start("ayni")];
  const stepF = (f: number) => {
    let v = 0;
    steps.forEach((s) => (v += interpolate(f, [s, s + 12], [0, 1], clamp)));
    // "tekrarla" denince döngü kendi kendine çıkarır
    const loop0 = tl.start("tekrarla");
    v += interpolate(f, [loop0 + 10, loop0 + 10 + 40], [0, 1], clamp);
    return Math.min(5, v);
  };
  const merge = interpolate(frame, [tl.start("tekrarla") - 6, tl.start("tekrarla") + 8], [0, 1], clamp);
  const def = usePop(tl.start("tanim"));
  const cards = [tl.start("bas1"), tl.start("bas2"), tl.start("bas3")];

  return (
    <Background>
      <Pop from={tl.start("merdiven")} style={{ position: "absolute", left: 80, top: 330 }}>
        <Stairs step={stepF(frame)} />
      </Pop>
      {/* Her basamak için aynı kart; sonra tek bir döngüye toplanır */}
      <div style={{ position: "absolute", left: 980, top: 330, opacity: 1 - merge }}>
        {cards.map((c, i) => (
          <Pop key={i} from={c} style={{ marginBottom: 14 }}>
            <Blk cat="belt" label="Bir basamak çık" width={480} />
          </Pop>
        ))}
        {frame >= tl.start("ayni") && (
          <Pop from={tl.start("ayni")}>
            <div style={{ fontFamily: F.title, fontSize: 50, color: C.brown }}>{upper("Hep aynı adım!")}</div>
          </Pop>
        )}
      </div>
      {merge > 0 && (
        <div style={{ position: "absolute", left: 980, top: 350, opacity: merge, transform: `scale(${0.8 + 0.2 * merge})`, transformOrigin: "0 0" }}>
          <LoopBlock label="Tekrarla" width={560}>
            <Blk cat="belt" label="Bir basamak çık" width={460} />
          </LoopBlock>
        </div>
      )}
      <div style={{ position: "absolute", left: 960, top: 600, opacity: Math.min(1, def * 1.4), transform: `scale(${0.85 + 0.15 * def})` }}>
        <Card style={{ padding: "22px 44px", textAlign: "center" }}>
          <div style={{ fontFamily: F.title, fontSize: 100, color: C.brown, lineHeight: 1 }}>{upper("Döngü")}</div>
          <div style={{ fontSize: 40, fontWeight: 700, marginTop: 12 }}>Aynı adımları tekrar tekrar çalıştırmak.</div>
        </Card>
      </div>
      <Subtitles tl={tl} />
    </Background>
  );
};

// ---- B3-03 · Sayılı döngü: 6 kez tekrarla ----
const FOUR: { cat: "belt" | "mold" | "paint" | "send"; label: string }[] = [
  { cat: "belt", label: "Sıradaki malzemeyi al" },
  { cat: "mold", label: "Kalıba dök: top" },
  { cat: "paint", label: "Boya: mavi" },
  { cat: "send", label: "Gönder → A" },
];

export const B3_03_KezTekrarla: React.FC = () => {
  const frame = useCurrentFrame();
  const tl = TL["B3-03"];
  const t24 = tl.start("yirmidort");
  const col = tl.start("icine");
  const runAt = tl.start("tur");
  const longIn = interpolate(frame, [t24 - 4, t24 + 30], [0, 1], clamp);
  const longOut = fadeOut(frame, col - 4, 14);
  const p1Out = fadeOut(frame, runAt - 8, 10);
  const loopPop = usePop(col + 6);
  const badge = usePop(tl.start("bukadar"), 10);

  // 6 tur: "tur" cümlesinden "durur" bitene kadar
  const end = tl.end("durur");
  const T = Math.max(30, Math.floor((end - (runAt + 10)) / 6));
  const turns: Turn[] = Array.from({ length: 6 }).map((_, i) => ({ start: runAt + 10 + i * T, T, kind: "ball", color: "blue", box: "A" }));
  const states = turns.map((t) => turnState(frame, t));
  const cur = states.findIndex((s) => s.active);
  const doneCount = states.filter((s) => s.done).length;
  const turnNo = cur >= 0 ? cur + 1 : doneCount;
  const started = frame >= runAt + 10;
  const press = Math.max(...states.map((s) => s.press));
  const spray = Math.max(...states.map((s) => s.spray));
  const left = 6 - states.filter((s) => s.visible).length;
  const finished = frame >= end;

  const loopCard = (scale: number, counter: string | null, running: boolean) => (
    <div style={{ transform: `scale(${scale})`, transformOrigin: "0 0" }}>
      <GameBlock cat="start" label="Başla" width={520} />
      <LoopBlock width={560} count={6} countGlow={interpolate(frame, [tl.start("altiKez"), tl.start("altiKez") + 8, tl.end("altiKez"), tl.end("altiKez") + 10], [0, 1, 1, 0], clamp)} counter={counter} state={running ? "normal" : "normal"}>
        {FOUR.map((b, i) => (
          <Blk key={i} cat={b.cat} label={b.label} width={440} />
        ))}
      </LoopBlock>
    </div>
  );

  return (
    <Background>
      {frame < runAt + 4 && (
        <AbsoluteFill style={{ opacity: p1Out }}>
          <Pop from={tl.start("alti")} style={{ position: "absolute", left: 0, right: 0, top: 60, display: "flex", justifyContent: "center" }}>
            <Card style={{ padding: "16px 36px", display: "flex", alignItems: "center", gap: 20, fontSize: 40, fontWeight: 800 }}>
              6 ×
              <svg width={80} height={60} viewBox="-75 -90 150 100" style={{ overflow: "visible" }}>
                <Item kind="raw" x={0} y={0} />
              </svg>
              →
              <svg width={80} height={60} viewBox="-75 -90 150 100" style={{ overflow: "visible" }}>
                <Item kind="ball" color="blue" x={0} y={0} />
              </svg>
              → A
            </Card>
          </Pop>
          {/* Dört blok */}
          <div style={{ position: "absolute", left: 140, top: 230, opacity: fadeOut(frame, t24 - 4, 10) }}>
            {FOUR.map((b, i) => (
              <Pop key={i} from={tl.at("dort", 1.6 + i * 0.55)}>
                <Blk cat={b.cat} label={b.label} width={480} />
              </Pop>
            ))}
          </div>
          {/* 24 blok: ekrandan taşan uzun program */}
          {frame >= t24 - 4 && frame < col + 14 && (
            <div style={{ position: "absolute", left: 80, top: 200, opacity: longOut, display: "grid", gridTemplateColumns: "repeat(6, 280px)", columnGap: 14 }}>
              {Array.from({ length: 6 }).map((_, c) => (
                <div key={c}>
                  {FOUR.map((b, i) => {
                    const k = c * 4 + i;
                    const vis = longIn * 24 > k;
                    return (
                      <div key={i} style={{ opacity: vis ? 1 : 0, transform: "scale(0.62)", transformOrigin: "0 0", height: 46 }}>
                        <GameBlock cat={b.cat} label={b.label} width={440} />
                      </div>
                    );
                  })}
                </div>
              ))}
            </div>
          )}
          {frame >= t24 && frame < col && (
            <Pop from={t24 + 20} style={{ position: "absolute", left: 0, right: 0, top: 480, display: "flex", justifyContent: "center" }}>
              <div style={{ padding: "16px 44px", borderRadius: 22, backgroundColor: "#C2452D", color: "#fff", fontFamily: F.title, fontSize: 76, border: `6px solid ${C.ink}` }}>
                {upper("24 blok!")}
              </div>
            </Pop>
          )}
          {frame >= col && (
            <div style={{ position: "absolute", left: 560, top: 200, opacity: Math.min(1, loopPop * 1.4), transform: `scale(${0.8 + 0.2 * loopPop})`, transformOrigin: "50% 0" }}>
              {loopCard(1.15, null, false)}
            </div>
          )}
          <div style={{ position: "absolute", left: 1330, top: 330, opacity: Math.min(1, badge * 1.4), transform: `scale(${0.6 + 0.4 * badge})` }}>
            <Card style={{ padding: "20px 34px", border: `5px solid ${C.ink}`, textAlign: "center" }}>
              <div style={{ fontFamily: F.title, fontSize: 70, color: C.brown }}>24 → 6</div>
              <div style={{ fontSize: 36, fontWeight: 800 }}>blok</div>
            </Card>
          </div>
        </AbsoluteFill>
      )}

      {frame >= runAt - 4 && (
        <AbsoluteFill>
          <Pop from={runAt} style={{ position: "absolute", left: 60, top: 150 }}>
            {loopCard(0.85, started ? (finished ? "6 / 6 ✓" : `${Math.max(1, turnNo)} / 6`) : null, false)}
          </Pop>
          <Pop from={runAt} style={{ position: "absolute", left: 610, top: 280 }}>
            <div style={{ transform: "scale(0.8)", transformOrigin: "0 0" }}>
              <Factory room="serial" press={press} spray={spray} paintColor="blue" beltRunning={cur >= 0}>
                <BeltRaw n={left} />
                {turns.map((t, i) => (
                  <TurnItem key={i} frame={frame} t={t} />
                ))}
              </Factory>
            </div>
          </Pop>
          <Pop from={runAt + 10} style={{ position: "absolute", left: 1540, top: 180 }}>
            <div style={{ fontSize: 40, fontWeight: 800 }}>A: {doneCount}</div>
          </Pop>
          <PlaceholderTag />
        </AbsoluteFill>
      )}
      <Subtitles tl={tl} />
    </Background>
  );
};

// ---- B3-04 · Kaç tane geleceğini bilmiyorsak ----
const MiniBelt: React.FC<{ total: number; taken: number; err?: boolean; ok?: boolean }> = ({ total, taken, err, ok }) => (
  <div style={{ display: "flex", alignItems: "center", gap: 6, padding: "10px 16px", borderRadius: 16, backgroundColor: "#5B5048", border: `5px solid ${err ? "#DC3232" : ok ? "#3FA45B" : C.ink}`, minWidth: 560, height: 70 }}>
    {Array.from({ length: total }).map((_, i) => (
      <svg key={i} width={66} height={50} viewBox="-40 -60 80 64" style={{ opacity: i < taken ? 0.12 : 1 }}>
        <rect x={-30} y={-52} width={60} height={50} rx={16} fill="#F4F1EA" stroke={C.ink} strokeWidth={5} />
      </svg>
    ))}
  </div>
);

export const B3_04_Bilmiyorsak: React.FC = () => {
  const frame = useCurrentFrame();
  const tl = TL["B3-04"];
  const yeni = tl.start("yeni");
  const yemek = tl.start("yemek");
  const p1Out = fadeOut(frame, yeni - 8, 10);
  const p2Out = fadeOut(frame, yemek - 8, 10);
  const d4 = tl.start("dortKez");
  const d7 = tl.start("yediKez");
  const take4 = Math.min(4, Math.max(0, Math.floor((frame - d4 - 20) / 8)));
  const take7 = Math.min(4, Math.max(0, Math.floor((frame - d7 - 20) / 8)));
  const err7 = frame >= d7 + 20 + 4 * 8 + 6;

  // Bant boşalana kadar: iki sipariş art arda
  const r0 = tl.at("doner", 0.3);
  const a = Math.min(4, Math.max(0, Math.floor((frame - r0) / 8)));
  const b = Math.min(7, Math.max(0, Math.floor((frame - r0 - 50) / 8)));

  // Tabak: kaşık kaşık azalan yemek
  const sp = Math.min(5, Math.max(0, Math.floor((frame - tl.start("kasik")) / 14)));

  return (
    <Background>
      {frame < yeni + 4 && (
        <AbsoluteFill style={{ opacity: p1Out }}>
          <div style={{ position: "absolute", left: 0, right: 0, top: 60, display: "flex", justifyContent: "center", gap: 40 }}>
            {[
              { t: "Bugün", n: 4, at: tl.at("bugun", 0.2) },
              { t: "Yarın", n: 7, at: tl.at("bugun", 1.6) },
            ].map((d) => (
              <Pop key={d.t} from={d.at}>
                <Card style={{ padding: "14px 34px", display: "flex", alignItems: "center", gap: 16, fontSize: 40, fontWeight: 800 }}>
                  {d.t}:<span style={{ fontFamily: F.title, fontSize: 60, color: C.brown }}>{d.n}</span> malzeme
                </Card>
              </Pop>
            ))}
          </div>
          {/* 4 kez, 7 malzemeli gün */}
          <Pop from={d4} style={{ position: "absolute", left: 120, top: 260, display: "flex", alignItems: "center", gap: 30 }}>
            <div style={{ transform: "scale(0.8)", transformOrigin: "0 50%", width: 380 }}>
              <LoopBlock width={460} count={4}>
                <div style={{ height: 30 }} />
              </LoopBlock>
            </div>
            <MiniBelt total={7} taken={take4} err={frame >= d4 + 60} />
            {frame >= d4 + 60 && <div style={{ fontSize: 36, fontWeight: 800, color: "#A04A26" }}>3 malzeme kaldı!</div>}
          </Pop>
          {/* 7 kez, 4 malzemeli gün */}
          <Pop from={d7} style={{ position: "absolute", left: 120, top: 520, display: "flex", alignItems: "center", gap: 30 }}>
            <div style={{ transform: "scale(0.8)", transformOrigin: "0 50%", width: 380 }}>
              <LoopBlock width={460} count={7} state={err7 ? "error" : "normal"}>
                <div style={{ height: 30 }} />
              </LoopBlock>
            </div>
            <MiniBelt total={4} taken={take7} err={err7} />
          </Pop>
          <DefneBubble from={d7 + 60} to={yeni - 6} text="Alınacak malzeme kalmadı!" x={1300} y={500} />
        </AbsoluteFill>
      )}

      {frame >= yeni - 4 && frame < yemek + 4 && (
        <AbsoluteFill style={{ opacity: p2Out }}>
          <Pop from={yeni} style={{ position: "absolute", left: 90, top: 150 }}>
            <div style={{ transform: "scale(0.95)", transformOrigin: "0 0" }}>
              <LoopBlock width={700} label="Bant boşalana kadar tekrarla" counter={frame >= r0 ? (frame < r0 + 50 ? `${Math.max(1, a)}. tur` : `${Math.max(1, b)}. tur`) : null}>
                <Blk cat="belt" label="Sıradaki malzemeyi al" width={460} />
                <Blk cat="mold" label="Kalıba dök: araba" width={460} />
                <Blk cat="paint" label="Boya: kırmızı" width={460} />
                <Blk cat="send" label="Gönder → B" width={460} />
              </LoopBlock>
            </div>
          </Pop>
          <Pop from={tl.at("doner", 0.0)} style={{ position: "absolute", left: 830, top: 270, display: "flex", flexDirection: "column", gap: 40 }}>
            {[
              { name: "1. sipariş", total: 4, taken: a },
              { name: "2. sipariş", total: 7, taken: b },
            ].map((r) => (
              <div key={r.name} style={{ display: "flex", alignItems: "center", gap: 24 }}>
                <div style={{ fontSize: 36, fontWeight: 800, width: 190 }}>{r.name}</div>
                <MiniBelt total={r.total} taken={r.taken} ok={r.taken >= r.total} />
                {r.taken >= r.total && <YesNo yes size={60} />}
              </div>
            ))}
          </Pop>
        </AbsoluteFill>
      )}

      {frame >= yemek - 4 && (
        <AbsoluteFill>
          <Pop from={yemek} style={{ position: "absolute", left: 360, top: 200 }}>
            <svg width={520} height={420} viewBox="0 0 520 420">
              <ellipse cx={260} cy={240} rx={230} ry={130} fill="#fff" stroke={C.ink} strokeWidth={6} />
              <ellipse cx={260} cy={240} rx={160} ry={86} fill="#F4F1EA" stroke="#D8D2C4" strokeWidth={4} />
              {Array.from({ length: 5 }).map((_, i) => (
                <circle key={i} cx={190 + (i % 3) * 70} cy={220 + Math.floor(i / 3) * 50} r={30} fill="#E8B34B" stroke={C.ink} strokeWidth={4} opacity={i < sp ? 0 : 1} />
              ))}
              <g transform={`translate(430 ${110 + (sp % 2) * 20}) rotate(30)`}>
                <rect x={-10} y={0} width={20} height={150} rx={10} fill="#B8BEC6" stroke={C.ink} strokeWidth={5} />
                <ellipse cx={0} cy={-10} rx={30} ry={40} fill="#B8BEC6" stroke={C.ink} strokeWidth={5} />
              </g>
            </svg>
          </Pop>
          <Pop from={tl.start("kasik")} style={{ position: "absolute", left: 1000, top: 300 }}>
            <div style={{ transform: "scale(0.9)", transformOrigin: "0 0" }}>
              <LoopBlock width={620} label="Tabak boşalana kadar tekrarla">
                <Blk cat="belt" label="Bir kaşık al" width={360} />
              </LoopBlock>
            </div>
          </Pop>
        </AbsoluteFill>
      )}
      <Subtitles tl={tl} />
    </Background>
  );
};

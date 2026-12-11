import React from "react";
import { interpolate, useCurrentFrame } from "remotion";
import { Background, Card, Pop, PlaceholderTag, Subtitles, fadeOut, usePop } from "../components/common";
import { GameBlock, BlockCat } from "../components/blocks";
import { Factory, FX, Item, path } from "../components/factory";
import { TL } from "../script/bolum1";
import { C, F, FPS, upper } from "../theme";

const clamp = { extrapolateLeft: "clamp" as const, extrapolateRight: "clamp" as const };
const SCALE = 0.78;

const STEPS: { cat: BlockCat; label: string; id: string }[] = [
  { cat: "belt", label: "Sıradaki malzemeyi al", id: "al" },
  { cat: "mold", label: "Kalıba dök: araba", id: "kalip" },
  { cat: "paint", label: "Boya: mavi", id: "boya" },
  { cat: "send", label: "Gönder → A", id: "gonder" },
];

// "Oyuncak yap" tek blok olarak anlaşılmaz; dört küçük bloğa bölünür ve fabrika onları sırayla yapar.
export const B1_04_Adimlar: React.FC = () => {
  const frame = useCurrentFrame();
  const tl = TL["B1-04"];
  const split = tl.start("bolelim");
  const bigOut = fadeOut(frame, split + 4, 10);
  const confused = usePop(tl.start("anlamaz"), 10);
  const confusedOut = fadeOut(frame, split, 10);

  // Her adımın oynadığı kare aralığı: kendi cümlesinin başından ~1,8 sn.
  const A = (id: string) => tl.start(id);
  const dur = Math.round(1.8 * FPS);

  // Oyuncağın yolu (Factory koordinatları).
  const al = A("al");
  const k = A("kalip");
  const b = A("boya");
  const g = Math.max(A("gonder"), b + 52); // boya bitmeden kutuya gitmesin
  const pos = path(frame, [
    [al, FX.beltX0 + 40, FX.beltY],
    [al + dur, FX.pressX, FX.tableY],
    [b, FX.pressX, FX.tableY],
    [b + 18, FX.paintX, FX.tableY],
    [g, FX.paintX, FX.tableY],
    [g + 12, FX.paintX + 120, FX.tableY - 120],
    [g + 26, FX.boxes.A, FX.boxY],
  ]);
  const press = interpolate(frame, [k, k + 10, k + 22, k + 34], [0, 1, 1, 0], clamp);
  const isCar = frame >= k + 12;
  const spray = interpolate(frame, [b + 20, b + 26, b + 44, b + 50], [0, 1, 1, 0], clamp);
  const painted = frame >= b + 36;
  const running = STEPS.findIndex((s, i) => {
    const from = A(s.id);
    const to = i + 1 < STEPS.length ? A(STEPS[i + 1].id) : A("gordun");
    return frame >= from && frame < to;
  });
  const check = usePop(tl.start("net"), 10);

  return (
    <Background>
      {/* Tek büyük blok */}
      <div style={{ position: "absolute", left: 0, right: 0, top: 90, display: "flex", justifyContent: "center", opacity: bigOut, transform: `scale(${1 + (1 - bigOut) * 0.3})` }}>
        <Pop from={tl.start("buyuk")}>
          <GameBlock cat="mold" label="Oyuncak yap" width={520} style={{ transform: "scale(1.6)" }} />
        </Pop>
      </div>

      {/* Program paneli */}
      <Pop from={split + 6} style={{ position: "absolute", left: 70, top: 120, width: 560 }}>
        <Card style={{ padding: "26px 30px 34px 30px" }}>
          <div style={{ fontFamily: F.title, fontSize: 44, color: C.brown, marginBottom: 14 }}>{upper("Program")}</div>
          {/* Başla "Başla olmadan çalışmaz" cümlesinde parlar */}
          <Pop from={tl.start("basla")} rise={10}>
            <GameBlock cat="start" label="Başla" width={480} state={frame >= tl.start("baslaYok") && frame < tl.end("baslaYok") ? "running" : "normal"} />
          </Pop>
          {STEPS.map((s, i) => (
            <Pop key={s.id} from={A(s.id) - 4} rise={10} style={{ marginTop: -2 }}>
              <GameBlock cat={s.cat} label={s.label} width={480} state={running === i ? "running" : "normal"} />
            </Pop>
          ))}
        </Card>
      </Pop>

      {/* Her malzeme için yeniden: × 3 */}
      <Pop from={tl.at("heruc", 0.6)} style={{ position: "absolute", left: 640, top: 150 }}>
        <Card style={{ padding: "16px 26px", display: "flex", alignItems: "center", gap: 16, border: `4px solid ${C.navy}` }}>
          <div style={{ fontFamily: F.title, fontSize: 64, color: C.navy, lineHeight: 1 }}>×3</div>
          <div style={{ fontSize: 30, fontWeight: 700, lineHeight: 1.2 }}>
            3 malzeme varsa
            <br />
            bu adımları 3 kez yaz
          </div>
        </Card>
      </Pop>

      {/* Fabrika */}
      <div style={{ position: "absolute", left: 650, top: 300, transform: `scale(${SCALE})`, transformOrigin: "0 0" }}>
        <Factory beltRunning={frame >= al && frame < al + dur} press={press} spray={spray} paintColor="blue" highlight={running >= 0 ? (["belt", "press", "paint", "boxes"] as const)[running] : null}>
          {frame >= al - 10 && <Item kind={isCar ? "car" : "raw"} color={painted ? "blue" : "white"} x={pos.x} y={pos.y} />}
        </Factory>
        {/* Makinenin kafası karıştı */}
        <div style={{ position: "absolute", left: FX.pressX + 60, top: -60, fontFamily: F.title, fontSize: 130, color: C.defne, WebkitTextStroke: `6px ${C.ink}`, opacity: confused * confusedOut, transform: `scale(${confused}) rotate(10deg)` }}>
          ?
        </div>
      </div>

      {/* Onay */}
      <div style={{ position: "absolute", left: 1250, top: 120, opacity: Math.min(1, check * 1.5), transform: `scale(${0.5 + 0.5 * check})` }}>
        <Card style={{ padding: "18px 34px", display: "flex", alignItems: "center", gap: 18 }}>
          <svg width={60} height={60} viewBox="0 0 60 60">
            <circle cx={30} cy={30} r={27} fill={C.sage} stroke={C.ink} strokeWidth={4} />
            <path d="M17 31 L26 40 L44 21" fill="none" stroke="#fff" strokeWidth={7} strokeLinecap="round" strokeLinejoin="round" />
          </svg>
          <div style={{ fontSize: 40, fontWeight: 700 }}>Küçük ve net!</div>
        </Card>
      </div>

      <PlaceholderTag />
      <Subtitles tl={tl} />
    </Background>
  );
};

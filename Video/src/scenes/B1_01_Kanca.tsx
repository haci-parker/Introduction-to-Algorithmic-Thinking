import React from "react";
import { AbsoluteFill, interpolate, useCurrentFrame } from "remotion";
import { Background, Card, DefneBubble, Pop, PlaceholderTag, Subtitles, fadeOut, usePop } from "../components/common";
import { Factory, FX } from "../components/factory";
import { TL } from "../script/bolum1";
import { C, F, upper } from "../theme";

const clamp = { extrapolateLeft: "clamp" as const, extrapolateRight: "clamp" as const };

// Açılış: sönük fabrika aydınlanır, makineler tanıtılır, programların silindiği söylenir.
export const B1_01_Kanca: React.FC = () => {
  const frame = useCurrentFrame();
  const tl = TL["B1-01"];

  const lights = interpolate(frame, [tl.start("burasi"), tl.start("burasi") + 30], [0.15, 1], clamp);
  // "Makineler sağlam, bant yerinde, boya hazır": makineler sırayla parlar.
  const s0 = tl.start("saglam");
  const sl = tl.end("saglam") - s0;
  const highlight = frame < s0 ? null : frame < s0 + sl * 0.38 ? "press" : frame < s0 + sl * 0.68 ? "belt" : frame < tl.end("saglam") + 6 ? "paint" : null;
  // "çalışmıyor": ışıklar yeniden kısılır.
  const dim = interpolate(frame, [tl.start("calismiyor"), tl.start("calismiyor") + 12, tl.start("gorev"), tl.start("gorev") + 15], [1, 0.55, 0.55, 1], clamp);
  const zoom = interpolate(frame, [0, tl.start("burasi") + 40], [1.12, 1], clamp);
  const badge = usePop(tl.start("gorev"), 10);
  const out = fadeOut(frame, tl.duration - 10, 10);

  return (
    <Background>
      <AbsoluteFill style={{ opacity: out }}>
        <Pop from={tl.start("burasi")} style={{ position: "absolute", left: 0, right: 0, top: 50, display: "flex", justifyContent: "center" }}>
          <div
            style={{
              padding: "16px 50px",
              backgroundColor: C.navy,
              color: C.paper,
              borderRadius: 20,
              border: `5px solid ${C.ink}`,
              fontFamily: F.title,
              fontSize: 64,
              letterSpacing: 2,
            }}
          >
            {upper("Çarkçı Oyuncak Fabrikası")}
          </div>
        </Pop>

        <div style={{ position: "absolute", left: (1920 - FX.w) / 2, top: 230, transform: `scale(${zoom})`, transformOrigin: "50% 60%" }}>
          <Factory highlight={highlight} />
          <Screens from={tl.start("silinmis")} />
        </div>

        {/* Sönük ışık: bütün ekran kararır; Defne balonu ve kart üstte kalır */}
        <AbsoluteFill style={{ backgroundColor: "#1E1712", opacity: 0.75 * (1 - lights * dim) }} />
        <DefneBubble from={tl.at("silinmis", 0.4)} to={tl.end("bilmiyor")} text="Dedemin makineleri! Onlara ne yapacaklarını kim söyleyecek?" x={120} y={200} />

        {/* Baş mühendis kartı */}
        <div
          style={{
            position: "absolute",
            left: 0,
            right: 0,
            top: 330,
            display: "flex",
            justifyContent: "center",
            opacity: Math.min(1, badge * 1.5),
            transform: `scale(${0.6 + 0.4 * badge})`,
          }}
        >
          <Card style={{ padding: "26px 60px", textAlign: "center", border: `6px solid ${C.ink}` }}>
            <div style={{ fontSize: 36, fontWeight: 700, color: C.inkSoft }}>Yeni görevin</div>
            <div style={{ fontFamily: F.title, fontSize: 96, color: C.brown, letterSpacing: 2 }}>{upper("Baş mühendis")}</div>
          </Card>
        </div>
      </AbsoluteFill>
      <PlaceholderTag />
      <Subtitles tl={tl} />
    </Background>
  );
};

// Makinelerin üstünde "PROGRAM YOK" ekranları belirir.
const Screens: React.FC<{ from: number }> = ({ from }) => {
  const xs = [FX.pressX, 340, FX.paintX + 140];
  return (
    <>
      {xs.map((x, i) => (
        <Pop key={i} from={from + i * 6} style={{ position: "absolute", left: x - 110, top: i === 1 ? 250 : i === 2 ? 210 : -40 }}>
          <div
            style={{
              width: 220,
              padding: "10px 0",
              borderRadius: 12,
              backgroundColor: "#2A2420",
              border: `4px solid ${C.ink}`,
              color: "#FF8A6A",
              fontFamily: "monospace",
              fontWeight: 700,
              fontSize: 26,
              textAlign: "center",
            }}
          >
            PROGRAM YOK
          </div>
        </Pop>
      ))}
    </>
  );
};

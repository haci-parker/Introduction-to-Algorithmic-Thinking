import React from "react";
import { Composition } from "remotion";
import { Bolum1, BOLUM1_DURATION, SCENES } from "./Bolum1";
import { loadFonts } from "./fonts";
import { TL } from "./script/bolum1";
import { Bolum2, BOLUM2_DURATION, SCENES2 } from "./Bolum2";
import { TL as TL2 } from "./script/bolum2";
import { Bolum3, BOLUM3_DURATION, SCENES3 } from "./Bolum3";
import { TL as TL3 } from "./script/bolum3";
import { FPS, HEIGHT, WIDTH } from "./theme";

loadFonts();

export const Root: React.FC = () => (
  <>
    <Composition id="Bolum1" component={Bolum1} durationInFrames={BOLUM1_DURATION} fps={FPS} width={WIDTH} height={HEIGHT} />
    {/* Parçalar tek tek (önizleme için) */}
    {SCENES.map(([id, Scene]) => (
      <Composition key={id} id={id} component={Scene} durationInFrames={TL[id].duration} fps={FPS} width={WIDTH} height={HEIGHT} />
    ))}
    <Composition id="Bolum2" component={Bolum2} durationInFrames={BOLUM2_DURATION} fps={FPS} width={WIDTH} height={HEIGHT} />
    {SCENES2.map(([id, Scene]) => (
      <Composition key={id} id={id} component={Scene} durationInFrames={TL2[id].duration} fps={FPS} width={WIDTH} height={HEIGHT} />
    ))}
    <Composition id="Bolum3" component={Bolum3} durationInFrames={BOLUM3_DURATION} fps={FPS} width={WIDTH} height={HEIGHT} />
    {SCENES3.map(([id, Scene]) => (
      <Composition key={id} id={id} component={Scene} durationInFrames={TL3[id].duration} fps={FPS} width={WIDTH} height={HEIGHT} />
    ))}
  </>
);

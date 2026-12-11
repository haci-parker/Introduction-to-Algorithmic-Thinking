import React from "react";
import { Composition } from "remotion";
import { Bolum1, BOLUM1_DURATION, SCENES } from "./Bolum1";
import { loadFonts } from "./fonts";
import { TL } from "./script/bolum1";
import { FPS, HEIGHT, WIDTH } from "./theme";

loadFonts();

export const Root: React.FC = () => (
  <>
    <Composition id="Bolum1" component={Bolum1} durationInFrames={BOLUM1_DURATION} fps={FPS} width={WIDTH} height={HEIGHT} />
    {/* Parçalar tek tek (önizleme için) */}
    {SCENES.map(([id, Scene]) => (
      <Composition key={id} id={id} component={Scene} durationInFrames={TL[id].duration} fps={FPS} width={WIDTH} height={HEIGHT} />
    ))}
  </>
);

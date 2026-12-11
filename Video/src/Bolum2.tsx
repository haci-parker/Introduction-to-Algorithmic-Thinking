import React from "react";
import { Audio, Sequence, Series, staticFile } from "remotion";
import { B2_01_Kanca, B2_02_Kosul, B2_03_Eger } from "./scenes/B2_01_03";
import { B2_04_Ve, B2_05_Veya } from "./scenes/B2_04_05";
import { B2_06_Sira, B2_07_Karar, B2_08_Ozet, B2_09_Gecis } from "./scenes/B2_06_09";
import { ALIGN, AUDIO_CHUNKS, TL } from "./script/bolum2";
import { FPS } from "./theme";

export const SCENES2: [string, React.FC][] = [
  ["B2-01", B2_01_Kanca],
  ["B2-02", B2_02_Kosul],
  ["B2-03", B2_03_Eger],
  ["B2-04", B2_04_Ve],
  ["B2-05", B2_05_Veya],
  ["B2-06", B2_06_Sira],
  ["B2-07", B2_07_Karar],
  ["B2-08", B2_08_Ozet],
  ["B2-09", B2_09_Gecis],
];

export const BOLUM2_DURATION = SCENES2.reduce((n, [id]) => n + TL[id].duration, 0);

// Bütün bölüm: sahneler art arda; ses, araya sessizlik eklenmiş parçalar hâlinde.
export const Bolum2: React.FC = () => (
  <>
    {ALIGN.audio &&
      AUDIO_CHUNKS.map((c, i) => (
        <Sequence key={i} from={Math.round(c.at * FPS)} durationInFrames={Math.round((c.to - c.from) * FPS) + 1} name={`ses ${i + 1}`}>
          <Audio src={staticFile(ALIGN.audio!)} trimBefore={Math.round(c.from * FPS)} />
        </Sequence>
      ))}
    <Series>
      {SCENES2.map(([id, Scene]) => (
        <Series.Sequence key={id} durationInFrames={TL[id].duration} name={id}>
          <Scene />
        </Series.Sequence>
      ))}
    </Series>
  </>
);

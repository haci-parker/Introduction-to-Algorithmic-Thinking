import React from "react";
import { Audio, Sequence, Series, staticFile } from "remotion";
import { B3_01_Kanca, B3_02_Dongu, B3_03_KezTekrarla, B3_04_Bilmiyorsak } from "./scenes/B3_01_04";
import { B3_05_Hangisi, B3_06_DonguKosul, B3_07_Icinde, B3_08_Ozet, B3_09_Gecis } from "./scenes/B3_05_09";
import { ALIGN, AUDIO_CHUNKS, TL } from "./script/bolum3";
import { FPS } from "./theme";

export const SCENES3: [string, React.FC][] = [
  ["B3-01", B3_01_Kanca],
  ["B3-02", B3_02_Dongu],
  ["B3-03", B3_03_KezTekrarla],
  ["B3-04", B3_04_Bilmiyorsak],
  ["B3-05", B3_05_Hangisi],
  ["B3-06", B3_06_DonguKosul],
  ["B3-07", B3_07_Icinde],
  ["B3-08", B3_08_Ozet],
  ["B3-09", B3_09_Gecis],
];

export const BOLUM3_DURATION = SCENES3.reduce((n, [id]) => n + TL[id].duration, 0);

// Bütün bölüm: sahneler art arda; ses, araya sessizlik eklenmiş parçalar hâlinde.
export const Bolum3: React.FC = () => (
  <>
    {ALIGN.audio &&
      AUDIO_CHUNKS.map((c, i) => (
        <Sequence key={i} from={Math.round(c.at * FPS)} durationInFrames={Math.round((c.to - c.from) * FPS) + 1} name={`ses ${i + 1}`}>
          <Audio src={staticFile(ALIGN.audio!)} trimBefore={Math.round(c.from * FPS)} />
        </Sequence>
      ))}
    <Series>
      {SCENES3.map(([id, Scene]) => (
        <Series.Sequence key={id} durationInFrames={TL[id].duration} name={id}>
          <Scene />
        </Series.Sequence>
      ))}
    </Series>
  </>
);

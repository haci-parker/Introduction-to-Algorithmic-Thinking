import React from "react";
import { Audio, Sequence, Series, staticFile } from "remotion";
import { B1_01_Kanca } from "./scenes/B1_01_Kanca";
import { B1_02_Algoritma } from "./scenes/B1_02_Algoritma";
import { B1_03_GirdiCikti } from "./scenes/B1_03_GirdiCikti";
import { B1_04_Adimlar } from "./scenes/B1_04_Adimlar";
import { B1_05_Sira } from "./scenes/B1_05_Sira";
import { B1_06_AkisSemasi } from "./scenes/B1_06_AkisSemasi";
import { B1_07_Ozet, B1_08_Gecis } from "./scenes/B1_07_08_Kapanis";
import { ALIGN, AUDIO_CHUNKS, TL } from "./script/bolum1";
import { FPS } from "./theme";

export const SCENES: [string, React.FC][] = [
  ["B1-01", B1_01_Kanca],
  ["B1-02", B1_02_Algoritma],
  ["B1-03", B1_03_GirdiCikti],
  ["B1-04", B1_04_Adimlar],
  ["B1-05", B1_05_Sira],
  ["B1-06", B1_06_AkisSemasi],
  ["B1-07", B1_07_Ozet],
  ["B1-08", B1_08_Gecis],
];

export const BOLUM1_DURATION = SCENES.reduce((n, [id]) => n + TL[id].duration, 0);

// Bütün bölüm: sahneler art arda; ses, araya sessizlik eklenmiş parçalar hâlinde (hizalama varsa).
export const Bolum1: React.FC = () => (
  <>
    {ALIGN.audio &&
      AUDIO_CHUNKS.map((c, i) => (
        <Sequence key={i} from={Math.round(c.at * FPS)} durationInFrames={Math.round((c.to - c.from) * FPS) + 1} name={`ses ${i + 1}`}>
          <Audio src={staticFile(ALIGN.audio!)} trimBefore={Math.round(c.from * FPS)} />
        </Sequence>
      ))}
    <Series>
      {SCENES.map(([id, Scene]) => (
        <Series.Sequence key={id} durationInFrames={TL[id].duration} name={id}>
          <Scene />
        </Series.Sequence>
      ))}
    </Series>
  </>
);

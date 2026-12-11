import React from "react";
import { Audio, Sequence, Series, staticFile } from "remotion";
import { B4_01_Kanca, B4_02_Skor, B4_03_Sayac, B4_04_DonguSayac } from "./scenes/B4_01_04";
import { B4_05_Once, B4_06_Tahmin, B4_07_Ozet, B4_08_Gecis } from "./scenes/B4_05_08";
import { ALIGN, AUDIO_CHUNKS, TL } from "./script/bolum4";
import { FPS } from "./theme";

export const SCENES4: [string, React.FC][] = [
  ["B4-01", B4_01_Kanca],
  ["B4-02", B4_02_Skor],
  ["B4-03", B4_03_Sayac],
  ["B4-04", B4_04_DonguSayac],
  ["B4-05", B4_05_Once],
  ["B4-06", B4_06_Tahmin],
  ["B4-07", B4_07_Ozet],
  ["B4-08", B4_08_Gecis],
];

export const BOLUM4_DURATION = SCENES4.reduce((n, [id]) => n + TL[id].duration, 0);

// Bütün bölüm: sahneler art arda; ses, araya sessizlik eklenmiş parçalar hâlinde.
export const Bolum4: React.FC = () => (
  <>
    {ALIGN.audio &&
      AUDIO_CHUNKS.map((c, i) => (
        <Sequence key={i} from={Math.round(c.at * FPS)} durationInFrames={Math.round((c.to - c.from) * FPS) + 1} name={`ses ${i + 1}`}>
          <Audio src={staticFile(ALIGN.audio!)} trimBefore={Math.round(c.from * FPS)} />
        </Sequence>
      ))}
    <Series>
      {SCENES4.map(([id, Scene]) => (
        <Series.Sequence key={id} durationInFrames={TL[id].duration} name={id}>
          <Scene />
        </Series.Sequence>
      ))}
    </Series>
  </>
);

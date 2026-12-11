import { continueRender, delayRender, staticFile } from "remotion";

// Oyundaki fontlar (Assets/_Project/Fonts'tan kopya, OFL). Render başlamadan önce yüklenir.
const faces: [string, string, string][] = [
  ["LuckiestGuy", "fonts/LuckiestGuy-Regular.ttf", "400"],
  ["Nunito", "fonts/Nunito-Regular.ttf", "400"],
  ["Nunito", "fonts/Nunito-Bold.ttf", "700"],
];

let started = false;

export const loadFonts = () => {
  if (started) return;
  started = true;
  const handle = delayRender("fonts");
  Promise.all(
    faces.map(([family, file, weight]) => {
      const face = new FontFace(family, `url(${staticFile(file)})`, { weight });
      return face.load().then((f) => document.fonts.add(f));
    }),
  )
    .then(() => continueRender(handle))
    .catch((err) => {
      console.error(err);
      continueRender(handle);
    });
};

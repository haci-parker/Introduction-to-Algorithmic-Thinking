// Sesi Whisper ile yazıya döker: raw/<ad>.words.json (kelime + başlangıç/bitiş saniyesi).
// Kullanım: node tools/transcribe.mjs Bolum1
import { transcribe, toCaptions } from "@remotion/install-whisper-cpp";
import { homedir } from "node:os";
import { join } from "node:path";
import { writeFileSync } from "node:fs";
const name = process.argv[2] ?? "Bolum1";
const dir = join(homedir(), ".cache/bant-ustasi/whisper");
const out = await transcribe({
  inputPath: join(process.cwd(), `raw/${name}-16k.wav`),
  whisperPath: dir,
  whisperCppVersion: "1.5.5",
  model: "small",
  language: "tr",
  tokenLevelTimestamps: true,
  printOutput: false,
});
const { captions } = toCaptions({ whisperCppOutput: out });
// Whisper parça parça (token) verir; boşlukla başlayan parça yeni kelimedir.
const words = [];
for (const c of captions) {
  const t = c.text;
  if (!t.trim()) continue;
  if (words.length === 0 || t.startsWith(" ")) words.push({ w: t.trim(), s: c.startMs / 1000, e: c.endMs / 1000 });
  else { const last = words[words.length - 1]; last.w += t; last.e = c.endMs / 1000; }
}
writeFileSync(`raw/${name}.words.json`, JSON.stringify(words, null, 1));
console.log(words.length, "kelime");
console.log(words.map((x) => `${x.s.toFixed(1)} ${x.w}`).join(" | "));

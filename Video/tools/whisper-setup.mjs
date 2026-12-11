// Whisper'ı (whisper.cpp) ve small modelini ~/.cache/bant-ustasi/whisper altına kurar.
import { installWhisperCpp, downloadWhisperModel } from "@remotion/install-whisper-cpp";
import { homedir } from "node:os";
import { join } from "node:path";
const dir = join(homedir(), ".cache/bant-ustasi/whisper");
await installWhisperCpp({ to: dir, version: "1.5.5" });
await downloadWhisperModel({ model: "small", folder: dir });
console.log("hazır:", dir);

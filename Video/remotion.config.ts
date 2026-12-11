import { Config } from "@remotion/cli/config";
import { existsSync } from "node:fs";
import { homedir } from "node:os";
import { join } from "node:path";

Config.setVideoImageFormat("jpeg");
Config.setOverwriteOutput(true);

// Remotion'un tarayıcısı proje yolundaki boşluk/parantez yüzünden kendi dosyalarını bulamıyor
// ("icudtl.dat not found in bundle"). Boşluksuz bir yola kopyalanmış tarayıcı varsa onu kullan.
// Kopyalamak için: npm run browser
const chrome = join(homedir(), ".cache/bant-ustasi/chrome/chrome-headless-shell");
if (existsSync(chrome)) Config.setBrowserExecutable(chrome);

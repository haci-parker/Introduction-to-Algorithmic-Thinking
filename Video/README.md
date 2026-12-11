# Bant Ustası · Bölüm videoları (Remotion)

Videolar kodla üretilir. Metin `Docs/Videos/BolumN.md` içinde; seslendirme ElevenLabs'te Berkay'ın sesiyle yapılır.

## Kurulum (bir kez)
```bash
npm install
npm run browser   # Remotion'un tarayıcısını boşluksuz bir yola (~/.cache/bant-ustasi) kopyalar
```
Proje yolundaki boşluk ve parantez yüzünden Remotion'un kendi tarayıcısı açılmıyor ("icudtl.dat not found"). `remotion.config.ts`, kopyalanmış tarayıcıyı kendiliğinden kullanır.

## Çalışma
```bash
npm run studio                                   # tarayıcıda canlı önizleme
npx remotion render src/index.ts B1-06 out/B1-06.mp4
npx remotion still src/index.ts B1-06 out/b06.jpg --frame=600
```

## Sesle birleştirme (tek ses dosyası)
1. Seslendirme metni: `Docs/Videos/Bolum1_seslendirme.txt` → ElevenLabs → `public/audio/Bolum1.mp3`.
2. Whisper ile kelime zamanları çıkarılır, cümlelerle eşleştirilip `public/audio/Bolum1.align.json`'a yazılır:
   `{ "audio": "audio/Bolum1.mp3", "duration": 221.4, "sentences": { "B1-02/soru1": [24.1, 25.3], ... } }`
3. `Bolum1` render edilir: her sahne sesin kendi cümlesinin başladığı yerde başlar (`applyAlign`, `src/timeline.ts`).
`audio: null` iken (şu anki hâli) süreler metin uzunluğundan tahmin edilir ve video sessizdir.

## Yapı
- `src/script/bolum1.ts`: seslendirme metni, cümle cümle. **`Docs/Videos/Bolum1.md` ile aynı kalmalı.**
- `src/timeline.ts`: animasyonlar saniyeye değil cümleye bağlı (`tl.at("oval1", 0.2)`). Ses yokken süreler metin uzunluğundan tahmin edilir; ses gelince cümle başlangıçları (`times`) Whisper'dan doldurulur, animasyonlar kendiliğinden kayar.
- `src/scenes/`: her video parçası bir sahne (B1-02, B1-06…).
- `src/components/`: ortak parçalar (altyazı, Defne balonu, akış şeması şekilleri, mutfak çizimleri).
- `public/fonts/`: oyundaki fontlar (OFL). `public/audio/`: ses dosyaları (`B1-02.mp3`…).

## Kurallar
- Renkler oyunla aynı (`src/theme.ts`); kırmızı/yeşil/mavi baskın kullanılmaz.
- Başlık fontu (Luckiest Guy) küçük "i"yi noktasız çizer: başlıklarda `upper("…")` kullan.
- Altyazı tam cümle, kısa ve okunabilir.

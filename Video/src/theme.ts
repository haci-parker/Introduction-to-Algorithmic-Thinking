// Oyunla aynı görsel dil: renkler TaskScreen.uss ve VisualDirection.md'den.
// Kural: kırmızı / yeşil / mavi oyunda veri; burada baskın kullanılmaz.

export const FPS = 30;
export const WIDTH = 1920;
export const HEIGHT = 1080;

export const C = {
  bg: "#F3E6CC", // sıcak bej arka plan
  paper: "#FDF6E4", // panel kâğıdı (rgba 253,246,228)
  paperEdge: "#D6BE96", // panel kenarı
  brown: "#966937", // akış şeması çizgisi ve oklar
  ink: "#3A2C20", // koyu metin
  inkSoft: "#6B5640",
  yellow: "#F2C14E", // başla / bitir (oyundaki terminal rengi)
  safety: "#FFC42E", // vurgu: çalışan blok
  sage: "#8FA98B", // makine boyası
  navy: "#2F4A6B", // makine boyası
  wood: "#E3B980",
  woodDark: "#B98A52",
  peach: "#F6D2B0", // paralelkenar (girdi / çıktı)
  lilac: "#DCD3EE", // eşkenar dörtgen (karar)
  white: "#FFFFFF",
  defne: "#D9A21B", // Defne'nin hardal sarısı yer tutucusu
};

export const F = {
  title: "LuckiestGuy",
  body: "Nunito",
};

// Luckiest Guy yalnızca büyük harf çizer; küçük "i" noktasız "I" görünür.
// Başlıklar Türkçe kurala göre büyütülür: "tarifi" → "TARİFİ".
export const upper = (s: string) => s.toLocaleUpperCase("tr-TR");

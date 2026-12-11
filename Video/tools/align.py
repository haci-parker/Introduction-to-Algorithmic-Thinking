"""Metindeki cümleleri Whisper'ın kelime zamanlarıyla eşleştirir.

Girdi:  src/script/<ad>.json (cümleler), raw/<ad>.words.json (Whisper kelimeleri)
Çıktı:  public/audio/<Ad>.align.json  { audio, duration, sentences: { "B1-02/soru1": [başlangıç, bitiş] } }

Kullanım: python3 tools/align.py bolum1 Bolum1 246.67
"""
import difflib
import json
import re
import sys

script_name, audio_name, duration = sys.argv[1], sys.argv[2], float(sys.argv[3])

TR = str.maketrans({"İ": "i", "I": "ı"})
NUM = {"3": "üç"}


def norm(w: str) -> str:
    w = w.translate(TR).lower()
    w = NUM.get(w.strip(".,!?"), w)
    return re.sub(r"[^\wçğıöşü]", "", w)


segs = json.load(open(f"src/script/{script_name}.json", encoding="utf-8"))
words = json.load(open(f"raw/{audio_name}.words.json", encoding="utf-8"))

# Metnin kelimeleri, her biri hangi cümleye ait.
script = []  # (anahtar, kelime)
keys = []
for seg in segs:
    for sid, text in seg["sentences"]:
        key = f"{seg['id']}/{sid}"
        keys.append(key)
        for w in text.split():
            n = norm(w)
            if n:
                script.append((key, n))

a = [n for _, n in script]
b = [norm(w["w"]) for w in words]
match = {}  # metin kelime indeksi -> whisper kelime indeksi
sm = difflib.SequenceMatcher(a=a, b=b, autojunk=False)
for blk in sm.get_matching_blocks():
    for k in range(blk.size):
        match[blk.a + k] = blk.b + k
# Eşleşmeyen kelimeler (Whisper'ın yanlış duyduğu): aynı "replace" bloğunda sırayla eşle.
for tag, i1, i2, j1, j2 in sm.get_opcodes():
    if tag == "replace":
        for k in range(i2 - i1):
            j = j1 + min(k, j2 - j1 - 1)
            match.setdefault(i1 + k, j)

out = {}
missing = []
for key in keys:
    idx = [i for i, (k, _) in enumerate(script) if k == key]
    hits = [match[i] for i in idx if i in match]
    if not hits:
        missing.append(key)
        continue
    out[key] = [round(words[min(hits)]["s"], 2), round(words[max(hits)]["e"], 2)]

# Sıra bozulmasın: her cümle bir öncekinin bitişinden sonra başlasın.
prev = 0.0
for key in keys:
    if key in out:
        s, e = out[key]
        s = max(s, prev)
        out[key] = [s, max(e, s + 0.3)]
        prev = out[key][1]

if missing:
    print("EŞLEŞMEYEN CÜMLELER:", missing)
    sys.exit(1)

ratio = sum(1 for i in range(len(a)) if i in match) / len(a)
json.dump(
    {"audio": f"audio/{audio_name}.mp3", "duration": duration, "sentences": out},
    open(f"public/audio/{audio_name}.align.json", "w", encoding="utf-8"),
    ensure_ascii=False,
    indent=1,
)
print(f"{len(out)} cümle eşleşti, kelime eşleşme oranı %{ratio * 100:.0f}")

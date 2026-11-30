#!/bin/bash
# Unity'yi komut satırından (batchmode) çalıştırır. Unity Editor KAPALI olmalı.
# Kullanım:
#   Tools/unity.sh                       -> Task sahnesini + cozy görünümü kurar
#   Tools/unity.sh SinifAdi.Metot        -> herhangi bir static editor metodunu çalıştırır
# Log: Logs/batch.log
set -euo pipefail
cd "$(dirname "$0")/.."
VERSION=$(grep m_EditorVersion: ProjectSettings/ProjectVersion.txt | awk '{print $2}')
UNITY="/Applications/Unity/Hub/Editor/$VERSION/Unity.app/Contents/MacOS/Unity"
METHOD="${1:-BatchRunner.BuildAll}"

if pgrep -f "Unity.app/Contents/MacOS/Unity -projectpath $(pwd)" >/dev/null; then
  echo "Unity bu projeyle açık. Önce Unity'yi kapat (proje kilitli)." >&2
  exit 2
fi

mkdir -p Logs
echo "Çalışıyor: $METHOD (Unity $VERSION)"
if "$UNITY" -batchmode -quit -nographics -projectPath "$(pwd)" -executeMethod "$METHOD" -logFile Logs/batch.log; then
  echo "Tamam."; grep -E "^(Task sahnesi|Cozy)" Logs/batch.log || true
else
  code=$?
  echo "HATA (çıkış kodu $code). Derleme/çalışma hataları:" >&2
  grep -E "error CS|Exception|Error" Logs/batch.log | head -30 >&2
  exit $code
fi

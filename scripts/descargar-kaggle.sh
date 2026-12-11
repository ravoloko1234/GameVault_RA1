#!/usr/bin/env bash
set -euo pipefail

ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
DATA="$ROOT/data"
mkdir -p "$DATA"

if ! command -v kaggle >/dev/null 2>&1; then
  echo "Kaggle CLI no encontrado. Instala con: python -m pip install --user kaggle" >&2
  exit 1
fi

if [[ ! -f "$HOME/.kaggle/kaggle.json" && -z "${KAGGLE_API_TOKEN:-}" && ( -z "${KAGGLE_USERNAME:-}" || -z "${KAGGLE_KEY:-}" ) ]]; then
  echo "Configura primero tus credenciales de Kaggle en ~/.kaggle/kaggle.json o mediante variables de entorno." >&2
  exit 1
fi

kaggle datasets download -d gregorut/videogamesales --path "$DATA" --unzip --force
CSV="$DATA/vgsales.csv"
[[ -f "$CSV" ]] || { echo "No se encuentra $CSV tras la descarga." >&2; exit 1; }
python - "$CSV" <<'PY'
import csv, sys
path = sys.argv[1]
required = {"Rank", "Name", "Platform", "Year", "Genre", "Publisher", "NA_Sales", "EU_Sales", "JP_Sales", "Other_Sales", "Global_Sales"}
with open(path, newline="", encoding="utf-8-sig") as f:
    reader = csv.DictReader(f)
    missing = required - set(reader.fieldnames or [])
    if missing:
        raise SystemExit(f"Faltan columnas requeridas: {sorted(missing)}")
    count = sum(1 for _ in reader)
if count < 10_000:
    raise SystemExit(f"Solo se encontraron {count} registros; no parece el dataset completo.")
print(f"Dataset descargado y validado: {count} registros en {path}")
PY

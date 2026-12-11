# Dataset de referencia: Video Game Sales (Kaggle)

- **Dataset original de Kaggle:** https://www.kaggle.com/datasets/gregorut/videogamesales
- **Autor indicado en la publicación original:** usuario `gregorut` (ficha Kaggle: `gregorut/videogamesales`).
- **Nombre del fichero principal:** `vgsales.csv`.
- **Campos principales:** `Rank`, `Name`, `Platform`, `Year`, `Genre`, `Publisher`, `NA_Sales`, `EU_Sales`, `JP_Sales`, `Other_Sales`, `Global_Sales`.
- **Unidad de ventas:** millones de unidades.
- **Referencia a un espejo del dataset:** https://huggingface.co/datasets/haoxianc/thedevastator_global-video-game-sales . La ficha del espejo identifica el conjunto como espejo de Kaggle, muestra aproximadamente 16,6 mil filas y declara licencia CC0 1.0 para ese espejo.

## Descarga del fichero completo

El repositorio incluye `scripts/descargar-kaggle.ps1` (Windows) y `scripts/descargar-kaggle.sh` (Linux/macOS). Ambos llaman a Kaggle CLI para descargar `gregorut/videogamesales`, descomprimir `vgsales.csv` dentro de `data/` y validar encabezados y volumen de filas. Kaggle requiere que el alumno inicie sesión, acepte los términos del dataset y configure sus credenciales personales de API. No se incluyen credenciales en el repositorio.

Ejemplo en Windows:

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\descargar-kaggle.ps1
```

El fichero completo descargado debe quedar en `data/vgsales.csv`. El guion informa si hay menos de 10.000 registros o faltan columnas del conjunto esperado.

## Fichero de muestra incluido

`vgsales_sample.csv` contiene 40 filas de muestra que reproducen las primeras filas visibles del conjunto. Sirve para comprobar el importador, pero **no es el dataset completo**. La descarga completa se realiza con el script anterior, usando la cuenta Kaggle del alumno.

Conserva en la entrega la atribución, URL y la licencia que figure en la copia exacta que descargues. No presupongas que los términos del espejo se aplican automáticamente a cualquier redistribución del fichero original.

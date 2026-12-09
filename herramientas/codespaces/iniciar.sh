#!/bin/bash
# Arranca el aplicativo dentro de GitHub Codespaces: espera a SQL Server, aplica migraciones y semilla, y deja la app en el puerto 5080.
cd "$(dirname "$0")/../.."
registro=/tmp/aplicativo.log
echo "== Inicializando la base de datos" | tee "$registro"
for i in $(seq 1 30); do
  dotnet run --project src/INS.AccidenteOfidico.Web -- --inicializar-bd >> "$registro" 2>&1 && break
  echo "SQL Server todavía no responde; reintento ($i)" | tee -a "$registro"
  sleep 5
done
echo "== Aplicativo en el puerto 5080 (registro en $registro)" | tee -a "$registro"
# setsid: el proceso sobrevive al terminar postStartCommand (Codespaces cierra su grupo de procesos).
setsid nohup dotnet run --no-build --project src/INS.AccidenteOfidico.Web >> "$registro" 2>&1 < /dev/null &

#!/bin/bash
# Levanta el aplicativo en un Mac para verlo en el navegador.
# Uso: doble clic en este archivo (o ./herramientas/local/iniciar-mac.command en la Terminal).
# Requisitos: SDK de .NET 10 y Docker Desktop (con Rosetta activado en Mac con chip Apple).
# Lo que hace: trae los últimos cambios de la rama, arranca SQL Server en Docker,
# aplica migraciones y semilla, y abre http://localhost:5080. Ctrl+C detiene el aplicativo;
# la base queda en el contenedor ins-ofidico-sql para la próxima vez.
set -euo pipefail
cd "$(dirname "$0")/../.."

PUERTO=5080
CONTENEDOR=ins-ofidico-sql
CLAVE='Local_Ofidico_2026!'
PUERTO_SQL=14333

paso() { printf '\n== %s\n' "$1"; }

paso "Actualizando el código"
git pull --ff-only || echo "No se pudo actualizar; sigo con la versión que hay en el equipo."

paso "Revisando .NET 10"
if ! command -v dotnet >/dev/null 2>&1 || ! dotnet --list-sdks | grep -q '^10\.'; then
  echo "Falta el SDK de .NET 10. Instálalo y vuelve a abrir este archivo."
  open "https://dotnet.microsoft.com/download/dotnet/10.0"
  exit 1
fi

paso "Revisando Docker"
if ! command -v docker >/dev/null 2>&1; then
  echo "Falta Docker Desktop. Instálalo y vuelve a abrir este archivo."
  open "https://www.docker.com/products/docker-desktop/"
  exit 1
fi
if ! docker info >/dev/null 2>&1; then
  open -a Docker
  printf 'Esperando a que Docker arranque'
  for _ in $(seq 1 60); do docker info >/dev/null 2>&1 && break; printf '.'; sleep 2; done
  echo
  docker info >/dev/null 2>&1 || { echo "Docker no arrancó."; exit 1; }
fi

paso "Arrancando SQL Server"
if docker ps -a --format '{{.Names}}' | grep -qx "$CONTENEDOR"; then
  docker start "$CONTENEDOR" >/dev/null
else
  docker run -d --name "$CONTENEDOR" --platform linux/amd64 \
    -e ACCEPT_EULA=Y -e MSSQL_SA_PASSWORD="$CLAVE" \
    -p "$PUERTO_SQL":1433 mcr.microsoft.com/mssql/server:2022-latest >/dev/null
fi
printf 'Esperando a SQL Server'
for _ in $(seq 1 60); do
  docker exec "$CONTENEDOR" /opt/mssql-tools18/bin/sqlcmd -C -S localhost -U sa -P "$CLAVE" -Q 'SELECT 1' >/dev/null 2>&1 && break
  printf '.'; sleep 2
done
echo

export ConnectionStrings__Aplicativo="Server=localhost,$PUERTO_SQL;Database=AccidenteOfidico;User Id=sa;Password=$CLAVE;TrustServerCertificate=True"
export ASPNETCORE_ENVIRONMENT=Development

paso "Aplicando migraciones y semilla"
dotnet run --project src/INS.AccidenteOfidico.Web -- --inicializar-bd

paso "Abriendo http://localhost:$PUERTO (Ctrl+C para detener)"
(sleep 10; open "http://localhost:$PUERTO") &
dotnet run --project src/INS.AccidenteOfidico.Web --no-build --urls "http://localhost:$PUERTO"

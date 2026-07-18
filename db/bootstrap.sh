#!/usr/bin/env bash
# Reconstruye la base SALUD de cero: schemas -> migraciones EF -> capa fisica (SQL).
# Uso:  PGPASSWORD=xxx ./db/bootstrap.sh [host] [port] [user] [database]
# Requiere: psql y dotnet en el PATH (+ .NET SDK 8 y dotnet-ef). PostGIS (060) es opcional.
set -euo pipefail

DBHOST="${1:-localhost}"; PORT="${2:-5432}"; USER="${3:-postgres}"; DB="${4:-salud}"
DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"     # carpeta db/
ROOT="$(dirname "$DIR")"                                 # carpeta salud-backend
MIG="$DIR/migrations"
PSQL=(psql -h "$DBHOST" -p "$PORT" -U "$USER")

run() { "${PSQL[@]}" -d "$1" -v ON_ERROR_STOP=1 "${@:2}"; }

echo "==> 1. Crear base '$DB' (si no existe)"
if [ -z "$("${PSQL[@]}" -d postgres -tAc "SELECT 1 FROM pg_database WHERE datname='$DB';")" ]; then
  run postgres -c "CREATE DATABASE $DB;"
else echo "   ya existe"; fi

echo "==> 2. Schemas + extensiones base (000)"
run "$DB" -f "$MIG/000_create_schemas.sql"

echo "==> 3. Migraciones EF (tablas, PK, FKs)"
export SALUD_DB="Host=$DBHOST;Port=$PORT;Database=$DB;Username=$USER;Password=${PGPASSWORD:-}"
dotnet ef database update -p "$ROOT/src/Salud.Infrastructure" -s "$ROOT/src/Salud.Infrastructure"

echo "==> 4. Capa fisica (SQL)"
for s in 019_app_role.sql 020_rls_policies.sql 030_polymorphic.sql 040_valuex.sql 050_partitioning.sql; do
  echo "   $s"; run "$DB" -q -f "$MIG/$s"
done
if [ -n "$("${PSQL[@]}" -d "$DB" -tAc "SELECT 1 FROM pg_available_extensions WHERE name='postgis';")" ]; then
  echo "   060_postgis.sql"; run "$DB" -q -f "$MIG/060_postgis.sql"
else
  echo "   060_postgis.sql SALTEADO (PostGIS no instalado). Instalar y correr manualmente."
fi
echo "   070_hardening_constraints.sql"; run "$DB" -q -f "$MIG/070_hardening_constraints.sql"

echo "==> LISTO. Base '$DB' reconstruida."
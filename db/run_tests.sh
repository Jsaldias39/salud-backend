#!/usr/bin/env bash
# Corre todas las pruebas de la capa fisica (db/tests/*.sql) como superusuario.
# Uso:  PGPASSWORD=xxx ./db/run_tests.sh [host] [port] [user] [database]
set -euo pipefail
DBHOST="${1:-localhost}"; PORT="${2:-5432}"; USER="${3:-postgres}"; DB="${4:-salud}"
DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
for t in "$DIR"/tests/*.sql; do
  echo; echo "===== $(basename "$t") ====="
  psql -h "$DBHOST" -p "$PORT" -U "$USER" -d "$DB" -f "$t"
done
echo; echo "Nota: los INSERT 'DEBE fallar' muestran ERROR a proposito (el constraint los rechazo)."
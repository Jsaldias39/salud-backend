# Pruebas de la capa física (SQL)

Cada archivo prueba un control físico contra la base **ya construida** (ver `../../db/migrations/README.md`
o el bootstrap). Todos corren en una **transacción con `ROLLBACK`**: no dejan datos.

| Archivo | Prueba | Requiere |
|---|---|---|
| `01_rls_isolation.sql` | RLS por tenant (aísla A/B, default-deny) | rol `salud_app` (019) + policies (020) |
| `02_polymorphic.sql` | Polimórficos REC 3.1 (value_set, huérfano, barrido) | 030 |
| `03_valuex.sql` | Exclusividad `value[x]` REC 3.4 | 040 |
| `04_partitioning.sql` | Particionado mensual + retención | 050 |
| `05_postgis_radar.sql` | Radar 5 km (`ST_DWithin`) | PostGIS + 060 |
| `06_hardening.sql` | UNIQUE/CHECK/inmutabilidad HARDENING | 070 |

> **Ejecutar como superusuario** (`postgres`): varios usan `session_replication_role = replica` para
> sembrar datos de prueba sin satisfacer FKs (solo dentro de la transacción que se revierte).

## Correr una prueba
```bash
psql -h localhost -p 5739 -U postgres -d salud -f db/tests/01_rls_isolation.sql
```

## Correr todas
```bash
# Linux/Mac
./db/run_tests.sh
```
```powershell
# Windows
./db/run_tests.ps1
```

Qué esperar: los INSERT marcados "DEBE fallar" muestran un `ERROR` (es el resultado correcto — el
constraint/trigger rechazó); los conteos deben dar los valores indicados en cada `\echo`.
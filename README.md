# SALUD — backend (.NET + EF Core + PostgreSQL)

Capa de **datos** del ecosistema SALUD: el esquema relacional completo del modelo v3.3.3 (38 schemas /
587 entidades) materializado en PostgreSQL, más su mapeo en **.NET 8 + EF Core 8 + Npgsql**.

> **Estado:** la base de datos y su capa de acceso están **completas y probadas**. Falta la capa de
> aplicación (lógica de negocio, API, auth, frontend). Ver **[`ESTADO/ESTADO_DEL_PROYECTO.md`](ESTADO/ESTADO_DEL_PROYECTO.md)**.
>
> **Regla de oro:** *no inventar* — el PlantUML del modelo manda. Todo lo generado es función determinista
> del modelo; lo que el modelo no define queda marcado como decisión abierta, no se inventa.

---

## Prerrequisitos

| Herramienta | Para qué |
|---|---|
| **PostgreSQL 15+** (probado en 17.6) | la base de datos |
| **.NET SDK 8** + `dotnet-ef` (`dotnet tool install --global dotnet-ef`) | build y migraciones |
| **PostGIS** (opcional) | radar geoespacial de 5 km (`060_postgis.sql`). Sin él, ese script se saltea. |
| **Python 3.11+** (opcional) | solo si se **regenera** el código desde el modelo |
| `psql` en el PATH | correr los scripts SQL y las pruebas |

---

## Puesta en marcha (clonar → construir la base)

Un solo comando reconstruye la base entera (crea la BD → schemas → migraciones EF → capa física):

```powershell
# Windows
./db/bootstrap.ps1 -Port 5432 -User postgres -Password '<pass>' -Database salud
```
```bash
# Linux / Mac
PGPASSWORD='<pass>' ./db/bootstrap.sh localhost 5432 postgres salud
```

Esto deja la BD con: 570+ tablas, 3295 FKs, RLS por tenant, polimórficos, `value[x]`, particiones,
PostGIS (si está) y los constraints HARDENING. (Detalle y orden manual en
[`db/migrations/README.md`](db/migrations/README.md).)

> La app en runtime debe conectar como el rol **`salud_app`** (no superusuario) para que la RLS aplique;
> las migraciones/DDL usan el superusuario.

---

## Revisar y probar

```powershell
# Corre las 6 pruebas de la capa física (RLS, polimórficos, value[x], particiones, radar, HARDENING)
./db/run_tests.ps1 -Port 5432 -User postgres -Password '<pass>' -Database salud
```
Cada prueba corre en una transacción con `ROLLBACK` (no deja datos). Los INSERT marcados "DEBE fallar"
muestran un `ERROR` a propósito (el constraint los rechazó). Ver [`db/tests/README.md`](db/tests/README.md).

**Reportes para revisar el estado:**
- [`docs/MAPPING_REPORT.md`](docs/MAPPING_REPORT.md) — cobertura del mapeo modelo→EF.
- [`docs/RELATIONS_REPORT.md`](docs/RELATIONS_REPORT.md) — FKs cableadas y las que quedan `TODO`.
- [`docs/OPEN_PHYSICAL_DECISIONS.md`](docs/OPEN_PHYSICAL_DECISIONS.md) — **todo lo pendiente / decisiones del equipo**.

---

## Estructura

```
salud-backend/
├─ Salud.sln
├─ ESTADO/ESTADO_DEL_PROYECTO.md    # handoff: qué se hizo y qué falta
├─ src/
│  ├─ Salud.Domain/                 # entidades POCO (auto-generadas), sin dependencia de EF
│  └─ Salud.Infrastructure/         # SaludDbContext, factory, Configurations/, Interceptors/, Migrations/
├─ db/
│  ├─ bootstrap.ps1 / .sh           # reconstruir la base de cero
│  ├─ run_tests.ps1 / .sh           # correr las pruebas
│  ├─ migrations/                   # scripts SQL de la capa física (000, 019–070) + README
│  └─ tests/                        # pruebas SQL (transacción + ROLLBACK)
├─ docs/                            # reportes (mapeo, relaciones, decisiones abiertas)
└─ tools/                           # generadores Python (generate.py, gen_rls.py, gen_polymorphic.py, gen_valuex.py)
```

---

## Cómo continuar

- **Rebuild de la base:** con `db/bootstrap.*` (arriba). **No** necesitás el modelo ni los generadores para
  esto — las migraciones EF y los scripts SQL bastan.
- **Regenerar el código desde el modelo** (solo si cambia el modelo v3.3.3): requiere la carpeta hermana
  `salud-backend-context/` y `python tools/generate.py` (+ `gen_rls.py`, `gen_polymorphic.py`, `gen_valuex.py`).
  Los archivos `*.cs` bajo `Schemas/` y `Configurations/` son **auto-generados** — no editarlos a mano.
- **Lo pendiente** (data de value_sets, `TODO(FK)`, ops, y las capas de aplicación) está en
  [`ESTADO/ESTADO_DEL_PROYECTO.md`](ESTADO/ESTADO_DEL_PROYECTO.md) y `docs/OPEN_PHYSICAL_DECISIONS.md`.

## Migraciones EF (orden)
`InitialModel` → `AddRelationships` → `RuleBasedFks` → `ExcludePartitionedTables` → `NameBasedFks`.
Scripts SQL físicos (después de EF): `019, 020, 030, 040, 050, 060, 070` (y `000` antes de EF).
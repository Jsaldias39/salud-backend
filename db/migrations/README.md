# Migraciones — SALUD backend

Orden de aplicación:

1. **`000_create_schemas.sql`** — crea los 38 schemas + extensiones base. Se corre **antes** de EF.
2. **Migración inicial de EF Core** — genera tablas, columnas, PK y tipos desde las configuraciones
   Fluent (`src/Salud.Infrastructure/Configurations/`). Requiere el .NET SDK instalado:

   ```bash
   dotnet tool install --global dotnet-ef
   export SALUD_DB="Host=localhost;Port=5432;Database=salud;Username=salud;Password=salud"
   dotnet ef migrations add InitialModel -p src/Salud.Infrastructure -s src/Salud.Infrastructure
   dotnet ef database update  -p src/Salud.Infrastructure -s src/Salud.Infrastructure
   ```

3. **`019_app_role.sql`** — crea el rol de aplicación `salud_app` (NO superusuario) + grants. Necesario
   para que la RLS tenga efecto (los superusuarios la ignoran).
4. **`020_rls_policies.sql`** — RLS por tenant en las 99 tablas tenant-scoped (`ENABLE`+`FORCE`+policy
   `tenant_isolation`). Generado por `tools/gen_rls.py`. **Aplicado y probado.**
5. **`030_polymorphic.sql`** — REC 3.1: CHECK de consistencia `id⇒type` en los 42 pares polimórficos +
   mecanismo (mapa de destinos + trigger genérico + barrido de huérfanos) en `system_ops`. **Aplicado y
   probado.** Activar la validación referencial por par = registrar destinos + crear trigger (§4 del script).
6. **`040_valuex.sql`** — REC 3.4: `CHECK (num_nonnulls(<slots>) <= 1)` en 5 tablas value[x] (a lo sumo una
   columna de valor poblada). **Aplicado y probado.**
7. **`050_partitioning.sql`** — HARDENING: reconstruye `platform_ops.health_check_runs` y
   `telemetry.web_vitals` como `PARTITION BY RANGE` mensual (PK compuesto, índices, CHECK, FKs recreadas) +
   funciones `create_time_partition` / `drop_time_partitions_before`. **Aplicado y probado.** Estas tablas
   están `ExcludeFromMigrations` en EF. Scheduling (pg_cron) = ops TODO.
8. **`060_postgis.sql`** — REC 3.5 / CU-20: extensión PostGIS + columna `geog geography(Point,4326)` generada
   + GiST en 6 tablas con coordenadas + `geo.branches_within_radius()` (radar 5 km, `ST_DWithin`). **Aplicado
   y probado.** Requiere PostGIS instalado (bundle OSGeo pg17, ya hecho: 3.6.2).
9. **`070_hardening_constraints.sql`** — UNIQUE/CHECK/inmutabilidad exactos de las notas HARDENING
   (`component_tools`, `deployments`, `health_checks`, `artifacts`, `test_schedules`, `test_defects`).
   **Aplicado y probado.**
10. **`010_physical_hardening_TODO.sql`** — remanente residual (lo que aún es decisión del equipo: value_sets,
    retención). Plantillas y textos exactos del modelo, no inventado.

> **Migraciones EF** (por orden): `InitialModel`, `AddRelationships`, `RuleBasedFks`, `ExcludePartitionedTables`,
> `NameBasedFks`. **Scripts SQL** aplicados: `000, 019, 020, 030, 040, 050, 060, 070`.

> **Conexión de la app:** usar `salud_app` (RLS activa). Admin/migraciones: `postgres` (bypass RLS, ok
> para DDL). El `TenantRlsConnectionInterceptor` hace `SET app.tenant_id` por conexión.

## Qué genera EF y qué NO

| EF Core genera (desde las configs) | Queda como TODO físico (010_...) |
|---|---|
| Tablas, schemas, columnas, tipos | Índices finales, defaults |
| PK (incl. keyless views con `HasNoKey`) | RLS por tenant (políticas) |
| `row_version` como token de concurrencia | Guardas append-only a nivel BD (REVOKE/trigger) |
| Nombres snake_case | Particionado + retención de append-only |
| — (FKs **no** cableadas, ver abajo) | CHECK+trigger de polimórficos (REC 3.1) |
|  | `value[x]` exclusivity (REC 3.4) |
|  | PostGIS / radar 5 km (REC 3.5) |

## FKs / relaciones — pendiente deliberado

Las columnas FK (`*_id`, `*_concept_id`) se generan como escalares. Las **relaciones** (navigation
properties + `HasOne/WithMany` + `ON DELETE`) **no** se cablean en este primer pase: sus cardinalidades
están en las tablas "Relaciones locales del diagrama" del modelo y se configuran en un segundo pase
deliberado para no inventar targets. Ver `docs/OPEN_PHYSICAL_DECISIONS.md`.
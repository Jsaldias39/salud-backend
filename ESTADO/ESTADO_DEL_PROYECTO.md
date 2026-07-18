# SALUD — Estado del proyecto (backend / base de datos)

> **Fecha:** 2026-07-18 · **Alcance de este documento:** qué se construyó, cómo quedó, qué falta.
> Es la fundación de **datos** (base de datos PostgreSQL + capa de acceso .NET/EF Core). **No** incluye
> aún lógica de negocio, API ni frontend.
>
> 👉 **¿Recién clonaste el repo?** Empezá por **[`COMO_EMPEZAR.md`](COMO_EMPEZAR.md)** (prerrequisitos +
> reconstruir la base + probar, paso a paso).

---

## 1. Resumen en una línea

Se generó —de forma **determinista y fiel al modelo v3.3.3** (regla de oro: *no inventar*)— el esquema
completo en PostgreSQL (587 entidades / 38 schemas), su mapeo en .NET 8 + EF Core 8, y **toda la capa
física** (FKs, RLS, integridad de polimórficos, `value[x]`, particionado, PostGIS, constraints HARDENING).
Todo **aplicado y probado** contra la base `salud`.

---

## 2. Qué es cada cosa

| Artefacto | Qué es |
|---|---|
| **Base de datos `salud`** | PostgreSQL 17.6 en `localhost:5739`. El esquema físico real (tablas, FKs, RLS, triggers, particiones, PostGIS). |
| **`src/Salud.Domain`** | Entidades POCO (auto-generadas), sin dependencia de EF. 1 archivo por schema. |
| **`src/Salud.Infrastructure`** | `SaludDbContext`, factory, 587 configuraciones EF, interceptores, migraciones. |
| **`db/migrations/*.sql`** | Capa física en SQL crudo (lo que EF no gestiona: RLS, polimórficos, particiones, PostGIS…). |
| **`db/bootstrap.ps1` / `.sh`** | Reconstruye la base de cero con un comando (crear BD → schemas → migraciones EF → capa física). |
| **`db/tests/` + `db/run_tests.*`** | Pruebas SQL de la capa física (transacción + `ROLLBACK`). |
| **`tools/*.py`** | Generadores deterministas que leen el modelo v3.3.3 y emiten el código/DDL. |
| **`docs/`** | Reportes: mapeo, relaciones, y **decisiones abiertas**. |

---

## 3. Estado por componente

### ✅ HECHO y verificado contra la base

| Componente | Detalle | Prueba |
|---|---|---|
| **Esquema lógico** | 587 entidades → **570 tablas + 17 vistas** en **38 schemas**. 0 tipos sin mapear. | Conteos = §5 del modelo ✅ |
| **FKs** | **3295** cableadas (`ON DELETE Restrict`, sin navigation properties). 3 pases: relaciones (411) + rule-based §2 (2247) + por nombre (601). | Verificado en la base ✅ |
| **Auditoría / concurrencia** | Bloque `created/updated_at`, `*_by_user_id`, `row_version` como token de concurrencia. | En el modelo EF ✅ |
| **Append-only** (`<<LOG>>`) | 53 tablas marcadas; guarda de app (`AppendOnlyGuardInterceptor`). | — |
| **RLS por tenant** | **99 tablas** con `ENABLE`+`FORCE` + policy `tenant_isolation`. Rol `salud_app` (no superusuario). | Aislamiento A/B/otro probado ✅ |
| **Polimórficos (REC 3.1)** | CHECK `id⇒type` en 42 pares + mecanismo (mapa de destinos + trigger + barrido de huérfanos). | value_set / huérfano / válido probados ✅ |
| **`value[x]` (REC 3.4)** | CHECK de exclusividad (`num_nonnulls(...) <= 1`) en 5 tablas. | 0/1/2 valores probado ✅ |
| **Particiones + retención** | `platform_ops.health_check_runs` y `telemetry.web_vitals`: `PARTITION BY` mensual + funciones crear/retener. | routing / CHECK / retención probados ✅ |
| **PostGIS (REC 3.5)** | PostGIS 3.6.2; columna `geog` generada + GiST en 6 tablas; radar 5 km (`ST_DWithin`). | radar La Paz probado ✅ |
| **HARDENING (UNIQUE/CHECK)** | Constraints exactos de las notas + trigger de inmutabilidad de `artifacts`. | umbrales / partial-unique / inmutabilidad probados ✅ |
| **Build .NET** | `dotnet build` 0 errores; 5 migraciones EF válidas. | ✅ |

### ⏳ PENDIENTE — es DATA o decisión del equipo (no implementación bloqueada)

| Pendiente | Por qué no se hizo |
|---|---|
| **Poblar los value_sets** (destinos de polimórficos, match `value[x]`↔tipo, restringir cada `*_concept_id`) | Es **data de dominio** (códigos/conceptos médicos) que el modelo NO enumera. Cargarla = inventar. El **mecanismo** ya está y probado. |
| **~135 `TODO(FK)` residuales** | Ambigüedad genuina: `file_id` (4 tablas), `encounter_id` (2), auto-refs (`replaced_by_id`), muchos-a-muchos. Adivinar el destino = inventar. |
| **Scheduling de particiones/retención** | Requiere instalar **pg_cron** (otra extensión). Las funciones ya existen; falta agendarlas. |
| **`ON DELETE`/`ON UPDATE` real por FK** | Hoy todas `Restrict` (default inerte). La acción referencial es decisión §11. |
| **Poda de índices de FK de auditoría** | EF crea 1 índice por FK; los de `created_by/updated_by_user_id` son de bajo valor → tuning §11. |
| **Ventana de retención** | Por `telemetry.tracking_purpose_definitions` + políticas de auditoría (equipo). |

### 🚧 NO EMPEZADO — las capas de aplicación (el siguiente gran bloque)

- **Lógica de negocio / dominio** — los **23 casos de uso** (CU-01…CU-23): p.ej. reserva con lock Redis
  (CU-10), ledger de partida doble (CU-17), dictamen de cobertura (CU-06), etc.
- **API** — endpoints REST, DTOs, validación, versionado.
- **Auth en runtime** — JWT, MFA, RBAC (matriz de actores), y el `ITenantContext` que alimenta la RLS.
- **Integraciones** — Redis (caché/locks), AWS S3, SIAT (facturación), notificaciones (Push/WhatsApp).
- **Frontend** — portales Angular.

---

## 4. Cómo se construyó (para regenerar / entender)

1. **Generadores** (leen el modelo v3.3.3, emiten código/DDL — deterministas, sin inventar):
   - `tools/generate.py` → entidades + configuraciones EF + `SaludDbContext` + reporte de relaciones.
   - `tools/gen_rls.py` → `019_app_role.sql` + `020_rls_policies.sql`.
   - `tools/gen_polymorphic.py` → `030_polymorphic.sql`.
   - `tools/gen_valuex.py` → `040_valuex.sql`.
2. **Orden de aplicación** (ver `db/migrations/README.md`):
   - `000_create_schemas.sql` (antes de EF) → migraciones EF → scripts físicos `019/020/030/040/050/060/070`.
3. **Migraciones EF** (en orden): `InitialModel` → `AddRelationships` → `RuleBasedFks` →
   `ExcludePartitionedTables` → `NameBasedFks`.
4. **Scripts SQL aplicados**: `000, 019, 020, 030, 040, 050, 060, 070`.

---

## 5. Entorno y accesos (LOCAL / DEV)

> ⚠️ Credenciales de **desarrollo local**. Cambiar y usar un gestor de secretos en cualquier entorno
> compartido o productivo.

| Ítem | Valor |
|---|---|
| PostgreSQL | 17.6 · `localhost:5739` · base **`salud`** |
| Superusuario (DDL/migraciones) | `postgres` (contraseña del equipo) |
| Rol de aplicación (con RLS) | `salud_app` / `Salud_App_Dev_2026` — **no superusuario** |
| Extensiones | `pgcrypto`, `postgis` 3.6.2 |
| Herramientas | .NET SDK 8.0.423 · dotnet-ef 8.0.29 · Python 3.13 |

**Cadena de conexión para EF (migraciones):**
```
SALUD_DB=Host=localhost;Port=5739;Database=salud;Username=postgres;Password=<pass_postgres>
```
**La app en runtime** debe conectar como `salud_app` (para que la RLS aplique — los superusuarios la ignoran).

---

## 6. Comandos útiles

```powershell
# Reconstruir la base ENTERA de cero (recomendado) — ver COMO_EMPEZAR.md
./db/bootstrap.ps1 -Port 5739 -User postgres -Password '<pass>' -Database salud

# Correr las pruebas de la capa física
./db/run_tests.ps1 -Port 5739 -User postgres -Password '<pass>' -Database salud
```
```bash
# Solo la capa EF (si no se usa el bootstrap)
dotnet build Salud.sln
dotnet ef database update -p src/Salud.Infrastructure -s src/Salud.Infrastructure

# Regenerar código/DDL desde el modelo (solo si cambia el modelo; requiere salud-backend-context/)
python tools/generate.py
```

---

## 7. Dónde mirar cada cosa

| Quiero ver… | Archivo |
|---|---|
| **Cómo empezar al clonar** (setup paso a paso) | **`ESTADO/COMO_EMPEZAR.md`** |
| Cobertura del mapeo (conteos, tipos) | `docs/MAPPING_REPORT.md` |
| FKs cableadas y las que quedan TODO | `docs/RELATIONS_REPORT.md` |
| **Todo lo pendiente / decisiones abiertas** | `docs/OPEN_PHYSICAL_DECISIONS.md` |
| Orden y contenido de las migraciones/scripts | `db/migrations/README.md` |
| Qué prueba cada test SQL | `db/tests/README.md` |
| Reglas del proyecto (no inventar, convenciones) | `../salud-backend-context/.agents/rules/modelo-salud.md` |

---

## 8. Recomendación de próximos pasos

1. **Cerrar la data pendiente** (equipo): poblar value_sets (activa la validación de polimórficos y
   `value[x]`↔tipo) y decidir `ON DELETE` por FK.
2. **Arrancar la capa de aplicación**: empezar por **auth + 1–2 casos de uso del MVP** (p.ej. CU-01 registro
   de médico, CU-03 inicio de consulta) para validar la arquitectura de punta a punta sobre este esquema.
3. **Ops**: instalar `pg_cron` y agendar `create_time_partition` / `drop_time_partitions_before`.
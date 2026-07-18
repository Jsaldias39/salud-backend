# Reporte de mapeo — modelo v3.3.3 → EF Core

**Stack:** .NET 8 + EF Core 8 + Npgsql, PostgreSQL. Generado por `tools/generate.py` (función determinista
del catálogo relacional §9; regla de oro: *no inventar*).

## Cobertura

| Métrica | Valor | Contra el modelo |
|---|---:|---|
| Entidades schema-bound mapeadas | **587** | = 587 declaradas (§2) ✅ |
| Schemas físicos Postgres | **38** | = 38 declarados (§5) ✅ |
| Campos mapeados | **7786** | de 7871 totales; la diferencia son campos de overlays/stubs no schema-bound |
| Tipos lógicos sin mapear | **0** | cobertura total de tipos ✅ |
| Overlays de integridad excluidos | 13 | `[architecture / no schema]` (diagram_33) — "no crea tabla nueva" (§5.2) |
| Stubs externos excluidos | 25 | `<<external>>` — no son tablas propias |

Los conteos por schema coinciden 1:1 con el catálogo §5 del modelo (validado). Fuente de datos:
`tools/inventory.json`.

## Cómo se mapeó cada convención (§2)

| Convención del modelo | Cómo se materializó en EF Core |
|---|---|
| PK `id uuid` / subtipos `profile_id` | `HasKey(x => x.Id)` (o la PK declarada); compuesta soportada |
| Bloque de auditoría | columnas generadas 1:1 tal como el modelo las declara; `row_version` → `IsConcurrencyToken()` |
| `<<LOG>>` / `<<APPEND_ONLY>>` | marcador `IAppendOnly` + `AppendOnlyGuardInterceptor` (INSERT-only); barrera física = TODO |
| `*_concept_id` (terminología) | columna `uuid` plana (FK lógica a `terminology.catalog_concepts`); **cero enums nativos** |
| `technical_data_type` (única excepción) | mapeada a `string` + TODO (enum nativo / value_set) |
| snake_case | `HasColumnName` explícito por columna + `UseSnakeCaseNamingConvention()` |
| Multi-tenencia + RLS | marcador `ITenantScoped` + `TenantRlsConnectionInterceptor` (SET app.tenant_id); políticas = TODO |
| Polimórficos `(*_type, *_id)` sin FK | detectados por par; **sin FK**; CHECK+trigger = TODO (REC 3.1) |
| `value[x]` | columnas generadas; CHECK de exclusividad = TODO (REC 3.4) |
| Views / proyecciones (`read_models`) | `HasNoKey().ToView(...)`; el SELECT = TODO |

## Marcadores TODO emitidos (en las configs generadas)

| Marcador | Nº | Significado |
|---|---:|---|
| `TODO(RLS)` | 101 | tablas tenant-scoped que requieren política RLS |
| `TODO(APPEND_ONLY)` | 53 | tablas append-only (barrera física BD) |
| `TODO(VIEW)` | 18 | vistas/agregados keyless sin SELECT definido |
| `TODO(POLY REC 3.1)` | ~40 | discriminadores polimórficos (par `*_type`/`*_id`) |
| `TODO(SCHEMA §5.1)` | 7 | entidades cross-schema `practice + authz` sin schema físico |

## Decisiones de mapeo tomadas (documentadas, no inventadas)

- **timestamptz → `DateTimeOffset`**, jsonb → `string` + `HasColumnType("jsonb")`, bigint → `long`,
  numeric(p,s) preservando precisión. Tabla completa en `tools/generate.py` (`TYPE_MAP`).
- **FKs: 3295 cableadas** (`HasOne/WithMany/HasForeignKey`, `ON DELETE Restrict`, sin navigation
  properties), en 3 pases: 411 de las tablas "Relaciones locales" + 2247 rule-based §2
  (`*_concept_id`→`catalog_concepts`, `*_user_id`→`iam.users`) + 601 por nombre (columnas `*_id` que
  identifican inequívocamente una tabla, p.ej. `tenant_id`→`tenants`, `patient_profile_id`→
  `patient_profiles`). ~135 quedan `TODO(FK)` por ambigüedad genuina (`file_id`, `encounter_id`,
  auto-refs, m:n). Ver `RELATIONS_REPORT.md` y `OPEN_PHYSICAL_DECISIONS.md §1`.
- **DbSets no generados**: se accede con `context.Set<T>()` para evitar colisiones de nombre entre
  schemas (p.ej. varias tablas homónimas). Las entidades se registran vía
  `ApplyConfigurationsFromAssembly`.

## Regenerar

```
python tools/generate.py
```
Sobrescribe `src/Salud.Domain/Schemas/*.cs` y `src/Salud.Infrastructure/Configurations/*.cs`.
Son **auto-generados** — no editar a mano; ajustar el generador o los `*.Manual.cs`.
# Decisiones físicas y de modelado ABIERTAS (no inventadas)

Este es el registro de todo lo que el modelo v3.3.3 **reserva** (§5 / §11) o que requiere una decisión
del equipo. La regla de oro es *no inventar*: aquí queda marcado, no resuelto. Cada ítem apunta a dónde
está el TODO en el código/DDL.

## 1. Relaciones / FKs — HECHO ✅ (**3295 FKs** en la base)
**Tres** pases, todos sin navigation properties y `ON DELETE Restrict`, aplicados a la base:
- **Pase 1 — tablas de relaciones** (migración `AddRelationships`): **411** FKs (emparejamiento inequívoco).
- **Pase 2 — rule-based §2** (migración `RuleBasedFks`): **2247** FKs — toda `*_concept_id` →
  `terminology.catalog_concepts` (1272) y toda `*_user_id`/`*_by_user_id` → `iam.users` (975).
- **Pase 3 — por nombre** (migración `NameBasedFks`): **601** FKs — columnas `*_id` cuyo nombre identifica
  INEQUÍVOCAMENTE una tabla (match por nombre completo singular): `tenant_id`→`directory.tenants`,
  `patient_profile_id`→`profiles.patient_profiles`, `branch_id`→`directory.branches`, etc.

Quedan **~135 FK columns sin cablear** por ambigüedad genuina (NO se adivinan): `file_id` (4 tablas de
archivos), `encounter_id` (encounters vs virtual_encounters), auto-referencias (`replaced_by_id`), y las 37
relaciones m:n / vista / stub. Listadas en los `TODO(FK)` de cada `*Configurations.cs`.

**Pendiente (decisiones §11):**
- Acción `ON DELETE`/`ON UPDATE` real por FK (hoy TODAS `Restrict`; p.ej. borrar un usuario está
  bloqueado por diseño — coherente con anonimizar vía `users.anonymized_at`).
- **Índices de FK:** EF creó un índice por FK. Los de columnas de auditoría
  (`created_by_user_id`/`updated_by_user_id`, ~760) son de bajo valor → candidatos a podar (tuning).
- Restringir cada `*_concept_id` a su `value_set` (CHECK/trigger) — ver §5 (polimórficos/terminología).

## 2. `practice + authz` — 7 entidades sin schema físico (§5.1)
`diagram_29_delegated_access` cruza dos schemas y el modelo **no asigna** ubicación física.
- Entidades: `organization_user_assignments`, `delegated_permission_sets`, `delegated_permission_set_items`,
  `practitioner_delegate_assignments`, `delegated_access_grants`, `delegated_access_approval_requests`,
  `delegation_events`.
- **Estado:** generadas en C# (namespace `PracticeAuthz`) con `ToTable(...)` **sin schema** + `TODO(SCHEMA)`.
- **Decisión pendiente:** ¿van a `practice`, a `authz`, o a un schema propio? No inventar.

## 3. RLS por tenant (§2/§3) — HECHO ✅ y probado
**99 tablas** tenant-scoped (las 101 menos 2 vistas) con `ENABLE` + `FORCE ROW LEVEL SECURITY` y policy
`tenant_isolation` (`USING` + `WITH CHECK`), generadas por `tools/gen_rls.py` y aplicadas
(`db/migrations/020_rls_policies.sql`). Policy default-DENY:
`tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid` — sin tenant fijado ⇒ 0 filas.

Rol de app **`salud_app`** (NO superusuario, `NOBYPASSRLS`) creado en `019_app_role.sql`: las policies le
aplican. **La app debe conectar con `salud_app`** (los superusuarios ignoran la RLS). Admin/migraciones
siguen con `postgres`.

Test de aislamiento (tabla real `audit.data_access_log`, 2 tenants, ROLLBACK): postgres ve 2;
`salud_app` con tenant A ve 1, con B ve 1, con otro tenant 0, sin tenant 0. ✅

**Pendiente (refinamientos, no bloquean):**
- **Scope financiero adicional** por `practice.practices.id` (§2): requiere un 2.º session var
  `app.practice_id` y la lista de tablas financieras. TODO en `020_...sql`.
- **Conexiones de sistema multi-tenant:** hoy `postgres` (bypass). Si se necesita un worker no-superusuario
  multi-tenant, crear un rol con `BYPASSRLS` dedicado (no inventado).
- **Contraseña de `salud_app`:** placeholder `CHANGE_ME_salud_app` — cambiar con `ALTER ROLE`.
- **RLS + pooling:** el interceptor fija `app.tenant_id` por conexión (`set_config(...,false)`); revisar
  que cada checkout del pool re-fije el tenant (o usar `SET LOCAL` dentro de transacción).

## 4. Append-only / Ledger (§2, CU-17)
53 tablas `<<LOG>>`/`<<APPEND_ONLY>>`. Guarda de app lista (`AppendOnlyGuardInterceptor`); **falta la
barrera física** (REVOKE UPDATE/DELETE o trigger). El Append-Only Ledger de `accounting` ajusta por
contrapartida inversa. Ver `010_..._TODO.sql §2`.

## 5. Polimórficos sin FK (REC 3.1) — mecanismo HECHO ✅ / membresía = decisión del equipo
42 pares `(*_type, *_id)` / `(*_type_concept_id, *_id)` en tablas reales (48 menos 6 en vistas).
Aplicado en `db/migrations/030_polymorphic.sql` y probado:
- **CHECK de consistencia** `id ⇒ type` en los 42 pares (concreto, sin conocer destinos). ✅
- **Mecanismo REC 3.1 completo** en `system_ops`: tabla `polymorphic_target_map` (value_set cerrado),
  función de trigger genérica `check_polymorphic_ref()` (valida discriminador ∈ value_set + existencia del
  target) y `find_polymorphic_orphans()` (barrido). Probado con tabla sintética: rechaza tipo fuera del
  value_set, rechaza id huérfano, acepta ref válida, permite ref nula, y el barrido detecta huérfanos. ✅

**Decisión del equipo (NO inventada) — activar por par:** el modelo **no enumera los destinos** de cada
polimórfico (eso es data de value_set). Para activar la validación referencial de un par: (1) registrar sus
destinos en `polymorphic_target_map`, (2) crear el trigger. El SQL listo-para-correr de los 42 pares está
comentado en la §4 de `030_polymorphic.sql`. Sin registrar destinos, el trigger es no-op (no rompe nada);
el CHECK de consistencia protege siempre. Casos especiales del modelo: `governance_change_log` valida
`schema_name/table_name` contra `system_ops.entity_registry`; `forms.field_values` es alto volumen
(considerar FK concreta si un destino domina).

## 6. `value[x]` exclusivity (REC 3.4) — exclusividad HECHA ✅ / match-por-tipo = TODO
`db/migrations/040_valuex.sql` aplica `CHECK (num_nonnulls(<slots>) <= 1)` (a lo sumo una columna de valor
poblada) en 5 tablas value[x], con los slots de valor EXPLÍCITOS y validados contra el modelo:
- `clinical.observations` (value_decimal/value_concept_id/value_text) — §2
- `clinical.observation_components` (value_decimal/value_concept_id) — §2
- `forms.field_values` (12 slots de la nota REC_VALUEX_FORMS) — §2
- `clinical_ext.social_history` (value_concept_id/value_text) — patrón (no §2)
- `telemetry.user_activity_event_properties` (string/number/boolean/timestamp/concept; value_hash excluido) — patrón

Probado: 0 valores OK, 1 OK, 2+ rechazado. `health_context.health_context_facts` tiene un solo slot → no aplica.

**Decisiones abiertas:**
- **`<= 1` (a lo sumo una) vs `= 1` (exactamente una / valor obligatorio):** se usó `<= 1` para no rechazar
  filas pendientes/sin valor. Cambiar a `= 1` por tabla si el valor es obligatorio.
- **Match columna↔tipo:** que la columna poblada coincida con el discriminador (`value_type_concept_id` /
  `dynamic_field_definitions.technical_data_type`) requiere el value_set concept_id↔columna (data del
  equipo) → TODO (mismo tipo de decisión que polimórficos §5).

## 7. Particionado + retención (notas HARDENING) — DDL HECHO ✅ / scheduling = ops
`db/migrations/050_partitioning.sql` reconstruye las 2 tablas que el modelo manda particionar como
`PARTITION BY RANGE` mensual, y las probó:
- `platform_ops.health_check_runs`: PARTITION BY `recorded_at`; PK compuesto `(id, recorded_at)`;
  index `(health_check_id, recorded_at DESC)`; 5 FKs recreadas; partición `_default`.
- `telemetry.web_vitals`: PARTITION BY `created_at`; PK `(id, created_at)`; CHECK `metric_value >= 0`;
  index `(route_template, metric_concept_id, measured_at)`; 5 FKs; `_default`.
- Funciones en `system_ops`: `create_time_partition(schema,table,mes)` y
  `drop_time_partitions_before(schema,table,cutoff)` (retención). Probado: routing a la partición del mes,
  fila fuera de rango → `_default`, CHECK rechaza negativo, retención borra la partición vieja. ✅

Estas 2 tablas están **`ExcludeFromMigrations`** en EF (EF no crea tablas particionadas); su DDL vive en
`050_...sql`. Migración EF `ExcludePartitionedTables` (no-op) registra la exclusión.

**Decisiones abiertas (ops §11):**
- **Scheduling:** crear particiones por adelantado y correr la retención cada mes = **pg_cron / pg_partman**
  (infra, no incluida). Los llamados de ejemplo están al pie de `050_...sql`.
- **Ventana de retención:** por `telemetry.tracking_purpose_definitions` y políticas de auditoría (equipo).
- **Otras append-only:** el resto de las 53 tablas `<<LOG>>` no las nombra el modelo para particionar; su
  rollup/retención es decisión aparte.

## 8. Geoespacial / PostGIS (REC 3.5, CU-07/20) — HECHO ✅ y probado
PostGIS **3.6.2 instalado** (bundle OSGeo para PG17) y `db/migrations/060_postgis.sql` aplicado:
- Columna `geog geography(Point,4326)` **GENERADA** desde lat/lng + índice **GiST** en las 6 tablas con
  coordenadas: `common.addresses`, `directory.branches`, `geo.location_pings`, `geo.geofences` (centro),
  `tracking.tracking_events`, `tracking.delivery_proofs`. Se mantiene numeric para display (REC 3.5).
- `geo.branches_within_radius(lat, lng, radius_m=5000)` — radar 5 km (CU-20) con `ST_DWithin` + GiST.
- Probado (centro La Paz): sede a 1107 m y a 3320 m **dentro**; a ~11 km y sin coords **fuera**; distancias
  geodésicas exactas, ordenadas por cercanía. ✅

EF no conoce la columna `geog` (no está en el modelo/snapshot) → no la toca.

**Decisiones abiertas:**
- ~~Activar `UseNetTopologySuite()`~~ — HECHO (habilitado en `SaludDbContextFactory`). Falta mapear una
  propiedad `Point` en las entidades geo para consultas `.IsWithinDistance(...)` desde C# (hoy `geog` es
  out-of-band; opcional).
- El filtro por tipo de sede (farmacia/laboratorio) en el radar lo aplica el caller (lógica de negocio).
- Pings de alta frecuencia (1/seg/ambulancia): PostGIS ya cubre el radar; Mongo time-series sigue como
  único candidato para el volumen de pings (Fase 1), decisión aún abierta.

## 9. UNIQUE compuestos y CHECKs de las notas HARDENING — HECHO ✅ y probado
`db/migrations/070_hardening_constraints.sql` (aplicado) implementa los constraints exactos de las notas:
- `component_tools`: UNIQUE(service_component_id, tool_id, usage_concept_id).
- `deployments`: partial UNIQUE(service_component_id, environment_concept_id) `WHERE is_current`;
  CHECK `finished_at >= started_at`.
- `health_checks`: CHECK `timeout_ms < interval_seconds*1000 AND unhealthy_threshold >= 1`.
- `artifacts`: UNIQUE(artifact_ref) + **trigger de inmutabilidad** (content_hash/storage_uri no cambian si
  `is_immutable`).
- `test_schedules`: UNIQUE(suite_id, environment_id, code).
- `test_defects`: UNIQUE(tenant_id, defect_number) + partial UNIQUE(test_case_id, failure_signature_hash)
  `WHERE failure_signature_hash IS NOT NULL` (dedupe).

Probado: CHECK de umbrales rechaza timeout/threshold inválidos, el partial-UNIQUE bloquea 2 deployments
`is_current` en el mismo (componente, ambiente), y el trigger bloquea cambiar `content_hash` de un artifact
inmutable. ✅ Aplicado fuera de EF (columnas ya existen); EF no lo toca.

## 10. Agregados derivados (REC 3.3)
`deployments.is_current`, `community.rating_aggregates`, `occurrences_count`, saldos de billing/accounting,
contadores: mantener por trigger/recompute + conciliación; nunca fuente independiente. No implementado.

## 11. Otras §11
Índices finales, defaults, orden de despliegue, provisión contable de asegurados (CU-03),
`technical_data_type` (¿enum nativo vs value_set?). No inventar: decidir con el equipo.

## 12. Verificación de build — HECHA ✅
Con .NET SDK 8.0.423 + dotnet-ef 8.0.29:
- `dotnet build Salud.sln` → **0 advertencias, 0 errores**.
- `dotnet ef migrations add InitialModel` → **modelo EF válido**; genera `src/Salud.Infrastructure/Migrations/`
  con **570 tablas + 17 vistas** en los **38 schemas** (570 + 17 = 587 entidades).

Pendiente (requiere una instancia Postgres corriendo): `dotnet ef database update` para materializar,
y luego aplicar `db/migrations/000_create_schemas.sql` (antes) y `010_physical_hardening_TODO.sql` (después).
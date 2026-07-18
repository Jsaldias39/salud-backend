-- =============================================================================
-- SALUD — 050_partitioning.sql  — HARDENING: particionado por tiempo (mensual) + retencion.
-- Reconstruye 2 tablas append-only de alto volumen como PARTITION BY RANGE mensual.
-- EF NO gestiona estas tablas (ExcludeFromMigrations); este script es su fuente de verdad DDL.
--
-- Requisito de Postgres: la columna de particion debe ser parte del PK -> PK compuesto (id, <tiempo>).
-- Las 2 tablas estan vacias y SIN FKs entrantes (rebuild limpio). Las FKs salientes se recrean identicas.
-- Idempotente (se puede re-correr).
-- =============================================================================

BEGIN;

-- ---------------------------------------------------------------------------
-- platform_ops.health_check_runs  (HARDENING: PARTITION BY recorded_at mensual + retencion;
--   index (health_check_id, recorded_at DESC))
-- ---------------------------------------------------------------------------
DROP TABLE IF EXISTS platform_ops.health_check_runs CASCADE;
CREATE TABLE platform_ops.health_check_runs (
  id                    uuid        NOT NULL,
  health_check_id       uuid        NOT NULL,
  service_component_id  uuid,
  deployment_id         uuid,
  status_concept_id     uuid        NOT NULL,
  latency_ms            integer,
  http_status           integer,
  observed_value        text,
  message               text,
  run_source_concept_id uuid,
  started_at            timestamptz,
  finished_at           timestamptz,
  recorded_at           timestamptz NOT NULL,
  recorded_by_user_id   uuid,
  CONSTRAINT pk_health_check_runs PRIMARY KEY (id, recorded_at)
) PARTITION BY RANGE (recorded_at);

ALTER TABLE platform_ops.health_check_runs
  ADD CONSTRAINT fk_health_check_runs_health_checks_health_check_id
    FOREIGN KEY (health_check_id) REFERENCES platform_ops.health_checks(id) ON DELETE RESTRICT,
  ADD CONSTRAINT fk_health_check_runs_deployments_deployment_id
    FOREIGN KEY (deployment_id) REFERENCES platform_ops.deployments(id) ON DELETE RESTRICT,
  ADD CONSTRAINT fk_health_check_runs_catalog_concepts_status_concept_id
    FOREIGN KEY (status_concept_id) REFERENCES terminology.catalog_concepts(id) ON DELETE RESTRICT,
  ADD CONSTRAINT fk_health_check_runs_catalog_concepts_run_source_concept_id
    FOREIGN KEY (run_source_concept_id) REFERENCES terminology.catalog_concepts(id) ON DELETE RESTRICT,
  ADD CONSTRAINT fk_health_check_runs_users_recorded_by_user_id
    FOREIGN KEY (recorded_by_user_id) REFERENCES iam.users(id) ON DELETE RESTRICT;

CREATE INDEX ix_health_check_runs_check_recorded
  ON platform_ops.health_check_runs (health_check_id, recorded_at DESC);
CREATE TABLE IF NOT EXISTS platform_ops.health_check_runs_default
  PARTITION OF platform_ops.health_check_runs DEFAULT;

-- ---------------------------------------------------------------------------
-- telemetry.web_vitals  (HARDENING: PARTITION BY created_at mensual; CHECK metric_value >= 0;
--   index (route_template, metric_concept_id, measured_at))
-- ---------------------------------------------------------------------------
DROP TABLE IF EXISTS telemetry.web_vitals CASCADE;
CREATE TABLE telemetry.web_vitals (
  id                        uuid        NOT NULL,
  user_activity_event_id    uuid,
  session_journey_id        uuid,
  analytics_subject_id      uuid,
  client_context_id         uuid,
  portal_type_concept_id    uuid        NOT NULL,
  route_template            text,
  metric_concept_id         uuid        NOT NULL,
  metric_value              numeric,
  rating_concept_id         uuid,
  navigation_type_concept_id uuid,
  measured_at               timestamptz,
  created_at                timestamptz NOT NULL,
  CONSTRAINT pk_web_vitals PRIMARY KEY (id, created_at),
  CONSTRAINT chk_web_vitals_metric_value CHECK (metric_value >= 0)   -- HARDENING
) PARTITION BY RANGE (created_at);

ALTER TABLE telemetry.web_vitals
  ADD CONSTRAINT fk_web_vitals_catalog_concepts_metric_concept_id
    FOREIGN KEY (metric_concept_id) REFERENCES terminology.catalog_concepts(id) ON DELETE RESTRICT,
  ADD CONSTRAINT fk_web_vitals_catalog_concepts_navigation_type_concept_id
    FOREIGN KEY (navigation_type_concept_id) REFERENCES terminology.catalog_concepts(id) ON DELETE RESTRICT,
  ADD CONSTRAINT fk_web_vitals_catalog_concepts_portal_type_concept_id
    FOREIGN KEY (portal_type_concept_id) REFERENCES terminology.catalog_concepts(id) ON DELETE RESTRICT,
  ADD CONSTRAINT fk_web_vitals_catalog_concepts_rating_concept_id
    FOREIGN KEY (rating_concept_id) REFERENCES terminology.catalog_concepts(id) ON DELETE RESTRICT,
  ADD CONSTRAINT fk_web_vitals_client_contexts_client_context_id
    FOREIGN KEY (client_context_id) REFERENCES telemetry.client_contexts(id) ON DELETE RESTRICT;

CREATE INDEX ix_web_vitals_route_metric_measured
  ON telemetry.web_vitals (route_template, metric_concept_id, measured_at);
CREATE TABLE IF NOT EXISTS telemetry.web_vitals_default
  PARTITION OF telemetry.web_vitals DEFAULT;

-- ---------------------------------------------------------------------------
-- Funciones de gestion de particiones (crear mes) y retencion (borrar meses viejos).
-- Nomenclatura de particion: <tabla>_pYYYYMM.
-- ---------------------------------------------------------------------------
CREATE OR REPLACE FUNCTION system_ops.create_time_partition(
    p_schema text, p_table text, period_start date)
RETURNS text LANGUAGE plpgsql AS $fn$
DECLARE
  pstart date := date_trunc('month', period_start)::date;
  pend   date := (date_trunc('month', period_start) + interval '1 month')::date;
  pname  text := format('%s_p%s', p_table, to_char(pstart, 'YYYYMM'));
BEGIN
  EXECUTE format('CREATE TABLE IF NOT EXISTS %I.%I PARTITION OF %I.%I FOR VALUES FROM (%L) TO (%L)',
                 p_schema, pname, p_schema, p_table, pstart, pend);
  RETURN pname;
END; $fn$;
COMMENT ON FUNCTION system_ops.create_time_partition(text, text, date) IS
  'Crea (idempotente) la particion mensual que contiene period_start. Llamar por adelantado (scheduler).';

CREATE OR REPLACE FUNCTION system_ops.drop_time_partitions_before(
    p_schema text, p_table text, cutoff date)
RETURNS int LANGUAGE plpgsql AS $fn$
DECLARE
  r record; n int := 0;
  cut text := to_char(date_trunc('month', cutoff), 'YYYYMM');
BEGIN
  FOR r IN
    SELECT c.relname FROM pg_inherits i
      JOIN pg_class c ON c.oid = i.inhrelid
      JOIN pg_class p ON p.oid = i.inhparent
      JOIN pg_namespace ns ON ns.oid = p.relnamespace
     WHERE ns.nspname = p_schema AND p.relname = p_table
       AND c.relname ~ ('^' || p_table || '_p[0-9]{6}$')
  LOOP
    IF substring(r.relname from '([0-9]{6})$') < cut THEN
      EXECUTE format('DROP TABLE %I.%I', p_schema, r.relname);
      n := n + 1;
    END IF;
  END LOOP;
  RETURN n;
END; $fn$;
COMMENT ON FUNCTION system_ops.drop_time_partitions_before(text, text, date) IS
  'RETENCION: elimina las particiones mensuales anteriores a cutoff (mes). Devuelve cuantas borro.';

-- Particiones iniciales: mes anterior, actual y proximo (para poder insertar ya).
SELECT system_ops.create_time_partition('platform_ops', 'health_check_runs',
         (date_trunc('month', CURRENT_DATE) - interval '1 month')::date);
SELECT system_ops.create_time_partition('platform_ops', 'health_check_runs', CURRENT_DATE);
SELECT system_ops.create_time_partition('platform_ops', 'health_check_runs',
         (date_trunc('month', CURRENT_DATE) + interval '1 month')::date);
SELECT system_ops.create_time_partition('telemetry', 'web_vitals',
         (date_trunc('month', CURRENT_DATE) - interval '1 month')::date);
SELECT system_ops.create_time_partition('telemetry', 'web_vitals', CURRENT_DATE);
SELECT system_ops.create_time_partition('telemetry', 'web_vitals',
         (date_trunc('month', CURRENT_DATE) + interval '1 month')::date);

COMMIT;

-- TODO(ops §11): programar (pg_cron/pg_partman) la creacion anticipada de particiones y la retencion:
--   SELECT system_ops.create_time_partition('telemetry','web_vitals', (CURRENT_DATE + interval '1 month')::date);
--   SELECT system_ops.drop_time_partitions_before('telemetry','web_vitals', (CURRENT_DATE - interval '12 months')::date);
-- La ventana de retencion (aqui ejemplo 12 meses) es decision del equipo por
-- telemetry.tracking_purpose_definitions y politicas de auditoria.
-- =============================================================================
-- SALUD — 070_hardening_constraints.sql  (idempotente)
-- UNIQUE / CHECK / inmutabilidad EXACTOS de las notas HARDENING (platform_ops diagram_46, qa_lab 36B).
-- Aplicados fuera de EF (columnas/tablas ya existen); EF no los conoce -> no los toca.
-- =============================================================================

-- ---- platform_ops.component_tools: UNIQUE(service_component_id, tool_id, usage_concept_id) ----
ALTER TABLE platform_ops.component_tools DROP CONSTRAINT IF EXISTS uq_component_tools_scope;
ALTER TABLE platform_ops.component_tools
  ADD CONSTRAINT uq_component_tools_scope UNIQUE (service_component_id, tool_id, usage_concept_id);

-- ---- platform_ops.deployments ----
-- partial UNIQUE(service_component_id, environment_concept_id) WHERE is_current  (REC 3.3: is_current derivado)
DROP INDEX IF EXISTS platform_ops.uq_deployments_current;
CREATE UNIQUE INDEX uq_deployments_current
  ON platform_ops.deployments (service_component_id, environment_concept_id)
  WHERE is_current;
-- CHECK finished_at >= started_at (con guarda de nulos)
ALTER TABLE platform_ops.deployments DROP CONSTRAINT IF EXISTS chk_deployments_dates;
ALTER TABLE platform_ops.deployments
  ADD CONSTRAINT chk_deployments_dates
  CHECK (finished_at IS NULL OR started_at IS NULL OR finished_at >= started_at);

-- ---- platform_ops.health_checks: CHECK timeout_ms < interval_seconds*1000 AND unhealthy_threshold >= 1 ----
ALTER TABLE platform_ops.health_checks DROP CONSTRAINT IF EXISTS chk_health_checks_thresholds;
ALTER TABLE platform_ops.health_checks
  ADD CONSTRAINT chk_health_checks_thresholds CHECK (
    (timeout_ms IS NULL OR interval_seconds IS NULL OR timeout_ms < interval_seconds * 1000)
    AND (unhealthy_threshold IS NULL OR unhealthy_threshold >= 1)
  );

-- ---- platform_ops.artifacts: UNIQUE(artifact_ref) + inmutabilidad (content_hash/storage_uri) si is_immutable ----
ALTER TABLE platform_ops.artifacts DROP CONSTRAINT IF EXISTS uq_artifacts_artifact_ref;
ALTER TABLE platform_ops.artifacts
  ADD CONSTRAINT uq_artifacts_artifact_ref UNIQUE (artifact_ref);

CREATE OR REPLACE FUNCTION platform_ops.enforce_artifact_immutability() RETURNS trigger
LANGUAGE plpgsql AS $fn$
BEGIN
  IF COALESCE(OLD.is_immutable, false) THEN
    IF NEW.content_hash IS DISTINCT FROM OLD.content_hash
       OR NEW.storage_uri IS DISTINCT FROM OLD.storage_uri THEN
      RAISE EXCEPTION 'artifact % es inmutable (is_immutable): content_hash/storage_uri no pueden cambiar', OLD.id;
    END IF;
  END IF;
  RETURN NEW;
END; $fn$;
DROP TRIGGER IF EXISTS trg_artifact_immutability ON platform_ops.artifacts;
CREATE TRIGGER trg_artifact_immutability BEFORE UPDATE ON platform_ops.artifacts
  FOR EACH ROW EXECUTE FUNCTION platform_ops.enforce_artifact_immutability();

-- ---- qa_lab.test_schedules: UNIQUE(suite_id, environment_id, code) ----
ALTER TABLE qa_lab.test_schedules DROP CONSTRAINT IF EXISTS uq_test_schedules_code;
ALTER TABLE qa_lab.test_schedules
  ADD CONSTRAINT uq_test_schedules_code UNIQUE (suite_id, environment_id, code);

-- ---- qa_lab.test_defects: UNIQUE(tenant_id, defect_number) + dedupe (test_case_id, failure_signature_hash) ----
ALTER TABLE qa_lab.test_defects DROP CONSTRAINT IF EXISTS uq_test_defects_number;
ALTER TABLE qa_lab.test_defects
  ADD CONSTRAINT uq_test_defects_number UNIQUE (tenant_id, defect_number);
-- dedupe por firma de fallo (solo cuando hay hash): un defecto por (test_case, signature)
DROP INDEX IF EXISTS qa_lab.uq_test_defects_signature;
CREATE UNIQUE INDEX uq_test_defects_signature
  ON qa_lab.test_defects (test_case_id, failure_signature_hash)
  WHERE failure_signature_hash IS NOT NULL;
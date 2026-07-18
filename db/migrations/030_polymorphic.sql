-- =============================================================================
-- SALUD — 030_polymorphic.sql  (idempotente)  — REC 3.1
-- Integridad de 42 pares polimorficos (*_type/*_type_concept_id, *_id) en tablas reales.
-- Los pares NO llevan FK. El modelo NO enumera destinos -> la membresia (value_set) es data del equipo.
--
-- Se APLICA ahora: (1) CHECK de consistencia id=>type; (2) el MECANISMO (mapa + trigger + barrido).
-- Queda TODO: registrar destinos por par y ACTIVAR el trigger (seccion 4). Sin destinos no se inventa nada.
-- =============================================================================

-- ---------------------------------------------------------------------------
-- 1) CHECK de consistencia: si hay id, debe haber discriminador (no ids colgados sin tipo).
-- ---------------------------------------------------------------------------
ALTER TABLE accounting.cost_center_maps DROP CONSTRAINT IF EXISTS chk_source_type_concept_id_poly;
ALTER TABLE accounting.cost_center_maps ADD CONSTRAINT chk_source_type_concept_id_poly CHECK (source_id IS NULL OR source_type_concept_id IS NOT NULL);
ALTER TABLE accounting.journal_transactions DROP CONSTRAINT IF EXISTS chk_source_document_type_poly;
ALTER TABLE accounting.journal_transactions ADD CONSTRAINT chk_source_document_type_poly CHECK (source_document_id IS NULL OR source_document_type IS NOT NULL);
ALTER TABLE accounting.sales DROP CONSTRAINT IF EXISTS chk_customer_type_concept_id_poly;
ALTER TABLE accounting.sales ADD CONSTRAINT chk_customer_type_concept_id_poly CHECK (customer_id IS NULL OR customer_type_concept_id IS NOT NULL);
ALTER TABLE audit.data_access_log DROP CONSTRAINT IF EXISTS chk_resource_type_poly;
ALTER TABLE audit.data_access_log ADD CONSTRAINT chk_resource_type_poly CHECK (resource_id IS NULL OR resource_type IS NOT NULL);
ALTER TABLE audit.delegated_access_audit_log DROP CONSTRAINT IF EXISTS chk_resource_type_concept_id_poly;
ALTER TABLE audit.delegated_access_audit_log ADD CONSTRAINT chk_resource_type_concept_id_poly CHECK (resource_id IS NULL OR resource_type_concept_id IS NOT NULL);
ALTER TABLE audit.moderation_events DROP CONSTRAINT IF EXISTS chk_target_type_concept_id_poly;
ALTER TABLE audit.moderation_events ADD CONSTRAINT chk_target_type_concept_id_poly CHECK (target_id IS NULL OR target_type_concept_id IS NOT NULL);
ALTER TABLE audit.patient_content_access_log DROP CONSTRAINT IF EXISTS chk_resource_type_concept_id_poly;
ALTER TABLE audit.patient_content_access_log ADD CONSTRAINT chk_resource_type_concept_id_poly CHECK (resource_id IS NULL OR resource_type_concept_id IS NOT NULL);
ALTER TABLE audit.pharmacy_inventory_access_log DROP CONSTRAINT IF EXISTS chk_target_type_concept_id_poly;
ALTER TABLE audit.pharmacy_inventory_access_log ADD CONSTRAINT chk_target_type_concept_id_poly CHECK (target_id IS NULL OR target_type_concept_id IS NOT NULL);
ALTER TABLE authz.resource_scope_grants DROP CONSTRAINT IF EXISTS chk_resource_type_concept_id_poly;
ALTER TABLE authz.resource_scope_grants ADD CONSTRAINT chk_resource_type_concept_id_poly CHECK (resource_id IS NULL OR resource_type_concept_id IS NOT NULL);
ALTER TABLE authz.resource_scope_grants DROP CONSTRAINT IF EXISTS chk_subject_type_concept_id_poly;
ALTER TABLE authz.resource_scope_grants ADD CONSTRAINT chk_subject_type_concept_id_poly CHECK (subject_id IS NULL OR subject_type_concept_id IS NOT NULL);
ALTER TABLE clinical_ext.care_gaps DROP CONSTRAINT IF EXISTS chk_closed_by_resource_type_poly;
ALTER TABLE clinical_ext.care_gaps ADD CONSTRAINT chk_closed_by_resource_type_poly CHECK (closed_by_resource_id IS NULL OR closed_by_resource_type IS NOT NULL);
ALTER TABLE clinical_ext.clinical_alerts DROP CONSTRAINT IF EXISTS chk_source_resource_type_poly;
ALTER TABLE clinical_ext.clinical_alerts ADD CONSTRAINT chk_source_resource_type_poly CHECK (source_resource_id IS NULL OR source_resource_type IS NOT NULL);
ALTER TABLE clinical_ext.inventory_movements DROP CONSTRAINT IF EXISTS chk_related_resource_type_poly;
ALTER TABLE clinical_ext.inventory_movements ADD CONSTRAINT chk_related_resource_type_poly CHECK (related_resource_id IS NULL OR related_resource_type IS NOT NULL);
ALTER TABLE clinical_ext.notifications DROP CONSTRAINT IF EXISTS chk_related_resource_type_poly;
ALTER TABLE clinical_ext.notifications ADD CONSTRAINT chk_related_resource_type_poly CHECK (related_resource_id IS NULL OR related_resource_type IS NOT NULL);
ALTER TABLE common.addresses DROP CONSTRAINT IF EXISTS chk_owner_type_concept_id_poly;
ALTER TABLE common.addresses ADD CONSTRAINT chk_owner_type_concept_id_poly CHECK (owner_id IS NULL OR owner_type_concept_id IS NOT NULL);
ALTER TABLE common.contact_points DROP CONSTRAINT IF EXISTS chk_owner_type_concept_id_poly;
ALTER TABLE common.contact_points ADD CONSTRAINT chk_owner_type_concept_id_poly CHECK (owner_id IS NULL OR owner_type_concept_id IS NOT NULL);
ALTER TABLE common.file_links DROP CONSTRAINT IF EXISTS chk_owner_type_concept_id_poly;
ALTER TABLE common.file_links ADD CONSTRAINT chk_owner_type_concept_id_poly CHECK (owner_id IS NULL OR owner_type_concept_id IS NOT NULL);
ALTER TABLE common.identifiers DROP CONSTRAINT IF EXISTS chk_owner_type_concept_id_poly;
ALTER TABLE common.identifiers ADD CONSTRAINT chk_owner_type_concept_id_poly CHECK (owner_id IS NULL OR owner_type_concept_id IS NOT NULL);
ALTER TABLE community.content_reports DROP CONSTRAINT IF EXISTS chk_target_type_concept_id_poly;
ALTER TABLE community.content_reports ADD CONSTRAINT chk_target_type_concept_id_poly CHECK (target_id IS NULL OR target_type_concept_id IS NOT NULL);
ALTER TABLE community.public_profiles DROP CONSTRAINT IF EXISTS chk_target_type_concept_id_poly;
ALTER TABLE community.public_profiles ADD CONSTRAINT chk_target_type_concept_id_poly CHECK (target_id IS NULL OR target_type_concept_id IS NOT NULL);
ALTER TABLE erp.contract_parties DROP CONSTRAINT IF EXISTS chk_party_ref_type_poly;
ALTER TABLE erp.contract_parties ADD CONSTRAINT chk_party_ref_type_poly CHECK (party_ref_id IS NULL OR party_ref_type IS NOT NULL);
ALTER TABLE erp.contracts DROP CONSTRAINT IF EXISTS chk_counterparty_ref_type_poly;
ALTER TABLE erp.contracts ADD CONSTRAINT chk_counterparty_ref_type_poly CHECK (counterparty_ref_id IS NULL OR counterparty_ref_type IS NOT NULL);
ALTER TABLE forms.field_value_provenance DROP CONSTRAINT IF EXISTS chk_source_resource_type_poly;
ALTER TABLE forms.field_value_provenance ADD CONSTRAINT chk_source_resource_type_poly CHECK (source_resource_id IS NULL OR source_resource_type IS NOT NULL);
ALTER TABLE forms.field_values DROP CONSTRAINT IF EXISTS chk_resource_type_concept_id_poly;
ALTER TABLE forms.field_values ADD CONSTRAINT chk_resource_type_concept_id_poly CHECK (resource_id IS NULL OR resource_type_concept_id IS NOT NULL);
ALTER TABLE forms.field_values DROP CONSTRAINT IF EXISTS chk_value_reference_type_poly;
ALTER TABLE forms.field_values ADD CONSTRAINT chk_value_reference_type_poly CHECK (value_reference_id IS NULL OR value_reference_type IS NOT NULL);
ALTER TABLE forms.form_instances DROP CONSTRAINT IF EXISTS chk_resource_type_concept_id_poly;
ALTER TABLE forms.form_instances ADD CONSTRAINT chk_resource_type_concept_id_poly CHECK (resource_id IS NULL OR resource_type_concept_id IS NOT NULL);
ALTER TABLE geo.tracked_subjects DROP CONSTRAINT IF EXISTS chk_subject_type_concept_id_poly;
ALTER TABLE geo.tracked_subjects ADD CONSTRAINT chk_subject_type_concept_id_poly CHECK (subject_id IS NULL OR subject_type_concept_id IS NOT NULL);
ALTER TABLE geo.tracking_sessions DROP CONSTRAINT IF EXISTS chk_related_resource_type_poly;
ALTER TABLE geo.tracking_sessions ADD CONSTRAINT chk_related_resource_type_poly CHECK (related_resource_id IS NULL OR related_resource_type IS NOT NULL);
ALTER TABLE identity_assurance.identity_check_results DROP CONSTRAINT IF EXISTS chk_checked_by_actor_type_concept_id_poly;
ALTER TABLE identity_assurance.identity_check_results ADD CONSTRAINT chk_checked_by_actor_type_concept_id_poly CHECK (checked_by_actor_id IS NULL OR checked_by_actor_type_concept_id IS NOT NULL);
ALTER TABLE integrations.outbound_messages DROP CONSTRAINT IF EXISTS chk_source_resource_type_poly;
ALTER TABLE integrations.outbound_messages ADD CONSTRAINT chk_source_resource_type_poly CHECK (source_resource_id IS NULL OR source_resource_type IS NOT NULL);
ALTER TABLE messaging.domain_events DROP CONSTRAINT IF EXISTS chk_aggregate_type_poly;
ALTER TABLE messaging.domain_events ADD CONSTRAINT chk_aggregate_type_poly CHECK (aggregate_id IS NULL OR aggregate_type IS NOT NULL);
ALTER TABLE messaging.notification_requests DROP CONSTRAINT IF EXISTS chk_related_resource_type_poly;
ALTER TABLE messaging.notification_requests ADD CONSTRAINT chk_related_resource_type_poly CHECK (related_resource_id IS NULL OR related_resource_type IS NOT NULL);
ALTER TABLE messaging.outbox_messages DROP CONSTRAINT IF EXISTS chk_aggregate_type_poly;
ALTER TABLE messaging.outbox_messages ADD CONSTRAINT chk_aggregate_type_poly CHECK (aggregate_id IS NULL OR aggregate_type IS NOT NULL);
ALTER TABLE payments.payment_intents DROP CONSTRAINT IF EXISTS chk_source_ref_type_poly;
ALTER TABLE payments.payment_intents ADD CONSTRAINT chk_source_ref_type_poly CHECK (source_ref_id IS NULL OR source_ref_type IS NOT NULL);
ALTER TABLE pharmacy.inventory_ledger_entries DROP CONSTRAINT IF EXISTS chk_source_type_concept_id_poly;
ALTER TABLE pharmacy.inventory_ledger_entries ADD CONSTRAINT chk_source_type_concept_id_poly CHECK (source_id IS NULL OR source_type_concept_id IS NOT NULL);
ALTER TABLE scheduling.schedulable_resources DROP CONSTRAINT IF EXISTS chk_resource_ref_type_poly;
ALTER TABLE scheduling.schedulable_resources ADD CONSTRAINT chk_resource_ref_type_poly CHECK (resource_ref_id IS NULL OR resource_ref_type IS NOT NULL);
ALTER TABLE system_context.system_context_bindings DROP CONSTRAINT IF EXISTS chk_consumer_type_concept_id_poly;
ALTER TABLE system_context.system_context_bindings ADD CONSTRAINT chk_consumer_type_concept_id_poly CHECK (consumer_id IS NULL OR consumer_type_concept_id IS NOT NULL);
ALTER TABLE system_ops.governance_change_log DROP CONSTRAINT IF EXISTS chk_target_type_poly;
ALTER TABLE system_ops.governance_change_log ADD CONSTRAINT chk_target_type_poly CHECK (target_id IS NULL OR target_type IS NOT NULL);
ALTER TABLE system_ops.legal_holds DROP CONSTRAINT IF EXISTS chk_target_type_concept_id_poly;
ALTER TABLE system_ops.legal_holds ADD CONSTRAINT chk_target_type_concept_id_poly CHECK (target_id IS NULL OR target_type_concept_id IS NOT NULL);
ALTER TABLE tracking.shipment_handoffs DROP CONSTRAINT IF EXISTS chk_from_party_type_poly;
ALTER TABLE tracking.shipment_handoffs ADD CONSTRAINT chk_from_party_type_poly CHECK (from_party_id IS NULL OR from_party_type IS NOT NULL);
ALTER TABLE tracking.shipment_handoffs DROP CONSTRAINT IF EXISTS chk_to_party_type_poly;
ALTER TABLE tracking.shipment_handoffs ADD CONSTRAINT chk_to_party_type_poly CHECK (to_party_id IS NULL OR to_party_type IS NOT NULL);
ALTER TABLE tracking.trackable_subjects DROP CONSTRAINT IF EXISTS chk_subject_ref_type_poly;
ALTER TABLE tracking.trackable_subjects ADD CONSTRAINT chk_subject_ref_type_poly CHECK (subject_ref_id IS NULL OR subject_ref_type IS NOT NULL);

-- ---------------------------------------------------------------------------
-- 2) Mecanismo REC 3.1 (en system_ops): mapa de destinos + trigger generico + barrido de huerfanos.
-- ---------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS system_ops.polymorphic_target_map (
  id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  table_schema         text NOT NULL,
  table_name           text NOT NULL,
  discriminator_column text NOT NULL,
  id_column            text NOT NULL,
  discriminator_value  text NOT NULL,   -- plain: el string; concept: el concept_id::text
  target_schema        text NOT NULL,
  target_table         text NOT NULL,
  enabled              boolean NOT NULL DEFAULT true,
  UNIQUE (table_schema, table_name, discriminator_column, discriminator_value)
);
COMMENT ON TABLE system_ops.polymorphic_target_map IS
  'REC 3.1: value_set cerrado (destinos validos) por discriminador polimorfico. Poblar por el equipo.';

CREATE OR REPLACE FUNCTION system_ops.check_polymorphic_ref() RETURNS trigger
LANGUAGE plpgsql AS $fn$
DECLARE
  disc_col text := TG_ARGV[0];
  id_col   text := TG_ARGV[1];
  disc_val text;
  id_val   uuid;
  n_enabled int;
  m record;
  target_exists boolean;
BEGIN
  EXECUTE format('SELECT ($1).%I::text, ($1).%I::uuid', disc_col, id_col)
    INTO disc_val, id_val USING NEW;
  IF id_val IS NULL THEN
    RETURN NEW;                       -- sin id no hay referencia que validar (el CHECK cubre id=>type)
  END IF;
  SELECT count(*) INTO n_enabled FROM system_ops.polymorphic_target_map
    WHERE table_schema = TG_TABLE_SCHEMA AND table_name = TG_TABLE_NAME
      AND discriminator_column = disc_col AND enabled;
  IF n_enabled = 0 THEN
    RETURN NEW;                       -- columna aun sin value_set configurado -> no-op (no rompe nada)
  END IF;
  SELECT * INTO m FROM system_ops.polymorphic_target_map
    WHERE table_schema = TG_TABLE_SCHEMA AND table_name = TG_TABLE_NAME
      AND discriminator_column = disc_col AND enabled AND discriminator_value = disc_val;
  IF NOT FOUND THEN
    RAISE EXCEPTION 'REC 3.1 %.%: discriminador %=% fuera del value_set cerrado',
      TG_TABLE_SCHEMA, TG_TABLE_NAME, disc_col, disc_val;
  END IF;
  EXECUTE format('SELECT EXISTS(SELECT 1 FROM %I.%I WHERE id = $1)', m.target_schema, m.target_table)
    INTO target_exists USING id_val;
  IF NOT target_exists THEN
    RAISE EXCEPTION 'REC 3.1 %.%: % apunta a %.% id=% inexistente (referencia colgada)',
      TG_TABLE_SCHEMA, TG_TABLE_NAME, id_col, m.target_schema, m.target_table, id_val;
  END IF;
  RETURN NEW;
END;
$fn$;

CREATE OR REPLACE FUNCTION system_ops.find_polymorphic_orphans()
RETURNS TABLE (table_schema text, table_name text, discriminator_column text, orphan_id uuid)
LANGUAGE plpgsql AS $fn$
DECLARE m record; sql text;
BEGIN
  FOR m IN SELECT * FROM system_ops.polymorphic_target_map WHERE enabled LOOP
    sql := format(
      'SELECT %L,%L,%L, h.%I FROM %I.%I h WHERE h.%I IS NOT NULL AND h.%I::text = %L '
      || 'AND NOT EXISTS (SELECT 1 FROM %I.%I t WHERE t.id = h.%I)',
      m.table_schema, m.table_name, m.discriminator_column, m.id_column,
      m.table_schema, m.table_name, m.id_column, m.discriminator_column, m.discriminator_value,
      m.target_schema, m.target_table, m.id_column);
    RETURN QUERY EXECUTE sql;
  END LOOP;
END;
$fn$;

-- ---------------------------------------------------------------------------
-- 3) NOTAS del modelo (REC 3.1) — el equipo decide los destinos, no se inventan aqui:
--   * common (identifiers/contact_points/addresses/file_links): value_set de owner-type + trigger + barrido.
--   * system_ops.governance_change_log: validar schema_name/table_name contra system_ops.entity_registry.
--   * forms.field_values: alto volumen -> considerar FK concreta si un solo destino domina.
-- ---------------------------------------------------------------------------

-- ---------------------------------------------------------------------------
-- 4) TODO — ACTIVAR por par (descomentar cuando el value_set este decidido):
--    a) registrar cada destino permitido; b) crear el trigger. Ejemplo de registro:
--    INSERT INTO system_ops.polymorphic_target_map
--      (table_schema,table_name,discriminator_column,id_column,discriminator_value,target_schema,target_table)
--    VALUES ('common','addresses','owner_type_concept_id','owner_id','<concept_id_o_string>','profiles','patient_profiles');
-- ---------------------------------------------------------------------------
-- accounting.cost_center_maps  (source_type_concept_id [concept], source_id):
--   CREATE TRIGGER trg_poly_source_type_concept_id BEFORE INSERT OR UPDATE ON accounting.cost_center_maps
--     FOR EACH ROW EXECUTE FUNCTION system_ops.check_polymorphic_ref('source_type_concept_id', 'source_id');
-- accounting.journal_transactions  (source_document_type [plain], source_document_id):
--   CREATE TRIGGER trg_poly_source_document_type BEFORE INSERT OR UPDATE ON accounting.journal_transactions
--     FOR EACH ROW EXECUTE FUNCTION system_ops.check_polymorphic_ref('source_document_type', 'source_document_id');
-- accounting.sales  (customer_type_concept_id [concept], customer_id):
--   CREATE TRIGGER trg_poly_customer_type_concept_id BEFORE INSERT OR UPDATE ON accounting.sales
--     FOR EACH ROW EXECUTE FUNCTION system_ops.check_polymorphic_ref('customer_type_concept_id', 'customer_id');
-- audit.data_access_log  (resource_type [plain], resource_id):
--   CREATE TRIGGER trg_poly_resource_type BEFORE INSERT OR UPDATE ON audit.data_access_log
--     FOR EACH ROW EXECUTE FUNCTION system_ops.check_polymorphic_ref('resource_type', 'resource_id');
-- audit.delegated_access_audit_log  (resource_type_concept_id [concept], resource_id):
--   CREATE TRIGGER trg_poly_resource_type_concept_id BEFORE INSERT OR UPDATE ON audit.delegated_access_audit_log
--     FOR EACH ROW EXECUTE FUNCTION system_ops.check_polymorphic_ref('resource_type_concept_id', 'resource_id');
-- audit.moderation_events  (target_type_concept_id [concept], target_id):
--   CREATE TRIGGER trg_poly_target_type_concept_id BEFORE INSERT OR UPDATE ON audit.moderation_events
--     FOR EACH ROW EXECUTE FUNCTION system_ops.check_polymorphic_ref('target_type_concept_id', 'target_id');
-- audit.patient_content_access_log  (resource_type_concept_id [concept], resource_id):
--   CREATE TRIGGER trg_poly_resource_type_concept_id BEFORE INSERT OR UPDATE ON audit.patient_content_access_log
--     FOR EACH ROW EXECUTE FUNCTION system_ops.check_polymorphic_ref('resource_type_concept_id', 'resource_id');
-- audit.pharmacy_inventory_access_log  (target_type_concept_id [concept], target_id):
--   CREATE TRIGGER trg_poly_target_type_concept_id BEFORE INSERT OR UPDATE ON audit.pharmacy_inventory_access_log
--     FOR EACH ROW EXECUTE FUNCTION system_ops.check_polymorphic_ref('target_type_concept_id', 'target_id');
-- authz.resource_scope_grants  (resource_type_concept_id [concept], resource_id):
--   CREATE TRIGGER trg_poly_resource_type_concept_id BEFORE INSERT OR UPDATE ON authz.resource_scope_grants
--     FOR EACH ROW EXECUTE FUNCTION system_ops.check_polymorphic_ref('resource_type_concept_id', 'resource_id');
-- authz.resource_scope_grants  (subject_type_concept_id [concept], subject_id):
--   CREATE TRIGGER trg_poly_subject_type_concept_id BEFORE INSERT OR UPDATE ON authz.resource_scope_grants
--     FOR EACH ROW EXECUTE FUNCTION system_ops.check_polymorphic_ref('subject_type_concept_id', 'subject_id');
-- clinical_ext.care_gaps  (closed_by_resource_type [plain], closed_by_resource_id):
--   CREATE TRIGGER trg_poly_closed_by_resource_type BEFORE INSERT OR UPDATE ON clinical_ext.care_gaps
--     FOR EACH ROW EXECUTE FUNCTION system_ops.check_polymorphic_ref('closed_by_resource_type', 'closed_by_resource_id');
-- clinical_ext.clinical_alerts  (source_resource_type [plain], source_resource_id):
--   CREATE TRIGGER trg_poly_source_resource_type BEFORE INSERT OR UPDATE ON clinical_ext.clinical_alerts
--     FOR EACH ROW EXECUTE FUNCTION system_ops.check_polymorphic_ref('source_resource_type', 'source_resource_id');
-- clinical_ext.inventory_movements  (related_resource_type [plain], related_resource_id):
--   CREATE TRIGGER trg_poly_related_resource_type BEFORE INSERT OR UPDATE ON clinical_ext.inventory_movements
--     FOR EACH ROW EXECUTE FUNCTION system_ops.check_polymorphic_ref('related_resource_type', 'related_resource_id');
-- clinical_ext.notifications  (related_resource_type [plain], related_resource_id):
--   CREATE TRIGGER trg_poly_related_resource_type BEFORE INSERT OR UPDATE ON clinical_ext.notifications
--     FOR EACH ROW EXECUTE FUNCTION system_ops.check_polymorphic_ref('related_resource_type', 'related_resource_id');
-- common.addresses  (owner_type_concept_id [concept], owner_id):
--   CREATE TRIGGER trg_poly_owner_type_concept_id BEFORE INSERT OR UPDATE ON common.addresses
--     FOR EACH ROW EXECUTE FUNCTION system_ops.check_polymorphic_ref('owner_type_concept_id', 'owner_id');
-- common.contact_points  (owner_type_concept_id [concept], owner_id):
--   CREATE TRIGGER trg_poly_owner_type_concept_id BEFORE INSERT OR UPDATE ON common.contact_points
--     FOR EACH ROW EXECUTE FUNCTION system_ops.check_polymorphic_ref('owner_type_concept_id', 'owner_id');
-- common.file_links  (owner_type_concept_id [concept], owner_id):
--   CREATE TRIGGER trg_poly_owner_type_concept_id BEFORE INSERT OR UPDATE ON common.file_links
--     FOR EACH ROW EXECUTE FUNCTION system_ops.check_polymorphic_ref('owner_type_concept_id', 'owner_id');
-- common.identifiers  (owner_type_concept_id [concept], owner_id):
--   CREATE TRIGGER trg_poly_owner_type_concept_id BEFORE INSERT OR UPDATE ON common.identifiers
--     FOR EACH ROW EXECUTE FUNCTION system_ops.check_polymorphic_ref('owner_type_concept_id', 'owner_id');
-- community.content_reports  (target_type_concept_id [concept], target_id):
--   CREATE TRIGGER trg_poly_target_type_concept_id BEFORE INSERT OR UPDATE ON community.content_reports
--     FOR EACH ROW EXECUTE FUNCTION system_ops.check_polymorphic_ref('target_type_concept_id', 'target_id');
-- community.public_profiles  (target_type_concept_id [concept], target_id):
--   CREATE TRIGGER trg_poly_target_type_concept_id BEFORE INSERT OR UPDATE ON community.public_profiles
--     FOR EACH ROW EXECUTE FUNCTION system_ops.check_polymorphic_ref('target_type_concept_id', 'target_id');
-- erp.contract_parties  (party_ref_type [plain], party_ref_id):
--   CREATE TRIGGER trg_poly_party_ref_type BEFORE INSERT OR UPDATE ON erp.contract_parties
--     FOR EACH ROW EXECUTE FUNCTION system_ops.check_polymorphic_ref('party_ref_type', 'party_ref_id');
-- erp.contracts  (counterparty_ref_type [plain], counterparty_ref_id):
--   CREATE TRIGGER trg_poly_counterparty_ref_type BEFORE INSERT OR UPDATE ON erp.contracts
--     FOR EACH ROW EXECUTE FUNCTION system_ops.check_polymorphic_ref('counterparty_ref_type', 'counterparty_ref_id');
-- forms.field_value_provenance  (source_resource_type [plain], source_resource_id):
--   CREATE TRIGGER trg_poly_source_resource_type BEFORE INSERT OR UPDATE ON forms.field_value_provenance
--     FOR EACH ROW EXECUTE FUNCTION system_ops.check_polymorphic_ref('source_resource_type', 'source_resource_id');
-- forms.field_values  (resource_type_concept_id [concept], resource_id):
--   CREATE TRIGGER trg_poly_resource_type_concept_id BEFORE INSERT OR UPDATE ON forms.field_values
--     FOR EACH ROW EXECUTE FUNCTION system_ops.check_polymorphic_ref('resource_type_concept_id', 'resource_id');
-- forms.field_values  (value_reference_type [plain], value_reference_id):
--   CREATE TRIGGER trg_poly_value_reference_type BEFORE INSERT OR UPDATE ON forms.field_values
--     FOR EACH ROW EXECUTE FUNCTION system_ops.check_polymorphic_ref('value_reference_type', 'value_reference_id');
-- forms.form_instances  (resource_type_concept_id [concept], resource_id):
--   CREATE TRIGGER trg_poly_resource_type_concept_id BEFORE INSERT OR UPDATE ON forms.form_instances
--     FOR EACH ROW EXECUTE FUNCTION system_ops.check_polymorphic_ref('resource_type_concept_id', 'resource_id');
-- geo.tracked_subjects  (subject_type_concept_id [concept], subject_id):
--   CREATE TRIGGER trg_poly_subject_type_concept_id BEFORE INSERT OR UPDATE ON geo.tracked_subjects
--     FOR EACH ROW EXECUTE FUNCTION system_ops.check_polymorphic_ref('subject_type_concept_id', 'subject_id');
-- geo.tracking_sessions  (related_resource_type [plain], related_resource_id):
--   CREATE TRIGGER trg_poly_related_resource_type BEFORE INSERT OR UPDATE ON geo.tracking_sessions
--     FOR EACH ROW EXECUTE FUNCTION system_ops.check_polymorphic_ref('related_resource_type', 'related_resource_id');
-- identity_assurance.identity_check_results  (checked_by_actor_type_concept_id [concept], checked_by_actor_id):
--   CREATE TRIGGER trg_poly_checked_by_actor_type_concept_id BEFORE INSERT OR UPDATE ON identity_assurance.identity_check_results
--     FOR EACH ROW EXECUTE FUNCTION system_ops.check_polymorphic_ref('checked_by_actor_type_concept_id', 'checked_by_actor_id');
-- integrations.outbound_messages  (source_resource_type [plain], source_resource_id):
--   CREATE TRIGGER trg_poly_source_resource_type BEFORE INSERT OR UPDATE ON integrations.outbound_messages
--     FOR EACH ROW EXECUTE FUNCTION system_ops.check_polymorphic_ref('source_resource_type', 'source_resource_id');
-- messaging.domain_events  (aggregate_type [plain], aggregate_id):
--   CREATE TRIGGER trg_poly_aggregate_type BEFORE INSERT OR UPDATE ON messaging.domain_events
--     FOR EACH ROW EXECUTE FUNCTION system_ops.check_polymorphic_ref('aggregate_type', 'aggregate_id');
-- messaging.notification_requests  (related_resource_type [plain], related_resource_id):
--   CREATE TRIGGER trg_poly_related_resource_type BEFORE INSERT OR UPDATE ON messaging.notification_requests
--     FOR EACH ROW EXECUTE FUNCTION system_ops.check_polymorphic_ref('related_resource_type', 'related_resource_id');
-- messaging.outbox_messages  (aggregate_type [plain], aggregate_id):
--   CREATE TRIGGER trg_poly_aggregate_type BEFORE INSERT OR UPDATE ON messaging.outbox_messages
--     FOR EACH ROW EXECUTE FUNCTION system_ops.check_polymorphic_ref('aggregate_type', 'aggregate_id');
-- payments.payment_intents  (source_ref_type [plain], source_ref_id):
--   CREATE TRIGGER trg_poly_source_ref_type BEFORE INSERT OR UPDATE ON payments.payment_intents
--     FOR EACH ROW EXECUTE FUNCTION system_ops.check_polymorphic_ref('source_ref_type', 'source_ref_id');
-- pharmacy.inventory_ledger_entries  (source_type_concept_id [concept], source_id):
--   CREATE TRIGGER trg_poly_source_type_concept_id BEFORE INSERT OR UPDATE ON pharmacy.inventory_ledger_entries
--     FOR EACH ROW EXECUTE FUNCTION system_ops.check_polymorphic_ref('source_type_concept_id', 'source_id');
-- scheduling.schedulable_resources  (resource_ref_type [plain], resource_ref_id):
--   CREATE TRIGGER trg_poly_resource_ref_type BEFORE INSERT OR UPDATE ON scheduling.schedulable_resources
--     FOR EACH ROW EXECUTE FUNCTION system_ops.check_polymorphic_ref('resource_ref_type', 'resource_ref_id');
-- system_context.system_context_bindings  (consumer_type_concept_id [concept], consumer_id):
--   CREATE TRIGGER trg_poly_consumer_type_concept_id BEFORE INSERT OR UPDATE ON system_context.system_context_bindings
--     FOR EACH ROW EXECUTE FUNCTION system_ops.check_polymorphic_ref('consumer_type_concept_id', 'consumer_id');
-- system_ops.governance_change_log  (target_type [plain], target_id):
--   CREATE TRIGGER trg_poly_target_type BEFORE INSERT OR UPDATE ON system_ops.governance_change_log
--     FOR EACH ROW EXECUTE FUNCTION system_ops.check_polymorphic_ref('target_type', 'target_id');
-- system_ops.legal_holds  (target_type_concept_id [concept], target_id):
--   CREATE TRIGGER trg_poly_target_type_concept_id BEFORE INSERT OR UPDATE ON system_ops.legal_holds
--     FOR EACH ROW EXECUTE FUNCTION system_ops.check_polymorphic_ref('target_type_concept_id', 'target_id');
-- tracking.shipment_handoffs  (from_party_type [plain], from_party_id):
--   CREATE TRIGGER trg_poly_from_party_type BEFORE INSERT OR UPDATE ON tracking.shipment_handoffs
--     FOR EACH ROW EXECUTE FUNCTION system_ops.check_polymorphic_ref('from_party_type', 'from_party_id');
-- tracking.shipment_handoffs  (to_party_type [plain], to_party_id):
--   CREATE TRIGGER trg_poly_to_party_type BEFORE INSERT OR UPDATE ON tracking.shipment_handoffs
--     FOR EACH ROW EXECUTE FUNCTION system_ops.check_polymorphic_ref('to_party_type', 'to_party_id');
-- tracking.trackable_subjects  (subject_ref_type [plain], subject_ref_id):
--   CREATE TRIGGER trg_poly_subject_ref_type BEFORE INSERT OR UPDATE ON tracking.trackable_subjects
--     FOR EACH ROW EXECUTE FUNCTION system_ops.check_polymorphic_ref('subject_ref_type', 'subject_ref_id');

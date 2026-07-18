-- =============================================================================
-- SALUD — 040_valuex.sql  (idempotente)  — REC 3.4 value[x] EXCLUSIVITY
-- A lo sumo UNA columna de valor poblada por fila (exclusividad mutua). Parte concreta y siempre-valida.
--
-- Se usa `num_nonnulls(...) <= 1` (a lo sumo una). Si el valor es OBLIGATORIO en una tabla, cambiar
-- a `= 1` (exactamente una) en esa tabla. La coincidencia columna<->tipo (segun el discriminador)
-- depende del value_set concept_id<->columna (data del equipo) y queda como TODO.
-- =============================================================================

-- clinical.observations — §2 (nombrada). Discriminador: value_type_concept_id. Unidad value_type/unit_concept_id excluidos.
--   slots de valor: value_decimal, value_concept_id, value_text
ALTER TABLE clinical.observations DROP CONSTRAINT IF EXISTS chk_valuex_exclusive;
ALTER TABLE clinical.observations ADD CONSTRAINT chk_valuex_exclusive
  CHECK (num_nonnulls(value_decimal, value_concept_id, value_text) <= 1);

-- clinical.observation_components — §2 (nombrada). Sin discriminador en la fila; solo exclusividad.
--   slots de valor: value_decimal, value_concept_id
ALTER TABLE clinical.observation_components DROP CONSTRAINT IF EXISTS chk_valuex_exclusive;
ALTER TABLE clinical.observation_components ADD CONSTRAINT chk_valuex_exclusive
  CHECK (num_nonnulls(value_decimal, value_concept_id) <= 1);

-- forms.field_values — §2 + nota REC_VALUEX_FORMS (12 tipos: string/text/integer/decimal/boolean/date/datetime/time/url/json/concept/reference). Tipo real en dynamic_field_definitions.technical_data_type.
--   slots de valor: value_string, value_text, value_integer, value_decimal, value_boolean, value_date, value_datetime, value_time, value_url, value_json, value_concept_id, value_reference_id
ALTER TABLE forms.field_values DROP CONSTRAINT IF EXISTS chk_valuex_exclusive;
ALTER TABLE forms.field_values ADD CONSTRAINT chk_valuex_exclusive
  CHECK (num_nonnulls(value_string, value_text, value_integer, value_decimal, value_boolean, value_date, value_datetime, value_time, value_url, value_json, value_concept_id, value_reference_id) <= 1);

-- clinical_ext.social_history — Patron value[x] (no nombrada en §2). quantity_decimal es eje separado (cantidad), excluido.
--   slots de valor: value_concept_id, value_text
ALTER TABLE clinical_ext.social_history DROP CONSTRAINT IF EXISTS chk_valuex_exclusive;
ALTER TABLE clinical_ext.social_history ADD CONSTRAINT chk_valuex_exclusive
  CHECK (num_nonnulls(value_concept_id, value_text) <= 1);

-- telemetry.user_activity_event_properties — Patron value[x] (no nombrada en §2). Discriminador: value_type_concept_id. value_hash EXCLUIDO (variante de privacidad, puede coexistir).
--   slots de valor: value_string, value_number, value_boolean, value_timestamp, value_concept_id
ALTER TABLE telemetry.user_activity_event_properties DROP CONSTRAINT IF EXISTS chk_valuex_exclusive;
ALTER TABLE telemetry.user_activity_event_properties ADD CONSTRAINT chk_valuex_exclusive
  CHECK (num_nonnulls(value_string, value_number, value_boolean, value_timestamp, value_concept_id) <= 1);


-- Test: particionado por tiempo + retencion (050). Routing por mes, CHECK metric_value, retencion.
-- Requiere superusuario (session_replication_role). Transaccion con ROLLBACK.
\set ON_ERROR_STOP off
BEGIN;
SET session_replication_role = replica;   -- salta FKs; routing y CHECK siguen activos

\echo '== routing: fila mes actual vs 5 meses atras (-> _default) =='
INSERT INTO telemetry.web_vitals (id, portal_type_concept_id, metric_concept_id, metric_value, created_at)
  VALUES (gen_random_uuid(), gen_random_uuid(), gen_random_uuid(), 2.5, now());
INSERT INTO telemetry.web_vitals (id, portal_type_concept_id, metric_concept_id, metric_value, created_at)
  VALUES (gen_random_uuid(), gen_random_uuid(), gen_random_uuid(), 1.0, now() - interval '5 months');
SELECT tableoid::regclass AS particion, created_at::date FROM telemetry.web_vitals ORDER BY created_at;

\echo '== CHECK metric_value >= 0: negativo DEBE fallar =='
SAVEPOINT s; INSERT INTO telemetry.web_vitals (id, portal_type_concept_id, metric_concept_id, metric_value, created_at)
  VALUES (gen_random_uuid(), gen_random_uuid(), gen_random_uuid(), -1, now()); ROLLBACK TO s;

\echo '== retencion: creo particion de hace 12 meses y borro las anteriores a 6 meses =='
SELECT system_ops.create_time_partition('telemetry','web_vitals', (CURRENT_DATE - interval '12 months')::date);
SELECT count(*) AS antes FROM pg_inherits i JOIN pg_class p ON p.oid=i.inhparent WHERE p.relname='web_vitals';
SELECT system_ops.drop_time_partitions_before('telemetry','web_vitals', (CURRENT_DATE - interval '6 months')::date) AS borradas;
SELECT count(*) AS despues FROM pg_inherits i JOIN pg_class p ON p.oid=i.inhparent WHERE p.relname='web_vitals';
ROLLBACK;
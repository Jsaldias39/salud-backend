-- Test: aislamiento RLS por tenant (§2/§3). Requiere rol salud_app (019) y policies (020).
-- Se ejecuta como superusuario (postgres): usa session_replication_role para sembrar datos sin FKs.
-- Todo en transaccion con ROLLBACK: NO deja datos.
\set ON_ERROR_STOP off
\set ta '11111111-1111-1111-1111-111111111111'
\set tb '22222222-2222-2222-2222-222222222222'
BEGIN;
SET session_replication_role = replica;
INSERT INTO audit.data_access_log (id, user_id, action_concept_id, recorded_at, tenant_id) VALUES
  (gen_random_uuid(), gen_random_uuid(), gen_random_uuid(), now(), :'ta'),
  (gen_random_uuid(), gen_random_uuid(), gen_random_uuid(), now(), :'tb');
SET session_replication_role = default;

\echo '== postgres (superuser, IGNORA RLS): debe ver 2 =='
SELECT count(*) FROM audit.data_access_log WHERE tenant_id IN (:'ta', :'tb');

SET ROLE salud_app;   -- la RLS SI aplica a este rol
SELECT set_config('app.tenant_id', :'ta', false);
\echo '== salud_app tenant=A: debe ver 1 =='
SELECT count(*) FROM audit.data_access_log WHERE tenant_id IN (:'ta', :'tb');
SELECT set_config('app.tenant_id', :'tb', false);
\echo '== salud_app tenant=B: debe ver 1 =='
SELECT count(*) FROM audit.data_access_log WHERE tenant_id IN (:'ta', :'tb');
SELECT set_config('app.tenant_id', '', false);
\echo '== salud_app sin tenant: debe ver 0 (default-deny) =='
SELECT count(*) FROM audit.data_access_log WHERE tenant_id IN (:'ta', :'tb');
RESET ROLE;
ROLLBACK;
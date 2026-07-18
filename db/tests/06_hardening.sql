-- Test: constraints HARDENING (070). CHECK umbrales, partial-UNIQUE WHERE is_current, inmutabilidad.
-- Superusuario (replica para saltar FKs). Transaccion con ROLLBACK.
\set ON_ERROR_STOP off
\set sc '11111111-1111-1111-1111-111111111111'
\set env '22222222-2222-2222-2222-222222222222'
\set art 'aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa'
BEGIN;
SET session_replication_role = replica;

\echo '== health_checks CHECK: timeout(20000) >= interval*1000(10000) DEBE fallar =='
SAVEPOINT s; INSERT INTO platform_ops.health_checks (id,service_component_id,code,name,check_type_concept_id,target_kind_concept_id,state_concept_id,created_at,updated_at,row_version,interval_seconds,timeout_ms,unhealthy_threshold)
  VALUES (gen_random_uuid(),:'sc','c1','n',gen_random_uuid(),gen_random_uuid(),gen_random_uuid(),now(),now(),1, 10, 20000, 2); ROLLBACK TO s;

\echo '== deployments: 1ra is_current=true OK; 2da en mismo (sc,env) DEBE fallar =='
INSERT INTO platform_ops.deployments (id,service_component_id,artifact_id,environment_concept_id,deployment_number,status_concept_id,is_current,created_at,updated_at,row_version)
  VALUES (gen_random_uuid(),:'sc',:'art',:'env','D1',gen_random_uuid(),true,now(),now(),1);
SAVEPOINT s; INSERT INTO platform_ops.deployments (id,service_component_id,artifact_id,environment_concept_id,deployment_number,status_concept_id,is_current,created_at,updated_at,row_version)
  VALUES (gen_random_uuid(),:'sc',:'art',:'env','D2',gen_random_uuid(),true,now(),now(),1); ROLLBACK TO s;

\echo '== artifacts inmutabilidad: cambiar content_hash de un artifact is_immutable DEBE fallar =='
INSERT INTO platform_ops.artifacts (id,artifact_ref,artifact_type_concept_id,name,state_concept_id,is_immutable,content_hash,created_at,updated_at,row_version)
  VALUES (:'art','ref-1',gen_random_uuid(),'a1',gen_random_uuid(),true,'hash-1',now(),now(),1);
SET session_replication_role = default;
SAVEPOINT s; UPDATE platform_ops.artifacts SET content_hash='hash-2' WHERE id=:'art'; ROLLBACK TO s;
ROLLBACK;
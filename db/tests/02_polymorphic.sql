-- Test: mecanismo polimorfico REC 3.1 (030). CHECK value_set cerrado + integridad + barrido de huerfanos.
-- Usa una tabla sintetica (el trigger es table-agnostico). Transaccion con ROLLBACK.
\set ON_ERROR_STOP off
BEGIN;
CREATE SCHEMA polytest;
CREATE TABLE polytest.targets (id uuid PRIMARY KEY);
CREATE TABLE polytest.host (id uuid PRIMARY KEY, thing_type text, thing_id uuid);
INSERT INTO polytest.targets (id) VALUES ('aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa');
INSERT INTO system_ops.polymorphic_target_map
  (table_schema,table_name,discriminator_column,id_column,discriminator_value,target_schema,target_table)
  VALUES ('polytest','host','thing_type','thing_id','target','polytest','targets');
CREATE TRIGGER trg_poly_thing_type BEFORE INSERT OR UPDATE ON polytest.host
  FOR EACH ROW EXECUTE FUNCTION system_ops.check_polymorphic_ref('thing_type','thing_id');

\echo '== tipo fuera del value_set -> DEBE fallar =='
SAVEPOINT s; INSERT INTO polytest.host VALUES (gen_random_uuid(),'otro','aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa'); ROLLBACK TO s;
\echo '== id inexistente (huerfano) -> DEBE fallar =='
SAVEPOINT s; INSERT INTO polytest.host VALUES (gen_random_uuid(),'target','bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb'); ROLLBACK TO s;
\echo '== referencia valida -> INSERTA =='
INSERT INTO polytest.host VALUES (gen_random_uuid(),'target','aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa');
SELECT count(*) AS filas_ok FROM polytest.host;

\echo '== barrido de huerfanos: siembro 1 huerfano (trigger off) y lo detecto =='
SET session_replication_role = replica;
INSERT INTO polytest.host VALUES (gen_random_uuid(),'target','cccccccc-cccc-cccc-cccc-cccccccccccc');
SET session_replication_role = default;
SELECT count(*) AS huerfanos FROM system_ops.find_polymorphic_orphans();
ROLLBACK;
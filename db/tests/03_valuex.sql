-- Test: exclusividad value[x] REC 3.4 (040). Semantica num_nonnulls(...) <= 1 (identica a los CHECK reales).
-- Verifica ademas que los 5 CHECK reales existan. Transaccion con ROLLBACK.
\set ON_ERROR_STOP off
BEGIN;
\echo '== los 5 CHECK value[x] deben existir en tablas reales =='
SELECT conrelid::regclass AS tabla FROM pg_constraint WHERE conname='chk_valuex_exclusive' ORDER BY 1;

CREATE TABLE vxtest (id uuid PRIMARY KEY, a int, b int, c text,
  CONSTRAINT chk_valuex_exclusive CHECK (num_nonnulls(a,b,c) <= 1));
\echo '== 0 valores OK, 1 valor OK =='
INSERT INTO vxtest VALUES (gen_random_uuid(), NULL, NULL, NULL);
INSERT INTO vxtest VALUES (gen_random_uuid(), 5, NULL, NULL);
\echo '== 2 valores -> DEBE fallar =='
SAVEPOINT s; INSERT INTO vxtest VALUES (gen_random_uuid(), 5, 7, NULL); ROLLBACK TO s;
SELECT count(*) AS filas_ok FROM vxtest;
ROLLBACK;
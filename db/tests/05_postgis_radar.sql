-- Test: radar de 5 km (060, REC 3.5 / CU-20). Requiere PostGIS + 060 aplicado. Superusuario (replica).
-- Transaccion con ROLLBACK. Centro: La Paz (-16.50, -68.15).
\set ON_ERROR_STOP off
BEGIN;
SET session_replication_role = replica;   -- salta FKs; la columna geog GENERADA se computa igual
INSERT INTO directory.branches (id, tenant_id, code, name, branch_type_concept_id, status_concept_id,
    created_at, updated_at, row_version, latitude, longitude) VALUES
  (gen_random_uuid(), gen_random_uuid(), 'A', 'Farmacia ~1.1km', gen_random_uuid(), gen_random_uuid(), now(), now(), 1, -16.51, -68.15),
  (gen_random_uuid(), gen_random_uuid(), 'B', 'Farmacia ~3.3km', gen_random_uuid(), gen_random_uuid(), now(), now(), 1, -16.53, -68.15),
  (gen_random_uuid(), gen_random_uuid(), 'C', 'Farmacia ~11km',  gen_random_uuid(), gen_random_uuid(), now(), now(), 1, -16.60, -68.15),
  (gen_random_uuid(), gen_random_uuid(), 'D', 'Sin coordenadas', gen_random_uuid(), gen_random_uuid(), now(), now(), 1, NULL, NULL);

\echo '== geog generado desde lat/lng (D sin coords -> NULL) =='
SELECT code, (geog IS NOT NULL) AS tiene_geog FROM directory.branches WHERE code IN ('A','B','C','D') ORDER BY code;
\echo '== radar 5km desde (-16.50,-68.15): deben salir A y B (no C ni D) =='
SELECT b.code, b.name, round(r.distance_m)::int AS metros
FROM geo.branches_within_radius(-16.50, -68.15, 5000) r
JOIN directory.branches b ON b.id = r.branch_id
ORDER BY r.distance_m;
ROLLBACK;
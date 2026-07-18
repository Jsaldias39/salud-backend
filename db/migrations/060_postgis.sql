-- =============================================================================
-- SALUD — 060_postgis.sql  — REC 3.5 / CU-07 / CU-20: geoespacial y radar de 5 km.
--
-- Agrega una columna `geog geography(Point,4326)` GENERADA desde lat/lng + indice GiST en cada tabla
-- con coordenadas. Se MANTIENE numeric lat/lng para display rapido (REC 3.5). El radar de 5 km usa
-- ST_DWithin sobre geography (metros).
--
-- EF NO conoce la columna `geog` (no esta en el modelo ni en el snapshot) -> EF no la toca ni la dropea.
-- Requiere la extension PostGIS instalada en el servidor (componente de EDB via Stack Builder o el
-- bundle de OSGeo). Idempotente.
-- =============================================================================

CREATE EXTENSION IF NOT EXISTS postgis;

-- Helper de expresion: ST_MakePoint(lng, lat) -> X=lng, Y=lat. Funciones STRICT: lat/lng NULL => geog NULL.
-- geography(geometry) es IMMUTABLE en PostGIS 3.x, por eso sirve en una columna GENERATED STORED.

-- ---- common.addresses (latitude, longitude) --------------------------------
ALTER TABLE common.addresses ADD COLUMN IF NOT EXISTS geog geography(Point,4326)
  GENERATED ALWAYS AS (ST_SetSRID(ST_MakePoint(longitude, latitude), 4326)::geography) STORED;
CREATE INDEX IF NOT EXISTS ix_addresses_geog ON common.addresses USING GIST (geog);

-- ---- directory.branches (sedes/sucursales -> ancla del radar de 5 km, CU-20) ----
ALTER TABLE directory.branches ADD COLUMN IF NOT EXISTS geog geography(Point,4326)
  GENERATED ALWAYS AS (ST_SetSRID(ST_MakePoint(longitude, latitude), 4326)::geography) STORED;
CREATE INDEX IF NOT EXISTS ix_branches_geog ON directory.branches USING GIST (geog);

-- ---- geo.location_pings (GPS de ambulancias — REC 3.5) ----------------------
ALTER TABLE geo.location_pings ADD COLUMN IF NOT EXISTS geog geography(Point,4326)
  GENERATED ALWAYS AS (ST_SetSRID(ST_MakePoint(longitude, latitude), 4326)::geography) STORED;
CREATE INDEX IF NOT EXISTS ix_location_pings_geog ON geo.location_pings USING GIST (geog);

-- ---- geo.geofences (centro; el poligono real vive en geometry_json — REC 3.5) ----
ALTER TABLE geo.geofences ADD COLUMN IF NOT EXISTS geog geography(Point,4326)
  GENERATED ALWAYS AS (ST_SetSRID(ST_MakePoint(center_lng, center_lat), 4326)::geography) STORED;
CREATE INDEX IF NOT EXISTS ix_geofences_geog ON geo.geofences USING GIST (geog);

-- ---- tracking.tracking_events / delivery_proofs (GPS de reparto) ------------
ALTER TABLE tracking.tracking_events ADD COLUMN IF NOT EXISTS geog geography(Point,4326)
  GENERATED ALWAYS AS (ST_SetSRID(ST_MakePoint(longitude, latitude), 4326)::geography) STORED;
CREATE INDEX IF NOT EXISTS ix_tracking_events_geog ON tracking.tracking_events USING GIST (geog);

ALTER TABLE tracking.delivery_proofs ADD COLUMN IF NOT EXISTS geog geography(Point,4326)
  GENERATED ALWAYS AS (ST_SetSRID(ST_MakePoint(longitude, latitude), 4326)::geography) STORED;
CREATE INDEX IF NOT EXISTS ix_delivery_proofs_geog ON tracking.delivery_proofs USING GIST (geog);

-- ---------------------------------------------------------------------------
-- Radar de 5 km (CU-07 / CU-20): sedes dentro de un radio (metros) desde un punto.
-- Devuelve id + distancia (m), ordenado por cercania. El caller filtra por tipo (farmacia/laboratorio):
-- eso es logica de negocio (tipo de organizacion), no se resuelve aqui.
-- ---------------------------------------------------------------------------
CREATE OR REPLACE FUNCTION geo.branches_within_radius(
    center_lat double precision, center_lng double precision, radius_m double precision DEFAULT 5000)
RETURNS TABLE(branch_id uuid, distance_m double precision)
LANGUAGE sql STABLE AS $fn$
  SELECT b.id,
         ST_Distance(b.geog, ST_SetSRID(ST_MakePoint(center_lng, center_lat), 4326)::geography)
  FROM directory.branches b
  WHERE b.geog IS NOT NULL
    AND ST_DWithin(b.geog, ST_SetSRID(ST_MakePoint(center_lng, center_lat), 4326)::geography, radius_m)
  ORDER BY 2;
$fn$;
COMMENT ON FUNCTION geo.branches_within_radius(double precision, double precision, double precision) IS
  'CU-20: sedes dentro de radius_m (default 5000 = 5 km) de (lat,lng). Usa ST_DWithin + GiST. '
  'El filtro por farmacia/laboratorio (tipo de organizacion) lo aplica el caller.';

-- Patron directo (por si se prefiere inline):
--   SELECT * FROM directory.branches
--   WHERE ST_DWithin(geog, ST_MakePoint(:lng,:lat)::geography, 5000);
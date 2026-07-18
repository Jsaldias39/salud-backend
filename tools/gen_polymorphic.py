#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
Genera el DDL de integridad para asociaciones polimorficas (REC 3.1) desde el modelo v3.3.3.

REC 3.1: los pares (*_type, *_id) / (*_type_concept_id, *_id) NO llevan FK real. El modelo prescribe el
MECANISMO (discriminador restringido a un value_set cerrado + trigger de validacion + barrido de
huerfanos) pero NO enumera los destinos validos de cada polimorfico (eso es data de value_sets = decision
del equipo). Regla de oro: no inventar destinos.

Este script emite `db/migrations/030_polymorphic.sql` con:
  1) CHECK de consistencia `id => type` en cada par de tabla real (concreto, sin conocer destinos).
  2) Mecanismo REC 3.1: tabla de mapeo + funcion de trigger generica + funcion de barrido de huerfanos.
  3) Seccion TODO lista-para-correr: por par, el CREATE TRIGGER + el INSERT de mapeo para activarlo.
"""
import importlib.util
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
spec = importlib.util.spec_from_file_location("g", ROOT / "tools" / "generate.py")
g = importlib.util.module_from_spec(spec); spec.loader.exec_module(g)

ents, _, _ = g.parse()

pairs = []  # (phys_schema, table, disc_col, id_col, kind)
for e in ents:
    if e["table"].endswith("_view") or e["table"].endswith("_v"):
        continue  # las vistas no llevan CHECK/trigger
    cols = {c["name"] for c in e["columns"]}
    for c in e["columns"]:
        nm = c["name"]
        if nm.endswith("_type_concept_id"):
            prefix, kind = nm[:-len("_type_concept_id")], "concept"
        elif nm.endswith("_type"):
            prefix, kind = nm[:-len("_type")], "plain"
        else:
            continue
        idcol = f"{prefix}_id"
        if idcol in cols:
            phys = e.get("pg_schema") or "public"
            pairs.append((phys, e["table"], nm, idcol, kind))
pairs.sort()

out = []
A = out.append
A("-- =============================================================================")
A("-- SALUD — 030_polymorphic.sql  (idempotente)  — REC 3.1")
A(f"-- Integridad de {len(pairs)} pares polimorficos (*_type/*_type_concept_id, *_id) en tablas reales.")
A("-- Los pares NO llevan FK. El modelo NO enumera destinos -> la membresia (value_set) es data del equipo.")
A("--")
A("-- Se APLICA ahora: (1) CHECK de consistencia id=>type; (2) el MECANISMO (mapa + trigger + barrido).")
A("-- Queda TODO: registrar destinos por par y ACTIVAR el trigger (seccion 4). Sin destinos no se inventa nada.")
A("-- =============================================================================")
A("")
A("-- ---------------------------------------------------------------------------")
A("-- 1) CHECK de consistencia: si hay id, debe haber discriminador (no ids colgados sin tipo).")
A("-- ---------------------------------------------------------------------------")
for (s, t, disc, idc, kind) in pairs:
    cname = f"chk_{disc}_poly"
    A(f"ALTER TABLE {s}.{t} DROP CONSTRAINT IF EXISTS {cname};")
    A(f"ALTER TABLE {s}.{t} ADD CONSTRAINT {cname} CHECK ({idc} IS NULL OR {disc} IS NOT NULL);")
A("")
A("-- ---------------------------------------------------------------------------")
A("-- 2) Mecanismo REC 3.1 (en system_ops): mapa de destinos + trigger generico + barrido de huerfanos.")
A("-- ---------------------------------------------------------------------------")
A("""CREATE TABLE IF NOT EXISTS system_ops.polymorphic_target_map (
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
  'REC 3.1: value_set cerrado (destinos validos) por discriminador polimorfico. Poblar por el equipo.';""")
A("")
A("""CREATE OR REPLACE FUNCTION system_ops.check_polymorphic_ref() RETURNS trigger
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
$fn$;""")
A("")
A("""CREATE OR REPLACE FUNCTION system_ops.find_polymorphic_orphans()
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
$fn$;""")
A("")
A("-- ---------------------------------------------------------------------------")
A("-- 3) NOTAS del modelo (REC 3.1) — el equipo decide los destinos, no se inventan aqui:")
A("--   * common (identifiers/contact_points/addresses/file_links): value_set de owner-type + trigger + barrido.")
A("--   * system_ops.governance_change_log: validar schema_name/table_name contra system_ops.entity_registry.")
A("--   * forms.field_values: alto volumen -> considerar FK concreta si un solo destino domina.")
A("-- ---------------------------------------------------------------------------")
A("")
A("-- ---------------------------------------------------------------------------")
A("-- 4) TODO — ACTIVAR por par (descomentar cuando el value_set este decidido):")
A("--    a) registrar cada destino permitido; b) crear el trigger. Ejemplo de registro:")
A("--    INSERT INTO system_ops.polymorphic_target_map")
A("--      (table_schema,table_name,discriminator_column,id_column,discriminator_value,target_schema,target_table)")
A("--    VALUES ('common','addresses','owner_type_concept_id','owner_id','<concept_id_o_string>','profiles','patient_profiles');")
A("-- ---------------------------------------------------------------------------")
for (s, t, disc, idc, kind) in pairs:
    A(f"-- {s}.{t}  ({disc} [{kind}], {idc}):")
    A(f"--   CREATE TRIGGER trg_poly_{disc} BEFORE INSERT OR UPDATE ON {s}.{t}")
    A(f"--     FOR EACH ROW EXECUTE FUNCTION system_ops.check_polymorphic_ref('{disc}', '{idc}');")
(ROOT / "db" / "migrations" / "030_polymorphic.sql").write_text("\n".join(out) + "\n", encoding="utf-8")
print(f"pares={len(pairs)}  CHECKs={len(pairs)}  (vistas excluidas)")
print("plain=", sum(1 for p in pairs if p[4] == "plain"), " concept=", sum(1 for p in pairs if p[4] == "concept"))
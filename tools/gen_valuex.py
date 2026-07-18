#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
Genera los CHECK de exclusividad value[x] (REC 3.4) desde el modelo v3.3.3.

REC 3.4: en las tablas value[x], a lo sumo UNA columna de valor esta poblada (el valor se guarda en la
columna que corresponde al tipo). Aqui se aplica la parte CONCRETA y siempre-valida: exclusividad mutua
(`num_nonnulls(...) <= 1`). La parte "match por tipo" (que la columna poblada coincida con el discriminador
concept) depende del value_set concept_id<->columna (data del equipo) y queda como TODO.

Los sets de columnas de valor son EXPLICITOS y estan validados contra el modelo (no heuristica), para no
agrupar mal columnas que no son slots de valor (unidades, hash de privacidad, cantidad, metadata).
"""
import importlib.util
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
spec = importlib.util.spec_from_file_location("g", ROOT / "tools" / "generate.py")
g = importlib.util.module_from_spec(spec); spec.loader.exec_module(g)
ents, _, _ = g.parse()
by_st = {(e.get("pg_schema") or "public", e["table"]): e for e in ents}

# (schema, tabla) -> (slots de valor mutuamente excluyentes, nota/fuente)
# Slots = SOLO columnas que representan "el valor". Excluidos a proposito: unidades (unit_*),
# discriminador (value_type_concept_id), metadata (value_status_*, value_version), cantidad (quantity_*),
# hash de privacidad (value_hash), adjuntos (file_id).
VALUEX = {
    ("clinical", "observations"): (
        ["value_decimal", "value_concept_id", "value_text"],
        "§2 (nombrada). Discriminador: value_type_concept_id. Unidad value_type/unit_concept_id excluidos."),
    ("clinical", "observation_components"): (
        ["value_decimal", "value_concept_id"],
        "§2 (nombrada). Sin discriminador en la fila; solo exclusividad."),
    ("forms", "field_values"): (
        ["value_string", "value_text", "value_integer", "value_decimal", "value_boolean",
         "value_date", "value_datetime", "value_time", "value_url", "value_json",
         "value_concept_id", "value_reference_id"],
        "§2 + nota REC_VALUEX_FORMS (12 tipos: string/text/integer/decimal/boolean/date/datetime/time/"
        "url/json/concept/reference). Tipo real en dynamic_field_definitions.technical_data_type."),
    ("clinical_ext", "social_history"): (
        ["value_concept_id", "value_text"],
        "Patron value[x] (no nombrada en §2). quantity_decimal es eje separado (cantidad), excluido."),
    ("telemetry", "user_activity_event_properties"): (
        ["value_string", "value_number", "value_boolean", "value_timestamp", "value_concept_id"],
        "Patron value[x] (no nombrada en §2). Discriminador: value_type_concept_id. "
        "value_hash EXCLUIDO (variante de privacidad, puede coexistir)."),
    # health_context.health_context_facts: un solo slot (value_json) -> exclusividad no aplica. Omitida.
}

out = []
A = out.append
A("-- =============================================================================")
A("-- SALUD — 040_valuex.sql  (idempotente)  — REC 3.4 value[x] EXCLUSIVITY")
A("-- A lo sumo UNA columna de valor poblada por fila (exclusividad mutua). Parte concreta y siempre-valida.")
A("--")
A("-- Se usa `num_nonnulls(...) <= 1` (a lo sumo una). Si el valor es OBLIGATORIO en una tabla, cambiar")
A("-- a `= 1` (exactamente una) en esa tabla. La coincidencia columna<->tipo (segun el discriminador)")
A("-- depende del value_set concept_id<->columna (data del equipo) y queda como TODO.")
A("-- =============================================================================")
A("")
errors = []
for (schema, table), (slots, note) in VALUEX.items():
    e = by_st.get((schema, table))
    if not e:
        errors.append(f"NO EXISTE entidad {schema}.{table}")
        continue
    cols = {c["name"] for c in e["columns"]}
    missing = [c for c in slots if c not in cols]
    if missing:
        errors.append(f"{schema}.{table}: columnas inexistentes en el modelo: {missing}")
        continue
    A(f"-- {schema}.{table} — {note}")
    A(f"--   slots de valor: {', '.join(slots)}")
    A(f"ALTER TABLE {schema}.{table} DROP CONSTRAINT IF EXISTS chk_valuex_exclusive;")
    A(f"ALTER TABLE {schema}.{table} ADD CONSTRAINT chk_valuex_exclusive")
    A(f"  CHECK (num_nonnulls({', '.join(slots)}) <= 1);")
    A("")

if errors:
    raise SystemExit("VALIDACION FALLIDA:\n  " + "\n  ".join(errors))

(ROOT / "db" / "migrations" / "040_valuex.sql").write_text("\n".join(out) + "\n", encoding="utf-8")
print(f"tablas value[x] con CHECK de exclusividad: {len(VALUEX)}")
for (s, t), (slots, _) in VALUEX.items():
    print(f"  {s}.{t}: {len(slots)} slots")
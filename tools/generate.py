#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
Generador de entidades EF Core para SALUD desde el modelo v3.3.3.

Regla de oro del proyecto: NO INVENTAR. Este generador es una funcion determinista del
"catalogo relacional completo" (seccion 9) del modelo. Solo emite lo que el documento declara:
  - nombre de schema.tabla, columnas, tipos, obligatoriedad, PK y estereotipos.

Lo que NO hace (decisiones fisicas / de relacion reservadas -> quedan como TODO, ver docs):
  - No cablea FKs / navigation properties (cardinalidades vienen de las tablas de relaciones -> TODO).
  - No crea indices finales, particiones, RLS, defaults, CHECKs de polimorficos ni value[x].
  - No define tipos PostGIS (el modelo mantiene numeric lat/lng; PostGIS es decision fisica abierta).
"""
import json
import re
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent            # salud-backend/
CTX = ROOT.parent / "salud-backend-context" / "docs" / "context"
MODEL = CTX / "SALUD_RELATIONAL_MODEL_FULL_AI_CONTEXT_v3.3.3.md"

DOMAIN_DIR = ROOT / "src" / "Salud.Domain" / "Schemas"
CONFIG_DIR = ROOT / "src" / "Salud.Infrastructure" / "Configurations"

# ---- mapeo de tipos logicos -> C# / columnType Postgres ---------------------------------
# (str C#, columnTypeOverride|None). Nullabilidad se decide por obligatoriedad.
TYPE_MAP = {
    "uuid": ("Guid", None),
    "varchar": ("string", None),
    "char": ("string", None),
    "text": ("string", "text"),
    "citext": ("string", "citext"),
    "timestamptz": ("DateTimeOffset", "timestamptz"),
    "timestamp": ("DateTime", "timestamp"),
    "date": ("DateOnly", "date"),
    "time": ("TimeOnly", "time"),
    "timetz": ("TimeOnly", "timetz"),
    "interval": ("TimeSpan", "interval"),
    "integer": ("int", None),
    "int": ("int", None),
    "int4": ("int", None),
    "smallint": ("short", None),
    "int2": ("short", None),
    "bigint": ("long", None),
    "int8": ("long", None),
    "boolean": ("bool", None),
    "bool": ("bool", None),
    "numeric": ("decimal", "numeric"),
    "decimal": ("decimal", "numeric"),
    "money": ("decimal", "money"),
    "real": ("float", None),
    "double": ("double", None),
    "jsonb": ("string", "jsonb"),
    "json": ("string", "json"),
    "bytea": ("byte[]", "bytea"),
    # Tipos de red: Npgsql los mapea a tipos BCL (System.Net.*), no a string. Solo `inet` aparece en el modelo.
    "inet": ("System.Net.IPAddress", "inet"),
    "cidr": ("System.Net.IPAddress", "cidr"),
    "macaddr": ("System.Net.NetworkInformation.PhysicalAddress", "macaddr"),
    # Unica excepcion de enum nativo permitida por las reglas (§2). Se deja como string + TODO.
    "technical_data_type": ("string", None),
}

VALUE_TYPES = {"Guid", "DateTimeOffset", "DateTime", "DateOnly", "TimeOnly", "TimeSpan",
               "int", "short", "long", "bool", "decimal", "float", "double"}

# Cualquier heading de entidad (con o sin schema fisico) actua como frontera para no mezclar columnas.
RE_ENTITY = re.compile(r"^####\s+Entidad\s+`([^`]+)`\s*$")
RE_SCHEMA_IDENT = re.compile(r"^[a-z][a-z0-9_]*$")
RE_ATTR = re.compile(r"^-\s+(Clasificaci[oó]n|Estereotipos|Fuente):\s*(.*)$")
RE_ROW = re.compile(r"^\|\s*(.*?)\s*\|\s*(.*?)\s*\|\s*(.*?)\s*\|\s*(.*?)\s*\|\s*$")
RE_HDR = re.compile(r"Campo/declaraci")
RE_IDENT = re.compile(r"^[a-z][a-z0-9_]*$")


def strip_ticks(s: str) -> str:
    return s.replace("`", "").strip()


def pascal(snake: str) -> str:
    return "".join(p[:1].upper() + p[1:] for p in snake.split("_") if p)


def map_type(raw: str):
    """Devuelve (csharp_type, column_type_override, unknown_flag)."""
    t = strip_ticks(raw).lower()
    # normalizaciones: numeric(x,y) -> numeric ; character varying -> varchar
    base = re.split(r"[(\s]", t, maxsplit=1)[0]
    base = {"character": "varchar", "double": "double", "timestamp": "timestamp"}.get(base, base)
    if "double precision" in t:
        base = "double"
    if base in TYPE_MAP:
        cs, col = TYPE_MAP[base]
        # preservar precision de numeric(x,y)
        m = re.match(r"^(numeric|decimal)\s*\(([0-9]+),\s*([0-9]+)\)", t)
        if m:
            col = f"numeric({m.group(2)},{m.group(3)})"
        return cs, col, False
    return "string", None, True


def parse():
    lines = MODEL.read_text(encoding="utf-8").splitlines()
    entities = []          # {schema, table, class, stereotypes, classification, columns[], pk[]}
    unknown_types = {}     # raw -> count
    physical_hints = []    # pseudo-rows tipo PARTITION
    i, n = 0, len(lines)
    cur = None
    in_table = False
    while i < n:
        line = lines[i]
        m = RE_ENTITY.match(line)
        if m:
            if cur:
                entities.append(cur)
            raw = m.group(1).strip()
            if "." in raw:
                schema_raw, table = raw.rsplit(".", 1)
            else:
                schema_raw, table = "", raw
            schema_raw, table = schema_raw.strip(), table.strip()
            if RE_SCHEMA_IDENT.match(schema_raw):
                pg_schema = schema_raw           # schema fisico Postgres
                group = schema_raw               # clave de agrupacion / archivo
            else:
                # scope cross-schema (p.ej. "practice + authz"): el modelo NO asigna schema fisico (§5.1).
                pg_schema = None
                group = "_".join(re.findall(r"[a-z0-9]+", schema_raw.lower())) or "unassigned"
            cur = {"schema": group, "pg_schema": pg_schema, "schema_raw": schema_raw,
                   "table": table, "class": pascal(table),
                   "stereotypes": "", "classification": "", "source": "",
                   "columns": [], "pk": []}
            in_table = False
            i += 1
            continue
        if cur is not None:
            am = RE_ATTR.match(line)
            if am:
                key = am.group(1).lower()
                val = strip_ticks(am.group(2))
                if key.startswith("clasific"):
                    cur["classification"] = val
                elif key == "estereotipos":
                    cur["stereotypes"] = val
                elif key == "fuente":
                    cur["source"] = val
                i += 1
                continue
            if RE_HDR.search(line):
                in_table = True
                i += 2  # saltar header + separador
                continue
            if in_table:
                rm = RE_ROW.match(line)
                if rm and not line.strip().startswith("|---"):
                    field = strip_ticks(rm.group(1))
                    rawtype = rm.group(2)
                    required = strip_ticks(rm.group(3)).lower().startswith("s")
                    constraints = strip_ticks(rm.group(4))
                    if not RE_IDENT.match(field):
                        # pseudo-directiva (PARTITION, etc.) -> pista fisica, no columna
                        physical_hints.append({"schema": cur["schema"], "table": cur["table"],
                                               "raw": field, "detail": rawtype})
                        i += 1
                        continue
                    cs, col, unk = map_type(rawtype)
                    if unk:
                        unknown_types[strip_ticks(rawtype)] = unknown_types.get(strip_ticks(rawtype), 0) + 1
                    is_pk = "PK" in constraints.upper()
                    is_fk = "FK" in constraints.upper()
                    cur["columns"].append({
                        "name": field, "prop": pascal(field), "cs": cs, "col": col,
                        "required": required, "pk": is_pk, "fk": is_fk,
                        "raw": strip_ticks(rawtype), "constraints": constraints,
                    })
                    if is_pk:
                        cur["pk"].append(field)
                    i += 1
                    continue
                else:
                    in_table = False
        i += 1
    if cur:
        entities.append(cur)

    # solo entidades canonicas schema-bound (excluye stubs externos y overlays)
    kept = [e for e in entities if "schema-bound" in e["classification"].lower() and e["columns"]]
    return kept, unknown_types, physical_hints


def classify_markers(e):
    st = e["stereotypes"].upper()
    append_only = ("LOG" in st) or ("APPEND_ONLY" in st) or ("APPEND-ONLY" in st)
    cols = {c["name"] for c in e["columns"]}
    auditable = {"created_at", "updated_at", "row_version"}.issubset(cols)
    tenant = "tenant_id" in cols
    markers = []
    if append_only:
        markers.append("IAppendOnly")
    elif auditable:
        markers.append("IAuditable")
    else:
        markers.append("IEntity")
    if tenant:
        markers.append("ITenantScoped")
    return markers, append_only, auditable, tenant


def csharp_prop_type(c):
    t = c["cs"]
    if c["required"]:
        return t if t in VALUE_TYPES else t  # ref types requeridos -> non-null con = null!;
    # opcional
    return t + "?" if t in VALUE_TYPES else t + "?"


def gen_entities(entities):
    by_schema = {}
    for e in entities:
        by_schema.setdefault(e["schema"], []).append(e)
    for schema, ents in sorted(by_schema.items()):
        ns = f"Salud.Domain.Schemas.{pascal(schema)}"
        out = []
        pg = ents[0].get("pg_schema")
        schema_line = (f"// Schema Postgres: {pg}." if pg else
                       f"// Scope cross-schema SIN schema fisico asignado: '{ents[0]['schema_raw']}'"
                       f" (decision abierta §5.1 — no inventar ubicacion).")
        out.append("// <auto-generated> Generado por tools/generate.py desde el modelo v3.3.3. NO EDITAR A MANO.")
        out.append(schema_line + " Fuente de verdad: PlantUML del Anexo A (regla de oro: no inventar).")
        out.append("#nullable enable")  # los archivos <<auto-generated>> quedan fuera del contexto nullable del proyecto
        out.append("using Salud.Domain.Common;")
        out.append("")
        out.append(f"namespace {ns};")
        out.append("")
        for e in sorted(ents, key=lambda x: x["table"]):
            markers, append_only, auditable, tenant = classify_markers(e)
            out.append(f"/// <summary>Tabla <c>{schema}.{e['table']}</c>."
                       f" Estereotipos: {e['stereotypes'] or 'ninguno'}.</summary>")
            out.append(f"public class {e['class']} : {', '.join(markers)}")
            out.append("{")
            for c in e["columns"]:
                ptype = csharp_prop_type(c)
                tag = []
                if c["pk"]:
                    tag.append("PK")
                if c["fk"]:
                    tag.append("FK->TODO")  # target no cableado (ver relaciones -> decision abierta)
                comment = f"  // {c['raw']}" + (f" [{','.join(tag)}]" if tag else "")
                if c["required"] and c["cs"] not in VALUE_TYPES:
                    out.append(f"    public {ptype} {c['prop']} {{ get; set; }} = null!;{comment}")
                else:
                    out.append(f"    public {ptype} {c['prop']} {{ get; set; }}{comment}")
            out.append("}")
            out.append("")
        path = DOMAIN_DIR / f"{pascal(schema)}.cs"
        path.parent.mkdir(parents=True, exist_ok=True)
        path.write_text("\n".join(out) + "\n", encoding="utf-8")


# ---- Relaciones / FKs desde las tablas "Relaciones locales del diagrama" -----------------
# Se cablean SOLO las FKs cuyo emparejamiento relacion->columna es INEQUIVOCO. Lo ambiguo (varias
# columnas FK candidatas, p.ej. varias *_concept_id a catalog_concepts) queda como TODO(FK). No inventar.

# Tablas append-only de alto volumen que las notas HARDENING mandan particionar por tiempo (mensual).
# EF no soporta crear tablas PARTITION BY -> se excluyen de EF y las gestiona 050_partitioning.sql.
PARTITIONED_TABLES = {("platform_ops", "health_check_runs"), ("telemetry", "web_vitals")}

AUDIT_FK = {"created_by_user_id", "updated_by_user_id", "recorded_by_user_id",
            "deleted_by_user_id", "signed_off_by_user_id"}


def _sing(name):
    v = {name}
    if name.endswith("ies"):
        v.add(name[:-3] + "y")
    for suf in ("ses", "xes", "zes", "ches", "shes"):
        if name.endswith(suf):
            v.add(name[:-2])
    if name.endswith("s"):
        v.add(name[:-1])
    return v


def singular_variants(name):
    """Nombre completo + nucleo (ultimo token y ultimos dos tokens), todos singularizados.
    Permite emparejar nombres de FK acortados: code_systems -> source_id? no; catalog_concepts -> concept_id."""
    v = set()
    v |= _sing(name)
    toks = name.split("_")
    v |= _sing(toks[-1])
    if len(toks) >= 2:
        v |= _sing("_".join(toks[-2:]))
    return v


def parse_relations():
    """Lista de (schema, left, card_left, card_right, right, label) de las tablas de relaciones."""
    lines = MODEL.read_text(encoding="utf-8").splitlines()
    rels, cur_schema, in_rel = [], None, False
    i, n = 0, len(lines)
    while i < n:
        line = lines[i]
        m = RE_ENTITY.match(line)
        if m:
            raw = m.group(1).strip()
            sch = raw.rsplit(".", 1)[0].strip() if "." in raw else ""
            if RE_SCHEMA_IDENT.match(sch):
                cur_schema = sch
            else:
                cur_schema = "_".join(re.findall(r"[a-z0-9]+", sch.lower())) or cur_schema
            in_rel = False
        elif "Relaciones locales del diagrama" in line:
            in_rel = True
            i += 1
            while i < n and "Izquierda" not in lines[i]:
                i += 1
            i += 2
            continue
        elif in_rel:
            if line.strip().startswith("|"):
                cells = [c.strip().strip("`").strip() for c in line.strip().strip("|").split("|")]
                if len(cells) >= 6 and not line.strip().startswith("|---"):
                    rels.append((cur_schema, cells[0], cells[1].lower(), cells[3].lower(), cells[4], cells[5]))
            elif line.strip() == "" or line.startswith("#"):
                in_rel = False
        i += 1
    return rels


def resolve_relationships(entities):
    """Devuelve (wirings, todos).
    wirings: {(schema,table): [ {fk_prop, fk_col, prin_fq, dep_fq, required, kind} ]}
    todos:   [(schema, rel_str, motivo)]  (relaciones no cableadas)."""
    from collections import defaultdict
    by_st, t2s = {}, defaultdict(list)
    for e in entities:
        by_st[(e["schema"], e["table"])] = e
        t2s[e["table"]].append(e)

    def resolve(schema, name):
        if (schema, name) in by_st:
            return by_st[(schema, name)]
        c = t2s.get(name, [])
        return c[0] if len(c) == 1 else None

    def is_view(e):
        return e["table"].endswith("_view") or e["table"].endswith("_v")

    def fq(e):
        return f'Salud.Domain.Schemas.{pascal(e["schema"])}.{e["class"]}'

    def match_fk(dep, ptable):
        variants = singular_variants(ptable)
        hits = []
        for c in dep["columns"]:
            nm = c["name"]
            if not nm.endswith("_id") or nm in AUDIT_FK or not c["fk"]:
                continue
            stem = nm[:-3]
            if stem in variants or any(stem.endswith("_" + v) for v in variants):
                hits.append(nm)
        return hits

    wirings = defaultdict(list)
    claimed = defaultdict(dict)  # (schema,table) -> {fk_col: prin_fq}
    todos = []

    def add(dep, prin, fk_col, kind):
        key = (dep["schema"], dep["table"])
        prin_fq = fq(prin)
        if fk_col in claimed[key]:
            if claimed[key][fk_col] != prin_fq:
                todos.append((dep["schema"], f'{dep["table"]}.{fk_col}',
                              "columna FK reclamada por 2 principales"))
            return
        claimed[key][fk_col] = prin_fq
        req = next((c["required"] for c in dep["columns"] if c["name"] == fk_col), False)
        wirings[key].append({"fk_prop": pascal(fk_col), "fk_col": fk_col, "prin_fq": prin_fq,
                             "dep_fq": fq(dep), "required": req, "kind": kind})

    for (schema, left, cl, cr, right, label) in parse_relations():
        lent, rent = resolve(schema, left), resolve(schema, right)
        if lent is None or rent is None:
            todos.append((schema, f"{left} -> {right}", "entidad no resuelta (stub/cross-schema)"))
            continue
        lmany, rmany = "muchos" in cl, "muchos" in cr
        if lmany and rmany:
            todos.append((schema, f"{left} <-> {right}", "muchos-a-muchos (requiere tabla de union)"))
            continue
        if not lmany and not rmany:  # 1:1
            done = False
            for dep, prin in ((rent, lent), (lent, rent)):
                hits = match_fk(dep, prin["table"])
                if len(hits) == 1 and len(prin["pk"]) == 1 and not is_view(dep):
                    add(dep, prin, hits[0], "one")
                    done = True
                    break
            if not done:
                todos.append((schema, f"{left} 1--1 {right}", "1:1 sin FK inequivoca"))
            continue
        dep, prin = (rent, lent) if rmany else (lent, rent)
        if is_view(dep):
            todos.append((dep["schema"], f'{prin["table"]} -> {dep["table"]}', "dependiente es vista"))
            continue
        if len(prin["pk"]) != 1:
            todos.append((dep["schema"], f'{prin["table"]} -> {dep["table"]}', "principal sin PK simple"))
            continue
        hits = match_fk(dep, prin["table"])
        if len(hits) == 1:
            add(dep, prin, hits[0], "many")
        elif len(hits) > 1:
            todos.append((dep["schema"], f'{prin["table"]} -> {dep["schema"]}.{dep["table"]}',
                          f"ambiguo: {hits}"))
        else:
            todos.append((dep["schema"], f'{prin["table"]} -> {dep["schema"]}.{dep["table"]}',
                          "sin match de columna FK"))
    return wirings, todos


def add_convention_fks(entities, wirings):
    """Pase rule-based (§2): toda *_concept_id -> terminology.catalog_concepts y todo *_user_id/*_by_user_id
    -> iam.users. Son FKs por convención, no por las tablas de relaciones. Dedupe vs. lo ya cableado."""
    cc = next((e for e in entities if e["schema"] == "terminology" and e["table"] == "catalog_concepts"), None)
    usr = next((e for e in entities if e["schema"] == "iam" and e["table"] == "users"), None)
    if not cc or not usr:
        return 0
    cc_fq = f'Salud.Domain.Schemas.{pascal(cc["schema"])}.{cc["class"]}'
    usr_fq = f'Salud.Domain.Schemas.{pascal(usr["schema"])}.{usr["class"]}'
    claimed = set()
    for (sch, tbl), lst in wirings.items():
        for w in lst:
            claimed.add((sch, tbl, w["fk_col"]))
    added = 0
    for e in entities:
        if e["table"].endswith("_view") or e["table"].endswith("_v"):
            continue
        dep_fq = f'Salud.Domain.Schemas.{pascal(e["schema"])}.{e["class"]}'
        for c in e["columns"]:
            nm = c["name"]
            if not c["fk"]:
                continue
            if nm.endswith("_concept_id"):
                prin_fq = cc_fq
            elif nm.endswith("_user_id") or nm == "user_id":
                prin_fq = usr_fq
            else:
                continue
            if (e["schema"], e["table"], nm) in claimed:
                continue
            claimed.add((e["schema"], e["table"], nm))
            wirings.setdefault((e["schema"], e["table"]), []).append(
                {"fk_prop": pascal(nm), "fk_col": nm, "prin_fq": prin_fq, "dep_fq": dep_fq,
                 "required": c["required"], "kind": "many", "conv": True})
            added += 1
    return added


def add_name_based_fks(entities, wirings):
    """3.er pase: cablear FKs entidad-a-entidad remanentes cuyo nombre identifica INEQUIVOCAMENTE una tabla.
    Matching preciso por nombre COMPLETO de tabla (no ultimo token): exacto (stem==tabla singular) tiene
    prioridad; si no, sufijo (stem termina en _<tabla singular completa>). Ambiguo o multi-schema -> se omite.
    Devuelve (added, ambiguous_list)."""
    from collections import defaultdict
    real = [e for e in entities if not (e["table"].endswith("_view") or e["table"].endswith("_v"))]
    by_name = defaultdict(list)
    for e in real:
        by_name[e["table"]].append(e)

    def resolve_target(stem):
        # exacto: nombre de tabla (o su singular) == stem
        exact = [t for t in by_name if stem == t or stem in _sing(t)]
        if len(exact) == 1:
            cand = exact[0]
        elif len(exact) > 1:
            return None, "exacto ambiguo"
        else:
            # sufijo con el nombre COMPLETO singular de la tabla
            suf = []
            for t in by_name:
                if any(stem.endswith("_" + sv) for sv in _sing(t)):
                    suf.append(t)
            if len(suf) == 1:
                cand = suf[0]
            elif len(suf) > 1:
                return None, f"sufijo ambiguo {sorted(suf)}"
            else:
                return None, "sin match"
        # el nombre de tabla debe existir en UN solo schema y con PK simple
        tents = by_name[cand]
        if len(tents) != 1:
            return None, "tabla en varios schemas"
        te = tents[0]
        if len(te["pk"]) != 1:
            return None, "target sin PK simple"
        return te, None

    claimed = set()
    for (sch, tbl), lst in wirings.items():
        for w in lst:
            claimed.add((sch, tbl, w["fk_col"]))
    added, ambiguous = 0, []
    for e in real:
        dep_fq = f'Salud.Domain.Schemas.{pascal(e["schema"])}.{e["class"]}'
        for c in e["columns"]:
            if not c["fk"]:
                continue
            nm = c["name"]
            if nm.endswith("_concept_id") or nm.endswith("_user_id") or nm == "user_id":
                continue
            if (e["schema"], e["table"], nm) in claimed:
                continue
            te, why = resolve_target(nm[:-3])
            if te is None:
                ambiguous.append((e["schema"], e["table"], nm, why))
                continue
            claimed.add((e["schema"], e["table"], nm))
            wirings.setdefault((e["schema"], e["table"]), []).append(
                {"fk_prop": pascal(nm), "fk_col": nm,
                 "prin_fq": f'Salud.Domain.Schemas.{pascal(te["schema"])}.{te["class"]}',
                 "dep_fq": dep_fq, "required": c["required"], "kind": "many", "name_based": True})
            added += 1
    return added, ambiguous


def gen_configs(entities, wirings=None, rel_todos=None):
    wirings = wirings or {}
    rel_todos = rel_todos or []
    todos_by_schema = {}
    for (sch, rel, motivo) in rel_todos:
        todos_by_schema.setdefault(sch, []).append((rel, motivo))
    by_schema = {}
    for e in entities:
        by_schema.setdefault(e["schema"], []).append(e)
    for schema, ents in sorted(by_schema.items()):
        dom_ns = f"Salud.Domain.Schemas.{pascal(schema)}"
        out = []
        out.append("// <auto-generated> Generado por tools/generate.py desde el modelo v3.3.3. NO EDITAR A MANO.")
        out.append("#nullable enable")
        out.append("using Microsoft.EntityFrameworkCore;")
        out.append("using Microsoft.EntityFrameworkCore.Metadata.Builders;")
        out.append(f"using {dom_ns};")
        out.append("")
        out.append("namespace Salud.Infrastructure.Configurations;")
        out.append("")
        for e in sorted(ents, key=lambda x: x["table"]):
            _, append_only, auditable, tenant = classify_markers(e)
            cls = e["class"]
            pg = e.get("pg_schema")
            is_view = e["table"].endswith("_view") or e["table"].endswith("_v")
            # Tablas particionadas por tiempo (HARDENING): EF no puede crear tablas PARTITION BY, asi que se
            # excluyen de las migraciones EF y las gestiona db/migrations/050_partitioning.sql (SQL crudo).
            excluded = (pg, e["table"]) in PARTITIONED_TABLES
            # ToTable/ToView: con schema fisico si el modelo lo declara; si no (cross-schema §5.1), sin schema + TODO.
            def maptbl(kind):
                if pg and excluded and kind == "ToTable":
                    return (f'        b.{kind}("{e["table"]}", "{pg}", t => t.ExcludeFromMigrations());'
                            f'  // PARTITION BY (HARDENING) via 050_partitioning.sql; EF no gestiona su DDL.')
                if pg:
                    return f'        b.{kind}("{e["table"]}", "{pg}");'
                return (f'        b.{kind}("{e["table"]}");'
                        f'  // TODO(SCHEMA §5.1): scope \'{e["schema_raw"]}\' sin schema fisico. No inventar (practice vs authz).')
            # Nombre de la config prefijado por schema: el namespace de configs es plano y dos schemas
            # pueden tener la misma clase de entidad (p.ej. billing.insurance_claims e insurance.insurance_claims).
            cfg = f"{pascal(schema)}{cls}Configuration"
            out.append(f"public sealed class {cfg} : IEntityTypeConfiguration<{cls}>")
            out.append("{")
            out.append(f"    public void Configure(EntityTypeBuilder<{cls}> b)")
            out.append("    {")
            if e["pk"]:
                out.append(maptbl("ToTable"))
                if len(e["pk"]) == 1:
                    out.append(f'        b.HasKey(x => x.{pascal(e["pk"][0])});')
                else:
                    keys = ", ".join(f"x.{pascal(k)}" for k in e["pk"])
                    out.append(f"        b.HasKey(x => new {{ {keys} }});")
            elif is_view:
                # Proyeccion/vista: sin PK. Definicion del SQL de la vista = decision fisica abierta (TODO).
                out.append("        b.HasNoKey();")
                out.append(maptbl("ToView"))
                out.append("        // TODO(VIEW): definir el SELECT de la vista/materialized view (no lo declara el modelo logico).")
            else:
                # Sin PK y sin sufijo de vista (p.ej. agregado derivado REC 3.3). No inventar PK.
                out.append("        b.HasNoKey();")
                out.append(maptbl("ToTable"))
                out.append("        // TODO(PK): el modelo no declara PK. Confirmar si es tabla-agregado (trigger/recompute) o vista. No inventar.")
            for c in e["columns"]:
                parts = [f'b.Property(x => x.{c["prop"]}).HasColumnName("{c["name"]}")']
                if c["col"]:
                    parts.append(f'.HasColumnType("{c["col"]}")')
                if c["required"]:
                    parts.append(".IsRequired()")
                out.append("        " + "".join(parts) + ";")
            # row_version -> token de concurrencia (locking optimista, entero incremental)
            if any(c["name"] == "row_version" for c in e["columns"]):
                out.append("        b.Property(x => x.RowVersion).IsConcurrencyToken();")
            if append_only:
                out.append("        // TODO(APPEND_ONLY): prohibir UPDATE/DELETE via interceptor + trigger DDL. Regla §2.")
            if tenant:
                out.append("        // TODO(RLS): habilitar Row-Level Security por tenant_id (decision fisica §5).")
            # columnas polimorficas (*_type, *_id) / (*_type_concept_id, *_id) sin FK -> CHECK+trigger (REC 3.1).
            # Solo cuenta como discriminador si existe el *_id emparejado; asi NO se marca mime_type, media_type, etc.
            colnames = {c["name"] for c in e["columns"]}
            poly = []
            for c in e["columns"]:
                nm = c["name"]
                if nm.endswith("_type"):
                    prefix = nm[:-len("_type")]
                elif nm.endswith("_type_concept_id"):
                    prefix = nm[:-len("_type_concept_id")]
                else:
                    continue
                if f"{prefix}_id" in colnames:
                    poly.append(nm)
            if poly:
                out.append(f"        // TODO(POLY REC 3.1): discriminador(es) {poly} sin FK real -> value_set cerrado + CHECK + trigger.")
            # Relaciones / FKs cableadas desde las tablas de relaciones del modelo (emparejamiento inequivoco).
            # Sin navigation properties (entidades limpias). ON DELETE = Restrict: la accion referencial es
            # una decision fisica §11 (no inventar cascadas); Restrict es el default inerte.
            for w in sorted(wirings.get((schema, e["table"]), []), key=lambda x: x["fk_col"]):
                req = "true" if w["required"] else "false"
                if w["kind"] == "one":
                    out.append(f'        b.HasOne<{w["prin_fq"]}>().WithOne()')
                    out.append(f'         .HasForeignKey<{w["dep_fq"]}>(x => x.{w["fk_prop"]})')
                    out.append(f'         .IsRequired({req}).OnDelete(DeleteBehavior.Restrict);  // {w["fk_col"]} (1:1)')
                else:
                    out.append(f'        b.HasOne<{w["prin_fq"]}>().WithMany()')
                    out.append(f'         .HasForeignKey(x => x.{w["fk_prop"]})')
                    out.append(f'         .IsRequired({req}).OnDelete(DeleteBehavior.Restrict);  // {w["fk_col"]}')
            out.append("    }")
            out.append("}")
            out.append("")
        # Relaciones NO cableadas de este schema (ambiguas / m:n / stubs): TODO(FK), no se dropean en silencio.
        stodos = todos_by_schema.get(schema, [])
        if stodos:
            out.append(f"// TODO(FK) — {len(stodos)} relaciones de '{schema}' sin cablear (resolver a mano; ver docs/RELATIONS_REPORT.md):")
            for (rel, motivo) in sorted(stodos):
                out.append(f"//   {rel}  ::  {motivo}")
            out.append("")
        path = CONFIG_DIR / f"{pascal(schema)}Configurations.cs"
        path.parent.mkdir(parents=True, exist_ok=True)
        path.write_text("\n".join(out) + "\n", encoding="utf-8")


def gen_dbcontext(entities):
    schemas = sorted({e["pg_schema"] for e in entities if e.get("pg_schema")})
    out = []
    out.append("// <auto-generated-partial> DbContext base. Editar overrides en SaludDbContext.Manual.cs si hace falta.")
    out.append("using Microsoft.EntityFrameworkCore;")
    out.append("")
    out.append("namespace Salud.Infrastructure;")
    out.append("")
    out.append("public partial class SaludDbContext : DbContext")
    out.append("{")
    out.append("    public SaludDbContext(DbContextOptions<SaludDbContext> options) : base(options) { }")
    out.append("")
    out.append("    protected override void OnModelCreating(ModelBuilder modelBuilder)")
    out.append("    {")
    out.append("        base.OnModelCreating(modelBuilder);")
    out.append("        // Registra las ~587 entidades via sus IEntityTypeConfiguration generadas.")
    out.append("        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SaludDbContext).Assembly);")
    out.append("        // Acceso: context.Set<Salud.Domain.Schemas.Iam.Users>(). No se generan DbSet nombrados")
    out.append("        // para evitar colisiones de nombre de tabla entre schemas (p.ej. varias 'notifications').")
    out.append("    }")
    out.append("")
    out.append(f"    // Schemas Postgres cubiertos ({len(schemas)}): " + ", ".join(schemas))
    out.append("}")
    (ROOT / "src" / "Salud.Infrastructure" / "SaludDbContext.cs").write_text(
        "\n".join(out) + "\n", encoding="utf-8")


def gen_relations_report(entities, wirings, todos, rel_wired=0, conv_wired=0, name_wired=0):
    wired = sum(len(v) for v in wirings.values())
    lines = []
    lines.append("# Reporte de relaciones / FKs\n")
    lines.append("FKs cableadas sin navigation properties, `ON DELETE Restrict` (la accion referencial es")
    lines.append("decision fisica §11). Regla de oro: no inventar. Tres pases:\n")
    lines.append(f"1. **Tablas de relaciones** (emparejamiento inequivoco relacion->columna): **{rel_wired}** FKs.")
    lines.append(f"2. **Rule-based §2** (`*_concept_id`->`terminology.catalog_concepts`, `*_user_id`->`iam.users`): "
                 f"**{conv_wired}** FKs.")
    lines.append(f"3. **Por nombre** (columna `*_id` cuyo nombre identifica INEQUIVOCAMENTE una tabla, "
                 f"match por nombre completo): **{name_wired}** FKs.")
    lines.append(f"- **TOTAL FKs cableadas:** {wired}")
    lines.append(f"- **Relaciones de las tablas sin emparejar (TODO):** {len(todos)} — muchas ya quedan CUBIERTAS")
    lines.append("  por el pase rule-based (p.ej. las ambiguas por multiples `*_concept_id`). Se listan abajo como")
    lines.append("  referencia del emparejamiento 1:1 que no fue inequivoco, no como FKs faltantes.\n")
    lines.append("> Indices: EF crea un indice por FK. Los indices de columnas de auditoria "
                 "(`created_by_user_id`/`updated_by_user_id`) son de bajo valor y su poda es decision de tuning §11.\n")
    lines.append("## Por que quedan TODO (no se adivina)\n")
    from collections import Counter
    motivos = Counter(m for (_, _, m) in todos)
    lines.append("| Motivo | Nº |")
    lines.append("|---|---:|")
    for m, c in motivos.most_common():
        lines.append(f"| {m} | {c} |")
    lines.append("\n## Relaciones sin cablear (por schema)\n")
    by_s = {}
    for (s, rel, m) in todos:
        by_s.setdefault(s, []).append((rel, m))
    for s in sorted(by_s):
        lines.append(f"### {s}")
        for (rel, m) in sorted(by_s[s]):
            lines.append(f"- `{rel}` — {m}")
        lines.append("")
    (ROOT / "docs" / "RELATIONS_REPORT.md").write_text("\n".join(lines) + "\n", encoding="utf-8")
    return wired


def main():
    entities, unknown, hints = parse()
    wirings, rel_todos = resolve_relationships(entities)
    rel_wired = sum(len(v) for v in wirings.values())
    conv_wired = add_convention_fks(entities, wirings)
    name_wired, name_ambig = add_name_based_fks(entities, wirings)
    print(f"fk name-based wired={name_wired}  ambiguos/sin-match={len(name_ambig)}")
    gen_entities(entities)
    gen_configs(entities, wirings, rel_todos)
    gen_dbcontext(entities)
    wired = gen_relations_report(entities, wirings, rel_todos, rel_wired, conv_wired, name_wired)
    phys_schemas = sorted({e["pg_schema"] for e in entities if e.get("pg_schema")})
    inv = {
        "entity_count": len(entities),
        "physical_schema_count": len(phys_schemas),
        "field_count": sum(len(e["columns"]) for e in entities),
        "physical_schemas": phys_schemas,
        "cross_schema_unassigned": sorted(f'{e["schema_raw"]}::{e["table"]}' for e in entities
                                          if not e.get("pg_schema")),
        "per_schema": {s: sum(1 for e in entities if e["schema"] == s)
                       for s in sorted({e["schema"] for e in entities})},
        "unknown_types": unknown,
        "physical_hints": hints,
        "append_only": sorted(f'{e["schema"]}.{e["table"]}' for e in entities
                              if classify_markers(e)[1]),
        "tenant_scoped": sorted(f'{e["schema"]}.{e["table"]}' for e in entities
                                if classify_markers(e)[3]),
        "pk_less": sorted(f'{e["schema"]}.{e["table"]}' for e in entities if not e["pk"]),
        "composite_pk": sorted(f'{e["schema"]}.{e["table"]}' for e in entities if len(e["pk"]) > 1),
    }
    inv["fk_wired"] = wired
    inv["fk_todo"] = len(rel_todos)
    (ROOT / "tools" / "inventory.json").write_text(json.dumps(inv, indent=2, ensure_ascii=False),
                                                   encoding="utf-8")
    print(f"entities={inv['entity_count']} schemas={inv['physical_schema_count']} fields={inv['field_count']}")
    print("unknown_types=", unknown)
    print("append_only=", len(inv["append_only"]), " tenant_scoped=", len(inv["tenant_scoped"]))
    print(f"fk_wired={wired} fk_todo={len(rel_todos)}")


if __name__ == "__main__":
    main()
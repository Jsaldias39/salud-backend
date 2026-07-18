#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
Genera el DDL de Row-Level Security (RLS) por tenant desde el modelo v3.3.3.

Regla §2/§3: toda tabla tenant-scoped (con `tenant_id`) filtra por tenant + RLS. Esto es DDL FISICO
(EF no lo gestiona) y se aplica DESPUES de las migraciones EF.

IMPORTANTE: los superusuarios de Postgres IGNORAN la RLS. Por eso se crea un rol de aplicacion
`salud_app` (NO superusuario) al que las policies si aplican. La app debe conectar como `salud_app`;
las migraciones/admin siguen con `postgres` (bypass, correcto para DDL).

Salida:
  db/migrations/019_app_role.sql      -- rol de app + grants (idempotente)
  db/migrations/020_rls_policies.sql  -- ENABLE/FORCE RLS + policy tenant_isolation por tabla
"""
import importlib.util
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
spec = importlib.util.spec_from_file_location("g", ROOT / "tools" / "generate.py")
g = importlib.util.module_from_spec(spec); spec.loader.exec_module(g)

APP_ROLE = "salud_app"
APP_PASSWORD_PLACEHOLDER = "CHANGE_ME_salud_app"  # dev: cambiar con ALTER ROLE ... PASSWORD

entities, _, _ = g.parse()

# tablas tenant-scoped con su schema FISICO (pg_schema, o 'public' para el scope cross-schema §5.1)
tenant_tables = []
phys_schemas = set()
for e in entities:
    if e["table"].endswith("_view") or e["table"].endswith("_v"):
        continue  # las vistas no llevan RLS propia
    tenant = g.classify_markers(e)[3]
    if tenant:
        phys = e.get("pg_schema") or "public"
        tenant_tables.append((phys, e["table"]))
        phys_schemas.add(phys)
tenant_tables.sort()
all_phys_schemas = sorted({e.get("pg_schema") or "public" for e in entities})

# ---- 019_app_role.sql ----
role = []
role.append("-- =============================================================================")
role.append("-- SALUD — 019_app_role.sql  (idempotente)")
role.append(f"-- Rol de aplicacion NO superusuario '{APP_ROLE}': las policies RLS SI le aplican.")
role.append("-- La app debe conectar con este rol. Admin/migraciones = postgres (bypass RLS).")
role.append("-- =============================================================================")
role.append("")
role.append("DO $$")
role.append("BEGIN")
role.append(f"  IF NOT EXISTS (SELECT 1 FROM pg_roles WHERE rolname = '{APP_ROLE}') THEN")
role.append(f"    CREATE ROLE {APP_ROLE} LOGIN PASSWORD '{APP_PASSWORD_PLACEHOLDER}'")
role.append("      NOSUPERUSER NOCREATEDB NOCREATEROLE NOBYPASSRLS;")
role.append("  END IF;")
role.append("END $$;")
role.append("")
role.append("-- Grants: uso de schemas + CRUD sobre tablas existentes y futuras.")
for s in all_phys_schemas:
    role.append(f"GRANT USAGE ON SCHEMA {s} TO {APP_ROLE};")
    role.append(f"GRANT SELECT, INSERT, UPDATE, DELETE ON ALL TABLES IN SCHEMA {s} TO {APP_ROLE};")
    role.append(f"GRANT USAGE, SELECT ON ALL SEQUENCES IN SCHEMA {s} TO {APP_ROLE};")
    role.append(f"ALTER DEFAULT PRIVILEGES IN SCHEMA {s} "
                f"GRANT SELECT, INSERT, UPDATE, DELETE ON TABLES TO {APP_ROLE};")
    role.append(f"ALTER DEFAULT PRIVILEGES IN SCHEMA {s} GRANT USAGE, SELECT ON SEQUENCES TO {APP_ROLE};")
role.append("")
role.append("-- NOTA: cambiar la contrasena del rol antes de cualquier uso real:")
role.append(f"--   ALTER ROLE {APP_ROLE} PASSWORD '...';")
(ROOT / "db" / "migrations" / "019_app_role.sql").write_text("\n".join(role) + "\n", encoding="utf-8")

# ---- 020_rls_policies.sql ----
rls = []
rls.append("-- =============================================================================")
rls.append("-- SALUD — 020_rls_policies.sql  (idempotente)")
rls.append(f"-- RLS por tenant en las {len(tenant_tables)} tablas tenant-scoped (columna tenant_id). Regla §2/§3.")
rls.append("--")
rls.append("-- Policy default-DENY: si no se fijo app.tenant_id (system jobs), no se ve ninguna fila.")
rls.append("-- El session var lo fija TenantRlsConnectionInterceptor (SET app.tenant_id) por conexion.")
rls.append("-- WITH CHECK impide insertar/mover filas hacia otro tenant.")
rls.append("--")
rls.append("-- TODO(§2): lo FINANCIERO se scopea ADEMAS por practice.practices.id — refinamiento pendiente,")
rls.append("--           requiere un segundo session var (app.practice_id) y la lista de tablas financieras.")
rls.append("-- TODO: conexiones de sistema multi-tenant -> usar un rol con BYPASSRLS dedicado (no inventado aqui).")
rls.append("-- =============================================================================")
rls.append("")
for (s, t) in tenant_tables:
    fq = f"{s}.{t}"
    rls.append(f"ALTER TABLE {fq} ENABLE ROW LEVEL SECURITY;")
    rls.append(f"ALTER TABLE {fq} FORCE ROW LEVEL SECURITY;")
    rls.append(f"DROP POLICY IF EXISTS tenant_isolation ON {fq};")
    rls.append(f"CREATE POLICY tenant_isolation ON {fq}")
    rls.append("  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)")
    rls.append("  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);")
    rls.append("")
(ROOT / "db" / "migrations" / "020_rls_policies.sql").write_text("\n".join(rls) + "\n", encoding="utf-8")

print(f"tenant_scoped_tables={len(tenant_tables)}  physical_schemas_with_tenant={len(phys_schemas)}")
print("schemas con tablas tenant-scoped:", ", ".join(sorted(phys_schemas)))
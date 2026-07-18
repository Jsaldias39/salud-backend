-- =============================================================================
-- SALUD v3.3.3 — 000_create_schemas.sql
-- Crea los 38 schemas Postgres del modelo. Se aplica ANTES de la migración inicial de EF Core.
-- Regla de oro: no inventar. Solo se crean los schemas declarados en §5 del modelo.
-- =============================================================================

-- Extensiones base (idempotentes). pgcrypto/uuid-ossp para gen_random_uuid() en defaults de PK.
CREATE EXTENSION IF NOT EXISTS pgcrypto;
-- TODO(PostGIS §5): habilitar SOLO cuando se confirme la decisión geoespacial (radar 5 km CU-07/20).
--   CREATE EXTENSION IF NOT EXISTS postgis;

-- Los 38 schemas del catálogo (§5). Orden alfabético; las dependencias las resuelven las FKs, no el orden de CREATE SCHEMA.
CREATE SCHEMA IF NOT EXISTS accounting;
CREATE SCHEMA IF NOT EXISTS ads;
CREATE SCHEMA IF NOT EXISTS audit;
CREATE SCHEMA IF NOT EXISTS auth_providers;
CREATE SCHEMA IF NOT EXISTS authz;
CREATE SCHEMA IF NOT EXISTS billing;
CREATE SCHEMA IF NOT EXISTS chart;
CREATE SCHEMA IF NOT EXISTS clinical;
CREATE SCHEMA IF NOT EXISTS clinical_ext;
CREATE SCHEMA IF NOT EXISTS common;
CREATE SCHEMA IF NOT EXISTS community;
CREATE SCHEMA IF NOT EXISTS consent;
CREATE SCHEMA IF NOT EXISTS diagnostics;
CREATE SCHEMA IF NOT EXISTS directory;
CREATE SCHEMA IF NOT EXISTS erp;
CREATE SCHEMA IF NOT EXISTS forms;
CREATE SCHEMA IF NOT EXISTS geo;
CREATE SCHEMA IF NOT EXISTS health_context;
CREATE SCHEMA IF NOT EXISTS iam;
CREATE SCHEMA IF NOT EXISTS identity_assurance;
CREATE SCHEMA IF NOT EXISTS insurance;
CREATE SCHEMA IF NOT EXISTS integrations;
CREATE SCHEMA IF NOT EXISTS messaging;
CREATE SCHEMA IF NOT EXISTS organization_extensions;
CREATE SCHEMA IF NOT EXISTS payments;
CREATE SCHEMA IF NOT EXISTS pharmacy;
CREATE SCHEMA IF NOT EXISTS platform_ops;
CREATE SCHEMA IF NOT EXISTS practice;
CREATE SCHEMA IF NOT EXISTS profiles;
CREATE SCHEMA IF NOT EXISTS qa_lab;
CREATE SCHEMA IF NOT EXISTS read_models;
CREATE SCHEMA IF NOT EXISTS reporting;
CREATE SCHEMA IF NOT EXISTS scheduling;
CREATE SCHEMA IF NOT EXISTS system_context;
CREATE SCHEMA IF NOT EXISTS system_ops;
CREATE SCHEMA IF NOT EXISTS telemetry;
CREATE SCHEMA IF NOT EXISTS terminology;
CREATE SCHEMA IF NOT EXISTS tracking;

-- NOTA(§5.1): las 7 entidades de scope cross-schema `practice + authz` (diagram_29_delegated_access)
-- NO tienen schema físico asignado por el modelo. Su ubicación (practice vs authz vs un schema propio)
-- es una DECISIÓN ABIERTA — no se inventa aquí. Ver docs/OPEN_PHYSICAL_DECISIONS.md.
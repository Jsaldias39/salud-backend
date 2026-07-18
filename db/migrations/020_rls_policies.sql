-- =============================================================================
-- SALUD — 020_rls_policies.sql  (idempotente)
-- RLS por tenant en las 99 tablas tenant-scoped (columna tenant_id). Regla §2/§3.
--
-- Policy default-DENY: si no se fijo app.tenant_id (system jobs), no se ve ninguna fila.
-- El session var lo fija TenantRlsConnectionInterceptor (SET app.tenant_id) por conexion.
-- WITH CHECK impide insertar/mover filas hacia otro tenant.
--
-- TODO(§2): lo FINANCIERO se scopea ADEMAS por practice.practices.id — refinamiento pendiente,
--           requiere un segundo session var (app.practice_id) y la lista de tablas financieras.
-- TODO: conexiones de sistema multi-tenant -> usar un rol con BYPASSRLS dedicado (no inventado aqui).
-- =============================================================================

ALTER TABLE ads.ad_partners ENABLE ROW LEVEL SECURITY;
ALTER TABLE ads.ad_partners FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON ads.ad_partners;
CREATE POLICY tenant_isolation ON ads.ad_partners
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE ads.business_managers ENABLE ROW LEVEL SECURITY;
ALTER TABLE ads.business_managers FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON ads.business_managers;
CREATE POLICY tenant_isolation ON ads.business_managers
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE audit.audit_log ENABLE ROW LEVEL SECURITY;
ALTER TABLE audit.audit_log FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON audit.audit_log;
CREATE POLICY tenant_isolation ON audit.audit_log
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE audit.data_access_log ENABLE ROW LEVEL SECURITY;
ALTER TABLE audit.data_access_log FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON audit.data_access_log;
CREATE POLICY tenant_isolation ON audit.data_access_log
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE audit.tenants_history ENABLE ROW LEVEL SECURITY;
ALTER TABLE audit.tenants_history FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON audit.tenants_history;
CREATE POLICY tenant_isolation ON audit.tenants_history
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE auth_providers.federated_login_attempts ENABLE ROW LEVEL SECURITY;
ALTER TABLE auth_providers.federated_login_attempts FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON auth_providers.federated_login_attempts;
CREATE POLICY tenant_isolation ON auth_providers.federated_login_attempts
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE auth_providers.identity_providers ENABLE ROW LEVEL SECURITY;
ALTER TABLE auth_providers.identity_providers FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON auth_providers.identity_providers;
CREATE POLICY tenant_isolation ON auth_providers.identity_providers
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE auth_providers.provider_tenant_bindings ENABLE ROW LEVEL SECURITY;
ALTER TABLE auth_providers.provider_tenant_bindings FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON auth_providers.provider_tenant_bindings;
CREATE POLICY tenant_isolation ON auth_providers.provider_tenant_bindings
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE auth_providers.provisioning_rules ENABLE ROW LEVEL SECURITY;
ALTER TABLE auth_providers.provisioning_rules FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON auth_providers.provisioning_rules;
CREATE POLICY tenant_isolation ON auth_providers.provisioning_rules
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE authz.access_policies ENABLE ROW LEVEL SECURITY;
ALTER TABLE authz.access_policies FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON authz.access_policies;
CREATE POLICY tenant_isolation ON authz.access_policies
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE authz.clinical_access_grants ENABLE ROW LEVEL SECURITY;
ALTER TABLE authz.clinical_access_grants FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON authz.clinical_access_grants;
CREATE POLICY tenant_isolation ON authz.clinical_access_grants
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE authz.resource_scope_grants ENABLE ROW LEVEL SECURITY;
ALTER TABLE authz.resource_scope_grants FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON authz.resource_scope_grants;
CREATE POLICY tenant_isolation ON authz.resource_scope_grants
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE authz.roles ENABLE ROW LEVEL SECURITY;
ALTER TABLE authz.roles FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON authz.roles;
CREATE POLICY tenant_isolation ON authz.roles
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE authz.user_permission_grants ENABLE ROW LEVEL SECURITY;
ALTER TABLE authz.user_permission_grants FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON authz.user_permission_grants;
CREATE POLICY tenant_isolation ON authz.user_permission_grants
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE authz.user_role_assignments ENABLE ROW LEVEL SECURITY;
ALTER TABLE authz.user_role_assignments FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON authz.user_role_assignments;
CREATE POLICY tenant_isolation ON authz.user_role_assignments
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE chart.document_records ENABLE ROW LEVEL SECURITY;
ALTER TABLE chart.document_records FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON chart.document_records;
CREATE POLICY tenant_isolation ON chart.document_records
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE chart.specialty_chart_templates ENABLE ROW LEVEL SECURITY;
ALTER TABLE chart.specialty_chart_templates FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON chart.specialty_chart_templates;
CREATE POLICY tenant_isolation ON chart.specialty_chart_templates
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE clinical.appointments ENABLE ROW LEVEL SECURITY;
ALTER TABLE clinical.appointments FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON clinical.appointments;
CREATE POLICY tenant_isolation ON clinical.appointments
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE clinical.care_episodes ENABLE ROW LEVEL SECURITY;
ALTER TABLE clinical.care_episodes FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON clinical.care_episodes;
CREATE POLICY tenant_isolation ON clinical.care_episodes
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE clinical.encounters ENABLE ROW LEVEL SECURITY;
ALTER TABLE clinical.encounters FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON clinical.encounters;
CREATE POLICY tenant_isolation ON clinical.encounters
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE clinical_ext.care_teams ENABLE ROW LEVEL SECURITY;
ALTER TABLE clinical_ext.care_teams FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON clinical_ext.care_teams;
CREATE POLICY tenant_isolation ON clinical_ext.care_teams
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE clinical_ext.cds_rules ENABLE ROW LEVEL SECURITY;
ALTER TABLE clinical_ext.cds_rules FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON clinical_ext.cds_rules;
CREATE POLICY tenant_isolation ON clinical_ext.cds_rules
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE clinical_ext.immunization_schedules ENABLE ROW LEVEL SECURITY;
ALTER TABLE clinical_ext.immunization_schedules FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON clinical_ext.immunization_schedules;
CREATE POLICY tenant_isolation ON clinical_ext.immunization_schedules
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE clinical_ext.notifications ENABLE ROW LEVEL SECURITY;
ALTER TABLE clinical_ext.notifications FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON clinical_ext.notifications;
CREATE POLICY tenant_isolation ON clinical_ext.notifications
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE clinical_ext.order_sets ENABLE ROW LEVEL SECURITY;
ALTER TABLE clinical_ext.order_sets FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON clinical_ext.order_sets;
CREATE POLICY tenant_isolation ON clinical_ext.order_sets
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE common.files ENABLE ROW LEVEL SECURITY;
ALTER TABLE common.files FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON common.files;
CREATE POLICY tenant_isolation ON common.files
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE community.public_profiles ENABLE ROW LEVEL SECURITY;
ALTER TABLE community.public_profiles FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON community.public_profiles;
CREATE POLICY tenant_isolation ON community.public_profiles
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE consent.consents ENABLE ROW LEVEL SECURITY;
ALTER TABLE consent.consents FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON consent.consents;
CREATE POLICY tenant_isolation ON consent.consents
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE diagnostics.imaging_endpoints ENABLE ROW LEVEL SECURITY;
ALTER TABLE diagnostics.imaging_endpoints FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON diagnostics.imaging_endpoints;
CREATE POLICY tenant_isolation ON diagnostics.imaging_endpoints
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE directory.branches ENABLE ROW LEVEL SECURITY;
ALTER TABLE directory.branches FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON directory.branches;
CREATE POLICY tenant_isolation ON directory.branches
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE directory.tenant_memberships ENABLE ROW LEVEL SECURITY;
ALTER TABLE directory.tenant_memberships FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON directory.tenant_memberships;
CREATE POLICY tenant_isolation ON directory.tenant_memberships
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE erp.contracts ENABLE ROW LEVEL SECURITY;
ALTER TABLE erp.contracts FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON erp.contracts;
CREATE POLICY tenant_isolation ON erp.contracts
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE erp.departments ENABLE ROW LEVEL SECURITY;
ALTER TABLE erp.departments FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON erp.departments;
CREATE POLICY tenant_isolation ON erp.departments
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE erp.employment_records ENABLE ROW LEVEL SECURITY;
ALTER TABLE erp.employment_records FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON erp.employment_records;
CREATE POLICY tenant_isolation ON erp.employment_records
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE erp.positions ENABLE ROW LEVEL SECURITY;
ALTER TABLE erp.positions FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON erp.positions;
CREATE POLICY tenant_isolation ON erp.positions
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE forms.extension_target_policies ENABLE ROW LEVEL SECURITY;
ALTER TABLE forms.extension_target_policies FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON forms.extension_target_policies;
CREATE POLICY tenant_isolation ON forms.extension_target_policies
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE forms.field_assignments ENABLE ROW LEVEL SECURITY;
ALTER TABLE forms.field_assignments FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON forms.field_assignments;
CREATE POLICY tenant_isolation ON forms.field_assignments
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE geo.geofences ENABLE ROW LEVEL SECURITY;
ALTER TABLE geo.geofences FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON geo.geofences;
CREATE POLICY tenant_isolation ON geo.geofences
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE geo.tracked_subjects ENABLE ROW LEVEL SECURITY;
ALTER TABLE geo.tracked_subjects FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON geo.tracked_subjects;
CREATE POLICY tenant_isolation ON geo.tracked_subjects
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE identity_assurance.identity_authorities ENABLE ROW LEVEL SECURITY;
ALTER TABLE identity_assurance.identity_authorities FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON identity_assurance.identity_authorities;
CREATE POLICY tenant_isolation ON identity_assurance.identity_authorities
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE insurance.employer_groups ENABLE ROW LEVEL SECURITY;
ALTER TABLE insurance.employer_groups FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON insurance.employer_groups;
CREATE POLICY tenant_isolation ON insurance.employer_groups
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE insurance.insurance_brokers ENABLE ROW LEVEL SECURITY;
ALTER TABLE insurance.insurance_brokers FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON insurance.insurance_brokers;
CREATE POLICY tenant_isolation ON insurance.insurance_brokers
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE insurance.insurance_carriers ENABLE ROW LEVEL SECURITY;
ALTER TABLE insurance.insurance_carriers FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON insurance.insurance_carriers;
CREATE POLICY tenant_isolation ON insurance.insurance_carriers
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE integrations.provider_connections ENABLE ROW LEVEL SECURITY;
ALTER TABLE integrations.provider_connections FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON integrations.provider_connections;
CREATE POLICY tenant_isolation ON integrations.provider_connections
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE integrations.webhook_subscriptions ENABLE ROW LEVEL SECURITY;
ALTER TABLE integrations.webhook_subscriptions FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON integrations.webhook_subscriptions;
CREATE POLICY tenant_isolation ON integrations.webhook_subscriptions
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE messaging.domain_events ENABLE ROW LEVEL SECURITY;
ALTER TABLE messaging.domain_events FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON messaging.domain_events;
CREATE POLICY tenant_isolation ON messaging.domain_events
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE messaging.event_subscriptions ENABLE ROW LEVEL SECURITY;
ALTER TABLE messaging.event_subscriptions FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON messaging.event_subscriptions;
CREATE POLICY tenant_isolation ON messaging.event_subscriptions
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE messaging.message_templates ENABLE ROW LEVEL SECURITY;
ALTER TABLE messaging.message_templates FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON messaging.message_templates;
CREATE POLICY tenant_isolation ON messaging.message_templates
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE messaging.notification_requests ENABLE ROW LEVEL SECURITY;
ALTER TABLE messaging.notification_requests FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON messaging.notification_requests;
CREATE POLICY tenant_isolation ON messaging.notification_requests
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE messaging.outbox_messages ENABLE ROW LEVEL SECURITY;
ALTER TABLE messaging.outbox_messages FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON messaging.outbox_messages;
CREATE POLICY tenant_isolation ON messaging.outbox_messages
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE messaging.provider_channel_configs ENABLE ROW LEVEL SECURITY;
ALTER TABLE messaging.provider_channel_configs FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON messaging.provider_channel_configs;
CREATE POLICY tenant_isolation ON messaging.provider_channel_configs
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE messaging.queued_jobs ENABLE ROW LEVEL SECURITY;
ALTER TABLE messaging.queued_jobs FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON messaging.queued_jobs;
CREATE POLICY tenant_isolation ON messaging.queued_jobs
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE messaging.recipient_preferences ENABLE ROW LEVEL SECURITY;
ALTER TABLE messaging.recipient_preferences FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON messaging.recipient_preferences;
CREATE POLICY tenant_isolation ON messaging.recipient_preferences
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE organization_extensions.diagnostic_units ENABLE ROW LEVEL SECURITY;
ALTER TABLE organization_extensions.diagnostic_units FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON organization_extensions.diagnostic_units;
CREATE POLICY tenant_isolation ON organization_extensions.diagnostic_units
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE organization_extensions.facility_licenses ENABLE ROW LEVEL SECURITY;
ALTER TABLE organization_extensions.facility_licenses FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON organization_extensions.facility_licenses;
CREATE POLICY tenant_isolation ON organization_extensions.facility_licenses
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE organization_extensions.hospitals ENABLE ROW LEVEL SECURITY;
ALTER TABLE organization_extensions.hospitals FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON organization_extensions.hospitals;
CREATE POLICY tenant_isolation ON organization_extensions.hospitals
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE organization_extensions.organization_data_boundaries ENABLE ROW LEVEL SECURITY;
ALTER TABLE organization_extensions.organization_data_boundaries FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON organization_extensions.organization_data_boundaries;
CREATE POLICY tenant_isolation ON organization_extensions.organization_data_boundaries
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE payments.gateway_connections ENABLE ROW LEVEL SECURITY;
ALTER TABLE payments.gateway_connections FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON payments.gateway_connections;
CREATE POLICY tenant_isolation ON payments.gateway_connections
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE payments.payment_intents ENABLE ROW LEVEL SECURITY;
ALTER TABLE payments.payment_intents FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON payments.payment_intents;
CREATE POLICY tenant_isolation ON payments.payment_intents
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE payments.payment_methods ENABLE ROW LEVEL SECURITY;
ALTER TABLE payments.payment_methods FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON payments.payment_methods;
CREATE POLICY tenant_isolation ON payments.payment_methods
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE payments.payouts ENABLE ROW LEVEL SECURITY;
ALTER TABLE payments.payouts FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON payments.payouts;
CREATE POLICY tenant_isolation ON payments.payouts
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE pharmacy.pharmacies ENABLE ROW LEVEL SECURITY;
ALTER TABLE pharmacy.pharmacies FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON pharmacy.pharmacies;
CREATE POLICY tenant_isolation ON pharmacy.pharmacies
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE platform_ops.artifacts ENABLE ROW LEVEL SECURITY;
ALTER TABLE platform_ops.artifacts FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON platform_ops.artifacts;
CREATE POLICY tenant_isolation ON platform_ops.artifacts
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE platform_ops.deployments ENABLE ROW LEVEL SECURITY;
ALTER TABLE platform_ops.deployments FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON platform_ops.deployments;
CREATE POLICY tenant_isolation ON platform_ops.deployments
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE platform_ops.health_checks ENABLE ROW LEVEL SECURITY;
ALTER TABLE platform_ops.health_checks FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON platform_ops.health_checks;
CREATE POLICY tenant_isolation ON platform_ops.health_checks
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE platform_ops.health_incidents ENABLE ROW LEVEL SECURITY;
ALTER TABLE platform_ops.health_incidents FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON platform_ops.health_incidents;
CREATE POLICY tenant_isolation ON platform_ops.health_incidents
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE platform_ops.service_components ENABLE ROW LEVEL SECURITY;
ALTER TABLE platform_ops.service_components FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON platform_ops.service_components;
CREATE POLICY tenant_isolation ON platform_ops.service_components
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE platform_ops.tool_registry ENABLE ROW LEVEL SECURITY;
ALTER TABLE platform_ops.tool_registry FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON platform_ops.tool_registry;
CREATE POLICY tenant_isolation ON platform_ops.tool_registry
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE practice.practices ENABLE ROW LEVEL SECURITY;
ALTER TABLE practice.practices FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON practice.practices;
CREATE POLICY tenant_isolation ON practice.practices
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE public.delegated_permission_sets ENABLE ROW LEVEL SECURITY;
ALTER TABLE public.delegated_permission_sets FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON public.delegated_permission_sets;
CREATE POLICY tenant_isolation ON public.delegated_permission_sets
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE qa_lab.test_defects ENABLE ROW LEVEL SECURITY;
ALTER TABLE qa_lab.test_defects FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON qa_lab.test_defects;
CREATE POLICY tenant_isolation ON qa_lab.test_defects
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE qa_lab.test_environments ENABLE ROW LEVEL SECURITY;
ALTER TABLE qa_lab.test_environments FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON qa_lab.test_environments;
CREATE POLICY tenant_isolation ON qa_lab.test_environments
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE qa_lab.test_runs ENABLE ROW LEVEL SECURITY;
ALTER TABLE qa_lab.test_runs FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON qa_lab.test_runs;
CREATE POLICY tenant_isolation ON qa_lab.test_runs
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE qa_lab.test_schedules ENABLE ROW LEVEL SECURITY;
ALTER TABLE qa_lab.test_schedules FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON qa_lab.test_schedules;
CREATE POLICY tenant_isolation ON qa_lab.test_schedules
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE qa_lab.test_suites ENABLE ROW LEVEL SECURITY;
ALTER TABLE qa_lab.test_suites FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON qa_lab.test_suites;
CREATE POLICY tenant_isolation ON qa_lab.test_suites
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE reporting.dashboards ENABLE ROW LEVEL SECURITY;
ALTER TABLE reporting.dashboards FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON reporting.dashboards;
CREATE POLICY tenant_isolation ON reporting.dashboards
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE reporting.report_data_sources ENABLE ROW LEVEL SECURITY;
ALTER TABLE reporting.report_data_sources FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON reporting.report_data_sources;
CREATE POLICY tenant_isolation ON reporting.report_data_sources
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE reporting.report_definitions ENABLE ROW LEVEL SECURITY;
ALTER TABLE reporting.report_definitions FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON reporting.report_definitions;
CREATE POLICY tenant_isolation ON reporting.report_definitions
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE reporting.report_executions ENABLE ROW LEVEL SECURITY;
ALTER TABLE reporting.report_executions FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON reporting.report_executions;
CREATE POLICY tenant_isolation ON reporting.report_executions
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE reporting.report_schedules ENABLE ROW LEVEL SECURITY;
ALTER TABLE reporting.report_schedules FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON reporting.report_schedules;
CREATE POLICY tenant_isolation ON reporting.report_schedules
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE scheduling.appointment_bookings ENABLE ROW LEVEL SECURITY;
ALTER TABLE scheduling.appointment_bookings FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON scheduling.appointment_bookings;
CREATE POLICY tenant_isolation ON scheduling.appointment_bookings
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE scheduling.booking_policies ENABLE ROW LEVEL SECURITY;
ALTER TABLE scheduling.booking_policies FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON scheduling.booking_policies;
CREATE POLICY tenant_isolation ON scheduling.booking_policies
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE scheduling.schedulable_resources ENABLE ROW LEVEL SECURITY;
ALTER TABLE scheduling.schedulable_resources FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON scheduling.schedulable_resources;
CREATE POLICY tenant_isolation ON scheduling.schedulable_resources
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE scheduling.waitlist_entries ENABLE ROW LEVEL SECURITY;
ALTER TABLE scheduling.waitlist_entries FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON scheduling.waitlist_entries;
CREATE POLICY tenant_isolation ON scheduling.waitlist_entries
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE system_context.dynamic_enum_definitions ENABLE ROW LEVEL SECURITY;
ALTER TABLE system_context.dynamic_enum_definitions FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON system_context.dynamic_enum_definitions;
CREATE POLICY tenant_isolation ON system_context.dynamic_enum_definitions
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE system_context.system_context_bindings ENABLE ROW LEVEL SECURITY;
ALTER TABLE system_context.system_context_bindings FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON system_context.system_context_bindings;
CREATE POLICY tenant_isolation ON system_context.system_context_bindings
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE system_context.system_contexts ENABLE ROW LEVEL SECURITY;
ALTER TABLE system_context.system_contexts FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON system_context.system_contexts;
CREATE POLICY tenant_isolation ON system_context.system_contexts
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE system_ops.backup_policies ENABLE ROW LEVEL SECURITY;
ALTER TABLE system_ops.backup_policies FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON system_ops.backup_policies;
CREATE POLICY tenant_isolation ON system_ops.backup_policies
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE system_ops.cross_border_transfer_events ENABLE ROW LEVEL SECURITY;
ALTER TABLE system_ops.cross_border_transfer_events FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON system_ops.cross_border_transfer_events;
CREATE POLICY tenant_isolation ON system_ops.cross_border_transfer_events
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE system_ops.draft_records ENABLE ROW LEVEL SECURITY;
ALTER TABLE system_ops.draft_records FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON system_ops.draft_records;
CREATE POLICY tenant_isolation ON system_ops.draft_records
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE system_ops.legal_holds ENABLE ROW LEVEL SECURITY;
ALTER TABLE system_ops.legal_holds FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON system_ops.legal_holds;
CREATE POLICY tenant_isolation ON system_ops.legal_holds
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE system_ops.tenant_residency_bindings ENABLE ROW LEVEL SECURITY;
ALTER TABLE system_ops.tenant_residency_bindings FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON system_ops.tenant_residency_bindings;
CREATE POLICY tenant_isolation ON system_ops.tenant_residency_bindings
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE telemetry.user_activity_events ENABLE ROW LEVEL SECURITY;
ALTER TABLE telemetry.user_activity_events FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON telemetry.user_activity_events;
CREATE POLICY tenant_isolation ON telemetry.user_activity_events
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE terminology.tenant_catalog_policies ENABLE ROW LEVEL SECURITY;
ALTER TABLE terminology.tenant_catalog_policies FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON terminology.tenant_catalog_policies;
CREATE POLICY tenant_isolation ON terminology.tenant_catalog_policies
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE terminology.tenant_concept_config ENABLE ROW LEVEL SECURITY;
ALTER TABLE terminology.tenant_concept_config FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON terminology.tenant_concept_config;
CREATE POLICY tenant_isolation ON terminology.tenant_concept_config
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE tracking.milestone_definitions ENABLE ROW LEVEL SECURITY;
ALTER TABLE tracking.milestone_definitions FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON tracking.milestone_definitions;
CREATE POLICY tenant_isolation ON tracking.milestone_definitions
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE tracking.shipments ENABLE ROW LEVEL SECURITY;
ALTER TABLE tracking.shipments FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON tracking.shipments;
CREATE POLICY tenant_isolation ON tracking.shipments
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE tracking.trackable_subjects ENABLE ROW LEVEL SECURITY;
ALTER TABLE tracking.trackable_subjects FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON tracking.trackable_subjects;
CREATE POLICY tenant_isolation ON tracking.trackable_subjects
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

ALTER TABLE tracking.tracking_carriers ENABLE ROW LEVEL SECURITY;
ALTER TABLE tracking.tracking_carriers FORCE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS tenant_isolation ON tracking.tracking_carriers;
CREATE POLICY tenant_isolation ON tracking.tracking_carriers
  USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
  WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);


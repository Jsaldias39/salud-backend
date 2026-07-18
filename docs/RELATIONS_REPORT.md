# Reporte de relaciones / FKs

FKs cableadas sin navigation properties, `ON DELETE Restrict` (la accion referencial es
decision fisica §11). Regla de oro: no inventar. Tres pases:

1. **Tablas de relaciones** (emparejamiento inequivoco relacion->columna): **411** FKs.
2. **Rule-based §2** (`*_concept_id`->`terminology.catalog_concepts`, `*_user_id`->`iam.users`): **2247** FKs.
3. **Por nombre** (columna `*_id` cuyo nombre identifica INEQUIVOCAMENTE una tabla, match por nombre completo): **601** FKs.
- **TOTAL FKs cableadas:** 3259
- **Relaciones de las tablas sin emparejar (TODO):** 37 — muchas ya quedan CUBIERTAS
  por el pase rule-based (p.ej. las ambiguas por multiples `*_concept_id`). Se listan abajo como
  referencia del emparejamiento 1:1 que no fue inequivoco, no como FKs faltantes.

> Indices: EF crea un indice por FK. Los indices de columnas de auditoria (`created_by_user_id`/`updated_by_user_id`) son de bajo valor y su poda es decision de tuning §11.

## Por que quedan TODO (no se adivina)

| Motivo | Nº |
|---|---:|
| sin match de columna FK | 12 |
| 1:1 sin FK inequivoca | 4 |
| ambiguo: ['source_file_version_id', 'derivative_file_version_id'] | 2 |
| ambiguo: ['from_version_id', 'to_version_id'] | 2 |
| ambiguo: ['retention_policy_id', 'write_policy_id'] | 2 |
| ambiguo: ['concept_id', 'language_concept_id', 'designation_type_concept_id'] | 1 |
| ambiguo: ['source_concept_id', 'target_concept_id', 'relationship_type_concept_id'] | 1 |
| ambiguo: ['source_concept_id', 'target_concept_id', 'equivalence_concept_id', 'state_concept_id'] | 1 |
| ambiguo: ['surviving_patient_profile_id', 'merged_patient_profile_id'] | 1 |
| ambiguo: ['target_public_profile_id', 'reviewer_patient_profile_id'] | 1 |
| ambiguo: ['parent_offering_id', 'component_offering_id'] | 1 |
| ambiguo: ['primary_patient_coverage_id', 'secondary_patient_coverage_id', 'tertiary_patient_coverage_id'] | 1 |
| ambiguo: ['insurance_claim_id', 'replacement_claim_id'] | 1 |
| ambiguo: ['funnel_definition_id', 'event_schema_definition_id'] | 1 |
| ambiguo: ['trackable_subject_id', 'tracked_subject_id'] | 1 |
| ambiguo: ['employee_id', 'manager_employee_id'] | 1 |
| ambiguo: ['employee_id', 'reviewer_employee_id'] | 1 |
| entidad no resuelta (stub/cross-schema) | 1 |
| ambiguo: ['payment_transaction_id', 'journal_transaction_id'] | 1 |
| ambiguo: ['practitioner_role_assignment_id', 'delegate_user_assignment_id'] | 1 |

## Relaciones sin cablear (por schema)

### ads
- `ad_accounts -> ads.budget_schedules` — sin match de columna FK

### architecture_no_schema
- `identity_verification_attempts 1--1 practitioner_delegate_assignments` — 1:1 sin FK inequivoca
- `inventory_reservations 1--1 inventory_ledger_entries` — 1:1 sin FK inequivoca
- `inventory_stock_positions 1--1 inventory_ledger_entries` — 1:1 sin FK inequivoca
- `patient_coverages 1--1 claim_adjudication_versions` — 1:1 sin FK inequivoca

### auth_providers
- `iam_users -> federated_identities` — entidad no resuelta (stub/cross-schema)

### billing
- `service_catalog -> billing.invoice_lines` — sin match de columna FK

### chart
- `clinical_note_headers -> chart.clinical_note_versions` — sin match de columna FK

### clinical
- `allergy_intolerances -> clinical.allergy_reactions` — sin match de columna FK

### common
- `file_versions -> common.file_derivatives` — ambiguo: ['source_file_version_id', 'derivative_file_version_id']
- `file_versions -> common.file_derivatives` — ambiguo: ['source_file_version_id', 'derivative_file_version_id']

### community
- `public_profiles -> community.service_reviews` — ambiguo: ['target_public_profile_id', 'reviewer_patient_profile_id']

### erp
- `employees -> erp.employment_records` — ambiguo: ['employee_id', 'manager_employee_id']
- `employees -> erp.performance_reviews` — ambiguo: ['employee_id', 'reviewer_employee_id']

### forms
- `dynamic_field_definitions -> forms.field_assignments` — sin match de columna FK
- `dynamic_field_definitions -> forms.field_dependencies` — sin match de columna FK
- `dynamic_field_definitions -> forms.field_validation_rules` — sin match de columna FK
- `dynamic_field_definitions -> forms.field_values` — sin match de columna FK
- `field_definition_set_versions -> forms.field_schema_migrations` — ambiguo: ['from_version_id', 'to_version_id']
- `field_definition_set_versions -> forms.field_schema_migrations` — ambiguo: ['from_version_id', 'to_version_id']

### insurance
- `insurance_claims -> insurance.claim_reversals` — ambiguo: ['insurance_claim_id', 'replacement_claim_id']
- `patient_coverages -> insurance.coordination_of_benefits` — ambiguo: ['primary_patient_coverage_id', 'secondary_patient_coverage_id', 'tertiary_patient_coverage_id']

### organization_extensions
- `diagnostic_study_offerings -> organization_extensions.diagnostic_study_components` — ambiguo: ['parent_offering_id', 'component_offering_id']
- `hospitals -> organization_extensions.facility_licenses` — sin match de columna FK
- `organization_data_boundaries -> organization_extensions.organization_affiliations` — sin match de columna FK

### payments
- `payment_transactions -> payments.refunds` — ambiguo: ['payment_transaction_id', 'journal_transaction_id']

### platform_ops
- `tool_registry -> platform_ops.artifacts` — sin match de columna FK
- `tool_registry -> platform_ops.component_tools` — sin match de columna FK

### practice_authz
- `organization_user_assignments -> practice_authz.practitioner_delegate_assignments` — ambiguo: ['practitioner_role_assignment_id', 'delegate_user_assignment_id']

### profiles
- `patient_profiles -> profiles.patient_merge_events` — ambiguo: ['surviving_patient_profile_id', 'merged_patient_profile_id']

### system_ops
- `retention_policies -> system_ops.entity_registry` — ambiguo: ['retention_policy_id', 'write_policy_id']
- `write_policies -> system_ops.entity_registry` — ambiguo: ['retention_policy_id', 'write_policy_id']

### telemetry
- `funnel_definitions -> telemetry.funnel_steps` — ambiguo: ['funnel_definition_id', 'event_schema_definition_id']

### terminology
- `catalog_concepts -> terminology.concept_designations` — ambiguo: ['concept_id', 'language_concept_id', 'designation_type_concept_id']
- `catalog_concepts -> terminology.concept_maps` — ambiguo: ['source_concept_id', 'target_concept_id', 'equivalence_concept_id', 'state_concept_id']
- `catalog_concepts -> terminology.concept_relationships` — ambiguo: ['source_concept_id', 'target_concept_id', 'relationship_type_concept_id']

### tracking
- `trackable_subjects -> tracking.shipments` — ambiguo: ['trackable_subject_id', 'tracked_subject_id']


using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Salud.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class NameBasedFks : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("Npgsql:PostgresExtension:postgis", ",,");

            migrationBuilder.CreateIndex(
                name: "ix_webhook_subscriptions_tenant_id",
                schema: "integrations",
                table: "webhook_subscriptions",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_webhook_delivery_evidence_integration_exchange_record_id",
                schema: "integrations",
                table: "webhook_delivery_evidence",
                column: "integration_exchange_record_id");

            migrationBuilder.CreateIndex(
                name: "ix_waitlist_entries_patient_profile_id",
                schema: "scheduling",
                table: "waitlist_entries",
                column: "patient_profile_id");

            migrationBuilder.CreateIndex(
                name: "ix_waitlist_entries_tenant_id",
                schema: "scheduling",
                table: "waitlist_entries",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_virtual_encounters_encounter_id",
                schema: "clinical_ext",
                table: "virtual_encounters",
                column: "encounter_id");

            migrationBuilder.CreateIndex(
                name: "ix_virtual_encounters_recording_file_id",
                schema: "clinical_ext",
                table: "virtual_encounters",
                column: "recording_file_id");

            migrationBuilder.CreateIndex(
                name: "ix_vendors_practice_id",
                schema: "billing",
                table: "vendors",
                column: "practice_id");

            migrationBuilder.CreateIndex(
                name: "ix_user_role_assignments_branch_id",
                schema: "authz",
                table: "user_role_assignments",
                column: "branch_id");

            migrationBuilder.CreateIndex(
                name: "ix_user_role_assignments_practice_id",
                schema: "authz",
                table: "user_role_assignments",
                column: "practice_id");

            migrationBuilder.CreateIndex(
                name: "ix_user_role_assignments_tenant_id",
                schema: "authz",
                table: "user_role_assignments",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_user_permission_grants_tenant_id",
                schema: "authz",
                table: "user_permission_grants",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_user_activity_events_device_id",
                schema: "telemetry",
                table: "user_activity_events",
                column: "device_id");

            migrationBuilder.CreateIndex(
                name: "ix_user_activity_events_session_id",
                schema: "telemetry",
                table: "user_activity_events",
                column: "session_id");

            migrationBuilder.CreateIndex(
                name: "ix_user_activity_events_tenant_id",
                schema: "telemetry",
                table: "user_activity_events",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_trips_destination_address_id",
                schema: "geo",
                table: "trips",
                column: "destination_address_id");

            migrationBuilder.CreateIndex(
                name: "ix_trips_origin_address_id",
                schema: "geo",
                table: "trips",
                column: "origin_address_id");

            migrationBuilder.CreateIndex(
                name: "ix_transaction_files_file_id",
                schema: "accounting",
                table: "transaction_files",
                column: "file_id");

            migrationBuilder.CreateIndex(
                name: "ix_tracking_pixels_ad_account_id",
                schema: "ads",
                table: "tracking_pixels",
                column: "ad_account_id");

            migrationBuilder.CreateIndex(
                name: "ix_tracking_events_location_ping_id",
                schema: "tracking",
                table: "tracking_events",
                column: "location_ping_id");

            migrationBuilder.CreateIndex(
                name: "ix_tracking_disclosure_versions_file_id",
                schema: "telemetry",
                table: "tracking_disclosure_versions",
                column: "file_id");

            migrationBuilder.CreateIndex(
                name: "ix_tracking_disclosure_acceptances_session_id",
                schema: "telemetry",
                table: "tracking_disclosure_acceptances",
                column: "session_id");

            migrationBuilder.CreateIndex(
                name: "ix_tracking_carriers_external_provider_id",
                schema: "tracking",
                table: "tracking_carriers",
                column: "external_provider_id");

            migrationBuilder.CreateIndex(
                name: "ix_tracking_carriers_tenant_id",
                schema: "tracking",
                table: "tracking_carriers",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_tracked_subjects_device_id",
                schema: "geo",
                table: "tracked_subjects",
                column: "device_id");

            migrationBuilder.CreateIndex(
                name: "ix_tracked_subjects_tenant_id",
                schema: "geo",
                table: "tracked_subjects",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_trackable_subjects_history_trackable_subject_id",
                schema: "audit",
                table: "trackable_subjects_history",
                column: "trackable_subject_id");

            migrationBuilder.CreateIndex(
                name: "ix_trackable_subjects_tenant_id",
                schema: "tracking",
                table: "trackable_subjects",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_tool_registry_tenant_id",
                schema: "platform_ops",
                table: "tool_registry",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_test_suites_history_test_suite_id",
                schema: "audit",
                table: "test_suites_history",
                column: "test_suite_id");

            migrationBuilder.CreateIndex(
                name: "ix_test_suites_tenant_id",
                schema: "qa_lab",
                table: "test_suites",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_test_schedules_tenant_id",
                schema: "qa_lab",
                table: "test_schedules",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_test_runs_tenant_id",
                schema: "qa_lab",
                table: "test_runs",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_test_fixtures_file_id",
                schema: "qa_lab",
                table: "test_fixtures",
                column: "file_id");

            migrationBuilder.CreateIndex(
                name: "ix_test_environments_tenant_id",
                schema: "qa_lab",
                table: "test_environments",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_test_defects_tenant_id",
                schema: "qa_lab",
                table: "test_defects",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_test_defects_test_case_id",
                schema: "qa_lab",
                table: "test_defects",
                column: "test_case_id");

            migrationBuilder.CreateIndex(
                name: "ix_test_defects_test_case_result_id",
                schema: "qa_lab",
                table: "test_defects",
                column: "test_case_result_id");

            migrationBuilder.CreateIndex(
                name: "ix_test_cases_history_test_case_id",
                schema: "audit",
                table: "test_cases_history",
                column: "test_case_id");

            migrationBuilder.CreateIndex(
                name: "ix_tenants_history_tenant_id",
                schema: "audit",
                table: "tenants_history",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_tenant_residency_bindings_tenant_id",
                schema: "system_ops",
                table: "tenant_residency_bindings",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_tenant_memberships_primary_branch_id",
                schema: "directory",
                table: "tenant_memberships",
                column: "primary_branch_id");

            migrationBuilder.CreateIndex(
                name: "ix_tenant_concept_config_tenant_id",
                schema: "terminology",
                table: "tenant_concept_config",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_tenant_catalog_policies_tenant_id",
                schema: "terminology",
                table: "tenant_catalog_policies",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_tax_periods_practice_id",
                schema: "billing",
                table: "tax_periods",
                column: "practice_id");

            migrationBuilder.CreateIndex(
                name: "ix_tax_codes_account_id",
                schema: "billing",
                table: "tax_codes",
                column: "account_id");

            migrationBuilder.CreateIndex(
                name: "ix_tax_codes_practice_id",
                schema: "billing",
                table: "tax_codes",
                column: "practice_id");

            migrationBuilder.CreateIndex(
                name: "ix_system_contexts_tenant_id",
                schema: "system_context",
                table: "system_contexts",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_system_context_bindings_tenant_id",
                schema: "system_context",
                table: "system_context_bindings",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_specimens_encounter_id",
                schema: "diagnostics",
                table: "specimens",
                column: "encounter_id");

            migrationBuilder.CreateIndex(
                name: "ix_specimens_patient_profile_id",
                schema: "diagnostics",
                table: "specimens",
                column: "patient_profile_id");

            migrationBuilder.CreateIndex(
                name: "ix_specimens_service_request_id",
                schema: "diagnostics",
                table: "specimens",
                column: "service_request_id");

            migrationBuilder.CreateIndex(
                name: "ix_specialty_chart_templates_tenant_id",
                schema: "chart",
                table: "specialty_chart_templates",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_social_posts_history_social_post_id",
                schema: "audit",
                table: "social_posts_history",
                column: "social_post_id");

            migrationBuilder.CreateIndex(
                name: "ix_social_history_patient_profile_id",
                schema: "clinical_ext",
                table: "social_history",
                column: "patient_profile_id");

            migrationBuilder.CreateIndex(
                name: "ix_slot_holds_patient_profile_id",
                schema: "scheduling",
                table: "slot_holds",
                column: "patient_profile_id");

            migrationBuilder.CreateIndex(
                name: "ix_shipments_history_shipment_id",
                schema: "audit",
                table: "shipments_history",
                column: "shipment_id");

            migrationBuilder.CreateIndex(
                name: "ix_shipments_destination_address_id",
                schema: "tracking",
                table: "shipments",
                column: "destination_address_id");

            migrationBuilder.CreateIndex(
                name: "ix_shipments_origin_address_id",
                schema: "tracking",
                table: "shipments",
                column: "origin_address_id");

            migrationBuilder.CreateIndex(
                name: "ix_shipments_tenant_id",
                schema: "tracking",
                table: "shipments",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_shipments_trackable_subject_id",
                schema: "tracking",
                table: "shipments",
                column: "trackable_subject_id");

            migrationBuilder.CreateIndex(
                name: "ix_shipments_tracked_subject_id",
                schema: "tracking",
                table: "shipments",
                column: "tracked_subject_id");

            migrationBuilder.CreateIndex(
                name: "ix_settlement_lines_refund_id",
                schema: "payments",
                table: "settlement_lines",
                column: "refund_id");

            migrationBuilder.CreateIndex(
                name: "ix_session_journeys_analytics_subject_id",
                schema: "telemetry",
                table: "session_journeys",
                column: "analytics_subject_id");

            migrationBuilder.CreateIndex(
                name: "ix_session_journeys_session_id",
                schema: "telemetry",
                table: "session_journeys",
                column: "session_id");

            migrationBuilder.CreateIndex(
                name: "ix_service_reviews_history_service_review_id",
                schema: "audit",
                table: "service_reviews_history",
                column: "service_review_id");

            migrationBuilder.CreateIndex(
                name: "ix_service_reviews_reviewer_patient_profile_id",
                schema: "community",
                table: "service_reviews",
                column: "reviewer_patient_profile_id");

            migrationBuilder.CreateIndex(
                name: "ix_service_reviews_target_public_profile_id",
                schema: "community",
                table: "service_reviews",
                column: "target_public_profile_id");

            migrationBuilder.CreateIndex(
                name: "ix_service_reviews_verified_encounter_id",
                schema: "community",
                table: "service_reviews",
                column: "verified_encounter_id");

            migrationBuilder.CreateIndex(
                name: "ix_service_requests_patient_profile_id",
                schema: "clinical",
                table: "service_requests",
                column: "patient_profile_id");

            migrationBuilder.CreateIndex(
                name: "ix_service_requests_performer_tenant_id",
                schema: "clinical",
                table: "service_requests",
                column: "performer_tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_service_components_tenant_id",
                schema: "platform_ops",
                table: "service_components",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_service_catalog_income_account_id",
                schema: "billing",
                table: "service_catalog",
                column: "income_account_id");

            migrationBuilder.CreateIndex(
                name: "ix_service_catalog_practice_id",
                schema: "billing",
                table: "service_catalog",
                column: "practice_id");

            migrationBuilder.CreateIndex(
                name: "ix_service_catalog_tax_code_id",
                schema: "billing",
                table: "service_catalog",
                column: "tax_code_id");

            migrationBuilder.CreateIndex(
                name: "ix_schedule_templates_history_schedule_template_id",
                schema: "audit",
                table: "schedule_templates_history",
                column: "schedule_template_id");

            migrationBuilder.CreateIndex(
                name: "ix_schedulable_resources_practice_id",
                schema: "scheduling",
                table: "schedulable_resources",
                column: "practice_id");

            migrationBuilder.CreateIndex(
                name: "ix_schedulable_resources_tenant_id",
                schema: "scheduling",
                table: "schedulable_resources",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_sales_invoice_id",
                schema: "accounting",
                table: "sales",
                column: "invoice_id");

            migrationBuilder.CreateIndex(
                name: "ix_sales_practice_id",
                schema: "accounting",
                table: "sales",
                column: "practice_id");

            migrationBuilder.CreateIndex(
                name: "ix_run_artifacts_file_id",
                schema: "qa_lab",
                table: "run_artifacts",
                column: "file_id");

            migrationBuilder.CreateIndex(
                name: "ix_run_artifacts_test_case_result_id",
                schema: "qa_lab",
                table: "run_artifacts",
                column: "test_case_result_id");

            migrationBuilder.CreateIndex(
                name: "ix_roles_tenant_id",
                schema: "authz",
                table: "roles",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_role_permissions_field_value_set_id",
                schema: "authz",
                table: "role_permissions",
                column: "field_value_set_id");

            migrationBuilder.CreateIndex(
                name: "ix_review_responses_responder_public_profile_id",
                schema: "community",
                table: "review_responses",
                column: "responder_public_profile_id");

            migrationBuilder.CreateIndex(
                name: "ix_restore_test_runs_evidence_file_id",
                schema: "system_ops",
                table: "restore_test_runs",
                column: "evidence_file_id");

            migrationBuilder.CreateIndex(
                name: "ix_resource_scope_grants_tenant_id",
                schema: "authz",
                table: "resource_scope_grants",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_report_schedules_history_report_schedule_id",
                schema: "audit",
                table: "report_schedules_history",
                column: "report_schedule_id");

            migrationBuilder.CreateIndex(
                name: "ix_report_schedules_tenant_id",
                schema: "reporting",
                table: "report_schedules",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_report_parameters_value_set_id",
                schema: "reporting",
                table: "report_parameters",
                column: "value_set_id");

            migrationBuilder.CreateIndex(
                name: "ix_report_executions_output_file_id",
                schema: "reporting",
                table: "report_executions",
                column: "output_file_id");

            migrationBuilder.CreateIndex(
                name: "ix_report_executions_tenant_id",
                schema: "reporting",
                table: "report_executions",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_report_definitions_history_report_definition_id",
                schema: "audit",
                table: "report_definitions_history",
                column: "report_definition_id");

            migrationBuilder.CreateIndex(
                name: "ix_report_definitions_required_permission_id",
                schema: "reporting",
                table: "report_definitions",
                column: "required_permission_id");

            migrationBuilder.CreateIndex(
                name: "ix_report_definitions_tenant_id",
                schema: "reporting",
                table: "report_definitions",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_report_data_sources_read_model_definition_id",
                schema: "reporting",
                table: "report_data_sources",
                column: "read_model_definition_id");

            migrationBuilder.CreateIndex(
                name: "ix_report_data_sources_tenant_id",
                schema: "reporting",
                table: "report_data_sources",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_refunds_journal_transaction_id",
                schema: "payments",
                table: "refunds",
                column: "journal_transaction_id");

            migrationBuilder.CreateIndex(
                name: "ix_refunds_payment_transaction_id",
                schema: "payments",
                table: "refunds",
                column: "payment_transaction_id");

            migrationBuilder.CreateIndex(
                name: "ix_referrals_history_referral_id",
                schema: "audit",
                table: "referrals_history",
                column: "referral_id");

            migrationBuilder.CreateIndex(
                name: "ix_referrals_patient_profile_id",
                schema: "clinical_ext",
                table: "referrals",
                column: "patient_profile_id");

            migrationBuilder.CreateIndex(
                name: "ix_referrals_service_request_id",
                schema: "clinical_ext",
                table: "referrals",
                column: "service_request_id");

            migrationBuilder.CreateIndex(
                name: "ix_referrals_source_encounter_id",
                schema: "clinical_ext",
                table: "referrals",
                column: "source_encounter_id");

            migrationBuilder.CreateIndex(
                name: "ix_referrals_target_tenant_id",
                schema: "clinical_ext",
                table: "referrals",
                column: "target_tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_recipient_preferences_tenant_id",
                schema: "messaging",
                table: "recipient_preferences",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_queued_jobs_tenant_id",
                schema: "messaging",
                table: "queued_jobs",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_purchases_bill_id",
                schema: "accounting",
                table: "purchases",
                column: "bill_id");

            migrationBuilder.CreateIndex(
                name: "ix_purchases_practice_id",
                schema: "accounting",
                table: "purchases",
                column: "practice_id");

            migrationBuilder.CreateIndex(
                name: "ix_purchases_vendor_id",
                schema: "accounting",
                table: "purchases",
                column: "vendor_id");

            migrationBuilder.CreateIndex(
                name: "ix_public_profiles_history_public_profile_id",
                schema: "audit",
                table: "public_profiles_history",
                column: "public_profile_id");

            migrationBuilder.CreateIndex(
                name: "ix_public_profiles_avatar_file_id",
                schema: "community",
                table: "public_profiles",
                column: "avatar_file_id");

            migrationBuilder.CreateIndex(
                name: "ix_public_profiles_cover_file_id",
                schema: "community",
                table: "public_profiles",
                column: "cover_file_id");

            migrationBuilder.CreateIndex(
                name: "ix_public_profiles_tenant_id",
                schema: "community",
                table: "public_profiles",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_provisioning_rules_assign_tenant_id",
                schema: "auth_providers",
                table: "provisioning_rules",
                column: "assign_tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_provisioning_rules_tenant_id",
                schema: "auth_providers",
                table: "provisioning_rules",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_provider_tenant_bindings_history_provider_tenant_binding_id",
                schema: "audit",
                table: "provider_tenant_bindings_history",
                column: "provider_tenant_binding_id");

            migrationBuilder.CreateIndex(
                name: "ix_provider_tenant_bindings_tenant_id",
                schema: "auth_providers",
                table: "provider_tenant_bindings",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_provider_protocol_configs_history_provider_protocol_config_",
                schema: "audit",
                table: "provider_protocol_configs_history",
                column: "provider_protocol_config_id");

            migrationBuilder.CreateIndex(
                name: "ix_provider_connections_history_provider_connection_id",
                schema: "audit",
                table: "provider_connections_history",
                column: "provider_connection_id");

            migrationBuilder.CreateIndex(
                name: "ix_provider_connections_tenant_id",
                schema: "integrations",
                table: "provider_connections",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_provider_channel_configs_history_provider_channel_config_id",
                schema: "audit",
                table: "provider_channel_configs_history",
                column: "provider_channel_config_id");

            migrationBuilder.CreateIndex(
                name: "ix_provider_channel_configs_tenant_id",
                schema: "messaging",
                table: "provider_channel_configs",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_professional_credentials_history_professional_credential_id",
                schema: "audit",
                table: "professional_credentials_history",
                column: "professional_credential_id");

            migrationBuilder.CreateIndex(
                name: "ix_professional_credentials_file_id",
                schema: "profiles",
                table: "professional_credentials",
                column: "file_id");

            migrationBuilder.CreateIndex(
                name: "ix_professional_credentials_issuing_authority_tenant_id",
                schema: "profiles",
                table: "professional_credentials",
                column: "issuing_authority_tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_procedures_patient_profile_id",
                schema: "clinical",
                table: "procedures",
                column: "patient_profile_id");

            migrationBuilder.CreateIndex(
                name: "ix_prior_authorization_requests_medication_request_id",
                schema: "insurance",
                table: "prior_authorization_requests",
                column: "medication_request_id");

            migrationBuilder.CreateIndex(
                name: "ix_prior_authorization_requests_service_request_id",
                schema: "insurance",
                table: "prior_authorization_requests",
                column: "service_request_id");

            migrationBuilder.CreateIndex(
                name: "ix_prior_authorization_items_diagnostic_study_offering_id",
                schema: "insurance",
                table: "prior_authorization_items",
                column: "diagnostic_study_offering_id");

            migrationBuilder.CreateIndex(
                name: "ix_prior_authorization_items_pharmacy_product_id",
                schema: "insurance",
                table: "prior_authorization_items",
                column: "pharmacy_product_id");

            migrationBuilder.CreateIndex(
                name: "ix_prior_authorization_determinations_supporting_file_id",
                schema: "insurance",
                table: "prior_authorization_determinations",
                column: "supporting_file_id");

            migrationBuilder.CreateIndex(
                name: "ix_practitioner_schedules_care_space_id",
                schema: "clinical_ext",
                table: "practitioner_schedules",
                column: "care_space_id");

            migrationBuilder.CreateIndex(
                name: "ix_practitioner_schedules_practice_id",
                schema: "clinical_ext",
                table: "practitioner_schedules",
                column: "practice_id");

            migrationBuilder.CreateIndex(
                name: "ix_practitioner_role_assignments_history_practitioner_role_ass",
                schema: "audit",
                table: "practitioner_role_assignments_history",
                column: "practitioner_role_assignment_id");

            migrationBuilder.CreateIndex(
                name: "ix_practitioner_role_assignments_clinical_unit_id",
                schema: "practice",
                table: "practitioner_role_assignments",
                column: "clinical_unit_id");

            migrationBuilder.CreateIndex(
                name: "ix_practitioner_role_assignments_practice_site_id",
                schema: "practice",
                table: "practitioner_role_assignments",
                column: "practice_site_id");

            migrationBuilder.CreateIndex(
                name: "ix_practitioner_delegate_assignments_practitioner_role_assignm",
                table: "practitioner_delegate_assignments",
                column: "practitioner_role_assignment_id");

            migrationBuilder.CreateIndex(
                name: "ix_practices_history_practice_id",
                schema: "audit",
                table: "practices_history",
                column: "practice_id");

            migrationBuilder.CreateIndex(
                name: "ix_practices_tenant_id",
                schema: "practice",
                table: "practices",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_practice_sites_history_practice_site_id",
                schema: "audit",
                table: "practice_sites_history",
                column: "practice_site_id");

            migrationBuilder.CreateIndex(
                name: "ix_practice_sites_address_id",
                schema: "practice",
                table: "practice_sites",
                column: "address_id");

            migrationBuilder.CreateIndex(
                name: "ix_practice_sites_branch_id",
                schema: "practice",
                table: "practice_sites",
                column: "branch_id");

            migrationBuilder.CreateIndex(
                name: "ix_practice_sites_managing_tenant_id",
                schema: "practice",
                table: "practice_sites",
                column: "managing_tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_practice_accreditations_evidence_file_id",
                schema: "practice",
                table: "practice_accreditations",
                column: "evidence_file_id");

            migrationBuilder.CreateIndex(
                name: "ix_practice_accreditations_issuer_tenant_id",
                schema: "practice",
                table: "practice_accreditations",
                column: "issuer_tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_practice_accreditations_practice_site_id",
                schema: "practice",
                table: "practice_accreditations",
                column: "practice_site_id");

            migrationBuilder.CreateIndex(
                name: "ix_post_media_file_id",
                schema: "community",
                table: "post_media",
                column: "file_id");

            migrationBuilder.CreateIndex(
                name: "ix_post_comments_author_public_profile_id",
                schema: "community",
                table: "post_comments",
                column: "author_public_profile_id");

            migrationBuilder.CreateIndex(
                name: "ix_positions_history_position_id",
                schema: "audit",
                table: "positions_history",
                column: "position_id");

            migrationBuilder.CreateIndex(
                name: "ix_positions_tenant_id",
                schema: "erp",
                table: "positions",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_portal_view_bindings_required_permission_id",
                schema: "read_models",
                table: "portal_view_bindings",
                column: "required_permission_id");

            migrationBuilder.CreateIndex(
                name: "ix_portal_surfaces_audience_role_value_set_id",
                schema: "read_models",
                table: "portal_surfaces",
                column: "audience_role_value_set_id");

            migrationBuilder.CreateIndex(
                name: "ix_pharmacy_suppliers_pharmacy_id",
                schema: "pharmacy",
                table: "pharmacy_suppliers",
                column: "pharmacy_id");

            migrationBuilder.CreateIndex(
                name: "ix_pharmacy_suppliers_supplier_tenant_id",
                schema: "pharmacy",
                table: "pharmacy_suppliers",
                column: "supplier_tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_pharmacy_sites_practice_site_id",
                schema: "pharmacy",
                table: "pharmacy_sites",
                column: "practice_site_id");

            migrationBuilder.CreateIndex(
                name: "ix_pharmacy_purchase_orders_pharmacy_id",
                schema: "pharmacy",
                table: "pharmacy_purchase_orders",
                column: "pharmacy_id");

            migrationBuilder.CreateIndex(
                name: "ix_pharmacy_purchase_orders_pharmacy_site_id",
                schema: "pharmacy",
                table: "pharmacy_purchase_orders",
                column: "pharmacy_site_id");

            migrationBuilder.CreateIndex(
                name: "ix_pharmacy_purchase_order_lines_pharmacy_product_id",
                schema: "pharmacy",
                table: "pharmacy_purchase_order_lines",
                column: "pharmacy_product_id");

            migrationBuilder.CreateIndex(
                name: "ix_pharmacy_products_manufacturer_tenant_id",
                schema: "pharmacy",
                table: "pharmacy_products",
                column: "manufacturer_tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_pharmacy_product_prices_history_pharmacy_product_price_id",
                schema: "audit",
                table: "pharmacy_product_prices_history",
                column: "pharmacy_product_price_id");

            migrationBuilder.CreateIndex(
                name: "ix_pharmacy_product_identifiers_assigning_authority_tenant_id",
                schema: "pharmacy",
                table: "pharmacy_product_identifiers",
                column: "assigning_authority_tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_pharmacy_price_lists_insurer_tenant_id",
                schema: "pharmacy",
                table: "pharmacy_price_lists",
                column: "insurer_tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_pharmacy_price_lists_pharmacy_site_id",
                schema: "pharmacy",
                table: "pharmacy_price_lists",
                column: "pharmacy_site_id");

            migrationBuilder.CreateIndex(
                name: "ix_pharmacy_licenses_evidence_file_id",
                schema: "pharmacy",
                table: "pharmacy_licenses",
                column: "evidence_file_id");

            migrationBuilder.CreateIndex(
                name: "ix_pharmacy_licenses_issuing_authority_tenant_id",
                schema: "pharmacy",
                table: "pharmacy_licenses",
                column: "issuing_authority_tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_pharmacy_licenses_pharmacy_site_id",
                schema: "pharmacy",
                table: "pharmacy_licenses",
                column: "pharmacy_site_id");

            migrationBuilder.CreateIndex(
                name: "ix_pharmacy_inventory_sync_items_pharmacy_product_id",
                schema: "pharmacy",
                table: "pharmacy_inventory_sync_items",
                column: "pharmacy_product_id");

            migrationBuilder.CreateIndex(
                name: "ix_pharmacy_inventory_sync_batches_pharmacy_integration_connec",
                schema: "pharmacy",
                table: "pharmacy_inventory_sync_batches",
                column: "pharmacy_integration_connection_id");

            migrationBuilder.CreateIndex(
                name: "ix_pharmacy_inventory_access_log_pharmacy_id",
                schema: "audit",
                table: "pharmacy_inventory_access_log",
                column: "pharmacy_id");

            migrationBuilder.CreateIndex(
                name: "ix_pharmacy_integration_connections_pharmacy_site_id",
                schema: "pharmacy",
                table: "pharmacy_integration_connections",
                column: "pharmacy_site_id");

            migrationBuilder.CreateIndex(
                name: "ix_pharmacy_goods_receipts_pharmacy_site_id",
                schema: "pharmacy",
                table: "pharmacy_goods_receipts",
                column: "pharmacy_site_id");

            migrationBuilder.CreateIndex(
                name: "ix_pharmacy_goods_receipts_source_document_file_id",
                schema: "pharmacy",
                table: "pharmacy_goods_receipts",
                column: "source_document_file_id");

            migrationBuilder.CreateIndex(
                name: "ix_pharmacy_goods_receipt_lines_inventory_location_id",
                schema: "pharmacy",
                table: "pharmacy_goods_receipt_lines",
                column: "inventory_location_id");

            migrationBuilder.CreateIndex(
                name: "ix_pharmacy_goods_receipt_lines_inventory_lot_id",
                schema: "pharmacy",
                table: "pharmacy_goods_receipt_lines",
                column: "inventory_lot_id");

            migrationBuilder.CreateIndex(
                name: "ix_pharmacy_goods_receipt_lines_ledger_entry_id",
                schema: "pharmacy",
                table: "pharmacy_goods_receipt_lines",
                column: "ledger_entry_id");

            migrationBuilder.CreateIndex(
                name: "ix_pharmacy_goods_receipt_lines_pharmacy_product_id",
                schema: "pharmacy",
                table: "pharmacy_goods_receipt_lines",
                column: "pharmacy_product_id");

            migrationBuilder.CreateIndex(
                name: "ix_pharmacy_goods_receipt_lines_pharmacy_purchase_order_line_id",
                schema: "pharmacy",
                table: "pharmacy_goods_receipt_lines",
                column: "pharmacy_purchase_order_line_id");

            migrationBuilder.CreateIndex(
                name: "ix_pharmacies_public_profile_id",
                schema: "pharmacy",
                table: "pharmacies",
                column: "public_profile_id");

            migrationBuilder.CreateIndex(
                name: "ix_pharmacies_tenant_id",
                schema: "pharmacy",
                table: "pharmacies",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_performance_reviews_employee_id",
                schema: "erp",
                table: "performance_reviews",
                column: "employee_id");

            migrationBuilder.CreateIndex(
                name: "ix_performance_reviews_reviewer_employee_id",
                schema: "erp",
                table: "performance_reviews",
                column: "reviewer_employee_id");

            migrationBuilder.CreateIndex(
                name: "ix_payouts_history_payout_id",
                schema: "audit",
                table: "payouts_history",
                column: "payout_id");

            migrationBuilder.CreateIndex(
                name: "ix_payouts_journal_transaction_id",
                schema: "payments",
                table: "payouts",
                column: "journal_transaction_id");

            migrationBuilder.CreateIndex(
                name: "ix_payouts_practice_id",
                schema: "payments",
                table: "payouts",
                column: "practice_id");

            migrationBuilder.CreateIndex(
                name: "ix_payouts_tenant_id",
                schema: "payments",
                table: "payouts",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_payments_received_patient_profile_id",
                schema: "billing",
                table: "payments_received",
                column: "patient_profile_id");

            migrationBuilder.CreateIndex(
                name: "ix_payments_received_practice_id",
                schema: "billing",
                table: "payments_received",
                column: "practice_id");

            migrationBuilder.CreateIndex(
                name: "ix_payments_made_practice_id",
                schema: "billing",
                table: "payments_made",
                column: "practice_id");

            migrationBuilder.CreateIndex(
                name: "ix_payments_made_vendor_id",
                schema: "billing",
                table: "payments_made",
                column: "vendor_id");

            migrationBuilder.CreateIndex(
                name: "ix_payment_webhook_events_gateway_connection_id",
                schema: "payments",
                table: "payment_webhook_events",
                column: "gateway_connection_id");

            migrationBuilder.CreateIndex(
                name: "ix_payment_transactions_history_payment_transaction_id",
                schema: "audit",
                table: "payment_transactions_history",
                column: "payment_transaction_id");

            migrationBuilder.CreateIndex(
                name: "ix_payment_transactions_journal_transaction_id",
                schema: "payments",
                table: "payment_transactions",
                column: "journal_transaction_id");

            migrationBuilder.CreateIndex(
                name: "ix_payment_methods_history_payment_method_id",
                schema: "audit",
                table: "payment_methods_history",
                column: "payment_method_id");

            migrationBuilder.CreateIndex(
                name: "ix_payment_methods_billing_address_id",
                schema: "payments",
                table: "payment_methods",
                column: "billing_address_id");

            migrationBuilder.CreateIndex(
                name: "ix_payment_methods_tenant_id",
                schema: "payments",
                table: "payment_methods",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_payment_intents_history_payment_intent_id",
                schema: "audit",
                table: "payment_intents_history",
                column: "payment_intent_id");

            migrationBuilder.CreateIndex(
                name: "ix_payment_intents_practice_id",
                schema: "payments",
                table: "payment_intents",
                column: "practice_id");

            migrationBuilder.CreateIndex(
                name: "ix_payment_intents_tenant_id",
                schema: "payments",
                table: "payment_intents",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_payment_gateways_external_provider_id",
                schema: "payments",
                table: "payment_gateways",
                column: "external_provider_id");

            migrationBuilder.CreateIndex(
                name: "ix_payment_disputes_evidence_file_id",
                schema: "payments",
                table: "payment_disputes",
                column: "evidence_file_id");

            migrationBuilder.CreateIndex(
                name: "ix_patient_statements_patient_profile_id",
                schema: "billing",
                table: "patient_statements",
                column: "patient_profile_id");

            migrationBuilder.CreateIndex(
                name: "ix_patient_statements_practice_id",
                schema: "billing",
                table: "patient_statements",
                column: "practice_id");

            migrationBuilder.CreateIndex(
                name: "ix_patient_profiles_history_patient_profile_id",
                schema: "audit",
                table: "patient_profiles_history",
                column: "patient_profile_id");

            migrationBuilder.CreateIndex(
                name: "ix_patient_portal_proxies_related_person_id",
                schema: "profiles",
                table: "patient_portal_proxies",
                column: "related_person_id");

            migrationBuilder.CreateIndex(
                name: "ix_patient_portal_proxies_scope_value_set_id",
                schema: "profiles",
                table: "patient_portal_proxies",
                column: "scope_value_set_id");

            migrationBuilder.CreateIndex(
                name: "ix_patient_merge_events_merged_patient_profile_id",
                schema: "profiles",
                table: "patient_merge_events",
                column: "merged_patient_profile_id");

            migrationBuilder.CreateIndex(
                name: "ix_patient_merge_events_surviving_patient_profile_id",
                schema: "profiles",
                table: "patient_merge_events",
                column: "surviving_patient_profile_id");

            migrationBuilder.CreateIndex(
                name: "ix_patient_identity_links_history_patient_identity_link_id",
                schema: "audit",
                table: "patient_identity_links_history",
                column: "patient_identity_link_id");

            migrationBuilder.CreateIndex(
                name: "ix_patient_identity_links_source_tenant_id",
                schema: "profiles",
                table: "patient_identity_links",
                column: "source_tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_patient_explanations_of_benefit_claim_adjudication_version_",
                schema: "insurance",
                table: "patient_explanations_of_benefit",
                column: "claim_adjudication_version_id");

            migrationBuilder.CreateIndex(
                name: "ix_patient_explanations_of_benefit_document_record_id",
                schema: "insurance",
                table: "patient_explanations_of_benefit",
                column: "document_record_id");

            migrationBuilder.CreateIndex(
                name: "ix_patient_explanations_of_benefit_patient_profile_id",
                schema: "insurance",
                table: "patient_explanations_of_benefit",
                column: "patient_profile_id");

            migrationBuilder.CreateIndex(
                name: "ix_patient_coverages_employer_group_id",
                schema: "insurance",
                table: "patient_coverages",
                column: "employer_group_id");

            migrationBuilder.CreateIndex(
                name: "ix_patient_coverages_insurance_broker_id",
                schema: "insurance",
                table: "patient_coverages",
                column: "insurance_broker_id");

            migrationBuilder.CreateIndex(
                name: "ix_patient_coverages_patient_profile_id",
                schema: "insurance",
                table: "patient_coverages",
                column: "patient_profile_id");

            migrationBuilder.CreateIndex(
                name: "ix_patient_content_access_log_patient_profile_id",
                schema: "audit",
                table: "patient_content_access_log",
                column: "patient_profile_id");

            migrationBuilder.CreateIndex(
                name: "ix_outbox_messages_tenant_id",
                schema: "messaging",
                table: "outbox_messages",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_outbound_messages_history_outbound_message_id",
                schema: "audit",
                table: "outbound_messages_history",
                column: "outbound_message_id");

            migrationBuilder.CreateIndex(
                name: "ix_organization_user_assignments_care_space_id",
                table: "organization_user_assignments",
                column: "care_space_id");

            migrationBuilder.CreateIndex(
                name: "ix_organization_user_assignments_clinical_unit_id",
                table: "organization_user_assignments",
                column: "clinical_unit_id");

            migrationBuilder.CreateIndex(
                name: "ix_organization_user_assignments_diagnostic_unit_id",
                table: "organization_user_assignments",
                column: "diagnostic_unit_id");

            migrationBuilder.CreateIndex(
                name: "ix_organization_user_assignments_pharmacy_id",
                table: "organization_user_assignments",
                column: "pharmacy_id");

            migrationBuilder.CreateIndex(
                name: "ix_organization_user_assignments_practice_id",
                table: "organization_user_assignments",
                column: "practice_id");

            migrationBuilder.CreateIndex(
                name: "ix_organization_user_assignments_practice_site_id",
                table: "organization_user_assignments",
                column: "practice_site_id");

            migrationBuilder.CreateIndex(
                name: "ix_organization_user_assignments_tenant_membership_id",
                table: "organization_user_assignments",
                column: "tenant_membership_id");

            migrationBuilder.CreateIndex(
                name: "ix_organization_data_boundaries_allowed_purpose_value_set_id",
                schema: "organization_extensions",
                table: "organization_data_boundaries",
                column: "allowed_purpose_value_set_id");

            migrationBuilder.CreateIndex(
                name: "ix_organization_data_boundaries_data_controller_tenant_id",
                schema: "organization_extensions",
                table: "organization_data_boundaries",
                column: "data_controller_tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_organization_data_boundaries_data_processor_tenant_id",
                schema: "organization_extensions",
                table: "organization_data_boundaries",
                column: "data_processor_tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_organization_data_boundaries_tenant_id",
                schema: "organization_extensions",
                table: "organization_data_boundaries",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_organization_affiliations_history_organization_affiliation_",
                schema: "audit",
                table: "organization_affiliations_history",
                column: "organization_affiliation_id");

            migrationBuilder.CreateIndex(
                name: "ix_organization_affiliations_healthcare_service_id",
                schema: "organization_extensions",
                table: "organization_affiliations",
                column: "healthcare_service_id");

            migrationBuilder.CreateIndex(
                name: "ix_organization_affiliations_host_practice_site_id",
                schema: "organization_extensions",
                table: "organization_affiliations",
                column: "host_practice_site_id");

            migrationBuilder.CreateIndex(
                name: "ix_organization_affiliations_participating_tenant_id",
                schema: "organization_extensions",
                table: "organization_affiliations",
                column: "participating_tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_organization_affiliations_primary_tenant_id",
                schema: "organization_extensions",
                table: "organization_affiliations",
                column: "primary_tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_order_sets_history_order_set_id",
                schema: "audit",
                table: "order_sets_history",
                column: "order_set_id");

            migrationBuilder.CreateIndex(
                name: "ix_order_sets_tenant_id",
                schema: "clinical_ext",
                table: "order_sets",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_observations_patient_profile_id",
                schema: "clinical",
                table: "observations",
                column: "patient_profile_id");

            migrationBuilder.CreateIndex(
                name: "ix_observations_source_device_id",
                schema: "clinical",
                table: "observations",
                column: "source_device_id");

            migrationBuilder.CreateIndex(
                name: "ix_observation_specimens_observation_id",
                schema: "diagnostics",
                table: "observation_specimens",
                column: "observation_id");

            migrationBuilder.CreateIndex(
                name: "ix_notifications_tenant_id",
                schema: "clinical_ext",
                table: "notifications",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_notification_requests_consent_id",
                schema: "messaging",
                table: "notification_requests",
                column: "consent_id");

            migrationBuilder.CreateIndex(
                name: "ix_notification_requests_domain_event_id",
                schema: "messaging",
                table: "notification_requests",
                column: "domain_event_id");

            migrationBuilder.CreateIndex(
                name: "ix_notification_requests_tenant_id",
                schema: "messaging",
                table: "notification_requests",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_note_release_events_patient_profile_id",
                schema: "chart",
                table: "note_release_events",
                column: "patient_profile_id");

            migrationBuilder.CreateIndex(
                name: "ix_network_provider_memberships_diagnostic_unit_id",
                schema: "insurance",
                table: "network_provider_memberships",
                column: "diagnostic_unit_id");

            migrationBuilder.CreateIndex(
                name: "ix_network_provider_memberships_hospital_id",
                schema: "insurance",
                table: "network_provider_memberships",
                column: "hospital_id");

            migrationBuilder.CreateIndex(
                name: "ix_network_provider_memberships_pharmacy_id",
                schema: "insurance",
                table: "network_provider_memberships",
                column: "pharmacy_id");

            migrationBuilder.CreateIndex(
                name: "ix_network_provider_memberships_practice_id",
                schema: "insurance",
                table: "network_provider_memberships",
                column: "practice_id");

            migrationBuilder.CreateIndex(
                name: "ix_network_provider_memberships_practitioner_role_assignment_id",
                schema: "insurance",
                table: "network_provider_memberships",
                column: "practitioner_role_assignment_id");

            migrationBuilder.CreateIndex(
                name: "ix_milestone_definitions_tenant_id",
                schema: "tracking",
                table: "milestone_definitions",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_messaging_providers_external_provider_id",
                schema: "messaging",
                table: "messaging_providers",
                column: "external_provider_id");

            migrationBuilder.CreateIndex(
                name: "ix_message_templates_history_message_template_id",
                schema: "audit",
                table: "message_templates_history",
                column: "message_template_id");

            migrationBuilder.CreateIndex(
                name: "ix_message_templates_tenant_id",
                schema: "messaging",
                table: "message_templates",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_message_retries_history_message_retry_id",
                schema: "audit",
                table: "message_retries_history",
                column: "message_retry_id");

            migrationBuilder.CreateIndex(
                name: "ix_medication_requests_history_medication_request_id",
                schema: "audit",
                table: "medication_requests_history",
                column: "medication_request_id");

            migrationBuilder.CreateIndex(
                name: "ix_medication_requests_patient_profile_id",
                schema: "clinical",
                table: "medication_requests",
                column: "patient_profile_id");

            migrationBuilder.CreateIndex(
                name: "ix_medication_records_patient_profile_id",
                schema: "clinical",
                table: "medication_records",
                column: "patient_profile_id");

            migrationBuilder.CreateIndex(
                name: "ix_medication_dispensations_inventory_reservation_id",
                schema: "pharmacy",
                table: "medication_dispensations",
                column: "inventory_reservation_id");

            migrationBuilder.CreateIndex(
                name: "ix_medication_dispensations_medication_request_id",
                schema: "pharmacy",
                table: "medication_dispensations",
                column: "medication_request_id");

            migrationBuilder.CreateIndex(
                name: "ix_medication_dispensations_patient_profile_id",
                schema: "pharmacy",
                table: "medication_dispensations",
                column: "patient_profile_id");

            migrationBuilder.CreateIndex(
                name: "ix_medication_dispensations_pharmacy_id",
                schema: "pharmacy",
                table: "medication_dispensations",
                column: "pharmacy_id");

            migrationBuilder.CreateIndex(
                name: "ix_medication_dispensations_pharmacy_site_id",
                schema: "pharmacy",
                table: "medication_dispensations",
                column: "pharmacy_site_id");

            migrationBuilder.CreateIndex(
                name: "ix_medication_dispensation_lines_inventory_lot_id",
                schema: "pharmacy",
                table: "medication_dispensation_lines",
                column: "inventory_lot_id");

            migrationBuilder.CreateIndex(
                name: "ix_medication_dispensation_lines_inventory_serial_id",
                schema: "pharmacy",
                table: "medication_dispensation_lines",
                column: "inventory_serial_id");

            migrationBuilder.CreateIndex(
                name: "ix_medication_dispensation_lines_ledger_entry_id",
                schema: "pharmacy",
                table: "medication_dispensation_lines",
                column: "ledger_entry_id");

            migrationBuilder.CreateIndex(
                name: "ix_medication_dispensation_lines_pharmacy_product_id",
                schema: "pharmacy",
                table: "medication_dispensation_lines",
                column: "pharmacy_product_id");

            migrationBuilder.CreateIndex(
                name: "ix_media_annotations_imaging_instance_id",
                schema: "diagnostics",
                table: "media_annotations",
                column: "imaging_instance_id");

            migrationBuilder.CreateIndex(
                name: "ix_location_pings_device_id",
                schema: "geo",
                table: "location_pings",
                column: "device_id");

            migrationBuilder.CreateIndex(
                name: "ix_liabilities_history_liability_id",
                schema: "audit",
                table: "liabilities_history",
                column: "liability_id");

            migrationBuilder.CreateIndex(
                name: "ix_liabilities_account_id",
                schema: "accounting",
                table: "liabilities",
                column: "account_id");

            migrationBuilder.CreateIndex(
                name: "ix_liabilities_practice_id",
                schema: "accounting",
                table: "liabilities",
                column: "practice_id");

            migrationBuilder.CreateIndex(
                name: "ix_legal_holds_tenant_id",
                schema: "system_ops",
                table: "legal_holds",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_jurisdiction_authorizations_history_jurisdiction_authorizat",
                schema: "audit",
                table: "jurisdiction_authorizations_history",
                column: "jurisdiction_authorization_id");

            migrationBuilder.CreateIndex(
                name: "ix_journal_transactions_history_journal_transaction_id",
                schema: "audit",
                table: "journal_transactions_history",
                column: "journal_transaction_id");

            migrationBuilder.CreateIndex(
                name: "ix_journal_transactions_practice_id",
                schema: "accounting",
                table: "journal_transactions",
                column: "practice_id");

            migrationBuilder.CreateIndex(
                name: "ix_invoices_history_invoice_id",
                schema: "audit",
                table: "invoices_history",
                column: "invoice_id");

            migrationBuilder.CreateIndex(
                name: "ix_invoices_encounter_id",
                schema: "billing",
                table: "invoices",
                column: "encounter_id");

            migrationBuilder.CreateIndex(
                name: "ix_invoices_patient_profile_id",
                schema: "billing",
                table: "invoices",
                column: "patient_profile_id");

            migrationBuilder.CreateIndex(
                name: "ix_invoices_practice_id",
                schema: "billing",
                table: "invoices",
                column: "practice_id");

            migrationBuilder.CreateIndex(
                name: "ix_invoice_lines_cost_center_id",
                schema: "billing",
                table: "invoice_lines",
                column: "cost_center_id");

            migrationBuilder.CreateIndex(
                name: "ix_invoice_lines_income_account_id",
                schema: "billing",
                table: "invoice_lines",
                column: "income_account_id");

            migrationBuilder.CreateIndex(
                name: "ix_invoice_lines_tax_code_id",
                schema: "billing",
                table: "invoice_lines",
                column: "tax_code_id");

            migrationBuilder.CreateIndex(
                name: "ix_inventory_stock_positions_pharmacy_product_id",
                schema: "pharmacy",
                table: "inventory_stock_positions",
                column: "pharmacy_product_id");

            migrationBuilder.CreateIndex(
                name: "ix_inventory_serials_current_inventory_location_id",
                schema: "pharmacy",
                table: "inventory_serials",
                column: "current_inventory_location_id");

            migrationBuilder.CreateIndex(
                name: "ix_inventory_reservations_medication_request_id",
                schema: "pharmacy",
                table: "inventory_reservations",
                column: "medication_request_id");

            migrationBuilder.CreateIndex(
                name: "ix_inventory_reservations_patient_profile_id",
                schema: "pharmacy",
                table: "inventory_reservations",
                column: "patient_profile_id");

            migrationBuilder.CreateIndex(
                name: "ix_inventory_reservations_pharmacy_id",
                schema: "pharmacy",
                table: "inventory_reservations",
                column: "pharmacy_id");

            migrationBuilder.CreateIndex(
                name: "ix_inventory_reservations_pharmacy_site_id",
                schema: "pharmacy",
                table: "inventory_reservations",
                column: "pharmacy_site_id");

            migrationBuilder.CreateIndex(
                name: "ix_inventory_reservation_lines_inventory_location_id",
                schema: "pharmacy",
                table: "inventory_reservation_lines",
                column: "inventory_location_id");

            migrationBuilder.CreateIndex(
                name: "ix_inventory_reservation_lines_inventory_lot_id",
                schema: "pharmacy",
                table: "inventory_reservation_lines",
                column: "inventory_lot_id");

            migrationBuilder.CreateIndex(
                name: "ix_inventory_reservation_lines_pharmacy_product_id",
                schema: "pharmacy",
                table: "inventory_reservation_lines",
                column: "pharmacy_product_id");

            migrationBuilder.CreateIndex(
                name: "ix_inventory_recall_holds_pharmacy_product_id",
                schema: "pharmacy",
                table: "inventory_recall_holds",
                column: "pharmacy_product_id");

            migrationBuilder.CreateIndex(
                name: "ix_inventory_recall_holds_source_authority_tenant_id",
                schema: "pharmacy",
                table: "inventory_recall_holds",
                column: "source_authority_tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_inventory_lots_pharmacy_product_id",
                schema: "pharmacy",
                table: "inventory_lots",
                column: "pharmacy_product_id");

            migrationBuilder.CreateIndex(
                name: "ix_inventory_locations_pharmacy_site_id",
                schema: "pharmacy",
                table: "inventory_locations",
                column: "pharmacy_site_id");

            migrationBuilder.CreateIndex(
                name: "ix_inventory_ledger_entries_inventory_location_id",
                schema: "pharmacy",
                table: "inventory_ledger_entries",
                column: "inventory_location_id");

            migrationBuilder.CreateIndex(
                name: "ix_inventory_ledger_entries_inventory_lot_id",
                schema: "pharmacy",
                table: "inventory_ledger_entries",
                column: "inventory_lot_id");

            migrationBuilder.CreateIndex(
                name: "ix_inventory_ledger_entries_inventory_serial_id",
                schema: "pharmacy",
                table: "inventory_ledger_entries",
                column: "inventory_serial_id");

            migrationBuilder.CreateIndex(
                name: "ix_inventory_ledger_entries_pharmacy_id",
                schema: "pharmacy",
                table: "inventory_ledger_entries",
                column: "pharmacy_id");

            migrationBuilder.CreateIndex(
                name: "ix_inventory_ledger_entries_pharmacy_product_id",
                schema: "pharmacy",
                table: "inventory_ledger_entries",
                column: "pharmacy_product_id");

            migrationBuilder.CreateIndex(
                name: "ix_inventory_ledger_entries_pharmacy_site_id",
                schema: "pharmacy",
                table: "inventory_ledger_entries",
                column: "pharmacy_site_id");

            migrationBuilder.CreateIndex(
                name: "ix_inventory_items_practice_id",
                schema: "clinical_ext",
                table: "inventory_items",
                column: "practice_id");

            migrationBuilder.CreateIndex(
                name: "ix_inventory_count_sessions_inventory_location_id",
                schema: "pharmacy",
                table: "inventory_count_sessions",
                column: "inventory_location_id");

            migrationBuilder.CreateIndex(
                name: "ix_inventory_count_sessions_pharmacy_site_id",
                schema: "pharmacy",
                table: "inventory_count_sessions",
                column: "pharmacy_site_id");

            migrationBuilder.CreateIndex(
                name: "ix_inventory_count_lines_adjustment_ledger_entry_id",
                schema: "pharmacy",
                table: "inventory_count_lines",
                column: "adjustment_ledger_entry_id");

            migrationBuilder.CreateIndex(
                name: "ix_inventory_count_lines_inventory_lot_id",
                schema: "pharmacy",
                table: "inventory_count_lines",
                column: "inventory_lot_id");

            migrationBuilder.CreateIndex(
                name: "ix_inventory_count_lines_pharmacy_product_id",
                schema: "pharmacy",
                table: "inventory_count_lines",
                column: "pharmacy_product_id");

            migrationBuilder.CreateIndex(
                name: "ix_integration_field_mappings_concept_map_id",
                schema: "integrations",
                table: "integration_field_mappings",
                column: "concept_map_id");

            migrationBuilder.CreateIndex(
                name: "ix_integration_exchange_records_payload_file_id",
                schema: "integrations",
                table: "integration_exchange_records",
                column: "payload_file_id");

            migrationBuilder.CreateIndex(
                name: "ix_integration_endpoints_history_integration_endpoint_id",
                schema: "audit",
                table: "integration_endpoints_history",
                column: "integration_endpoint_id");

            migrationBuilder.CreateIndex(
                name: "ix_integration_contracts_allowed_purpose_value_set_id",
                schema: "integrations",
                table: "integration_contracts",
                column: "allowed_purpose_value_set_id");

            migrationBuilder.CreateIndex(
                name: "ix_integration_contracts_external_provider_id",
                schema: "integrations",
                table: "integration_contracts",
                column: "external_provider_id");

            migrationBuilder.CreateIndex(
                name: "ix_integration_contract_versions_openapi_file_id",
                schema: "integrations",
                table: "integration_contract_versions",
                column: "openapi_file_id");

            migrationBuilder.CreateIndex(
                name: "ix_integration_contract_versions_request_schema_file_id",
                schema: "integrations",
                table: "integration_contract_versions",
                column: "request_schema_file_id");

            migrationBuilder.CreateIndex(
                name: "ix_integration_contract_versions_response_schema_file_id",
                schema: "integrations",
                table: "integration_contract_versions",
                column: "response_schema_file_id");

            migrationBuilder.CreateIndex(
                name: "ix_insurance_reconciliation_batches_insurance_carrier_id",
                schema: "insurance",
                table: "insurance_reconciliation_batches",
                column: "insurance_carrier_id");

            migrationBuilder.CreateIndex(
                name: "ix_insurance_plans_policy_document_file_id",
                schema: "insurance",
                table: "insurance_plans",
                column: "policy_document_file_id");

            migrationBuilder.CreateIndex(
                name: "ix_insurance_decision_access_log_insurance_carrier_id",
                schema: "audit",
                table: "insurance_decision_access_log",
                column: "insurance_carrier_id");

            migrationBuilder.CreateIndex(
                name: "ix_insurance_decision_access_log_patient_profile_id",
                schema: "audit",
                table: "insurance_decision_access_log",
                column: "patient_profile_id");

            migrationBuilder.CreateIndex(
                name: "ix_insurance_claims_encounter_id1",
                schema: "insurance",
                table: "insurance_claims",
                column: "encounter_id");

            migrationBuilder.CreateIndex(
                name: "ix_insurance_claims_prior_authorization_request_id",
                schema: "insurance",
                table: "insurance_claims",
                column: "prior_authorization_request_id");

            migrationBuilder.CreateIndex(
                name: "ix_insurance_claims_encounter_id",
                schema: "billing",
                table: "insurance_claims",
                column: "encounter_id");

            migrationBuilder.CreateIndex(
                name: "ix_insurance_claims_insurer_tenant_id",
                schema: "billing",
                table: "insurance_claims",
                column: "insurer_tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_insurance_claims_invoice_id",
                schema: "billing",
                table: "insurance_claims",
                column: "invoice_id");

            migrationBuilder.CreateIndex(
                name: "ix_insurance_claims_patient_profile_id",
                schema: "billing",
                table: "insurance_claims",
                column: "patient_profile_id");

            migrationBuilder.CreateIndex(
                name: "ix_insurance_claims_practice_id",
                schema: "billing",
                table: "insurance_claims",
                column: "practice_id");

            migrationBuilder.CreateIndex(
                name: "ix_insurance_claim_lines_diagnostic_study_offering_id",
                schema: "insurance",
                table: "insurance_claim_lines",
                column: "diagnostic_study_offering_id");

            migrationBuilder.CreateIndex(
                name: "ix_insurance_claim_lines_medication_dispensation_line_id",
                schema: "insurance",
                table: "insurance_claim_lines",
                column: "medication_dispensation_line_id");

            migrationBuilder.CreateIndex(
                name: "ix_insurance_carriers_public_profile_id",
                schema: "insurance",
                table: "insurance_carriers",
                column: "public_profile_id");

            migrationBuilder.CreateIndex(
                name: "ix_insurance_carriers_tenant_id",
                schema: "insurance",
                table: "insurance_carriers",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_insurance_brokers_public_profile_id",
                schema: "insurance",
                table: "insurance_brokers",
                column: "public_profile_id");

            migrationBuilder.CreateIndex(
                name: "ix_insurance_brokers_tenant_id",
                schema: "insurance",
                table: "insurance_brokers",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_infrastructure_items_asset_id",
                schema: "accounting",
                table: "infrastructure_items",
                column: "asset_id");

            migrationBuilder.CreateIndex(
                name: "ix_infrastructure_items_branch_id",
                schema: "accounting",
                table: "infrastructure_items",
                column: "branch_id");

            migrationBuilder.CreateIndex(
                name: "ix_infrastructure_items_practice_id",
                schema: "accounting",
                table: "infrastructure_items",
                column: "practice_id");

            migrationBuilder.CreateIndex(
                name: "ix_inbound_messages_history_inbound_message_id",
                schema: "audit",
                table: "inbound_messages_history",
                column: "inbound_message_id");

            migrationBuilder.CreateIndex(
                name: "ix_immunizations_patient_profile_id",
                schema: "clinical",
                table: "immunizations",
                column: "patient_profile_id");

            migrationBuilder.CreateIndex(
                name: "ix_immunization_schedules_tenant_id",
                schema: "clinical_ext",
                table: "immunization_schedules",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_imaging_studies_history_imaging_study_id",
                schema: "audit",
                table: "imaging_studies_history",
                column: "imaging_study_id");

            migrationBuilder.CreateIndex(
                name: "ix_imaging_studies_diagnostic_report_id",
                schema: "diagnostics",
                table: "imaging_studies",
                column: "diagnostic_report_id");

            migrationBuilder.CreateIndex(
                name: "ix_imaging_studies_encounter_id",
                schema: "diagnostics",
                table: "imaging_studies",
                column: "encounter_id");

            migrationBuilder.CreateIndex(
                name: "ix_imaging_studies_modality_value_set_id",
                schema: "diagnostics",
                table: "imaging_studies",
                column: "modality_value_set_id");

            migrationBuilder.CreateIndex(
                name: "ix_imaging_studies_patient_profile_id",
                schema: "diagnostics",
                table: "imaging_studies",
                column: "patient_profile_id");

            migrationBuilder.CreateIndex(
                name: "ix_imaging_studies_service_request_id",
                schema: "diagnostics",
                table: "imaging_studies",
                column: "service_request_id");

            migrationBuilder.CreateIndex(
                name: "ix_imaging_endpoints_tenant_id",
                schema: "diagnostics",
                table: "imaging_endpoints",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_identity_verification_attempts_identity_authority_endpoint_",
                schema: "identity_assurance",
                table: "identity_verification_attempts",
                column: "identity_authority_endpoint_id");

            migrationBuilder.CreateIndex(
                name: "ix_identity_verification_access_log_data_disclosed_value_set_id",
                schema: "audit",
                table: "identity_verification_access_log",
                column: "data_disclosed_value_set_id");

            migrationBuilder.CreateIndex(
                name: "ix_identity_providers_history_identity_provider_id",
                schema: "audit",
                table: "identity_providers_history",
                column: "identity_provider_id");

            migrationBuilder.CreateIndex(
                name: "ix_identity_providers_logo_file_id",
                schema: "auth_providers",
                table: "identity_providers",
                column: "logo_file_id");

            migrationBuilder.CreateIndex(
                name: "ix_identity_providers_tenant_id",
                schema: "auth_providers",
                table: "identity_providers",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_identity_evidence_records_collected_under_consent_id",
                schema: "identity_assurance",
                table: "identity_evidence_records",
                column: "collected_under_consent_id");

            migrationBuilder.CreateIndex(
                name: "ix_identity_evidence_records_evidence_file_id",
                schema: "identity_assurance",
                table: "identity_evidence_records",
                column: "evidence_file_id");

            migrationBuilder.CreateIndex(
                name: "ix_identity_authority_endpoints_integration_endpoint_id",
                schema: "identity_assurance",
                table: "identity_authority_endpoints",
                column: "integration_endpoint_id");

            migrationBuilder.CreateIndex(
                name: "ix_identity_authorities_tenant_id",
                schema: "identity_assurance",
                table: "identity_authorities",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_identity_assertions_issuer_identity_authority_id",
                schema: "identity_assurance",
                table: "identity_assertions",
                column: "issuer_identity_authority_id");

            migrationBuilder.CreateIndex(
                name: "ix_identifiers_assigner_tenant_id",
                schema: "common",
                table: "identifiers",
                column: "assigner_tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_hospitals_practice_id",
                schema: "organization_extensions",
                table: "hospitals",
                column: "practice_id");

            migrationBuilder.CreateIndex(
                name: "ix_hospitals_primary_practice_site_id",
                schema: "organization_extensions",
                table: "hospitals",
                column: "primary_practice_site_id");

            migrationBuilder.CreateIndex(
                name: "ix_hospitals_public_profile_id",
                schema: "organization_extensions",
                table: "hospitals",
                column: "public_profile_id");

            migrationBuilder.CreateIndex(
                name: "ix_hospitals_tenant_id",
                schema: "organization_extensions",
                table: "hospitals",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_hospital_service_lines_clinical_unit_id",
                schema: "organization_extensions",
                table: "hospital_service_lines",
                column: "clinical_unit_id");

            migrationBuilder.CreateIndex(
                name: "ix_hospital_service_lines_healthcare_service_id",
                schema: "organization_extensions",
                table: "hospital_service_lines",
                column: "healthcare_service_id");

            migrationBuilder.CreateIndex(
                name: "ix_healthcare_services_clinical_unit_id",
                schema: "practice",
                table: "healthcare_services",
                column: "clinical_unit_id");

            migrationBuilder.CreateIndex(
                name: "ix_healthcare_services_practice_site_id",
                schema: "practice",
                table: "healthcare_services",
                column: "practice_site_id");

            migrationBuilder.CreateIndex(
                name: "ix_health_practitioner_profiles_history_health_practitioner_pr",
                schema: "audit",
                table: "health_practitioner_profiles_history",
                column: "health_practitioner_profile_id");

            migrationBuilder.CreateIndex(
                name: "ix_health_practitioner_profiles_photo_file_id",
                schema: "profiles",
                table: "health_practitioner_profiles",
                column: "photo_file_id");

            migrationBuilder.CreateIndex(
                name: "ix_health_incidents_tenant_id",
                schema: "platform_ops",
                table: "health_incidents",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_health_checks_tenant_id",
                schema: "platform_ops",
                table: "health_checks",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_geofences_tenant_id",
                schema: "geo",
                table: "geofences",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_geofence_events_location_ping_id",
                schema: "geo",
                table: "geofence_events",
                column: "location_ping_id");

            migrationBuilder.CreateIndex(
                name: "ix_gateway_settlements_journal_transaction_id",
                schema: "payments",
                table: "gateway_settlements",
                column: "journal_transaction_id");

            migrationBuilder.CreateIndex(
                name: "ix_gateway_connections_practice_id",
                schema: "payments",
                table: "gateway_connections",
                column: "practice_id");

            migrationBuilder.CreateIndex(
                name: "ix_gateway_connections_tenant_id",
                schema: "payments",
                table: "gateway_connections",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_funnel_steps_funnel_definition_id",
                schema: "telemetry",
                table: "funnel_steps",
                column: "funnel_definition_id");

            migrationBuilder.CreateIndex(
                name: "ix_fiscal_years_practice_id",
                schema: "accounting",
                table: "fiscal_years",
                column: "practice_id");

            migrationBuilder.CreateIndex(
                name: "ix_financial_kpi_snapshots_fiscal_period_id",
                schema: "billing",
                table: "financial_kpi_snapshots",
                column: "fiscal_period_id");

            migrationBuilder.CreateIndex(
                name: "ix_financial_kpi_snapshots_practice_id",
                schema: "billing",
                table: "financial_kpi_snapshots",
                column: "practice_id");

            migrationBuilder.CreateIndex(
                name: "ix_files_tenant_id",
                schema: "common",
                table: "files",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_file_derivatives_derivative_file_version_id",
                schema: "common",
                table: "file_derivatives",
                column: "derivative_file_version_id");

            migrationBuilder.CreateIndex(
                name: "ix_file_derivatives_source_file_version_id",
                schema: "common",
                table: "file_derivatives",
                column: "source_file_version_id");

            migrationBuilder.CreateIndex(
                name: "ix_field_values_file_id",
                schema: "forms",
                table: "field_values",
                column: "file_id");

            migrationBuilder.CreateIndex(
                name: "ix_field_value_provenance_field_value_id",
                schema: "forms",
                table: "field_value_provenance",
                column: "field_value_id");

            migrationBuilder.CreateIndex(
                name: "ix_field_value_access_rules_purpose_of_use_value_set_id",
                schema: "forms",
                table: "field_value_access_rules",
                column: "purpose_of_use_value_set_id");

            migrationBuilder.CreateIndex(
                name: "ix_field_value_access_rules_read_role_value_set_id",
                schema: "forms",
                table: "field_value_access_rules",
                column: "read_role_value_set_id");

            migrationBuilder.CreateIndex(
                name: "ix_field_value_access_rules_write_role_value_set_id",
                schema: "forms",
                table: "field_value_access_rules",
                column: "write_role_value_set_id");

            migrationBuilder.CreateIndex(
                name: "ix_field_definition_sets_owner_tenant_id",
                schema: "forms",
                table: "field_definition_sets",
                column: "owner_tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_field_assignments_branch_id",
                schema: "forms",
                table: "field_assignments",
                column: "branch_id");

            migrationBuilder.CreateIndex(
                name: "ix_field_assignments_read_role_value_set_id",
                schema: "forms",
                table: "field_assignments",
                column: "read_role_value_set_id");

            migrationBuilder.CreateIndex(
                name: "ix_field_assignments_tenant_id",
                schema: "forms",
                table: "field_assignments",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_field_assignments_write_role_value_set_id",
                schema: "forms",
                table: "field_assignments",
                column: "write_role_value_set_id");

            migrationBuilder.CreateIndex(
                name: "ix_federated_login_attempts_tenant_id",
                schema: "auth_providers",
                table: "federated_login_attempts",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_federated_identities_history_federated_identity_id",
                schema: "audit",
                table: "federated_identities_history",
                column: "federated_identity_id");

            migrationBuilder.CreateIndex(
                name: "ix_family_member_history_patient_profile_id",
                schema: "clinical_ext",
                table: "family_member_history",
                column: "patient_profile_id");

            migrationBuilder.CreateIndex(
                name: "ix_facility_licenses_evidence_file_id",
                schema: "organization_extensions",
                table: "facility_licenses",
                column: "evidence_file_id");

            migrationBuilder.CreateIndex(
                name: "ix_facility_licenses_issuing_authority_tenant_id",
                schema: "organization_extensions",
                table: "facility_licenses",
                column: "issuing_authority_tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_facility_licenses_practice_site_id",
                schema: "organization_extensions",
                table: "facility_licenses",
                column: "practice_site_id");

            migrationBuilder.CreateIndex(
                name: "ix_facility_licenses_tenant_id",
                schema: "organization_extensions",
                table: "facility_licenses",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_extension_target_policies_tenant_id",
                schema: "forms",
                table: "extension_target_policies",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_event_subscriptions_history_event_subscription_id",
                schema: "audit",
                table: "event_subscriptions_history",
                column: "event_subscription_id");

            migrationBuilder.CreateIndex(
                name: "ix_event_subscriptions_tenant_id",
                schema: "messaging",
                table: "event_subscriptions",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_entity_registry_retention_policy_id",
                schema: "system_ops",
                table: "entity_registry",
                column: "retention_policy_id");

            migrationBuilder.CreateIndex(
                name: "ix_entity_registry_write_policy_id",
                schema: "system_ops",
                table: "entity_registry",
                column: "write_policy_id");

            migrationBuilder.CreateIndex(
                name: "ix_encounters_branch_id",
                schema: "clinical",
                table: "encounters",
                column: "branch_id");

            migrationBuilder.CreateIndex(
                name: "ix_encounters_patient_profile_id",
                schema: "clinical",
                table: "encounters",
                column: "patient_profile_id");

            migrationBuilder.CreateIndex(
                name: "ix_encounters_tenant_id",
                schema: "clinical",
                table: "encounters",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_encounter_participants_practitioner_role_assignment_id",
                schema: "clinical",
                table: "encounter_participants",
                column: "practitioner_role_assignment_id");

            migrationBuilder.CreateIndex(
                name: "ix_encounter_locations_care_space_id",
                schema: "clinical",
                table: "encounter_locations",
                column: "care_space_id");

            migrationBuilder.CreateIndex(
                name: "ix_encounter_locations_clinical_unit_id",
                schema: "clinical",
                table: "encounter_locations",
                column: "clinical_unit_id");

            migrationBuilder.CreateIndex(
                name: "ix_encounter_locations_practice_site_id",
                schema: "clinical",
                table: "encounter_locations",
                column: "practice_site_id");

            migrationBuilder.CreateIndex(
                name: "ix_employment_records_history_employment_record_id",
                schema: "audit",
                table: "employment_records_history",
                column: "employment_record_id");

            migrationBuilder.CreateIndex(
                name: "ix_employment_records_employee_id",
                schema: "erp",
                table: "employment_records",
                column: "employee_id");

            migrationBuilder.CreateIndex(
                name: "ix_employment_records_manager_employee_id",
                schema: "erp",
                table: "employment_records",
                column: "manager_employee_id");

            migrationBuilder.CreateIndex(
                name: "ix_employment_records_tenant_id",
                schema: "erp",
                table: "employment_records",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_employer_groups_tenant_id",
                schema: "insurance",
                table: "employer_groups",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_employees_practice_id",
                schema: "accounting",
                table: "employees",
                column: "practice_id");

            migrationBuilder.CreateIndex(
                name: "ix_employee_payments_fiscal_period_id",
                schema: "accounting",
                table: "employee_payments",
                column: "fiscal_period_id");

            migrationBuilder.CreateIndex(
                name: "ix_employee_assignments_branch_id",
                schema: "erp",
                table: "employee_assignments",
                column: "branch_id");

            migrationBuilder.CreateIndex(
                name: "ix_employee_assignments_department_id",
                schema: "erp",
                table: "employee_assignments",
                column: "department_id");

            migrationBuilder.CreateIndex(
                name: "ix_employee_assignments_practice_id",
                schema: "erp",
                table: "employee_assignments",
                column: "practice_id");

            migrationBuilder.CreateIndex(
                name: "ix_dynamic_field_definitions_unit_value_set_id",
                schema: "forms",
                table: "dynamic_field_definitions",
                column: "unit_value_set_id");

            migrationBuilder.CreateIndex(
                name: "ix_dynamic_field_definitions_value_set_id",
                schema: "forms",
                table: "dynamic_field_definitions",
                column: "value_set_id");

            migrationBuilder.CreateIndex(
                name: "ix_dynamic_enum_versions_value_set_version_id",
                schema: "system_context",
                table: "dynamic_enum_versions",
                column: "value_set_version_id");

            migrationBuilder.CreateIndex(
                name: "ix_dynamic_enum_definitions_tenant_id",
                schema: "system_context",
                table: "dynamic_enum_definitions",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_dynamic_enum_definitions_value_set_id",
                schema: "system_context",
                table: "dynamic_enum_definitions",
                column: "value_set_id");

            migrationBuilder.CreateIndex(
                name: "ix_dsar_requests_result_file_id",
                schema: "audit",
                table: "dsar_requests",
                column: "result_file_id");

            migrationBuilder.CreateIndex(
                name: "ix_draft_records_tenant_id",
                schema: "system_ops",
                table: "draft_records",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_domain_events_tenant_id",
                schema: "messaging",
                table: "domain_events",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_document_records_history_document_record_id",
                schema: "audit",
                table: "document_records_history",
                column: "document_record_id");

            migrationBuilder.CreateIndex(
                name: "ix_document_records_encounter_id",
                schema: "chart",
                table: "document_records",
                column: "encounter_id");

            migrationBuilder.CreateIndex(
                name: "ix_document_records_patient_profile_id",
                schema: "chart",
                table: "document_records",
                column: "patient_profile_id");

            migrationBuilder.CreateIndex(
                name: "ix_document_records_tenant_id",
                schema: "chart",
                table: "document_records",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_document_record_files_file_id",
                schema: "chart",
                table: "document_record_files",
                column: "file_id");

            migrationBuilder.CreateIndex(
                name: "ix_diagnostic_units_practice_id",
                schema: "organization_extensions",
                table: "diagnostic_units",
                column: "practice_id");

            migrationBuilder.CreateIndex(
                name: "ix_diagnostic_units_primary_practice_site_id",
                schema: "organization_extensions",
                table: "diagnostic_units",
                column: "primary_practice_site_id");

            migrationBuilder.CreateIndex(
                name: "ix_diagnostic_units_public_profile_id",
                schema: "organization_extensions",
                table: "diagnostic_units",
                column: "public_profile_id");

            migrationBuilder.CreateIndex(
                name: "ix_diagnostic_units_tenant_id",
                schema: "organization_extensions",
                table: "diagnostic_units",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_diagnostic_unit_sites_practice_site_id",
                schema: "organization_extensions",
                table: "diagnostic_unit_sites",
                column: "practice_site_id");

            migrationBuilder.CreateIndex(
                name: "ix_diagnostic_unit_practitioner_assignments_diagnostic_unit_si",
                schema: "organization_extensions",
                table: "diagnostic_unit_practitioner_assignments",
                column: "diagnostic_unit_site_id");

            migrationBuilder.CreateIndex(
                name: "ix_diagnostic_unit_practitioner_assignments_practitioner_role_",
                schema: "organization_extensions",
                table: "diagnostic_unit_practitioner_assignments",
                column: "practitioner_role_assignment_id");

            migrationBuilder.CreateIndex(
                name: "ix_diagnostic_unit_accreditations_diagnostic_unit_site_id",
                schema: "organization_extensions",
                table: "diagnostic_unit_accreditations",
                column: "diagnostic_unit_site_id");

            migrationBuilder.CreateIndex(
                name: "ix_diagnostic_unit_accreditations_evidence_file_id",
                schema: "organization_extensions",
                table: "diagnostic_unit_accreditations",
                column: "evidence_file_id");

            migrationBuilder.CreateIndex(
                name: "ix_diagnostic_unit_accreditations_issuer_tenant_id",
                schema: "organization_extensions",
                table: "diagnostic_unit_accreditations",
                column: "issuer_tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_diagnostic_study_prices_history_diagnostic_study_price_id",
                schema: "audit",
                table: "diagnostic_study_prices_history",
                column: "diagnostic_study_price_id");

            migrationBuilder.CreateIndex(
                name: "ix_diagnostic_study_offerings_diagnostic_unit_site_id",
                schema: "organization_extensions",
                table: "diagnostic_study_offerings",
                column: "diagnostic_unit_site_id");

            migrationBuilder.CreateIndex(
                name: "ix_diagnostic_reports_history_diagnostic_report_id",
                schema: "audit",
                table: "diagnostic_reports_history",
                column: "diagnostic_report_id");

            migrationBuilder.CreateIndex(
                name: "ix_diagnostic_reports_encounter_id",
                schema: "clinical",
                table: "diagnostic_reports",
                column: "encounter_id");

            migrationBuilder.CreateIndex(
                name: "ix_diagnostic_reports_patient_profile_id",
                schema: "clinical",
                table: "diagnostic_reports",
                column: "patient_profile_id");

            migrationBuilder.CreateIndex(
                name: "ix_diagnostic_report_versions_diagnostic_report_id",
                schema: "diagnostics",
                table: "diagnostic_report_versions",
                column: "diagnostic_report_id");

            migrationBuilder.CreateIndex(
                name: "ix_diagnostic_report_versions_performer_tenant_id",
                schema: "diagnostics",
                table: "diagnostic_report_versions",
                column: "performer_tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_diagnostic_report_results_observation_id",
                schema: "diagnostics",
                table: "diagnostic_report_results",
                column: "observation_id");

            migrationBuilder.CreateIndex(
                name: "ix_diagnostic_report_files_file_id",
                schema: "diagnostics",
                table: "diagnostic_report_files",
                column: "file_id");

            migrationBuilder.CreateIndex(
                name: "ix_diagnostic_release_events_imaging_study_id",
                schema: "diagnostics",
                table: "diagnostic_release_events",
                column: "imaging_study_id");

            migrationBuilder.CreateIndex(
                name: "ix_diagnostic_price_schedules_broker_tenant_id",
                schema: "organization_extensions",
                table: "diagnostic_price_schedules",
                column: "broker_tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_diagnostic_price_schedules_diagnostic_unit_site_id",
                schema: "organization_extensions",
                table: "diagnostic_price_schedules",
                column: "diagnostic_unit_site_id");

            migrationBuilder.CreateIndex(
                name: "ix_diagnostic_price_schedules_insurer_tenant_id",
                schema: "organization_extensions",
                table: "diagnostic_price_schedules",
                column: "insurer_tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_deployments_rollback_of_deployment_id",
                schema: "platform_ops",
                table: "deployments",
                column: "rollback_of_deployment_id");

            migrationBuilder.CreateIndex(
                name: "ix_deployments_tenant_id",
                schema: "platform_ops",
                table: "deployments",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_departments_history_department_id",
                schema: "audit",
                table: "departments_history",
                column: "department_id");

            migrationBuilder.CreateIndex(
                name: "ix_departments_cost_center_id",
                schema: "erp",
                table: "departments",
                column: "cost_center_id");

            migrationBuilder.CreateIndex(
                name: "ix_departments_manager_employee_id",
                schema: "erp",
                table: "departments",
                column: "manager_employee_id");

            migrationBuilder.CreateIndex(
                name: "ix_departments_tenant_id",
                schema: "erp",
                table: "departments",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_delivery_proofs_photo_file_id",
                schema: "tracking",
                table: "delivery_proofs",
                column: "photo_file_id");

            migrationBuilder.CreateIndex(
                name: "ix_delivery_proofs_signature_file_id",
                schema: "tracking",
                table: "delivery_proofs",
                column: "signature_file_id");

            migrationBuilder.CreateIndex(
                name: "ix_delegated_permission_sets_tenant_id",
                table: "delegated_permission_sets",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_delegated_permission_set_items_permission_id",
                table: "delegated_permission_set_items",
                column: "permission_id");

            migrationBuilder.CreateIndex(
                name: "ix_delegated_access_grants_encounter_id",
                table: "delegated_access_grants",
                column: "encounter_id");

            migrationBuilder.CreateIndex(
                name: "ix_delegated_access_grants_patient_profile_id",
                table: "delegated_access_grants",
                column: "patient_profile_id");

            migrationBuilder.CreateIndex(
                name: "ix_delegated_access_audit_log_patient_profile_id",
                schema: "audit",
                table: "delegated_access_audit_log",
                column: "patient_profile_id");

            migrationBuilder.CreateIndex(
                name: "ix_delegated_access_approval_requests_encounter_id",
                table: "delegated_access_approval_requests",
                column: "encounter_id");

            migrationBuilder.CreateIndex(
                name: "ix_delegated_access_approval_requests_patient_profile_id",
                table: "delegated_access_approval_requests",
                column: "patient_profile_id");

            migrationBuilder.CreateIndex(
                name: "ix_delegated_access_approval_requests_requested_permission_id",
                table: "delegated_access_approval_requests",
                column: "requested_permission_id");

            migrationBuilder.CreateIndex(
                name: "ix_data_residency_policies_allowed_processing_region_value_set",
                schema: "system_ops",
                table: "data_residency_policies",
                column: "allowed_processing_region_value_set_id");

            migrationBuilder.CreateIndex(
                name: "ix_data_residency_policies_allowed_storage_region_value_set_id",
                schema: "system_ops",
                table: "data_residency_policies",
                column: "allowed_storage_region_value_set_id");

            migrationBuilder.CreateIndex(
                name: "ix_data_residency_policies_data_classification_id",
                schema: "system_ops",
                table: "data_residency_policies",
                column: "data_classification_id");

            migrationBuilder.CreateIndex(
                name: "ix_data_access_log_patient_profile_id",
                schema: "audit",
                table: "data_access_log",
                column: "patient_profile_id");

            migrationBuilder.CreateIndex(
                name: "ix_data_access_log_tenant_id",
                schema: "audit",
                table: "data_access_log",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_dashboards_required_permission_id",
                schema: "reporting",
                table: "dashboards",
                column: "required_permission_id");

            migrationBuilder.CreateIndex(
                name: "ix_dashboards_tenant_id",
                schema: "reporting",
                table: "dashboards",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_custom_audiences_history_custom_audience_id",
                schema: "audit",
                table: "custom_audiences_history",
                column: "custom_audience_id");

            migrationBuilder.CreateIndex(
                name: "ix_cross_border_transfer_events_recipient_tenant_id",
                schema: "system_ops",
                table: "cross_border_transfer_events",
                column: "recipient_tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_cross_border_transfer_events_tenant_id",
                schema: "system_ops",
                table: "cross_border_transfer_events",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_creative_assets_file_id",
                schema: "ads",
                table: "creative_assets",
                column: "file_id");

            migrationBuilder.CreateIndex(
                name: "ix_coverage_eligibility_requests_purpose_value_set_id",
                schema: "insurance",
                table: "coverage_eligibility_requests",
                column: "purpose_value_set_id");

            migrationBuilder.CreateIndex(
                name: "ix_coverage_dependents_dependent_patient_profile_id",
                schema: "insurance",
                table: "coverage_dependents",
                column: "dependent_patient_profile_id");

            migrationBuilder.CreateIndex(
                name: "ix_cost_centers_parent_cost_center_id",
                schema: "accounting",
                table: "cost_centers",
                column: "parent_cost_center_id");

            migrationBuilder.CreateIndex(
                name: "ix_cost_centers_practice_id",
                schema: "accounting",
                table: "cost_centers",
                column: "practice_id");

            migrationBuilder.CreateIndex(
                name: "ix_cost_center_maps_practice_id",
                schema: "accounting",
                table: "cost_center_maps",
                column: "practice_id");

            migrationBuilder.CreateIndex(
                name: "ix_coordination_of_benefits_patient_profile_id",
                schema: "insurance",
                table: "coordination_of_benefits",
                column: "patient_profile_id");

            migrationBuilder.CreateIndex(
                name: "ix_coordination_of_benefits_primary_patient_coverage_id",
                schema: "insurance",
                table: "coordination_of_benefits",
                column: "primary_patient_coverage_id");

            migrationBuilder.CreateIndex(
                name: "ix_coordination_of_benefits_secondary_patient_coverage_id",
                schema: "insurance",
                table: "coordination_of_benefits",
                column: "secondary_patient_coverage_id");

            migrationBuilder.CreateIndex(
                name: "ix_coordination_of_benefits_tertiary_patient_coverage_id",
                schema: "insurance",
                table: "coordination_of_benefits",
                column: "tertiary_patient_coverage_id");

            migrationBuilder.CreateIndex(
                name: "ix_conversion_events_analytics_subject_id",
                schema: "telemetry",
                table: "conversion_events",
                column: "analytics_subject_id");

            migrationBuilder.CreateIndex(
                name: "ix_contracts_history_contract_id",
                schema: "audit",
                table: "contracts_history",
                column: "contract_id");

            migrationBuilder.CreateIndex(
                name: "ix_contracts_tenant_id",
                schema: "erp",
                table: "contracts",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_contract_line_items_account_id",
                schema: "erp",
                table: "contract_line_items",
                column: "account_id");

            migrationBuilder.CreateIndex(
                name: "ix_contract_documents_file_id",
                schema: "erp",
                table: "contract_documents",
                column: "file_id");

            migrationBuilder.CreateIndex(
                name: "ix_context_source_observations_raw_payload_file_id",
                schema: "health_context",
                table: "context_source_observations",
                column: "raw_payload_file_id");

            migrationBuilder.CreateIndex(
                name: "ix_context_agents_owner_tenant_id",
                schema: "health_context",
                table: "context_agents",
                column: "owner_tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_consents_history_consent_id",
                schema: "audit",
                table: "consents_history",
                column: "consent_id");

            migrationBuilder.CreateIndex(
                name: "ix_consents_document_file_id",
                schema: "consent",
                table: "consents",
                column: "document_file_id");

            migrationBuilder.CreateIndex(
                name: "ix_consents_patient_profile_id",
                schema: "consent",
                table: "consents",
                column: "patient_profile_id");

            migrationBuilder.CreateIndex(
                name: "ix_consents_tenant_id",
                schema: "consent",
                table: "consents",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_consent_provisions_actor_tenant_id",
                schema: "consent",
                table: "consent_provisions",
                column: "actor_tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_conditions_history_condition_id",
                schema: "audit",
                table: "conditions_history",
                column: "condition_id");

            migrationBuilder.CreateIndex(
                name: "ix_conditions_patient_profile_id",
                schema: "clinical",
                table: "conditions",
                column: "patient_profile_id");

            migrationBuilder.CreateIndex(
                name: "ix_clinical_units_history_clinical_unit_id",
                schema: "audit",
                table: "clinical_units_history",
                column: "clinical_unit_id");

            migrationBuilder.CreateIndex(
                name: "ix_clinical_note_headers_history_clinical_note_header_id",
                schema: "audit",
                table: "clinical_note_headers_history",
                column: "clinical_note_header_id");

            migrationBuilder.CreateIndex(
                name: "ix_clinical_note_headers_encounter_id",
                schema: "chart",
                table: "clinical_note_headers",
                column: "encounter_id");

            migrationBuilder.CreateIndex(
                name: "ix_clinical_note_headers_patient_profile_id",
                schema: "chart",
                table: "clinical_note_headers",
                column: "patient_profile_id");

            migrationBuilder.CreateIndex(
                name: "ix_clinical_media_device_id",
                schema: "diagnostics",
                table: "clinical_media",
                column: "device_id");

            migrationBuilder.CreateIndex(
                name: "ix_clinical_media_diagnostic_report_id",
                schema: "diagnostics",
                table: "clinical_media",
                column: "diagnostic_report_id");

            migrationBuilder.CreateIndex(
                name: "ix_clinical_media_encounter_id",
                schema: "diagnostics",
                table: "clinical_media",
                column: "encounter_id");

            migrationBuilder.CreateIndex(
                name: "ix_clinical_media_file_id",
                schema: "diagnostics",
                table: "clinical_media",
                column: "file_id");

            migrationBuilder.CreateIndex(
                name: "ix_clinical_media_patient_profile_id",
                schema: "diagnostics",
                table: "clinical_media",
                column: "patient_profile_id");

            migrationBuilder.CreateIndex(
                name: "ix_clinical_alerts_history_clinical_alert_id",
                schema: "audit",
                table: "clinical_alerts_history",
                column: "clinical_alert_id");

            migrationBuilder.CreateIndex(
                name: "ix_clinical_alerts_encounter_id",
                schema: "clinical_ext",
                table: "clinical_alerts",
                column: "encounter_id");

            migrationBuilder.CreateIndex(
                name: "ix_clinical_alerts_patient_profile_id",
                schema: "clinical_ext",
                table: "clinical_alerts",
                column: "patient_profile_id");

            migrationBuilder.CreateIndex(
                name: "ix_clinical_access_grants_branch_id",
                schema: "authz",
                table: "clinical_access_grants",
                column: "branch_id");

            migrationBuilder.CreateIndex(
                name: "ix_clinical_access_grants_consent_id",
                schema: "authz",
                table: "clinical_access_grants",
                column: "consent_id");

            migrationBuilder.CreateIndex(
                name: "ix_clinical_access_grants_encounter_id",
                schema: "authz",
                table: "clinical_access_grants",
                column: "encounter_id");

            migrationBuilder.CreateIndex(
                name: "ix_clinical_access_grants_patient_profile_id",
                schema: "authz",
                table: "clinical_access_grants",
                column: "patient_profile_id");

            migrationBuilder.CreateIndex(
                name: "ix_clinical_access_grants_tenant_id",
                schema: "authz",
                table: "clinical_access_grants",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_client_contexts_analytics_subject_id",
                schema: "telemetry",
                table: "client_contexts",
                column: "analytics_subject_id");

            migrationBuilder.CreateIndex(
                name: "ix_client_contexts_session_id",
                schema: "telemetry",
                table: "client_contexts",
                column: "session_id");

            migrationBuilder.CreateIndex(
                name: "ix_client_contexts_session_journey_id",
                schema: "telemetry",
                table: "client_contexts",
                column: "session_journey_id");

            migrationBuilder.CreateIndex(
                name: "ix_claim_disputes_claim_adjudication_version_id",
                schema: "insurance",
                table: "claim_disputes",
                column: "claim_adjudication_version_id");

            migrationBuilder.CreateIndex(
                name: "ix_claim_disputes_supporting_evidence_file_id",
                schema: "insurance",
                table: "claim_disputes",
                column: "supporting_evidence_file_id");

            migrationBuilder.CreateIndex(
                name: "ix_chart_template_assignments_practice_id",
                schema: "chart",
                table: "chart_template_assignments",
                column: "practice_id");

            migrationBuilder.CreateIndex(
                name: "ix_cds_rules_history_cds_rule_id",
                schema: "audit",
                table: "cds_rules_history",
                column: "cds_rule_id");

            migrationBuilder.CreateIndex(
                name: "ix_cds_rules_tenant_id",
                schema: "clinical_ext",
                table: "cds_rules",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_catalog_import_batches_code_system_version_id",
                schema: "terminology",
                table: "catalog_import_batches",
                column: "code_system_version_id");

            migrationBuilder.CreateIndex(
                name: "ix_catalog_import_batches_file_id",
                schema: "terminology",
                table: "catalog_import_batches",
                column: "file_id");

            migrationBuilder.CreateIndex(
                name: "ix_care_teams_history_care_team_id",
                schema: "audit",
                table: "care_teams_history",
                column: "care_team_id");

            migrationBuilder.CreateIndex(
                name: "ix_care_teams_patient_profile_id",
                schema: "clinical_ext",
                table: "care_teams",
                column: "patient_profile_id");

            migrationBuilder.CreateIndex(
                name: "ix_care_teams_tenant_id",
                schema: "clinical_ext",
                table: "care_teams",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_care_team_members_related_person_id",
                schema: "clinical_ext",
                table: "care_team_members",
                column: "related_person_id");

            migrationBuilder.CreateIndex(
                name: "ix_care_spaces_history_care_space_id",
                schema: "audit",
                table: "care_spaces_history",
                column: "care_space_id");

            migrationBuilder.CreateIndex(
                name: "ix_care_plans_history_care_plan_id",
                schema: "audit",
                table: "care_plans_history",
                column: "care_plan_id");

            migrationBuilder.CreateIndex(
                name: "ix_care_plans_condition_id",
                schema: "chart",
                table: "care_plans",
                column: "condition_id");

            migrationBuilder.CreateIndex(
                name: "ix_care_plans_encounter_id",
                schema: "chart",
                table: "care_plans",
                column: "encounter_id");

            migrationBuilder.CreateIndex(
                name: "ix_care_plans_patient_profile_id",
                schema: "chart",
                table: "care_plans",
                column: "patient_profile_id");

            migrationBuilder.CreateIndex(
                name: "ix_care_gaps_patient_profile_id",
                schema: "clinical_ext",
                table: "care_gaps",
                column: "patient_profile_id");

            migrationBuilder.CreateIndex(
                name: "ix_care_episodes_patient_profile_id",
                schema: "clinical",
                table: "care_episodes",
                column: "patient_profile_id");

            migrationBuilder.CreateIndex(
                name: "ix_care_episodes_tenant_id",
                schema: "clinical",
                table: "care_episodes",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_campaigns_history_campaign_id",
                schema: "audit",
                table: "campaigns_history",
                column: "campaign_id");

            migrationBuilder.CreateIndex(
                name: "ix_business_managers_tenant_id",
                schema: "ads",
                table: "business_managers",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_budgets_fiscal_year_id",
                schema: "billing",
                table: "budgets",
                column: "fiscal_year_id");

            migrationBuilder.CreateIndex(
                name: "ix_budgets_practice_id",
                schema: "billing",
                table: "budgets",
                column: "practice_id");

            migrationBuilder.CreateIndex(
                name: "ix_budget_lines_account_id",
                schema: "billing",
                table: "budget_lines",
                column: "account_id");

            migrationBuilder.CreateIndex(
                name: "ix_budget_lines_cost_center_id",
                schema: "billing",
                table: "budget_lines",
                column: "cost_center_id");

            migrationBuilder.CreateIndex(
                name: "ix_budget_lines_fiscal_period_id",
                schema: "billing",
                table: "budget_lines",
                column: "fiscal_period_id");

            migrationBuilder.CreateIndex(
                name: "ix_broker_clients_employer_group_id",
                schema: "insurance",
                table: "broker_clients",
                column: "employer_group_id");

            migrationBuilder.CreateIndex(
                name: "ix_broker_clients_patient_profile_id",
                schema: "insurance",
                table: "broker_clients",
                column: "patient_profile_id");

            migrationBuilder.CreateIndex(
                name: "ix_broker_carrier_agreements_contract_file_id",
                schema: "insurance",
                table: "broker_carrier_agreements",
                column: "contract_file_id");

            migrationBuilder.CreateIndex(
                name: "ix_booking_policies_history_booking_policy_id",
                schema: "audit",
                table: "booking_policies_history",
                column: "booking_policy_id");

            migrationBuilder.CreateIndex(
                name: "ix_booking_policies_practice_id",
                schema: "scheduling",
                table: "booking_policies",
                column: "practice_id");

            migrationBuilder.CreateIndex(
                name: "ix_booking_policies_tenant_id",
                schema: "scheduling",
                table: "booking_policies",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_booking_cancellations_fee_payment_intent_id",
                schema: "scheduling",
                table: "booking_cancellations",
                column: "fee_payment_intent_id");

            migrationBuilder.CreateIndex(
                name: "ix_bills_history_bill_id",
                schema: "audit",
                table: "bills_history",
                column: "bill_id");

            migrationBuilder.CreateIndex(
                name: "ix_bills_practice_id",
                schema: "billing",
                table: "bills",
                column: "practice_id");

            migrationBuilder.CreateIndex(
                name: "ix_bill_lines_cost_center_id",
                schema: "billing",
                table: "bill_lines",
                column: "cost_center_id");

            migrationBuilder.CreateIndex(
                name: "ix_bill_lines_expense_account_id",
                schema: "billing",
                table: "bill_lines",
                column: "expense_account_id");

            migrationBuilder.CreateIndex(
                name: "ix_backup_policies_tenant_id",
                schema: "system_ops",
                table: "backup_policies",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_availability_slots_appointment_id",
                schema: "clinical_ext",
                table: "availability_slots",
                column: "appointment_id");

            migrationBuilder.CreateIndex(
                name: "ix_availability_slots_care_space_id",
                schema: "clinical_ext",
                table: "availability_slots",
                column: "care_space_id");

            migrationBuilder.CreateIndex(
                name: "ix_audit_log_branch_id",
                schema: "audit",
                table: "audit_log",
                column: "branch_id");

            migrationBuilder.CreateIndex(
                name: "ix_audit_log_device_id",
                schema: "audit",
                table: "audit_log",
                column: "device_id");

            migrationBuilder.CreateIndex(
                name: "ix_audit_log_tenant_id",
                schema: "audit",
                table: "audit_log",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_assets_history_asset_id",
                schema: "audit",
                table: "assets_history",
                column: "asset_id");

            migrationBuilder.CreateIndex(
                name: "ix_assets_account_id",
                schema: "accounting",
                table: "assets",
                column: "account_id");

            migrationBuilder.CreateIndex(
                name: "ix_assets_practice_id",
                schema: "accounting",
                table: "assets",
                column: "practice_id");

            migrationBuilder.CreateIndex(
                name: "ix_asset_depreciations_fiscal_period_id",
                schema: "accounting",
                table: "asset_depreciations",
                column: "fiscal_period_id");

            migrationBuilder.CreateIndex(
                name: "ix_artifacts_file_id",
                schema: "platform_ops",
                table: "artifacts",
                column: "file_id");

            migrationBuilder.CreateIndex(
                name: "ix_artifacts_tenant_id",
                schema: "platform_ops",
                table: "artifacts",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_appointments_branch_id",
                schema: "clinical",
                table: "appointments",
                column: "branch_id");

            migrationBuilder.CreateIndex(
                name: "ix_appointments_patient_profile_id",
                schema: "clinical",
                table: "appointments",
                column: "patient_profile_id");

            migrationBuilder.CreateIndex(
                name: "ix_appointments_tenant_id",
                schema: "clinical",
                table: "appointments",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_appointment_reminders_notification_request_id",
                schema: "scheduling",
                table: "appointment_reminders",
                column: "notification_request_id");

            migrationBuilder.CreateIndex(
                name: "ix_appointment_bookings_history_appointment_booking_id",
                schema: "audit",
                table: "appointment_bookings_history",
                column: "appointment_booking_id");

            migrationBuilder.CreateIndex(
                name: "ix_appointment_bookings_booking_policy_id",
                schema: "scheduling",
                table: "appointment_bookings",
                column: "booking_policy_id");

            migrationBuilder.CreateIndex(
                name: "ix_appointment_bookings_patient_profile_id",
                schema: "scheduling",
                table: "appointment_bookings",
                column: "patient_profile_id");

            migrationBuilder.CreateIndex(
                name: "ix_appointment_bookings_tenant_id",
                schema: "scheduling",
                table: "appointment_bookings",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_analytics_subjects_created_from_consent_id",
                schema: "telemetry",
                table: "analytics_subjects",
                column: "created_from_consent_id");

            migrationBuilder.CreateIndex(
                name: "ix_analytics_subjects_patient_profile_id",
                schema: "telemetry",
                table: "analytics_subjects",
                column: "patient_profile_id");

            migrationBuilder.CreateIndex(
                name: "ix_allergy_intolerances_history_allergy_intolerance_id",
                schema: "audit",
                table: "allergy_intolerances_history",
                column: "allergy_intolerance_id");

            migrationBuilder.CreateIndex(
                name: "ix_allergy_intolerances_patient_profile_id",
                schema: "clinical",
                table: "allergy_intolerances",
                column: "patient_profile_id");

            migrationBuilder.CreateIndex(
                name: "ix_ads_history_ad_id",
                schema: "audit",
                table: "ads_history",
                column: "ad_id");

            migrationBuilder.CreateIndex(
                name: "ix_ad_sets_history_ad_set_id",
                schema: "audit",
                table: "ad_sets_history",
                column: "ad_set_id");

            migrationBuilder.CreateIndex(
                name: "ix_ad_partners_tenant_id",
                schema: "ads",
                table: "ad_partners",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_ad_invoices_payment_intent_id",
                schema: "ads",
                table: "ad_invoices",
                column: "payment_intent_id");

            migrationBuilder.CreateIndex(
                name: "ix_ad_creatives_history_ad_creative_id",
                schema: "audit",
                table: "ad_creatives_history",
                column: "ad_creative_id");

            migrationBuilder.CreateIndex(
                name: "ix_ad_creatives_primary_media_file_id",
                schema: "ads",
                table: "ad_creatives",
                column: "primary_media_file_id");

            migrationBuilder.CreateIndex(
                name: "ix_ad_accounts_history_ad_account_id",
                schema: "audit",
                table: "ad_accounts_history",
                column: "ad_account_id");

            migrationBuilder.CreateIndex(
                name: "ix_ad_accounts_funding_payment_method_id",
                schema: "ads",
                table: "ad_accounts",
                column: "funding_payment_method_id");

            migrationBuilder.CreateIndex(
                name: "ix_accounts_history_account_id",
                schema: "audit",
                table: "accounts_history",
                column: "account_id");

            migrationBuilder.CreateIndex(
                name: "ix_accounts_practice_id",
                schema: "accounting",
                table: "accounts",
                column: "practice_id");

            migrationBuilder.CreateIndex(
                name: "ix_account_groups_practice_id",
                schema: "accounting",
                table: "account_groups",
                column: "practice_id");

            migrationBuilder.CreateIndex(
                name: "ix_access_policies_tenant_id",
                schema: "authz",
                table: "access_policies",
                column: "tenant_id");

            migrationBuilder.AddForeignKey(
                name: "fk_access_policies_tenants_tenant_id",
                schema: "authz",
                table: "access_policies",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_account_groups_practices_practice_id",
                schema: "accounting",
                table: "account_groups",
                column: "practice_id",
                principalSchema: "practice",
                principalTable: "practices",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_accounts_practices_practice_id",
                schema: "accounting",
                table: "accounts",
                column: "practice_id",
                principalSchema: "practice",
                principalTable: "practices",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_accounts_history_accounts_account_id",
                schema: "audit",
                table: "accounts_history",
                column: "account_id",
                principalSchema: "accounting",
                principalTable: "accounts",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_ad_accounts_payment_methods_funding_payment_method_id",
                schema: "ads",
                table: "ad_accounts",
                column: "funding_payment_method_id",
                principalSchema: "payments",
                principalTable: "payment_methods",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_ad_accounts_history_ad_accounts_ad_account_id",
                schema: "audit",
                table: "ad_accounts_history",
                column: "ad_account_id",
                principalSchema: "ads",
                principalTable: "ad_accounts",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_ad_creatives_files_primary_media_file_id",
                schema: "ads",
                table: "ad_creatives",
                column: "primary_media_file_id",
                principalSchema: "common",
                principalTable: "files",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_ad_creatives_history_ad_creatives_ad_creative_id",
                schema: "audit",
                table: "ad_creatives_history",
                column: "ad_creative_id",
                principalSchema: "ads",
                principalTable: "ad_creatives",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_ad_invoices_payment_intents_payment_intent_id",
                schema: "ads",
                table: "ad_invoices",
                column: "payment_intent_id",
                principalSchema: "payments",
                principalTable: "payment_intents",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_ad_partners_tenants_tenant_id",
                schema: "ads",
                table: "ad_partners",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_ad_sets_history_ad_sets_ad_set_id",
                schema: "audit",
                table: "ad_sets_history",
                column: "ad_set_id",
                principalSchema: "ads",
                principalTable: "ad_sets",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_ads_history_ads_ad_id",
                schema: "audit",
                table: "ads_history",
                column: "ad_id",
                principalSchema: "ads",
                principalTable: "ads",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_allergy_intolerances_patient_profiles_patient_profile_id",
                schema: "clinical",
                table: "allergy_intolerances",
                column: "patient_profile_id",
                principalSchema: "profiles",
                principalTable: "patient_profiles",
                principalColumn: "profile_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_allergy_intolerances_history_allergy_intolerances_allergy_i",
                schema: "audit",
                table: "allergy_intolerances_history",
                column: "allergy_intolerance_id",
                principalSchema: "clinical",
                principalTable: "allergy_intolerances",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_analytics_subjects_consents_created_from_consent_id",
                schema: "telemetry",
                table: "analytics_subjects",
                column: "created_from_consent_id",
                principalSchema: "consent",
                principalTable: "consents",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_analytics_subjects_patient_profiles_patient_profile_id",
                schema: "telemetry",
                table: "analytics_subjects",
                column: "patient_profile_id",
                principalSchema: "profiles",
                principalTable: "patient_profiles",
                principalColumn: "profile_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_appointment_bookings_booking_policies_booking_policy_id",
                schema: "scheduling",
                table: "appointment_bookings",
                column: "booking_policy_id",
                principalSchema: "scheduling",
                principalTable: "booking_policies",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_appointment_bookings_patient_profiles_patient_profile_id",
                schema: "scheduling",
                table: "appointment_bookings",
                column: "patient_profile_id",
                principalSchema: "profiles",
                principalTable: "patient_profiles",
                principalColumn: "profile_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_appointment_bookings_tenants_tenant_id",
                schema: "scheduling",
                table: "appointment_bookings",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_appointment_bookings_history_appointment_bookings_appointme",
                schema: "audit",
                table: "appointment_bookings_history",
                column: "appointment_booking_id",
                principalSchema: "scheduling",
                principalTable: "appointment_bookings",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_appointment_reminders_notification_requests_notification_re",
                schema: "scheduling",
                table: "appointment_reminders",
                column: "notification_request_id",
                principalSchema: "messaging",
                principalTable: "notification_requests",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_appointments_branches_branch_id",
                schema: "clinical",
                table: "appointments",
                column: "branch_id",
                principalSchema: "directory",
                principalTable: "branches",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_appointments_patient_profiles_patient_profile_id",
                schema: "clinical",
                table: "appointments",
                column: "patient_profile_id",
                principalSchema: "profiles",
                principalTable: "patient_profiles",
                principalColumn: "profile_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_appointments_tenants_tenant_id",
                schema: "clinical",
                table: "appointments",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_artifacts_files_file_id",
                schema: "platform_ops",
                table: "artifacts",
                column: "file_id",
                principalSchema: "common",
                principalTable: "files",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_artifacts_tenants_tenant_id",
                schema: "platform_ops",
                table: "artifacts",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_asset_depreciations_fiscal_periods_fiscal_period_id",
                schema: "accounting",
                table: "asset_depreciations",
                column: "fiscal_period_id",
                principalSchema: "accounting",
                principalTable: "fiscal_periods",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_assets_accounts_account_id",
                schema: "accounting",
                table: "assets",
                column: "account_id",
                principalSchema: "accounting",
                principalTable: "accounts",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_assets_practices_practice_id",
                schema: "accounting",
                table: "assets",
                column: "practice_id",
                principalSchema: "practice",
                principalTable: "practices",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_assets_history_assets_asset_id",
                schema: "audit",
                table: "assets_history",
                column: "asset_id",
                principalSchema: "accounting",
                principalTable: "assets",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_audit_log_branches_branch_id",
                schema: "audit",
                table: "audit_log",
                column: "branch_id",
                principalSchema: "directory",
                principalTable: "branches",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_audit_log_devices_device_id",
                schema: "audit",
                table: "audit_log",
                column: "device_id",
                principalSchema: "iam",
                principalTable: "devices",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_audit_log_tenants_tenant_id",
                schema: "audit",
                table: "audit_log",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_availability_slots_appointments_appointment_id",
                schema: "clinical_ext",
                table: "availability_slots",
                column: "appointment_id",
                principalSchema: "clinical",
                principalTable: "appointments",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_availability_slots_care_spaces_care_space_id",
                schema: "clinical_ext",
                table: "availability_slots",
                column: "care_space_id",
                principalSchema: "practice",
                principalTable: "care_spaces",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_backup_policies_tenants_tenant_id",
                schema: "system_ops",
                table: "backup_policies",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_bill_lines_accounts_expense_account_id",
                schema: "billing",
                table: "bill_lines",
                column: "expense_account_id",
                principalSchema: "accounting",
                principalTable: "accounts",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_bill_lines_cost_centers_cost_center_id",
                schema: "billing",
                table: "bill_lines",
                column: "cost_center_id",
                principalSchema: "accounting",
                principalTable: "cost_centers",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_bills_practices_practice_id",
                schema: "billing",
                table: "bills",
                column: "practice_id",
                principalSchema: "practice",
                principalTable: "practices",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_bills_history_bills_bill_id",
                schema: "audit",
                table: "bills_history",
                column: "bill_id",
                principalSchema: "billing",
                principalTable: "bills",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_booking_cancellations_payment_intents_fee_payment_intent_id",
                schema: "scheduling",
                table: "booking_cancellations",
                column: "fee_payment_intent_id",
                principalSchema: "payments",
                principalTable: "payment_intents",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_booking_policies_practices_practice_id",
                schema: "scheduling",
                table: "booking_policies",
                column: "practice_id",
                principalSchema: "practice",
                principalTable: "practices",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_booking_policies_tenants_tenant_id",
                schema: "scheduling",
                table: "booking_policies",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_booking_policies_history_booking_policies_booking_policy_id",
                schema: "audit",
                table: "booking_policies_history",
                column: "booking_policy_id",
                principalSchema: "scheduling",
                principalTable: "booking_policies",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_broker_carrier_agreements_files_contract_file_id",
                schema: "insurance",
                table: "broker_carrier_agreements",
                column: "contract_file_id",
                principalSchema: "common",
                principalTable: "files",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_broker_clients_employer_groups_employer_group_id",
                schema: "insurance",
                table: "broker_clients",
                column: "employer_group_id",
                principalSchema: "insurance",
                principalTable: "employer_groups",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_broker_clients_patient_profiles_patient_profile_id",
                schema: "insurance",
                table: "broker_clients",
                column: "patient_profile_id",
                principalSchema: "profiles",
                principalTable: "patient_profiles",
                principalColumn: "profile_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_budget_lines_accounts_account_id",
                schema: "billing",
                table: "budget_lines",
                column: "account_id",
                principalSchema: "accounting",
                principalTable: "accounts",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_budget_lines_cost_centers_cost_center_id",
                schema: "billing",
                table: "budget_lines",
                column: "cost_center_id",
                principalSchema: "accounting",
                principalTable: "cost_centers",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_budget_lines_fiscal_periods_fiscal_period_id",
                schema: "billing",
                table: "budget_lines",
                column: "fiscal_period_id",
                principalSchema: "accounting",
                principalTable: "fiscal_periods",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_budgets_fiscal_years_fiscal_year_id",
                schema: "billing",
                table: "budgets",
                column: "fiscal_year_id",
                principalSchema: "accounting",
                principalTable: "fiscal_years",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_budgets_practices_practice_id",
                schema: "billing",
                table: "budgets",
                column: "practice_id",
                principalSchema: "practice",
                principalTable: "practices",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_business_managers_tenants_tenant_id",
                schema: "ads",
                table: "business_managers",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_campaigns_history_campaigns_campaign_id",
                schema: "audit",
                table: "campaigns_history",
                column: "campaign_id",
                principalSchema: "ads",
                principalTable: "campaigns",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_care_episodes_patient_profiles_patient_profile_id",
                schema: "clinical",
                table: "care_episodes",
                column: "patient_profile_id",
                principalSchema: "profiles",
                principalTable: "patient_profiles",
                principalColumn: "profile_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_care_episodes_tenants_tenant_id",
                schema: "clinical",
                table: "care_episodes",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_care_gaps_patient_profiles_patient_profile_id",
                schema: "clinical_ext",
                table: "care_gaps",
                column: "patient_profile_id",
                principalSchema: "profiles",
                principalTable: "patient_profiles",
                principalColumn: "profile_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_care_plans_conditions_condition_id",
                schema: "chart",
                table: "care_plans",
                column: "condition_id",
                principalSchema: "clinical",
                principalTable: "conditions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_care_plans_encounters_encounter_id",
                schema: "chart",
                table: "care_plans",
                column: "encounter_id",
                principalSchema: "clinical",
                principalTable: "encounters",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_care_plans_patient_profiles_patient_profile_id",
                schema: "chart",
                table: "care_plans",
                column: "patient_profile_id",
                principalSchema: "profiles",
                principalTable: "patient_profiles",
                principalColumn: "profile_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_care_plans_history_care_plans_care_plan_id",
                schema: "audit",
                table: "care_plans_history",
                column: "care_plan_id",
                principalSchema: "chart",
                principalTable: "care_plans",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_care_spaces_history_care_spaces_care_space_id",
                schema: "audit",
                table: "care_spaces_history",
                column: "care_space_id",
                principalSchema: "practice",
                principalTable: "care_spaces",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_care_team_members_related_persons_related_person_id",
                schema: "clinical_ext",
                table: "care_team_members",
                column: "related_person_id",
                principalSchema: "profiles",
                principalTable: "related_persons",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_care_teams_patient_profiles_patient_profile_id",
                schema: "clinical_ext",
                table: "care_teams",
                column: "patient_profile_id",
                principalSchema: "profiles",
                principalTable: "patient_profiles",
                principalColumn: "profile_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_care_teams_tenants_tenant_id",
                schema: "clinical_ext",
                table: "care_teams",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_care_teams_history_care_teams_care_team_id",
                schema: "audit",
                table: "care_teams_history",
                column: "care_team_id",
                principalSchema: "clinical_ext",
                principalTable: "care_teams",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_catalog_import_batches_code_system_versions_code_system_ver",
                schema: "terminology",
                table: "catalog_import_batches",
                column: "code_system_version_id",
                principalSchema: "terminology",
                principalTable: "code_system_versions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_catalog_import_batches_files_file_id",
                schema: "terminology",
                table: "catalog_import_batches",
                column: "file_id",
                principalSchema: "common",
                principalTable: "files",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_cds_rules_tenants_tenant_id",
                schema: "clinical_ext",
                table: "cds_rules",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_cds_rules_history_cds_rules_cds_rule_id",
                schema: "audit",
                table: "cds_rules_history",
                column: "cds_rule_id",
                principalSchema: "clinical_ext",
                principalTable: "cds_rules",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_chart_template_assignments_practices_practice_id",
                schema: "chart",
                table: "chart_template_assignments",
                column: "practice_id",
                principalSchema: "practice",
                principalTable: "practices",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_claim_disputes_claim_adjudication_versions_claim_adjudicati",
                schema: "insurance",
                table: "claim_disputes",
                column: "claim_adjudication_version_id",
                principalSchema: "insurance",
                principalTable: "claim_adjudication_versions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_claim_disputes_files_supporting_evidence_file_id",
                schema: "insurance",
                table: "claim_disputes",
                column: "supporting_evidence_file_id",
                principalSchema: "common",
                principalTable: "files",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_client_contexts_analytics_subjects_analytics_subject_id",
                schema: "telemetry",
                table: "client_contexts",
                column: "analytics_subject_id",
                principalSchema: "telemetry",
                principalTable: "analytics_subjects",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_client_contexts_session_journeys_session_journey_id",
                schema: "telemetry",
                table: "client_contexts",
                column: "session_journey_id",
                principalSchema: "telemetry",
                principalTable: "session_journeys",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_client_contexts_sessions_session_id",
                schema: "telemetry",
                table: "client_contexts",
                column: "session_id",
                principalSchema: "iam",
                principalTable: "sessions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_clinical_access_grants_branches_branch_id",
                schema: "authz",
                table: "clinical_access_grants",
                column: "branch_id",
                principalSchema: "directory",
                principalTable: "branches",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_clinical_access_grants_consents_consent_id",
                schema: "authz",
                table: "clinical_access_grants",
                column: "consent_id",
                principalSchema: "consent",
                principalTable: "consents",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_clinical_access_grants_encounters_encounter_id",
                schema: "authz",
                table: "clinical_access_grants",
                column: "encounter_id",
                principalSchema: "clinical",
                principalTable: "encounters",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_clinical_access_grants_patient_profiles_patient_profile_id",
                schema: "authz",
                table: "clinical_access_grants",
                column: "patient_profile_id",
                principalSchema: "profiles",
                principalTable: "patient_profiles",
                principalColumn: "profile_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_clinical_access_grants_tenants_tenant_id",
                schema: "authz",
                table: "clinical_access_grants",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_clinical_alerts_encounters_encounter_id",
                schema: "clinical_ext",
                table: "clinical_alerts",
                column: "encounter_id",
                principalSchema: "clinical",
                principalTable: "encounters",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_clinical_alerts_patient_profiles_patient_profile_id",
                schema: "clinical_ext",
                table: "clinical_alerts",
                column: "patient_profile_id",
                principalSchema: "profiles",
                principalTable: "patient_profiles",
                principalColumn: "profile_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_clinical_alerts_history_clinical_alerts_clinical_alert_id",
                schema: "audit",
                table: "clinical_alerts_history",
                column: "clinical_alert_id",
                principalSchema: "clinical_ext",
                principalTable: "clinical_alerts",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_clinical_media_devices_device_id",
                schema: "diagnostics",
                table: "clinical_media",
                column: "device_id",
                principalSchema: "iam",
                principalTable: "devices",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_clinical_media_diagnostic_reports_diagnostic_report_id",
                schema: "diagnostics",
                table: "clinical_media",
                column: "diagnostic_report_id",
                principalSchema: "clinical",
                principalTable: "diagnostic_reports",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_clinical_media_encounters_encounter_id",
                schema: "diagnostics",
                table: "clinical_media",
                column: "encounter_id",
                principalSchema: "clinical",
                principalTable: "encounters",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_clinical_media_files_file_id",
                schema: "diagnostics",
                table: "clinical_media",
                column: "file_id",
                principalSchema: "common",
                principalTable: "files",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_clinical_media_patient_profiles_patient_profile_id",
                schema: "diagnostics",
                table: "clinical_media",
                column: "patient_profile_id",
                principalSchema: "profiles",
                principalTable: "patient_profiles",
                principalColumn: "profile_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_clinical_note_headers_encounters_encounter_id",
                schema: "chart",
                table: "clinical_note_headers",
                column: "encounter_id",
                principalSchema: "clinical",
                principalTable: "encounters",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_clinical_note_headers_patient_profiles_patient_profile_id",
                schema: "chart",
                table: "clinical_note_headers",
                column: "patient_profile_id",
                principalSchema: "profiles",
                principalTable: "patient_profiles",
                principalColumn: "profile_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_clinical_note_headers_history_clinical_note_headers_clinica",
                schema: "audit",
                table: "clinical_note_headers_history",
                column: "clinical_note_header_id",
                principalSchema: "chart",
                principalTable: "clinical_note_headers",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_clinical_units_history_clinical_units_clinical_unit_id",
                schema: "audit",
                table: "clinical_units_history",
                column: "clinical_unit_id",
                principalSchema: "practice",
                principalTable: "clinical_units",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_conditions_patient_profiles_patient_profile_id",
                schema: "clinical",
                table: "conditions",
                column: "patient_profile_id",
                principalSchema: "profiles",
                principalTable: "patient_profiles",
                principalColumn: "profile_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_conditions_history_conditions_condition_id",
                schema: "audit",
                table: "conditions_history",
                column: "condition_id",
                principalSchema: "clinical",
                principalTable: "conditions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_consent_provisions_tenants_actor_tenant_id",
                schema: "consent",
                table: "consent_provisions",
                column: "actor_tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_consents_files_document_file_id",
                schema: "consent",
                table: "consents",
                column: "document_file_id",
                principalSchema: "common",
                principalTable: "files",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_consents_patient_profiles_patient_profile_id",
                schema: "consent",
                table: "consents",
                column: "patient_profile_id",
                principalSchema: "profiles",
                principalTable: "patient_profiles",
                principalColumn: "profile_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_consents_tenants_tenant_id",
                schema: "consent",
                table: "consents",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_consents_history_consents_consent_id",
                schema: "audit",
                table: "consents_history",
                column: "consent_id",
                principalSchema: "consent",
                principalTable: "consents",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_context_agents_tenants_owner_tenant_id",
                schema: "health_context",
                table: "context_agents",
                column: "owner_tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_context_source_observations_files_raw_payload_file_id",
                schema: "health_context",
                table: "context_source_observations",
                column: "raw_payload_file_id",
                principalSchema: "common",
                principalTable: "files",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_contract_documents_files_file_id",
                schema: "erp",
                table: "contract_documents",
                column: "file_id",
                principalSchema: "common",
                principalTable: "files",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_contract_line_items_accounts_account_id",
                schema: "erp",
                table: "contract_line_items",
                column: "account_id",
                principalSchema: "accounting",
                principalTable: "accounts",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_contracts_tenants_tenant_id",
                schema: "erp",
                table: "contracts",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_contracts_history_contracts_contract_id",
                schema: "audit",
                table: "contracts_history",
                column: "contract_id",
                principalSchema: "erp",
                principalTable: "contracts",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_conversion_events_analytics_subjects_analytics_subject_id",
                schema: "telemetry",
                table: "conversion_events",
                column: "analytics_subject_id",
                principalSchema: "telemetry",
                principalTable: "analytics_subjects",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_coordination_of_benefits_patient_coverages_primary_patient_",
                schema: "insurance",
                table: "coordination_of_benefits",
                column: "primary_patient_coverage_id",
                principalSchema: "insurance",
                principalTable: "patient_coverages",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_coordination_of_benefits_patient_coverages_secondary_patien",
                schema: "insurance",
                table: "coordination_of_benefits",
                column: "secondary_patient_coverage_id",
                principalSchema: "insurance",
                principalTable: "patient_coverages",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_coordination_of_benefits_patient_coverages_tertiary_patient",
                schema: "insurance",
                table: "coordination_of_benefits",
                column: "tertiary_patient_coverage_id",
                principalSchema: "insurance",
                principalTable: "patient_coverages",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_coordination_of_benefits_patient_profiles_patient_profile_id",
                schema: "insurance",
                table: "coordination_of_benefits",
                column: "patient_profile_id",
                principalSchema: "profiles",
                principalTable: "patient_profiles",
                principalColumn: "profile_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_cost_center_maps_practices_practice_id",
                schema: "accounting",
                table: "cost_center_maps",
                column: "practice_id",
                principalSchema: "practice",
                principalTable: "practices",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_cost_centers_cost_centers_parent_cost_center_id",
                schema: "accounting",
                table: "cost_centers",
                column: "parent_cost_center_id",
                principalSchema: "accounting",
                principalTable: "cost_centers",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_cost_centers_practices_practice_id",
                schema: "accounting",
                table: "cost_centers",
                column: "practice_id",
                principalSchema: "practice",
                principalTable: "practices",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_coverage_dependents_patient_profiles_dependent_patient_prof",
                schema: "insurance",
                table: "coverage_dependents",
                column: "dependent_patient_profile_id",
                principalSchema: "profiles",
                principalTable: "patient_profiles",
                principalColumn: "profile_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_coverage_eligibility_requests_value_sets_purpose_value_set_",
                schema: "insurance",
                table: "coverage_eligibility_requests",
                column: "purpose_value_set_id",
                principalSchema: "terminology",
                principalTable: "value_sets",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_creative_assets_files_file_id",
                schema: "ads",
                table: "creative_assets",
                column: "file_id",
                principalSchema: "common",
                principalTable: "files",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_cross_border_transfer_events_tenants_recipient_tenant_id",
                schema: "system_ops",
                table: "cross_border_transfer_events",
                column: "recipient_tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_cross_border_transfer_events_tenants_tenant_id",
                schema: "system_ops",
                table: "cross_border_transfer_events",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_custom_audiences_history_custom_audiences_custom_audience_id",
                schema: "audit",
                table: "custom_audiences_history",
                column: "custom_audience_id",
                principalSchema: "ads",
                principalTable: "custom_audiences",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_dashboards_permissions_required_permission_id",
                schema: "reporting",
                table: "dashboards",
                column: "required_permission_id",
                principalSchema: "authz",
                principalTable: "permissions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_dashboards_tenants_tenant_id",
                schema: "reporting",
                table: "dashboards",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_data_access_log_patient_profiles_patient_profile_id",
                schema: "audit",
                table: "data_access_log",
                column: "patient_profile_id",
                principalSchema: "profiles",
                principalTable: "patient_profiles",
                principalColumn: "profile_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_data_access_log_tenants_tenant_id",
                schema: "audit",
                table: "data_access_log",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_data_residency_policies_data_classifications_data_classific",
                schema: "system_ops",
                table: "data_residency_policies",
                column: "data_classification_id",
                principalSchema: "system_ops",
                principalTable: "data_classifications",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_data_residency_policies_value_sets_allowed_processing_regio",
                schema: "system_ops",
                table: "data_residency_policies",
                column: "allowed_processing_region_value_set_id",
                principalSchema: "terminology",
                principalTable: "value_sets",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_data_residency_policies_value_sets_allowed_storage_region_v",
                schema: "system_ops",
                table: "data_residency_policies",
                column: "allowed_storage_region_value_set_id",
                principalSchema: "terminology",
                principalTable: "value_sets",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_delegated_access_approval_requests_encounters_encounter_id",
                table: "delegated_access_approval_requests",
                column: "encounter_id",
                principalSchema: "clinical",
                principalTable: "encounters",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_delegated_access_approval_requests_patient_profiles_patient",
                table: "delegated_access_approval_requests",
                column: "patient_profile_id",
                principalSchema: "profiles",
                principalTable: "patient_profiles",
                principalColumn: "profile_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_delegated_access_approval_requests_permissions_requested_pe",
                table: "delegated_access_approval_requests",
                column: "requested_permission_id",
                principalSchema: "authz",
                principalTable: "permissions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_delegated_access_audit_log_patient_profiles_patient_profile",
                schema: "audit",
                table: "delegated_access_audit_log",
                column: "patient_profile_id",
                principalSchema: "profiles",
                principalTable: "patient_profiles",
                principalColumn: "profile_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_delegated_access_grants_encounters_encounter_id",
                table: "delegated_access_grants",
                column: "encounter_id",
                principalSchema: "clinical",
                principalTable: "encounters",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_delegated_access_grants_patient_profiles_patient_profile_id",
                table: "delegated_access_grants",
                column: "patient_profile_id",
                principalSchema: "profiles",
                principalTable: "patient_profiles",
                principalColumn: "profile_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_delegated_permission_set_items_permissions_permission_id",
                table: "delegated_permission_set_items",
                column: "permission_id",
                principalSchema: "authz",
                principalTable: "permissions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_delegated_permission_sets_tenants_tenant_id",
                table: "delegated_permission_sets",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_delivery_proofs_files_photo_file_id",
                schema: "tracking",
                table: "delivery_proofs",
                column: "photo_file_id",
                principalSchema: "common",
                principalTable: "files",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_delivery_proofs_files_signature_file_id",
                schema: "tracking",
                table: "delivery_proofs",
                column: "signature_file_id",
                principalSchema: "common",
                principalTable: "files",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_departments_cost_centers_cost_center_id",
                schema: "erp",
                table: "departments",
                column: "cost_center_id",
                principalSchema: "accounting",
                principalTable: "cost_centers",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_departments_employees_manager_employee_id",
                schema: "erp",
                table: "departments",
                column: "manager_employee_id",
                principalSchema: "accounting",
                principalTable: "employees",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_departments_tenants_tenant_id",
                schema: "erp",
                table: "departments",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_departments_history_departments_department_id",
                schema: "audit",
                table: "departments_history",
                column: "department_id",
                principalSchema: "erp",
                principalTable: "departments",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_deployments_deployments_rollback_of_deployment_id",
                schema: "platform_ops",
                table: "deployments",
                column: "rollback_of_deployment_id",
                principalSchema: "platform_ops",
                principalTable: "deployments",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_deployments_tenants_tenant_id",
                schema: "platform_ops",
                table: "deployments",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_diagnostic_price_schedules_diagnostic_unit_sites_diagnostic",
                schema: "organization_extensions",
                table: "diagnostic_price_schedules",
                column: "diagnostic_unit_site_id",
                principalSchema: "organization_extensions",
                principalTable: "diagnostic_unit_sites",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_diagnostic_price_schedules_tenants_broker_tenant_id",
                schema: "organization_extensions",
                table: "diagnostic_price_schedules",
                column: "broker_tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_diagnostic_price_schedules_tenants_insurer_tenant_id",
                schema: "organization_extensions",
                table: "diagnostic_price_schedules",
                column: "insurer_tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_diagnostic_release_events_imaging_studies_imaging_study_id",
                schema: "diagnostics",
                table: "diagnostic_release_events",
                column: "imaging_study_id",
                principalSchema: "diagnostics",
                principalTable: "imaging_studies",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_diagnostic_report_files_files_file_id",
                schema: "diagnostics",
                table: "diagnostic_report_files",
                column: "file_id",
                principalSchema: "common",
                principalTable: "files",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_diagnostic_report_results_observations_observation_id",
                schema: "diagnostics",
                table: "diagnostic_report_results",
                column: "observation_id",
                principalSchema: "clinical",
                principalTable: "observations",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_diagnostic_report_versions_diagnostic_reports_diagnostic_re",
                schema: "diagnostics",
                table: "diagnostic_report_versions",
                column: "diagnostic_report_id",
                principalSchema: "clinical",
                principalTable: "diagnostic_reports",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_diagnostic_report_versions_tenants_performer_tenant_id",
                schema: "diagnostics",
                table: "diagnostic_report_versions",
                column: "performer_tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_diagnostic_reports_encounters_encounter_id",
                schema: "clinical",
                table: "diagnostic_reports",
                column: "encounter_id",
                principalSchema: "clinical",
                principalTable: "encounters",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_diagnostic_reports_patient_profiles_patient_profile_id",
                schema: "clinical",
                table: "diagnostic_reports",
                column: "patient_profile_id",
                principalSchema: "profiles",
                principalTable: "patient_profiles",
                principalColumn: "profile_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_diagnostic_reports_history_diagnostic_reports_diagnostic_re",
                schema: "audit",
                table: "diagnostic_reports_history",
                column: "diagnostic_report_id",
                principalSchema: "clinical",
                principalTable: "diagnostic_reports",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_diagnostic_study_offerings_diagnostic_unit_sites_diagnostic",
                schema: "organization_extensions",
                table: "diagnostic_study_offerings",
                column: "diagnostic_unit_site_id",
                principalSchema: "organization_extensions",
                principalTable: "diagnostic_unit_sites",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_diagnostic_study_prices_history_diagnostic_study_prices_dia",
                schema: "audit",
                table: "diagnostic_study_prices_history",
                column: "diagnostic_study_price_id",
                principalSchema: "organization_extensions",
                principalTable: "diagnostic_study_prices",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_diagnostic_unit_accreditations_diagnostic_unit_sites_diagno",
                schema: "organization_extensions",
                table: "diagnostic_unit_accreditations",
                column: "diagnostic_unit_site_id",
                principalSchema: "organization_extensions",
                principalTable: "diagnostic_unit_sites",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_diagnostic_unit_accreditations_files_evidence_file_id",
                schema: "organization_extensions",
                table: "diagnostic_unit_accreditations",
                column: "evidence_file_id",
                principalSchema: "common",
                principalTable: "files",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_diagnostic_unit_accreditations_tenants_issuer_tenant_id",
                schema: "organization_extensions",
                table: "diagnostic_unit_accreditations",
                column: "issuer_tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_diagnostic_unit_practitioner_assignments_diagnostic_unit_si",
                schema: "organization_extensions",
                table: "diagnostic_unit_practitioner_assignments",
                column: "diagnostic_unit_site_id",
                principalSchema: "organization_extensions",
                principalTable: "diagnostic_unit_sites",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_diagnostic_unit_practitioner_assignments_practitioner_role_",
                schema: "organization_extensions",
                table: "diagnostic_unit_practitioner_assignments",
                column: "practitioner_role_assignment_id",
                principalSchema: "practice",
                principalTable: "practitioner_role_assignments",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_diagnostic_unit_sites_practice_sites_practice_site_id",
                schema: "organization_extensions",
                table: "diagnostic_unit_sites",
                column: "practice_site_id",
                principalSchema: "practice",
                principalTable: "practice_sites",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_diagnostic_units_practice_sites_primary_practice_site_id",
                schema: "organization_extensions",
                table: "diagnostic_units",
                column: "primary_practice_site_id",
                principalSchema: "practice",
                principalTable: "practice_sites",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_diagnostic_units_practices_practice_id",
                schema: "organization_extensions",
                table: "diagnostic_units",
                column: "practice_id",
                principalSchema: "practice",
                principalTable: "practices",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_diagnostic_units_public_profiles_public_profile_id",
                schema: "organization_extensions",
                table: "diagnostic_units",
                column: "public_profile_id",
                principalSchema: "community",
                principalTable: "public_profiles",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_diagnostic_units_tenants_tenant_id",
                schema: "organization_extensions",
                table: "diagnostic_units",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_document_record_files_files_file_id",
                schema: "chart",
                table: "document_record_files",
                column: "file_id",
                principalSchema: "common",
                principalTable: "files",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_document_records_encounters_encounter_id",
                schema: "chart",
                table: "document_records",
                column: "encounter_id",
                principalSchema: "clinical",
                principalTable: "encounters",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_document_records_patient_profiles_patient_profile_id",
                schema: "chart",
                table: "document_records",
                column: "patient_profile_id",
                principalSchema: "profiles",
                principalTable: "patient_profiles",
                principalColumn: "profile_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_document_records_tenants_tenant_id",
                schema: "chart",
                table: "document_records",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_document_records_history_document_records_document_record_id",
                schema: "audit",
                table: "document_records_history",
                column: "document_record_id",
                principalSchema: "chart",
                principalTable: "document_records",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_domain_events_tenants_tenant_id",
                schema: "messaging",
                table: "domain_events",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_draft_records_tenants_tenant_id",
                schema: "system_ops",
                table: "draft_records",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_dsar_requests_files_result_file_id",
                schema: "audit",
                table: "dsar_requests",
                column: "result_file_id",
                principalSchema: "common",
                principalTable: "files",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_dynamic_enum_definitions_tenants_tenant_id",
                schema: "system_context",
                table: "dynamic_enum_definitions",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_dynamic_enum_definitions_value_sets_value_set_id",
                schema: "system_context",
                table: "dynamic_enum_definitions",
                column: "value_set_id",
                principalSchema: "terminology",
                principalTable: "value_sets",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_dynamic_enum_versions_value_set_versions_value_set_version_",
                schema: "system_context",
                table: "dynamic_enum_versions",
                column: "value_set_version_id",
                principalSchema: "terminology",
                principalTable: "value_set_versions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_dynamic_field_definitions_value_sets_unit_value_set_id",
                schema: "forms",
                table: "dynamic_field_definitions",
                column: "unit_value_set_id",
                principalSchema: "terminology",
                principalTable: "value_sets",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_dynamic_field_definitions_value_sets_value_set_id",
                schema: "forms",
                table: "dynamic_field_definitions",
                column: "value_set_id",
                principalSchema: "terminology",
                principalTable: "value_sets",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_employee_assignments_branches_branch_id",
                schema: "erp",
                table: "employee_assignments",
                column: "branch_id",
                principalSchema: "directory",
                principalTable: "branches",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_employee_assignments_departments_department_id",
                schema: "erp",
                table: "employee_assignments",
                column: "department_id",
                principalSchema: "erp",
                principalTable: "departments",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_employee_assignments_practices_practice_id",
                schema: "erp",
                table: "employee_assignments",
                column: "practice_id",
                principalSchema: "practice",
                principalTable: "practices",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_employee_payments_fiscal_periods_fiscal_period_id",
                schema: "accounting",
                table: "employee_payments",
                column: "fiscal_period_id",
                principalSchema: "accounting",
                principalTable: "fiscal_periods",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_employees_practices_practice_id",
                schema: "accounting",
                table: "employees",
                column: "practice_id",
                principalSchema: "practice",
                principalTable: "practices",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_employer_groups_tenants_tenant_id",
                schema: "insurance",
                table: "employer_groups",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_employment_records_employees_employee_id",
                schema: "erp",
                table: "employment_records",
                column: "employee_id",
                principalSchema: "accounting",
                principalTable: "employees",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_employment_records_employees_manager_employee_id",
                schema: "erp",
                table: "employment_records",
                column: "manager_employee_id",
                principalSchema: "accounting",
                principalTable: "employees",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_employment_records_tenants_tenant_id",
                schema: "erp",
                table: "employment_records",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_employment_records_history_employment_records_employment_re",
                schema: "audit",
                table: "employment_records_history",
                column: "employment_record_id",
                principalSchema: "erp",
                principalTable: "employment_records",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_encounter_locations_care_spaces_care_space_id",
                schema: "clinical",
                table: "encounter_locations",
                column: "care_space_id",
                principalSchema: "practice",
                principalTable: "care_spaces",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_encounter_locations_clinical_units_clinical_unit_id",
                schema: "clinical",
                table: "encounter_locations",
                column: "clinical_unit_id",
                principalSchema: "practice",
                principalTable: "clinical_units",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_encounter_locations_practice_sites_practice_site_id",
                schema: "clinical",
                table: "encounter_locations",
                column: "practice_site_id",
                principalSchema: "practice",
                principalTable: "practice_sites",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_encounter_participants_practitioner_role_assignments_practi",
                schema: "clinical",
                table: "encounter_participants",
                column: "practitioner_role_assignment_id",
                principalSchema: "practice",
                principalTable: "practitioner_role_assignments",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_encounters_branches_branch_id",
                schema: "clinical",
                table: "encounters",
                column: "branch_id",
                principalSchema: "directory",
                principalTable: "branches",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_encounters_patient_profiles_patient_profile_id",
                schema: "clinical",
                table: "encounters",
                column: "patient_profile_id",
                principalSchema: "profiles",
                principalTable: "patient_profiles",
                principalColumn: "profile_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_encounters_tenants_tenant_id",
                schema: "clinical",
                table: "encounters",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_entity_registry_retention_policies_retention_policy_id",
                schema: "system_ops",
                table: "entity_registry",
                column: "retention_policy_id",
                principalSchema: "system_ops",
                principalTable: "retention_policies",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_entity_registry_write_policies_write_policy_id",
                schema: "system_ops",
                table: "entity_registry",
                column: "write_policy_id",
                principalSchema: "system_ops",
                principalTable: "write_policies",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_event_subscriptions_tenants_tenant_id",
                schema: "messaging",
                table: "event_subscriptions",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_event_subscriptions_history_event_subscriptions_event_subsc",
                schema: "audit",
                table: "event_subscriptions_history",
                column: "event_subscription_id",
                principalSchema: "messaging",
                principalTable: "event_subscriptions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_extension_target_policies_tenants_tenant_id",
                schema: "forms",
                table: "extension_target_policies",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_facility_licenses_files_evidence_file_id",
                schema: "organization_extensions",
                table: "facility_licenses",
                column: "evidence_file_id",
                principalSchema: "common",
                principalTable: "files",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_facility_licenses_practice_sites_practice_site_id",
                schema: "organization_extensions",
                table: "facility_licenses",
                column: "practice_site_id",
                principalSchema: "practice",
                principalTable: "practice_sites",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_facility_licenses_tenants_issuing_authority_tenant_id",
                schema: "organization_extensions",
                table: "facility_licenses",
                column: "issuing_authority_tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_facility_licenses_tenants_tenant_id",
                schema: "organization_extensions",
                table: "facility_licenses",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_family_member_history_patient_profiles_patient_profile_id",
                schema: "clinical_ext",
                table: "family_member_history",
                column: "patient_profile_id",
                principalSchema: "profiles",
                principalTable: "patient_profiles",
                principalColumn: "profile_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_federated_identities_history_federated_identities_federated",
                schema: "audit",
                table: "federated_identities_history",
                column: "federated_identity_id",
                principalSchema: "auth_providers",
                principalTable: "federated_identities",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_federated_login_attempts_tenants_tenant_id",
                schema: "auth_providers",
                table: "federated_login_attempts",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_field_assignments_branches_branch_id",
                schema: "forms",
                table: "field_assignments",
                column: "branch_id",
                principalSchema: "directory",
                principalTable: "branches",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_field_assignments_tenants_tenant_id",
                schema: "forms",
                table: "field_assignments",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_field_assignments_value_sets_read_role_value_set_id",
                schema: "forms",
                table: "field_assignments",
                column: "read_role_value_set_id",
                principalSchema: "terminology",
                principalTable: "value_sets",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_field_assignments_value_sets_write_role_value_set_id",
                schema: "forms",
                table: "field_assignments",
                column: "write_role_value_set_id",
                principalSchema: "terminology",
                principalTable: "value_sets",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_field_definition_sets_tenants_owner_tenant_id",
                schema: "forms",
                table: "field_definition_sets",
                column: "owner_tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_field_value_access_rules_value_sets_purpose_of_use_value_se",
                schema: "forms",
                table: "field_value_access_rules",
                column: "purpose_of_use_value_set_id",
                principalSchema: "terminology",
                principalTable: "value_sets",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_field_value_access_rules_value_sets_read_role_value_set_id",
                schema: "forms",
                table: "field_value_access_rules",
                column: "read_role_value_set_id",
                principalSchema: "terminology",
                principalTable: "value_sets",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_field_value_access_rules_value_sets_write_role_value_set_id",
                schema: "forms",
                table: "field_value_access_rules",
                column: "write_role_value_set_id",
                principalSchema: "terminology",
                principalTable: "value_sets",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_field_value_provenance_field_values_field_value_id",
                schema: "forms",
                table: "field_value_provenance",
                column: "field_value_id",
                principalSchema: "forms",
                principalTable: "field_values",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_field_values_files_file_id",
                schema: "forms",
                table: "field_values",
                column: "file_id",
                principalSchema: "common",
                principalTable: "files",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_file_derivatives_file_versions_derivative_file_version_id",
                schema: "common",
                table: "file_derivatives",
                column: "derivative_file_version_id",
                principalSchema: "common",
                principalTable: "file_versions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_file_derivatives_file_versions_source_file_version_id",
                schema: "common",
                table: "file_derivatives",
                column: "source_file_version_id",
                principalSchema: "common",
                principalTable: "file_versions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_files_tenants_tenant_id",
                schema: "common",
                table: "files",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_financial_kpi_snapshots_fiscal_periods_fiscal_period_id",
                schema: "billing",
                table: "financial_kpi_snapshots",
                column: "fiscal_period_id",
                principalSchema: "accounting",
                principalTable: "fiscal_periods",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_financial_kpi_snapshots_practices_practice_id",
                schema: "billing",
                table: "financial_kpi_snapshots",
                column: "practice_id",
                principalSchema: "practice",
                principalTable: "practices",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_fiscal_years_practices_practice_id",
                schema: "accounting",
                table: "fiscal_years",
                column: "practice_id",
                principalSchema: "practice",
                principalTable: "practices",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_funnel_steps_funnel_definitions_funnel_definition_id",
                schema: "telemetry",
                table: "funnel_steps",
                column: "funnel_definition_id",
                principalSchema: "telemetry",
                principalTable: "funnel_definitions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_gateway_connections_practices_practice_id",
                schema: "payments",
                table: "gateway_connections",
                column: "practice_id",
                principalSchema: "practice",
                principalTable: "practices",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_gateway_connections_tenants_tenant_id",
                schema: "payments",
                table: "gateway_connections",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_gateway_settlements_journal_transactions_journal_transactio",
                schema: "payments",
                table: "gateway_settlements",
                column: "journal_transaction_id",
                principalSchema: "accounting",
                principalTable: "journal_transactions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_geofence_events_location_pings_location_ping_id",
                schema: "geo",
                table: "geofence_events",
                column: "location_ping_id",
                principalSchema: "geo",
                principalTable: "location_pings",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_geofences_tenants_tenant_id",
                schema: "geo",
                table: "geofences",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_health_checks_tenants_tenant_id",
                schema: "platform_ops",
                table: "health_checks",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_health_incidents_tenants_tenant_id",
                schema: "platform_ops",
                table: "health_incidents",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_health_practitioner_profiles_files_photo_file_id",
                schema: "profiles",
                table: "health_practitioner_profiles",
                column: "photo_file_id",
                principalSchema: "common",
                principalTable: "files",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_health_practitioner_profiles_history_health_practitioner_pr",
                schema: "audit",
                table: "health_practitioner_profiles_history",
                column: "health_practitioner_profile_id",
                principalSchema: "profiles",
                principalTable: "health_practitioner_profiles",
                principalColumn: "profile_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_healthcare_services_clinical_units_clinical_unit_id",
                schema: "practice",
                table: "healthcare_services",
                column: "clinical_unit_id",
                principalSchema: "practice",
                principalTable: "clinical_units",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_healthcare_services_practice_sites_practice_site_id",
                schema: "practice",
                table: "healthcare_services",
                column: "practice_site_id",
                principalSchema: "practice",
                principalTable: "practice_sites",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_hospital_service_lines_clinical_units_clinical_unit_id",
                schema: "organization_extensions",
                table: "hospital_service_lines",
                column: "clinical_unit_id",
                principalSchema: "practice",
                principalTable: "clinical_units",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_hospital_service_lines_healthcare_services_healthcare_servi",
                schema: "organization_extensions",
                table: "hospital_service_lines",
                column: "healthcare_service_id",
                principalSchema: "practice",
                principalTable: "healthcare_services",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_hospitals_practice_sites_primary_practice_site_id",
                schema: "organization_extensions",
                table: "hospitals",
                column: "primary_practice_site_id",
                principalSchema: "practice",
                principalTable: "practice_sites",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_hospitals_practices_practice_id",
                schema: "organization_extensions",
                table: "hospitals",
                column: "practice_id",
                principalSchema: "practice",
                principalTable: "practices",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_hospitals_public_profiles_public_profile_id",
                schema: "organization_extensions",
                table: "hospitals",
                column: "public_profile_id",
                principalSchema: "community",
                principalTable: "public_profiles",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_hospitals_tenants_tenant_id",
                schema: "organization_extensions",
                table: "hospitals",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_identifiers_tenants_assigner_tenant_id",
                schema: "common",
                table: "identifiers",
                column: "assigner_tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_identity_assertions_identity_authorities_issuer_identity_au",
                schema: "identity_assurance",
                table: "identity_assertions",
                column: "issuer_identity_authority_id",
                principalSchema: "identity_assurance",
                principalTable: "identity_authorities",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_identity_authorities_tenants_tenant_id",
                schema: "identity_assurance",
                table: "identity_authorities",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_identity_authority_endpoints_integration_endpoints_integrat",
                schema: "identity_assurance",
                table: "identity_authority_endpoints",
                column: "integration_endpoint_id",
                principalSchema: "integrations",
                principalTable: "integration_endpoints",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_identity_evidence_records_consents_collected_under_consent_",
                schema: "identity_assurance",
                table: "identity_evidence_records",
                column: "collected_under_consent_id",
                principalSchema: "consent",
                principalTable: "consents",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_identity_evidence_records_files_evidence_file_id",
                schema: "identity_assurance",
                table: "identity_evidence_records",
                column: "evidence_file_id",
                principalSchema: "common",
                principalTable: "files",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_identity_providers_files_logo_file_id",
                schema: "auth_providers",
                table: "identity_providers",
                column: "logo_file_id",
                principalSchema: "common",
                principalTable: "files",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_identity_providers_tenants_tenant_id",
                schema: "auth_providers",
                table: "identity_providers",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_identity_providers_history_identity_providers_identity_prov",
                schema: "audit",
                table: "identity_providers_history",
                column: "identity_provider_id",
                principalSchema: "auth_providers",
                principalTable: "identity_providers",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_identity_verification_access_log_value_sets_data_disclosed_",
                schema: "audit",
                table: "identity_verification_access_log",
                column: "data_disclosed_value_set_id",
                principalSchema: "terminology",
                principalTable: "value_sets",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_identity_verification_attempts_identity_authority_endpoints",
                schema: "identity_assurance",
                table: "identity_verification_attempts",
                column: "identity_authority_endpoint_id",
                principalSchema: "identity_assurance",
                principalTable: "identity_authority_endpoints",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_imaging_endpoints_tenants_tenant_id",
                schema: "diagnostics",
                table: "imaging_endpoints",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_imaging_studies_diagnostic_reports_diagnostic_report_id",
                schema: "diagnostics",
                table: "imaging_studies",
                column: "diagnostic_report_id",
                principalSchema: "clinical",
                principalTable: "diagnostic_reports",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_imaging_studies_encounters_encounter_id",
                schema: "diagnostics",
                table: "imaging_studies",
                column: "encounter_id",
                principalSchema: "clinical",
                principalTable: "encounters",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_imaging_studies_patient_profiles_patient_profile_id",
                schema: "diagnostics",
                table: "imaging_studies",
                column: "patient_profile_id",
                principalSchema: "profiles",
                principalTable: "patient_profiles",
                principalColumn: "profile_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_imaging_studies_service_requests_service_request_id",
                schema: "diagnostics",
                table: "imaging_studies",
                column: "service_request_id",
                principalSchema: "clinical",
                principalTable: "service_requests",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_imaging_studies_value_sets_modality_value_set_id",
                schema: "diagnostics",
                table: "imaging_studies",
                column: "modality_value_set_id",
                principalSchema: "terminology",
                principalTable: "value_sets",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_imaging_studies_history_imaging_studies_imaging_study_id",
                schema: "audit",
                table: "imaging_studies_history",
                column: "imaging_study_id",
                principalSchema: "diagnostics",
                principalTable: "imaging_studies",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_immunization_schedules_tenants_tenant_id",
                schema: "clinical_ext",
                table: "immunization_schedules",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_immunizations_patient_profiles_patient_profile_id",
                schema: "clinical",
                table: "immunizations",
                column: "patient_profile_id",
                principalSchema: "profiles",
                principalTable: "patient_profiles",
                principalColumn: "profile_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_inbound_messages_history_inbound_messages_inbound_message_id",
                schema: "audit",
                table: "inbound_messages_history",
                column: "inbound_message_id",
                principalSchema: "integrations",
                principalTable: "inbound_messages",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_infrastructure_items_assets_asset_id",
                schema: "accounting",
                table: "infrastructure_items",
                column: "asset_id",
                principalSchema: "accounting",
                principalTable: "assets",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_infrastructure_items_branches_branch_id",
                schema: "accounting",
                table: "infrastructure_items",
                column: "branch_id",
                principalSchema: "directory",
                principalTable: "branches",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_infrastructure_items_practices_practice_id",
                schema: "accounting",
                table: "infrastructure_items",
                column: "practice_id",
                principalSchema: "practice",
                principalTable: "practices",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_insurance_brokers_public_profiles_public_profile_id",
                schema: "insurance",
                table: "insurance_brokers",
                column: "public_profile_id",
                principalSchema: "community",
                principalTable: "public_profiles",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_insurance_brokers_tenants_tenant_id",
                schema: "insurance",
                table: "insurance_brokers",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_insurance_carriers_public_profiles_public_profile_id",
                schema: "insurance",
                table: "insurance_carriers",
                column: "public_profile_id",
                principalSchema: "community",
                principalTable: "public_profiles",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_insurance_carriers_tenants_tenant_id",
                schema: "insurance",
                table: "insurance_carriers",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_insurance_claim_lines_diagnostic_study_offerings_diagnostic",
                schema: "insurance",
                table: "insurance_claim_lines",
                column: "diagnostic_study_offering_id",
                principalSchema: "organization_extensions",
                principalTable: "diagnostic_study_offerings",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_insurance_claim_lines_medication_dispensation_lines_medicat",
                schema: "insurance",
                table: "insurance_claim_lines",
                column: "medication_dispensation_line_id",
                principalSchema: "pharmacy",
                principalTable: "medication_dispensation_lines",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_insurance_claims_encounters_encounter_id",
                schema: "billing",
                table: "insurance_claims",
                column: "encounter_id",
                principalSchema: "clinical",
                principalTable: "encounters",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_insurance_claims_invoices_invoice_id",
                schema: "billing",
                table: "insurance_claims",
                column: "invoice_id",
                principalSchema: "billing",
                principalTable: "invoices",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_insurance_claims_patient_profiles_patient_profile_id",
                schema: "billing",
                table: "insurance_claims",
                column: "patient_profile_id",
                principalSchema: "profiles",
                principalTable: "patient_profiles",
                principalColumn: "profile_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_insurance_claims_practices_practice_id",
                schema: "billing",
                table: "insurance_claims",
                column: "practice_id",
                principalSchema: "practice",
                principalTable: "practices",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_insurance_claims_tenants_insurer_tenant_id",
                schema: "billing",
                table: "insurance_claims",
                column: "insurer_tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_insurance_claims_encounters_encounter_id",
                schema: "insurance",
                table: "insurance_claims",
                column: "encounter_id",
                principalSchema: "clinical",
                principalTable: "encounters",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_insurance_claims_prior_authorization_requests_prior_authori",
                schema: "insurance",
                table: "insurance_claims",
                column: "prior_authorization_request_id",
                principalSchema: "insurance",
                principalTable: "prior_authorization_requests",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_insurance_decision_access_log_insurance_carriers_insurance_",
                schema: "audit",
                table: "insurance_decision_access_log",
                column: "insurance_carrier_id",
                principalSchema: "insurance",
                principalTable: "insurance_carriers",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_insurance_decision_access_log_patient_profiles_patient_prof",
                schema: "audit",
                table: "insurance_decision_access_log",
                column: "patient_profile_id",
                principalSchema: "profiles",
                principalTable: "patient_profiles",
                principalColumn: "profile_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_insurance_plans_files_policy_document_file_id",
                schema: "insurance",
                table: "insurance_plans",
                column: "policy_document_file_id",
                principalSchema: "common",
                principalTable: "files",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_insurance_reconciliation_batches_insurance_carriers_insuran",
                schema: "insurance",
                table: "insurance_reconciliation_batches",
                column: "insurance_carrier_id",
                principalSchema: "insurance",
                principalTable: "insurance_carriers",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_integration_contract_versions_files_openapi_file_id",
                schema: "integrations",
                table: "integration_contract_versions",
                column: "openapi_file_id",
                principalSchema: "common",
                principalTable: "files",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_integration_contract_versions_files_request_schema_file_id",
                schema: "integrations",
                table: "integration_contract_versions",
                column: "request_schema_file_id",
                principalSchema: "common",
                principalTable: "files",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_integration_contract_versions_files_response_schema_file_id",
                schema: "integrations",
                table: "integration_contract_versions",
                column: "response_schema_file_id",
                principalSchema: "common",
                principalTable: "files",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_integration_contracts_external_providers_external_provider_",
                schema: "integrations",
                table: "integration_contracts",
                column: "external_provider_id",
                principalSchema: "integrations",
                principalTable: "external_providers",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_integration_contracts_value_sets_allowed_purpose_value_set_",
                schema: "integrations",
                table: "integration_contracts",
                column: "allowed_purpose_value_set_id",
                principalSchema: "terminology",
                principalTable: "value_sets",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_integration_endpoints_history_integration_endpoints_integra",
                schema: "audit",
                table: "integration_endpoints_history",
                column: "integration_endpoint_id",
                principalSchema: "integrations",
                principalTable: "integration_endpoints",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_integration_exchange_records_files_payload_file_id",
                schema: "integrations",
                table: "integration_exchange_records",
                column: "payload_file_id",
                principalSchema: "common",
                principalTable: "files",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_integration_field_mappings_concept_maps_concept_map_id",
                schema: "integrations",
                table: "integration_field_mappings",
                column: "concept_map_id",
                principalSchema: "terminology",
                principalTable: "concept_maps",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_inventory_count_lines_inventory_lots_inventory_lot_id",
                schema: "pharmacy",
                table: "inventory_count_lines",
                column: "inventory_lot_id",
                principalSchema: "pharmacy",
                principalTable: "inventory_lots",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_inventory_count_lines_ledger_entries_adjustment_ledger_entr",
                schema: "pharmacy",
                table: "inventory_count_lines",
                column: "adjustment_ledger_entry_id",
                principalSchema: "accounting",
                principalTable: "ledger_entries",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_inventory_count_lines_pharmacy_products_pharmacy_product_id",
                schema: "pharmacy",
                table: "inventory_count_lines",
                column: "pharmacy_product_id",
                principalSchema: "pharmacy",
                principalTable: "pharmacy_products",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_inventory_count_sessions_inventory_locations_inventory_loca",
                schema: "pharmacy",
                table: "inventory_count_sessions",
                column: "inventory_location_id",
                principalSchema: "pharmacy",
                principalTable: "inventory_locations",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_inventory_count_sessions_pharmacy_sites_pharmacy_site_id",
                schema: "pharmacy",
                table: "inventory_count_sessions",
                column: "pharmacy_site_id",
                principalSchema: "pharmacy",
                principalTable: "pharmacy_sites",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_inventory_items_practices_practice_id",
                schema: "clinical_ext",
                table: "inventory_items",
                column: "practice_id",
                principalSchema: "practice",
                principalTable: "practices",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_inventory_ledger_entries_inventory_locations_inventory_loca",
                schema: "pharmacy",
                table: "inventory_ledger_entries",
                column: "inventory_location_id",
                principalSchema: "pharmacy",
                principalTable: "inventory_locations",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_inventory_ledger_entries_inventory_lots_inventory_lot_id",
                schema: "pharmacy",
                table: "inventory_ledger_entries",
                column: "inventory_lot_id",
                principalSchema: "pharmacy",
                principalTable: "inventory_lots",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_inventory_ledger_entries_inventory_serials_inventory_serial",
                schema: "pharmacy",
                table: "inventory_ledger_entries",
                column: "inventory_serial_id",
                principalSchema: "pharmacy",
                principalTable: "inventory_serials",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_inventory_ledger_entries_pharmacies_pharmacy_id",
                schema: "pharmacy",
                table: "inventory_ledger_entries",
                column: "pharmacy_id",
                principalSchema: "pharmacy",
                principalTable: "pharmacies",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_inventory_ledger_entries_pharmacy_products_pharmacy_product",
                schema: "pharmacy",
                table: "inventory_ledger_entries",
                column: "pharmacy_product_id",
                principalSchema: "pharmacy",
                principalTable: "pharmacy_products",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_inventory_ledger_entries_pharmacy_sites_pharmacy_site_id",
                schema: "pharmacy",
                table: "inventory_ledger_entries",
                column: "pharmacy_site_id",
                principalSchema: "pharmacy",
                principalTable: "pharmacy_sites",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_inventory_locations_pharmacy_sites_pharmacy_site_id",
                schema: "pharmacy",
                table: "inventory_locations",
                column: "pharmacy_site_id",
                principalSchema: "pharmacy",
                principalTable: "pharmacy_sites",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_inventory_lots_pharmacy_products_pharmacy_product_id",
                schema: "pharmacy",
                table: "inventory_lots",
                column: "pharmacy_product_id",
                principalSchema: "pharmacy",
                principalTable: "pharmacy_products",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_inventory_recall_holds_pharmacy_products_pharmacy_product_id",
                schema: "pharmacy",
                table: "inventory_recall_holds",
                column: "pharmacy_product_id",
                principalSchema: "pharmacy",
                principalTable: "pharmacy_products",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_inventory_recall_holds_tenants_source_authority_tenant_id",
                schema: "pharmacy",
                table: "inventory_recall_holds",
                column: "source_authority_tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_inventory_reservation_lines_inventory_locations_inventory_l",
                schema: "pharmacy",
                table: "inventory_reservation_lines",
                column: "inventory_location_id",
                principalSchema: "pharmacy",
                principalTable: "inventory_locations",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_inventory_reservation_lines_inventory_lots_inventory_lot_id",
                schema: "pharmacy",
                table: "inventory_reservation_lines",
                column: "inventory_lot_id",
                principalSchema: "pharmacy",
                principalTable: "inventory_lots",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_inventory_reservation_lines_pharmacy_products_pharmacy_prod",
                schema: "pharmacy",
                table: "inventory_reservation_lines",
                column: "pharmacy_product_id",
                principalSchema: "pharmacy",
                principalTable: "pharmacy_products",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_inventory_reservations_medication_requests_medication_reque",
                schema: "pharmacy",
                table: "inventory_reservations",
                column: "medication_request_id",
                principalSchema: "clinical",
                principalTable: "medication_requests",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_inventory_reservations_patient_profiles_patient_profile_id",
                schema: "pharmacy",
                table: "inventory_reservations",
                column: "patient_profile_id",
                principalSchema: "profiles",
                principalTable: "patient_profiles",
                principalColumn: "profile_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_inventory_reservations_pharmacies_pharmacy_id",
                schema: "pharmacy",
                table: "inventory_reservations",
                column: "pharmacy_id",
                principalSchema: "pharmacy",
                principalTable: "pharmacies",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_inventory_reservations_pharmacy_sites_pharmacy_site_id",
                schema: "pharmacy",
                table: "inventory_reservations",
                column: "pharmacy_site_id",
                principalSchema: "pharmacy",
                principalTable: "pharmacy_sites",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_inventory_serials_inventory_locations_current_inventory_loc",
                schema: "pharmacy",
                table: "inventory_serials",
                column: "current_inventory_location_id",
                principalSchema: "pharmacy",
                principalTable: "inventory_locations",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_inventory_stock_positions_pharmacy_products_pharmacy_produc",
                schema: "pharmacy",
                table: "inventory_stock_positions",
                column: "pharmacy_product_id",
                principalSchema: "pharmacy",
                principalTable: "pharmacy_products",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_invoice_lines_accounts_income_account_id",
                schema: "billing",
                table: "invoice_lines",
                column: "income_account_id",
                principalSchema: "accounting",
                principalTable: "accounts",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_invoice_lines_cost_centers_cost_center_id",
                schema: "billing",
                table: "invoice_lines",
                column: "cost_center_id",
                principalSchema: "accounting",
                principalTable: "cost_centers",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_invoice_lines_tax_codes_tax_code_id",
                schema: "billing",
                table: "invoice_lines",
                column: "tax_code_id",
                principalSchema: "billing",
                principalTable: "tax_codes",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_invoices_encounters_encounter_id",
                schema: "billing",
                table: "invoices",
                column: "encounter_id",
                principalSchema: "clinical",
                principalTable: "encounters",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_invoices_patient_profiles_patient_profile_id",
                schema: "billing",
                table: "invoices",
                column: "patient_profile_id",
                principalSchema: "profiles",
                principalTable: "patient_profiles",
                principalColumn: "profile_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_invoices_practices_practice_id",
                schema: "billing",
                table: "invoices",
                column: "practice_id",
                principalSchema: "practice",
                principalTable: "practices",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_invoices_history_invoices_invoice_id",
                schema: "audit",
                table: "invoices_history",
                column: "invoice_id",
                principalSchema: "billing",
                principalTable: "invoices",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_journal_transactions_practices_practice_id",
                schema: "accounting",
                table: "journal_transactions",
                column: "practice_id",
                principalSchema: "practice",
                principalTable: "practices",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_journal_transactions_history_journal_transactions_journal_t",
                schema: "audit",
                table: "journal_transactions_history",
                column: "journal_transaction_id",
                principalSchema: "accounting",
                principalTable: "journal_transactions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_jurisdiction_authorizations_history_jurisdiction_authorizat",
                schema: "audit",
                table: "jurisdiction_authorizations_history",
                column: "jurisdiction_authorization_id",
                principalSchema: "profiles",
                principalTable: "jurisdiction_authorizations",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_legal_holds_tenants_tenant_id",
                schema: "system_ops",
                table: "legal_holds",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_liabilities_accounts_account_id",
                schema: "accounting",
                table: "liabilities",
                column: "account_id",
                principalSchema: "accounting",
                principalTable: "accounts",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_liabilities_practices_practice_id",
                schema: "accounting",
                table: "liabilities",
                column: "practice_id",
                principalSchema: "practice",
                principalTable: "practices",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_liabilities_history_liabilities_liability_id",
                schema: "audit",
                table: "liabilities_history",
                column: "liability_id",
                principalSchema: "accounting",
                principalTable: "liabilities",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_location_pings_devices_device_id",
                schema: "geo",
                table: "location_pings",
                column: "device_id",
                principalSchema: "iam",
                principalTable: "devices",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_media_annotations_imaging_instances_imaging_instance_id",
                schema: "diagnostics",
                table: "media_annotations",
                column: "imaging_instance_id",
                principalSchema: "diagnostics",
                principalTable: "imaging_instances",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_medication_dispensation_lines_inventory_lots_inventory_lot_",
                schema: "pharmacy",
                table: "medication_dispensation_lines",
                column: "inventory_lot_id",
                principalSchema: "pharmacy",
                principalTable: "inventory_lots",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_medication_dispensation_lines_inventory_serials_inventory_s",
                schema: "pharmacy",
                table: "medication_dispensation_lines",
                column: "inventory_serial_id",
                principalSchema: "pharmacy",
                principalTable: "inventory_serials",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_medication_dispensation_lines_ledger_entries_ledger_entry_id",
                schema: "pharmacy",
                table: "medication_dispensation_lines",
                column: "ledger_entry_id",
                principalSchema: "accounting",
                principalTable: "ledger_entries",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_medication_dispensation_lines_pharmacy_products_pharmacy_pr",
                schema: "pharmacy",
                table: "medication_dispensation_lines",
                column: "pharmacy_product_id",
                principalSchema: "pharmacy",
                principalTable: "pharmacy_products",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_medication_dispensations_inventory_reservations_inventory_r",
                schema: "pharmacy",
                table: "medication_dispensations",
                column: "inventory_reservation_id",
                principalSchema: "pharmacy",
                principalTable: "inventory_reservations",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_medication_dispensations_medication_requests_medication_req",
                schema: "pharmacy",
                table: "medication_dispensations",
                column: "medication_request_id",
                principalSchema: "clinical",
                principalTable: "medication_requests",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_medication_dispensations_patient_profiles_patient_profile_id",
                schema: "pharmacy",
                table: "medication_dispensations",
                column: "patient_profile_id",
                principalSchema: "profiles",
                principalTable: "patient_profiles",
                principalColumn: "profile_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_medication_dispensations_pharmacies_pharmacy_id",
                schema: "pharmacy",
                table: "medication_dispensations",
                column: "pharmacy_id",
                principalSchema: "pharmacy",
                principalTable: "pharmacies",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_medication_dispensations_pharmacy_sites_pharmacy_site_id",
                schema: "pharmacy",
                table: "medication_dispensations",
                column: "pharmacy_site_id",
                principalSchema: "pharmacy",
                principalTable: "pharmacy_sites",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_medication_records_patient_profiles_patient_profile_id",
                schema: "clinical",
                table: "medication_records",
                column: "patient_profile_id",
                principalSchema: "profiles",
                principalTable: "patient_profiles",
                principalColumn: "profile_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_medication_requests_patient_profiles_patient_profile_id",
                schema: "clinical",
                table: "medication_requests",
                column: "patient_profile_id",
                principalSchema: "profiles",
                principalTable: "patient_profiles",
                principalColumn: "profile_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_medication_requests_history_medication_requests_medication_",
                schema: "audit",
                table: "medication_requests_history",
                column: "medication_request_id",
                principalSchema: "clinical",
                principalTable: "medication_requests",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_message_retries_history_message_retries_message_retry_id",
                schema: "audit",
                table: "message_retries_history",
                column: "message_retry_id",
                principalSchema: "integrations",
                principalTable: "message_retries",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_message_templates_tenants_tenant_id",
                schema: "messaging",
                table: "message_templates",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_message_templates_history_message_templates_message_templat",
                schema: "audit",
                table: "message_templates_history",
                column: "message_template_id",
                principalSchema: "messaging",
                principalTable: "message_templates",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_messaging_providers_external_providers_external_provider_id",
                schema: "messaging",
                table: "messaging_providers",
                column: "external_provider_id",
                principalSchema: "integrations",
                principalTable: "external_providers",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_milestone_definitions_tenants_tenant_id",
                schema: "tracking",
                table: "milestone_definitions",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_network_provider_memberships_diagnostic_units_diagnostic_un",
                schema: "insurance",
                table: "network_provider_memberships",
                column: "diagnostic_unit_id",
                principalSchema: "organization_extensions",
                principalTable: "diagnostic_units",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_network_provider_memberships_hospitals_hospital_id",
                schema: "insurance",
                table: "network_provider_memberships",
                column: "hospital_id",
                principalSchema: "organization_extensions",
                principalTable: "hospitals",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_network_provider_memberships_pharmacies_pharmacy_id",
                schema: "insurance",
                table: "network_provider_memberships",
                column: "pharmacy_id",
                principalSchema: "pharmacy",
                principalTable: "pharmacies",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_network_provider_memberships_practices_practice_id",
                schema: "insurance",
                table: "network_provider_memberships",
                column: "practice_id",
                principalSchema: "practice",
                principalTable: "practices",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_network_provider_memberships_practitioner_role_assignments_",
                schema: "insurance",
                table: "network_provider_memberships",
                column: "practitioner_role_assignment_id",
                principalSchema: "practice",
                principalTable: "practitioner_role_assignments",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_note_release_events_patient_profiles_patient_profile_id",
                schema: "chart",
                table: "note_release_events",
                column: "patient_profile_id",
                principalSchema: "profiles",
                principalTable: "patient_profiles",
                principalColumn: "profile_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_notification_requests_consents_consent_id",
                schema: "messaging",
                table: "notification_requests",
                column: "consent_id",
                principalSchema: "consent",
                principalTable: "consents",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_notification_requests_domain_events_domain_event_id",
                schema: "messaging",
                table: "notification_requests",
                column: "domain_event_id",
                principalSchema: "messaging",
                principalTable: "domain_events",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_notification_requests_tenants_tenant_id",
                schema: "messaging",
                table: "notification_requests",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_notifications_tenants_tenant_id",
                schema: "clinical_ext",
                table: "notifications",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_observation_specimens_observations_observation_id",
                schema: "diagnostics",
                table: "observation_specimens",
                column: "observation_id",
                principalSchema: "clinical",
                principalTable: "observations",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_observations_devices_source_device_id",
                schema: "clinical",
                table: "observations",
                column: "source_device_id",
                principalSchema: "iam",
                principalTable: "devices",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_observations_patient_profiles_patient_profile_id",
                schema: "clinical",
                table: "observations",
                column: "patient_profile_id",
                principalSchema: "profiles",
                principalTable: "patient_profiles",
                principalColumn: "profile_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_order_sets_tenants_tenant_id",
                schema: "clinical_ext",
                table: "order_sets",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_order_sets_history_order_sets_order_set_id",
                schema: "audit",
                table: "order_sets_history",
                column: "order_set_id",
                principalSchema: "clinical_ext",
                principalTable: "order_sets",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_organization_affiliations_healthcare_services_healthcare_se",
                schema: "organization_extensions",
                table: "organization_affiliations",
                column: "healthcare_service_id",
                principalSchema: "practice",
                principalTable: "healthcare_services",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_organization_affiliations_practice_sites_host_practice_site",
                schema: "organization_extensions",
                table: "organization_affiliations",
                column: "host_practice_site_id",
                principalSchema: "practice",
                principalTable: "practice_sites",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_organization_affiliations_tenants_participating_tenant_id",
                schema: "organization_extensions",
                table: "organization_affiliations",
                column: "participating_tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_organization_affiliations_tenants_primary_tenant_id",
                schema: "organization_extensions",
                table: "organization_affiliations",
                column: "primary_tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_organization_affiliations_history_organization_affiliations",
                schema: "audit",
                table: "organization_affiliations_history",
                column: "organization_affiliation_id",
                principalSchema: "organization_extensions",
                principalTable: "organization_affiliations",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_organization_data_boundaries_tenants_data_controller_tenant",
                schema: "organization_extensions",
                table: "organization_data_boundaries",
                column: "data_controller_tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_organization_data_boundaries_tenants_data_processor_tenant_",
                schema: "organization_extensions",
                table: "organization_data_boundaries",
                column: "data_processor_tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_organization_data_boundaries_tenants_tenant_id",
                schema: "organization_extensions",
                table: "organization_data_boundaries",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_organization_data_boundaries_value_sets_allowed_purpose_val",
                schema: "organization_extensions",
                table: "organization_data_boundaries",
                column: "allowed_purpose_value_set_id",
                principalSchema: "terminology",
                principalTable: "value_sets",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_organization_user_assignments_care_spaces_care_space_id",
                table: "organization_user_assignments",
                column: "care_space_id",
                principalSchema: "practice",
                principalTable: "care_spaces",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_organization_user_assignments_clinical_units_clinical_unit_",
                table: "organization_user_assignments",
                column: "clinical_unit_id",
                principalSchema: "practice",
                principalTable: "clinical_units",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_organization_user_assignments_diagnostic_units_diagnostic_u",
                table: "organization_user_assignments",
                column: "diagnostic_unit_id",
                principalSchema: "organization_extensions",
                principalTable: "diagnostic_units",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_organization_user_assignments_pharmacies_pharmacy_id",
                table: "organization_user_assignments",
                column: "pharmacy_id",
                principalSchema: "pharmacy",
                principalTable: "pharmacies",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_organization_user_assignments_practice_sites_practice_site_",
                table: "organization_user_assignments",
                column: "practice_site_id",
                principalSchema: "practice",
                principalTable: "practice_sites",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_organization_user_assignments_practices_practice_id",
                table: "organization_user_assignments",
                column: "practice_id",
                principalSchema: "practice",
                principalTable: "practices",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_organization_user_assignments_tenant_memberships_tenant_mem",
                table: "organization_user_assignments",
                column: "tenant_membership_id",
                principalSchema: "directory",
                principalTable: "tenant_memberships",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_outbound_messages_history_outbound_messages_outbound_messag",
                schema: "audit",
                table: "outbound_messages_history",
                column: "outbound_message_id",
                principalSchema: "integrations",
                principalTable: "outbound_messages",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_outbox_messages_tenants_tenant_id",
                schema: "messaging",
                table: "outbox_messages",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_patient_content_access_log_patient_profiles_patient_profile",
                schema: "audit",
                table: "patient_content_access_log",
                column: "patient_profile_id",
                principalSchema: "profiles",
                principalTable: "patient_profiles",
                principalColumn: "profile_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_patient_coverages_employer_groups_employer_group_id",
                schema: "insurance",
                table: "patient_coverages",
                column: "employer_group_id",
                principalSchema: "insurance",
                principalTable: "employer_groups",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_patient_coverages_insurance_brokers_insurance_broker_id",
                schema: "insurance",
                table: "patient_coverages",
                column: "insurance_broker_id",
                principalSchema: "insurance",
                principalTable: "insurance_brokers",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_patient_coverages_patient_profiles_patient_profile_id",
                schema: "insurance",
                table: "patient_coverages",
                column: "patient_profile_id",
                principalSchema: "profiles",
                principalTable: "patient_profiles",
                principalColumn: "profile_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_patient_explanations_of_benefit_claim_adjudication_versions",
                schema: "insurance",
                table: "patient_explanations_of_benefit",
                column: "claim_adjudication_version_id",
                principalSchema: "insurance",
                principalTable: "claim_adjudication_versions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_patient_explanations_of_benefit_document_records_document_r",
                schema: "insurance",
                table: "patient_explanations_of_benefit",
                column: "document_record_id",
                principalSchema: "chart",
                principalTable: "document_records",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_patient_explanations_of_benefit_patient_profiles_patient_pr",
                schema: "insurance",
                table: "patient_explanations_of_benefit",
                column: "patient_profile_id",
                principalSchema: "profiles",
                principalTable: "patient_profiles",
                principalColumn: "profile_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_patient_identity_links_tenants_source_tenant_id",
                schema: "profiles",
                table: "patient_identity_links",
                column: "source_tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_patient_identity_links_history_patient_identity_links_patie",
                schema: "audit",
                table: "patient_identity_links_history",
                column: "patient_identity_link_id",
                principalSchema: "profiles",
                principalTable: "patient_identity_links",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_patient_merge_events_patient_profiles_merged_patient_profil",
                schema: "profiles",
                table: "patient_merge_events",
                column: "merged_patient_profile_id",
                principalSchema: "profiles",
                principalTable: "patient_profiles",
                principalColumn: "profile_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_patient_merge_events_patient_profiles_surviving_patient_pro",
                schema: "profiles",
                table: "patient_merge_events",
                column: "surviving_patient_profile_id",
                principalSchema: "profiles",
                principalTable: "patient_profiles",
                principalColumn: "profile_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_patient_portal_proxies_related_persons_related_person_id",
                schema: "profiles",
                table: "patient_portal_proxies",
                column: "related_person_id",
                principalSchema: "profiles",
                principalTable: "related_persons",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_patient_portal_proxies_value_sets_scope_value_set_id",
                schema: "profiles",
                table: "patient_portal_proxies",
                column: "scope_value_set_id",
                principalSchema: "terminology",
                principalTable: "value_sets",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_patient_profiles_history_patient_profiles_patient_profile_id",
                schema: "audit",
                table: "patient_profiles_history",
                column: "patient_profile_id",
                principalSchema: "profiles",
                principalTable: "patient_profiles",
                principalColumn: "profile_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_patient_statements_patient_profiles_patient_profile_id",
                schema: "billing",
                table: "patient_statements",
                column: "patient_profile_id",
                principalSchema: "profiles",
                principalTable: "patient_profiles",
                principalColumn: "profile_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_patient_statements_practices_practice_id",
                schema: "billing",
                table: "patient_statements",
                column: "practice_id",
                principalSchema: "practice",
                principalTable: "practices",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_payment_disputes_files_evidence_file_id",
                schema: "payments",
                table: "payment_disputes",
                column: "evidence_file_id",
                principalSchema: "common",
                principalTable: "files",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_payment_gateways_external_providers_external_provider_id",
                schema: "payments",
                table: "payment_gateways",
                column: "external_provider_id",
                principalSchema: "integrations",
                principalTable: "external_providers",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_payment_intents_practices_practice_id",
                schema: "payments",
                table: "payment_intents",
                column: "practice_id",
                principalSchema: "practice",
                principalTable: "practices",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_payment_intents_tenants_tenant_id",
                schema: "payments",
                table: "payment_intents",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_payment_intents_history_payment_intents_payment_intent_id",
                schema: "audit",
                table: "payment_intents_history",
                column: "payment_intent_id",
                principalSchema: "payments",
                principalTable: "payment_intents",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_payment_methods_addresses_billing_address_id",
                schema: "payments",
                table: "payment_methods",
                column: "billing_address_id",
                principalSchema: "common",
                principalTable: "addresses",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_payment_methods_tenants_tenant_id",
                schema: "payments",
                table: "payment_methods",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_payment_methods_history_payment_methods_payment_method_id",
                schema: "audit",
                table: "payment_methods_history",
                column: "payment_method_id",
                principalSchema: "payments",
                principalTable: "payment_methods",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_payment_transactions_journal_transactions_journal_transacti",
                schema: "payments",
                table: "payment_transactions",
                column: "journal_transaction_id",
                principalSchema: "accounting",
                principalTable: "journal_transactions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_payment_transactions_history_payment_transactions_payment_t",
                schema: "audit",
                table: "payment_transactions_history",
                column: "payment_transaction_id",
                principalSchema: "payments",
                principalTable: "payment_transactions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_payment_webhook_events_gateway_connections_gateway_connecti",
                schema: "payments",
                table: "payment_webhook_events",
                column: "gateway_connection_id",
                principalSchema: "payments",
                principalTable: "gateway_connections",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_payments_made_practices_practice_id",
                schema: "billing",
                table: "payments_made",
                column: "practice_id",
                principalSchema: "practice",
                principalTable: "practices",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_payments_made_vendors_vendor_id",
                schema: "billing",
                table: "payments_made",
                column: "vendor_id",
                principalSchema: "billing",
                principalTable: "vendors",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_payments_received_patient_profiles_patient_profile_id",
                schema: "billing",
                table: "payments_received",
                column: "patient_profile_id",
                principalSchema: "profiles",
                principalTable: "patient_profiles",
                principalColumn: "profile_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_payments_received_practices_practice_id",
                schema: "billing",
                table: "payments_received",
                column: "practice_id",
                principalSchema: "practice",
                principalTable: "practices",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_payouts_journal_transactions_journal_transaction_id",
                schema: "payments",
                table: "payouts",
                column: "journal_transaction_id",
                principalSchema: "accounting",
                principalTable: "journal_transactions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_payouts_practices_practice_id",
                schema: "payments",
                table: "payouts",
                column: "practice_id",
                principalSchema: "practice",
                principalTable: "practices",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_payouts_tenants_tenant_id",
                schema: "payments",
                table: "payouts",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_payouts_history_payouts_payout_id",
                schema: "audit",
                table: "payouts_history",
                column: "payout_id",
                principalSchema: "payments",
                principalTable: "payouts",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_performance_reviews_employees_employee_id",
                schema: "erp",
                table: "performance_reviews",
                column: "employee_id",
                principalSchema: "accounting",
                principalTable: "employees",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_performance_reviews_employees_reviewer_employee_id",
                schema: "erp",
                table: "performance_reviews",
                column: "reviewer_employee_id",
                principalSchema: "accounting",
                principalTable: "employees",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_pharmacies_public_profiles_public_profile_id",
                schema: "pharmacy",
                table: "pharmacies",
                column: "public_profile_id",
                principalSchema: "community",
                principalTable: "public_profiles",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_pharmacies_tenants_tenant_id",
                schema: "pharmacy",
                table: "pharmacies",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_pharmacy_goods_receipt_lines_inventory_locations_inventory_",
                schema: "pharmacy",
                table: "pharmacy_goods_receipt_lines",
                column: "inventory_location_id",
                principalSchema: "pharmacy",
                principalTable: "inventory_locations",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_pharmacy_goods_receipt_lines_inventory_lots_inventory_lot_id",
                schema: "pharmacy",
                table: "pharmacy_goods_receipt_lines",
                column: "inventory_lot_id",
                principalSchema: "pharmacy",
                principalTable: "inventory_lots",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_pharmacy_goods_receipt_lines_ledger_entries_ledger_entry_id",
                schema: "pharmacy",
                table: "pharmacy_goods_receipt_lines",
                column: "ledger_entry_id",
                principalSchema: "accounting",
                principalTable: "ledger_entries",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_pharmacy_goods_receipt_lines_pharmacy_products_pharmacy_pro",
                schema: "pharmacy",
                table: "pharmacy_goods_receipt_lines",
                column: "pharmacy_product_id",
                principalSchema: "pharmacy",
                principalTable: "pharmacy_products",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_pharmacy_goods_receipt_lines_pharmacy_purchase_order_lines_",
                schema: "pharmacy",
                table: "pharmacy_goods_receipt_lines",
                column: "pharmacy_purchase_order_line_id",
                principalSchema: "pharmacy",
                principalTable: "pharmacy_purchase_order_lines",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_pharmacy_goods_receipts_files_source_document_file_id",
                schema: "pharmacy",
                table: "pharmacy_goods_receipts",
                column: "source_document_file_id",
                principalSchema: "common",
                principalTable: "files",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_pharmacy_goods_receipts_pharmacy_sites_pharmacy_site_id",
                schema: "pharmacy",
                table: "pharmacy_goods_receipts",
                column: "pharmacy_site_id",
                principalSchema: "pharmacy",
                principalTable: "pharmacy_sites",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_pharmacy_integration_connections_pharmacy_sites_pharmacy_si",
                schema: "pharmacy",
                table: "pharmacy_integration_connections",
                column: "pharmacy_site_id",
                principalSchema: "pharmacy",
                principalTable: "pharmacy_sites",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_pharmacy_inventory_access_log_pharmacies_pharmacy_id",
                schema: "audit",
                table: "pharmacy_inventory_access_log",
                column: "pharmacy_id",
                principalSchema: "pharmacy",
                principalTable: "pharmacies",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_pharmacy_inventory_sync_batches_pharmacy_integration_connec",
                schema: "pharmacy",
                table: "pharmacy_inventory_sync_batches",
                column: "pharmacy_integration_connection_id",
                principalSchema: "pharmacy",
                principalTable: "pharmacy_integration_connections",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_pharmacy_inventory_sync_items_pharmacy_products_pharmacy_pr",
                schema: "pharmacy",
                table: "pharmacy_inventory_sync_items",
                column: "pharmacy_product_id",
                principalSchema: "pharmacy",
                principalTable: "pharmacy_products",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_pharmacy_licenses_files_evidence_file_id",
                schema: "pharmacy",
                table: "pharmacy_licenses",
                column: "evidence_file_id",
                principalSchema: "common",
                principalTable: "files",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_pharmacy_licenses_pharmacy_sites_pharmacy_site_id",
                schema: "pharmacy",
                table: "pharmacy_licenses",
                column: "pharmacy_site_id",
                principalSchema: "pharmacy",
                principalTable: "pharmacy_sites",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_pharmacy_licenses_tenants_issuing_authority_tenant_id",
                schema: "pharmacy",
                table: "pharmacy_licenses",
                column: "issuing_authority_tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_pharmacy_price_lists_pharmacy_sites_pharmacy_site_id",
                schema: "pharmacy",
                table: "pharmacy_price_lists",
                column: "pharmacy_site_id",
                principalSchema: "pharmacy",
                principalTable: "pharmacy_sites",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_pharmacy_price_lists_tenants_insurer_tenant_id",
                schema: "pharmacy",
                table: "pharmacy_price_lists",
                column: "insurer_tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_pharmacy_product_identifiers_tenants_assigning_authority_te",
                schema: "pharmacy",
                table: "pharmacy_product_identifiers",
                column: "assigning_authority_tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_pharmacy_product_prices_history_pharmacy_product_prices_pha",
                schema: "audit",
                table: "pharmacy_product_prices_history",
                column: "pharmacy_product_price_id",
                principalSchema: "pharmacy",
                principalTable: "pharmacy_product_prices",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_pharmacy_products_tenants_manufacturer_tenant_id",
                schema: "pharmacy",
                table: "pharmacy_products",
                column: "manufacturer_tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_pharmacy_purchase_order_lines_pharmacy_products_pharmacy_pr",
                schema: "pharmacy",
                table: "pharmacy_purchase_order_lines",
                column: "pharmacy_product_id",
                principalSchema: "pharmacy",
                principalTable: "pharmacy_products",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_pharmacy_purchase_orders_pharmacies_pharmacy_id",
                schema: "pharmacy",
                table: "pharmacy_purchase_orders",
                column: "pharmacy_id",
                principalSchema: "pharmacy",
                principalTable: "pharmacies",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_pharmacy_purchase_orders_pharmacy_sites_pharmacy_site_id",
                schema: "pharmacy",
                table: "pharmacy_purchase_orders",
                column: "pharmacy_site_id",
                principalSchema: "pharmacy",
                principalTable: "pharmacy_sites",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_pharmacy_sites_practice_sites_practice_site_id",
                schema: "pharmacy",
                table: "pharmacy_sites",
                column: "practice_site_id",
                principalSchema: "practice",
                principalTable: "practice_sites",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_pharmacy_suppliers_pharmacies_pharmacy_id",
                schema: "pharmacy",
                table: "pharmacy_suppliers",
                column: "pharmacy_id",
                principalSchema: "pharmacy",
                principalTable: "pharmacies",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_pharmacy_suppliers_tenants_supplier_tenant_id",
                schema: "pharmacy",
                table: "pharmacy_suppliers",
                column: "supplier_tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_portal_surfaces_value_sets_audience_role_value_set_id",
                schema: "read_models",
                table: "portal_surfaces",
                column: "audience_role_value_set_id",
                principalSchema: "terminology",
                principalTable: "value_sets",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_portal_view_bindings_permissions_required_permission_id",
                schema: "read_models",
                table: "portal_view_bindings",
                column: "required_permission_id",
                principalSchema: "authz",
                principalTable: "permissions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_positions_tenants_tenant_id",
                schema: "erp",
                table: "positions",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_positions_history_positions_position_id",
                schema: "audit",
                table: "positions_history",
                column: "position_id",
                principalSchema: "erp",
                principalTable: "positions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_post_comments_public_profiles_author_public_profile_id",
                schema: "community",
                table: "post_comments",
                column: "author_public_profile_id",
                principalSchema: "community",
                principalTable: "public_profiles",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_post_media_files_file_id",
                schema: "community",
                table: "post_media",
                column: "file_id",
                principalSchema: "common",
                principalTable: "files",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_practice_accreditations_files_evidence_file_id",
                schema: "practice",
                table: "practice_accreditations",
                column: "evidence_file_id",
                principalSchema: "common",
                principalTable: "files",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_practice_accreditations_practice_sites_practice_site_id",
                schema: "practice",
                table: "practice_accreditations",
                column: "practice_site_id",
                principalSchema: "practice",
                principalTable: "practice_sites",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_practice_accreditations_tenants_issuer_tenant_id",
                schema: "practice",
                table: "practice_accreditations",
                column: "issuer_tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_practice_sites_addresses_address_id",
                schema: "practice",
                table: "practice_sites",
                column: "address_id",
                principalSchema: "common",
                principalTable: "addresses",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_practice_sites_branches_branch_id",
                schema: "practice",
                table: "practice_sites",
                column: "branch_id",
                principalSchema: "directory",
                principalTable: "branches",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_practice_sites_tenants_managing_tenant_id",
                schema: "practice",
                table: "practice_sites",
                column: "managing_tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_practice_sites_history_practice_sites_practice_site_id",
                schema: "audit",
                table: "practice_sites_history",
                column: "practice_site_id",
                principalSchema: "practice",
                principalTable: "practice_sites",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_practices_tenants_tenant_id",
                schema: "practice",
                table: "practices",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_practices_history_practices_practice_id",
                schema: "audit",
                table: "practices_history",
                column: "practice_id",
                principalSchema: "practice",
                principalTable: "practices",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_practitioner_delegate_assignments_practitioner_role_assignm",
                table: "practitioner_delegate_assignments",
                column: "practitioner_role_assignment_id",
                principalSchema: "practice",
                principalTable: "practitioner_role_assignments",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_practitioner_role_assignments_clinical_units_clinical_unit_",
                schema: "practice",
                table: "practitioner_role_assignments",
                column: "clinical_unit_id",
                principalSchema: "practice",
                principalTable: "clinical_units",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_practitioner_role_assignments_practice_sites_practice_site_",
                schema: "practice",
                table: "practitioner_role_assignments",
                column: "practice_site_id",
                principalSchema: "practice",
                principalTable: "practice_sites",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_practitioner_role_assignments_history_practitioner_role_ass",
                schema: "audit",
                table: "practitioner_role_assignments_history",
                column: "practitioner_role_assignment_id",
                principalSchema: "practice",
                principalTable: "practitioner_role_assignments",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_practitioner_schedules_care_spaces_care_space_id",
                schema: "clinical_ext",
                table: "practitioner_schedules",
                column: "care_space_id",
                principalSchema: "practice",
                principalTable: "care_spaces",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_practitioner_schedules_practices_practice_id",
                schema: "clinical_ext",
                table: "practitioner_schedules",
                column: "practice_id",
                principalSchema: "practice",
                principalTable: "practices",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_prior_authorization_determinations_files_supporting_file_id",
                schema: "insurance",
                table: "prior_authorization_determinations",
                column: "supporting_file_id",
                principalSchema: "common",
                principalTable: "files",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_prior_authorization_items_diagnostic_study_offerings_diagno",
                schema: "insurance",
                table: "prior_authorization_items",
                column: "diagnostic_study_offering_id",
                principalSchema: "organization_extensions",
                principalTable: "diagnostic_study_offerings",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_prior_authorization_items_pharmacy_products_pharmacy_produc",
                schema: "insurance",
                table: "prior_authorization_items",
                column: "pharmacy_product_id",
                principalSchema: "pharmacy",
                principalTable: "pharmacy_products",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_prior_authorization_requests_medication_requests_medication",
                schema: "insurance",
                table: "prior_authorization_requests",
                column: "medication_request_id",
                principalSchema: "clinical",
                principalTable: "medication_requests",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_prior_authorization_requests_service_requests_service_reque",
                schema: "insurance",
                table: "prior_authorization_requests",
                column: "service_request_id",
                principalSchema: "clinical",
                principalTable: "service_requests",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_procedures_patient_profiles_patient_profile_id",
                schema: "clinical",
                table: "procedures",
                column: "patient_profile_id",
                principalSchema: "profiles",
                principalTable: "patient_profiles",
                principalColumn: "profile_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_professional_credentials_files_file_id",
                schema: "profiles",
                table: "professional_credentials",
                column: "file_id",
                principalSchema: "common",
                principalTable: "files",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_professional_credentials_tenants_issuing_authority_tenant_id",
                schema: "profiles",
                table: "professional_credentials",
                column: "issuing_authority_tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_professional_credentials_history_professional_credentials_p",
                schema: "audit",
                table: "professional_credentials_history",
                column: "professional_credential_id",
                principalSchema: "profiles",
                principalTable: "professional_credentials",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_provider_channel_configs_tenants_tenant_id",
                schema: "messaging",
                table: "provider_channel_configs",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_provider_channel_configs_history_provider_channel_configs_p",
                schema: "audit",
                table: "provider_channel_configs_history",
                column: "provider_channel_config_id",
                principalSchema: "messaging",
                principalTable: "provider_channel_configs",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_provider_connections_tenants_tenant_id",
                schema: "integrations",
                table: "provider_connections",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_provider_connections_history_provider_connections_provider_",
                schema: "audit",
                table: "provider_connections_history",
                column: "provider_connection_id",
                principalSchema: "integrations",
                principalTable: "provider_connections",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_provider_protocol_configs_history_provider_protocol_configs",
                schema: "audit",
                table: "provider_protocol_configs_history",
                column: "provider_protocol_config_id",
                principalSchema: "auth_providers",
                principalTable: "provider_protocol_configs",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_provider_tenant_bindings_tenants_tenant_id",
                schema: "auth_providers",
                table: "provider_tenant_bindings",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_provider_tenant_bindings_history_provider_tenant_bindings_p",
                schema: "audit",
                table: "provider_tenant_bindings_history",
                column: "provider_tenant_binding_id",
                principalSchema: "auth_providers",
                principalTable: "provider_tenant_bindings",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_provisioning_rules_tenants_assign_tenant_id",
                schema: "auth_providers",
                table: "provisioning_rules",
                column: "assign_tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_provisioning_rules_tenants_tenant_id",
                schema: "auth_providers",
                table: "provisioning_rules",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_public_profiles_files_avatar_file_id",
                schema: "community",
                table: "public_profiles",
                column: "avatar_file_id",
                principalSchema: "common",
                principalTable: "files",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_public_profiles_files_cover_file_id",
                schema: "community",
                table: "public_profiles",
                column: "cover_file_id",
                principalSchema: "common",
                principalTable: "files",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_public_profiles_tenants_tenant_id",
                schema: "community",
                table: "public_profiles",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_public_profiles_history_public_profiles_public_profile_id",
                schema: "audit",
                table: "public_profiles_history",
                column: "public_profile_id",
                principalSchema: "community",
                principalTable: "public_profiles",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_purchases_bills_bill_id",
                schema: "accounting",
                table: "purchases",
                column: "bill_id",
                principalSchema: "billing",
                principalTable: "bills",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_purchases_practices_practice_id",
                schema: "accounting",
                table: "purchases",
                column: "practice_id",
                principalSchema: "practice",
                principalTable: "practices",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_purchases_vendors_vendor_id",
                schema: "accounting",
                table: "purchases",
                column: "vendor_id",
                principalSchema: "billing",
                principalTable: "vendors",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_queued_jobs_tenants_tenant_id",
                schema: "messaging",
                table: "queued_jobs",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_recipient_preferences_tenants_tenant_id",
                schema: "messaging",
                table: "recipient_preferences",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_referrals_encounters_source_encounter_id",
                schema: "clinical_ext",
                table: "referrals",
                column: "source_encounter_id",
                principalSchema: "clinical",
                principalTable: "encounters",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_referrals_patient_profiles_patient_profile_id",
                schema: "clinical_ext",
                table: "referrals",
                column: "patient_profile_id",
                principalSchema: "profiles",
                principalTable: "patient_profiles",
                principalColumn: "profile_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_referrals_service_requests_service_request_id",
                schema: "clinical_ext",
                table: "referrals",
                column: "service_request_id",
                principalSchema: "clinical",
                principalTable: "service_requests",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_referrals_tenants_target_tenant_id",
                schema: "clinical_ext",
                table: "referrals",
                column: "target_tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_referrals_history_referrals_referral_id",
                schema: "audit",
                table: "referrals_history",
                column: "referral_id",
                principalSchema: "clinical_ext",
                principalTable: "referrals",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_refunds_journal_transactions_journal_transaction_id",
                schema: "payments",
                table: "refunds",
                column: "journal_transaction_id",
                principalSchema: "accounting",
                principalTable: "journal_transactions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_refunds_payment_transactions_payment_transaction_id",
                schema: "payments",
                table: "refunds",
                column: "payment_transaction_id",
                principalSchema: "payments",
                principalTable: "payment_transactions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_report_data_sources_read_model_definitions_read_model_defin",
                schema: "reporting",
                table: "report_data_sources",
                column: "read_model_definition_id",
                principalSchema: "read_models",
                principalTable: "read_model_definitions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_report_data_sources_tenants_tenant_id",
                schema: "reporting",
                table: "report_data_sources",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_report_definitions_permissions_required_permission_id",
                schema: "reporting",
                table: "report_definitions",
                column: "required_permission_id",
                principalSchema: "authz",
                principalTable: "permissions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_report_definitions_tenants_tenant_id",
                schema: "reporting",
                table: "report_definitions",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_report_definitions_history_report_definitions_report_defini",
                schema: "audit",
                table: "report_definitions_history",
                column: "report_definition_id",
                principalSchema: "reporting",
                principalTable: "report_definitions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_report_executions_files_output_file_id",
                schema: "reporting",
                table: "report_executions",
                column: "output_file_id",
                principalSchema: "common",
                principalTable: "files",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_report_executions_tenants_tenant_id",
                schema: "reporting",
                table: "report_executions",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_report_parameters_value_sets_value_set_id",
                schema: "reporting",
                table: "report_parameters",
                column: "value_set_id",
                principalSchema: "terminology",
                principalTable: "value_sets",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_report_schedules_tenants_tenant_id",
                schema: "reporting",
                table: "report_schedules",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_report_schedules_history_report_schedules_report_schedule_id",
                schema: "audit",
                table: "report_schedules_history",
                column: "report_schedule_id",
                principalSchema: "reporting",
                principalTable: "report_schedules",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_resource_scope_grants_tenants_tenant_id",
                schema: "authz",
                table: "resource_scope_grants",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_restore_test_runs_files_evidence_file_id",
                schema: "system_ops",
                table: "restore_test_runs",
                column: "evidence_file_id",
                principalSchema: "common",
                principalTable: "files",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_review_responses_public_profiles_responder_public_profile_id",
                schema: "community",
                table: "review_responses",
                column: "responder_public_profile_id",
                principalSchema: "community",
                principalTable: "public_profiles",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_role_permissions_value_sets_field_value_set_id",
                schema: "authz",
                table: "role_permissions",
                column: "field_value_set_id",
                principalSchema: "terminology",
                principalTable: "value_sets",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_roles_tenants_tenant_id",
                schema: "authz",
                table: "roles",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_run_artifacts_files_file_id",
                schema: "qa_lab",
                table: "run_artifacts",
                column: "file_id",
                principalSchema: "common",
                principalTable: "files",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_run_artifacts_test_case_results_test_case_result_id",
                schema: "qa_lab",
                table: "run_artifacts",
                column: "test_case_result_id",
                principalSchema: "qa_lab",
                principalTable: "test_case_results",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_sales_invoices_invoice_id",
                schema: "accounting",
                table: "sales",
                column: "invoice_id",
                principalSchema: "billing",
                principalTable: "invoices",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_sales_practices_practice_id",
                schema: "accounting",
                table: "sales",
                column: "practice_id",
                principalSchema: "practice",
                principalTable: "practices",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_schedulable_resources_practices_practice_id",
                schema: "scheduling",
                table: "schedulable_resources",
                column: "practice_id",
                principalSchema: "practice",
                principalTable: "practices",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_schedulable_resources_tenants_tenant_id",
                schema: "scheduling",
                table: "schedulable_resources",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_schedule_templates_history_schedule_templates_schedule_temp",
                schema: "audit",
                table: "schedule_templates_history",
                column: "schedule_template_id",
                principalSchema: "scheduling",
                principalTable: "schedule_templates",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_service_catalog_accounts_income_account_id",
                schema: "billing",
                table: "service_catalog",
                column: "income_account_id",
                principalSchema: "accounting",
                principalTable: "accounts",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_service_catalog_practices_practice_id",
                schema: "billing",
                table: "service_catalog",
                column: "practice_id",
                principalSchema: "practice",
                principalTable: "practices",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_service_catalog_tax_codes_tax_code_id",
                schema: "billing",
                table: "service_catalog",
                column: "tax_code_id",
                principalSchema: "billing",
                principalTable: "tax_codes",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_service_components_tenants_tenant_id",
                schema: "platform_ops",
                table: "service_components",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_service_requests_patient_profiles_patient_profile_id",
                schema: "clinical",
                table: "service_requests",
                column: "patient_profile_id",
                principalSchema: "profiles",
                principalTable: "patient_profiles",
                principalColumn: "profile_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_service_requests_tenants_performer_tenant_id",
                schema: "clinical",
                table: "service_requests",
                column: "performer_tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_service_reviews_encounters_verified_encounter_id",
                schema: "community",
                table: "service_reviews",
                column: "verified_encounter_id",
                principalSchema: "clinical",
                principalTable: "encounters",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_service_reviews_patient_profiles_reviewer_patient_profile_id",
                schema: "community",
                table: "service_reviews",
                column: "reviewer_patient_profile_id",
                principalSchema: "profiles",
                principalTable: "patient_profiles",
                principalColumn: "profile_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_service_reviews_public_profiles_target_public_profile_id",
                schema: "community",
                table: "service_reviews",
                column: "target_public_profile_id",
                principalSchema: "community",
                principalTable: "public_profiles",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_service_reviews_history_service_reviews_service_review_id",
                schema: "audit",
                table: "service_reviews_history",
                column: "service_review_id",
                principalSchema: "community",
                principalTable: "service_reviews",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_session_journeys_analytics_subjects_analytics_subject_id",
                schema: "telemetry",
                table: "session_journeys",
                column: "analytics_subject_id",
                principalSchema: "telemetry",
                principalTable: "analytics_subjects",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_session_journeys_sessions_session_id",
                schema: "telemetry",
                table: "session_journeys",
                column: "session_id",
                principalSchema: "iam",
                principalTable: "sessions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_settlement_lines_refunds_refund_id",
                schema: "payments",
                table: "settlement_lines",
                column: "refund_id",
                principalSchema: "payments",
                principalTable: "refunds",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_shipments_addresses_destination_address_id",
                schema: "tracking",
                table: "shipments",
                column: "destination_address_id",
                principalSchema: "common",
                principalTable: "addresses",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_shipments_addresses_origin_address_id",
                schema: "tracking",
                table: "shipments",
                column: "origin_address_id",
                principalSchema: "common",
                principalTable: "addresses",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_shipments_tenants_tenant_id",
                schema: "tracking",
                table: "shipments",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_shipments_trackable_subjects_trackable_subject_id",
                schema: "tracking",
                table: "shipments",
                column: "trackable_subject_id",
                principalSchema: "tracking",
                principalTable: "trackable_subjects",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_shipments_tracked_subjects_tracked_subject_id",
                schema: "tracking",
                table: "shipments",
                column: "tracked_subject_id",
                principalSchema: "geo",
                principalTable: "tracked_subjects",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_shipments_history_shipments_shipment_id",
                schema: "audit",
                table: "shipments_history",
                column: "shipment_id",
                principalSchema: "tracking",
                principalTable: "shipments",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_slot_holds_patient_profiles_patient_profile_id",
                schema: "scheduling",
                table: "slot_holds",
                column: "patient_profile_id",
                principalSchema: "profiles",
                principalTable: "patient_profiles",
                principalColumn: "profile_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_social_history_patient_profiles_patient_profile_id",
                schema: "clinical_ext",
                table: "social_history",
                column: "patient_profile_id",
                principalSchema: "profiles",
                principalTable: "patient_profiles",
                principalColumn: "profile_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_social_posts_history_social_posts_social_post_id",
                schema: "audit",
                table: "social_posts_history",
                column: "social_post_id",
                principalSchema: "community",
                principalTable: "social_posts",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_specialty_chart_templates_tenants_tenant_id",
                schema: "chart",
                table: "specialty_chart_templates",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_specimens_encounters_encounter_id",
                schema: "diagnostics",
                table: "specimens",
                column: "encounter_id",
                principalSchema: "clinical",
                principalTable: "encounters",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_specimens_patient_profiles_patient_profile_id",
                schema: "diagnostics",
                table: "specimens",
                column: "patient_profile_id",
                principalSchema: "profiles",
                principalTable: "patient_profiles",
                principalColumn: "profile_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_specimens_service_requests_service_request_id",
                schema: "diagnostics",
                table: "specimens",
                column: "service_request_id",
                principalSchema: "clinical",
                principalTable: "service_requests",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_system_context_bindings_tenants_tenant_id",
                schema: "system_context",
                table: "system_context_bindings",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_system_contexts_tenants_tenant_id",
                schema: "system_context",
                table: "system_contexts",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_tax_codes_accounts_account_id",
                schema: "billing",
                table: "tax_codes",
                column: "account_id",
                principalSchema: "accounting",
                principalTable: "accounts",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_tax_codes_practices_practice_id",
                schema: "billing",
                table: "tax_codes",
                column: "practice_id",
                principalSchema: "practice",
                principalTable: "practices",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_tax_periods_practices_practice_id",
                schema: "billing",
                table: "tax_periods",
                column: "practice_id",
                principalSchema: "practice",
                principalTable: "practices",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_tenant_catalog_policies_tenants_tenant_id",
                schema: "terminology",
                table: "tenant_catalog_policies",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_tenant_concept_config_tenants_tenant_id",
                schema: "terminology",
                table: "tenant_concept_config",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_tenant_memberships_branches_primary_branch_id",
                schema: "directory",
                table: "tenant_memberships",
                column: "primary_branch_id",
                principalSchema: "directory",
                principalTable: "branches",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_tenant_residency_bindings_tenants_tenant_id",
                schema: "system_ops",
                table: "tenant_residency_bindings",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_tenants_history_tenants_tenant_id",
                schema: "audit",
                table: "tenants_history",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_test_cases_history_test_cases_test_case_id",
                schema: "audit",
                table: "test_cases_history",
                column: "test_case_id",
                principalSchema: "qa_lab",
                principalTable: "test_cases",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_test_defects_tenants_tenant_id",
                schema: "qa_lab",
                table: "test_defects",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_test_defects_test_case_results_test_case_result_id",
                schema: "qa_lab",
                table: "test_defects",
                column: "test_case_result_id",
                principalSchema: "qa_lab",
                principalTable: "test_case_results",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_test_defects_test_cases_test_case_id",
                schema: "qa_lab",
                table: "test_defects",
                column: "test_case_id",
                principalSchema: "qa_lab",
                principalTable: "test_cases",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_test_environments_tenants_tenant_id",
                schema: "qa_lab",
                table: "test_environments",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_test_fixtures_files_file_id",
                schema: "qa_lab",
                table: "test_fixtures",
                column: "file_id",
                principalSchema: "common",
                principalTable: "files",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_test_runs_tenants_tenant_id",
                schema: "qa_lab",
                table: "test_runs",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_test_schedules_tenants_tenant_id",
                schema: "qa_lab",
                table: "test_schedules",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_test_suites_tenants_tenant_id",
                schema: "qa_lab",
                table: "test_suites",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_test_suites_history_test_suites_test_suite_id",
                schema: "audit",
                table: "test_suites_history",
                column: "test_suite_id",
                principalSchema: "qa_lab",
                principalTable: "test_suites",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_tool_registry_tenants_tenant_id",
                schema: "platform_ops",
                table: "tool_registry",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_trackable_subjects_tenants_tenant_id",
                schema: "tracking",
                table: "trackable_subjects",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_trackable_subjects_history_trackable_subjects_trackable_sub",
                schema: "audit",
                table: "trackable_subjects_history",
                column: "trackable_subject_id",
                principalSchema: "tracking",
                principalTable: "trackable_subjects",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_tracked_subjects_devices_device_id",
                schema: "geo",
                table: "tracked_subjects",
                column: "device_id",
                principalSchema: "iam",
                principalTable: "devices",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_tracked_subjects_tenants_tenant_id",
                schema: "geo",
                table: "tracked_subjects",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_tracking_carriers_external_providers_external_provider_id",
                schema: "tracking",
                table: "tracking_carriers",
                column: "external_provider_id",
                principalSchema: "integrations",
                principalTable: "external_providers",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_tracking_carriers_tenants_tenant_id",
                schema: "tracking",
                table: "tracking_carriers",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_tracking_disclosure_acceptances_sessions_session_id",
                schema: "telemetry",
                table: "tracking_disclosure_acceptances",
                column: "session_id",
                principalSchema: "iam",
                principalTable: "sessions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_tracking_disclosure_versions_files_file_id",
                schema: "telemetry",
                table: "tracking_disclosure_versions",
                column: "file_id",
                principalSchema: "common",
                principalTable: "files",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_tracking_events_location_pings_location_ping_id",
                schema: "tracking",
                table: "tracking_events",
                column: "location_ping_id",
                principalSchema: "geo",
                principalTable: "location_pings",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_tracking_pixels_ad_accounts_ad_account_id",
                schema: "ads",
                table: "tracking_pixels",
                column: "ad_account_id",
                principalSchema: "ads",
                principalTable: "ad_accounts",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_transaction_files_files_file_id",
                schema: "accounting",
                table: "transaction_files",
                column: "file_id",
                principalSchema: "common",
                principalTable: "files",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_trips_addresses_destination_address_id",
                schema: "geo",
                table: "trips",
                column: "destination_address_id",
                principalSchema: "common",
                principalTable: "addresses",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_trips_addresses_origin_address_id",
                schema: "geo",
                table: "trips",
                column: "origin_address_id",
                principalSchema: "common",
                principalTable: "addresses",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_user_activity_events_devices_device_id",
                schema: "telemetry",
                table: "user_activity_events",
                column: "device_id",
                principalSchema: "iam",
                principalTable: "devices",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_user_activity_events_sessions_session_id",
                schema: "telemetry",
                table: "user_activity_events",
                column: "session_id",
                principalSchema: "iam",
                principalTable: "sessions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_user_activity_events_tenants_tenant_id",
                schema: "telemetry",
                table: "user_activity_events",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_user_permission_grants_tenants_tenant_id",
                schema: "authz",
                table: "user_permission_grants",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_user_role_assignments_branches_branch_id",
                schema: "authz",
                table: "user_role_assignments",
                column: "branch_id",
                principalSchema: "directory",
                principalTable: "branches",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_user_role_assignments_practices_practice_id",
                schema: "authz",
                table: "user_role_assignments",
                column: "practice_id",
                principalSchema: "practice",
                principalTable: "practices",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_user_role_assignments_tenants_tenant_id",
                schema: "authz",
                table: "user_role_assignments",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_vendors_practices_practice_id",
                schema: "billing",
                table: "vendors",
                column: "practice_id",
                principalSchema: "practice",
                principalTable: "practices",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_virtual_encounters_encounters_encounter_id",
                schema: "clinical_ext",
                table: "virtual_encounters",
                column: "encounter_id",
                principalSchema: "clinical",
                principalTable: "encounters",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_virtual_encounters_files_recording_file_id",
                schema: "clinical_ext",
                table: "virtual_encounters",
                column: "recording_file_id",
                principalSchema: "common",
                principalTable: "files",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_waitlist_entries_patient_profiles_patient_profile_id",
                schema: "scheduling",
                table: "waitlist_entries",
                column: "patient_profile_id",
                principalSchema: "profiles",
                principalTable: "patient_profiles",
                principalColumn: "profile_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_waitlist_entries_tenants_tenant_id",
                schema: "scheduling",
                table: "waitlist_entries",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_webhook_delivery_evidence_integration_exchange_records_inte",
                schema: "integrations",
                table: "webhook_delivery_evidence",
                column: "integration_exchange_record_id",
                principalSchema: "integrations",
                principalTable: "integration_exchange_records",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_webhook_subscriptions_tenants_tenant_id",
                schema: "integrations",
                table: "webhook_subscriptions",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_access_policies_tenants_tenant_id",
                schema: "authz",
                table: "access_policies");

            migrationBuilder.DropForeignKey(
                name: "fk_account_groups_practices_practice_id",
                schema: "accounting",
                table: "account_groups");

            migrationBuilder.DropForeignKey(
                name: "fk_accounts_practices_practice_id",
                schema: "accounting",
                table: "accounts");

            migrationBuilder.DropForeignKey(
                name: "fk_accounts_history_accounts_account_id",
                schema: "audit",
                table: "accounts_history");

            migrationBuilder.DropForeignKey(
                name: "fk_ad_accounts_payment_methods_funding_payment_method_id",
                schema: "ads",
                table: "ad_accounts");

            migrationBuilder.DropForeignKey(
                name: "fk_ad_accounts_history_ad_accounts_ad_account_id",
                schema: "audit",
                table: "ad_accounts_history");

            migrationBuilder.DropForeignKey(
                name: "fk_ad_creatives_files_primary_media_file_id",
                schema: "ads",
                table: "ad_creatives");

            migrationBuilder.DropForeignKey(
                name: "fk_ad_creatives_history_ad_creatives_ad_creative_id",
                schema: "audit",
                table: "ad_creatives_history");

            migrationBuilder.DropForeignKey(
                name: "fk_ad_invoices_payment_intents_payment_intent_id",
                schema: "ads",
                table: "ad_invoices");

            migrationBuilder.DropForeignKey(
                name: "fk_ad_partners_tenants_tenant_id",
                schema: "ads",
                table: "ad_partners");

            migrationBuilder.DropForeignKey(
                name: "fk_ad_sets_history_ad_sets_ad_set_id",
                schema: "audit",
                table: "ad_sets_history");

            migrationBuilder.DropForeignKey(
                name: "fk_ads_history_ads_ad_id",
                schema: "audit",
                table: "ads_history");

            migrationBuilder.DropForeignKey(
                name: "fk_allergy_intolerances_patient_profiles_patient_profile_id",
                schema: "clinical",
                table: "allergy_intolerances");

            migrationBuilder.DropForeignKey(
                name: "fk_allergy_intolerances_history_allergy_intolerances_allergy_i",
                schema: "audit",
                table: "allergy_intolerances_history");

            migrationBuilder.DropForeignKey(
                name: "fk_analytics_subjects_consents_created_from_consent_id",
                schema: "telemetry",
                table: "analytics_subjects");

            migrationBuilder.DropForeignKey(
                name: "fk_analytics_subjects_patient_profiles_patient_profile_id",
                schema: "telemetry",
                table: "analytics_subjects");

            migrationBuilder.DropForeignKey(
                name: "fk_appointment_bookings_booking_policies_booking_policy_id",
                schema: "scheduling",
                table: "appointment_bookings");

            migrationBuilder.DropForeignKey(
                name: "fk_appointment_bookings_patient_profiles_patient_profile_id",
                schema: "scheduling",
                table: "appointment_bookings");

            migrationBuilder.DropForeignKey(
                name: "fk_appointment_bookings_tenants_tenant_id",
                schema: "scheduling",
                table: "appointment_bookings");

            migrationBuilder.DropForeignKey(
                name: "fk_appointment_bookings_history_appointment_bookings_appointme",
                schema: "audit",
                table: "appointment_bookings_history");

            migrationBuilder.DropForeignKey(
                name: "fk_appointment_reminders_notification_requests_notification_re",
                schema: "scheduling",
                table: "appointment_reminders");

            migrationBuilder.DropForeignKey(
                name: "fk_appointments_branches_branch_id",
                schema: "clinical",
                table: "appointments");

            migrationBuilder.DropForeignKey(
                name: "fk_appointments_patient_profiles_patient_profile_id",
                schema: "clinical",
                table: "appointments");

            migrationBuilder.DropForeignKey(
                name: "fk_appointments_tenants_tenant_id",
                schema: "clinical",
                table: "appointments");

            migrationBuilder.DropForeignKey(
                name: "fk_artifacts_files_file_id",
                schema: "platform_ops",
                table: "artifacts");

            migrationBuilder.DropForeignKey(
                name: "fk_artifacts_tenants_tenant_id",
                schema: "platform_ops",
                table: "artifacts");

            migrationBuilder.DropForeignKey(
                name: "fk_asset_depreciations_fiscal_periods_fiscal_period_id",
                schema: "accounting",
                table: "asset_depreciations");

            migrationBuilder.DropForeignKey(
                name: "fk_assets_accounts_account_id",
                schema: "accounting",
                table: "assets");

            migrationBuilder.DropForeignKey(
                name: "fk_assets_practices_practice_id",
                schema: "accounting",
                table: "assets");

            migrationBuilder.DropForeignKey(
                name: "fk_assets_history_assets_asset_id",
                schema: "audit",
                table: "assets_history");

            migrationBuilder.DropForeignKey(
                name: "fk_audit_log_branches_branch_id",
                schema: "audit",
                table: "audit_log");

            migrationBuilder.DropForeignKey(
                name: "fk_audit_log_devices_device_id",
                schema: "audit",
                table: "audit_log");

            migrationBuilder.DropForeignKey(
                name: "fk_audit_log_tenants_tenant_id",
                schema: "audit",
                table: "audit_log");

            migrationBuilder.DropForeignKey(
                name: "fk_availability_slots_appointments_appointment_id",
                schema: "clinical_ext",
                table: "availability_slots");

            migrationBuilder.DropForeignKey(
                name: "fk_availability_slots_care_spaces_care_space_id",
                schema: "clinical_ext",
                table: "availability_slots");

            migrationBuilder.DropForeignKey(
                name: "fk_backup_policies_tenants_tenant_id",
                schema: "system_ops",
                table: "backup_policies");

            migrationBuilder.DropForeignKey(
                name: "fk_bill_lines_accounts_expense_account_id",
                schema: "billing",
                table: "bill_lines");

            migrationBuilder.DropForeignKey(
                name: "fk_bill_lines_cost_centers_cost_center_id",
                schema: "billing",
                table: "bill_lines");

            migrationBuilder.DropForeignKey(
                name: "fk_bills_practices_practice_id",
                schema: "billing",
                table: "bills");

            migrationBuilder.DropForeignKey(
                name: "fk_bills_history_bills_bill_id",
                schema: "audit",
                table: "bills_history");

            migrationBuilder.DropForeignKey(
                name: "fk_booking_cancellations_payment_intents_fee_payment_intent_id",
                schema: "scheduling",
                table: "booking_cancellations");

            migrationBuilder.DropForeignKey(
                name: "fk_booking_policies_practices_practice_id",
                schema: "scheduling",
                table: "booking_policies");

            migrationBuilder.DropForeignKey(
                name: "fk_booking_policies_tenants_tenant_id",
                schema: "scheduling",
                table: "booking_policies");

            migrationBuilder.DropForeignKey(
                name: "fk_booking_policies_history_booking_policies_booking_policy_id",
                schema: "audit",
                table: "booking_policies_history");

            migrationBuilder.DropForeignKey(
                name: "fk_broker_carrier_agreements_files_contract_file_id",
                schema: "insurance",
                table: "broker_carrier_agreements");

            migrationBuilder.DropForeignKey(
                name: "fk_broker_clients_employer_groups_employer_group_id",
                schema: "insurance",
                table: "broker_clients");

            migrationBuilder.DropForeignKey(
                name: "fk_broker_clients_patient_profiles_patient_profile_id",
                schema: "insurance",
                table: "broker_clients");

            migrationBuilder.DropForeignKey(
                name: "fk_budget_lines_accounts_account_id",
                schema: "billing",
                table: "budget_lines");

            migrationBuilder.DropForeignKey(
                name: "fk_budget_lines_cost_centers_cost_center_id",
                schema: "billing",
                table: "budget_lines");

            migrationBuilder.DropForeignKey(
                name: "fk_budget_lines_fiscal_periods_fiscal_period_id",
                schema: "billing",
                table: "budget_lines");

            migrationBuilder.DropForeignKey(
                name: "fk_budgets_fiscal_years_fiscal_year_id",
                schema: "billing",
                table: "budgets");

            migrationBuilder.DropForeignKey(
                name: "fk_budgets_practices_practice_id",
                schema: "billing",
                table: "budgets");

            migrationBuilder.DropForeignKey(
                name: "fk_business_managers_tenants_tenant_id",
                schema: "ads",
                table: "business_managers");

            migrationBuilder.DropForeignKey(
                name: "fk_campaigns_history_campaigns_campaign_id",
                schema: "audit",
                table: "campaigns_history");

            migrationBuilder.DropForeignKey(
                name: "fk_care_episodes_patient_profiles_patient_profile_id",
                schema: "clinical",
                table: "care_episodes");

            migrationBuilder.DropForeignKey(
                name: "fk_care_episodes_tenants_tenant_id",
                schema: "clinical",
                table: "care_episodes");

            migrationBuilder.DropForeignKey(
                name: "fk_care_gaps_patient_profiles_patient_profile_id",
                schema: "clinical_ext",
                table: "care_gaps");

            migrationBuilder.DropForeignKey(
                name: "fk_care_plans_conditions_condition_id",
                schema: "chart",
                table: "care_plans");

            migrationBuilder.DropForeignKey(
                name: "fk_care_plans_encounters_encounter_id",
                schema: "chart",
                table: "care_plans");

            migrationBuilder.DropForeignKey(
                name: "fk_care_plans_patient_profiles_patient_profile_id",
                schema: "chart",
                table: "care_plans");

            migrationBuilder.DropForeignKey(
                name: "fk_care_plans_history_care_plans_care_plan_id",
                schema: "audit",
                table: "care_plans_history");

            migrationBuilder.DropForeignKey(
                name: "fk_care_spaces_history_care_spaces_care_space_id",
                schema: "audit",
                table: "care_spaces_history");

            migrationBuilder.DropForeignKey(
                name: "fk_care_team_members_related_persons_related_person_id",
                schema: "clinical_ext",
                table: "care_team_members");

            migrationBuilder.DropForeignKey(
                name: "fk_care_teams_patient_profiles_patient_profile_id",
                schema: "clinical_ext",
                table: "care_teams");

            migrationBuilder.DropForeignKey(
                name: "fk_care_teams_tenants_tenant_id",
                schema: "clinical_ext",
                table: "care_teams");

            migrationBuilder.DropForeignKey(
                name: "fk_care_teams_history_care_teams_care_team_id",
                schema: "audit",
                table: "care_teams_history");

            migrationBuilder.DropForeignKey(
                name: "fk_catalog_import_batches_code_system_versions_code_system_ver",
                schema: "terminology",
                table: "catalog_import_batches");

            migrationBuilder.DropForeignKey(
                name: "fk_catalog_import_batches_files_file_id",
                schema: "terminology",
                table: "catalog_import_batches");

            migrationBuilder.DropForeignKey(
                name: "fk_cds_rules_tenants_tenant_id",
                schema: "clinical_ext",
                table: "cds_rules");

            migrationBuilder.DropForeignKey(
                name: "fk_cds_rules_history_cds_rules_cds_rule_id",
                schema: "audit",
                table: "cds_rules_history");

            migrationBuilder.DropForeignKey(
                name: "fk_chart_template_assignments_practices_practice_id",
                schema: "chart",
                table: "chart_template_assignments");

            migrationBuilder.DropForeignKey(
                name: "fk_claim_disputes_claim_adjudication_versions_claim_adjudicati",
                schema: "insurance",
                table: "claim_disputes");

            migrationBuilder.DropForeignKey(
                name: "fk_claim_disputes_files_supporting_evidence_file_id",
                schema: "insurance",
                table: "claim_disputes");

            migrationBuilder.DropForeignKey(
                name: "fk_client_contexts_analytics_subjects_analytics_subject_id",
                schema: "telemetry",
                table: "client_contexts");

            migrationBuilder.DropForeignKey(
                name: "fk_client_contexts_session_journeys_session_journey_id",
                schema: "telemetry",
                table: "client_contexts");

            migrationBuilder.DropForeignKey(
                name: "fk_client_contexts_sessions_session_id",
                schema: "telemetry",
                table: "client_contexts");

            migrationBuilder.DropForeignKey(
                name: "fk_clinical_access_grants_branches_branch_id",
                schema: "authz",
                table: "clinical_access_grants");

            migrationBuilder.DropForeignKey(
                name: "fk_clinical_access_grants_consents_consent_id",
                schema: "authz",
                table: "clinical_access_grants");

            migrationBuilder.DropForeignKey(
                name: "fk_clinical_access_grants_encounters_encounter_id",
                schema: "authz",
                table: "clinical_access_grants");

            migrationBuilder.DropForeignKey(
                name: "fk_clinical_access_grants_patient_profiles_patient_profile_id",
                schema: "authz",
                table: "clinical_access_grants");

            migrationBuilder.DropForeignKey(
                name: "fk_clinical_access_grants_tenants_tenant_id",
                schema: "authz",
                table: "clinical_access_grants");

            migrationBuilder.DropForeignKey(
                name: "fk_clinical_alerts_encounters_encounter_id",
                schema: "clinical_ext",
                table: "clinical_alerts");

            migrationBuilder.DropForeignKey(
                name: "fk_clinical_alerts_patient_profiles_patient_profile_id",
                schema: "clinical_ext",
                table: "clinical_alerts");

            migrationBuilder.DropForeignKey(
                name: "fk_clinical_alerts_history_clinical_alerts_clinical_alert_id",
                schema: "audit",
                table: "clinical_alerts_history");

            migrationBuilder.DropForeignKey(
                name: "fk_clinical_media_devices_device_id",
                schema: "diagnostics",
                table: "clinical_media");

            migrationBuilder.DropForeignKey(
                name: "fk_clinical_media_diagnostic_reports_diagnostic_report_id",
                schema: "diagnostics",
                table: "clinical_media");

            migrationBuilder.DropForeignKey(
                name: "fk_clinical_media_encounters_encounter_id",
                schema: "diagnostics",
                table: "clinical_media");

            migrationBuilder.DropForeignKey(
                name: "fk_clinical_media_files_file_id",
                schema: "diagnostics",
                table: "clinical_media");

            migrationBuilder.DropForeignKey(
                name: "fk_clinical_media_patient_profiles_patient_profile_id",
                schema: "diagnostics",
                table: "clinical_media");

            migrationBuilder.DropForeignKey(
                name: "fk_clinical_note_headers_encounters_encounter_id",
                schema: "chart",
                table: "clinical_note_headers");

            migrationBuilder.DropForeignKey(
                name: "fk_clinical_note_headers_patient_profiles_patient_profile_id",
                schema: "chart",
                table: "clinical_note_headers");

            migrationBuilder.DropForeignKey(
                name: "fk_clinical_note_headers_history_clinical_note_headers_clinica",
                schema: "audit",
                table: "clinical_note_headers_history");

            migrationBuilder.DropForeignKey(
                name: "fk_clinical_units_history_clinical_units_clinical_unit_id",
                schema: "audit",
                table: "clinical_units_history");

            migrationBuilder.DropForeignKey(
                name: "fk_conditions_patient_profiles_patient_profile_id",
                schema: "clinical",
                table: "conditions");

            migrationBuilder.DropForeignKey(
                name: "fk_conditions_history_conditions_condition_id",
                schema: "audit",
                table: "conditions_history");

            migrationBuilder.DropForeignKey(
                name: "fk_consent_provisions_tenants_actor_tenant_id",
                schema: "consent",
                table: "consent_provisions");

            migrationBuilder.DropForeignKey(
                name: "fk_consents_files_document_file_id",
                schema: "consent",
                table: "consents");

            migrationBuilder.DropForeignKey(
                name: "fk_consents_patient_profiles_patient_profile_id",
                schema: "consent",
                table: "consents");

            migrationBuilder.DropForeignKey(
                name: "fk_consents_tenants_tenant_id",
                schema: "consent",
                table: "consents");

            migrationBuilder.DropForeignKey(
                name: "fk_consents_history_consents_consent_id",
                schema: "audit",
                table: "consents_history");

            migrationBuilder.DropForeignKey(
                name: "fk_context_agents_tenants_owner_tenant_id",
                schema: "health_context",
                table: "context_agents");

            migrationBuilder.DropForeignKey(
                name: "fk_context_source_observations_files_raw_payload_file_id",
                schema: "health_context",
                table: "context_source_observations");

            migrationBuilder.DropForeignKey(
                name: "fk_contract_documents_files_file_id",
                schema: "erp",
                table: "contract_documents");

            migrationBuilder.DropForeignKey(
                name: "fk_contract_line_items_accounts_account_id",
                schema: "erp",
                table: "contract_line_items");

            migrationBuilder.DropForeignKey(
                name: "fk_contracts_tenants_tenant_id",
                schema: "erp",
                table: "contracts");

            migrationBuilder.DropForeignKey(
                name: "fk_contracts_history_contracts_contract_id",
                schema: "audit",
                table: "contracts_history");

            migrationBuilder.DropForeignKey(
                name: "fk_conversion_events_analytics_subjects_analytics_subject_id",
                schema: "telemetry",
                table: "conversion_events");

            migrationBuilder.DropForeignKey(
                name: "fk_coordination_of_benefits_patient_coverages_primary_patient_",
                schema: "insurance",
                table: "coordination_of_benefits");

            migrationBuilder.DropForeignKey(
                name: "fk_coordination_of_benefits_patient_coverages_secondary_patien",
                schema: "insurance",
                table: "coordination_of_benefits");

            migrationBuilder.DropForeignKey(
                name: "fk_coordination_of_benefits_patient_coverages_tertiary_patient",
                schema: "insurance",
                table: "coordination_of_benefits");

            migrationBuilder.DropForeignKey(
                name: "fk_coordination_of_benefits_patient_profiles_patient_profile_id",
                schema: "insurance",
                table: "coordination_of_benefits");

            migrationBuilder.DropForeignKey(
                name: "fk_cost_center_maps_practices_practice_id",
                schema: "accounting",
                table: "cost_center_maps");

            migrationBuilder.DropForeignKey(
                name: "fk_cost_centers_cost_centers_parent_cost_center_id",
                schema: "accounting",
                table: "cost_centers");

            migrationBuilder.DropForeignKey(
                name: "fk_cost_centers_practices_practice_id",
                schema: "accounting",
                table: "cost_centers");

            migrationBuilder.DropForeignKey(
                name: "fk_coverage_dependents_patient_profiles_dependent_patient_prof",
                schema: "insurance",
                table: "coverage_dependents");

            migrationBuilder.DropForeignKey(
                name: "fk_coverage_eligibility_requests_value_sets_purpose_value_set_",
                schema: "insurance",
                table: "coverage_eligibility_requests");

            migrationBuilder.DropForeignKey(
                name: "fk_creative_assets_files_file_id",
                schema: "ads",
                table: "creative_assets");

            migrationBuilder.DropForeignKey(
                name: "fk_cross_border_transfer_events_tenants_recipient_tenant_id",
                schema: "system_ops",
                table: "cross_border_transfer_events");

            migrationBuilder.DropForeignKey(
                name: "fk_cross_border_transfer_events_tenants_tenant_id",
                schema: "system_ops",
                table: "cross_border_transfer_events");

            migrationBuilder.DropForeignKey(
                name: "fk_custom_audiences_history_custom_audiences_custom_audience_id",
                schema: "audit",
                table: "custom_audiences_history");

            migrationBuilder.DropForeignKey(
                name: "fk_dashboards_permissions_required_permission_id",
                schema: "reporting",
                table: "dashboards");

            migrationBuilder.DropForeignKey(
                name: "fk_dashboards_tenants_tenant_id",
                schema: "reporting",
                table: "dashboards");

            migrationBuilder.DropForeignKey(
                name: "fk_data_access_log_patient_profiles_patient_profile_id",
                schema: "audit",
                table: "data_access_log");

            migrationBuilder.DropForeignKey(
                name: "fk_data_access_log_tenants_tenant_id",
                schema: "audit",
                table: "data_access_log");

            migrationBuilder.DropForeignKey(
                name: "fk_data_residency_policies_data_classifications_data_classific",
                schema: "system_ops",
                table: "data_residency_policies");

            migrationBuilder.DropForeignKey(
                name: "fk_data_residency_policies_value_sets_allowed_processing_regio",
                schema: "system_ops",
                table: "data_residency_policies");

            migrationBuilder.DropForeignKey(
                name: "fk_data_residency_policies_value_sets_allowed_storage_region_v",
                schema: "system_ops",
                table: "data_residency_policies");

            migrationBuilder.DropForeignKey(
                name: "fk_delegated_access_approval_requests_encounters_encounter_id",
                table: "delegated_access_approval_requests");

            migrationBuilder.DropForeignKey(
                name: "fk_delegated_access_approval_requests_patient_profiles_patient",
                table: "delegated_access_approval_requests");

            migrationBuilder.DropForeignKey(
                name: "fk_delegated_access_approval_requests_permissions_requested_pe",
                table: "delegated_access_approval_requests");

            migrationBuilder.DropForeignKey(
                name: "fk_delegated_access_audit_log_patient_profiles_patient_profile",
                schema: "audit",
                table: "delegated_access_audit_log");

            migrationBuilder.DropForeignKey(
                name: "fk_delegated_access_grants_encounters_encounter_id",
                table: "delegated_access_grants");

            migrationBuilder.DropForeignKey(
                name: "fk_delegated_access_grants_patient_profiles_patient_profile_id",
                table: "delegated_access_grants");

            migrationBuilder.DropForeignKey(
                name: "fk_delegated_permission_set_items_permissions_permission_id",
                table: "delegated_permission_set_items");

            migrationBuilder.DropForeignKey(
                name: "fk_delegated_permission_sets_tenants_tenant_id",
                table: "delegated_permission_sets");

            migrationBuilder.DropForeignKey(
                name: "fk_delivery_proofs_files_photo_file_id",
                schema: "tracking",
                table: "delivery_proofs");

            migrationBuilder.DropForeignKey(
                name: "fk_delivery_proofs_files_signature_file_id",
                schema: "tracking",
                table: "delivery_proofs");

            migrationBuilder.DropForeignKey(
                name: "fk_departments_cost_centers_cost_center_id",
                schema: "erp",
                table: "departments");

            migrationBuilder.DropForeignKey(
                name: "fk_departments_employees_manager_employee_id",
                schema: "erp",
                table: "departments");

            migrationBuilder.DropForeignKey(
                name: "fk_departments_tenants_tenant_id",
                schema: "erp",
                table: "departments");

            migrationBuilder.DropForeignKey(
                name: "fk_departments_history_departments_department_id",
                schema: "audit",
                table: "departments_history");

            migrationBuilder.DropForeignKey(
                name: "fk_deployments_deployments_rollback_of_deployment_id",
                schema: "platform_ops",
                table: "deployments");

            migrationBuilder.DropForeignKey(
                name: "fk_deployments_tenants_tenant_id",
                schema: "platform_ops",
                table: "deployments");

            migrationBuilder.DropForeignKey(
                name: "fk_diagnostic_price_schedules_diagnostic_unit_sites_diagnostic",
                schema: "organization_extensions",
                table: "diagnostic_price_schedules");

            migrationBuilder.DropForeignKey(
                name: "fk_diagnostic_price_schedules_tenants_broker_tenant_id",
                schema: "organization_extensions",
                table: "diagnostic_price_schedules");

            migrationBuilder.DropForeignKey(
                name: "fk_diagnostic_price_schedules_tenants_insurer_tenant_id",
                schema: "organization_extensions",
                table: "diagnostic_price_schedules");

            migrationBuilder.DropForeignKey(
                name: "fk_diagnostic_release_events_imaging_studies_imaging_study_id",
                schema: "diagnostics",
                table: "diagnostic_release_events");

            migrationBuilder.DropForeignKey(
                name: "fk_diagnostic_report_files_files_file_id",
                schema: "diagnostics",
                table: "diagnostic_report_files");

            migrationBuilder.DropForeignKey(
                name: "fk_diagnostic_report_results_observations_observation_id",
                schema: "diagnostics",
                table: "diagnostic_report_results");

            migrationBuilder.DropForeignKey(
                name: "fk_diagnostic_report_versions_diagnostic_reports_diagnostic_re",
                schema: "diagnostics",
                table: "diagnostic_report_versions");

            migrationBuilder.DropForeignKey(
                name: "fk_diagnostic_report_versions_tenants_performer_tenant_id",
                schema: "diagnostics",
                table: "diagnostic_report_versions");

            migrationBuilder.DropForeignKey(
                name: "fk_diagnostic_reports_encounters_encounter_id",
                schema: "clinical",
                table: "diagnostic_reports");

            migrationBuilder.DropForeignKey(
                name: "fk_diagnostic_reports_patient_profiles_patient_profile_id",
                schema: "clinical",
                table: "diagnostic_reports");

            migrationBuilder.DropForeignKey(
                name: "fk_diagnostic_reports_history_diagnostic_reports_diagnostic_re",
                schema: "audit",
                table: "diagnostic_reports_history");

            migrationBuilder.DropForeignKey(
                name: "fk_diagnostic_study_offerings_diagnostic_unit_sites_diagnostic",
                schema: "organization_extensions",
                table: "diagnostic_study_offerings");

            migrationBuilder.DropForeignKey(
                name: "fk_diagnostic_study_prices_history_diagnostic_study_prices_dia",
                schema: "audit",
                table: "diagnostic_study_prices_history");

            migrationBuilder.DropForeignKey(
                name: "fk_diagnostic_unit_accreditations_diagnostic_unit_sites_diagno",
                schema: "organization_extensions",
                table: "diagnostic_unit_accreditations");

            migrationBuilder.DropForeignKey(
                name: "fk_diagnostic_unit_accreditations_files_evidence_file_id",
                schema: "organization_extensions",
                table: "diagnostic_unit_accreditations");

            migrationBuilder.DropForeignKey(
                name: "fk_diagnostic_unit_accreditations_tenants_issuer_tenant_id",
                schema: "organization_extensions",
                table: "diagnostic_unit_accreditations");

            migrationBuilder.DropForeignKey(
                name: "fk_diagnostic_unit_practitioner_assignments_diagnostic_unit_si",
                schema: "organization_extensions",
                table: "diagnostic_unit_practitioner_assignments");

            migrationBuilder.DropForeignKey(
                name: "fk_diagnostic_unit_practitioner_assignments_practitioner_role_",
                schema: "organization_extensions",
                table: "diagnostic_unit_practitioner_assignments");

            migrationBuilder.DropForeignKey(
                name: "fk_diagnostic_unit_sites_practice_sites_practice_site_id",
                schema: "organization_extensions",
                table: "diagnostic_unit_sites");

            migrationBuilder.DropForeignKey(
                name: "fk_diagnostic_units_practice_sites_primary_practice_site_id",
                schema: "organization_extensions",
                table: "diagnostic_units");

            migrationBuilder.DropForeignKey(
                name: "fk_diagnostic_units_practices_practice_id",
                schema: "organization_extensions",
                table: "diagnostic_units");

            migrationBuilder.DropForeignKey(
                name: "fk_diagnostic_units_public_profiles_public_profile_id",
                schema: "organization_extensions",
                table: "diagnostic_units");

            migrationBuilder.DropForeignKey(
                name: "fk_diagnostic_units_tenants_tenant_id",
                schema: "organization_extensions",
                table: "diagnostic_units");

            migrationBuilder.DropForeignKey(
                name: "fk_document_record_files_files_file_id",
                schema: "chart",
                table: "document_record_files");

            migrationBuilder.DropForeignKey(
                name: "fk_document_records_encounters_encounter_id",
                schema: "chart",
                table: "document_records");

            migrationBuilder.DropForeignKey(
                name: "fk_document_records_patient_profiles_patient_profile_id",
                schema: "chart",
                table: "document_records");

            migrationBuilder.DropForeignKey(
                name: "fk_document_records_tenants_tenant_id",
                schema: "chart",
                table: "document_records");

            migrationBuilder.DropForeignKey(
                name: "fk_document_records_history_document_records_document_record_id",
                schema: "audit",
                table: "document_records_history");

            migrationBuilder.DropForeignKey(
                name: "fk_domain_events_tenants_tenant_id",
                schema: "messaging",
                table: "domain_events");

            migrationBuilder.DropForeignKey(
                name: "fk_draft_records_tenants_tenant_id",
                schema: "system_ops",
                table: "draft_records");

            migrationBuilder.DropForeignKey(
                name: "fk_dsar_requests_files_result_file_id",
                schema: "audit",
                table: "dsar_requests");

            migrationBuilder.DropForeignKey(
                name: "fk_dynamic_enum_definitions_tenants_tenant_id",
                schema: "system_context",
                table: "dynamic_enum_definitions");

            migrationBuilder.DropForeignKey(
                name: "fk_dynamic_enum_definitions_value_sets_value_set_id",
                schema: "system_context",
                table: "dynamic_enum_definitions");

            migrationBuilder.DropForeignKey(
                name: "fk_dynamic_enum_versions_value_set_versions_value_set_version_",
                schema: "system_context",
                table: "dynamic_enum_versions");

            migrationBuilder.DropForeignKey(
                name: "fk_dynamic_field_definitions_value_sets_unit_value_set_id",
                schema: "forms",
                table: "dynamic_field_definitions");

            migrationBuilder.DropForeignKey(
                name: "fk_dynamic_field_definitions_value_sets_value_set_id",
                schema: "forms",
                table: "dynamic_field_definitions");

            migrationBuilder.DropForeignKey(
                name: "fk_employee_assignments_branches_branch_id",
                schema: "erp",
                table: "employee_assignments");

            migrationBuilder.DropForeignKey(
                name: "fk_employee_assignments_departments_department_id",
                schema: "erp",
                table: "employee_assignments");

            migrationBuilder.DropForeignKey(
                name: "fk_employee_assignments_practices_practice_id",
                schema: "erp",
                table: "employee_assignments");

            migrationBuilder.DropForeignKey(
                name: "fk_employee_payments_fiscal_periods_fiscal_period_id",
                schema: "accounting",
                table: "employee_payments");

            migrationBuilder.DropForeignKey(
                name: "fk_employees_practices_practice_id",
                schema: "accounting",
                table: "employees");

            migrationBuilder.DropForeignKey(
                name: "fk_employer_groups_tenants_tenant_id",
                schema: "insurance",
                table: "employer_groups");

            migrationBuilder.DropForeignKey(
                name: "fk_employment_records_employees_employee_id",
                schema: "erp",
                table: "employment_records");

            migrationBuilder.DropForeignKey(
                name: "fk_employment_records_employees_manager_employee_id",
                schema: "erp",
                table: "employment_records");

            migrationBuilder.DropForeignKey(
                name: "fk_employment_records_tenants_tenant_id",
                schema: "erp",
                table: "employment_records");

            migrationBuilder.DropForeignKey(
                name: "fk_employment_records_history_employment_records_employment_re",
                schema: "audit",
                table: "employment_records_history");

            migrationBuilder.DropForeignKey(
                name: "fk_encounter_locations_care_spaces_care_space_id",
                schema: "clinical",
                table: "encounter_locations");

            migrationBuilder.DropForeignKey(
                name: "fk_encounter_locations_clinical_units_clinical_unit_id",
                schema: "clinical",
                table: "encounter_locations");

            migrationBuilder.DropForeignKey(
                name: "fk_encounter_locations_practice_sites_practice_site_id",
                schema: "clinical",
                table: "encounter_locations");

            migrationBuilder.DropForeignKey(
                name: "fk_encounter_participants_practitioner_role_assignments_practi",
                schema: "clinical",
                table: "encounter_participants");

            migrationBuilder.DropForeignKey(
                name: "fk_encounters_branches_branch_id",
                schema: "clinical",
                table: "encounters");

            migrationBuilder.DropForeignKey(
                name: "fk_encounters_patient_profiles_patient_profile_id",
                schema: "clinical",
                table: "encounters");

            migrationBuilder.DropForeignKey(
                name: "fk_encounters_tenants_tenant_id",
                schema: "clinical",
                table: "encounters");

            migrationBuilder.DropForeignKey(
                name: "fk_entity_registry_retention_policies_retention_policy_id",
                schema: "system_ops",
                table: "entity_registry");

            migrationBuilder.DropForeignKey(
                name: "fk_entity_registry_write_policies_write_policy_id",
                schema: "system_ops",
                table: "entity_registry");

            migrationBuilder.DropForeignKey(
                name: "fk_event_subscriptions_tenants_tenant_id",
                schema: "messaging",
                table: "event_subscriptions");

            migrationBuilder.DropForeignKey(
                name: "fk_event_subscriptions_history_event_subscriptions_event_subsc",
                schema: "audit",
                table: "event_subscriptions_history");

            migrationBuilder.DropForeignKey(
                name: "fk_extension_target_policies_tenants_tenant_id",
                schema: "forms",
                table: "extension_target_policies");

            migrationBuilder.DropForeignKey(
                name: "fk_facility_licenses_files_evidence_file_id",
                schema: "organization_extensions",
                table: "facility_licenses");

            migrationBuilder.DropForeignKey(
                name: "fk_facility_licenses_practice_sites_practice_site_id",
                schema: "organization_extensions",
                table: "facility_licenses");

            migrationBuilder.DropForeignKey(
                name: "fk_facility_licenses_tenants_issuing_authority_tenant_id",
                schema: "organization_extensions",
                table: "facility_licenses");

            migrationBuilder.DropForeignKey(
                name: "fk_facility_licenses_tenants_tenant_id",
                schema: "organization_extensions",
                table: "facility_licenses");

            migrationBuilder.DropForeignKey(
                name: "fk_family_member_history_patient_profiles_patient_profile_id",
                schema: "clinical_ext",
                table: "family_member_history");

            migrationBuilder.DropForeignKey(
                name: "fk_federated_identities_history_federated_identities_federated",
                schema: "audit",
                table: "federated_identities_history");

            migrationBuilder.DropForeignKey(
                name: "fk_federated_login_attempts_tenants_tenant_id",
                schema: "auth_providers",
                table: "federated_login_attempts");

            migrationBuilder.DropForeignKey(
                name: "fk_field_assignments_branches_branch_id",
                schema: "forms",
                table: "field_assignments");

            migrationBuilder.DropForeignKey(
                name: "fk_field_assignments_tenants_tenant_id",
                schema: "forms",
                table: "field_assignments");

            migrationBuilder.DropForeignKey(
                name: "fk_field_assignments_value_sets_read_role_value_set_id",
                schema: "forms",
                table: "field_assignments");

            migrationBuilder.DropForeignKey(
                name: "fk_field_assignments_value_sets_write_role_value_set_id",
                schema: "forms",
                table: "field_assignments");

            migrationBuilder.DropForeignKey(
                name: "fk_field_definition_sets_tenants_owner_tenant_id",
                schema: "forms",
                table: "field_definition_sets");

            migrationBuilder.DropForeignKey(
                name: "fk_field_value_access_rules_value_sets_purpose_of_use_value_se",
                schema: "forms",
                table: "field_value_access_rules");

            migrationBuilder.DropForeignKey(
                name: "fk_field_value_access_rules_value_sets_read_role_value_set_id",
                schema: "forms",
                table: "field_value_access_rules");

            migrationBuilder.DropForeignKey(
                name: "fk_field_value_access_rules_value_sets_write_role_value_set_id",
                schema: "forms",
                table: "field_value_access_rules");

            migrationBuilder.DropForeignKey(
                name: "fk_field_value_provenance_field_values_field_value_id",
                schema: "forms",
                table: "field_value_provenance");

            migrationBuilder.DropForeignKey(
                name: "fk_field_values_files_file_id",
                schema: "forms",
                table: "field_values");

            migrationBuilder.DropForeignKey(
                name: "fk_file_derivatives_file_versions_derivative_file_version_id",
                schema: "common",
                table: "file_derivatives");

            migrationBuilder.DropForeignKey(
                name: "fk_file_derivatives_file_versions_source_file_version_id",
                schema: "common",
                table: "file_derivatives");

            migrationBuilder.DropForeignKey(
                name: "fk_files_tenants_tenant_id",
                schema: "common",
                table: "files");

            migrationBuilder.DropForeignKey(
                name: "fk_financial_kpi_snapshots_fiscal_periods_fiscal_period_id",
                schema: "billing",
                table: "financial_kpi_snapshots");

            migrationBuilder.DropForeignKey(
                name: "fk_financial_kpi_snapshots_practices_practice_id",
                schema: "billing",
                table: "financial_kpi_snapshots");

            migrationBuilder.DropForeignKey(
                name: "fk_fiscal_years_practices_practice_id",
                schema: "accounting",
                table: "fiscal_years");

            migrationBuilder.DropForeignKey(
                name: "fk_funnel_steps_funnel_definitions_funnel_definition_id",
                schema: "telemetry",
                table: "funnel_steps");

            migrationBuilder.DropForeignKey(
                name: "fk_gateway_connections_practices_practice_id",
                schema: "payments",
                table: "gateway_connections");

            migrationBuilder.DropForeignKey(
                name: "fk_gateway_connections_tenants_tenant_id",
                schema: "payments",
                table: "gateway_connections");

            migrationBuilder.DropForeignKey(
                name: "fk_gateway_settlements_journal_transactions_journal_transactio",
                schema: "payments",
                table: "gateway_settlements");

            migrationBuilder.DropForeignKey(
                name: "fk_geofence_events_location_pings_location_ping_id",
                schema: "geo",
                table: "geofence_events");

            migrationBuilder.DropForeignKey(
                name: "fk_geofences_tenants_tenant_id",
                schema: "geo",
                table: "geofences");

            migrationBuilder.DropForeignKey(
                name: "fk_health_checks_tenants_tenant_id",
                schema: "platform_ops",
                table: "health_checks");

            migrationBuilder.DropForeignKey(
                name: "fk_health_incidents_tenants_tenant_id",
                schema: "platform_ops",
                table: "health_incidents");

            migrationBuilder.DropForeignKey(
                name: "fk_health_practitioner_profiles_files_photo_file_id",
                schema: "profiles",
                table: "health_practitioner_profiles");

            migrationBuilder.DropForeignKey(
                name: "fk_health_practitioner_profiles_history_health_practitioner_pr",
                schema: "audit",
                table: "health_practitioner_profiles_history");

            migrationBuilder.DropForeignKey(
                name: "fk_healthcare_services_clinical_units_clinical_unit_id",
                schema: "practice",
                table: "healthcare_services");

            migrationBuilder.DropForeignKey(
                name: "fk_healthcare_services_practice_sites_practice_site_id",
                schema: "practice",
                table: "healthcare_services");

            migrationBuilder.DropForeignKey(
                name: "fk_hospital_service_lines_clinical_units_clinical_unit_id",
                schema: "organization_extensions",
                table: "hospital_service_lines");

            migrationBuilder.DropForeignKey(
                name: "fk_hospital_service_lines_healthcare_services_healthcare_servi",
                schema: "organization_extensions",
                table: "hospital_service_lines");

            migrationBuilder.DropForeignKey(
                name: "fk_hospitals_practice_sites_primary_practice_site_id",
                schema: "organization_extensions",
                table: "hospitals");

            migrationBuilder.DropForeignKey(
                name: "fk_hospitals_practices_practice_id",
                schema: "organization_extensions",
                table: "hospitals");

            migrationBuilder.DropForeignKey(
                name: "fk_hospitals_public_profiles_public_profile_id",
                schema: "organization_extensions",
                table: "hospitals");

            migrationBuilder.DropForeignKey(
                name: "fk_hospitals_tenants_tenant_id",
                schema: "organization_extensions",
                table: "hospitals");

            migrationBuilder.DropForeignKey(
                name: "fk_identifiers_tenants_assigner_tenant_id",
                schema: "common",
                table: "identifiers");

            migrationBuilder.DropForeignKey(
                name: "fk_identity_assertions_identity_authorities_issuer_identity_au",
                schema: "identity_assurance",
                table: "identity_assertions");

            migrationBuilder.DropForeignKey(
                name: "fk_identity_authorities_tenants_tenant_id",
                schema: "identity_assurance",
                table: "identity_authorities");

            migrationBuilder.DropForeignKey(
                name: "fk_identity_authority_endpoints_integration_endpoints_integrat",
                schema: "identity_assurance",
                table: "identity_authority_endpoints");

            migrationBuilder.DropForeignKey(
                name: "fk_identity_evidence_records_consents_collected_under_consent_",
                schema: "identity_assurance",
                table: "identity_evidence_records");

            migrationBuilder.DropForeignKey(
                name: "fk_identity_evidence_records_files_evidence_file_id",
                schema: "identity_assurance",
                table: "identity_evidence_records");

            migrationBuilder.DropForeignKey(
                name: "fk_identity_providers_files_logo_file_id",
                schema: "auth_providers",
                table: "identity_providers");

            migrationBuilder.DropForeignKey(
                name: "fk_identity_providers_tenants_tenant_id",
                schema: "auth_providers",
                table: "identity_providers");

            migrationBuilder.DropForeignKey(
                name: "fk_identity_providers_history_identity_providers_identity_prov",
                schema: "audit",
                table: "identity_providers_history");

            migrationBuilder.DropForeignKey(
                name: "fk_identity_verification_access_log_value_sets_data_disclosed_",
                schema: "audit",
                table: "identity_verification_access_log");

            migrationBuilder.DropForeignKey(
                name: "fk_identity_verification_attempts_identity_authority_endpoints",
                schema: "identity_assurance",
                table: "identity_verification_attempts");

            migrationBuilder.DropForeignKey(
                name: "fk_imaging_endpoints_tenants_tenant_id",
                schema: "diagnostics",
                table: "imaging_endpoints");

            migrationBuilder.DropForeignKey(
                name: "fk_imaging_studies_diagnostic_reports_diagnostic_report_id",
                schema: "diagnostics",
                table: "imaging_studies");

            migrationBuilder.DropForeignKey(
                name: "fk_imaging_studies_encounters_encounter_id",
                schema: "diagnostics",
                table: "imaging_studies");

            migrationBuilder.DropForeignKey(
                name: "fk_imaging_studies_patient_profiles_patient_profile_id",
                schema: "diagnostics",
                table: "imaging_studies");

            migrationBuilder.DropForeignKey(
                name: "fk_imaging_studies_service_requests_service_request_id",
                schema: "diagnostics",
                table: "imaging_studies");

            migrationBuilder.DropForeignKey(
                name: "fk_imaging_studies_value_sets_modality_value_set_id",
                schema: "diagnostics",
                table: "imaging_studies");

            migrationBuilder.DropForeignKey(
                name: "fk_imaging_studies_history_imaging_studies_imaging_study_id",
                schema: "audit",
                table: "imaging_studies_history");

            migrationBuilder.DropForeignKey(
                name: "fk_immunization_schedules_tenants_tenant_id",
                schema: "clinical_ext",
                table: "immunization_schedules");

            migrationBuilder.DropForeignKey(
                name: "fk_immunizations_patient_profiles_patient_profile_id",
                schema: "clinical",
                table: "immunizations");

            migrationBuilder.DropForeignKey(
                name: "fk_inbound_messages_history_inbound_messages_inbound_message_id",
                schema: "audit",
                table: "inbound_messages_history");

            migrationBuilder.DropForeignKey(
                name: "fk_infrastructure_items_assets_asset_id",
                schema: "accounting",
                table: "infrastructure_items");

            migrationBuilder.DropForeignKey(
                name: "fk_infrastructure_items_branches_branch_id",
                schema: "accounting",
                table: "infrastructure_items");

            migrationBuilder.DropForeignKey(
                name: "fk_infrastructure_items_practices_practice_id",
                schema: "accounting",
                table: "infrastructure_items");

            migrationBuilder.DropForeignKey(
                name: "fk_insurance_brokers_public_profiles_public_profile_id",
                schema: "insurance",
                table: "insurance_brokers");

            migrationBuilder.DropForeignKey(
                name: "fk_insurance_brokers_tenants_tenant_id",
                schema: "insurance",
                table: "insurance_brokers");

            migrationBuilder.DropForeignKey(
                name: "fk_insurance_carriers_public_profiles_public_profile_id",
                schema: "insurance",
                table: "insurance_carriers");

            migrationBuilder.DropForeignKey(
                name: "fk_insurance_carriers_tenants_tenant_id",
                schema: "insurance",
                table: "insurance_carriers");

            migrationBuilder.DropForeignKey(
                name: "fk_insurance_claim_lines_diagnostic_study_offerings_diagnostic",
                schema: "insurance",
                table: "insurance_claim_lines");

            migrationBuilder.DropForeignKey(
                name: "fk_insurance_claim_lines_medication_dispensation_lines_medicat",
                schema: "insurance",
                table: "insurance_claim_lines");

            migrationBuilder.DropForeignKey(
                name: "fk_insurance_claims_encounters_encounter_id",
                schema: "billing",
                table: "insurance_claims");

            migrationBuilder.DropForeignKey(
                name: "fk_insurance_claims_invoices_invoice_id",
                schema: "billing",
                table: "insurance_claims");

            migrationBuilder.DropForeignKey(
                name: "fk_insurance_claims_patient_profiles_patient_profile_id",
                schema: "billing",
                table: "insurance_claims");

            migrationBuilder.DropForeignKey(
                name: "fk_insurance_claims_practices_practice_id",
                schema: "billing",
                table: "insurance_claims");

            migrationBuilder.DropForeignKey(
                name: "fk_insurance_claims_tenants_insurer_tenant_id",
                schema: "billing",
                table: "insurance_claims");

            migrationBuilder.DropForeignKey(
                name: "fk_insurance_claims_encounters_encounter_id",
                schema: "insurance",
                table: "insurance_claims");

            migrationBuilder.DropForeignKey(
                name: "fk_insurance_claims_prior_authorization_requests_prior_authori",
                schema: "insurance",
                table: "insurance_claims");

            migrationBuilder.DropForeignKey(
                name: "fk_insurance_decision_access_log_insurance_carriers_insurance_",
                schema: "audit",
                table: "insurance_decision_access_log");

            migrationBuilder.DropForeignKey(
                name: "fk_insurance_decision_access_log_patient_profiles_patient_prof",
                schema: "audit",
                table: "insurance_decision_access_log");

            migrationBuilder.DropForeignKey(
                name: "fk_insurance_plans_files_policy_document_file_id",
                schema: "insurance",
                table: "insurance_plans");

            migrationBuilder.DropForeignKey(
                name: "fk_insurance_reconciliation_batches_insurance_carriers_insuran",
                schema: "insurance",
                table: "insurance_reconciliation_batches");

            migrationBuilder.DropForeignKey(
                name: "fk_integration_contract_versions_files_openapi_file_id",
                schema: "integrations",
                table: "integration_contract_versions");

            migrationBuilder.DropForeignKey(
                name: "fk_integration_contract_versions_files_request_schema_file_id",
                schema: "integrations",
                table: "integration_contract_versions");

            migrationBuilder.DropForeignKey(
                name: "fk_integration_contract_versions_files_response_schema_file_id",
                schema: "integrations",
                table: "integration_contract_versions");

            migrationBuilder.DropForeignKey(
                name: "fk_integration_contracts_external_providers_external_provider_",
                schema: "integrations",
                table: "integration_contracts");

            migrationBuilder.DropForeignKey(
                name: "fk_integration_contracts_value_sets_allowed_purpose_value_set_",
                schema: "integrations",
                table: "integration_contracts");

            migrationBuilder.DropForeignKey(
                name: "fk_integration_endpoints_history_integration_endpoints_integra",
                schema: "audit",
                table: "integration_endpoints_history");

            migrationBuilder.DropForeignKey(
                name: "fk_integration_exchange_records_files_payload_file_id",
                schema: "integrations",
                table: "integration_exchange_records");

            migrationBuilder.DropForeignKey(
                name: "fk_integration_field_mappings_concept_maps_concept_map_id",
                schema: "integrations",
                table: "integration_field_mappings");

            migrationBuilder.DropForeignKey(
                name: "fk_inventory_count_lines_inventory_lots_inventory_lot_id",
                schema: "pharmacy",
                table: "inventory_count_lines");

            migrationBuilder.DropForeignKey(
                name: "fk_inventory_count_lines_ledger_entries_adjustment_ledger_entr",
                schema: "pharmacy",
                table: "inventory_count_lines");

            migrationBuilder.DropForeignKey(
                name: "fk_inventory_count_lines_pharmacy_products_pharmacy_product_id",
                schema: "pharmacy",
                table: "inventory_count_lines");

            migrationBuilder.DropForeignKey(
                name: "fk_inventory_count_sessions_inventory_locations_inventory_loca",
                schema: "pharmacy",
                table: "inventory_count_sessions");

            migrationBuilder.DropForeignKey(
                name: "fk_inventory_count_sessions_pharmacy_sites_pharmacy_site_id",
                schema: "pharmacy",
                table: "inventory_count_sessions");

            migrationBuilder.DropForeignKey(
                name: "fk_inventory_items_practices_practice_id",
                schema: "clinical_ext",
                table: "inventory_items");

            migrationBuilder.DropForeignKey(
                name: "fk_inventory_ledger_entries_inventory_locations_inventory_loca",
                schema: "pharmacy",
                table: "inventory_ledger_entries");

            migrationBuilder.DropForeignKey(
                name: "fk_inventory_ledger_entries_inventory_lots_inventory_lot_id",
                schema: "pharmacy",
                table: "inventory_ledger_entries");

            migrationBuilder.DropForeignKey(
                name: "fk_inventory_ledger_entries_inventory_serials_inventory_serial",
                schema: "pharmacy",
                table: "inventory_ledger_entries");

            migrationBuilder.DropForeignKey(
                name: "fk_inventory_ledger_entries_pharmacies_pharmacy_id",
                schema: "pharmacy",
                table: "inventory_ledger_entries");

            migrationBuilder.DropForeignKey(
                name: "fk_inventory_ledger_entries_pharmacy_products_pharmacy_product",
                schema: "pharmacy",
                table: "inventory_ledger_entries");

            migrationBuilder.DropForeignKey(
                name: "fk_inventory_ledger_entries_pharmacy_sites_pharmacy_site_id",
                schema: "pharmacy",
                table: "inventory_ledger_entries");

            migrationBuilder.DropForeignKey(
                name: "fk_inventory_locations_pharmacy_sites_pharmacy_site_id",
                schema: "pharmacy",
                table: "inventory_locations");

            migrationBuilder.DropForeignKey(
                name: "fk_inventory_lots_pharmacy_products_pharmacy_product_id",
                schema: "pharmacy",
                table: "inventory_lots");

            migrationBuilder.DropForeignKey(
                name: "fk_inventory_recall_holds_pharmacy_products_pharmacy_product_id",
                schema: "pharmacy",
                table: "inventory_recall_holds");

            migrationBuilder.DropForeignKey(
                name: "fk_inventory_recall_holds_tenants_source_authority_tenant_id",
                schema: "pharmacy",
                table: "inventory_recall_holds");

            migrationBuilder.DropForeignKey(
                name: "fk_inventory_reservation_lines_inventory_locations_inventory_l",
                schema: "pharmacy",
                table: "inventory_reservation_lines");

            migrationBuilder.DropForeignKey(
                name: "fk_inventory_reservation_lines_inventory_lots_inventory_lot_id",
                schema: "pharmacy",
                table: "inventory_reservation_lines");

            migrationBuilder.DropForeignKey(
                name: "fk_inventory_reservation_lines_pharmacy_products_pharmacy_prod",
                schema: "pharmacy",
                table: "inventory_reservation_lines");

            migrationBuilder.DropForeignKey(
                name: "fk_inventory_reservations_medication_requests_medication_reque",
                schema: "pharmacy",
                table: "inventory_reservations");

            migrationBuilder.DropForeignKey(
                name: "fk_inventory_reservations_patient_profiles_patient_profile_id",
                schema: "pharmacy",
                table: "inventory_reservations");

            migrationBuilder.DropForeignKey(
                name: "fk_inventory_reservations_pharmacies_pharmacy_id",
                schema: "pharmacy",
                table: "inventory_reservations");

            migrationBuilder.DropForeignKey(
                name: "fk_inventory_reservations_pharmacy_sites_pharmacy_site_id",
                schema: "pharmacy",
                table: "inventory_reservations");

            migrationBuilder.DropForeignKey(
                name: "fk_inventory_serials_inventory_locations_current_inventory_loc",
                schema: "pharmacy",
                table: "inventory_serials");

            migrationBuilder.DropForeignKey(
                name: "fk_inventory_stock_positions_pharmacy_products_pharmacy_produc",
                schema: "pharmacy",
                table: "inventory_stock_positions");

            migrationBuilder.DropForeignKey(
                name: "fk_invoice_lines_accounts_income_account_id",
                schema: "billing",
                table: "invoice_lines");

            migrationBuilder.DropForeignKey(
                name: "fk_invoice_lines_cost_centers_cost_center_id",
                schema: "billing",
                table: "invoice_lines");

            migrationBuilder.DropForeignKey(
                name: "fk_invoice_lines_tax_codes_tax_code_id",
                schema: "billing",
                table: "invoice_lines");

            migrationBuilder.DropForeignKey(
                name: "fk_invoices_encounters_encounter_id",
                schema: "billing",
                table: "invoices");

            migrationBuilder.DropForeignKey(
                name: "fk_invoices_patient_profiles_patient_profile_id",
                schema: "billing",
                table: "invoices");

            migrationBuilder.DropForeignKey(
                name: "fk_invoices_practices_practice_id",
                schema: "billing",
                table: "invoices");

            migrationBuilder.DropForeignKey(
                name: "fk_invoices_history_invoices_invoice_id",
                schema: "audit",
                table: "invoices_history");

            migrationBuilder.DropForeignKey(
                name: "fk_journal_transactions_practices_practice_id",
                schema: "accounting",
                table: "journal_transactions");

            migrationBuilder.DropForeignKey(
                name: "fk_journal_transactions_history_journal_transactions_journal_t",
                schema: "audit",
                table: "journal_transactions_history");

            migrationBuilder.DropForeignKey(
                name: "fk_jurisdiction_authorizations_history_jurisdiction_authorizat",
                schema: "audit",
                table: "jurisdiction_authorizations_history");

            migrationBuilder.DropForeignKey(
                name: "fk_legal_holds_tenants_tenant_id",
                schema: "system_ops",
                table: "legal_holds");

            migrationBuilder.DropForeignKey(
                name: "fk_liabilities_accounts_account_id",
                schema: "accounting",
                table: "liabilities");

            migrationBuilder.DropForeignKey(
                name: "fk_liabilities_practices_practice_id",
                schema: "accounting",
                table: "liabilities");

            migrationBuilder.DropForeignKey(
                name: "fk_liabilities_history_liabilities_liability_id",
                schema: "audit",
                table: "liabilities_history");

            migrationBuilder.DropForeignKey(
                name: "fk_location_pings_devices_device_id",
                schema: "geo",
                table: "location_pings");

            migrationBuilder.DropForeignKey(
                name: "fk_media_annotations_imaging_instances_imaging_instance_id",
                schema: "diagnostics",
                table: "media_annotations");

            migrationBuilder.DropForeignKey(
                name: "fk_medication_dispensation_lines_inventory_lots_inventory_lot_",
                schema: "pharmacy",
                table: "medication_dispensation_lines");

            migrationBuilder.DropForeignKey(
                name: "fk_medication_dispensation_lines_inventory_serials_inventory_s",
                schema: "pharmacy",
                table: "medication_dispensation_lines");

            migrationBuilder.DropForeignKey(
                name: "fk_medication_dispensation_lines_ledger_entries_ledger_entry_id",
                schema: "pharmacy",
                table: "medication_dispensation_lines");

            migrationBuilder.DropForeignKey(
                name: "fk_medication_dispensation_lines_pharmacy_products_pharmacy_pr",
                schema: "pharmacy",
                table: "medication_dispensation_lines");

            migrationBuilder.DropForeignKey(
                name: "fk_medication_dispensations_inventory_reservations_inventory_r",
                schema: "pharmacy",
                table: "medication_dispensations");

            migrationBuilder.DropForeignKey(
                name: "fk_medication_dispensations_medication_requests_medication_req",
                schema: "pharmacy",
                table: "medication_dispensations");

            migrationBuilder.DropForeignKey(
                name: "fk_medication_dispensations_patient_profiles_patient_profile_id",
                schema: "pharmacy",
                table: "medication_dispensations");

            migrationBuilder.DropForeignKey(
                name: "fk_medication_dispensations_pharmacies_pharmacy_id",
                schema: "pharmacy",
                table: "medication_dispensations");

            migrationBuilder.DropForeignKey(
                name: "fk_medication_dispensations_pharmacy_sites_pharmacy_site_id",
                schema: "pharmacy",
                table: "medication_dispensations");

            migrationBuilder.DropForeignKey(
                name: "fk_medication_records_patient_profiles_patient_profile_id",
                schema: "clinical",
                table: "medication_records");

            migrationBuilder.DropForeignKey(
                name: "fk_medication_requests_patient_profiles_patient_profile_id",
                schema: "clinical",
                table: "medication_requests");

            migrationBuilder.DropForeignKey(
                name: "fk_medication_requests_history_medication_requests_medication_",
                schema: "audit",
                table: "medication_requests_history");

            migrationBuilder.DropForeignKey(
                name: "fk_message_retries_history_message_retries_message_retry_id",
                schema: "audit",
                table: "message_retries_history");

            migrationBuilder.DropForeignKey(
                name: "fk_message_templates_tenants_tenant_id",
                schema: "messaging",
                table: "message_templates");

            migrationBuilder.DropForeignKey(
                name: "fk_message_templates_history_message_templates_message_templat",
                schema: "audit",
                table: "message_templates_history");

            migrationBuilder.DropForeignKey(
                name: "fk_messaging_providers_external_providers_external_provider_id",
                schema: "messaging",
                table: "messaging_providers");

            migrationBuilder.DropForeignKey(
                name: "fk_milestone_definitions_tenants_tenant_id",
                schema: "tracking",
                table: "milestone_definitions");

            migrationBuilder.DropForeignKey(
                name: "fk_network_provider_memberships_diagnostic_units_diagnostic_un",
                schema: "insurance",
                table: "network_provider_memberships");

            migrationBuilder.DropForeignKey(
                name: "fk_network_provider_memberships_hospitals_hospital_id",
                schema: "insurance",
                table: "network_provider_memberships");

            migrationBuilder.DropForeignKey(
                name: "fk_network_provider_memberships_pharmacies_pharmacy_id",
                schema: "insurance",
                table: "network_provider_memberships");

            migrationBuilder.DropForeignKey(
                name: "fk_network_provider_memberships_practices_practice_id",
                schema: "insurance",
                table: "network_provider_memberships");

            migrationBuilder.DropForeignKey(
                name: "fk_network_provider_memberships_practitioner_role_assignments_",
                schema: "insurance",
                table: "network_provider_memberships");

            migrationBuilder.DropForeignKey(
                name: "fk_note_release_events_patient_profiles_patient_profile_id",
                schema: "chart",
                table: "note_release_events");

            migrationBuilder.DropForeignKey(
                name: "fk_notification_requests_consents_consent_id",
                schema: "messaging",
                table: "notification_requests");

            migrationBuilder.DropForeignKey(
                name: "fk_notification_requests_domain_events_domain_event_id",
                schema: "messaging",
                table: "notification_requests");

            migrationBuilder.DropForeignKey(
                name: "fk_notification_requests_tenants_tenant_id",
                schema: "messaging",
                table: "notification_requests");

            migrationBuilder.DropForeignKey(
                name: "fk_notifications_tenants_tenant_id",
                schema: "clinical_ext",
                table: "notifications");

            migrationBuilder.DropForeignKey(
                name: "fk_observation_specimens_observations_observation_id",
                schema: "diagnostics",
                table: "observation_specimens");

            migrationBuilder.DropForeignKey(
                name: "fk_observations_devices_source_device_id",
                schema: "clinical",
                table: "observations");

            migrationBuilder.DropForeignKey(
                name: "fk_observations_patient_profiles_patient_profile_id",
                schema: "clinical",
                table: "observations");

            migrationBuilder.DropForeignKey(
                name: "fk_order_sets_tenants_tenant_id",
                schema: "clinical_ext",
                table: "order_sets");

            migrationBuilder.DropForeignKey(
                name: "fk_order_sets_history_order_sets_order_set_id",
                schema: "audit",
                table: "order_sets_history");

            migrationBuilder.DropForeignKey(
                name: "fk_organization_affiliations_healthcare_services_healthcare_se",
                schema: "organization_extensions",
                table: "organization_affiliations");

            migrationBuilder.DropForeignKey(
                name: "fk_organization_affiliations_practice_sites_host_practice_site",
                schema: "organization_extensions",
                table: "organization_affiliations");

            migrationBuilder.DropForeignKey(
                name: "fk_organization_affiliations_tenants_participating_tenant_id",
                schema: "organization_extensions",
                table: "organization_affiliations");

            migrationBuilder.DropForeignKey(
                name: "fk_organization_affiliations_tenants_primary_tenant_id",
                schema: "organization_extensions",
                table: "organization_affiliations");

            migrationBuilder.DropForeignKey(
                name: "fk_organization_affiliations_history_organization_affiliations",
                schema: "audit",
                table: "organization_affiliations_history");

            migrationBuilder.DropForeignKey(
                name: "fk_organization_data_boundaries_tenants_data_controller_tenant",
                schema: "organization_extensions",
                table: "organization_data_boundaries");

            migrationBuilder.DropForeignKey(
                name: "fk_organization_data_boundaries_tenants_data_processor_tenant_",
                schema: "organization_extensions",
                table: "organization_data_boundaries");

            migrationBuilder.DropForeignKey(
                name: "fk_organization_data_boundaries_tenants_tenant_id",
                schema: "organization_extensions",
                table: "organization_data_boundaries");

            migrationBuilder.DropForeignKey(
                name: "fk_organization_data_boundaries_value_sets_allowed_purpose_val",
                schema: "organization_extensions",
                table: "organization_data_boundaries");

            migrationBuilder.DropForeignKey(
                name: "fk_organization_user_assignments_care_spaces_care_space_id",
                table: "organization_user_assignments");

            migrationBuilder.DropForeignKey(
                name: "fk_organization_user_assignments_clinical_units_clinical_unit_",
                table: "organization_user_assignments");

            migrationBuilder.DropForeignKey(
                name: "fk_organization_user_assignments_diagnostic_units_diagnostic_u",
                table: "organization_user_assignments");

            migrationBuilder.DropForeignKey(
                name: "fk_organization_user_assignments_pharmacies_pharmacy_id",
                table: "organization_user_assignments");

            migrationBuilder.DropForeignKey(
                name: "fk_organization_user_assignments_practice_sites_practice_site_",
                table: "organization_user_assignments");

            migrationBuilder.DropForeignKey(
                name: "fk_organization_user_assignments_practices_practice_id",
                table: "organization_user_assignments");

            migrationBuilder.DropForeignKey(
                name: "fk_organization_user_assignments_tenant_memberships_tenant_mem",
                table: "organization_user_assignments");

            migrationBuilder.DropForeignKey(
                name: "fk_outbound_messages_history_outbound_messages_outbound_messag",
                schema: "audit",
                table: "outbound_messages_history");

            migrationBuilder.DropForeignKey(
                name: "fk_outbox_messages_tenants_tenant_id",
                schema: "messaging",
                table: "outbox_messages");

            migrationBuilder.DropForeignKey(
                name: "fk_patient_content_access_log_patient_profiles_patient_profile",
                schema: "audit",
                table: "patient_content_access_log");

            migrationBuilder.DropForeignKey(
                name: "fk_patient_coverages_employer_groups_employer_group_id",
                schema: "insurance",
                table: "patient_coverages");

            migrationBuilder.DropForeignKey(
                name: "fk_patient_coverages_insurance_brokers_insurance_broker_id",
                schema: "insurance",
                table: "patient_coverages");

            migrationBuilder.DropForeignKey(
                name: "fk_patient_coverages_patient_profiles_patient_profile_id",
                schema: "insurance",
                table: "patient_coverages");

            migrationBuilder.DropForeignKey(
                name: "fk_patient_explanations_of_benefit_claim_adjudication_versions",
                schema: "insurance",
                table: "patient_explanations_of_benefit");

            migrationBuilder.DropForeignKey(
                name: "fk_patient_explanations_of_benefit_document_records_document_r",
                schema: "insurance",
                table: "patient_explanations_of_benefit");

            migrationBuilder.DropForeignKey(
                name: "fk_patient_explanations_of_benefit_patient_profiles_patient_pr",
                schema: "insurance",
                table: "patient_explanations_of_benefit");

            migrationBuilder.DropForeignKey(
                name: "fk_patient_identity_links_tenants_source_tenant_id",
                schema: "profiles",
                table: "patient_identity_links");

            migrationBuilder.DropForeignKey(
                name: "fk_patient_identity_links_history_patient_identity_links_patie",
                schema: "audit",
                table: "patient_identity_links_history");

            migrationBuilder.DropForeignKey(
                name: "fk_patient_merge_events_patient_profiles_merged_patient_profil",
                schema: "profiles",
                table: "patient_merge_events");

            migrationBuilder.DropForeignKey(
                name: "fk_patient_merge_events_patient_profiles_surviving_patient_pro",
                schema: "profiles",
                table: "patient_merge_events");

            migrationBuilder.DropForeignKey(
                name: "fk_patient_portal_proxies_related_persons_related_person_id",
                schema: "profiles",
                table: "patient_portal_proxies");

            migrationBuilder.DropForeignKey(
                name: "fk_patient_portal_proxies_value_sets_scope_value_set_id",
                schema: "profiles",
                table: "patient_portal_proxies");

            migrationBuilder.DropForeignKey(
                name: "fk_patient_profiles_history_patient_profiles_patient_profile_id",
                schema: "audit",
                table: "patient_profiles_history");

            migrationBuilder.DropForeignKey(
                name: "fk_patient_statements_patient_profiles_patient_profile_id",
                schema: "billing",
                table: "patient_statements");

            migrationBuilder.DropForeignKey(
                name: "fk_patient_statements_practices_practice_id",
                schema: "billing",
                table: "patient_statements");

            migrationBuilder.DropForeignKey(
                name: "fk_payment_disputes_files_evidence_file_id",
                schema: "payments",
                table: "payment_disputes");

            migrationBuilder.DropForeignKey(
                name: "fk_payment_gateways_external_providers_external_provider_id",
                schema: "payments",
                table: "payment_gateways");

            migrationBuilder.DropForeignKey(
                name: "fk_payment_intents_practices_practice_id",
                schema: "payments",
                table: "payment_intents");

            migrationBuilder.DropForeignKey(
                name: "fk_payment_intents_tenants_tenant_id",
                schema: "payments",
                table: "payment_intents");

            migrationBuilder.DropForeignKey(
                name: "fk_payment_intents_history_payment_intents_payment_intent_id",
                schema: "audit",
                table: "payment_intents_history");

            migrationBuilder.DropForeignKey(
                name: "fk_payment_methods_addresses_billing_address_id",
                schema: "payments",
                table: "payment_methods");

            migrationBuilder.DropForeignKey(
                name: "fk_payment_methods_tenants_tenant_id",
                schema: "payments",
                table: "payment_methods");

            migrationBuilder.DropForeignKey(
                name: "fk_payment_methods_history_payment_methods_payment_method_id",
                schema: "audit",
                table: "payment_methods_history");

            migrationBuilder.DropForeignKey(
                name: "fk_payment_transactions_journal_transactions_journal_transacti",
                schema: "payments",
                table: "payment_transactions");

            migrationBuilder.DropForeignKey(
                name: "fk_payment_transactions_history_payment_transactions_payment_t",
                schema: "audit",
                table: "payment_transactions_history");

            migrationBuilder.DropForeignKey(
                name: "fk_payment_webhook_events_gateway_connections_gateway_connecti",
                schema: "payments",
                table: "payment_webhook_events");

            migrationBuilder.DropForeignKey(
                name: "fk_payments_made_practices_practice_id",
                schema: "billing",
                table: "payments_made");

            migrationBuilder.DropForeignKey(
                name: "fk_payments_made_vendors_vendor_id",
                schema: "billing",
                table: "payments_made");

            migrationBuilder.DropForeignKey(
                name: "fk_payments_received_patient_profiles_patient_profile_id",
                schema: "billing",
                table: "payments_received");

            migrationBuilder.DropForeignKey(
                name: "fk_payments_received_practices_practice_id",
                schema: "billing",
                table: "payments_received");

            migrationBuilder.DropForeignKey(
                name: "fk_payouts_journal_transactions_journal_transaction_id",
                schema: "payments",
                table: "payouts");

            migrationBuilder.DropForeignKey(
                name: "fk_payouts_practices_practice_id",
                schema: "payments",
                table: "payouts");

            migrationBuilder.DropForeignKey(
                name: "fk_payouts_tenants_tenant_id",
                schema: "payments",
                table: "payouts");

            migrationBuilder.DropForeignKey(
                name: "fk_payouts_history_payouts_payout_id",
                schema: "audit",
                table: "payouts_history");

            migrationBuilder.DropForeignKey(
                name: "fk_performance_reviews_employees_employee_id",
                schema: "erp",
                table: "performance_reviews");

            migrationBuilder.DropForeignKey(
                name: "fk_performance_reviews_employees_reviewer_employee_id",
                schema: "erp",
                table: "performance_reviews");

            migrationBuilder.DropForeignKey(
                name: "fk_pharmacies_public_profiles_public_profile_id",
                schema: "pharmacy",
                table: "pharmacies");

            migrationBuilder.DropForeignKey(
                name: "fk_pharmacies_tenants_tenant_id",
                schema: "pharmacy",
                table: "pharmacies");

            migrationBuilder.DropForeignKey(
                name: "fk_pharmacy_goods_receipt_lines_inventory_locations_inventory_",
                schema: "pharmacy",
                table: "pharmacy_goods_receipt_lines");

            migrationBuilder.DropForeignKey(
                name: "fk_pharmacy_goods_receipt_lines_inventory_lots_inventory_lot_id",
                schema: "pharmacy",
                table: "pharmacy_goods_receipt_lines");

            migrationBuilder.DropForeignKey(
                name: "fk_pharmacy_goods_receipt_lines_ledger_entries_ledger_entry_id",
                schema: "pharmacy",
                table: "pharmacy_goods_receipt_lines");

            migrationBuilder.DropForeignKey(
                name: "fk_pharmacy_goods_receipt_lines_pharmacy_products_pharmacy_pro",
                schema: "pharmacy",
                table: "pharmacy_goods_receipt_lines");

            migrationBuilder.DropForeignKey(
                name: "fk_pharmacy_goods_receipt_lines_pharmacy_purchase_order_lines_",
                schema: "pharmacy",
                table: "pharmacy_goods_receipt_lines");

            migrationBuilder.DropForeignKey(
                name: "fk_pharmacy_goods_receipts_files_source_document_file_id",
                schema: "pharmacy",
                table: "pharmacy_goods_receipts");

            migrationBuilder.DropForeignKey(
                name: "fk_pharmacy_goods_receipts_pharmacy_sites_pharmacy_site_id",
                schema: "pharmacy",
                table: "pharmacy_goods_receipts");

            migrationBuilder.DropForeignKey(
                name: "fk_pharmacy_integration_connections_pharmacy_sites_pharmacy_si",
                schema: "pharmacy",
                table: "pharmacy_integration_connections");

            migrationBuilder.DropForeignKey(
                name: "fk_pharmacy_inventory_access_log_pharmacies_pharmacy_id",
                schema: "audit",
                table: "pharmacy_inventory_access_log");

            migrationBuilder.DropForeignKey(
                name: "fk_pharmacy_inventory_sync_batches_pharmacy_integration_connec",
                schema: "pharmacy",
                table: "pharmacy_inventory_sync_batches");

            migrationBuilder.DropForeignKey(
                name: "fk_pharmacy_inventory_sync_items_pharmacy_products_pharmacy_pr",
                schema: "pharmacy",
                table: "pharmacy_inventory_sync_items");

            migrationBuilder.DropForeignKey(
                name: "fk_pharmacy_licenses_files_evidence_file_id",
                schema: "pharmacy",
                table: "pharmacy_licenses");

            migrationBuilder.DropForeignKey(
                name: "fk_pharmacy_licenses_pharmacy_sites_pharmacy_site_id",
                schema: "pharmacy",
                table: "pharmacy_licenses");

            migrationBuilder.DropForeignKey(
                name: "fk_pharmacy_licenses_tenants_issuing_authority_tenant_id",
                schema: "pharmacy",
                table: "pharmacy_licenses");

            migrationBuilder.DropForeignKey(
                name: "fk_pharmacy_price_lists_pharmacy_sites_pharmacy_site_id",
                schema: "pharmacy",
                table: "pharmacy_price_lists");

            migrationBuilder.DropForeignKey(
                name: "fk_pharmacy_price_lists_tenants_insurer_tenant_id",
                schema: "pharmacy",
                table: "pharmacy_price_lists");

            migrationBuilder.DropForeignKey(
                name: "fk_pharmacy_product_identifiers_tenants_assigning_authority_te",
                schema: "pharmacy",
                table: "pharmacy_product_identifiers");

            migrationBuilder.DropForeignKey(
                name: "fk_pharmacy_product_prices_history_pharmacy_product_prices_pha",
                schema: "audit",
                table: "pharmacy_product_prices_history");

            migrationBuilder.DropForeignKey(
                name: "fk_pharmacy_products_tenants_manufacturer_tenant_id",
                schema: "pharmacy",
                table: "pharmacy_products");

            migrationBuilder.DropForeignKey(
                name: "fk_pharmacy_purchase_order_lines_pharmacy_products_pharmacy_pr",
                schema: "pharmacy",
                table: "pharmacy_purchase_order_lines");

            migrationBuilder.DropForeignKey(
                name: "fk_pharmacy_purchase_orders_pharmacies_pharmacy_id",
                schema: "pharmacy",
                table: "pharmacy_purchase_orders");

            migrationBuilder.DropForeignKey(
                name: "fk_pharmacy_purchase_orders_pharmacy_sites_pharmacy_site_id",
                schema: "pharmacy",
                table: "pharmacy_purchase_orders");

            migrationBuilder.DropForeignKey(
                name: "fk_pharmacy_sites_practice_sites_practice_site_id",
                schema: "pharmacy",
                table: "pharmacy_sites");

            migrationBuilder.DropForeignKey(
                name: "fk_pharmacy_suppliers_pharmacies_pharmacy_id",
                schema: "pharmacy",
                table: "pharmacy_suppliers");

            migrationBuilder.DropForeignKey(
                name: "fk_pharmacy_suppliers_tenants_supplier_tenant_id",
                schema: "pharmacy",
                table: "pharmacy_suppliers");

            migrationBuilder.DropForeignKey(
                name: "fk_portal_surfaces_value_sets_audience_role_value_set_id",
                schema: "read_models",
                table: "portal_surfaces");

            migrationBuilder.DropForeignKey(
                name: "fk_portal_view_bindings_permissions_required_permission_id",
                schema: "read_models",
                table: "portal_view_bindings");

            migrationBuilder.DropForeignKey(
                name: "fk_positions_tenants_tenant_id",
                schema: "erp",
                table: "positions");

            migrationBuilder.DropForeignKey(
                name: "fk_positions_history_positions_position_id",
                schema: "audit",
                table: "positions_history");

            migrationBuilder.DropForeignKey(
                name: "fk_post_comments_public_profiles_author_public_profile_id",
                schema: "community",
                table: "post_comments");

            migrationBuilder.DropForeignKey(
                name: "fk_post_media_files_file_id",
                schema: "community",
                table: "post_media");

            migrationBuilder.DropForeignKey(
                name: "fk_practice_accreditations_files_evidence_file_id",
                schema: "practice",
                table: "practice_accreditations");

            migrationBuilder.DropForeignKey(
                name: "fk_practice_accreditations_practice_sites_practice_site_id",
                schema: "practice",
                table: "practice_accreditations");

            migrationBuilder.DropForeignKey(
                name: "fk_practice_accreditations_tenants_issuer_tenant_id",
                schema: "practice",
                table: "practice_accreditations");

            migrationBuilder.DropForeignKey(
                name: "fk_practice_sites_addresses_address_id",
                schema: "practice",
                table: "practice_sites");

            migrationBuilder.DropForeignKey(
                name: "fk_practice_sites_branches_branch_id",
                schema: "practice",
                table: "practice_sites");

            migrationBuilder.DropForeignKey(
                name: "fk_practice_sites_tenants_managing_tenant_id",
                schema: "practice",
                table: "practice_sites");

            migrationBuilder.DropForeignKey(
                name: "fk_practice_sites_history_practice_sites_practice_site_id",
                schema: "audit",
                table: "practice_sites_history");

            migrationBuilder.DropForeignKey(
                name: "fk_practices_tenants_tenant_id",
                schema: "practice",
                table: "practices");

            migrationBuilder.DropForeignKey(
                name: "fk_practices_history_practices_practice_id",
                schema: "audit",
                table: "practices_history");

            migrationBuilder.DropForeignKey(
                name: "fk_practitioner_delegate_assignments_practitioner_role_assignm",
                table: "practitioner_delegate_assignments");

            migrationBuilder.DropForeignKey(
                name: "fk_practitioner_role_assignments_clinical_units_clinical_unit_",
                schema: "practice",
                table: "practitioner_role_assignments");

            migrationBuilder.DropForeignKey(
                name: "fk_practitioner_role_assignments_practice_sites_practice_site_",
                schema: "practice",
                table: "practitioner_role_assignments");

            migrationBuilder.DropForeignKey(
                name: "fk_practitioner_role_assignments_history_practitioner_role_ass",
                schema: "audit",
                table: "practitioner_role_assignments_history");

            migrationBuilder.DropForeignKey(
                name: "fk_practitioner_schedules_care_spaces_care_space_id",
                schema: "clinical_ext",
                table: "practitioner_schedules");

            migrationBuilder.DropForeignKey(
                name: "fk_practitioner_schedules_practices_practice_id",
                schema: "clinical_ext",
                table: "practitioner_schedules");

            migrationBuilder.DropForeignKey(
                name: "fk_prior_authorization_determinations_files_supporting_file_id",
                schema: "insurance",
                table: "prior_authorization_determinations");

            migrationBuilder.DropForeignKey(
                name: "fk_prior_authorization_items_diagnostic_study_offerings_diagno",
                schema: "insurance",
                table: "prior_authorization_items");

            migrationBuilder.DropForeignKey(
                name: "fk_prior_authorization_items_pharmacy_products_pharmacy_produc",
                schema: "insurance",
                table: "prior_authorization_items");

            migrationBuilder.DropForeignKey(
                name: "fk_prior_authorization_requests_medication_requests_medication",
                schema: "insurance",
                table: "prior_authorization_requests");

            migrationBuilder.DropForeignKey(
                name: "fk_prior_authorization_requests_service_requests_service_reque",
                schema: "insurance",
                table: "prior_authorization_requests");

            migrationBuilder.DropForeignKey(
                name: "fk_procedures_patient_profiles_patient_profile_id",
                schema: "clinical",
                table: "procedures");

            migrationBuilder.DropForeignKey(
                name: "fk_professional_credentials_files_file_id",
                schema: "profiles",
                table: "professional_credentials");

            migrationBuilder.DropForeignKey(
                name: "fk_professional_credentials_tenants_issuing_authority_tenant_id",
                schema: "profiles",
                table: "professional_credentials");

            migrationBuilder.DropForeignKey(
                name: "fk_professional_credentials_history_professional_credentials_p",
                schema: "audit",
                table: "professional_credentials_history");

            migrationBuilder.DropForeignKey(
                name: "fk_provider_channel_configs_tenants_tenant_id",
                schema: "messaging",
                table: "provider_channel_configs");

            migrationBuilder.DropForeignKey(
                name: "fk_provider_channel_configs_history_provider_channel_configs_p",
                schema: "audit",
                table: "provider_channel_configs_history");

            migrationBuilder.DropForeignKey(
                name: "fk_provider_connections_tenants_tenant_id",
                schema: "integrations",
                table: "provider_connections");

            migrationBuilder.DropForeignKey(
                name: "fk_provider_connections_history_provider_connections_provider_",
                schema: "audit",
                table: "provider_connections_history");

            migrationBuilder.DropForeignKey(
                name: "fk_provider_protocol_configs_history_provider_protocol_configs",
                schema: "audit",
                table: "provider_protocol_configs_history");

            migrationBuilder.DropForeignKey(
                name: "fk_provider_tenant_bindings_tenants_tenant_id",
                schema: "auth_providers",
                table: "provider_tenant_bindings");

            migrationBuilder.DropForeignKey(
                name: "fk_provider_tenant_bindings_history_provider_tenant_bindings_p",
                schema: "audit",
                table: "provider_tenant_bindings_history");

            migrationBuilder.DropForeignKey(
                name: "fk_provisioning_rules_tenants_assign_tenant_id",
                schema: "auth_providers",
                table: "provisioning_rules");

            migrationBuilder.DropForeignKey(
                name: "fk_provisioning_rules_tenants_tenant_id",
                schema: "auth_providers",
                table: "provisioning_rules");

            migrationBuilder.DropForeignKey(
                name: "fk_public_profiles_files_avatar_file_id",
                schema: "community",
                table: "public_profiles");

            migrationBuilder.DropForeignKey(
                name: "fk_public_profiles_files_cover_file_id",
                schema: "community",
                table: "public_profiles");

            migrationBuilder.DropForeignKey(
                name: "fk_public_profiles_tenants_tenant_id",
                schema: "community",
                table: "public_profiles");

            migrationBuilder.DropForeignKey(
                name: "fk_public_profiles_history_public_profiles_public_profile_id",
                schema: "audit",
                table: "public_profiles_history");

            migrationBuilder.DropForeignKey(
                name: "fk_purchases_bills_bill_id",
                schema: "accounting",
                table: "purchases");

            migrationBuilder.DropForeignKey(
                name: "fk_purchases_practices_practice_id",
                schema: "accounting",
                table: "purchases");

            migrationBuilder.DropForeignKey(
                name: "fk_purchases_vendors_vendor_id",
                schema: "accounting",
                table: "purchases");

            migrationBuilder.DropForeignKey(
                name: "fk_queued_jobs_tenants_tenant_id",
                schema: "messaging",
                table: "queued_jobs");

            migrationBuilder.DropForeignKey(
                name: "fk_recipient_preferences_tenants_tenant_id",
                schema: "messaging",
                table: "recipient_preferences");

            migrationBuilder.DropForeignKey(
                name: "fk_referrals_encounters_source_encounter_id",
                schema: "clinical_ext",
                table: "referrals");

            migrationBuilder.DropForeignKey(
                name: "fk_referrals_patient_profiles_patient_profile_id",
                schema: "clinical_ext",
                table: "referrals");

            migrationBuilder.DropForeignKey(
                name: "fk_referrals_service_requests_service_request_id",
                schema: "clinical_ext",
                table: "referrals");

            migrationBuilder.DropForeignKey(
                name: "fk_referrals_tenants_target_tenant_id",
                schema: "clinical_ext",
                table: "referrals");

            migrationBuilder.DropForeignKey(
                name: "fk_referrals_history_referrals_referral_id",
                schema: "audit",
                table: "referrals_history");

            migrationBuilder.DropForeignKey(
                name: "fk_refunds_journal_transactions_journal_transaction_id",
                schema: "payments",
                table: "refunds");

            migrationBuilder.DropForeignKey(
                name: "fk_refunds_payment_transactions_payment_transaction_id",
                schema: "payments",
                table: "refunds");

            migrationBuilder.DropForeignKey(
                name: "fk_report_data_sources_read_model_definitions_read_model_defin",
                schema: "reporting",
                table: "report_data_sources");

            migrationBuilder.DropForeignKey(
                name: "fk_report_data_sources_tenants_tenant_id",
                schema: "reporting",
                table: "report_data_sources");

            migrationBuilder.DropForeignKey(
                name: "fk_report_definitions_permissions_required_permission_id",
                schema: "reporting",
                table: "report_definitions");

            migrationBuilder.DropForeignKey(
                name: "fk_report_definitions_tenants_tenant_id",
                schema: "reporting",
                table: "report_definitions");

            migrationBuilder.DropForeignKey(
                name: "fk_report_definitions_history_report_definitions_report_defini",
                schema: "audit",
                table: "report_definitions_history");

            migrationBuilder.DropForeignKey(
                name: "fk_report_executions_files_output_file_id",
                schema: "reporting",
                table: "report_executions");

            migrationBuilder.DropForeignKey(
                name: "fk_report_executions_tenants_tenant_id",
                schema: "reporting",
                table: "report_executions");

            migrationBuilder.DropForeignKey(
                name: "fk_report_parameters_value_sets_value_set_id",
                schema: "reporting",
                table: "report_parameters");

            migrationBuilder.DropForeignKey(
                name: "fk_report_schedules_tenants_tenant_id",
                schema: "reporting",
                table: "report_schedules");

            migrationBuilder.DropForeignKey(
                name: "fk_report_schedules_history_report_schedules_report_schedule_id",
                schema: "audit",
                table: "report_schedules_history");

            migrationBuilder.DropForeignKey(
                name: "fk_resource_scope_grants_tenants_tenant_id",
                schema: "authz",
                table: "resource_scope_grants");

            migrationBuilder.DropForeignKey(
                name: "fk_restore_test_runs_files_evidence_file_id",
                schema: "system_ops",
                table: "restore_test_runs");

            migrationBuilder.DropForeignKey(
                name: "fk_review_responses_public_profiles_responder_public_profile_id",
                schema: "community",
                table: "review_responses");

            migrationBuilder.DropForeignKey(
                name: "fk_role_permissions_value_sets_field_value_set_id",
                schema: "authz",
                table: "role_permissions");

            migrationBuilder.DropForeignKey(
                name: "fk_roles_tenants_tenant_id",
                schema: "authz",
                table: "roles");

            migrationBuilder.DropForeignKey(
                name: "fk_run_artifacts_files_file_id",
                schema: "qa_lab",
                table: "run_artifacts");

            migrationBuilder.DropForeignKey(
                name: "fk_run_artifacts_test_case_results_test_case_result_id",
                schema: "qa_lab",
                table: "run_artifacts");

            migrationBuilder.DropForeignKey(
                name: "fk_sales_invoices_invoice_id",
                schema: "accounting",
                table: "sales");

            migrationBuilder.DropForeignKey(
                name: "fk_sales_practices_practice_id",
                schema: "accounting",
                table: "sales");

            migrationBuilder.DropForeignKey(
                name: "fk_schedulable_resources_practices_practice_id",
                schema: "scheduling",
                table: "schedulable_resources");

            migrationBuilder.DropForeignKey(
                name: "fk_schedulable_resources_tenants_tenant_id",
                schema: "scheduling",
                table: "schedulable_resources");

            migrationBuilder.DropForeignKey(
                name: "fk_schedule_templates_history_schedule_templates_schedule_temp",
                schema: "audit",
                table: "schedule_templates_history");

            migrationBuilder.DropForeignKey(
                name: "fk_service_catalog_accounts_income_account_id",
                schema: "billing",
                table: "service_catalog");

            migrationBuilder.DropForeignKey(
                name: "fk_service_catalog_practices_practice_id",
                schema: "billing",
                table: "service_catalog");

            migrationBuilder.DropForeignKey(
                name: "fk_service_catalog_tax_codes_tax_code_id",
                schema: "billing",
                table: "service_catalog");

            migrationBuilder.DropForeignKey(
                name: "fk_service_components_tenants_tenant_id",
                schema: "platform_ops",
                table: "service_components");

            migrationBuilder.DropForeignKey(
                name: "fk_service_requests_patient_profiles_patient_profile_id",
                schema: "clinical",
                table: "service_requests");

            migrationBuilder.DropForeignKey(
                name: "fk_service_requests_tenants_performer_tenant_id",
                schema: "clinical",
                table: "service_requests");

            migrationBuilder.DropForeignKey(
                name: "fk_service_reviews_encounters_verified_encounter_id",
                schema: "community",
                table: "service_reviews");

            migrationBuilder.DropForeignKey(
                name: "fk_service_reviews_patient_profiles_reviewer_patient_profile_id",
                schema: "community",
                table: "service_reviews");

            migrationBuilder.DropForeignKey(
                name: "fk_service_reviews_public_profiles_target_public_profile_id",
                schema: "community",
                table: "service_reviews");

            migrationBuilder.DropForeignKey(
                name: "fk_service_reviews_history_service_reviews_service_review_id",
                schema: "audit",
                table: "service_reviews_history");

            migrationBuilder.DropForeignKey(
                name: "fk_session_journeys_analytics_subjects_analytics_subject_id",
                schema: "telemetry",
                table: "session_journeys");

            migrationBuilder.DropForeignKey(
                name: "fk_session_journeys_sessions_session_id",
                schema: "telemetry",
                table: "session_journeys");

            migrationBuilder.DropForeignKey(
                name: "fk_settlement_lines_refunds_refund_id",
                schema: "payments",
                table: "settlement_lines");

            migrationBuilder.DropForeignKey(
                name: "fk_shipments_addresses_destination_address_id",
                schema: "tracking",
                table: "shipments");

            migrationBuilder.DropForeignKey(
                name: "fk_shipments_addresses_origin_address_id",
                schema: "tracking",
                table: "shipments");

            migrationBuilder.DropForeignKey(
                name: "fk_shipments_tenants_tenant_id",
                schema: "tracking",
                table: "shipments");

            migrationBuilder.DropForeignKey(
                name: "fk_shipments_trackable_subjects_trackable_subject_id",
                schema: "tracking",
                table: "shipments");

            migrationBuilder.DropForeignKey(
                name: "fk_shipments_tracked_subjects_tracked_subject_id",
                schema: "tracking",
                table: "shipments");

            migrationBuilder.DropForeignKey(
                name: "fk_shipments_history_shipments_shipment_id",
                schema: "audit",
                table: "shipments_history");

            migrationBuilder.DropForeignKey(
                name: "fk_slot_holds_patient_profiles_patient_profile_id",
                schema: "scheduling",
                table: "slot_holds");

            migrationBuilder.DropForeignKey(
                name: "fk_social_history_patient_profiles_patient_profile_id",
                schema: "clinical_ext",
                table: "social_history");

            migrationBuilder.DropForeignKey(
                name: "fk_social_posts_history_social_posts_social_post_id",
                schema: "audit",
                table: "social_posts_history");

            migrationBuilder.DropForeignKey(
                name: "fk_specialty_chart_templates_tenants_tenant_id",
                schema: "chart",
                table: "specialty_chart_templates");

            migrationBuilder.DropForeignKey(
                name: "fk_specimens_encounters_encounter_id",
                schema: "diagnostics",
                table: "specimens");

            migrationBuilder.DropForeignKey(
                name: "fk_specimens_patient_profiles_patient_profile_id",
                schema: "diagnostics",
                table: "specimens");

            migrationBuilder.DropForeignKey(
                name: "fk_specimens_service_requests_service_request_id",
                schema: "diagnostics",
                table: "specimens");

            migrationBuilder.DropForeignKey(
                name: "fk_system_context_bindings_tenants_tenant_id",
                schema: "system_context",
                table: "system_context_bindings");

            migrationBuilder.DropForeignKey(
                name: "fk_system_contexts_tenants_tenant_id",
                schema: "system_context",
                table: "system_contexts");

            migrationBuilder.DropForeignKey(
                name: "fk_tax_codes_accounts_account_id",
                schema: "billing",
                table: "tax_codes");

            migrationBuilder.DropForeignKey(
                name: "fk_tax_codes_practices_practice_id",
                schema: "billing",
                table: "tax_codes");

            migrationBuilder.DropForeignKey(
                name: "fk_tax_periods_practices_practice_id",
                schema: "billing",
                table: "tax_periods");

            migrationBuilder.DropForeignKey(
                name: "fk_tenant_catalog_policies_tenants_tenant_id",
                schema: "terminology",
                table: "tenant_catalog_policies");

            migrationBuilder.DropForeignKey(
                name: "fk_tenant_concept_config_tenants_tenant_id",
                schema: "terminology",
                table: "tenant_concept_config");

            migrationBuilder.DropForeignKey(
                name: "fk_tenant_memberships_branches_primary_branch_id",
                schema: "directory",
                table: "tenant_memberships");

            migrationBuilder.DropForeignKey(
                name: "fk_tenant_residency_bindings_tenants_tenant_id",
                schema: "system_ops",
                table: "tenant_residency_bindings");

            migrationBuilder.DropForeignKey(
                name: "fk_tenants_history_tenants_tenant_id",
                schema: "audit",
                table: "tenants_history");

            migrationBuilder.DropForeignKey(
                name: "fk_test_cases_history_test_cases_test_case_id",
                schema: "audit",
                table: "test_cases_history");

            migrationBuilder.DropForeignKey(
                name: "fk_test_defects_tenants_tenant_id",
                schema: "qa_lab",
                table: "test_defects");

            migrationBuilder.DropForeignKey(
                name: "fk_test_defects_test_case_results_test_case_result_id",
                schema: "qa_lab",
                table: "test_defects");

            migrationBuilder.DropForeignKey(
                name: "fk_test_defects_test_cases_test_case_id",
                schema: "qa_lab",
                table: "test_defects");

            migrationBuilder.DropForeignKey(
                name: "fk_test_environments_tenants_tenant_id",
                schema: "qa_lab",
                table: "test_environments");

            migrationBuilder.DropForeignKey(
                name: "fk_test_fixtures_files_file_id",
                schema: "qa_lab",
                table: "test_fixtures");

            migrationBuilder.DropForeignKey(
                name: "fk_test_runs_tenants_tenant_id",
                schema: "qa_lab",
                table: "test_runs");

            migrationBuilder.DropForeignKey(
                name: "fk_test_schedules_tenants_tenant_id",
                schema: "qa_lab",
                table: "test_schedules");

            migrationBuilder.DropForeignKey(
                name: "fk_test_suites_tenants_tenant_id",
                schema: "qa_lab",
                table: "test_suites");

            migrationBuilder.DropForeignKey(
                name: "fk_test_suites_history_test_suites_test_suite_id",
                schema: "audit",
                table: "test_suites_history");

            migrationBuilder.DropForeignKey(
                name: "fk_tool_registry_tenants_tenant_id",
                schema: "platform_ops",
                table: "tool_registry");

            migrationBuilder.DropForeignKey(
                name: "fk_trackable_subjects_tenants_tenant_id",
                schema: "tracking",
                table: "trackable_subjects");

            migrationBuilder.DropForeignKey(
                name: "fk_trackable_subjects_history_trackable_subjects_trackable_sub",
                schema: "audit",
                table: "trackable_subjects_history");

            migrationBuilder.DropForeignKey(
                name: "fk_tracked_subjects_devices_device_id",
                schema: "geo",
                table: "tracked_subjects");

            migrationBuilder.DropForeignKey(
                name: "fk_tracked_subjects_tenants_tenant_id",
                schema: "geo",
                table: "tracked_subjects");

            migrationBuilder.DropForeignKey(
                name: "fk_tracking_carriers_external_providers_external_provider_id",
                schema: "tracking",
                table: "tracking_carriers");

            migrationBuilder.DropForeignKey(
                name: "fk_tracking_carriers_tenants_tenant_id",
                schema: "tracking",
                table: "tracking_carriers");

            migrationBuilder.DropForeignKey(
                name: "fk_tracking_disclosure_acceptances_sessions_session_id",
                schema: "telemetry",
                table: "tracking_disclosure_acceptances");

            migrationBuilder.DropForeignKey(
                name: "fk_tracking_disclosure_versions_files_file_id",
                schema: "telemetry",
                table: "tracking_disclosure_versions");

            migrationBuilder.DropForeignKey(
                name: "fk_tracking_events_location_pings_location_ping_id",
                schema: "tracking",
                table: "tracking_events");

            migrationBuilder.DropForeignKey(
                name: "fk_tracking_pixels_ad_accounts_ad_account_id",
                schema: "ads",
                table: "tracking_pixels");

            migrationBuilder.DropForeignKey(
                name: "fk_transaction_files_files_file_id",
                schema: "accounting",
                table: "transaction_files");

            migrationBuilder.DropForeignKey(
                name: "fk_trips_addresses_destination_address_id",
                schema: "geo",
                table: "trips");

            migrationBuilder.DropForeignKey(
                name: "fk_trips_addresses_origin_address_id",
                schema: "geo",
                table: "trips");

            migrationBuilder.DropForeignKey(
                name: "fk_user_activity_events_devices_device_id",
                schema: "telemetry",
                table: "user_activity_events");

            migrationBuilder.DropForeignKey(
                name: "fk_user_activity_events_sessions_session_id",
                schema: "telemetry",
                table: "user_activity_events");

            migrationBuilder.DropForeignKey(
                name: "fk_user_activity_events_tenants_tenant_id",
                schema: "telemetry",
                table: "user_activity_events");

            migrationBuilder.DropForeignKey(
                name: "fk_user_permission_grants_tenants_tenant_id",
                schema: "authz",
                table: "user_permission_grants");

            migrationBuilder.DropForeignKey(
                name: "fk_user_role_assignments_branches_branch_id",
                schema: "authz",
                table: "user_role_assignments");

            migrationBuilder.DropForeignKey(
                name: "fk_user_role_assignments_practices_practice_id",
                schema: "authz",
                table: "user_role_assignments");

            migrationBuilder.DropForeignKey(
                name: "fk_user_role_assignments_tenants_tenant_id",
                schema: "authz",
                table: "user_role_assignments");

            migrationBuilder.DropForeignKey(
                name: "fk_vendors_practices_practice_id",
                schema: "billing",
                table: "vendors");

            migrationBuilder.DropForeignKey(
                name: "fk_virtual_encounters_encounters_encounter_id",
                schema: "clinical_ext",
                table: "virtual_encounters");

            migrationBuilder.DropForeignKey(
                name: "fk_virtual_encounters_files_recording_file_id",
                schema: "clinical_ext",
                table: "virtual_encounters");

            migrationBuilder.DropForeignKey(
                name: "fk_waitlist_entries_patient_profiles_patient_profile_id",
                schema: "scheduling",
                table: "waitlist_entries");

            migrationBuilder.DropForeignKey(
                name: "fk_waitlist_entries_tenants_tenant_id",
                schema: "scheduling",
                table: "waitlist_entries");

            migrationBuilder.DropForeignKey(
                name: "fk_webhook_delivery_evidence_integration_exchange_records_inte",
                schema: "integrations",
                table: "webhook_delivery_evidence");

            migrationBuilder.DropForeignKey(
                name: "fk_webhook_subscriptions_tenants_tenant_id",
                schema: "integrations",
                table: "webhook_subscriptions");

            migrationBuilder.DropIndex(
                name: "ix_webhook_subscriptions_tenant_id",
                schema: "integrations",
                table: "webhook_subscriptions");

            migrationBuilder.DropIndex(
                name: "ix_webhook_delivery_evidence_integration_exchange_record_id",
                schema: "integrations",
                table: "webhook_delivery_evidence");

            migrationBuilder.DropIndex(
                name: "ix_waitlist_entries_patient_profile_id",
                schema: "scheduling",
                table: "waitlist_entries");

            migrationBuilder.DropIndex(
                name: "ix_waitlist_entries_tenant_id",
                schema: "scheduling",
                table: "waitlist_entries");

            migrationBuilder.DropIndex(
                name: "ix_virtual_encounters_encounter_id",
                schema: "clinical_ext",
                table: "virtual_encounters");

            migrationBuilder.DropIndex(
                name: "ix_virtual_encounters_recording_file_id",
                schema: "clinical_ext",
                table: "virtual_encounters");

            migrationBuilder.DropIndex(
                name: "ix_vendors_practice_id",
                schema: "billing",
                table: "vendors");

            migrationBuilder.DropIndex(
                name: "ix_user_role_assignments_branch_id",
                schema: "authz",
                table: "user_role_assignments");

            migrationBuilder.DropIndex(
                name: "ix_user_role_assignments_practice_id",
                schema: "authz",
                table: "user_role_assignments");

            migrationBuilder.DropIndex(
                name: "ix_user_role_assignments_tenant_id",
                schema: "authz",
                table: "user_role_assignments");

            migrationBuilder.DropIndex(
                name: "ix_user_permission_grants_tenant_id",
                schema: "authz",
                table: "user_permission_grants");

            migrationBuilder.DropIndex(
                name: "ix_user_activity_events_device_id",
                schema: "telemetry",
                table: "user_activity_events");

            migrationBuilder.DropIndex(
                name: "ix_user_activity_events_session_id",
                schema: "telemetry",
                table: "user_activity_events");

            migrationBuilder.DropIndex(
                name: "ix_user_activity_events_tenant_id",
                schema: "telemetry",
                table: "user_activity_events");

            migrationBuilder.DropIndex(
                name: "ix_trips_destination_address_id",
                schema: "geo",
                table: "trips");

            migrationBuilder.DropIndex(
                name: "ix_trips_origin_address_id",
                schema: "geo",
                table: "trips");

            migrationBuilder.DropIndex(
                name: "ix_transaction_files_file_id",
                schema: "accounting",
                table: "transaction_files");

            migrationBuilder.DropIndex(
                name: "ix_tracking_pixels_ad_account_id",
                schema: "ads",
                table: "tracking_pixels");

            migrationBuilder.DropIndex(
                name: "ix_tracking_events_location_ping_id",
                schema: "tracking",
                table: "tracking_events");

            migrationBuilder.DropIndex(
                name: "ix_tracking_disclosure_versions_file_id",
                schema: "telemetry",
                table: "tracking_disclosure_versions");

            migrationBuilder.DropIndex(
                name: "ix_tracking_disclosure_acceptances_session_id",
                schema: "telemetry",
                table: "tracking_disclosure_acceptances");

            migrationBuilder.DropIndex(
                name: "ix_tracking_carriers_external_provider_id",
                schema: "tracking",
                table: "tracking_carriers");

            migrationBuilder.DropIndex(
                name: "ix_tracking_carriers_tenant_id",
                schema: "tracking",
                table: "tracking_carriers");

            migrationBuilder.DropIndex(
                name: "ix_tracked_subjects_device_id",
                schema: "geo",
                table: "tracked_subjects");

            migrationBuilder.DropIndex(
                name: "ix_tracked_subjects_tenant_id",
                schema: "geo",
                table: "tracked_subjects");

            migrationBuilder.DropIndex(
                name: "ix_trackable_subjects_history_trackable_subject_id",
                schema: "audit",
                table: "trackable_subjects_history");

            migrationBuilder.DropIndex(
                name: "ix_trackable_subjects_tenant_id",
                schema: "tracking",
                table: "trackable_subjects");

            migrationBuilder.DropIndex(
                name: "ix_tool_registry_tenant_id",
                schema: "platform_ops",
                table: "tool_registry");

            migrationBuilder.DropIndex(
                name: "ix_test_suites_history_test_suite_id",
                schema: "audit",
                table: "test_suites_history");

            migrationBuilder.DropIndex(
                name: "ix_test_suites_tenant_id",
                schema: "qa_lab",
                table: "test_suites");

            migrationBuilder.DropIndex(
                name: "ix_test_schedules_tenant_id",
                schema: "qa_lab",
                table: "test_schedules");

            migrationBuilder.DropIndex(
                name: "ix_test_runs_tenant_id",
                schema: "qa_lab",
                table: "test_runs");

            migrationBuilder.DropIndex(
                name: "ix_test_fixtures_file_id",
                schema: "qa_lab",
                table: "test_fixtures");

            migrationBuilder.DropIndex(
                name: "ix_test_environments_tenant_id",
                schema: "qa_lab",
                table: "test_environments");

            migrationBuilder.DropIndex(
                name: "ix_test_defects_tenant_id",
                schema: "qa_lab",
                table: "test_defects");

            migrationBuilder.DropIndex(
                name: "ix_test_defects_test_case_id",
                schema: "qa_lab",
                table: "test_defects");

            migrationBuilder.DropIndex(
                name: "ix_test_defects_test_case_result_id",
                schema: "qa_lab",
                table: "test_defects");

            migrationBuilder.DropIndex(
                name: "ix_test_cases_history_test_case_id",
                schema: "audit",
                table: "test_cases_history");

            migrationBuilder.DropIndex(
                name: "ix_tenants_history_tenant_id",
                schema: "audit",
                table: "tenants_history");

            migrationBuilder.DropIndex(
                name: "ix_tenant_residency_bindings_tenant_id",
                schema: "system_ops",
                table: "tenant_residency_bindings");

            migrationBuilder.DropIndex(
                name: "ix_tenant_memberships_primary_branch_id",
                schema: "directory",
                table: "tenant_memberships");

            migrationBuilder.DropIndex(
                name: "ix_tenant_concept_config_tenant_id",
                schema: "terminology",
                table: "tenant_concept_config");

            migrationBuilder.DropIndex(
                name: "ix_tenant_catalog_policies_tenant_id",
                schema: "terminology",
                table: "tenant_catalog_policies");

            migrationBuilder.DropIndex(
                name: "ix_tax_periods_practice_id",
                schema: "billing",
                table: "tax_periods");

            migrationBuilder.DropIndex(
                name: "ix_tax_codes_account_id",
                schema: "billing",
                table: "tax_codes");

            migrationBuilder.DropIndex(
                name: "ix_tax_codes_practice_id",
                schema: "billing",
                table: "tax_codes");

            migrationBuilder.DropIndex(
                name: "ix_system_contexts_tenant_id",
                schema: "system_context",
                table: "system_contexts");

            migrationBuilder.DropIndex(
                name: "ix_system_context_bindings_tenant_id",
                schema: "system_context",
                table: "system_context_bindings");

            migrationBuilder.DropIndex(
                name: "ix_specimens_encounter_id",
                schema: "diagnostics",
                table: "specimens");

            migrationBuilder.DropIndex(
                name: "ix_specimens_patient_profile_id",
                schema: "diagnostics",
                table: "specimens");

            migrationBuilder.DropIndex(
                name: "ix_specimens_service_request_id",
                schema: "diagnostics",
                table: "specimens");

            migrationBuilder.DropIndex(
                name: "ix_specialty_chart_templates_tenant_id",
                schema: "chart",
                table: "specialty_chart_templates");

            migrationBuilder.DropIndex(
                name: "ix_social_posts_history_social_post_id",
                schema: "audit",
                table: "social_posts_history");

            migrationBuilder.DropIndex(
                name: "ix_social_history_patient_profile_id",
                schema: "clinical_ext",
                table: "social_history");

            migrationBuilder.DropIndex(
                name: "ix_slot_holds_patient_profile_id",
                schema: "scheduling",
                table: "slot_holds");

            migrationBuilder.DropIndex(
                name: "ix_shipments_history_shipment_id",
                schema: "audit",
                table: "shipments_history");

            migrationBuilder.DropIndex(
                name: "ix_shipments_destination_address_id",
                schema: "tracking",
                table: "shipments");

            migrationBuilder.DropIndex(
                name: "ix_shipments_origin_address_id",
                schema: "tracking",
                table: "shipments");

            migrationBuilder.DropIndex(
                name: "ix_shipments_tenant_id",
                schema: "tracking",
                table: "shipments");

            migrationBuilder.DropIndex(
                name: "ix_shipments_trackable_subject_id",
                schema: "tracking",
                table: "shipments");

            migrationBuilder.DropIndex(
                name: "ix_shipments_tracked_subject_id",
                schema: "tracking",
                table: "shipments");

            migrationBuilder.DropIndex(
                name: "ix_settlement_lines_refund_id",
                schema: "payments",
                table: "settlement_lines");

            migrationBuilder.DropIndex(
                name: "ix_session_journeys_analytics_subject_id",
                schema: "telemetry",
                table: "session_journeys");

            migrationBuilder.DropIndex(
                name: "ix_session_journeys_session_id",
                schema: "telemetry",
                table: "session_journeys");

            migrationBuilder.DropIndex(
                name: "ix_service_reviews_history_service_review_id",
                schema: "audit",
                table: "service_reviews_history");

            migrationBuilder.DropIndex(
                name: "ix_service_reviews_reviewer_patient_profile_id",
                schema: "community",
                table: "service_reviews");

            migrationBuilder.DropIndex(
                name: "ix_service_reviews_target_public_profile_id",
                schema: "community",
                table: "service_reviews");

            migrationBuilder.DropIndex(
                name: "ix_service_reviews_verified_encounter_id",
                schema: "community",
                table: "service_reviews");

            migrationBuilder.DropIndex(
                name: "ix_service_requests_patient_profile_id",
                schema: "clinical",
                table: "service_requests");

            migrationBuilder.DropIndex(
                name: "ix_service_requests_performer_tenant_id",
                schema: "clinical",
                table: "service_requests");

            migrationBuilder.DropIndex(
                name: "ix_service_components_tenant_id",
                schema: "platform_ops",
                table: "service_components");

            migrationBuilder.DropIndex(
                name: "ix_service_catalog_income_account_id",
                schema: "billing",
                table: "service_catalog");

            migrationBuilder.DropIndex(
                name: "ix_service_catalog_practice_id",
                schema: "billing",
                table: "service_catalog");

            migrationBuilder.DropIndex(
                name: "ix_service_catalog_tax_code_id",
                schema: "billing",
                table: "service_catalog");

            migrationBuilder.DropIndex(
                name: "ix_schedule_templates_history_schedule_template_id",
                schema: "audit",
                table: "schedule_templates_history");

            migrationBuilder.DropIndex(
                name: "ix_schedulable_resources_practice_id",
                schema: "scheduling",
                table: "schedulable_resources");

            migrationBuilder.DropIndex(
                name: "ix_schedulable_resources_tenant_id",
                schema: "scheduling",
                table: "schedulable_resources");

            migrationBuilder.DropIndex(
                name: "ix_sales_invoice_id",
                schema: "accounting",
                table: "sales");

            migrationBuilder.DropIndex(
                name: "ix_sales_practice_id",
                schema: "accounting",
                table: "sales");

            migrationBuilder.DropIndex(
                name: "ix_run_artifacts_file_id",
                schema: "qa_lab",
                table: "run_artifacts");

            migrationBuilder.DropIndex(
                name: "ix_run_artifacts_test_case_result_id",
                schema: "qa_lab",
                table: "run_artifacts");

            migrationBuilder.DropIndex(
                name: "ix_roles_tenant_id",
                schema: "authz",
                table: "roles");

            migrationBuilder.DropIndex(
                name: "ix_role_permissions_field_value_set_id",
                schema: "authz",
                table: "role_permissions");

            migrationBuilder.DropIndex(
                name: "ix_review_responses_responder_public_profile_id",
                schema: "community",
                table: "review_responses");

            migrationBuilder.DropIndex(
                name: "ix_restore_test_runs_evidence_file_id",
                schema: "system_ops",
                table: "restore_test_runs");

            migrationBuilder.DropIndex(
                name: "ix_resource_scope_grants_tenant_id",
                schema: "authz",
                table: "resource_scope_grants");

            migrationBuilder.DropIndex(
                name: "ix_report_schedules_history_report_schedule_id",
                schema: "audit",
                table: "report_schedules_history");

            migrationBuilder.DropIndex(
                name: "ix_report_schedules_tenant_id",
                schema: "reporting",
                table: "report_schedules");

            migrationBuilder.DropIndex(
                name: "ix_report_parameters_value_set_id",
                schema: "reporting",
                table: "report_parameters");

            migrationBuilder.DropIndex(
                name: "ix_report_executions_output_file_id",
                schema: "reporting",
                table: "report_executions");

            migrationBuilder.DropIndex(
                name: "ix_report_executions_tenant_id",
                schema: "reporting",
                table: "report_executions");

            migrationBuilder.DropIndex(
                name: "ix_report_definitions_history_report_definition_id",
                schema: "audit",
                table: "report_definitions_history");

            migrationBuilder.DropIndex(
                name: "ix_report_definitions_required_permission_id",
                schema: "reporting",
                table: "report_definitions");

            migrationBuilder.DropIndex(
                name: "ix_report_definitions_tenant_id",
                schema: "reporting",
                table: "report_definitions");

            migrationBuilder.DropIndex(
                name: "ix_report_data_sources_read_model_definition_id",
                schema: "reporting",
                table: "report_data_sources");

            migrationBuilder.DropIndex(
                name: "ix_report_data_sources_tenant_id",
                schema: "reporting",
                table: "report_data_sources");

            migrationBuilder.DropIndex(
                name: "ix_refunds_journal_transaction_id",
                schema: "payments",
                table: "refunds");

            migrationBuilder.DropIndex(
                name: "ix_refunds_payment_transaction_id",
                schema: "payments",
                table: "refunds");

            migrationBuilder.DropIndex(
                name: "ix_referrals_history_referral_id",
                schema: "audit",
                table: "referrals_history");

            migrationBuilder.DropIndex(
                name: "ix_referrals_patient_profile_id",
                schema: "clinical_ext",
                table: "referrals");

            migrationBuilder.DropIndex(
                name: "ix_referrals_service_request_id",
                schema: "clinical_ext",
                table: "referrals");

            migrationBuilder.DropIndex(
                name: "ix_referrals_source_encounter_id",
                schema: "clinical_ext",
                table: "referrals");

            migrationBuilder.DropIndex(
                name: "ix_referrals_target_tenant_id",
                schema: "clinical_ext",
                table: "referrals");

            migrationBuilder.DropIndex(
                name: "ix_recipient_preferences_tenant_id",
                schema: "messaging",
                table: "recipient_preferences");

            migrationBuilder.DropIndex(
                name: "ix_queued_jobs_tenant_id",
                schema: "messaging",
                table: "queued_jobs");

            migrationBuilder.DropIndex(
                name: "ix_purchases_bill_id",
                schema: "accounting",
                table: "purchases");

            migrationBuilder.DropIndex(
                name: "ix_purchases_practice_id",
                schema: "accounting",
                table: "purchases");

            migrationBuilder.DropIndex(
                name: "ix_purchases_vendor_id",
                schema: "accounting",
                table: "purchases");

            migrationBuilder.DropIndex(
                name: "ix_public_profiles_history_public_profile_id",
                schema: "audit",
                table: "public_profiles_history");

            migrationBuilder.DropIndex(
                name: "ix_public_profiles_avatar_file_id",
                schema: "community",
                table: "public_profiles");

            migrationBuilder.DropIndex(
                name: "ix_public_profiles_cover_file_id",
                schema: "community",
                table: "public_profiles");

            migrationBuilder.DropIndex(
                name: "ix_public_profiles_tenant_id",
                schema: "community",
                table: "public_profiles");

            migrationBuilder.DropIndex(
                name: "ix_provisioning_rules_assign_tenant_id",
                schema: "auth_providers",
                table: "provisioning_rules");

            migrationBuilder.DropIndex(
                name: "ix_provisioning_rules_tenant_id",
                schema: "auth_providers",
                table: "provisioning_rules");

            migrationBuilder.DropIndex(
                name: "ix_provider_tenant_bindings_history_provider_tenant_binding_id",
                schema: "audit",
                table: "provider_tenant_bindings_history");

            migrationBuilder.DropIndex(
                name: "ix_provider_tenant_bindings_tenant_id",
                schema: "auth_providers",
                table: "provider_tenant_bindings");

            migrationBuilder.DropIndex(
                name: "ix_provider_protocol_configs_history_provider_protocol_config_",
                schema: "audit",
                table: "provider_protocol_configs_history");

            migrationBuilder.DropIndex(
                name: "ix_provider_connections_history_provider_connection_id",
                schema: "audit",
                table: "provider_connections_history");

            migrationBuilder.DropIndex(
                name: "ix_provider_connections_tenant_id",
                schema: "integrations",
                table: "provider_connections");

            migrationBuilder.DropIndex(
                name: "ix_provider_channel_configs_history_provider_channel_config_id",
                schema: "audit",
                table: "provider_channel_configs_history");

            migrationBuilder.DropIndex(
                name: "ix_provider_channel_configs_tenant_id",
                schema: "messaging",
                table: "provider_channel_configs");

            migrationBuilder.DropIndex(
                name: "ix_professional_credentials_history_professional_credential_id",
                schema: "audit",
                table: "professional_credentials_history");

            migrationBuilder.DropIndex(
                name: "ix_professional_credentials_file_id",
                schema: "profiles",
                table: "professional_credentials");

            migrationBuilder.DropIndex(
                name: "ix_professional_credentials_issuing_authority_tenant_id",
                schema: "profiles",
                table: "professional_credentials");

            migrationBuilder.DropIndex(
                name: "ix_procedures_patient_profile_id",
                schema: "clinical",
                table: "procedures");

            migrationBuilder.DropIndex(
                name: "ix_prior_authorization_requests_medication_request_id",
                schema: "insurance",
                table: "prior_authorization_requests");

            migrationBuilder.DropIndex(
                name: "ix_prior_authorization_requests_service_request_id",
                schema: "insurance",
                table: "prior_authorization_requests");

            migrationBuilder.DropIndex(
                name: "ix_prior_authorization_items_diagnostic_study_offering_id",
                schema: "insurance",
                table: "prior_authorization_items");

            migrationBuilder.DropIndex(
                name: "ix_prior_authorization_items_pharmacy_product_id",
                schema: "insurance",
                table: "prior_authorization_items");

            migrationBuilder.DropIndex(
                name: "ix_prior_authorization_determinations_supporting_file_id",
                schema: "insurance",
                table: "prior_authorization_determinations");

            migrationBuilder.DropIndex(
                name: "ix_practitioner_schedules_care_space_id",
                schema: "clinical_ext",
                table: "practitioner_schedules");

            migrationBuilder.DropIndex(
                name: "ix_practitioner_schedules_practice_id",
                schema: "clinical_ext",
                table: "practitioner_schedules");

            migrationBuilder.DropIndex(
                name: "ix_practitioner_role_assignments_history_practitioner_role_ass",
                schema: "audit",
                table: "practitioner_role_assignments_history");

            migrationBuilder.DropIndex(
                name: "ix_practitioner_role_assignments_clinical_unit_id",
                schema: "practice",
                table: "practitioner_role_assignments");

            migrationBuilder.DropIndex(
                name: "ix_practitioner_role_assignments_practice_site_id",
                schema: "practice",
                table: "practitioner_role_assignments");

            migrationBuilder.DropIndex(
                name: "ix_practitioner_delegate_assignments_practitioner_role_assignm",
                table: "practitioner_delegate_assignments");

            migrationBuilder.DropIndex(
                name: "ix_practices_history_practice_id",
                schema: "audit",
                table: "practices_history");

            migrationBuilder.DropIndex(
                name: "ix_practices_tenant_id",
                schema: "practice",
                table: "practices");

            migrationBuilder.DropIndex(
                name: "ix_practice_sites_history_practice_site_id",
                schema: "audit",
                table: "practice_sites_history");

            migrationBuilder.DropIndex(
                name: "ix_practice_sites_address_id",
                schema: "practice",
                table: "practice_sites");

            migrationBuilder.DropIndex(
                name: "ix_practice_sites_branch_id",
                schema: "practice",
                table: "practice_sites");

            migrationBuilder.DropIndex(
                name: "ix_practice_sites_managing_tenant_id",
                schema: "practice",
                table: "practice_sites");

            migrationBuilder.DropIndex(
                name: "ix_practice_accreditations_evidence_file_id",
                schema: "practice",
                table: "practice_accreditations");

            migrationBuilder.DropIndex(
                name: "ix_practice_accreditations_issuer_tenant_id",
                schema: "practice",
                table: "practice_accreditations");

            migrationBuilder.DropIndex(
                name: "ix_practice_accreditations_practice_site_id",
                schema: "practice",
                table: "practice_accreditations");

            migrationBuilder.DropIndex(
                name: "ix_post_media_file_id",
                schema: "community",
                table: "post_media");

            migrationBuilder.DropIndex(
                name: "ix_post_comments_author_public_profile_id",
                schema: "community",
                table: "post_comments");

            migrationBuilder.DropIndex(
                name: "ix_positions_history_position_id",
                schema: "audit",
                table: "positions_history");

            migrationBuilder.DropIndex(
                name: "ix_positions_tenant_id",
                schema: "erp",
                table: "positions");

            migrationBuilder.DropIndex(
                name: "ix_portal_view_bindings_required_permission_id",
                schema: "read_models",
                table: "portal_view_bindings");

            migrationBuilder.DropIndex(
                name: "ix_portal_surfaces_audience_role_value_set_id",
                schema: "read_models",
                table: "portal_surfaces");

            migrationBuilder.DropIndex(
                name: "ix_pharmacy_suppliers_pharmacy_id",
                schema: "pharmacy",
                table: "pharmacy_suppliers");

            migrationBuilder.DropIndex(
                name: "ix_pharmacy_suppliers_supplier_tenant_id",
                schema: "pharmacy",
                table: "pharmacy_suppliers");

            migrationBuilder.DropIndex(
                name: "ix_pharmacy_sites_practice_site_id",
                schema: "pharmacy",
                table: "pharmacy_sites");

            migrationBuilder.DropIndex(
                name: "ix_pharmacy_purchase_orders_pharmacy_id",
                schema: "pharmacy",
                table: "pharmacy_purchase_orders");

            migrationBuilder.DropIndex(
                name: "ix_pharmacy_purchase_orders_pharmacy_site_id",
                schema: "pharmacy",
                table: "pharmacy_purchase_orders");

            migrationBuilder.DropIndex(
                name: "ix_pharmacy_purchase_order_lines_pharmacy_product_id",
                schema: "pharmacy",
                table: "pharmacy_purchase_order_lines");

            migrationBuilder.DropIndex(
                name: "ix_pharmacy_products_manufacturer_tenant_id",
                schema: "pharmacy",
                table: "pharmacy_products");

            migrationBuilder.DropIndex(
                name: "ix_pharmacy_product_prices_history_pharmacy_product_price_id",
                schema: "audit",
                table: "pharmacy_product_prices_history");

            migrationBuilder.DropIndex(
                name: "ix_pharmacy_product_identifiers_assigning_authority_tenant_id",
                schema: "pharmacy",
                table: "pharmacy_product_identifiers");

            migrationBuilder.DropIndex(
                name: "ix_pharmacy_price_lists_insurer_tenant_id",
                schema: "pharmacy",
                table: "pharmacy_price_lists");

            migrationBuilder.DropIndex(
                name: "ix_pharmacy_price_lists_pharmacy_site_id",
                schema: "pharmacy",
                table: "pharmacy_price_lists");

            migrationBuilder.DropIndex(
                name: "ix_pharmacy_licenses_evidence_file_id",
                schema: "pharmacy",
                table: "pharmacy_licenses");

            migrationBuilder.DropIndex(
                name: "ix_pharmacy_licenses_issuing_authority_tenant_id",
                schema: "pharmacy",
                table: "pharmacy_licenses");

            migrationBuilder.DropIndex(
                name: "ix_pharmacy_licenses_pharmacy_site_id",
                schema: "pharmacy",
                table: "pharmacy_licenses");

            migrationBuilder.DropIndex(
                name: "ix_pharmacy_inventory_sync_items_pharmacy_product_id",
                schema: "pharmacy",
                table: "pharmacy_inventory_sync_items");

            migrationBuilder.DropIndex(
                name: "ix_pharmacy_inventory_sync_batches_pharmacy_integration_connec",
                schema: "pharmacy",
                table: "pharmacy_inventory_sync_batches");

            migrationBuilder.DropIndex(
                name: "ix_pharmacy_inventory_access_log_pharmacy_id",
                schema: "audit",
                table: "pharmacy_inventory_access_log");

            migrationBuilder.DropIndex(
                name: "ix_pharmacy_integration_connections_pharmacy_site_id",
                schema: "pharmacy",
                table: "pharmacy_integration_connections");

            migrationBuilder.DropIndex(
                name: "ix_pharmacy_goods_receipts_pharmacy_site_id",
                schema: "pharmacy",
                table: "pharmacy_goods_receipts");

            migrationBuilder.DropIndex(
                name: "ix_pharmacy_goods_receipts_source_document_file_id",
                schema: "pharmacy",
                table: "pharmacy_goods_receipts");

            migrationBuilder.DropIndex(
                name: "ix_pharmacy_goods_receipt_lines_inventory_location_id",
                schema: "pharmacy",
                table: "pharmacy_goods_receipt_lines");

            migrationBuilder.DropIndex(
                name: "ix_pharmacy_goods_receipt_lines_inventory_lot_id",
                schema: "pharmacy",
                table: "pharmacy_goods_receipt_lines");

            migrationBuilder.DropIndex(
                name: "ix_pharmacy_goods_receipt_lines_ledger_entry_id",
                schema: "pharmacy",
                table: "pharmacy_goods_receipt_lines");

            migrationBuilder.DropIndex(
                name: "ix_pharmacy_goods_receipt_lines_pharmacy_product_id",
                schema: "pharmacy",
                table: "pharmacy_goods_receipt_lines");

            migrationBuilder.DropIndex(
                name: "ix_pharmacy_goods_receipt_lines_pharmacy_purchase_order_line_id",
                schema: "pharmacy",
                table: "pharmacy_goods_receipt_lines");

            migrationBuilder.DropIndex(
                name: "ix_pharmacies_public_profile_id",
                schema: "pharmacy",
                table: "pharmacies");

            migrationBuilder.DropIndex(
                name: "ix_pharmacies_tenant_id",
                schema: "pharmacy",
                table: "pharmacies");

            migrationBuilder.DropIndex(
                name: "ix_performance_reviews_employee_id",
                schema: "erp",
                table: "performance_reviews");

            migrationBuilder.DropIndex(
                name: "ix_performance_reviews_reviewer_employee_id",
                schema: "erp",
                table: "performance_reviews");

            migrationBuilder.DropIndex(
                name: "ix_payouts_history_payout_id",
                schema: "audit",
                table: "payouts_history");

            migrationBuilder.DropIndex(
                name: "ix_payouts_journal_transaction_id",
                schema: "payments",
                table: "payouts");

            migrationBuilder.DropIndex(
                name: "ix_payouts_practice_id",
                schema: "payments",
                table: "payouts");

            migrationBuilder.DropIndex(
                name: "ix_payouts_tenant_id",
                schema: "payments",
                table: "payouts");

            migrationBuilder.DropIndex(
                name: "ix_payments_received_patient_profile_id",
                schema: "billing",
                table: "payments_received");

            migrationBuilder.DropIndex(
                name: "ix_payments_received_practice_id",
                schema: "billing",
                table: "payments_received");

            migrationBuilder.DropIndex(
                name: "ix_payments_made_practice_id",
                schema: "billing",
                table: "payments_made");

            migrationBuilder.DropIndex(
                name: "ix_payments_made_vendor_id",
                schema: "billing",
                table: "payments_made");

            migrationBuilder.DropIndex(
                name: "ix_payment_webhook_events_gateway_connection_id",
                schema: "payments",
                table: "payment_webhook_events");

            migrationBuilder.DropIndex(
                name: "ix_payment_transactions_history_payment_transaction_id",
                schema: "audit",
                table: "payment_transactions_history");

            migrationBuilder.DropIndex(
                name: "ix_payment_transactions_journal_transaction_id",
                schema: "payments",
                table: "payment_transactions");

            migrationBuilder.DropIndex(
                name: "ix_payment_methods_history_payment_method_id",
                schema: "audit",
                table: "payment_methods_history");

            migrationBuilder.DropIndex(
                name: "ix_payment_methods_billing_address_id",
                schema: "payments",
                table: "payment_methods");

            migrationBuilder.DropIndex(
                name: "ix_payment_methods_tenant_id",
                schema: "payments",
                table: "payment_methods");

            migrationBuilder.DropIndex(
                name: "ix_payment_intents_history_payment_intent_id",
                schema: "audit",
                table: "payment_intents_history");

            migrationBuilder.DropIndex(
                name: "ix_payment_intents_practice_id",
                schema: "payments",
                table: "payment_intents");

            migrationBuilder.DropIndex(
                name: "ix_payment_intents_tenant_id",
                schema: "payments",
                table: "payment_intents");

            migrationBuilder.DropIndex(
                name: "ix_payment_gateways_external_provider_id",
                schema: "payments",
                table: "payment_gateways");

            migrationBuilder.DropIndex(
                name: "ix_payment_disputes_evidence_file_id",
                schema: "payments",
                table: "payment_disputes");

            migrationBuilder.DropIndex(
                name: "ix_patient_statements_patient_profile_id",
                schema: "billing",
                table: "patient_statements");

            migrationBuilder.DropIndex(
                name: "ix_patient_statements_practice_id",
                schema: "billing",
                table: "patient_statements");

            migrationBuilder.DropIndex(
                name: "ix_patient_profiles_history_patient_profile_id",
                schema: "audit",
                table: "patient_profiles_history");

            migrationBuilder.DropIndex(
                name: "ix_patient_portal_proxies_related_person_id",
                schema: "profiles",
                table: "patient_portal_proxies");

            migrationBuilder.DropIndex(
                name: "ix_patient_portal_proxies_scope_value_set_id",
                schema: "profiles",
                table: "patient_portal_proxies");

            migrationBuilder.DropIndex(
                name: "ix_patient_merge_events_merged_patient_profile_id",
                schema: "profiles",
                table: "patient_merge_events");

            migrationBuilder.DropIndex(
                name: "ix_patient_merge_events_surviving_patient_profile_id",
                schema: "profiles",
                table: "patient_merge_events");

            migrationBuilder.DropIndex(
                name: "ix_patient_identity_links_history_patient_identity_link_id",
                schema: "audit",
                table: "patient_identity_links_history");

            migrationBuilder.DropIndex(
                name: "ix_patient_identity_links_source_tenant_id",
                schema: "profiles",
                table: "patient_identity_links");

            migrationBuilder.DropIndex(
                name: "ix_patient_explanations_of_benefit_claim_adjudication_version_",
                schema: "insurance",
                table: "patient_explanations_of_benefit");

            migrationBuilder.DropIndex(
                name: "ix_patient_explanations_of_benefit_document_record_id",
                schema: "insurance",
                table: "patient_explanations_of_benefit");

            migrationBuilder.DropIndex(
                name: "ix_patient_explanations_of_benefit_patient_profile_id",
                schema: "insurance",
                table: "patient_explanations_of_benefit");

            migrationBuilder.DropIndex(
                name: "ix_patient_coverages_employer_group_id",
                schema: "insurance",
                table: "patient_coverages");

            migrationBuilder.DropIndex(
                name: "ix_patient_coverages_insurance_broker_id",
                schema: "insurance",
                table: "patient_coverages");

            migrationBuilder.DropIndex(
                name: "ix_patient_coverages_patient_profile_id",
                schema: "insurance",
                table: "patient_coverages");

            migrationBuilder.DropIndex(
                name: "ix_patient_content_access_log_patient_profile_id",
                schema: "audit",
                table: "patient_content_access_log");

            migrationBuilder.DropIndex(
                name: "ix_outbox_messages_tenant_id",
                schema: "messaging",
                table: "outbox_messages");

            migrationBuilder.DropIndex(
                name: "ix_outbound_messages_history_outbound_message_id",
                schema: "audit",
                table: "outbound_messages_history");

            migrationBuilder.DropIndex(
                name: "ix_organization_user_assignments_care_space_id",
                table: "organization_user_assignments");

            migrationBuilder.DropIndex(
                name: "ix_organization_user_assignments_clinical_unit_id",
                table: "organization_user_assignments");

            migrationBuilder.DropIndex(
                name: "ix_organization_user_assignments_diagnostic_unit_id",
                table: "organization_user_assignments");

            migrationBuilder.DropIndex(
                name: "ix_organization_user_assignments_pharmacy_id",
                table: "organization_user_assignments");

            migrationBuilder.DropIndex(
                name: "ix_organization_user_assignments_practice_id",
                table: "organization_user_assignments");

            migrationBuilder.DropIndex(
                name: "ix_organization_user_assignments_practice_site_id",
                table: "organization_user_assignments");

            migrationBuilder.DropIndex(
                name: "ix_organization_user_assignments_tenant_membership_id",
                table: "organization_user_assignments");

            migrationBuilder.DropIndex(
                name: "ix_organization_data_boundaries_allowed_purpose_value_set_id",
                schema: "organization_extensions",
                table: "organization_data_boundaries");

            migrationBuilder.DropIndex(
                name: "ix_organization_data_boundaries_data_controller_tenant_id",
                schema: "organization_extensions",
                table: "organization_data_boundaries");

            migrationBuilder.DropIndex(
                name: "ix_organization_data_boundaries_data_processor_tenant_id",
                schema: "organization_extensions",
                table: "organization_data_boundaries");

            migrationBuilder.DropIndex(
                name: "ix_organization_data_boundaries_tenant_id",
                schema: "organization_extensions",
                table: "organization_data_boundaries");

            migrationBuilder.DropIndex(
                name: "ix_organization_affiliations_history_organization_affiliation_",
                schema: "audit",
                table: "organization_affiliations_history");

            migrationBuilder.DropIndex(
                name: "ix_organization_affiliations_healthcare_service_id",
                schema: "organization_extensions",
                table: "organization_affiliations");

            migrationBuilder.DropIndex(
                name: "ix_organization_affiliations_host_practice_site_id",
                schema: "organization_extensions",
                table: "organization_affiliations");

            migrationBuilder.DropIndex(
                name: "ix_organization_affiliations_participating_tenant_id",
                schema: "organization_extensions",
                table: "organization_affiliations");

            migrationBuilder.DropIndex(
                name: "ix_organization_affiliations_primary_tenant_id",
                schema: "organization_extensions",
                table: "organization_affiliations");

            migrationBuilder.DropIndex(
                name: "ix_order_sets_history_order_set_id",
                schema: "audit",
                table: "order_sets_history");

            migrationBuilder.DropIndex(
                name: "ix_order_sets_tenant_id",
                schema: "clinical_ext",
                table: "order_sets");

            migrationBuilder.DropIndex(
                name: "ix_observations_patient_profile_id",
                schema: "clinical",
                table: "observations");

            migrationBuilder.DropIndex(
                name: "ix_observations_source_device_id",
                schema: "clinical",
                table: "observations");

            migrationBuilder.DropIndex(
                name: "ix_observation_specimens_observation_id",
                schema: "diagnostics",
                table: "observation_specimens");

            migrationBuilder.DropIndex(
                name: "ix_notifications_tenant_id",
                schema: "clinical_ext",
                table: "notifications");

            migrationBuilder.DropIndex(
                name: "ix_notification_requests_consent_id",
                schema: "messaging",
                table: "notification_requests");

            migrationBuilder.DropIndex(
                name: "ix_notification_requests_domain_event_id",
                schema: "messaging",
                table: "notification_requests");

            migrationBuilder.DropIndex(
                name: "ix_notification_requests_tenant_id",
                schema: "messaging",
                table: "notification_requests");

            migrationBuilder.DropIndex(
                name: "ix_note_release_events_patient_profile_id",
                schema: "chart",
                table: "note_release_events");

            migrationBuilder.DropIndex(
                name: "ix_network_provider_memberships_diagnostic_unit_id",
                schema: "insurance",
                table: "network_provider_memberships");

            migrationBuilder.DropIndex(
                name: "ix_network_provider_memberships_hospital_id",
                schema: "insurance",
                table: "network_provider_memberships");

            migrationBuilder.DropIndex(
                name: "ix_network_provider_memberships_pharmacy_id",
                schema: "insurance",
                table: "network_provider_memberships");

            migrationBuilder.DropIndex(
                name: "ix_network_provider_memberships_practice_id",
                schema: "insurance",
                table: "network_provider_memberships");

            migrationBuilder.DropIndex(
                name: "ix_network_provider_memberships_practitioner_role_assignment_id",
                schema: "insurance",
                table: "network_provider_memberships");

            migrationBuilder.DropIndex(
                name: "ix_milestone_definitions_tenant_id",
                schema: "tracking",
                table: "milestone_definitions");

            migrationBuilder.DropIndex(
                name: "ix_messaging_providers_external_provider_id",
                schema: "messaging",
                table: "messaging_providers");

            migrationBuilder.DropIndex(
                name: "ix_message_templates_history_message_template_id",
                schema: "audit",
                table: "message_templates_history");

            migrationBuilder.DropIndex(
                name: "ix_message_templates_tenant_id",
                schema: "messaging",
                table: "message_templates");

            migrationBuilder.DropIndex(
                name: "ix_message_retries_history_message_retry_id",
                schema: "audit",
                table: "message_retries_history");

            migrationBuilder.DropIndex(
                name: "ix_medication_requests_history_medication_request_id",
                schema: "audit",
                table: "medication_requests_history");

            migrationBuilder.DropIndex(
                name: "ix_medication_requests_patient_profile_id",
                schema: "clinical",
                table: "medication_requests");

            migrationBuilder.DropIndex(
                name: "ix_medication_records_patient_profile_id",
                schema: "clinical",
                table: "medication_records");

            migrationBuilder.DropIndex(
                name: "ix_medication_dispensations_inventory_reservation_id",
                schema: "pharmacy",
                table: "medication_dispensations");

            migrationBuilder.DropIndex(
                name: "ix_medication_dispensations_medication_request_id",
                schema: "pharmacy",
                table: "medication_dispensations");

            migrationBuilder.DropIndex(
                name: "ix_medication_dispensations_patient_profile_id",
                schema: "pharmacy",
                table: "medication_dispensations");

            migrationBuilder.DropIndex(
                name: "ix_medication_dispensations_pharmacy_id",
                schema: "pharmacy",
                table: "medication_dispensations");

            migrationBuilder.DropIndex(
                name: "ix_medication_dispensations_pharmacy_site_id",
                schema: "pharmacy",
                table: "medication_dispensations");

            migrationBuilder.DropIndex(
                name: "ix_medication_dispensation_lines_inventory_lot_id",
                schema: "pharmacy",
                table: "medication_dispensation_lines");

            migrationBuilder.DropIndex(
                name: "ix_medication_dispensation_lines_inventory_serial_id",
                schema: "pharmacy",
                table: "medication_dispensation_lines");

            migrationBuilder.DropIndex(
                name: "ix_medication_dispensation_lines_ledger_entry_id",
                schema: "pharmacy",
                table: "medication_dispensation_lines");

            migrationBuilder.DropIndex(
                name: "ix_medication_dispensation_lines_pharmacy_product_id",
                schema: "pharmacy",
                table: "medication_dispensation_lines");

            migrationBuilder.DropIndex(
                name: "ix_media_annotations_imaging_instance_id",
                schema: "diagnostics",
                table: "media_annotations");

            migrationBuilder.DropIndex(
                name: "ix_location_pings_device_id",
                schema: "geo",
                table: "location_pings");

            migrationBuilder.DropIndex(
                name: "ix_liabilities_history_liability_id",
                schema: "audit",
                table: "liabilities_history");

            migrationBuilder.DropIndex(
                name: "ix_liabilities_account_id",
                schema: "accounting",
                table: "liabilities");

            migrationBuilder.DropIndex(
                name: "ix_liabilities_practice_id",
                schema: "accounting",
                table: "liabilities");

            migrationBuilder.DropIndex(
                name: "ix_legal_holds_tenant_id",
                schema: "system_ops",
                table: "legal_holds");

            migrationBuilder.DropIndex(
                name: "ix_jurisdiction_authorizations_history_jurisdiction_authorizat",
                schema: "audit",
                table: "jurisdiction_authorizations_history");

            migrationBuilder.DropIndex(
                name: "ix_journal_transactions_history_journal_transaction_id",
                schema: "audit",
                table: "journal_transactions_history");

            migrationBuilder.DropIndex(
                name: "ix_journal_transactions_practice_id",
                schema: "accounting",
                table: "journal_transactions");

            migrationBuilder.DropIndex(
                name: "ix_invoices_history_invoice_id",
                schema: "audit",
                table: "invoices_history");

            migrationBuilder.DropIndex(
                name: "ix_invoices_encounter_id",
                schema: "billing",
                table: "invoices");

            migrationBuilder.DropIndex(
                name: "ix_invoices_patient_profile_id",
                schema: "billing",
                table: "invoices");

            migrationBuilder.DropIndex(
                name: "ix_invoices_practice_id",
                schema: "billing",
                table: "invoices");

            migrationBuilder.DropIndex(
                name: "ix_invoice_lines_cost_center_id",
                schema: "billing",
                table: "invoice_lines");

            migrationBuilder.DropIndex(
                name: "ix_invoice_lines_income_account_id",
                schema: "billing",
                table: "invoice_lines");

            migrationBuilder.DropIndex(
                name: "ix_invoice_lines_tax_code_id",
                schema: "billing",
                table: "invoice_lines");

            migrationBuilder.DropIndex(
                name: "ix_inventory_stock_positions_pharmacy_product_id",
                schema: "pharmacy",
                table: "inventory_stock_positions");

            migrationBuilder.DropIndex(
                name: "ix_inventory_serials_current_inventory_location_id",
                schema: "pharmacy",
                table: "inventory_serials");

            migrationBuilder.DropIndex(
                name: "ix_inventory_reservations_medication_request_id",
                schema: "pharmacy",
                table: "inventory_reservations");

            migrationBuilder.DropIndex(
                name: "ix_inventory_reservations_patient_profile_id",
                schema: "pharmacy",
                table: "inventory_reservations");

            migrationBuilder.DropIndex(
                name: "ix_inventory_reservations_pharmacy_id",
                schema: "pharmacy",
                table: "inventory_reservations");

            migrationBuilder.DropIndex(
                name: "ix_inventory_reservations_pharmacy_site_id",
                schema: "pharmacy",
                table: "inventory_reservations");

            migrationBuilder.DropIndex(
                name: "ix_inventory_reservation_lines_inventory_location_id",
                schema: "pharmacy",
                table: "inventory_reservation_lines");

            migrationBuilder.DropIndex(
                name: "ix_inventory_reservation_lines_inventory_lot_id",
                schema: "pharmacy",
                table: "inventory_reservation_lines");

            migrationBuilder.DropIndex(
                name: "ix_inventory_reservation_lines_pharmacy_product_id",
                schema: "pharmacy",
                table: "inventory_reservation_lines");

            migrationBuilder.DropIndex(
                name: "ix_inventory_recall_holds_pharmacy_product_id",
                schema: "pharmacy",
                table: "inventory_recall_holds");

            migrationBuilder.DropIndex(
                name: "ix_inventory_recall_holds_source_authority_tenant_id",
                schema: "pharmacy",
                table: "inventory_recall_holds");

            migrationBuilder.DropIndex(
                name: "ix_inventory_lots_pharmacy_product_id",
                schema: "pharmacy",
                table: "inventory_lots");

            migrationBuilder.DropIndex(
                name: "ix_inventory_locations_pharmacy_site_id",
                schema: "pharmacy",
                table: "inventory_locations");

            migrationBuilder.DropIndex(
                name: "ix_inventory_ledger_entries_inventory_location_id",
                schema: "pharmacy",
                table: "inventory_ledger_entries");

            migrationBuilder.DropIndex(
                name: "ix_inventory_ledger_entries_inventory_lot_id",
                schema: "pharmacy",
                table: "inventory_ledger_entries");

            migrationBuilder.DropIndex(
                name: "ix_inventory_ledger_entries_inventory_serial_id",
                schema: "pharmacy",
                table: "inventory_ledger_entries");

            migrationBuilder.DropIndex(
                name: "ix_inventory_ledger_entries_pharmacy_id",
                schema: "pharmacy",
                table: "inventory_ledger_entries");

            migrationBuilder.DropIndex(
                name: "ix_inventory_ledger_entries_pharmacy_product_id",
                schema: "pharmacy",
                table: "inventory_ledger_entries");

            migrationBuilder.DropIndex(
                name: "ix_inventory_ledger_entries_pharmacy_site_id",
                schema: "pharmacy",
                table: "inventory_ledger_entries");

            migrationBuilder.DropIndex(
                name: "ix_inventory_items_practice_id",
                schema: "clinical_ext",
                table: "inventory_items");

            migrationBuilder.DropIndex(
                name: "ix_inventory_count_sessions_inventory_location_id",
                schema: "pharmacy",
                table: "inventory_count_sessions");

            migrationBuilder.DropIndex(
                name: "ix_inventory_count_sessions_pharmacy_site_id",
                schema: "pharmacy",
                table: "inventory_count_sessions");

            migrationBuilder.DropIndex(
                name: "ix_inventory_count_lines_adjustment_ledger_entry_id",
                schema: "pharmacy",
                table: "inventory_count_lines");

            migrationBuilder.DropIndex(
                name: "ix_inventory_count_lines_inventory_lot_id",
                schema: "pharmacy",
                table: "inventory_count_lines");

            migrationBuilder.DropIndex(
                name: "ix_inventory_count_lines_pharmacy_product_id",
                schema: "pharmacy",
                table: "inventory_count_lines");

            migrationBuilder.DropIndex(
                name: "ix_integration_field_mappings_concept_map_id",
                schema: "integrations",
                table: "integration_field_mappings");

            migrationBuilder.DropIndex(
                name: "ix_integration_exchange_records_payload_file_id",
                schema: "integrations",
                table: "integration_exchange_records");

            migrationBuilder.DropIndex(
                name: "ix_integration_endpoints_history_integration_endpoint_id",
                schema: "audit",
                table: "integration_endpoints_history");

            migrationBuilder.DropIndex(
                name: "ix_integration_contracts_allowed_purpose_value_set_id",
                schema: "integrations",
                table: "integration_contracts");

            migrationBuilder.DropIndex(
                name: "ix_integration_contracts_external_provider_id",
                schema: "integrations",
                table: "integration_contracts");

            migrationBuilder.DropIndex(
                name: "ix_integration_contract_versions_openapi_file_id",
                schema: "integrations",
                table: "integration_contract_versions");

            migrationBuilder.DropIndex(
                name: "ix_integration_contract_versions_request_schema_file_id",
                schema: "integrations",
                table: "integration_contract_versions");

            migrationBuilder.DropIndex(
                name: "ix_integration_contract_versions_response_schema_file_id",
                schema: "integrations",
                table: "integration_contract_versions");

            migrationBuilder.DropIndex(
                name: "ix_insurance_reconciliation_batches_insurance_carrier_id",
                schema: "insurance",
                table: "insurance_reconciliation_batches");

            migrationBuilder.DropIndex(
                name: "ix_insurance_plans_policy_document_file_id",
                schema: "insurance",
                table: "insurance_plans");

            migrationBuilder.DropIndex(
                name: "ix_insurance_decision_access_log_insurance_carrier_id",
                schema: "audit",
                table: "insurance_decision_access_log");

            migrationBuilder.DropIndex(
                name: "ix_insurance_decision_access_log_patient_profile_id",
                schema: "audit",
                table: "insurance_decision_access_log");

            migrationBuilder.DropIndex(
                name: "ix_insurance_claims_encounter_id1",
                schema: "insurance",
                table: "insurance_claims");

            migrationBuilder.DropIndex(
                name: "ix_insurance_claims_prior_authorization_request_id",
                schema: "insurance",
                table: "insurance_claims");

            migrationBuilder.DropIndex(
                name: "ix_insurance_claims_encounter_id",
                schema: "billing",
                table: "insurance_claims");

            migrationBuilder.DropIndex(
                name: "ix_insurance_claims_insurer_tenant_id",
                schema: "billing",
                table: "insurance_claims");

            migrationBuilder.DropIndex(
                name: "ix_insurance_claims_invoice_id",
                schema: "billing",
                table: "insurance_claims");

            migrationBuilder.DropIndex(
                name: "ix_insurance_claims_patient_profile_id",
                schema: "billing",
                table: "insurance_claims");

            migrationBuilder.DropIndex(
                name: "ix_insurance_claims_practice_id",
                schema: "billing",
                table: "insurance_claims");

            migrationBuilder.DropIndex(
                name: "ix_insurance_claim_lines_diagnostic_study_offering_id",
                schema: "insurance",
                table: "insurance_claim_lines");

            migrationBuilder.DropIndex(
                name: "ix_insurance_claim_lines_medication_dispensation_line_id",
                schema: "insurance",
                table: "insurance_claim_lines");

            migrationBuilder.DropIndex(
                name: "ix_insurance_carriers_public_profile_id",
                schema: "insurance",
                table: "insurance_carriers");

            migrationBuilder.DropIndex(
                name: "ix_insurance_carriers_tenant_id",
                schema: "insurance",
                table: "insurance_carriers");

            migrationBuilder.DropIndex(
                name: "ix_insurance_brokers_public_profile_id",
                schema: "insurance",
                table: "insurance_brokers");

            migrationBuilder.DropIndex(
                name: "ix_insurance_brokers_tenant_id",
                schema: "insurance",
                table: "insurance_brokers");

            migrationBuilder.DropIndex(
                name: "ix_infrastructure_items_asset_id",
                schema: "accounting",
                table: "infrastructure_items");

            migrationBuilder.DropIndex(
                name: "ix_infrastructure_items_branch_id",
                schema: "accounting",
                table: "infrastructure_items");

            migrationBuilder.DropIndex(
                name: "ix_infrastructure_items_practice_id",
                schema: "accounting",
                table: "infrastructure_items");

            migrationBuilder.DropIndex(
                name: "ix_inbound_messages_history_inbound_message_id",
                schema: "audit",
                table: "inbound_messages_history");

            migrationBuilder.DropIndex(
                name: "ix_immunizations_patient_profile_id",
                schema: "clinical",
                table: "immunizations");

            migrationBuilder.DropIndex(
                name: "ix_immunization_schedules_tenant_id",
                schema: "clinical_ext",
                table: "immunization_schedules");

            migrationBuilder.DropIndex(
                name: "ix_imaging_studies_history_imaging_study_id",
                schema: "audit",
                table: "imaging_studies_history");

            migrationBuilder.DropIndex(
                name: "ix_imaging_studies_diagnostic_report_id",
                schema: "diagnostics",
                table: "imaging_studies");

            migrationBuilder.DropIndex(
                name: "ix_imaging_studies_encounter_id",
                schema: "diagnostics",
                table: "imaging_studies");

            migrationBuilder.DropIndex(
                name: "ix_imaging_studies_modality_value_set_id",
                schema: "diagnostics",
                table: "imaging_studies");

            migrationBuilder.DropIndex(
                name: "ix_imaging_studies_patient_profile_id",
                schema: "diagnostics",
                table: "imaging_studies");

            migrationBuilder.DropIndex(
                name: "ix_imaging_studies_service_request_id",
                schema: "diagnostics",
                table: "imaging_studies");

            migrationBuilder.DropIndex(
                name: "ix_imaging_endpoints_tenant_id",
                schema: "diagnostics",
                table: "imaging_endpoints");

            migrationBuilder.DropIndex(
                name: "ix_identity_verification_attempts_identity_authority_endpoint_",
                schema: "identity_assurance",
                table: "identity_verification_attempts");

            migrationBuilder.DropIndex(
                name: "ix_identity_verification_access_log_data_disclosed_value_set_id",
                schema: "audit",
                table: "identity_verification_access_log");

            migrationBuilder.DropIndex(
                name: "ix_identity_providers_history_identity_provider_id",
                schema: "audit",
                table: "identity_providers_history");

            migrationBuilder.DropIndex(
                name: "ix_identity_providers_logo_file_id",
                schema: "auth_providers",
                table: "identity_providers");

            migrationBuilder.DropIndex(
                name: "ix_identity_providers_tenant_id",
                schema: "auth_providers",
                table: "identity_providers");

            migrationBuilder.DropIndex(
                name: "ix_identity_evidence_records_collected_under_consent_id",
                schema: "identity_assurance",
                table: "identity_evidence_records");

            migrationBuilder.DropIndex(
                name: "ix_identity_evidence_records_evidence_file_id",
                schema: "identity_assurance",
                table: "identity_evidence_records");

            migrationBuilder.DropIndex(
                name: "ix_identity_authority_endpoints_integration_endpoint_id",
                schema: "identity_assurance",
                table: "identity_authority_endpoints");

            migrationBuilder.DropIndex(
                name: "ix_identity_authorities_tenant_id",
                schema: "identity_assurance",
                table: "identity_authorities");

            migrationBuilder.DropIndex(
                name: "ix_identity_assertions_issuer_identity_authority_id",
                schema: "identity_assurance",
                table: "identity_assertions");

            migrationBuilder.DropIndex(
                name: "ix_identifiers_assigner_tenant_id",
                schema: "common",
                table: "identifiers");

            migrationBuilder.DropIndex(
                name: "ix_hospitals_practice_id",
                schema: "organization_extensions",
                table: "hospitals");

            migrationBuilder.DropIndex(
                name: "ix_hospitals_primary_practice_site_id",
                schema: "organization_extensions",
                table: "hospitals");

            migrationBuilder.DropIndex(
                name: "ix_hospitals_public_profile_id",
                schema: "organization_extensions",
                table: "hospitals");

            migrationBuilder.DropIndex(
                name: "ix_hospitals_tenant_id",
                schema: "organization_extensions",
                table: "hospitals");

            migrationBuilder.DropIndex(
                name: "ix_hospital_service_lines_clinical_unit_id",
                schema: "organization_extensions",
                table: "hospital_service_lines");

            migrationBuilder.DropIndex(
                name: "ix_hospital_service_lines_healthcare_service_id",
                schema: "organization_extensions",
                table: "hospital_service_lines");

            migrationBuilder.DropIndex(
                name: "ix_healthcare_services_clinical_unit_id",
                schema: "practice",
                table: "healthcare_services");

            migrationBuilder.DropIndex(
                name: "ix_healthcare_services_practice_site_id",
                schema: "practice",
                table: "healthcare_services");

            migrationBuilder.DropIndex(
                name: "ix_health_practitioner_profiles_history_health_practitioner_pr",
                schema: "audit",
                table: "health_practitioner_profiles_history");

            migrationBuilder.DropIndex(
                name: "ix_health_practitioner_profiles_photo_file_id",
                schema: "profiles",
                table: "health_practitioner_profiles");

            migrationBuilder.DropIndex(
                name: "ix_health_incidents_tenant_id",
                schema: "platform_ops",
                table: "health_incidents");

            migrationBuilder.DropIndex(
                name: "ix_health_checks_tenant_id",
                schema: "platform_ops",
                table: "health_checks");

            migrationBuilder.DropIndex(
                name: "ix_geofences_tenant_id",
                schema: "geo",
                table: "geofences");

            migrationBuilder.DropIndex(
                name: "ix_geofence_events_location_ping_id",
                schema: "geo",
                table: "geofence_events");

            migrationBuilder.DropIndex(
                name: "ix_gateway_settlements_journal_transaction_id",
                schema: "payments",
                table: "gateway_settlements");

            migrationBuilder.DropIndex(
                name: "ix_gateway_connections_practice_id",
                schema: "payments",
                table: "gateway_connections");

            migrationBuilder.DropIndex(
                name: "ix_gateway_connections_tenant_id",
                schema: "payments",
                table: "gateway_connections");

            migrationBuilder.DropIndex(
                name: "ix_funnel_steps_funnel_definition_id",
                schema: "telemetry",
                table: "funnel_steps");

            migrationBuilder.DropIndex(
                name: "ix_fiscal_years_practice_id",
                schema: "accounting",
                table: "fiscal_years");

            migrationBuilder.DropIndex(
                name: "ix_financial_kpi_snapshots_fiscal_period_id",
                schema: "billing",
                table: "financial_kpi_snapshots");

            migrationBuilder.DropIndex(
                name: "ix_financial_kpi_snapshots_practice_id",
                schema: "billing",
                table: "financial_kpi_snapshots");

            migrationBuilder.DropIndex(
                name: "ix_files_tenant_id",
                schema: "common",
                table: "files");

            migrationBuilder.DropIndex(
                name: "ix_file_derivatives_derivative_file_version_id",
                schema: "common",
                table: "file_derivatives");

            migrationBuilder.DropIndex(
                name: "ix_file_derivatives_source_file_version_id",
                schema: "common",
                table: "file_derivatives");

            migrationBuilder.DropIndex(
                name: "ix_field_values_file_id",
                schema: "forms",
                table: "field_values");

            migrationBuilder.DropIndex(
                name: "ix_field_value_provenance_field_value_id",
                schema: "forms",
                table: "field_value_provenance");

            migrationBuilder.DropIndex(
                name: "ix_field_value_access_rules_purpose_of_use_value_set_id",
                schema: "forms",
                table: "field_value_access_rules");

            migrationBuilder.DropIndex(
                name: "ix_field_value_access_rules_read_role_value_set_id",
                schema: "forms",
                table: "field_value_access_rules");

            migrationBuilder.DropIndex(
                name: "ix_field_value_access_rules_write_role_value_set_id",
                schema: "forms",
                table: "field_value_access_rules");

            migrationBuilder.DropIndex(
                name: "ix_field_definition_sets_owner_tenant_id",
                schema: "forms",
                table: "field_definition_sets");

            migrationBuilder.DropIndex(
                name: "ix_field_assignments_branch_id",
                schema: "forms",
                table: "field_assignments");

            migrationBuilder.DropIndex(
                name: "ix_field_assignments_read_role_value_set_id",
                schema: "forms",
                table: "field_assignments");

            migrationBuilder.DropIndex(
                name: "ix_field_assignments_tenant_id",
                schema: "forms",
                table: "field_assignments");

            migrationBuilder.DropIndex(
                name: "ix_field_assignments_write_role_value_set_id",
                schema: "forms",
                table: "field_assignments");

            migrationBuilder.DropIndex(
                name: "ix_federated_login_attempts_tenant_id",
                schema: "auth_providers",
                table: "federated_login_attempts");

            migrationBuilder.DropIndex(
                name: "ix_federated_identities_history_federated_identity_id",
                schema: "audit",
                table: "federated_identities_history");

            migrationBuilder.DropIndex(
                name: "ix_family_member_history_patient_profile_id",
                schema: "clinical_ext",
                table: "family_member_history");

            migrationBuilder.DropIndex(
                name: "ix_facility_licenses_evidence_file_id",
                schema: "organization_extensions",
                table: "facility_licenses");

            migrationBuilder.DropIndex(
                name: "ix_facility_licenses_issuing_authority_tenant_id",
                schema: "organization_extensions",
                table: "facility_licenses");

            migrationBuilder.DropIndex(
                name: "ix_facility_licenses_practice_site_id",
                schema: "organization_extensions",
                table: "facility_licenses");

            migrationBuilder.DropIndex(
                name: "ix_facility_licenses_tenant_id",
                schema: "organization_extensions",
                table: "facility_licenses");

            migrationBuilder.DropIndex(
                name: "ix_extension_target_policies_tenant_id",
                schema: "forms",
                table: "extension_target_policies");

            migrationBuilder.DropIndex(
                name: "ix_event_subscriptions_history_event_subscription_id",
                schema: "audit",
                table: "event_subscriptions_history");

            migrationBuilder.DropIndex(
                name: "ix_event_subscriptions_tenant_id",
                schema: "messaging",
                table: "event_subscriptions");

            migrationBuilder.DropIndex(
                name: "ix_entity_registry_retention_policy_id",
                schema: "system_ops",
                table: "entity_registry");

            migrationBuilder.DropIndex(
                name: "ix_entity_registry_write_policy_id",
                schema: "system_ops",
                table: "entity_registry");

            migrationBuilder.DropIndex(
                name: "ix_encounters_branch_id",
                schema: "clinical",
                table: "encounters");

            migrationBuilder.DropIndex(
                name: "ix_encounters_patient_profile_id",
                schema: "clinical",
                table: "encounters");

            migrationBuilder.DropIndex(
                name: "ix_encounters_tenant_id",
                schema: "clinical",
                table: "encounters");

            migrationBuilder.DropIndex(
                name: "ix_encounter_participants_practitioner_role_assignment_id",
                schema: "clinical",
                table: "encounter_participants");

            migrationBuilder.DropIndex(
                name: "ix_encounter_locations_care_space_id",
                schema: "clinical",
                table: "encounter_locations");

            migrationBuilder.DropIndex(
                name: "ix_encounter_locations_clinical_unit_id",
                schema: "clinical",
                table: "encounter_locations");

            migrationBuilder.DropIndex(
                name: "ix_encounter_locations_practice_site_id",
                schema: "clinical",
                table: "encounter_locations");

            migrationBuilder.DropIndex(
                name: "ix_employment_records_history_employment_record_id",
                schema: "audit",
                table: "employment_records_history");

            migrationBuilder.DropIndex(
                name: "ix_employment_records_employee_id",
                schema: "erp",
                table: "employment_records");

            migrationBuilder.DropIndex(
                name: "ix_employment_records_manager_employee_id",
                schema: "erp",
                table: "employment_records");

            migrationBuilder.DropIndex(
                name: "ix_employment_records_tenant_id",
                schema: "erp",
                table: "employment_records");

            migrationBuilder.DropIndex(
                name: "ix_employer_groups_tenant_id",
                schema: "insurance",
                table: "employer_groups");

            migrationBuilder.DropIndex(
                name: "ix_employees_practice_id",
                schema: "accounting",
                table: "employees");

            migrationBuilder.DropIndex(
                name: "ix_employee_payments_fiscal_period_id",
                schema: "accounting",
                table: "employee_payments");

            migrationBuilder.DropIndex(
                name: "ix_employee_assignments_branch_id",
                schema: "erp",
                table: "employee_assignments");

            migrationBuilder.DropIndex(
                name: "ix_employee_assignments_department_id",
                schema: "erp",
                table: "employee_assignments");

            migrationBuilder.DropIndex(
                name: "ix_employee_assignments_practice_id",
                schema: "erp",
                table: "employee_assignments");

            migrationBuilder.DropIndex(
                name: "ix_dynamic_field_definitions_unit_value_set_id",
                schema: "forms",
                table: "dynamic_field_definitions");

            migrationBuilder.DropIndex(
                name: "ix_dynamic_field_definitions_value_set_id",
                schema: "forms",
                table: "dynamic_field_definitions");

            migrationBuilder.DropIndex(
                name: "ix_dynamic_enum_versions_value_set_version_id",
                schema: "system_context",
                table: "dynamic_enum_versions");

            migrationBuilder.DropIndex(
                name: "ix_dynamic_enum_definitions_tenant_id",
                schema: "system_context",
                table: "dynamic_enum_definitions");

            migrationBuilder.DropIndex(
                name: "ix_dynamic_enum_definitions_value_set_id",
                schema: "system_context",
                table: "dynamic_enum_definitions");

            migrationBuilder.DropIndex(
                name: "ix_dsar_requests_result_file_id",
                schema: "audit",
                table: "dsar_requests");

            migrationBuilder.DropIndex(
                name: "ix_draft_records_tenant_id",
                schema: "system_ops",
                table: "draft_records");

            migrationBuilder.DropIndex(
                name: "ix_domain_events_tenant_id",
                schema: "messaging",
                table: "domain_events");

            migrationBuilder.DropIndex(
                name: "ix_document_records_history_document_record_id",
                schema: "audit",
                table: "document_records_history");

            migrationBuilder.DropIndex(
                name: "ix_document_records_encounter_id",
                schema: "chart",
                table: "document_records");

            migrationBuilder.DropIndex(
                name: "ix_document_records_patient_profile_id",
                schema: "chart",
                table: "document_records");

            migrationBuilder.DropIndex(
                name: "ix_document_records_tenant_id",
                schema: "chart",
                table: "document_records");

            migrationBuilder.DropIndex(
                name: "ix_document_record_files_file_id",
                schema: "chart",
                table: "document_record_files");

            migrationBuilder.DropIndex(
                name: "ix_diagnostic_units_practice_id",
                schema: "organization_extensions",
                table: "diagnostic_units");

            migrationBuilder.DropIndex(
                name: "ix_diagnostic_units_primary_practice_site_id",
                schema: "organization_extensions",
                table: "diagnostic_units");

            migrationBuilder.DropIndex(
                name: "ix_diagnostic_units_public_profile_id",
                schema: "organization_extensions",
                table: "diagnostic_units");

            migrationBuilder.DropIndex(
                name: "ix_diagnostic_units_tenant_id",
                schema: "organization_extensions",
                table: "diagnostic_units");

            migrationBuilder.DropIndex(
                name: "ix_diagnostic_unit_sites_practice_site_id",
                schema: "organization_extensions",
                table: "diagnostic_unit_sites");

            migrationBuilder.DropIndex(
                name: "ix_diagnostic_unit_practitioner_assignments_diagnostic_unit_si",
                schema: "organization_extensions",
                table: "diagnostic_unit_practitioner_assignments");

            migrationBuilder.DropIndex(
                name: "ix_diagnostic_unit_practitioner_assignments_practitioner_role_",
                schema: "organization_extensions",
                table: "diagnostic_unit_practitioner_assignments");

            migrationBuilder.DropIndex(
                name: "ix_diagnostic_unit_accreditations_diagnostic_unit_site_id",
                schema: "organization_extensions",
                table: "diagnostic_unit_accreditations");

            migrationBuilder.DropIndex(
                name: "ix_diagnostic_unit_accreditations_evidence_file_id",
                schema: "organization_extensions",
                table: "diagnostic_unit_accreditations");

            migrationBuilder.DropIndex(
                name: "ix_diagnostic_unit_accreditations_issuer_tenant_id",
                schema: "organization_extensions",
                table: "diagnostic_unit_accreditations");

            migrationBuilder.DropIndex(
                name: "ix_diagnostic_study_prices_history_diagnostic_study_price_id",
                schema: "audit",
                table: "diagnostic_study_prices_history");

            migrationBuilder.DropIndex(
                name: "ix_diagnostic_study_offerings_diagnostic_unit_site_id",
                schema: "organization_extensions",
                table: "diagnostic_study_offerings");

            migrationBuilder.DropIndex(
                name: "ix_diagnostic_reports_history_diagnostic_report_id",
                schema: "audit",
                table: "diagnostic_reports_history");

            migrationBuilder.DropIndex(
                name: "ix_diagnostic_reports_encounter_id",
                schema: "clinical",
                table: "diagnostic_reports");

            migrationBuilder.DropIndex(
                name: "ix_diagnostic_reports_patient_profile_id",
                schema: "clinical",
                table: "diagnostic_reports");

            migrationBuilder.DropIndex(
                name: "ix_diagnostic_report_versions_diagnostic_report_id",
                schema: "diagnostics",
                table: "diagnostic_report_versions");

            migrationBuilder.DropIndex(
                name: "ix_diagnostic_report_versions_performer_tenant_id",
                schema: "diagnostics",
                table: "diagnostic_report_versions");

            migrationBuilder.DropIndex(
                name: "ix_diagnostic_report_results_observation_id",
                schema: "diagnostics",
                table: "diagnostic_report_results");

            migrationBuilder.DropIndex(
                name: "ix_diagnostic_report_files_file_id",
                schema: "diagnostics",
                table: "diagnostic_report_files");

            migrationBuilder.DropIndex(
                name: "ix_diagnostic_release_events_imaging_study_id",
                schema: "diagnostics",
                table: "diagnostic_release_events");

            migrationBuilder.DropIndex(
                name: "ix_diagnostic_price_schedules_broker_tenant_id",
                schema: "organization_extensions",
                table: "diagnostic_price_schedules");

            migrationBuilder.DropIndex(
                name: "ix_diagnostic_price_schedules_diagnostic_unit_site_id",
                schema: "organization_extensions",
                table: "diagnostic_price_schedules");

            migrationBuilder.DropIndex(
                name: "ix_diagnostic_price_schedules_insurer_tenant_id",
                schema: "organization_extensions",
                table: "diagnostic_price_schedules");

            migrationBuilder.DropIndex(
                name: "ix_deployments_rollback_of_deployment_id",
                schema: "platform_ops",
                table: "deployments");

            migrationBuilder.DropIndex(
                name: "ix_deployments_tenant_id",
                schema: "platform_ops",
                table: "deployments");

            migrationBuilder.DropIndex(
                name: "ix_departments_history_department_id",
                schema: "audit",
                table: "departments_history");

            migrationBuilder.DropIndex(
                name: "ix_departments_cost_center_id",
                schema: "erp",
                table: "departments");

            migrationBuilder.DropIndex(
                name: "ix_departments_manager_employee_id",
                schema: "erp",
                table: "departments");

            migrationBuilder.DropIndex(
                name: "ix_departments_tenant_id",
                schema: "erp",
                table: "departments");

            migrationBuilder.DropIndex(
                name: "ix_delivery_proofs_photo_file_id",
                schema: "tracking",
                table: "delivery_proofs");

            migrationBuilder.DropIndex(
                name: "ix_delivery_proofs_signature_file_id",
                schema: "tracking",
                table: "delivery_proofs");

            migrationBuilder.DropIndex(
                name: "ix_delegated_permission_sets_tenant_id",
                table: "delegated_permission_sets");

            migrationBuilder.DropIndex(
                name: "ix_delegated_permission_set_items_permission_id",
                table: "delegated_permission_set_items");

            migrationBuilder.DropIndex(
                name: "ix_delegated_access_grants_encounter_id",
                table: "delegated_access_grants");

            migrationBuilder.DropIndex(
                name: "ix_delegated_access_grants_patient_profile_id",
                table: "delegated_access_grants");

            migrationBuilder.DropIndex(
                name: "ix_delegated_access_audit_log_patient_profile_id",
                schema: "audit",
                table: "delegated_access_audit_log");

            migrationBuilder.DropIndex(
                name: "ix_delegated_access_approval_requests_encounter_id",
                table: "delegated_access_approval_requests");

            migrationBuilder.DropIndex(
                name: "ix_delegated_access_approval_requests_patient_profile_id",
                table: "delegated_access_approval_requests");

            migrationBuilder.DropIndex(
                name: "ix_delegated_access_approval_requests_requested_permission_id",
                table: "delegated_access_approval_requests");

            migrationBuilder.DropIndex(
                name: "ix_data_residency_policies_allowed_processing_region_value_set",
                schema: "system_ops",
                table: "data_residency_policies");

            migrationBuilder.DropIndex(
                name: "ix_data_residency_policies_allowed_storage_region_value_set_id",
                schema: "system_ops",
                table: "data_residency_policies");

            migrationBuilder.DropIndex(
                name: "ix_data_residency_policies_data_classification_id",
                schema: "system_ops",
                table: "data_residency_policies");

            migrationBuilder.DropIndex(
                name: "ix_data_access_log_patient_profile_id",
                schema: "audit",
                table: "data_access_log");

            migrationBuilder.DropIndex(
                name: "ix_data_access_log_tenant_id",
                schema: "audit",
                table: "data_access_log");

            migrationBuilder.DropIndex(
                name: "ix_dashboards_required_permission_id",
                schema: "reporting",
                table: "dashboards");

            migrationBuilder.DropIndex(
                name: "ix_dashboards_tenant_id",
                schema: "reporting",
                table: "dashboards");

            migrationBuilder.DropIndex(
                name: "ix_custom_audiences_history_custom_audience_id",
                schema: "audit",
                table: "custom_audiences_history");

            migrationBuilder.DropIndex(
                name: "ix_cross_border_transfer_events_recipient_tenant_id",
                schema: "system_ops",
                table: "cross_border_transfer_events");

            migrationBuilder.DropIndex(
                name: "ix_cross_border_transfer_events_tenant_id",
                schema: "system_ops",
                table: "cross_border_transfer_events");

            migrationBuilder.DropIndex(
                name: "ix_creative_assets_file_id",
                schema: "ads",
                table: "creative_assets");

            migrationBuilder.DropIndex(
                name: "ix_coverage_eligibility_requests_purpose_value_set_id",
                schema: "insurance",
                table: "coverage_eligibility_requests");

            migrationBuilder.DropIndex(
                name: "ix_coverage_dependents_dependent_patient_profile_id",
                schema: "insurance",
                table: "coverage_dependents");

            migrationBuilder.DropIndex(
                name: "ix_cost_centers_parent_cost_center_id",
                schema: "accounting",
                table: "cost_centers");

            migrationBuilder.DropIndex(
                name: "ix_cost_centers_practice_id",
                schema: "accounting",
                table: "cost_centers");

            migrationBuilder.DropIndex(
                name: "ix_cost_center_maps_practice_id",
                schema: "accounting",
                table: "cost_center_maps");

            migrationBuilder.DropIndex(
                name: "ix_coordination_of_benefits_patient_profile_id",
                schema: "insurance",
                table: "coordination_of_benefits");

            migrationBuilder.DropIndex(
                name: "ix_coordination_of_benefits_primary_patient_coverage_id",
                schema: "insurance",
                table: "coordination_of_benefits");

            migrationBuilder.DropIndex(
                name: "ix_coordination_of_benefits_secondary_patient_coverage_id",
                schema: "insurance",
                table: "coordination_of_benefits");

            migrationBuilder.DropIndex(
                name: "ix_coordination_of_benefits_tertiary_patient_coverage_id",
                schema: "insurance",
                table: "coordination_of_benefits");

            migrationBuilder.DropIndex(
                name: "ix_conversion_events_analytics_subject_id",
                schema: "telemetry",
                table: "conversion_events");

            migrationBuilder.DropIndex(
                name: "ix_contracts_history_contract_id",
                schema: "audit",
                table: "contracts_history");

            migrationBuilder.DropIndex(
                name: "ix_contracts_tenant_id",
                schema: "erp",
                table: "contracts");

            migrationBuilder.DropIndex(
                name: "ix_contract_line_items_account_id",
                schema: "erp",
                table: "contract_line_items");

            migrationBuilder.DropIndex(
                name: "ix_contract_documents_file_id",
                schema: "erp",
                table: "contract_documents");

            migrationBuilder.DropIndex(
                name: "ix_context_source_observations_raw_payload_file_id",
                schema: "health_context",
                table: "context_source_observations");

            migrationBuilder.DropIndex(
                name: "ix_context_agents_owner_tenant_id",
                schema: "health_context",
                table: "context_agents");

            migrationBuilder.DropIndex(
                name: "ix_consents_history_consent_id",
                schema: "audit",
                table: "consents_history");

            migrationBuilder.DropIndex(
                name: "ix_consents_document_file_id",
                schema: "consent",
                table: "consents");

            migrationBuilder.DropIndex(
                name: "ix_consents_patient_profile_id",
                schema: "consent",
                table: "consents");

            migrationBuilder.DropIndex(
                name: "ix_consents_tenant_id",
                schema: "consent",
                table: "consents");

            migrationBuilder.DropIndex(
                name: "ix_consent_provisions_actor_tenant_id",
                schema: "consent",
                table: "consent_provisions");

            migrationBuilder.DropIndex(
                name: "ix_conditions_history_condition_id",
                schema: "audit",
                table: "conditions_history");

            migrationBuilder.DropIndex(
                name: "ix_conditions_patient_profile_id",
                schema: "clinical",
                table: "conditions");

            migrationBuilder.DropIndex(
                name: "ix_clinical_units_history_clinical_unit_id",
                schema: "audit",
                table: "clinical_units_history");

            migrationBuilder.DropIndex(
                name: "ix_clinical_note_headers_history_clinical_note_header_id",
                schema: "audit",
                table: "clinical_note_headers_history");

            migrationBuilder.DropIndex(
                name: "ix_clinical_note_headers_encounter_id",
                schema: "chart",
                table: "clinical_note_headers");

            migrationBuilder.DropIndex(
                name: "ix_clinical_note_headers_patient_profile_id",
                schema: "chart",
                table: "clinical_note_headers");

            migrationBuilder.DropIndex(
                name: "ix_clinical_media_device_id",
                schema: "diagnostics",
                table: "clinical_media");

            migrationBuilder.DropIndex(
                name: "ix_clinical_media_diagnostic_report_id",
                schema: "diagnostics",
                table: "clinical_media");

            migrationBuilder.DropIndex(
                name: "ix_clinical_media_encounter_id",
                schema: "diagnostics",
                table: "clinical_media");

            migrationBuilder.DropIndex(
                name: "ix_clinical_media_file_id",
                schema: "diagnostics",
                table: "clinical_media");

            migrationBuilder.DropIndex(
                name: "ix_clinical_media_patient_profile_id",
                schema: "diagnostics",
                table: "clinical_media");

            migrationBuilder.DropIndex(
                name: "ix_clinical_alerts_history_clinical_alert_id",
                schema: "audit",
                table: "clinical_alerts_history");

            migrationBuilder.DropIndex(
                name: "ix_clinical_alerts_encounter_id",
                schema: "clinical_ext",
                table: "clinical_alerts");

            migrationBuilder.DropIndex(
                name: "ix_clinical_alerts_patient_profile_id",
                schema: "clinical_ext",
                table: "clinical_alerts");

            migrationBuilder.DropIndex(
                name: "ix_clinical_access_grants_branch_id",
                schema: "authz",
                table: "clinical_access_grants");

            migrationBuilder.DropIndex(
                name: "ix_clinical_access_grants_consent_id",
                schema: "authz",
                table: "clinical_access_grants");

            migrationBuilder.DropIndex(
                name: "ix_clinical_access_grants_encounter_id",
                schema: "authz",
                table: "clinical_access_grants");

            migrationBuilder.DropIndex(
                name: "ix_clinical_access_grants_patient_profile_id",
                schema: "authz",
                table: "clinical_access_grants");

            migrationBuilder.DropIndex(
                name: "ix_clinical_access_grants_tenant_id",
                schema: "authz",
                table: "clinical_access_grants");

            migrationBuilder.DropIndex(
                name: "ix_client_contexts_analytics_subject_id",
                schema: "telemetry",
                table: "client_contexts");

            migrationBuilder.DropIndex(
                name: "ix_client_contexts_session_id",
                schema: "telemetry",
                table: "client_contexts");

            migrationBuilder.DropIndex(
                name: "ix_client_contexts_session_journey_id",
                schema: "telemetry",
                table: "client_contexts");

            migrationBuilder.DropIndex(
                name: "ix_claim_disputes_claim_adjudication_version_id",
                schema: "insurance",
                table: "claim_disputes");

            migrationBuilder.DropIndex(
                name: "ix_claim_disputes_supporting_evidence_file_id",
                schema: "insurance",
                table: "claim_disputes");

            migrationBuilder.DropIndex(
                name: "ix_chart_template_assignments_practice_id",
                schema: "chart",
                table: "chart_template_assignments");

            migrationBuilder.DropIndex(
                name: "ix_cds_rules_history_cds_rule_id",
                schema: "audit",
                table: "cds_rules_history");

            migrationBuilder.DropIndex(
                name: "ix_cds_rules_tenant_id",
                schema: "clinical_ext",
                table: "cds_rules");

            migrationBuilder.DropIndex(
                name: "ix_catalog_import_batches_code_system_version_id",
                schema: "terminology",
                table: "catalog_import_batches");

            migrationBuilder.DropIndex(
                name: "ix_catalog_import_batches_file_id",
                schema: "terminology",
                table: "catalog_import_batches");

            migrationBuilder.DropIndex(
                name: "ix_care_teams_history_care_team_id",
                schema: "audit",
                table: "care_teams_history");

            migrationBuilder.DropIndex(
                name: "ix_care_teams_patient_profile_id",
                schema: "clinical_ext",
                table: "care_teams");

            migrationBuilder.DropIndex(
                name: "ix_care_teams_tenant_id",
                schema: "clinical_ext",
                table: "care_teams");

            migrationBuilder.DropIndex(
                name: "ix_care_team_members_related_person_id",
                schema: "clinical_ext",
                table: "care_team_members");

            migrationBuilder.DropIndex(
                name: "ix_care_spaces_history_care_space_id",
                schema: "audit",
                table: "care_spaces_history");

            migrationBuilder.DropIndex(
                name: "ix_care_plans_history_care_plan_id",
                schema: "audit",
                table: "care_plans_history");

            migrationBuilder.DropIndex(
                name: "ix_care_plans_condition_id",
                schema: "chart",
                table: "care_plans");

            migrationBuilder.DropIndex(
                name: "ix_care_plans_encounter_id",
                schema: "chart",
                table: "care_plans");

            migrationBuilder.DropIndex(
                name: "ix_care_plans_patient_profile_id",
                schema: "chart",
                table: "care_plans");

            migrationBuilder.DropIndex(
                name: "ix_care_gaps_patient_profile_id",
                schema: "clinical_ext",
                table: "care_gaps");

            migrationBuilder.DropIndex(
                name: "ix_care_episodes_patient_profile_id",
                schema: "clinical",
                table: "care_episodes");

            migrationBuilder.DropIndex(
                name: "ix_care_episodes_tenant_id",
                schema: "clinical",
                table: "care_episodes");

            migrationBuilder.DropIndex(
                name: "ix_campaigns_history_campaign_id",
                schema: "audit",
                table: "campaigns_history");

            migrationBuilder.DropIndex(
                name: "ix_business_managers_tenant_id",
                schema: "ads",
                table: "business_managers");

            migrationBuilder.DropIndex(
                name: "ix_budgets_fiscal_year_id",
                schema: "billing",
                table: "budgets");

            migrationBuilder.DropIndex(
                name: "ix_budgets_practice_id",
                schema: "billing",
                table: "budgets");

            migrationBuilder.DropIndex(
                name: "ix_budget_lines_account_id",
                schema: "billing",
                table: "budget_lines");

            migrationBuilder.DropIndex(
                name: "ix_budget_lines_cost_center_id",
                schema: "billing",
                table: "budget_lines");

            migrationBuilder.DropIndex(
                name: "ix_budget_lines_fiscal_period_id",
                schema: "billing",
                table: "budget_lines");

            migrationBuilder.DropIndex(
                name: "ix_broker_clients_employer_group_id",
                schema: "insurance",
                table: "broker_clients");

            migrationBuilder.DropIndex(
                name: "ix_broker_clients_patient_profile_id",
                schema: "insurance",
                table: "broker_clients");

            migrationBuilder.DropIndex(
                name: "ix_broker_carrier_agreements_contract_file_id",
                schema: "insurance",
                table: "broker_carrier_agreements");

            migrationBuilder.DropIndex(
                name: "ix_booking_policies_history_booking_policy_id",
                schema: "audit",
                table: "booking_policies_history");

            migrationBuilder.DropIndex(
                name: "ix_booking_policies_practice_id",
                schema: "scheduling",
                table: "booking_policies");

            migrationBuilder.DropIndex(
                name: "ix_booking_policies_tenant_id",
                schema: "scheduling",
                table: "booking_policies");

            migrationBuilder.DropIndex(
                name: "ix_booking_cancellations_fee_payment_intent_id",
                schema: "scheduling",
                table: "booking_cancellations");

            migrationBuilder.DropIndex(
                name: "ix_bills_history_bill_id",
                schema: "audit",
                table: "bills_history");

            migrationBuilder.DropIndex(
                name: "ix_bills_practice_id",
                schema: "billing",
                table: "bills");

            migrationBuilder.DropIndex(
                name: "ix_bill_lines_cost_center_id",
                schema: "billing",
                table: "bill_lines");

            migrationBuilder.DropIndex(
                name: "ix_bill_lines_expense_account_id",
                schema: "billing",
                table: "bill_lines");

            migrationBuilder.DropIndex(
                name: "ix_backup_policies_tenant_id",
                schema: "system_ops",
                table: "backup_policies");

            migrationBuilder.DropIndex(
                name: "ix_availability_slots_appointment_id",
                schema: "clinical_ext",
                table: "availability_slots");

            migrationBuilder.DropIndex(
                name: "ix_availability_slots_care_space_id",
                schema: "clinical_ext",
                table: "availability_slots");

            migrationBuilder.DropIndex(
                name: "ix_audit_log_branch_id",
                schema: "audit",
                table: "audit_log");

            migrationBuilder.DropIndex(
                name: "ix_audit_log_device_id",
                schema: "audit",
                table: "audit_log");

            migrationBuilder.DropIndex(
                name: "ix_audit_log_tenant_id",
                schema: "audit",
                table: "audit_log");

            migrationBuilder.DropIndex(
                name: "ix_assets_history_asset_id",
                schema: "audit",
                table: "assets_history");

            migrationBuilder.DropIndex(
                name: "ix_assets_account_id",
                schema: "accounting",
                table: "assets");

            migrationBuilder.DropIndex(
                name: "ix_assets_practice_id",
                schema: "accounting",
                table: "assets");

            migrationBuilder.DropIndex(
                name: "ix_asset_depreciations_fiscal_period_id",
                schema: "accounting",
                table: "asset_depreciations");

            migrationBuilder.DropIndex(
                name: "ix_artifacts_file_id",
                schema: "platform_ops",
                table: "artifacts");

            migrationBuilder.DropIndex(
                name: "ix_artifacts_tenant_id",
                schema: "platform_ops",
                table: "artifacts");

            migrationBuilder.DropIndex(
                name: "ix_appointments_branch_id",
                schema: "clinical",
                table: "appointments");

            migrationBuilder.DropIndex(
                name: "ix_appointments_patient_profile_id",
                schema: "clinical",
                table: "appointments");

            migrationBuilder.DropIndex(
                name: "ix_appointments_tenant_id",
                schema: "clinical",
                table: "appointments");

            migrationBuilder.DropIndex(
                name: "ix_appointment_reminders_notification_request_id",
                schema: "scheduling",
                table: "appointment_reminders");

            migrationBuilder.DropIndex(
                name: "ix_appointment_bookings_history_appointment_booking_id",
                schema: "audit",
                table: "appointment_bookings_history");

            migrationBuilder.DropIndex(
                name: "ix_appointment_bookings_booking_policy_id",
                schema: "scheduling",
                table: "appointment_bookings");

            migrationBuilder.DropIndex(
                name: "ix_appointment_bookings_patient_profile_id",
                schema: "scheduling",
                table: "appointment_bookings");

            migrationBuilder.DropIndex(
                name: "ix_appointment_bookings_tenant_id",
                schema: "scheduling",
                table: "appointment_bookings");

            migrationBuilder.DropIndex(
                name: "ix_analytics_subjects_created_from_consent_id",
                schema: "telemetry",
                table: "analytics_subjects");

            migrationBuilder.DropIndex(
                name: "ix_analytics_subjects_patient_profile_id",
                schema: "telemetry",
                table: "analytics_subjects");

            migrationBuilder.DropIndex(
                name: "ix_allergy_intolerances_history_allergy_intolerance_id",
                schema: "audit",
                table: "allergy_intolerances_history");

            migrationBuilder.DropIndex(
                name: "ix_allergy_intolerances_patient_profile_id",
                schema: "clinical",
                table: "allergy_intolerances");

            migrationBuilder.DropIndex(
                name: "ix_ads_history_ad_id",
                schema: "audit",
                table: "ads_history");

            migrationBuilder.DropIndex(
                name: "ix_ad_sets_history_ad_set_id",
                schema: "audit",
                table: "ad_sets_history");

            migrationBuilder.DropIndex(
                name: "ix_ad_partners_tenant_id",
                schema: "ads",
                table: "ad_partners");

            migrationBuilder.DropIndex(
                name: "ix_ad_invoices_payment_intent_id",
                schema: "ads",
                table: "ad_invoices");

            migrationBuilder.DropIndex(
                name: "ix_ad_creatives_history_ad_creative_id",
                schema: "audit",
                table: "ad_creatives_history");

            migrationBuilder.DropIndex(
                name: "ix_ad_creatives_primary_media_file_id",
                schema: "ads",
                table: "ad_creatives");

            migrationBuilder.DropIndex(
                name: "ix_ad_accounts_history_ad_account_id",
                schema: "audit",
                table: "ad_accounts_history");

            migrationBuilder.DropIndex(
                name: "ix_ad_accounts_funding_payment_method_id",
                schema: "ads",
                table: "ad_accounts");

            migrationBuilder.DropIndex(
                name: "ix_accounts_history_account_id",
                schema: "audit",
                table: "accounts_history");

            migrationBuilder.DropIndex(
                name: "ix_accounts_practice_id",
                schema: "accounting",
                table: "accounts");

            migrationBuilder.DropIndex(
                name: "ix_account_groups_practice_id",
                schema: "accounting",
                table: "account_groups");

            migrationBuilder.DropIndex(
                name: "ix_access_policies_tenant_id",
                schema: "authz",
                table: "access_policies");

            migrationBuilder.AlterDatabase()
                .OldAnnotation("Npgsql:PostgresExtension:postgis", ",,");
        }
    }
}

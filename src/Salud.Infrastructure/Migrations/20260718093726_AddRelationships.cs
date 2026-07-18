using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Salud.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddRelationships : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "ix_webhook_subscriptions_provider_id",
                schema: "integrations",
                table: "webhook_subscriptions",
                column: "provider_id");

            migrationBuilder.CreateIndex(
                name: "ix_webhook_delivery_evidence_webhook_subscription_id",
                schema: "integrations",
                table: "webhook_delivery_evidence",
                column: "webhook_subscription_id");

            migrationBuilder.CreateIndex(
                name: "ix_web_vitals_client_context_id",
                schema: "telemetry",
                table: "web_vitals",
                column: "client_context_id");

            migrationBuilder.CreateIndex(
                name: "ix_waitlist_entries_resource_id",
                schema: "scheduling",
                table: "waitlist_entries",
                column: "resource_id");

            migrationBuilder.CreateIndex(
                name: "ix_value_set_versions_value_set_id",
                schema: "terminology",
                table: "value_set_versions",
                column: "value_set_id");

            migrationBuilder.CreateIndex(
                name: "ix_value_set_rules_code_system_id",
                schema: "terminology",
                table: "value_set_rules",
                column: "code_system_id");

            migrationBuilder.CreateIndex(
                name: "ix_value_set_rules_value_set_version_id",
                schema: "terminology",
                table: "value_set_rules",
                column: "value_set_version_id");

            migrationBuilder.CreateIndex(
                name: "ix_value_set_members_concept_id",
                schema: "terminology",
                table: "value_set_members",
                column: "concept_id");

            migrationBuilder.CreateIndex(
                name: "ix_value_set_members_value_set_version_id",
                schema: "terminology",
                table: "value_set_members",
                column: "value_set_version_id");

            migrationBuilder.CreateIndex(
                name: "ix_user_role_assignments_role_id",
                schema: "authz",
                table: "user_role_assignments",
                column: "role_id");

            migrationBuilder.CreateIndex(
                name: "ix_user_permission_grants_permission_id",
                schema: "authz",
                table: "user_permission_grants",
                column: "permission_id");

            migrationBuilder.CreateIndex(
                name: "ix_user_global_roles_user_id",
                schema: "iam",
                table: "user_global_roles",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "ix_user_activity_events_analytics_subject_id",
                schema: "telemetry",
                table: "user_activity_events",
                column: "analytics_subject_id");

            migrationBuilder.CreateIndex(
                name: "ix_user_activity_events_event_schema_definition_id",
                schema: "telemetry",
                table: "user_activity_events",
                column: "event_schema_definition_id");

            migrationBuilder.CreateIndex(
                name: "ix_user_activity_event_properties_user_activity_event_id",
                schema: "telemetry",
                table: "user_activity_event_properties",
                column: "user_activity_event_id");

            migrationBuilder.CreateIndex(
                name: "ix_trips_tracking_session_id",
                schema: "geo",
                table: "trips",
                column: "tracking_session_id");

            migrationBuilder.CreateIndex(
                name: "ix_transaction_files_transaction_id",
                schema: "accounting",
                table: "transaction_files",
                column: "transaction_id");

            migrationBuilder.CreateIndex(
                name: "ix_tracking_sessions_tracked_subject_id",
                schema: "geo",
                table: "tracking_sessions",
                column: "tracked_subject_id");

            migrationBuilder.CreateIndex(
                name: "ix_tracking_pixels_business_manager_id",
                schema: "ads",
                table: "tracking_pixels",
                column: "business_manager_id");

            migrationBuilder.CreateIndex(
                name: "ix_tracking_events_milestone_definition_id",
                schema: "tracking",
                table: "tracking_events",
                column: "milestone_definition_id");

            migrationBuilder.CreateIndex(
                name: "ix_tracking_events_trackable_subject_id",
                schema: "tracking",
                table: "tracking_events",
                column: "trackable_subject_id");

            migrationBuilder.CreateIndex(
                name: "ix_tracking_disclosure_acceptances_tracking_disclosure_version",
                schema: "telemetry",
                table: "tracking_disclosure_acceptances",
                column: "tracking_disclosure_version_id");

            migrationBuilder.CreateIndex(
                name: "ix_tracking_consents_purpose_definition_id",
                schema: "telemetry",
                table: "tracking_consents",
                column: "purpose_definition_id");

            migrationBuilder.CreateIndex(
                name: "ix_time_off_requests_employee_id",
                schema: "erp",
                table: "time_off_requests",
                column: "employee_id");

            migrationBuilder.CreateIndex(
                name: "ix_test_runs_environment_id",
                schema: "qa_lab",
                table: "test_runs",
                column: "environment_id");

            migrationBuilder.CreateIndex(
                name: "ix_test_runs_suite_id",
                schema: "qa_lab",
                table: "test_runs",
                column: "suite_id");

            migrationBuilder.CreateIndex(
                name: "ix_test_fixtures_suite_id",
                schema: "qa_lab",
                table: "test_fixtures",
                column: "suite_id");

            migrationBuilder.CreateIndex(
                name: "ix_test_fixtures_test_case_id",
                schema: "qa_lab",
                table: "test_fixtures",
                column: "test_case_id");

            migrationBuilder.CreateIndex(
                name: "ix_test_cases_suite_id",
                schema: "qa_lab",
                table: "test_cases",
                column: "suite_id");

            migrationBuilder.CreateIndex(
                name: "ix_test_case_results_test_case_id",
                schema: "qa_lab",
                table: "test_case_results",
                column: "test_case_id");

            migrationBuilder.CreateIndex(
                name: "ix_test_case_results_test_run_id",
                schema: "qa_lab",
                table: "test_case_results",
                column: "test_run_id");

            migrationBuilder.CreateIndex(
                name: "ix_test_assertions_test_case_id",
                schema: "qa_lab",
                table: "test_assertions",
                column: "test_case_id");

            migrationBuilder.CreateIndex(
                name: "ix_tenants_parent_tenant_id",
                schema: "directory",
                table: "tenants",
                column: "parent_tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_tenant_residency_bindings_residency_policy_id",
                schema: "system_ops",
                table: "tenant_residency_bindings",
                column: "residency_policy_id");

            migrationBuilder.CreateIndex(
                name: "ix_tenant_memberships_tenant_id",
                schema: "directory",
                table: "tenant_memberships",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_tenant_concept_config_concept_id",
                schema: "terminology",
                table: "tenant_concept_config",
                column: "concept_id");

            migrationBuilder.CreateIndex(
                name: "ix_tenant_catalog_policies_value_set_id",
                schema: "terminology",
                table: "tenant_catalog_policies",
                column: "value_set_id");

            migrationBuilder.CreateIndex(
                name: "ix_targeting_specs_ad_account_id",
                schema: "ads",
                table: "targeting_specs",
                column: "ad_account_id");

            migrationBuilder.CreateIndex(
                name: "ix_system_context_versions_refresh_run_id",
                schema: "system_context",
                table: "system_context_versions",
                column: "refresh_run_id");

            migrationBuilder.CreateIndex(
                name: "ix_system_context_versions_system_context_id",
                schema: "system_context",
                table: "system_context_versions",
                column: "system_context_id");

            migrationBuilder.CreateIndex(
                name: "ix_system_context_refresh_runs_system_context_id",
                schema: "system_context",
                table: "system_context_refresh_runs",
                column: "system_context_id");

            migrationBuilder.CreateIndex(
                name: "ix_system_context_inputs_system_context_version_id",
                schema: "system_context",
                table: "system_context_inputs",
                column: "system_context_version_id");

            migrationBuilder.CreateIndex(
                name: "ix_system_context_bindings_system_context_id",
                schema: "system_context",
                table: "system_context_bindings",
                column: "system_context_id");

            migrationBuilder.CreateIndex(
                name: "ix_specimen_processing_steps_specimen_id",
                schema: "diagnostics",
                table: "specimen_processing_steps",
                column: "specimen_id");

            migrationBuilder.CreateIndex(
                name: "ix_social_posts_author_public_profile_id",
                schema: "community",
                table: "social_posts",
                column: "author_public_profile_id");

            migrationBuilder.CreateIndex(
                name: "ix_slot_holds_bookable_slot_id",
                schema: "scheduling",
                table: "slot_holds",
                column: "bookable_slot_id");

            migrationBuilder.CreateIndex(
                name: "ix_shipments_carrier_id",
                schema: "tracking",
                table: "shipments",
                column: "carrier_id");

            migrationBuilder.CreateIndex(
                name: "ix_shipment_handoffs_shipment_id",
                schema: "tracking",
                table: "shipment_handoffs",
                column: "shipment_id");

            migrationBuilder.CreateIndex(
                name: "ix_settlement_lines_payment_transaction_id",
                schema: "payments",
                table: "settlement_lines",
                column: "payment_transaction_id");

            migrationBuilder.CreateIndex(
                name: "ix_settlement_lines_settlement_id",
                schema: "payments",
                table: "settlement_lines",
                column: "settlement_id");

            migrationBuilder.CreateIndex(
                name: "ix_sessions_device_id",
                schema: "iam",
                table: "sessions",
                column: "device_id");

            migrationBuilder.CreateIndex(
                name: "ix_sessions_user_id",
                schema: "iam",
                table: "sessions",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "ix_service_requests_encounter_id",
                schema: "clinical",
                table: "service_requests",
                column: "encounter_id");

            migrationBuilder.CreateIndex(
                name: "ix_security_events_user_id",
                schema: "iam",
                table: "security_events",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "ix_schedule_templates_booking_policy_id",
                schema: "scheduling",
                table: "schedule_templates",
                column: "booking_policy_id");

            migrationBuilder.CreateIndex(
                name: "ix_schedule_templates_practitioner_schedule_id",
                schema: "scheduling",
                table: "schedule_templates",
                column: "practitioner_schedule_id");

            migrationBuilder.CreateIndex(
                name: "ix_schedule_templates_resource_id",
                schema: "scheduling",
                table: "schedule_templates",
                column: "resource_id");

            migrationBuilder.CreateIndex(
                name: "ix_schedule_rules_schedule_template_id",
                schema: "scheduling",
                table: "schedule_rules",
                column: "schedule_template_id");

            migrationBuilder.CreateIndex(
                name: "ix_sales_transaction_id",
                schema: "accounting",
                table: "sales",
                column: "transaction_id");

            migrationBuilder.CreateIndex(
                name: "ix_run_artifacts_test_run_id",
                schema: "qa_lab",
                table: "run_artifacts",
                column: "test_run_id");

            migrationBuilder.CreateIndex(
                name: "ix_roles_parent_role_id",
                schema: "authz",
                table: "roles",
                column: "parent_role_id");

            migrationBuilder.CreateIndex(
                name: "ix_role_permissions_permission_id",
                schema: "authz",
                table: "role_permissions",
                column: "permission_id");

            migrationBuilder.CreateIndex(
                name: "ix_role_permissions_role_id",
                schema: "authz",
                table: "role_permissions",
                column: "role_id");

            migrationBuilder.CreateIndex(
                name: "ix_review_responses_review_id",
                schema: "community",
                table: "review_responses",
                column: "review_id");

            migrationBuilder.CreateIndex(
                name: "ix_review_dimension_scores_review_id",
                schema: "community",
                table: "review_dimension_scores",
                column: "review_id");

            migrationBuilder.CreateIndex(
                name: "ix_retention_executions_entity_registry_id",
                schema: "system_ops",
                table: "retention_executions",
                column: "entity_registry_id");

            migrationBuilder.CreateIndex(
                name: "ix_retention_executions_retention_policy_id",
                schema: "system_ops",
                table: "retention_executions",
                column: "retention_policy_id");

            migrationBuilder.CreateIndex(
                name: "ix_restore_test_runs_backup_policy_id",
                schema: "system_ops",
                table: "restore_test_runs",
                column: "backup_policy_id");

            migrationBuilder.CreateIndex(
                name: "ix_response_payloads_request_payload_id",
                schema: "qa_lab",
                table: "response_payloads",
                column: "request_payload_id");

            migrationBuilder.CreateIndex(
                name: "ix_response_payloads_test_case_result_id",
                schema: "qa_lab",
                table: "response_payloads",
                column: "test_case_result_id");

            migrationBuilder.CreateIndex(
                name: "ix_resource_scope_grants_permission_id",
                schema: "authz",
                table: "resource_scope_grants",
                column: "permission_id");

            migrationBuilder.CreateIndex(
                name: "ix_request_payloads_test_case_result_id",
                schema: "qa_lab",
                table: "request_payloads",
                column: "test_case_result_id");

            migrationBuilder.CreateIndex(
                name: "ix_report_versions_report_definition_id",
                schema: "reporting",
                table: "report_versions",
                column: "report_definition_id");

            migrationBuilder.CreateIndex(
                name: "ix_report_subscriptions_report_schedule_id",
                schema: "reporting",
                table: "report_subscriptions",
                column: "report_schedule_id");

            migrationBuilder.CreateIndex(
                name: "ix_report_snapshots_report_execution_id",
                schema: "reporting",
                table: "report_snapshots",
                column: "report_execution_id");

            migrationBuilder.CreateIndex(
                name: "ix_report_schedules_report_definition_id",
                schema: "reporting",
                table: "report_schedules",
                column: "report_definition_id");

            migrationBuilder.CreateIndex(
                name: "ix_report_parameters_report_definition_id",
                schema: "reporting",
                table: "report_parameters",
                column: "report_definition_id");

            migrationBuilder.CreateIndex(
                name: "ix_report_executions_report_definition_id",
                schema: "reporting",
                table: "report_executions",
                column: "report_definition_id");

            migrationBuilder.CreateIndex(
                name: "ix_report_executions_report_version_id",
                schema: "reporting",
                table: "report_executions",
                column: "report_version_id");

            migrationBuilder.CreateIndex(
                name: "ix_report_executions_schedule_id",
                schema: "reporting",
                table: "report_executions",
                column: "schedule_id");

            migrationBuilder.CreateIndex(
                name: "ix_report_distributions_report_execution_id",
                schema: "reporting",
                table: "report_distributions",
                column: "report_execution_id");

            migrationBuilder.CreateIndex(
                name: "ix_report_distributions_schedule_id",
                schema: "reporting",
                table: "report_distributions",
                column: "schedule_id");

            migrationBuilder.CreateIndex(
                name: "ix_report_definitions_data_source_id",
                schema: "reporting",
                table: "report_definitions",
                column: "data_source_id");

            migrationBuilder.CreateIndex(
                name: "ix_report_columns_report_definition_id",
                schema: "reporting",
                table: "report_columns",
                column: "report_definition_id");

            migrationBuilder.CreateIndex(
                name: "ix_related_persons_patient_profile_id",
                schema: "profiles",
                table: "related_persons",
                column: "patient_profile_id");

            migrationBuilder.CreateIndex(
                name: "ix_reimbursements_claim_id",
                schema: "billing",
                table: "reimbursements",
                column: "claim_id");

            migrationBuilder.CreateIndex(
                name: "ix_refresh_tokens_session_id",
                schema: "iam",
                table: "refresh_tokens",
                column: "session_id");

            migrationBuilder.CreateIndex(
                name: "ix_recipient_preferences_channel_id",
                schema: "messaging",
                table: "recipient_preferences",
                column: "channel_id");

            migrationBuilder.CreateIndex(
                name: "ix_read_model_refresh_runs_read_model_definition_id",
                schema: "read_models",
                table: "read_model_refresh_runs",
                column: "read_model_definition_id");

            migrationBuilder.CreateIndex(
                name: "ix_read_model_dependencies_read_model_definition_id",
                schema: "read_models",
                table: "read_model_dependencies",
                column: "read_model_definition_id");

            migrationBuilder.CreateIndex(
                name: "ix_queued_jobs_queue_id",
                schema: "messaging",
                table: "queued_jobs",
                column: "queue_id");

            migrationBuilder.CreateIndex(
                name: "ix_purchases_transaction_id",
                schema: "accounting",
                table: "purchases",
                column: "transaction_id");

            migrationBuilder.CreateIndex(
                name: "ix_provisioning_rules_provider_id",
                schema: "auth_providers",
                table: "provisioning_rules",
                column: "provider_id");

            migrationBuilder.CreateIndex(
                name: "ix_provider_tenant_bindings_provider_id",
                schema: "auth_providers",
                table: "provider_tenant_bindings",
                column: "provider_id");

            migrationBuilder.CreateIndex(
                name: "ix_provider_signing_keys_provider_id",
                schema: "auth_providers",
                table: "provider_signing_keys",
                column: "provider_id");

            migrationBuilder.CreateIndex(
                name: "ix_provider_protocol_configs_provider_id",
                schema: "auth_providers",
                table: "provider_protocol_configs",
                column: "provider_id");

            migrationBuilder.CreateIndex(
                name: "ix_provider_networks_insurance_carrier_id",
                schema: "insurance",
                table: "provider_networks",
                column: "insurance_carrier_id");

            migrationBuilder.CreateIndex(
                name: "ix_provider_credentials_connection_id",
                schema: "integrations",
                table: "provider_credentials",
                column: "connection_id");

            migrationBuilder.CreateIndex(
                name: "ix_provider_connections_provider_id",
                schema: "integrations",
                table: "provider_connections",
                column: "provider_id");

            migrationBuilder.CreateIndex(
                name: "ix_provider_channel_configs_channel_id",
                schema: "messaging",
                table: "provider_channel_configs",
                column: "channel_id");

            migrationBuilder.CreateIndex(
                name: "ix_provider_channel_configs_provider_id",
                schema: "messaging",
                table: "provider_channel_configs",
                column: "provider_id");

            migrationBuilder.CreateIndex(
                name: "ix_provider_attribute_mappings_provider_id",
                schema: "auth_providers",
                table: "provider_attribute_mappings",
                column: "provider_id");

            migrationBuilder.CreateIndex(
                name: "ix_profile_follows_followed_public_profile_id",
                schema: "community",
                table: "profile_follows",
                column: "followed_public_profile_id");

            migrationBuilder.CreateIndex(
                name: "ix_professional_credentials_practitioner_profile_id",
                schema: "profiles",
                table: "professional_credentials",
                column: "practitioner_profile_id");

            migrationBuilder.CreateIndex(
                name: "ix_procedures_encounter_id",
                schema: "clinical",
                table: "procedures",
                column: "encounter_id");

            migrationBuilder.CreateIndex(
                name: "ix_prior_authorization_requests_patient_coverage_id",
                schema: "insurance",
                table: "prior_authorization_requests",
                column: "patient_coverage_id");

            migrationBuilder.CreateIndex(
                name: "ix_prior_authorization_items_prior_authorization_request_id",
                schema: "insurance",
                table: "prior_authorization_items",
                column: "prior_authorization_request_id");

            migrationBuilder.CreateIndex(
                name: "ix_prior_authorization_determinations_prior_authorization_item",
                schema: "insurance",
                table: "prior_authorization_determinations",
                column: "prior_authorization_item_id");

            migrationBuilder.CreateIndex(
                name: "ix_prior_authorization_determinations_prior_authorization_requ",
                schema: "insurance",
                table: "prior_authorization_determinations",
                column: "prior_authorization_request_id");

            migrationBuilder.CreateIndex(
                name: "ix_practitioner_support_assignments_practitioner_role_assignme",
                schema: "practice",
                table: "practitioner_support_assignments",
                column: "practitioner_role_assignment_id");

            migrationBuilder.CreateIndex(
                name: "ix_practitioner_specialties_practitioner_profile_id",
                schema: "profiles",
                table: "practitioner_specialties",
                column: "practitioner_profile_id");

            migrationBuilder.CreateIndex(
                name: "ix_practitioner_specialties_supporting_credential_id",
                schema: "profiles",
                table: "practitioner_specialties",
                column: "supporting_credential_id");

            migrationBuilder.CreateIndex(
                name: "ix_practitioner_role_assignments_healthcare_service_id",
                schema: "practice",
                table: "practitioner_role_assignments",
                column: "healthcare_service_id");

            migrationBuilder.CreateIndex(
                name: "ix_practitioner_role_assignments_practice_id",
                schema: "practice",
                table: "practitioner_role_assignments",
                column: "practice_id");

            migrationBuilder.CreateIndex(
                name: "ix_practitioner_languages_practitioner_profile_id",
                schema: "profiles",
                table: "practitioner_languages",
                column: "practitioner_profile_id");

            migrationBuilder.CreateIndex(
                name: "ix_practitioner_delegate_assignments_delegated_permission_set_",
                table: "practitioner_delegate_assignments",
                column: "delegated_permission_set_id");

            migrationBuilder.CreateIndex(
                name: "ix_practice_sites_practice_id",
                schema: "practice",
                table: "practice_sites",
                column: "practice_id");

            migrationBuilder.CreateIndex(
                name: "ix_practice_settings_practice_id",
                schema: "practice",
                table: "practice_settings",
                column: "practice_id");

            migrationBuilder.CreateIndex(
                name: "ix_practice_accreditations_practice_id",
                schema: "practice",
                table: "practice_accreditations",
                column: "practice_id");

            migrationBuilder.CreateIndex(
                name: "ix_post_reactions_post_id",
                schema: "community",
                table: "post_reactions",
                column: "post_id");

            migrationBuilder.CreateIndex(
                name: "ix_post_media_post_id",
                schema: "community",
                table: "post_media",
                column: "post_id");

            migrationBuilder.CreateIndex(
                name: "ix_post_comments_parent_comment_id",
                schema: "community",
                table: "post_comments",
                column: "parent_comment_id");

            migrationBuilder.CreateIndex(
                name: "ix_post_comments_post_id",
                schema: "community",
                table: "post_comments",
                column: "post_id");

            migrationBuilder.CreateIndex(
                name: "ix_positions_department_id",
                schema: "erp",
                table: "positions",
                column: "department_id");

            migrationBuilder.CreateIndex(
                name: "ix_portal_view_bindings_portal_surface_id",
                schema: "read_models",
                table: "portal_view_bindings",
                column: "portal_surface_id");

            migrationBuilder.CreateIndex(
                name: "ix_portal_view_bindings_read_model_definition_id",
                schema: "read_models",
                table: "portal_view_bindings",
                column: "read_model_definition_id");

            migrationBuilder.CreateIndex(
                name: "ix_pixel_events_pixel_id",
                schema: "ads",
                table: "pixel_events",
                column: "pixel_id");

            migrationBuilder.CreateIndex(
                name: "ix_physical_exam_findings_clinical_note_version_id",
                schema: "chart",
                table: "physical_exam_findings",
                column: "clinical_note_version_id");

            migrationBuilder.CreateIndex(
                name: "ix_pharmacy_sites_pharmacy_id",
                schema: "pharmacy",
                table: "pharmacy_sites",
                column: "pharmacy_id");

            migrationBuilder.CreateIndex(
                name: "ix_pharmacy_purchase_orders_pharmacy_supplier_id",
                schema: "pharmacy",
                table: "pharmacy_purchase_orders",
                column: "pharmacy_supplier_id");

            migrationBuilder.CreateIndex(
                name: "ix_pharmacy_purchase_order_lines_pharmacy_purchase_order_id",
                schema: "pharmacy",
                table: "pharmacy_purchase_order_lines",
                column: "pharmacy_purchase_order_id");

            migrationBuilder.CreateIndex(
                name: "ix_pharmacy_products_pharmacy_id",
                schema: "pharmacy",
                table: "pharmacy_products",
                column: "pharmacy_id");

            migrationBuilder.CreateIndex(
                name: "ix_pharmacy_product_prices_pharmacy_price_list_id",
                schema: "pharmacy",
                table: "pharmacy_product_prices",
                column: "pharmacy_price_list_id");

            migrationBuilder.CreateIndex(
                name: "ix_pharmacy_product_prices_pharmacy_product_id",
                schema: "pharmacy",
                table: "pharmacy_product_prices",
                column: "pharmacy_product_id");

            migrationBuilder.CreateIndex(
                name: "ix_pharmacy_product_identifiers_pharmacy_product_id",
                schema: "pharmacy",
                table: "pharmacy_product_identifiers",
                column: "pharmacy_product_id");

            migrationBuilder.CreateIndex(
                name: "ix_pharmacy_price_lists_pharmacy_id",
                schema: "pharmacy",
                table: "pharmacy_price_lists",
                column: "pharmacy_id");

            migrationBuilder.CreateIndex(
                name: "ix_pharmacy_licenses_pharmacy_id",
                schema: "pharmacy",
                table: "pharmacy_licenses",
                column: "pharmacy_id");

            migrationBuilder.CreateIndex(
                name: "ix_pharmacy_inventory_sync_items_pharmacy_inventory_sync_batch",
                schema: "pharmacy",
                table: "pharmacy_inventory_sync_items",
                column: "pharmacy_inventory_sync_batch_id");

            migrationBuilder.CreateIndex(
                name: "ix_pharmacy_integration_connections_pharmacy_id",
                schema: "pharmacy",
                table: "pharmacy_integration_connections",
                column: "pharmacy_id");

            migrationBuilder.CreateIndex(
                name: "ix_pharmacy_goods_receipts_pharmacy_purchase_order_id",
                schema: "pharmacy",
                table: "pharmacy_goods_receipts",
                column: "pharmacy_purchase_order_id");

            migrationBuilder.CreateIndex(
                name: "ix_pharmacy_goods_receipt_lines_pharmacy_goods_receipt_id",
                schema: "pharmacy",
                table: "pharmacy_goods_receipt_lines",
                column: "pharmacy_goods_receipt_id");

            migrationBuilder.CreateIndex(
                name: "ix_pharmacy_external_product_mappings_pharmacy_integration_con",
                schema: "pharmacy",
                table: "pharmacy_external_product_mappings",
                column: "pharmacy_integration_connection_id");

            migrationBuilder.CreateIndex(
                name: "ix_pharmacy_external_product_mappings_pharmacy_product_id",
                schema: "pharmacy",
                table: "pharmacy_external_product_mappings",
                column: "pharmacy_product_id");

            migrationBuilder.CreateIndex(
                name: "ix_permissions_category_id",
                schema: "authz",
                table: "permissions",
                column: "category_id");

            migrationBuilder.CreateIndex(
                name: "ix_payouts_gateway_id",
                schema: "payments",
                table: "payouts",
                column: "gateway_id");

            migrationBuilder.CreateIndex(
                name: "ix_payout_items_payout_id",
                schema: "payments",
                table: "payout_items",
                column: "payout_id");

            migrationBuilder.CreateIndex(
                name: "ix_payments_received_invoice_id",
                schema: "billing",
                table: "payments_received",
                column: "invoice_id");

            migrationBuilder.CreateIndex(
                name: "ix_payments_made_bill_id",
                schema: "billing",
                table: "payments_made",
                column: "bill_id");

            migrationBuilder.CreateIndex(
                name: "ix_payment_webhook_events_gateway_id",
                schema: "payments",
                table: "payment_webhook_events",
                column: "gateway_id");

            migrationBuilder.CreateIndex(
                name: "ix_payment_transactions_payment_intent_id",
                schema: "payments",
                table: "payment_transactions",
                column: "payment_intent_id");

            migrationBuilder.CreateIndex(
                name: "ix_payment_methods_gateway_id",
                schema: "payments",
                table: "payment_methods",
                column: "gateway_id");

            migrationBuilder.CreateIndex(
                name: "ix_payment_intents_gateway_connection_id",
                schema: "payments",
                table: "payment_intents",
                column: "gateway_connection_id");

            migrationBuilder.CreateIndex(
                name: "ix_payment_intents_gateway_id",
                schema: "payments",
                table: "payment_intents",
                column: "gateway_id");

            migrationBuilder.CreateIndex(
                name: "ix_payment_intents_invoice_id",
                schema: "payments",
                table: "payment_intents",
                column: "invoice_id");

            migrationBuilder.CreateIndex(
                name: "ix_payment_intents_payment_method_id",
                schema: "payments",
                table: "payment_intents",
                column: "payment_method_id");

            migrationBuilder.CreateIndex(
                name: "ix_payment_disputes_payment_transaction_id",
                schema: "payments",
                table: "payment_disputes",
                column: "payment_transaction_id");

            migrationBuilder.CreateIndex(
                name: "ix_patient_portal_proxies_patient_profile_id",
                schema: "profiles",
                table: "patient_portal_proxies",
                column: "patient_profile_id");

            migrationBuilder.CreateIndex(
                name: "ix_patient_identity_links_patient_profile_id",
                schema: "profiles",
                table: "patient_identity_links",
                column: "patient_profile_id");

            migrationBuilder.CreateIndex(
                name: "ix_patient_explanations_of_benefit_insurance_claim_id",
                schema: "insurance",
                table: "patient_explanations_of_benefit",
                column: "insurance_claim_id");

            migrationBuilder.CreateIndex(
                name: "ix_patient_coverages_insurance_plan_id",
                schema: "insurance",
                table: "patient_coverages",
                column: "insurance_plan_id");

            migrationBuilder.CreateIndex(
                name: "ix_partner_relationships_business_manager_id",
                schema: "ads",
                table: "partner_relationships",
                column: "business_manager_id");

            migrationBuilder.CreateIndex(
                name: "ix_partner_relationships_partner_id",
                schema: "ads",
                table: "partner_relationships",
                column: "partner_id");

            migrationBuilder.CreateIndex(
                name: "ix_outbox_messages_domain_event_id",
                schema: "messaging",
                table: "outbox_messages",
                column: "domain_event_id");

            migrationBuilder.CreateIndex(
                name: "ix_outbound_messages_connection_id",
                schema: "integrations",
                table: "outbound_messages",
                column: "connection_id");

            migrationBuilder.CreateIndex(
                name: "ix_outbound_messages_endpoint_id",
                schema: "integrations",
                table: "outbound_messages",
                column: "endpoint_id");

            migrationBuilder.CreateIndex(
                name: "ix_order_set_items_order_set_id",
                schema: "clinical_ext",
                table: "order_set_items",
                column: "order_set_id");

            migrationBuilder.CreateIndex(
                name: "ix_observations_encounter_id",
                schema: "clinical",
                table: "observations",
                column: "encounter_id");

            migrationBuilder.CreateIndex(
                name: "ix_observation_specimens_specimen_id",
                schema: "diagnostics",
                table: "observation_specimens",
                column: "specimen_id");

            migrationBuilder.CreateIndex(
                name: "ix_observation_components_observation_id",
                schema: "clinical",
                table: "observation_components",
                column: "observation_id");

            migrationBuilder.CreateIndex(
                name: "ix_notification_requests_channel_id",
                schema: "messaging",
                table: "notification_requests",
                column: "channel_id");

            migrationBuilder.CreateIndex(
                name: "ix_notification_requests_template_id",
                schema: "messaging",
                table: "notification_requests",
                column: "template_id");

            migrationBuilder.CreateIndex(
                name: "ix_notification_deliveries_notification_request_id",
                schema: "messaging",
                table: "notification_deliveries",
                column: "notification_request_id");

            migrationBuilder.CreateIndex(
                name: "ix_notification_deliveries_provider_id",
                schema: "messaging",
                table: "notification_deliveries",
                column: "provider_id");

            migrationBuilder.CreateIndex(
                name: "ix_note_release_events_clinical_note_version_id",
                schema: "chart",
                table: "note_release_events",
                column: "clinical_note_version_id");

            migrationBuilder.CreateIndex(
                name: "ix_network_provider_memberships_provider_network_id",
                schema: "insurance",
                table: "network_provider_memberships",
                column: "provider_network_id");

            migrationBuilder.CreateIndex(
                name: "ix_mfa_factors_user_id",
                schema: "iam",
                table: "mfa_factors",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "ix_message_templates_channel_id",
                schema: "messaging",
                table: "message_templates",
                column: "channel_id");

            migrationBuilder.CreateIndex(
                name: "ix_message_retries_outbound_message_id",
                schema: "integrations",
                table: "message_retries",
                column: "outbound_message_id");

            migrationBuilder.CreateIndex(
                name: "ix_message_responses_outbound_message_id",
                schema: "integrations",
                table: "message_responses",
                column: "outbound_message_id");

            migrationBuilder.CreateIndex(
                name: "ix_medication_requests_encounter_id",
                schema: "clinical",
                table: "medication_requests",
                column: "encounter_id");

            migrationBuilder.CreateIndex(
                name: "ix_medication_records_request_id",
                schema: "clinical",
                table: "medication_records",
                column: "request_id");

            migrationBuilder.CreateIndex(
                name: "ix_medication_dispensation_lines_medication_dispensation_id",
                schema: "pharmacy",
                table: "medication_dispensation_lines",
                column: "medication_dispensation_id");

            migrationBuilder.CreateIndex(
                name: "ix_media_annotations_clinical_media_id",
                schema: "diagnostics",
                table: "media_annotations",
                column: "clinical_media_id");

            migrationBuilder.CreateIndex(
                name: "ix_location_pings_tracked_subject_id",
                schema: "geo",
                table: "location_pings",
                column: "tracked_subject_id");

            migrationBuilder.CreateIndex(
                name: "ix_liability_payments_liability_id",
                schema: "accounting",
                table: "liability_payments",
                column: "liability_id");

            migrationBuilder.CreateIndex(
                name: "ix_ledger_entries_account_id",
                schema: "accounting",
                table: "ledger_entries",
                column: "account_id");

            migrationBuilder.CreateIndex(
                name: "ix_ledger_entries_cost_center_id",
                schema: "accounting",
                table: "ledger_entries",
                column: "cost_center_id");

            migrationBuilder.CreateIndex(
                name: "ix_ledger_entries_transaction_id",
                schema: "accounting",
                table: "ledger_entries",
                column: "transaction_id");

            migrationBuilder.CreateIndex(
                name: "ix_jurisdiction_authorizations_practitioner_profile_id",
                schema: "profiles",
                table: "jurisdiction_authorizations",
                column: "practitioner_profile_id");

            migrationBuilder.CreateIndex(
                name: "ix_journal_transactions_fiscal_period_id",
                schema: "accounting",
                table: "journal_transactions",
                column: "fiscal_period_id");

            migrationBuilder.CreateIndex(
                name: "ix_invoice_lines_invoice_id",
                schema: "billing",
                table: "invoice_lines",
                column: "invoice_id");

            migrationBuilder.CreateIndex(
                name: "ix_inventory_stock_positions_inventory_location_id",
                schema: "pharmacy",
                table: "inventory_stock_positions",
                column: "inventory_location_id");

            migrationBuilder.CreateIndex(
                name: "ix_inventory_stock_positions_inventory_lot_id",
                schema: "pharmacy",
                table: "inventory_stock_positions",
                column: "inventory_lot_id");

            migrationBuilder.CreateIndex(
                name: "ix_inventory_serials_inventory_lot_id",
                schema: "pharmacy",
                table: "inventory_serials",
                column: "inventory_lot_id");

            migrationBuilder.CreateIndex(
                name: "ix_inventory_reservation_lines_inventory_reservation_id",
                schema: "pharmacy",
                table: "inventory_reservation_lines",
                column: "inventory_reservation_id");

            migrationBuilder.CreateIndex(
                name: "ix_inventory_recall_holds_inventory_lot_id",
                schema: "pharmacy",
                table: "inventory_recall_holds",
                column: "inventory_lot_id");

            migrationBuilder.CreateIndex(
                name: "ix_inventory_movements_inventory_item_id",
                schema: "clinical_ext",
                table: "inventory_movements",
                column: "inventory_item_id");

            migrationBuilder.CreateIndex(
                name: "ix_inventory_locations_parent_location_id",
                schema: "pharmacy",
                table: "inventory_locations",
                column: "parent_location_id");

            migrationBuilder.CreateIndex(
                name: "ix_inventory_count_lines_inventory_count_session_id",
                schema: "pharmacy",
                table: "inventory_count_lines",
                column: "inventory_count_session_id");

            migrationBuilder.CreateIndex(
                name: "ix_integration_sync_cursors_integration_contract_id",
                schema: "integrations",
                table: "integration_sync_cursors",
                column: "integration_contract_id");

            migrationBuilder.CreateIndex(
                name: "ix_integration_idempotency_records_integration_contract_id",
                schema: "integrations",
                table: "integration_idempotency_records",
                column: "integration_contract_id");

            migrationBuilder.CreateIndex(
                name: "ix_integration_field_mappings_endpoint_id",
                schema: "integrations",
                table: "integration_field_mappings",
                column: "endpoint_id");

            migrationBuilder.CreateIndex(
                name: "ix_integration_exchange_records_integration_contract_version_id",
                schema: "integrations",
                table: "integration_exchange_records",
                column: "integration_contract_version_id");

            migrationBuilder.CreateIndex(
                name: "ix_integration_exchange_attempts_integration_exchange_record_id",
                schema: "integrations",
                table: "integration_exchange_attempts",
                column: "integration_exchange_record_id");

            migrationBuilder.CreateIndex(
                name: "ix_integration_endpoints_provider_id",
                schema: "integrations",
                table: "integration_endpoints",
                column: "provider_id");

            migrationBuilder.CreateIndex(
                name: "ix_integration_contract_versions_integration_contract_id",
                schema: "integrations",
                table: "integration_contract_versions",
                column: "integration_contract_id");

            migrationBuilder.CreateIndex(
                name: "ix_integration_auth_profiles_integration_contract_id",
                schema: "integrations",
                table: "integration_auth_profiles",
                column: "integration_contract_id");

            migrationBuilder.CreateIndex(
                name: "ix_insurance_reconciliation_items_claim_adjudication_version_id",
                schema: "insurance",
                table: "insurance_reconciliation_items",
                column: "claim_adjudication_version_id");

            migrationBuilder.CreateIndex(
                name: "ix_insurance_reconciliation_items_insurance_claim_id",
                schema: "insurance",
                table: "insurance_reconciliation_items",
                column: "insurance_claim_id");

            migrationBuilder.CreateIndex(
                name: "ix_insurance_reconciliation_items_insurance_reconciliation_bat",
                schema: "insurance",
                table: "insurance_reconciliation_items",
                column: "insurance_reconciliation_batch_id");

            migrationBuilder.CreateIndex(
                name: "ix_insurance_products_insurance_carrier_id",
                schema: "insurance",
                table: "insurance_products",
                column: "insurance_carrier_id");

            migrationBuilder.CreateIndex(
                name: "ix_insurance_plans_insurance_product_id",
                schema: "insurance",
                table: "insurance_plans",
                column: "insurance_product_id");

            migrationBuilder.CreateIndex(
                name: "ix_insurance_plan_benefits_insurance_plan_id",
                schema: "insurance",
                table: "insurance_plan_benefits",
                column: "insurance_plan_id");

            migrationBuilder.CreateIndex(
                name: "ix_insurance_claims_insurance_carrier_id",
                schema: "insurance",
                table: "insurance_claims",
                column: "insurance_carrier_id");

            migrationBuilder.CreateIndex(
                name: "ix_insurance_claims_patient_coverage_id",
                schema: "insurance",
                table: "insurance_claims",
                column: "patient_coverage_id");

            migrationBuilder.CreateIndex(
                name: "ix_insurance_claim_lines_insurance_claim_id",
                schema: "insurance",
                table: "insurance_claim_lines",
                column: "insurance_claim_id");

            migrationBuilder.CreateIndex(
                name: "ix_insights_daily_ad_account_id",
                schema: "ads",
                table: "insights_daily",
                column: "ad_account_id");

            migrationBuilder.CreateIndex(
                name: "ix_inbound_messages_connection_id",
                schema: "integrations",
                table: "inbound_messages",
                column: "connection_id");

            migrationBuilder.CreateIndex(
                name: "ix_imaging_studies_imaging_endpoint_id",
                schema: "diagnostics",
                table: "imaging_studies",
                column: "imaging_endpoint_id");

            migrationBuilder.CreateIndex(
                name: "ix_imaging_series_imaging_study_id",
                schema: "diagnostics",
                table: "imaging_series",
                column: "imaging_study_id");

            migrationBuilder.CreateIndex(
                name: "ix_imaging_instances_imaging_series_id",
                schema: "diagnostics",
                table: "imaging_instances",
                column: "imaging_series_id");

            migrationBuilder.CreateIndex(
                name: "ix_identity_verification_cases_identity_verification_policy_id",
                schema: "identity_assurance",
                table: "identity_verification_cases",
                column: "identity_verification_policy_id");

            migrationBuilder.CreateIndex(
                name: "ix_identity_verification_attempts_identity_verification_case_id",
                schema: "identity_assurance",
                table: "identity_verification_attempts",
                column: "identity_verification_case_id");

            migrationBuilder.CreateIndex(
                name: "ix_identity_manual_review_cases_identity_verification_case_id",
                schema: "identity_assurance",
                table: "identity_manual_review_cases",
                column: "identity_verification_case_id");

            migrationBuilder.CreateIndex(
                name: "ix_identity_fraud_signals_identity_verification_case_id",
                schema: "identity_assurance",
                table: "identity_fraud_signals",
                column: "identity_verification_case_id");

            migrationBuilder.CreateIndex(
                name: "ix_identity_evidence_records_identity_verification_case_id",
                schema: "identity_assurance",
                table: "identity_evidence_records",
                column: "identity_verification_case_id");

            migrationBuilder.CreateIndex(
                name: "ix_identity_checks_identity_verification_case_id",
                schema: "identity_assurance",
                table: "identity_checks",
                column: "identity_verification_case_id");

            migrationBuilder.CreateIndex(
                name: "ix_identity_check_results_identity_check_id",
                schema: "identity_assurance",
                table: "identity_check_results",
                column: "identity_check_id");

            migrationBuilder.CreateIndex(
                name: "ix_identity_authority_endpoints_identity_authority_id",
                schema: "identity_assurance",
                table: "identity_authority_endpoints",
                column: "identity_authority_id");

            migrationBuilder.CreateIndex(
                name: "ix_identity_assertions_identity_verification_case_id",
                schema: "identity_assurance",
                table: "identity_assertions",
                column: "identity_verification_case_id");

            migrationBuilder.CreateIndex(
                name: "ix_hospital_service_lines_hospital_id",
                schema: "organization_extensions",
                table: "hospital_service_lines",
                column: "hospital_id");

            migrationBuilder.CreateIndex(
                name: "ix_healthcare_services_practice_id",
                schema: "practice",
                table: "healthcare_services",
                column: "practice_id");

            migrationBuilder.CreateIndex(
                name: "ix_health_incidents_health_check_id",
                schema: "platform_ops",
                table: "health_incidents",
                column: "health_check_id");

            migrationBuilder.CreateIndex(
                name: "ix_health_incidents_service_component_id",
                schema: "platform_ops",
                table: "health_incidents",
                column: "service_component_id");

            migrationBuilder.CreateIndex(
                name: "ix_health_context_facts_context_version_id",
                schema: "health_context",
                table: "health_context_facts",
                column: "context_version_id");

            migrationBuilder.CreateIndex(
                name: "ix_health_checks_service_component_id",
                schema: "platform_ops",
                table: "health_checks",
                column: "service_component_id");

            migrationBuilder.CreateIndex(
                name: "ix_health_check_runs_deployment_id",
                schema: "platform_ops",
                table: "health_check_runs",
                column: "deployment_id");

            migrationBuilder.CreateIndex(
                name: "ix_health_check_runs_health_check_id",
                schema: "platform_ops",
                table: "health_check_runs",
                column: "health_check_id");

            migrationBuilder.CreateIndex(
                name: "ix_geofence_events_geofence_id",
                schema: "geo",
                table: "geofence_events",
                column: "geofence_id");

            migrationBuilder.CreateIndex(
                name: "ix_geofence_events_tracked_subject_id",
                schema: "geo",
                table: "geofence_events",
                column: "tracked_subject_id");

            migrationBuilder.CreateIndex(
                name: "ix_gateway_settlements_gateway_id",
                schema: "payments",
                table: "gateway_settlements",
                column: "gateway_id");

            migrationBuilder.CreateIndex(
                name: "ix_gateway_connections_gateway_id",
                schema: "payments",
                table: "gateway_connections",
                column: "gateway_id");

            migrationBuilder.CreateIndex(
                name: "ix_fiscal_periods_fiscal_year_id",
                schema: "accounting",
                table: "fiscal_periods",
                column: "fiscal_year_id");

            migrationBuilder.CreateIndex(
                name: "ix_file_versions_file_id",
                schema: "common",
                table: "file_versions",
                column: "file_id");

            migrationBuilder.CreateIndex(
                name: "ix_file_links_file_id",
                schema: "common",
                table: "file_links",
                column: "file_id");

            migrationBuilder.CreateIndex(
                name: "ix_field_values_assignment_id",
                schema: "forms",
                table: "field_values",
                column: "assignment_id");

            migrationBuilder.CreateIndex(
                name: "ix_field_values_form_instance_id",
                schema: "forms",
                table: "field_values",
                column: "form_instance_id");

            migrationBuilder.CreateIndex(
                name: "ix_field_values_supersedes_value_id",
                schema: "forms",
                table: "field_values",
                column: "supersedes_value_id");

            migrationBuilder.CreateIndex(
                name: "ix_field_value_audit_field_value_id",
                schema: "forms",
                table: "field_value_audit",
                column: "field_value_id");

            migrationBuilder.CreateIndex(
                name: "ix_field_set_members_definition_set_version_id",
                schema: "forms",
                table: "field_set_members",
                column: "definition_set_version_id");

            migrationBuilder.CreateIndex(
                name: "ix_field_registry_anonymization_rule_id",
                schema: "system_ops",
                table: "field_registry",
                column: "anonymization_rule_id");

            migrationBuilder.CreateIndex(
                name: "ix_field_registry_classification_id",
                schema: "system_ops",
                table: "field_registry",
                column: "classification_id");

            migrationBuilder.CreateIndex(
                name: "ix_field_registry_entity_registry_id",
                schema: "system_ops",
                table: "field_registry",
                column: "entity_registry_id");

            migrationBuilder.CreateIndex(
                name: "ix_field_permissions_role_id",
                schema: "authz",
                table: "field_permissions",
                column: "role_id");

            migrationBuilder.CreateIndex(
                name: "ix_field_definition_set_versions_definition_set_id",
                schema: "forms",
                table: "field_definition_set_versions",
                column: "definition_set_id");

            migrationBuilder.CreateIndex(
                name: "ix_field_assignments_section_id",
                schema: "forms",
                table: "field_assignments",
                column: "section_id");

            migrationBuilder.CreateIndex(
                name: "ix_federated_login_attempts_provider_id",
                schema: "auth_providers",
                table: "federated_login_attempts",
                column: "provider_id");

            migrationBuilder.CreateIndex(
                name: "ix_federated_identities_provider_id",
                schema: "auth_providers",
                table: "federated_identities",
                column: "provider_id");

            migrationBuilder.CreateIndex(
                name: "ix_extension_target_policies_definition_set_id",
                schema: "forms",
                table: "extension_target_policies",
                column: "definition_set_id");

            migrationBuilder.CreateIndex(
                name: "ix_event_deliveries_domain_event_id",
                schema: "messaging",
                table: "event_deliveries",
                column: "domain_event_id");

            migrationBuilder.CreateIndex(
                name: "ix_event_deliveries_subscription_id",
                schema: "messaging",
                table: "event_deliveries",
                column: "subscription_id");

            migrationBuilder.CreateIndex(
                name: "ix_eta_estimates_shipment_id",
                schema: "tracking",
                table: "eta_estimates",
                column: "shipment_id");

            migrationBuilder.CreateIndex(
                name: "ix_eta_estimates_trackable_subject_id",
                schema: "tracking",
                table: "eta_estimates",
                column: "trackable_subject_id");

            migrationBuilder.CreateIndex(
                name: "ix_entity_registry_classification_id",
                schema: "system_ops",
                table: "entity_registry",
                column: "classification_id");

            migrationBuilder.CreateIndex(
                name: "ix_entity_registry_domain_id",
                schema: "system_ops",
                table: "entity_registry",
                column: "domain_id");

            migrationBuilder.CreateIndex(
                name: "ix_encounters_appointment_id",
                schema: "clinical",
                table: "encounters",
                column: "appointment_id");

            migrationBuilder.CreateIndex(
                name: "ix_encounters_episode_id",
                schema: "clinical",
                table: "encounters",
                column: "episode_id");

            migrationBuilder.CreateIndex(
                name: "ix_encounter_participants_encounter_id",
                schema: "clinical",
                table: "encounter_participants",
                column: "encounter_id");

            migrationBuilder.CreateIndex(
                name: "ix_encounter_locations_encounter_id",
                schema: "clinical",
                table: "encounter_locations",
                column: "encounter_id");

            migrationBuilder.CreateIndex(
                name: "ix_employment_records_contract_id",
                schema: "erp",
                table: "employment_records",
                column: "contract_id");

            migrationBuilder.CreateIndex(
                name: "ix_employment_records_department_id",
                schema: "erp",
                table: "employment_records",
                column: "department_id");

            migrationBuilder.CreateIndex(
                name: "ix_employment_records_position_id",
                schema: "erp",
                table: "employment_records",
                column: "position_id");

            migrationBuilder.CreateIndex(
                name: "ix_employee_payments_employee_id",
                schema: "accounting",
                table: "employee_payments",
                column: "employee_id");

            migrationBuilder.CreateIndex(
                name: "ix_employee_payments_transaction_id",
                schema: "accounting",
                table: "employee_payments",
                column: "transaction_id");

            migrationBuilder.CreateIndex(
                name: "ix_employee_assignments_employment_record_id",
                schema: "erp",
                table: "employee_assignments",
                column: "employment_record_id");

            migrationBuilder.CreateIndex(
                name: "ix_dynamic_field_sections_parent_section_id",
                schema: "forms",
                table: "dynamic_field_sections",
                column: "parent_section_id");

            migrationBuilder.CreateIndex(
                name: "ix_dynamic_enum_versions_dynamic_enum_definition_id",
                schema: "system_context",
                table: "dynamic_enum_versions",
                column: "dynamic_enum_definition_id");

            migrationBuilder.CreateIndex(
                name: "ix_dynamic_enum_options_dynamic_enum_version_id",
                schema: "system_context",
                table: "dynamic_enum_options",
                column: "dynamic_enum_version_id");

            migrationBuilder.CreateIndex(
                name: "ix_dynamic_enum_bindings_dynamic_enum_definition_id",
                schema: "system_context",
                table: "dynamic_enum_bindings",
                column: "dynamic_enum_definition_id");

            migrationBuilder.CreateIndex(
                name: "ix_dynamic_enum_bindings_system_context_id",
                schema: "system_context",
                table: "dynamic_enum_bindings",
                column: "system_context_id");

            migrationBuilder.CreateIndex(
                name: "ix_document_record_files_document_record_id",
                schema: "chart",
                table: "document_record_files",
                column: "document_record_id");

            migrationBuilder.CreateIndex(
                name: "ix_diagnostic_unit_specialties_diagnostic_unit_id",
                schema: "organization_extensions",
                table: "diagnostic_unit_specialties",
                column: "diagnostic_unit_id");

            migrationBuilder.CreateIndex(
                name: "ix_diagnostic_unit_sites_diagnostic_unit_id",
                schema: "organization_extensions",
                table: "diagnostic_unit_sites",
                column: "diagnostic_unit_id");

            migrationBuilder.CreateIndex(
                name: "ix_diagnostic_unit_practitioner_assignments_diagnostic_unit_id",
                schema: "organization_extensions",
                table: "diagnostic_unit_practitioner_assignments",
                column: "diagnostic_unit_id");

            migrationBuilder.CreateIndex(
                name: "ix_diagnostic_unit_accreditations_diagnostic_unit_id",
                schema: "organization_extensions",
                table: "diagnostic_unit_accreditations",
                column: "diagnostic_unit_id");

            migrationBuilder.CreateIndex(
                name: "ix_diagnostic_study_prices_diagnostic_study_offering_id",
                schema: "organization_extensions",
                table: "diagnostic_study_prices",
                column: "diagnostic_study_offering_id");

            migrationBuilder.CreateIndex(
                name: "ix_diagnostic_study_prices_price_schedule_id",
                schema: "organization_extensions",
                table: "diagnostic_study_prices",
                column: "price_schedule_id");

            migrationBuilder.CreateIndex(
                name: "ix_diagnostic_study_offerings_diagnostic_unit_id",
                schema: "organization_extensions",
                table: "diagnostic_study_offerings",
                column: "diagnostic_unit_id");

            migrationBuilder.CreateIndex(
                name: "ix_diagnostic_reports_service_request_id",
                schema: "clinical",
                table: "diagnostic_reports",
                column: "service_request_id");

            migrationBuilder.CreateIndex(
                name: "ix_diagnostic_report_versions_supersedes_version_id",
                schema: "diagnostics",
                table: "diagnostic_report_versions",
                column: "supersedes_version_id");

            migrationBuilder.CreateIndex(
                name: "ix_diagnostic_report_results_diagnostic_report_version_id",
                schema: "diagnostics",
                table: "diagnostic_report_results",
                column: "diagnostic_report_version_id");

            migrationBuilder.CreateIndex(
                name: "ix_diagnostic_report_files_diagnostic_report_version_id",
                schema: "diagnostics",
                table: "diagnostic_report_files",
                column: "diagnostic_report_version_id");

            migrationBuilder.CreateIndex(
                name: "ix_diagnostic_release_events_diagnostic_report_version_id",
                schema: "diagnostics",
                table: "diagnostic_release_events",
                column: "diagnostic_report_version_id");

            migrationBuilder.CreateIndex(
                name: "ix_diagnostic_price_schedules_diagnostic_unit_id",
                schema: "organization_extensions",
                table: "diagnostic_price_schedules",
                column: "diagnostic_unit_id");

            migrationBuilder.CreateIndex(
                name: "ix_diagnostic_equipment_diagnostic_unit_site_id",
                schema: "organization_extensions",
                table: "diagnostic_equipment",
                column: "diagnostic_unit_site_id");

            migrationBuilder.CreateIndex(
                name: "ix_devices_user_id",
                schema: "iam",
                table: "devices",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "ix_deployments_artifact_id",
                schema: "platform_ops",
                table: "deployments",
                column: "artifact_id");

            migrationBuilder.CreateIndex(
                name: "ix_deployments_service_component_id",
                schema: "platform_ops",
                table: "deployments",
                column: "service_component_id");

            migrationBuilder.CreateIndex(
                name: "ix_departments_parent_department_id",
                schema: "erp",
                table: "departments",
                column: "parent_department_id");

            migrationBuilder.CreateIndex(
                name: "ix_delivery_status_snapshots_ad_account_id",
                schema: "ads",
                table: "delivery_status_snapshots",
                column: "ad_account_id");

            migrationBuilder.CreateIndex(
                name: "ix_delivery_receipts_delivery_id",
                schema: "messaging",
                table: "delivery_receipts",
                column: "delivery_id");

            migrationBuilder.CreateIndex(
                name: "ix_delivery_proofs_shipment_id",
                schema: "tracking",
                table: "delivery_proofs",
                column: "shipment_id");

            migrationBuilder.CreateIndex(
                name: "ix_delegation_events_practitioner_delegate_assignment_id",
                table: "delegation_events",
                column: "practitioner_delegate_assignment_id");

            migrationBuilder.CreateIndex(
                name: "ix_delegated_permission_set_items_delegated_permission_set_id",
                table: "delegated_permission_set_items",
                column: "delegated_permission_set_id");

            migrationBuilder.CreateIndex(
                name: "ix_delegated_access_grants_practitioner_delegate_assignment_id",
                table: "delegated_access_grants",
                column: "practitioner_delegate_assignment_id");

            migrationBuilder.CreateIndex(
                name: "ix_delegated_access_approval_requests_practitioner_delegate_as",
                table: "delegated_access_approval_requests",
                column: "practitioner_delegate_assignment_id");

            migrationBuilder.CreateIndex(
                name: "ix_dead_letter_jobs_original_job_id",
                schema: "messaging",
                table: "dead_letter_jobs",
                column: "original_job_id");

            migrationBuilder.CreateIndex(
                name: "ix_dead_letter_jobs_queue_id",
                schema: "messaging",
                table: "dead_letter_jobs",
                column: "queue_id");

            migrationBuilder.CreateIndex(
                name: "ix_dashboard_widgets_dashboard_id",
                schema: "reporting",
                table: "dashboard_widgets",
                column: "dashboard_id");

            migrationBuilder.CreateIndex(
                name: "ix_dashboard_widgets_report_definition_id",
                schema: "reporting",
                table: "dashboard_widgets",
                column: "report_definition_id");

            migrationBuilder.CreateIndex(
                name: "ix_custom_audiences_ad_account_id",
                schema: "ads",
                table: "custom_audiences",
                column: "ad_account_id");

            migrationBuilder.CreateIndex(
                name: "ix_custom_audiences_data_source_pixel_id",
                schema: "ads",
                table: "custom_audiences",
                column: "data_source_pixel_id");

            migrationBuilder.CreateIndex(
                name: "ix_custom_audiences_lookalike_source_audience_id",
                schema: "ads",
                table: "custom_audiences",
                column: "lookalike_source_audience_id");

            migrationBuilder.CreateIndex(
                name: "ix_creative_assets_ad_creative_id",
                schema: "ads",
                table: "creative_assets",
                column: "ad_creative_id");

            migrationBuilder.CreateIndex(
                name: "ix_coverage_eligibility_responses_coverage_eligibility_request",
                schema: "insurance",
                table: "coverage_eligibility_responses",
                column: "coverage_eligibility_request_id");

            migrationBuilder.CreateIndex(
                name: "ix_coverage_eligibility_requests_patient_coverage_id",
                schema: "insurance",
                table: "coverage_eligibility_requests",
                column: "patient_coverage_id");

            migrationBuilder.CreateIndex(
                name: "ix_coverage_dependents_patient_coverage_id",
                schema: "insurance",
                table: "coverage_dependents",
                column: "patient_coverage_id");

            migrationBuilder.CreateIndex(
                name: "ix_country_health_context_versions_collection_run_id",
                schema: "health_context",
                table: "country_health_context_versions",
                column: "collection_run_id");

            migrationBuilder.CreateIndex(
                name: "ix_country_health_context_versions_country_health_context_id",
                schema: "health_context",
                table: "country_health_context_versions",
                column: "country_health_context_id");

            migrationBuilder.CreateIndex(
                name: "ix_country_context_schedules_agent_id",
                schema: "health_context",
                table: "country_context_schedules",
                column: "agent_id");

            migrationBuilder.CreateIndex(
                name: "ix_cost_center_maps_cost_center_id",
                schema: "accounting",
                table: "cost_center_maps",
                column: "cost_center_id");

            migrationBuilder.CreateIndex(
                name: "ix_conversion_events_funnel_definition_id",
                schema: "telemetry",
                table: "conversion_events",
                column: "funnel_definition_id");

            migrationBuilder.CreateIndex(
                name: "ix_conversion_events_session_journey_id",
                schema: "telemetry",
                table: "conversion_events",
                column: "session_journey_id");

            migrationBuilder.CreateIndex(
                name: "ix_conversion_attributions_pixel_event_id",
                schema: "ads",
                table: "conversion_attributions",
                column: "pixel_event_id");

            migrationBuilder.CreateIndex(
                name: "ix_contract_webhook_subscriptions_integration_contract_id",
                schema: "integrations",
                table: "contract_webhook_subscriptions",
                column: "integration_contract_id");

            migrationBuilder.CreateIndex(
                name: "ix_contract_parties_contract_id",
                schema: "erp",
                table: "contract_parties",
                column: "contract_id");

            migrationBuilder.CreateIndex(
                name: "ix_contract_milestones_contract_id",
                schema: "erp",
                table: "contract_milestones",
                column: "contract_id");

            migrationBuilder.CreateIndex(
                name: "ix_contract_line_items_contract_id",
                schema: "erp",
                table: "contract_line_items",
                column: "contract_id");

            migrationBuilder.CreateIndex(
                name: "ix_contract_documents_contract_id",
                schema: "erp",
                table: "contract_documents",
                column: "contract_id");

            migrationBuilder.CreateIndex(
                name: "ix_context_source_observations_collection_run_id",
                schema: "health_context",
                table: "context_source_observations",
                column: "collection_run_id");

            migrationBuilder.CreateIndex(
                name: "ix_context_source_observations_source_id",
                schema: "health_context",
                table: "context_source_observations",
                column: "source_id");

            migrationBuilder.CreateIndex(
                name: "ix_context_quality_reviews_context_version_id",
                schema: "health_context",
                table: "context_quality_reviews",
                column: "context_version_id");

            migrationBuilder.CreateIndex(
                name: "ix_context_fact_evidence_health_context_fact_id",
                schema: "health_context",
                table: "context_fact_evidence",
                column: "health_context_fact_id");

            migrationBuilder.CreateIndex(
                name: "ix_context_fact_evidence_source_observation_id",
                schema: "health_context",
                table: "context_fact_evidence",
                column: "source_observation_id");

            migrationBuilder.CreateIndex(
                name: "ix_context_collection_runs_agent_id",
                schema: "health_context",
                table: "context_collection_runs",
                column: "agent_id");

            migrationBuilder.CreateIndex(
                name: "ix_context_collection_runs_schedule_id",
                schema: "health_context",
                table: "context_collection_runs",
                column: "schedule_id");

            migrationBuilder.CreateIndex(
                name: "ix_consent_provisions_consent_id",
                schema: "consent",
                table: "consent_provisions",
                column: "consent_id");

            migrationBuilder.CreateIndex(
                name: "ix_conditions_encounter_id",
                schema: "clinical",
                table: "conditions",
                column: "encounter_id");

            migrationBuilder.CreateIndex(
                name: "ix_concept_properties_concept_id",
                schema: "terminology",
                table: "concept_properties",
                column: "concept_id");

            migrationBuilder.CreateIndex(
                name: "ix_component_tools_service_component_id",
                schema: "platform_ops",
                table: "component_tools",
                column: "service_component_id");

            migrationBuilder.CreateIndex(
                name: "ix_code_systems_source_id",
                schema: "terminology",
                table: "code_systems",
                column: "source_id");

            migrationBuilder.CreateIndex(
                name: "ix_code_system_versions_code_system_id",
                schema: "terminology",
                table: "code_system_versions",
                column: "code_system_id");

            migrationBuilder.CreateIndex(
                name: "ix_clinical_units_parent_unit_id",
                schema: "practice",
                table: "clinical_units",
                column: "parent_unit_id");

            migrationBuilder.CreateIndex(
                name: "ix_clinical_units_practice_site_id",
                schema: "practice",
                table: "clinical_units",
                column: "practice_site_id");

            migrationBuilder.CreateIndex(
                name: "ix_clinical_note_versions_supersedes_version_id",
                schema: "chart",
                table: "clinical_note_versions",
                column: "supersedes_version_id");

            migrationBuilder.CreateIndex(
                name: "ix_clinical_note_signatures_clinical_note_version_id",
                schema: "chart",
                table: "clinical_note_signatures",
                column: "clinical_note_version_id");

            migrationBuilder.CreateIndex(
                name: "ix_clinical_alerts_rule_id",
                schema: "clinical_ext",
                table: "clinical_alerts",
                column: "rule_id");

            migrationBuilder.CreateIndex(
                name: "ix_claim_lines_claim_id",
                schema: "billing",
                table: "claim_lines",
                column: "claim_id");

            migrationBuilder.CreateIndex(
                name: "ix_claim_line_adjudications_claim_adjudication_version_id",
                schema: "insurance",
                table: "claim_line_adjudications",
                column: "claim_adjudication_version_id");

            migrationBuilder.CreateIndex(
                name: "ix_claim_line_adjudications_insurance_claim_line_id",
                schema: "insurance",
                table: "claim_line_adjudications",
                column: "insurance_claim_line_id");

            migrationBuilder.CreateIndex(
                name: "ix_claim_disputes_insurance_claim_id",
                schema: "insurance",
                table: "claim_disputes",
                column: "insurance_claim_id");

            migrationBuilder.CreateIndex(
                name: "ix_claim_appeal_decisions_claim_dispute_id",
                schema: "insurance",
                table: "claim_appeal_decisions",
                column: "claim_dispute_id");

            migrationBuilder.CreateIndex(
                name: "ix_claim_adjudication_versions_insurance_claim_id",
                schema: "insurance",
                table: "claim_adjudication_versions",
                column: "insurance_claim_id");

            migrationBuilder.CreateIndex(
                name: "ix_chart_template_assignments_template_id",
                schema: "chart",
                table: "chart_template_assignments",
                column: "template_id");

            migrationBuilder.CreateIndex(
                name: "ix_catalog_import_batches_source_id",
                schema: "terminology",
                table: "catalog_import_batches",
                column: "source_id");

            migrationBuilder.CreateIndex(
                name: "ix_catalog_concepts_code_system_version_id",
                schema: "terminology",
                table: "catalog_concepts",
                column: "code_system_version_id");

            migrationBuilder.CreateIndex(
                name: "ix_care_team_members_care_team_id",
                schema: "clinical_ext",
                table: "care_team_members",
                column: "care_team_id");

            migrationBuilder.CreateIndex(
                name: "ix_care_spaces_clinical_unit_id",
                schema: "practice",
                table: "care_spaces",
                column: "clinical_unit_id");

            migrationBuilder.CreateIndex(
                name: "ix_care_spaces_parent_space_id",
                schema: "practice",
                table: "care_spaces",
                column: "parent_space_id");

            migrationBuilder.CreateIndex(
                name: "ix_care_spaces_practice_site_id",
                schema: "practice",
                table: "care_spaces",
                column: "practice_site_id");

            migrationBuilder.CreateIndex(
                name: "ix_care_plan_activities_care_plan_id",
                schema: "chart",
                table: "care_plan_activities",
                column: "care_plan_id");

            migrationBuilder.CreateIndex(
                name: "ix_campaigns_ad_account_id",
                schema: "ads",
                table: "campaigns",
                column: "ad_account_id");

            migrationBuilder.CreateIndex(
                name: "ix_budget_lines_budget_id",
                schema: "billing",
                table: "budget_lines",
                column: "budget_id");

            migrationBuilder.CreateIndex(
                name: "ix_broker_commission_statements_broker_carrier_agreement_id",
                schema: "insurance",
                table: "broker_commission_statements",
                column: "broker_carrier_agreement_id");

            migrationBuilder.CreateIndex(
                name: "ix_broker_commission_statements_insurance_broker_id",
                schema: "insurance",
                table: "broker_commission_statements",
                column: "insurance_broker_id");

            migrationBuilder.CreateIndex(
                name: "ix_broker_clients_insurance_broker_id",
                schema: "insurance",
                table: "broker_clients",
                column: "insurance_broker_id");

            migrationBuilder.CreateIndex(
                name: "ix_broker_carrier_agreements_insurance_broker_id",
                schema: "insurance",
                table: "broker_carrier_agreements",
                column: "insurance_broker_id");

            migrationBuilder.CreateIndex(
                name: "ix_broker_carrier_agreements_insurance_carrier_id",
                schema: "insurance",
                table: "broker_carrier_agreements",
                column: "insurance_carrier_id");

            migrationBuilder.CreateIndex(
                name: "ix_branches_tenant_id",
                schema: "directory",
                table: "branches",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_branch_memberships_branch_id",
                schema: "directory",
                table: "branch_memberships",
                column: "branch_id");

            migrationBuilder.CreateIndex(
                name: "ix_branch_memberships_tenant_membership_id",
                schema: "directory",
                table: "branch_memberships",
                column: "tenant_membership_id");

            migrationBuilder.CreateIndex(
                name: "ix_booking_reschedules_booking_id",
                schema: "scheduling",
                table: "booking_reschedules",
                column: "booking_id");

            migrationBuilder.CreateIndex(
                name: "ix_booking_cancellations_booking_id",
                schema: "scheduling",
                table: "booking_cancellations",
                column: "booking_id");

            migrationBuilder.CreateIndex(
                name: "ix_bookable_slots_resource_id",
                schema: "scheduling",
                table: "bookable_slots",
                column: "resource_id");

            migrationBuilder.CreateIndex(
                name: "ix_bookable_slots_schedule_template_id",
                schema: "scheduling",
                table: "bookable_slots",
                column: "schedule_template_id");

            migrationBuilder.CreateIndex(
                name: "ix_bills_vendor_id",
                schema: "billing",
                table: "bills",
                column: "vendor_id");

            migrationBuilder.CreateIndex(
                name: "ix_bill_lines_bill_id",
                schema: "billing",
                table: "bill_lines",
                column: "bill_id");

            migrationBuilder.CreateIndex(
                name: "ix_availability_slots_schedule_id",
                schema: "clinical_ext",
                table: "availability_slots",
                column: "schedule_id");

            migrationBuilder.CreateIndex(
                name: "ix_availability_exceptions_resource_id",
                schema: "scheduling",
                table: "availability_exceptions",
                column: "resource_id");

            migrationBuilder.CreateIndex(
                name: "ix_authentication_credentials_user_id",
                schema: "iam",
                table: "authentication_credentials",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "ix_attribution_settings_ad_account_id",
                schema: "ads",
                table: "attribution_settings",
                column: "ad_account_id");

            migrationBuilder.CreateIndex(
                name: "ix_asset_depreciations_asset_id",
                schema: "accounting",
                table: "asset_depreciations",
                column: "asset_id");

            migrationBuilder.CreateIndex(
                name: "ix_assertion_results_test_assertion_id",
                schema: "qa_lab",
                table: "assertion_results",
                column: "test_assertion_id");

            migrationBuilder.CreateIndex(
                name: "ix_assertion_results_test_case_result_id",
                schema: "qa_lab",
                table: "assertion_results",
                column: "test_case_result_id");

            migrationBuilder.CreateIndex(
                name: "ix_artifacts_service_component_id",
                schema: "platform_ops",
                table: "artifacts",
                column: "service_component_id");

            migrationBuilder.CreateIndex(
                name: "ix_appointment_reminders_booking_id",
                schema: "scheduling",
                table: "appointment_reminders",
                column: "booking_id");

            migrationBuilder.CreateIndex(
                name: "ix_appointment_bookings_appointment_id",
                schema: "scheduling",
                table: "appointment_bookings",
                column: "appointment_id");

            migrationBuilder.CreateIndex(
                name: "ix_appointment_bookings_bookable_slot_id",
                schema: "scheduling",
                table: "appointment_bookings",
                column: "bookable_slot_id");

            migrationBuilder.CreateIndex(
                name: "ix_ads_ad_set_id",
                schema: "ads",
                table: "ads",
                column: "ad_set_id");

            migrationBuilder.CreateIndex(
                name: "ix_ads_creative_id",
                schema: "ads",
                table: "ads",
                column: "creative_id");

            migrationBuilder.CreateIndex(
                name: "ix_ad_sets_campaign_id",
                schema: "ads",
                table: "ad_sets",
                column: "campaign_id");

            migrationBuilder.CreateIndex(
                name: "ix_ad_sets_targeting_spec_id",
                schema: "ads",
                table: "ad_sets",
                column: "targeting_spec_id");

            migrationBuilder.CreateIndex(
                name: "ix_ad_placements_ad_set_id",
                schema: "ads",
                table: "ad_placements",
                column: "ad_set_id");

            migrationBuilder.CreateIndex(
                name: "ix_ad_invoices_ad_account_id",
                schema: "ads",
                table: "ad_invoices",
                column: "ad_account_id");

            migrationBuilder.CreateIndex(
                name: "ix_ad_invoice_lines_ad_invoice_id",
                schema: "ads",
                table: "ad_invoice_lines",
                column: "ad_invoice_id");

            migrationBuilder.CreateIndex(
                name: "ix_ad_creatives_ad_account_id",
                schema: "ads",
                table: "ad_creatives",
                column: "ad_account_id");

            migrationBuilder.CreateIndex(
                name: "ix_ad_billing_events_ad_account_id",
                schema: "ads",
                table: "ad_billing_events",
                column: "ad_account_id");

            migrationBuilder.CreateIndex(
                name: "ix_ad_accounts_business_manager_id",
                schema: "ads",
                table: "ad_accounts",
                column: "business_manager_id");

            migrationBuilder.CreateIndex(
                name: "ix_ad_account_users_ad_account_id",
                schema: "ads",
                table: "ad_account_users",
                column: "ad_account_id");

            migrationBuilder.CreateIndex(
                name: "ix_activity_event_schema_definitions_purpose_definition_id",
                schema: "telemetry",
                table: "activity_event_schema_definitions",
                column: "purpose_definition_id");

            migrationBuilder.CreateIndex(
                name: "ix_accounts_account_group_id",
                schema: "accounting",
                table: "accounts",
                column: "account_group_id");

            migrationBuilder.CreateIndex(
                name: "ix_accounts_parent_account_id",
                schema: "accounting",
                table: "accounts",
                column: "parent_account_id");

            migrationBuilder.CreateIndex(
                name: "ix_account_link_requests_provider_id",
                schema: "auth_providers",
                table: "account_link_requests",
                column: "provider_id");

            migrationBuilder.CreateIndex(
                name: "ix_account_groups_parent_group_id",
                schema: "accounting",
                table: "account_groups",
                column: "parent_group_id");

            migrationBuilder.AddForeignKey(
                name: "fk_account_groups_account_groups_parent_group_id",
                schema: "accounting",
                table: "account_groups",
                column: "parent_group_id",
                principalSchema: "accounting",
                principalTable: "account_groups",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_account_link_requests_identity_providers_provider_id",
                schema: "auth_providers",
                table: "account_link_requests",
                column: "provider_id",
                principalSchema: "auth_providers",
                principalTable: "identity_providers",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_accounts_account_groups_account_group_id",
                schema: "accounting",
                table: "accounts",
                column: "account_group_id",
                principalSchema: "accounting",
                principalTable: "account_groups",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_accounts_accounts_parent_account_id",
                schema: "accounting",
                table: "accounts",
                column: "parent_account_id",
                principalSchema: "accounting",
                principalTable: "accounts",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_activity_event_schema_definitions_tracking_purpose_definiti",
                schema: "telemetry",
                table: "activity_event_schema_definitions",
                column: "purpose_definition_id",
                principalSchema: "telemetry",
                principalTable: "tracking_purpose_definitions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_ad_account_users_ad_accounts_ad_account_id",
                schema: "ads",
                table: "ad_account_users",
                column: "ad_account_id",
                principalSchema: "ads",
                principalTable: "ad_accounts",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_ad_accounts_business_managers_business_manager_id",
                schema: "ads",
                table: "ad_accounts",
                column: "business_manager_id",
                principalSchema: "ads",
                principalTable: "business_managers",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_ad_billing_events_ad_accounts_ad_account_id",
                schema: "ads",
                table: "ad_billing_events",
                column: "ad_account_id",
                principalSchema: "ads",
                principalTable: "ad_accounts",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_ad_creatives_ad_accounts_ad_account_id",
                schema: "ads",
                table: "ad_creatives",
                column: "ad_account_id",
                principalSchema: "ads",
                principalTable: "ad_accounts",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_ad_invoice_lines_ad_invoices_ad_invoice_id",
                schema: "ads",
                table: "ad_invoice_lines",
                column: "ad_invoice_id",
                principalSchema: "ads",
                principalTable: "ad_invoices",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_ad_invoices_ad_accounts_ad_account_id",
                schema: "ads",
                table: "ad_invoices",
                column: "ad_account_id",
                principalSchema: "ads",
                principalTable: "ad_accounts",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_ad_placements_ad_sets_ad_set_id",
                schema: "ads",
                table: "ad_placements",
                column: "ad_set_id",
                principalSchema: "ads",
                principalTable: "ad_sets",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_ad_sets_campaigns_campaign_id",
                schema: "ads",
                table: "ad_sets",
                column: "campaign_id",
                principalSchema: "ads",
                principalTable: "campaigns",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_ad_sets_targeting_specs_targeting_spec_id",
                schema: "ads",
                table: "ad_sets",
                column: "targeting_spec_id",
                principalSchema: "ads",
                principalTable: "targeting_specs",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_administrator_profiles_user_profiles_profile_id",
                schema: "profiles",
                table: "administrator_profiles",
                column: "profile_id",
                principalSchema: "profiles",
                principalTable: "user_profiles",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_ads_ad_creatives_creative_id",
                schema: "ads",
                table: "ads",
                column: "creative_id",
                principalSchema: "ads",
                principalTable: "ad_creatives",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_ads_ad_sets_ad_set_id",
                schema: "ads",
                table: "ads",
                column: "ad_set_id",
                principalSchema: "ads",
                principalTable: "ad_sets",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_appointment_bookings_appointments_appointment_id",
                schema: "scheduling",
                table: "appointment_bookings",
                column: "appointment_id",
                principalSchema: "clinical",
                principalTable: "appointments",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_appointment_bookings_bookable_slots_bookable_slot_id",
                schema: "scheduling",
                table: "appointment_bookings",
                column: "bookable_slot_id",
                principalSchema: "scheduling",
                principalTable: "bookable_slots",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_appointment_reminders_appointment_bookings_booking_id",
                schema: "scheduling",
                table: "appointment_reminders",
                column: "booking_id",
                principalSchema: "scheduling",
                principalTable: "appointment_bookings",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_artifacts_service_components_service_component_id",
                schema: "platform_ops",
                table: "artifacts",
                column: "service_component_id",
                principalSchema: "platform_ops",
                principalTable: "service_components",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_assertion_results_test_assertions_test_assertion_id",
                schema: "qa_lab",
                table: "assertion_results",
                column: "test_assertion_id",
                principalSchema: "qa_lab",
                principalTable: "test_assertions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_assertion_results_test_case_results_test_case_result_id",
                schema: "qa_lab",
                table: "assertion_results",
                column: "test_case_result_id",
                principalSchema: "qa_lab",
                principalTable: "test_case_results",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_asset_depreciations_assets_asset_id",
                schema: "accounting",
                table: "asset_depreciations",
                column: "asset_id",
                principalSchema: "accounting",
                principalTable: "assets",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_attribution_settings_ad_accounts_ad_account_id",
                schema: "ads",
                table: "attribution_settings",
                column: "ad_account_id",
                principalSchema: "ads",
                principalTable: "ad_accounts",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_authentication_credentials_users_user_id",
                schema: "iam",
                table: "authentication_credentials",
                column: "user_id",
                principalSchema: "iam",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_availability_exceptions_schedulable_resources_resource_id",
                schema: "scheduling",
                table: "availability_exceptions",
                column: "resource_id",
                principalSchema: "scheduling",
                principalTable: "schedulable_resources",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_availability_slots_practitioner_schedules_schedule_id",
                schema: "clinical_ext",
                table: "availability_slots",
                column: "schedule_id",
                principalSchema: "clinical_ext",
                principalTable: "practitioner_schedules",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_bill_lines_bills_bill_id",
                schema: "billing",
                table: "bill_lines",
                column: "bill_id",
                principalSchema: "billing",
                principalTable: "bills",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_bills_vendors_vendor_id",
                schema: "billing",
                table: "bills",
                column: "vendor_id",
                principalSchema: "billing",
                principalTable: "vendors",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_bookable_slots_schedulable_resources_resource_id",
                schema: "scheduling",
                table: "bookable_slots",
                column: "resource_id",
                principalSchema: "scheduling",
                principalTable: "schedulable_resources",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_bookable_slots_schedule_templates_schedule_template_id",
                schema: "scheduling",
                table: "bookable_slots",
                column: "schedule_template_id",
                principalSchema: "scheduling",
                principalTable: "schedule_templates",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_booking_cancellations_appointment_bookings_booking_id",
                schema: "scheduling",
                table: "booking_cancellations",
                column: "booking_id",
                principalSchema: "scheduling",
                principalTable: "appointment_bookings",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_booking_reschedules_appointment_bookings_booking_id",
                schema: "scheduling",
                table: "booking_reschedules",
                column: "booking_id",
                principalSchema: "scheduling",
                principalTable: "appointment_bookings",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_branch_memberships_branches_branch_id",
                schema: "directory",
                table: "branch_memberships",
                column: "branch_id",
                principalSchema: "directory",
                principalTable: "branches",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_branch_memberships_tenant_memberships_tenant_membership_id",
                schema: "directory",
                table: "branch_memberships",
                column: "tenant_membership_id",
                principalSchema: "directory",
                principalTable: "tenant_memberships",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_branches_tenants_tenant_id",
                schema: "directory",
                table: "branches",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_broker_carrier_agreements_insurance_brokers_insurance_broke",
                schema: "insurance",
                table: "broker_carrier_agreements",
                column: "insurance_broker_id",
                principalSchema: "insurance",
                principalTable: "insurance_brokers",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_broker_carrier_agreements_insurance_carriers_insurance_carr",
                schema: "insurance",
                table: "broker_carrier_agreements",
                column: "insurance_carrier_id",
                principalSchema: "insurance",
                principalTable: "insurance_carriers",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_broker_clients_insurance_brokers_insurance_broker_id",
                schema: "insurance",
                table: "broker_clients",
                column: "insurance_broker_id",
                principalSchema: "insurance",
                principalTable: "insurance_brokers",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_broker_commission_statements_broker_carrier_agreements_brok",
                schema: "insurance",
                table: "broker_commission_statements",
                column: "broker_carrier_agreement_id",
                principalSchema: "insurance",
                principalTable: "broker_carrier_agreements",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_broker_commission_statements_insurance_brokers_insurance_br",
                schema: "insurance",
                table: "broker_commission_statements",
                column: "insurance_broker_id",
                principalSchema: "insurance",
                principalTable: "insurance_brokers",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_budget_lines_budgets_budget_id",
                schema: "billing",
                table: "budget_lines",
                column: "budget_id",
                principalSchema: "billing",
                principalTable: "budgets",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_campaigns_ad_accounts_ad_account_id",
                schema: "ads",
                table: "campaigns",
                column: "ad_account_id",
                principalSchema: "ads",
                principalTable: "ad_accounts",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_care_plan_activities_care_plans_care_plan_id",
                schema: "chart",
                table: "care_plan_activities",
                column: "care_plan_id",
                principalSchema: "chart",
                principalTable: "care_plans",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_care_spaces_care_spaces_parent_space_id",
                schema: "practice",
                table: "care_spaces",
                column: "parent_space_id",
                principalSchema: "practice",
                principalTable: "care_spaces",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_care_spaces_clinical_units_clinical_unit_id",
                schema: "practice",
                table: "care_spaces",
                column: "clinical_unit_id",
                principalSchema: "practice",
                principalTable: "clinical_units",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_care_spaces_practice_sites_practice_site_id",
                schema: "practice",
                table: "care_spaces",
                column: "practice_site_id",
                principalSchema: "practice",
                principalTable: "practice_sites",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_care_team_members_care_teams_care_team_id",
                schema: "clinical_ext",
                table: "care_team_members",
                column: "care_team_id",
                principalSchema: "clinical_ext",
                principalTable: "care_teams",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_catalog_concepts_code_system_versions_code_system_version_id",
                schema: "terminology",
                table: "catalog_concepts",
                column: "code_system_version_id",
                principalSchema: "terminology",
                principalTable: "code_system_versions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_catalog_import_batches_terminology_sources_source_id",
                schema: "terminology",
                table: "catalog_import_batches",
                column: "source_id",
                principalSchema: "terminology",
                principalTable: "terminology_sources",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_chart_template_assignments_specialty_chart_templates_templa",
                schema: "chart",
                table: "chart_template_assignments",
                column: "template_id",
                principalSchema: "chart",
                principalTable: "specialty_chart_templates",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_claim_adjudication_versions_insurance_claims_insurance_clai",
                schema: "insurance",
                table: "claim_adjudication_versions",
                column: "insurance_claim_id",
                principalSchema: "insurance",
                principalTable: "insurance_claims",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_claim_appeal_decisions_claim_disputes_claim_dispute_id",
                schema: "insurance",
                table: "claim_appeal_decisions",
                column: "claim_dispute_id",
                principalSchema: "insurance",
                principalTable: "claim_disputes",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_claim_disputes_insurance_claims_insurance_claim_id",
                schema: "insurance",
                table: "claim_disputes",
                column: "insurance_claim_id",
                principalSchema: "insurance",
                principalTable: "insurance_claims",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_claim_line_adjudications_claim_adjudication_versions_claim_",
                schema: "insurance",
                table: "claim_line_adjudications",
                column: "claim_adjudication_version_id",
                principalSchema: "insurance",
                principalTable: "claim_adjudication_versions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_claim_line_adjudications_insurance_claim_lines_insurance_cl",
                schema: "insurance",
                table: "claim_line_adjudications",
                column: "insurance_claim_line_id",
                principalSchema: "insurance",
                principalTable: "insurance_claim_lines",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_claim_lines_insurance_claims_claim_id",
                schema: "billing",
                table: "claim_lines",
                column: "claim_id",
                principalSchema: "billing",
                principalTable: "insurance_claims",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_clinical_alerts_cds_rules_rule_id",
                schema: "clinical_ext",
                table: "clinical_alerts",
                column: "rule_id",
                principalSchema: "clinical_ext",
                principalTable: "cds_rules",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_clinical_note_signatures_clinical_note_versions_clinical_no",
                schema: "chart",
                table: "clinical_note_signatures",
                column: "clinical_note_version_id",
                principalSchema: "chart",
                principalTable: "clinical_note_versions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_clinical_note_versions_clinical_note_versions_supersedes_ve",
                schema: "chart",
                table: "clinical_note_versions",
                column: "supersedes_version_id",
                principalSchema: "chart",
                principalTable: "clinical_note_versions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_clinical_units_clinical_units_parent_unit_id",
                schema: "practice",
                table: "clinical_units",
                column: "parent_unit_id",
                principalSchema: "practice",
                principalTable: "clinical_units",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_clinical_units_practice_sites_practice_site_id",
                schema: "practice",
                table: "clinical_units",
                column: "practice_site_id",
                principalSchema: "practice",
                principalTable: "practice_sites",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_code_system_versions_code_systems_code_system_id",
                schema: "terminology",
                table: "code_system_versions",
                column: "code_system_id",
                principalSchema: "terminology",
                principalTable: "code_systems",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_code_systems_terminology_sources_source_id",
                schema: "terminology",
                table: "code_systems",
                column: "source_id",
                principalSchema: "terminology",
                principalTable: "terminology_sources",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_component_tools_service_components_service_component_id",
                schema: "platform_ops",
                table: "component_tools",
                column: "service_component_id",
                principalSchema: "platform_ops",
                principalTable: "service_components",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_concept_properties_catalog_concepts_concept_id",
                schema: "terminology",
                table: "concept_properties",
                column: "concept_id",
                principalSchema: "terminology",
                principalTable: "catalog_concepts",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_conditions_encounters_encounter_id",
                schema: "clinical",
                table: "conditions",
                column: "encounter_id",
                principalSchema: "clinical",
                principalTable: "encounters",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_consent_provisions_consents_consent_id",
                schema: "consent",
                table: "consent_provisions",
                column: "consent_id",
                principalSchema: "consent",
                principalTable: "consents",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_context_collection_runs_context_agents_agent_id",
                schema: "health_context",
                table: "context_collection_runs",
                column: "agent_id",
                principalSchema: "health_context",
                principalTable: "context_agents",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_context_collection_runs_country_context_schedules_schedule_",
                schema: "health_context",
                table: "context_collection_runs",
                column: "schedule_id",
                principalSchema: "health_context",
                principalTable: "country_context_schedules",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_context_fact_evidence_context_source_observations_source_ob",
                schema: "health_context",
                table: "context_fact_evidence",
                column: "source_observation_id",
                principalSchema: "health_context",
                principalTable: "context_source_observations",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_context_fact_evidence_health_context_facts_health_context_f",
                schema: "health_context",
                table: "context_fact_evidence",
                column: "health_context_fact_id",
                principalSchema: "health_context",
                principalTable: "health_context_facts",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_context_quality_reviews_country_health_context_versions_con",
                schema: "health_context",
                table: "context_quality_reviews",
                column: "context_version_id",
                principalSchema: "health_context",
                principalTable: "country_health_context_versions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_context_source_observations_context_collection_runs_collect",
                schema: "health_context",
                table: "context_source_observations",
                column: "collection_run_id",
                principalSchema: "health_context",
                principalTable: "context_collection_runs",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_context_source_observations_health_context_sources_source_id",
                schema: "health_context",
                table: "context_source_observations",
                column: "source_id",
                principalSchema: "health_context",
                principalTable: "health_context_sources",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_contract_documents_contracts_contract_id",
                schema: "erp",
                table: "contract_documents",
                column: "contract_id",
                principalSchema: "erp",
                principalTable: "contracts",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_contract_line_items_contracts_contract_id",
                schema: "erp",
                table: "contract_line_items",
                column: "contract_id",
                principalSchema: "erp",
                principalTable: "contracts",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_contract_milestones_contracts_contract_id",
                schema: "erp",
                table: "contract_milestones",
                column: "contract_id",
                principalSchema: "erp",
                principalTable: "contracts",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_contract_parties_contracts_contract_id",
                schema: "erp",
                table: "contract_parties",
                column: "contract_id",
                principalSchema: "erp",
                principalTable: "contracts",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_contract_webhook_subscriptions_integration_contracts_integr",
                schema: "integrations",
                table: "contract_webhook_subscriptions",
                column: "integration_contract_id",
                principalSchema: "integrations",
                principalTable: "integration_contracts",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_conversion_attributions_pixel_events_pixel_event_id",
                schema: "ads",
                table: "conversion_attributions",
                column: "pixel_event_id",
                principalSchema: "ads",
                principalTable: "pixel_events",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_conversion_events_funnel_definitions_funnel_definition_id",
                schema: "telemetry",
                table: "conversion_events",
                column: "funnel_definition_id",
                principalSchema: "telemetry",
                principalTable: "funnel_definitions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_conversion_events_session_journeys_session_journey_id",
                schema: "telemetry",
                table: "conversion_events",
                column: "session_journey_id",
                principalSchema: "telemetry",
                principalTable: "session_journeys",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_cost_center_maps_cost_centers_cost_center_id",
                schema: "accounting",
                table: "cost_center_maps",
                column: "cost_center_id",
                principalSchema: "accounting",
                principalTable: "cost_centers",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_country_context_schedules_context_agents_agent_id",
                schema: "health_context",
                table: "country_context_schedules",
                column: "agent_id",
                principalSchema: "health_context",
                principalTable: "context_agents",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_country_health_context_versions_context_collection_runs_col",
                schema: "health_context",
                table: "country_health_context_versions",
                column: "collection_run_id",
                principalSchema: "health_context",
                principalTable: "context_collection_runs",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_country_health_context_versions_country_health_contexts_cou",
                schema: "health_context",
                table: "country_health_context_versions",
                column: "country_health_context_id",
                principalSchema: "health_context",
                principalTable: "country_health_contexts",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_coverage_dependents_patient_coverages_patient_coverage_id",
                schema: "insurance",
                table: "coverage_dependents",
                column: "patient_coverage_id",
                principalSchema: "insurance",
                principalTable: "patient_coverages",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_coverage_eligibility_requests_patient_coverages_patient_cov",
                schema: "insurance",
                table: "coverage_eligibility_requests",
                column: "patient_coverage_id",
                principalSchema: "insurance",
                principalTable: "patient_coverages",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_coverage_eligibility_responses_coverage_eligibility_request",
                schema: "insurance",
                table: "coverage_eligibility_responses",
                column: "coverage_eligibility_request_id",
                principalSchema: "insurance",
                principalTable: "coverage_eligibility_requests",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_creative_assets_ad_creatives_ad_creative_id",
                schema: "ads",
                table: "creative_assets",
                column: "ad_creative_id",
                principalSchema: "ads",
                principalTable: "ad_creatives",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_custom_audiences_ad_accounts_ad_account_id",
                schema: "ads",
                table: "custom_audiences",
                column: "ad_account_id",
                principalSchema: "ads",
                principalTable: "ad_accounts",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_custom_audiences_custom_audiences_lookalike_source_audience",
                schema: "ads",
                table: "custom_audiences",
                column: "lookalike_source_audience_id",
                principalSchema: "ads",
                principalTable: "custom_audiences",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_custom_audiences_tracking_pixels_data_source_pixel_id",
                schema: "ads",
                table: "custom_audiences",
                column: "data_source_pixel_id",
                principalSchema: "ads",
                principalTable: "tracking_pixels",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_dashboard_widgets_dashboards_dashboard_id",
                schema: "reporting",
                table: "dashboard_widgets",
                column: "dashboard_id",
                principalSchema: "reporting",
                principalTable: "dashboards",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_dashboard_widgets_report_definitions_report_definition_id",
                schema: "reporting",
                table: "dashboard_widgets",
                column: "report_definition_id",
                principalSchema: "reporting",
                principalTable: "report_definitions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_dead_letter_jobs_message_queues_queue_id",
                schema: "messaging",
                table: "dead_letter_jobs",
                column: "queue_id",
                principalSchema: "messaging",
                principalTable: "message_queues",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_dead_letter_jobs_queued_jobs_original_job_id",
                schema: "messaging",
                table: "dead_letter_jobs",
                column: "original_job_id",
                principalSchema: "messaging",
                principalTable: "queued_jobs",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_delegated_access_approval_requests_practitioner_delegate_as",
                table: "delegated_access_approval_requests",
                column: "practitioner_delegate_assignment_id",
                principalTable: "practitioner_delegate_assignments",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_delegated_access_grants_practitioner_delegate_assignments_p",
                table: "delegated_access_grants",
                column: "practitioner_delegate_assignment_id",
                principalTable: "practitioner_delegate_assignments",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_delegated_permission_set_items_delegated_permission_sets_de",
                table: "delegated_permission_set_items",
                column: "delegated_permission_set_id",
                principalTable: "delegated_permission_sets",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_delegation_events_practitioner_delegate_assignments_practit",
                table: "delegation_events",
                column: "practitioner_delegate_assignment_id",
                principalTable: "practitioner_delegate_assignments",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_delivery_proofs_shipments_shipment_id",
                schema: "tracking",
                table: "delivery_proofs",
                column: "shipment_id",
                principalSchema: "tracking",
                principalTable: "shipments",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_delivery_receipts_notification_deliveries_delivery_id",
                schema: "messaging",
                table: "delivery_receipts",
                column: "delivery_id",
                principalSchema: "messaging",
                principalTable: "notification_deliveries",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_delivery_status_snapshots_ad_accounts_ad_account_id",
                schema: "ads",
                table: "delivery_status_snapshots",
                column: "ad_account_id",
                principalSchema: "ads",
                principalTable: "ad_accounts",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_departments_departments_parent_department_id",
                schema: "erp",
                table: "departments",
                column: "parent_department_id",
                principalSchema: "erp",
                principalTable: "departments",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_deployments_artifacts_artifact_id",
                schema: "platform_ops",
                table: "deployments",
                column: "artifact_id",
                principalSchema: "platform_ops",
                principalTable: "artifacts",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_deployments_service_components_service_component_id",
                schema: "platform_ops",
                table: "deployments",
                column: "service_component_id",
                principalSchema: "platform_ops",
                principalTable: "service_components",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_devices_users_user_id",
                schema: "iam",
                table: "devices",
                column: "user_id",
                principalSchema: "iam",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_diagnostic_equipment_diagnostic_unit_sites_diagnostic_unit_",
                schema: "organization_extensions",
                table: "diagnostic_equipment",
                column: "diagnostic_unit_site_id",
                principalSchema: "organization_extensions",
                principalTable: "diagnostic_unit_sites",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_diagnostic_price_schedules_diagnostic_units_diagnostic_unit",
                schema: "organization_extensions",
                table: "diagnostic_price_schedules",
                column: "diagnostic_unit_id",
                principalSchema: "organization_extensions",
                principalTable: "diagnostic_units",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_diagnostic_release_events_diagnostic_report_versions_diagno",
                schema: "diagnostics",
                table: "diagnostic_release_events",
                column: "diagnostic_report_version_id",
                principalSchema: "diagnostics",
                principalTable: "diagnostic_report_versions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_diagnostic_report_files_diagnostic_report_versions_diagnost",
                schema: "diagnostics",
                table: "diagnostic_report_files",
                column: "diagnostic_report_version_id",
                principalSchema: "diagnostics",
                principalTable: "diagnostic_report_versions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_diagnostic_report_results_diagnostic_report_versions_diagno",
                schema: "diagnostics",
                table: "diagnostic_report_results",
                column: "diagnostic_report_version_id",
                principalSchema: "diagnostics",
                principalTable: "diagnostic_report_versions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_diagnostic_report_versions_diagnostic_report_versions_super",
                schema: "diagnostics",
                table: "diagnostic_report_versions",
                column: "supersedes_version_id",
                principalSchema: "diagnostics",
                principalTable: "diagnostic_report_versions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_diagnostic_reports_service_requests_service_request_id",
                schema: "clinical",
                table: "diagnostic_reports",
                column: "service_request_id",
                principalSchema: "clinical",
                principalTable: "service_requests",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_diagnostic_study_offerings_diagnostic_units_diagnostic_unit",
                schema: "organization_extensions",
                table: "diagnostic_study_offerings",
                column: "diagnostic_unit_id",
                principalSchema: "organization_extensions",
                principalTable: "diagnostic_units",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_diagnostic_study_prices_diagnostic_price_schedules_price_sc",
                schema: "organization_extensions",
                table: "diagnostic_study_prices",
                column: "price_schedule_id",
                principalSchema: "organization_extensions",
                principalTable: "diagnostic_price_schedules",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_diagnostic_study_prices_diagnostic_study_offerings_diagnost",
                schema: "organization_extensions",
                table: "diagnostic_study_prices",
                column: "diagnostic_study_offering_id",
                principalSchema: "organization_extensions",
                principalTable: "diagnostic_study_offerings",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_diagnostic_unit_accreditations_diagnostic_units_diagnostic_",
                schema: "organization_extensions",
                table: "diagnostic_unit_accreditations",
                column: "diagnostic_unit_id",
                principalSchema: "organization_extensions",
                principalTable: "diagnostic_units",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_diagnostic_unit_practitioner_assignments_diagnostic_units_d",
                schema: "organization_extensions",
                table: "diagnostic_unit_practitioner_assignments",
                column: "diagnostic_unit_id",
                principalSchema: "organization_extensions",
                principalTable: "diagnostic_units",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_diagnostic_unit_sites_diagnostic_units_diagnostic_unit_id",
                schema: "organization_extensions",
                table: "diagnostic_unit_sites",
                column: "diagnostic_unit_id",
                principalSchema: "organization_extensions",
                principalTable: "diagnostic_units",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_diagnostic_unit_specialties_diagnostic_units_diagnostic_uni",
                schema: "organization_extensions",
                table: "diagnostic_unit_specialties",
                column: "diagnostic_unit_id",
                principalSchema: "organization_extensions",
                principalTable: "diagnostic_units",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_document_record_files_document_records_document_record_id",
                schema: "chart",
                table: "document_record_files",
                column: "document_record_id",
                principalSchema: "chart",
                principalTable: "document_records",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_dynamic_enum_bindings_dynamic_enum_definitions_dynamic_enum",
                schema: "system_context",
                table: "dynamic_enum_bindings",
                column: "dynamic_enum_definition_id",
                principalSchema: "system_context",
                principalTable: "dynamic_enum_definitions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_dynamic_enum_bindings_system_contexts_system_context_id",
                schema: "system_context",
                table: "dynamic_enum_bindings",
                column: "system_context_id",
                principalSchema: "system_context",
                principalTable: "system_contexts",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_dynamic_enum_options_dynamic_enum_versions_dynamic_enum_ver",
                schema: "system_context",
                table: "dynamic_enum_options",
                column: "dynamic_enum_version_id",
                principalSchema: "system_context",
                principalTable: "dynamic_enum_versions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_dynamic_enum_versions_dynamic_enum_definitions_dynamic_enum",
                schema: "system_context",
                table: "dynamic_enum_versions",
                column: "dynamic_enum_definition_id",
                principalSchema: "system_context",
                principalTable: "dynamic_enum_definitions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_dynamic_field_sections_dynamic_field_sections_parent_sectio",
                schema: "forms",
                table: "dynamic_field_sections",
                column: "parent_section_id",
                principalSchema: "forms",
                principalTable: "dynamic_field_sections",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_emergency_staff_profiles_user_profiles_profile_id",
                schema: "profiles",
                table: "emergency_staff_profiles",
                column: "profile_id",
                principalSchema: "profiles",
                principalTable: "user_profiles",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_employee_assignments_employment_records_employment_record_id",
                schema: "erp",
                table: "employee_assignments",
                column: "employment_record_id",
                principalSchema: "erp",
                principalTable: "employment_records",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_employee_payments_employees_employee_id",
                schema: "accounting",
                table: "employee_payments",
                column: "employee_id",
                principalSchema: "accounting",
                principalTable: "employees",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_employee_payments_journal_transactions_transaction_id",
                schema: "accounting",
                table: "employee_payments",
                column: "transaction_id",
                principalSchema: "accounting",
                principalTable: "journal_transactions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_employment_records_contracts_contract_id",
                schema: "erp",
                table: "employment_records",
                column: "contract_id",
                principalSchema: "erp",
                principalTable: "contracts",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_employment_records_departments_department_id",
                schema: "erp",
                table: "employment_records",
                column: "department_id",
                principalSchema: "erp",
                principalTable: "departments",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_employment_records_positions_position_id",
                schema: "erp",
                table: "employment_records",
                column: "position_id",
                principalSchema: "erp",
                principalTable: "positions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_encounter_locations_encounters_encounter_id",
                schema: "clinical",
                table: "encounter_locations",
                column: "encounter_id",
                principalSchema: "clinical",
                principalTable: "encounters",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_encounter_participants_encounters_encounter_id",
                schema: "clinical",
                table: "encounter_participants",
                column: "encounter_id",
                principalSchema: "clinical",
                principalTable: "encounters",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_encounters_appointments_appointment_id",
                schema: "clinical",
                table: "encounters",
                column: "appointment_id",
                principalSchema: "clinical",
                principalTable: "appointments",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_encounters_care_episodes_episode_id",
                schema: "clinical",
                table: "encounters",
                column: "episode_id",
                principalSchema: "clinical",
                principalTable: "care_episodes",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_entity_registry_data_classifications_classification_id",
                schema: "system_ops",
                table: "entity_registry",
                column: "classification_id",
                principalSchema: "system_ops",
                principalTable: "data_classifications",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_entity_registry_data_domains_domain_id",
                schema: "system_ops",
                table: "entity_registry",
                column: "domain_id",
                principalSchema: "system_ops",
                principalTable: "data_domains",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_eta_estimates_shipments_shipment_id",
                schema: "tracking",
                table: "eta_estimates",
                column: "shipment_id",
                principalSchema: "tracking",
                principalTable: "shipments",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_eta_estimates_trackable_subjects_trackable_subject_id",
                schema: "tracking",
                table: "eta_estimates",
                column: "trackable_subject_id",
                principalSchema: "tracking",
                principalTable: "trackable_subjects",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_event_deliveries_domain_events_domain_event_id",
                schema: "messaging",
                table: "event_deliveries",
                column: "domain_event_id",
                principalSchema: "messaging",
                principalTable: "domain_events",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_event_deliveries_event_subscriptions_subscription_id",
                schema: "messaging",
                table: "event_deliveries",
                column: "subscription_id",
                principalSchema: "messaging",
                principalTable: "event_subscriptions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_extension_target_policies_field_definition_sets_definition_",
                schema: "forms",
                table: "extension_target_policies",
                column: "definition_set_id",
                principalSchema: "forms",
                principalTable: "field_definition_sets",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_federated_identities_identity_providers_provider_id",
                schema: "auth_providers",
                table: "federated_identities",
                column: "provider_id",
                principalSchema: "auth_providers",
                principalTable: "identity_providers",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_federated_login_attempts_identity_providers_provider_id",
                schema: "auth_providers",
                table: "federated_login_attempts",
                column: "provider_id",
                principalSchema: "auth_providers",
                principalTable: "identity_providers",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_field_assignments_dynamic_field_sections_section_id",
                schema: "forms",
                table: "field_assignments",
                column: "section_id",
                principalSchema: "forms",
                principalTable: "dynamic_field_sections",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_field_definition_set_versions_field_definition_sets_definit",
                schema: "forms",
                table: "field_definition_set_versions",
                column: "definition_set_id",
                principalSchema: "forms",
                principalTable: "field_definition_sets",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_field_permissions_roles_role_id",
                schema: "authz",
                table: "field_permissions",
                column: "role_id",
                principalSchema: "authz",
                principalTable: "roles",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_field_registry_anonymization_rules_anonymization_rule_id",
                schema: "system_ops",
                table: "field_registry",
                column: "anonymization_rule_id",
                principalSchema: "system_ops",
                principalTable: "anonymization_rules",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_field_registry_data_classifications_classification_id",
                schema: "system_ops",
                table: "field_registry",
                column: "classification_id",
                principalSchema: "system_ops",
                principalTable: "data_classifications",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_field_registry_entity_registry_entity_registry_id",
                schema: "system_ops",
                table: "field_registry",
                column: "entity_registry_id",
                principalSchema: "system_ops",
                principalTable: "entity_registry",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_field_set_members_field_definition_set_versions_definition_",
                schema: "forms",
                table: "field_set_members",
                column: "definition_set_version_id",
                principalSchema: "forms",
                principalTable: "field_definition_set_versions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_field_value_audit_field_values_field_value_id",
                schema: "forms",
                table: "field_value_audit",
                column: "field_value_id",
                principalSchema: "forms",
                principalTable: "field_values",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_field_values_field_assignments_assignment_id",
                schema: "forms",
                table: "field_values",
                column: "assignment_id",
                principalSchema: "forms",
                principalTable: "field_assignments",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_field_values_field_values_supersedes_value_id",
                schema: "forms",
                table: "field_values",
                column: "supersedes_value_id",
                principalSchema: "forms",
                principalTable: "field_values",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_field_values_form_instances_form_instance_id",
                schema: "forms",
                table: "field_values",
                column: "form_instance_id",
                principalSchema: "forms",
                principalTable: "form_instances",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_file_links_files_file_id",
                schema: "common",
                table: "file_links",
                column: "file_id",
                principalSchema: "common",
                principalTable: "files",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_file_versions_files_file_id",
                schema: "common",
                table: "file_versions",
                column: "file_id",
                principalSchema: "common",
                principalTable: "files",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_fiscal_periods_fiscal_years_fiscal_year_id",
                schema: "accounting",
                table: "fiscal_periods",
                column: "fiscal_year_id",
                principalSchema: "accounting",
                principalTable: "fiscal_years",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_gateway_connections_payment_gateways_gateway_id",
                schema: "payments",
                table: "gateway_connections",
                column: "gateway_id",
                principalSchema: "payments",
                principalTable: "payment_gateways",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_gateway_settlements_payment_gateways_gateway_id",
                schema: "payments",
                table: "gateway_settlements",
                column: "gateway_id",
                principalSchema: "payments",
                principalTable: "payment_gateways",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_geofence_events_geofences_geofence_id",
                schema: "geo",
                table: "geofence_events",
                column: "geofence_id",
                principalSchema: "geo",
                principalTable: "geofences",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_geofence_events_tracked_subjects_tracked_subject_id",
                schema: "geo",
                table: "geofence_events",
                column: "tracked_subject_id",
                principalSchema: "geo",
                principalTable: "tracked_subjects",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_health_check_runs_deployments_deployment_id",
                schema: "platform_ops",
                table: "health_check_runs",
                column: "deployment_id",
                principalSchema: "platform_ops",
                principalTable: "deployments",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_health_check_runs_health_checks_health_check_id",
                schema: "platform_ops",
                table: "health_check_runs",
                column: "health_check_id",
                principalSchema: "platform_ops",
                principalTable: "health_checks",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_health_checks_service_components_service_component_id",
                schema: "platform_ops",
                table: "health_checks",
                column: "service_component_id",
                principalSchema: "platform_ops",
                principalTable: "service_components",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_health_context_facts_country_health_context_versions_contex",
                schema: "health_context",
                table: "health_context_facts",
                column: "context_version_id",
                principalSchema: "health_context",
                principalTable: "country_health_context_versions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_health_incidents_health_checks_health_check_id",
                schema: "platform_ops",
                table: "health_incidents",
                column: "health_check_id",
                principalSchema: "platform_ops",
                principalTable: "health_checks",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_health_incidents_service_components_service_component_id",
                schema: "platform_ops",
                table: "health_incidents",
                column: "service_component_id",
                principalSchema: "platform_ops",
                principalTable: "service_components",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_health_practitioner_profiles_user_profiles_profile_id",
                schema: "profiles",
                table: "health_practitioner_profiles",
                column: "profile_id",
                principalSchema: "profiles",
                principalTable: "user_profiles",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_healthcare_services_practices_practice_id",
                schema: "practice",
                table: "healthcare_services",
                column: "practice_id",
                principalSchema: "practice",
                principalTable: "practices",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_hospital_service_lines_hospitals_hospital_id",
                schema: "organization_extensions",
                table: "hospital_service_lines",
                column: "hospital_id",
                principalSchema: "organization_extensions",
                principalTable: "hospitals",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_identity_assertions_identity_verification_cases_identity_ve",
                schema: "identity_assurance",
                table: "identity_assertions",
                column: "identity_verification_case_id",
                principalSchema: "identity_assurance",
                principalTable: "identity_verification_cases",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_identity_authority_endpoints_identity_authorities_identity_",
                schema: "identity_assurance",
                table: "identity_authority_endpoints",
                column: "identity_authority_id",
                principalSchema: "identity_assurance",
                principalTable: "identity_authorities",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_identity_check_results_identity_checks_identity_check_id",
                schema: "identity_assurance",
                table: "identity_check_results",
                column: "identity_check_id",
                principalSchema: "identity_assurance",
                principalTable: "identity_checks",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_identity_checks_identity_verification_cases_identity_verifi",
                schema: "identity_assurance",
                table: "identity_checks",
                column: "identity_verification_case_id",
                principalSchema: "identity_assurance",
                principalTable: "identity_verification_cases",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_identity_evidence_records_identity_verification_cases_ident",
                schema: "identity_assurance",
                table: "identity_evidence_records",
                column: "identity_verification_case_id",
                principalSchema: "identity_assurance",
                principalTable: "identity_verification_cases",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_identity_fraud_signals_identity_verification_cases_identity",
                schema: "identity_assurance",
                table: "identity_fraud_signals",
                column: "identity_verification_case_id",
                principalSchema: "identity_assurance",
                principalTable: "identity_verification_cases",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_identity_manual_review_cases_identity_verification_cases_id",
                schema: "identity_assurance",
                table: "identity_manual_review_cases",
                column: "identity_verification_case_id",
                principalSchema: "identity_assurance",
                principalTable: "identity_verification_cases",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_identity_verification_attempts_identity_verification_cases_",
                schema: "identity_assurance",
                table: "identity_verification_attempts",
                column: "identity_verification_case_id",
                principalSchema: "identity_assurance",
                principalTable: "identity_verification_cases",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_identity_verification_cases_identity_verification_policies_",
                schema: "identity_assurance",
                table: "identity_verification_cases",
                column: "identity_verification_policy_id",
                principalSchema: "identity_assurance",
                principalTable: "identity_verification_policies",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_imaging_instances_imaging_series_imaging_series_id",
                schema: "diagnostics",
                table: "imaging_instances",
                column: "imaging_series_id",
                principalSchema: "diagnostics",
                principalTable: "imaging_series",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_imaging_series_imaging_studies_imaging_study_id",
                schema: "diagnostics",
                table: "imaging_series",
                column: "imaging_study_id",
                principalSchema: "diagnostics",
                principalTable: "imaging_studies",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_imaging_studies_imaging_endpoints_imaging_endpoint_id",
                schema: "diagnostics",
                table: "imaging_studies",
                column: "imaging_endpoint_id",
                principalSchema: "diagnostics",
                principalTable: "imaging_endpoints",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_inbound_messages_provider_connections_connection_id",
                schema: "integrations",
                table: "inbound_messages",
                column: "connection_id",
                principalSchema: "integrations",
                principalTable: "provider_connections",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_insights_daily_ad_accounts_ad_account_id",
                schema: "ads",
                table: "insights_daily",
                column: "ad_account_id",
                principalSchema: "ads",
                principalTable: "ad_accounts",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_insurance_claim_lines_insurance_claims_insurance_claim_id",
                schema: "insurance",
                table: "insurance_claim_lines",
                column: "insurance_claim_id",
                principalSchema: "insurance",
                principalTable: "insurance_claims",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_insurance_claims_insurance_carriers_insurance_carrier_id",
                schema: "insurance",
                table: "insurance_claims",
                column: "insurance_carrier_id",
                principalSchema: "insurance",
                principalTable: "insurance_carriers",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_insurance_claims_patient_coverages_patient_coverage_id",
                schema: "insurance",
                table: "insurance_claims",
                column: "patient_coverage_id",
                principalSchema: "insurance",
                principalTable: "patient_coverages",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_insurance_plan_benefits_insurance_plans_insurance_plan_id",
                schema: "insurance",
                table: "insurance_plan_benefits",
                column: "insurance_plan_id",
                principalSchema: "insurance",
                principalTable: "insurance_plans",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_insurance_plans_insurance_products_insurance_product_id",
                schema: "insurance",
                table: "insurance_plans",
                column: "insurance_product_id",
                principalSchema: "insurance",
                principalTable: "insurance_products",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_insurance_products_insurance_carriers_insurance_carrier_id",
                schema: "insurance",
                table: "insurance_products",
                column: "insurance_carrier_id",
                principalSchema: "insurance",
                principalTable: "insurance_carriers",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_insurance_reconciliation_items_claim_adjudication_versions_",
                schema: "insurance",
                table: "insurance_reconciliation_items",
                column: "claim_adjudication_version_id",
                principalSchema: "insurance",
                principalTable: "claim_adjudication_versions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_insurance_reconciliation_items_insurance_claims_insurance_c",
                schema: "insurance",
                table: "insurance_reconciliation_items",
                column: "insurance_claim_id",
                principalSchema: "insurance",
                principalTable: "insurance_claims",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_insurance_reconciliation_items_insurance_reconciliation_bat",
                schema: "insurance",
                table: "insurance_reconciliation_items",
                column: "insurance_reconciliation_batch_id",
                principalSchema: "insurance",
                principalTable: "insurance_reconciliation_batches",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_insurance_representative_profiles_user_profiles_profile_id",
                schema: "profiles",
                table: "insurance_representative_profiles",
                column: "profile_id",
                principalSchema: "profiles",
                principalTable: "user_profiles",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_integration_auth_profiles_integration_contracts_integration",
                schema: "integrations",
                table: "integration_auth_profiles",
                column: "integration_contract_id",
                principalSchema: "integrations",
                principalTable: "integration_contracts",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_integration_contract_versions_integration_contracts_integra",
                schema: "integrations",
                table: "integration_contract_versions",
                column: "integration_contract_id",
                principalSchema: "integrations",
                principalTable: "integration_contracts",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_integration_endpoints_external_providers_provider_id",
                schema: "integrations",
                table: "integration_endpoints",
                column: "provider_id",
                principalSchema: "integrations",
                principalTable: "external_providers",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_integration_exchange_attempts_integration_exchange_records_",
                schema: "integrations",
                table: "integration_exchange_attempts",
                column: "integration_exchange_record_id",
                principalSchema: "integrations",
                principalTable: "integration_exchange_records",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_integration_exchange_records_integration_contract_versions_",
                schema: "integrations",
                table: "integration_exchange_records",
                column: "integration_contract_version_id",
                principalSchema: "integrations",
                principalTable: "integration_contract_versions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_integration_field_mappings_integration_endpoints_endpoint_id",
                schema: "integrations",
                table: "integration_field_mappings",
                column: "endpoint_id",
                principalSchema: "integrations",
                principalTable: "integration_endpoints",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_integration_idempotency_records_integration_contracts_integ",
                schema: "integrations",
                table: "integration_idempotency_records",
                column: "integration_contract_id",
                principalSchema: "integrations",
                principalTable: "integration_contracts",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_integration_sync_cursors_integration_contracts_integration_",
                schema: "integrations",
                table: "integration_sync_cursors",
                column: "integration_contract_id",
                principalSchema: "integrations",
                principalTable: "integration_contracts",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_inventory_count_lines_inventory_count_sessions_inventory_co",
                schema: "pharmacy",
                table: "inventory_count_lines",
                column: "inventory_count_session_id",
                principalSchema: "pharmacy",
                principalTable: "inventory_count_sessions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_inventory_locations_inventory_locations_parent_location_id",
                schema: "pharmacy",
                table: "inventory_locations",
                column: "parent_location_id",
                principalSchema: "pharmacy",
                principalTable: "inventory_locations",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_inventory_movements_inventory_items_inventory_item_id",
                schema: "clinical_ext",
                table: "inventory_movements",
                column: "inventory_item_id",
                principalSchema: "clinical_ext",
                principalTable: "inventory_items",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_inventory_recall_holds_inventory_lots_inventory_lot_id",
                schema: "pharmacy",
                table: "inventory_recall_holds",
                column: "inventory_lot_id",
                principalSchema: "pharmacy",
                principalTable: "inventory_lots",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_inventory_reservation_lines_inventory_reservations_inventor",
                schema: "pharmacy",
                table: "inventory_reservation_lines",
                column: "inventory_reservation_id",
                principalSchema: "pharmacy",
                principalTable: "inventory_reservations",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_inventory_serials_inventory_lots_inventory_lot_id",
                schema: "pharmacy",
                table: "inventory_serials",
                column: "inventory_lot_id",
                principalSchema: "pharmacy",
                principalTable: "inventory_lots",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_inventory_stock_positions_inventory_locations_inventory_loc",
                schema: "pharmacy",
                table: "inventory_stock_positions",
                column: "inventory_location_id",
                principalSchema: "pharmacy",
                principalTable: "inventory_locations",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_inventory_stock_positions_inventory_lots_inventory_lot_id",
                schema: "pharmacy",
                table: "inventory_stock_positions",
                column: "inventory_lot_id",
                principalSchema: "pharmacy",
                principalTable: "inventory_lots",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_invoice_lines_invoices_invoice_id",
                schema: "billing",
                table: "invoice_lines",
                column: "invoice_id",
                principalSchema: "billing",
                principalTable: "invoices",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_journal_transactions_fiscal_periods_fiscal_period_id",
                schema: "accounting",
                table: "journal_transactions",
                column: "fiscal_period_id",
                principalSchema: "accounting",
                principalTable: "fiscal_periods",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_jurisdiction_authorizations_health_practitioner_profiles_pr",
                schema: "profiles",
                table: "jurisdiction_authorizations",
                column: "practitioner_profile_id",
                principalSchema: "profiles",
                principalTable: "health_practitioner_profiles",
                principalColumn: "profile_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_ledger_entries_accounts_account_id",
                schema: "accounting",
                table: "ledger_entries",
                column: "account_id",
                principalSchema: "accounting",
                principalTable: "accounts",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_ledger_entries_cost_centers_cost_center_id",
                schema: "accounting",
                table: "ledger_entries",
                column: "cost_center_id",
                principalSchema: "accounting",
                principalTable: "cost_centers",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_ledger_entries_journal_transactions_transaction_id",
                schema: "accounting",
                table: "ledger_entries",
                column: "transaction_id",
                principalSchema: "accounting",
                principalTable: "journal_transactions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_liability_payments_liabilities_liability_id",
                schema: "accounting",
                table: "liability_payments",
                column: "liability_id",
                principalSchema: "accounting",
                principalTable: "liabilities",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_location_pings_tracked_subjects_tracked_subject_id",
                schema: "geo",
                table: "location_pings",
                column: "tracked_subject_id",
                principalSchema: "geo",
                principalTable: "tracked_subjects",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_media_annotations_clinical_media_clinical_media_id",
                schema: "diagnostics",
                table: "media_annotations",
                column: "clinical_media_id",
                principalSchema: "diagnostics",
                principalTable: "clinical_media",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_medication_dispensation_lines_medication_dispensations_medi",
                schema: "pharmacy",
                table: "medication_dispensation_lines",
                column: "medication_dispensation_id",
                principalSchema: "pharmacy",
                principalTable: "medication_dispensations",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_medication_records_medication_requests_request_id",
                schema: "clinical",
                table: "medication_records",
                column: "request_id",
                principalSchema: "clinical",
                principalTable: "medication_requests",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_medication_requests_encounters_encounter_id",
                schema: "clinical",
                table: "medication_requests",
                column: "encounter_id",
                principalSchema: "clinical",
                principalTable: "encounters",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_message_responses_outbound_messages_outbound_message_id",
                schema: "integrations",
                table: "message_responses",
                column: "outbound_message_id",
                principalSchema: "integrations",
                principalTable: "outbound_messages",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_message_retries_outbound_messages_outbound_message_id",
                schema: "integrations",
                table: "message_retries",
                column: "outbound_message_id",
                principalSchema: "integrations",
                principalTable: "outbound_messages",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_message_templates_message_channels_channel_id",
                schema: "messaging",
                table: "message_templates",
                column: "channel_id",
                principalSchema: "messaging",
                principalTable: "message_channels",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_mfa_factors_users_user_id",
                schema: "iam",
                table: "mfa_factors",
                column: "user_id",
                principalSchema: "iam",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_network_provider_memberships_provider_networks_provider_net",
                schema: "insurance",
                table: "network_provider_memberships",
                column: "provider_network_id",
                principalSchema: "insurance",
                principalTable: "provider_networks",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_note_release_events_clinical_note_versions_clinical_note_ve",
                schema: "chart",
                table: "note_release_events",
                column: "clinical_note_version_id",
                principalSchema: "chart",
                principalTable: "clinical_note_versions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_notification_deliveries_messaging_providers_provider_id",
                schema: "messaging",
                table: "notification_deliveries",
                column: "provider_id",
                principalSchema: "messaging",
                principalTable: "messaging_providers",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_notification_deliveries_notification_requests_notification_",
                schema: "messaging",
                table: "notification_deliveries",
                column: "notification_request_id",
                principalSchema: "messaging",
                principalTable: "notification_requests",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_notification_requests_message_channels_channel_id",
                schema: "messaging",
                table: "notification_requests",
                column: "channel_id",
                principalSchema: "messaging",
                principalTable: "message_channels",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_notification_requests_message_templates_template_id",
                schema: "messaging",
                table: "notification_requests",
                column: "template_id",
                principalSchema: "messaging",
                principalTable: "message_templates",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_observation_components_observations_observation_id",
                schema: "clinical",
                table: "observation_components",
                column: "observation_id",
                principalSchema: "clinical",
                principalTable: "observations",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_observation_specimens_specimens_specimen_id",
                schema: "diagnostics",
                table: "observation_specimens",
                column: "specimen_id",
                principalSchema: "diagnostics",
                principalTable: "specimens",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_observations_encounters_encounter_id",
                schema: "clinical",
                table: "observations",
                column: "encounter_id",
                principalSchema: "clinical",
                principalTable: "encounters",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_order_set_items_order_sets_order_set_id",
                schema: "clinical_ext",
                table: "order_set_items",
                column: "order_set_id",
                principalSchema: "clinical_ext",
                principalTable: "order_sets",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_outbound_messages_integration_endpoints_endpoint_id",
                schema: "integrations",
                table: "outbound_messages",
                column: "endpoint_id",
                principalSchema: "integrations",
                principalTable: "integration_endpoints",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_outbound_messages_provider_connections_connection_id",
                schema: "integrations",
                table: "outbound_messages",
                column: "connection_id",
                principalSchema: "integrations",
                principalTable: "provider_connections",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_outbox_messages_domain_events_domain_event_id",
                schema: "messaging",
                table: "outbox_messages",
                column: "domain_event_id",
                principalSchema: "messaging",
                principalTable: "domain_events",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_partner_relationships_ad_partners_partner_id",
                schema: "ads",
                table: "partner_relationships",
                column: "partner_id",
                principalSchema: "ads",
                principalTable: "ad_partners",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_partner_relationships_business_managers_business_manager_id",
                schema: "ads",
                table: "partner_relationships",
                column: "business_manager_id",
                principalSchema: "ads",
                principalTable: "business_managers",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_patient_coverages_insurance_plans_insurance_plan_id",
                schema: "insurance",
                table: "patient_coverages",
                column: "insurance_plan_id",
                principalSchema: "insurance",
                principalTable: "insurance_plans",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_patient_explanations_of_benefit_insurance_claims_insurance_",
                schema: "insurance",
                table: "patient_explanations_of_benefit",
                column: "insurance_claim_id",
                principalSchema: "insurance",
                principalTable: "insurance_claims",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_patient_identity_links_patient_profiles_patient_profile_id",
                schema: "profiles",
                table: "patient_identity_links",
                column: "patient_profile_id",
                principalSchema: "profiles",
                principalTable: "patient_profiles",
                principalColumn: "profile_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_patient_portal_proxies_patient_profiles_patient_profile_id",
                schema: "profiles",
                table: "patient_portal_proxies",
                column: "patient_profile_id",
                principalSchema: "profiles",
                principalTable: "patient_profiles",
                principalColumn: "profile_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_patient_profiles_user_profiles_profile_id",
                schema: "profiles",
                table: "patient_profiles",
                column: "profile_id",
                principalSchema: "profiles",
                principalTable: "user_profiles",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_payment_disputes_payment_transactions_payment_transaction_id",
                schema: "payments",
                table: "payment_disputes",
                column: "payment_transaction_id",
                principalSchema: "payments",
                principalTable: "payment_transactions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_payment_intents_gateway_connections_gateway_connection_id",
                schema: "payments",
                table: "payment_intents",
                column: "gateway_connection_id",
                principalSchema: "payments",
                principalTable: "gateway_connections",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_payment_intents_invoices_invoice_id",
                schema: "payments",
                table: "payment_intents",
                column: "invoice_id",
                principalSchema: "billing",
                principalTable: "invoices",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_payment_intents_payment_gateways_gateway_id",
                schema: "payments",
                table: "payment_intents",
                column: "gateway_id",
                principalSchema: "payments",
                principalTable: "payment_gateways",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_payment_intents_payment_methods_payment_method_id",
                schema: "payments",
                table: "payment_intents",
                column: "payment_method_id",
                principalSchema: "payments",
                principalTable: "payment_methods",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_payment_methods_payment_gateways_gateway_id",
                schema: "payments",
                table: "payment_methods",
                column: "gateway_id",
                principalSchema: "payments",
                principalTable: "payment_gateways",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_payment_transactions_payment_intents_payment_intent_id",
                schema: "payments",
                table: "payment_transactions",
                column: "payment_intent_id",
                principalSchema: "payments",
                principalTable: "payment_intents",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_payment_webhook_events_payment_gateways_gateway_id",
                schema: "payments",
                table: "payment_webhook_events",
                column: "gateway_id",
                principalSchema: "payments",
                principalTable: "payment_gateways",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_payments_made_bills_bill_id",
                schema: "billing",
                table: "payments_made",
                column: "bill_id",
                principalSchema: "billing",
                principalTable: "bills",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_payments_received_invoices_invoice_id",
                schema: "billing",
                table: "payments_received",
                column: "invoice_id",
                principalSchema: "billing",
                principalTable: "invoices",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_payout_items_payouts_payout_id",
                schema: "payments",
                table: "payout_items",
                column: "payout_id",
                principalSchema: "payments",
                principalTable: "payouts",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_payouts_payment_gateways_gateway_id",
                schema: "payments",
                table: "payouts",
                column: "gateway_id",
                principalSchema: "payments",
                principalTable: "payment_gateways",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_permissions_permission_categories_category_id",
                schema: "authz",
                table: "permissions",
                column: "category_id",
                principalSchema: "authz",
                principalTable: "permission_categories",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_pharmacy_external_product_mappings_pharmacy_integration_con",
                schema: "pharmacy",
                table: "pharmacy_external_product_mappings",
                column: "pharmacy_integration_connection_id",
                principalSchema: "pharmacy",
                principalTable: "pharmacy_integration_connections",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_pharmacy_external_product_mappings_pharmacy_products_pharma",
                schema: "pharmacy",
                table: "pharmacy_external_product_mappings",
                column: "pharmacy_product_id",
                principalSchema: "pharmacy",
                principalTable: "pharmacy_products",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_pharmacy_goods_receipt_lines_pharmacy_goods_receipts_pharma",
                schema: "pharmacy",
                table: "pharmacy_goods_receipt_lines",
                column: "pharmacy_goods_receipt_id",
                principalSchema: "pharmacy",
                principalTable: "pharmacy_goods_receipts",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_pharmacy_goods_receipts_pharmacy_purchase_orders_pharmacy_p",
                schema: "pharmacy",
                table: "pharmacy_goods_receipts",
                column: "pharmacy_purchase_order_id",
                principalSchema: "pharmacy",
                principalTable: "pharmacy_purchase_orders",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_pharmacy_integration_connections_pharmacies_pharmacy_id",
                schema: "pharmacy",
                table: "pharmacy_integration_connections",
                column: "pharmacy_id",
                principalSchema: "pharmacy",
                principalTable: "pharmacies",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_pharmacy_inventory_sync_items_pharmacy_inventory_sync_batch",
                schema: "pharmacy",
                table: "pharmacy_inventory_sync_items",
                column: "pharmacy_inventory_sync_batch_id",
                principalSchema: "pharmacy",
                principalTable: "pharmacy_inventory_sync_batches",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_pharmacy_licenses_pharmacies_pharmacy_id",
                schema: "pharmacy",
                table: "pharmacy_licenses",
                column: "pharmacy_id",
                principalSchema: "pharmacy",
                principalTable: "pharmacies",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_pharmacy_price_lists_pharmacies_pharmacy_id",
                schema: "pharmacy",
                table: "pharmacy_price_lists",
                column: "pharmacy_id",
                principalSchema: "pharmacy",
                principalTable: "pharmacies",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_pharmacy_product_identifiers_pharmacy_products_pharmacy_pro",
                schema: "pharmacy",
                table: "pharmacy_product_identifiers",
                column: "pharmacy_product_id",
                principalSchema: "pharmacy",
                principalTable: "pharmacy_products",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_pharmacy_product_prices_pharmacy_price_lists_pharmacy_price",
                schema: "pharmacy",
                table: "pharmacy_product_prices",
                column: "pharmacy_price_list_id",
                principalSchema: "pharmacy",
                principalTable: "pharmacy_price_lists",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_pharmacy_product_prices_pharmacy_products_pharmacy_product_",
                schema: "pharmacy",
                table: "pharmacy_product_prices",
                column: "pharmacy_product_id",
                principalSchema: "pharmacy",
                principalTable: "pharmacy_products",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_pharmacy_products_pharmacies_pharmacy_id",
                schema: "pharmacy",
                table: "pharmacy_products",
                column: "pharmacy_id",
                principalSchema: "pharmacy",
                principalTable: "pharmacies",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_pharmacy_purchase_order_lines_pharmacy_purchase_orders_phar",
                schema: "pharmacy",
                table: "pharmacy_purchase_order_lines",
                column: "pharmacy_purchase_order_id",
                principalSchema: "pharmacy",
                principalTable: "pharmacy_purchase_orders",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_pharmacy_purchase_orders_pharmacy_suppliers_pharmacy_suppli",
                schema: "pharmacy",
                table: "pharmacy_purchase_orders",
                column: "pharmacy_supplier_id",
                principalSchema: "pharmacy",
                principalTable: "pharmacy_suppliers",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_pharmacy_sites_pharmacies_pharmacy_id",
                schema: "pharmacy",
                table: "pharmacy_sites",
                column: "pharmacy_id",
                principalSchema: "pharmacy",
                principalTable: "pharmacies",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_physical_exam_findings_clinical_note_versions_clinical_note",
                schema: "chart",
                table: "physical_exam_findings",
                column: "clinical_note_version_id",
                principalSchema: "chart",
                principalTable: "clinical_note_versions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_pixel_events_tracking_pixels_pixel_id",
                schema: "ads",
                table: "pixel_events",
                column: "pixel_id",
                principalSchema: "ads",
                principalTable: "tracking_pixels",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_portal_view_bindings_portal_surfaces_portal_surface_id",
                schema: "read_models",
                table: "portal_view_bindings",
                column: "portal_surface_id",
                principalSchema: "read_models",
                principalTable: "portal_surfaces",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_portal_view_bindings_read_model_definitions_read_model_defi",
                schema: "read_models",
                table: "portal_view_bindings",
                column: "read_model_definition_id",
                principalSchema: "read_models",
                principalTable: "read_model_definitions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_positions_departments_department_id",
                schema: "erp",
                table: "positions",
                column: "department_id",
                principalSchema: "erp",
                principalTable: "departments",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_post_comments_post_comments_parent_comment_id",
                schema: "community",
                table: "post_comments",
                column: "parent_comment_id",
                principalSchema: "community",
                principalTable: "post_comments",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_post_comments_social_posts_post_id",
                schema: "community",
                table: "post_comments",
                column: "post_id",
                principalSchema: "community",
                principalTable: "social_posts",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_post_media_social_posts_post_id",
                schema: "community",
                table: "post_media",
                column: "post_id",
                principalSchema: "community",
                principalTable: "social_posts",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_post_reactions_social_posts_post_id",
                schema: "community",
                table: "post_reactions",
                column: "post_id",
                principalSchema: "community",
                principalTable: "social_posts",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_practice_accreditations_practices_practice_id",
                schema: "practice",
                table: "practice_accreditations",
                column: "practice_id",
                principalSchema: "practice",
                principalTable: "practices",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_practice_settings_practices_practice_id",
                schema: "practice",
                table: "practice_settings",
                column: "practice_id",
                principalSchema: "practice",
                principalTable: "practices",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_practice_sites_practices_practice_id",
                schema: "practice",
                table: "practice_sites",
                column: "practice_id",
                principalSchema: "practice",
                principalTable: "practices",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_practitioner_delegate_assignments_delegated_permission_sets",
                table: "practitioner_delegate_assignments",
                column: "delegated_permission_set_id",
                principalTable: "delegated_permission_sets",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_practitioner_languages_health_practitioner_profiles_practit",
                schema: "profiles",
                table: "practitioner_languages",
                column: "practitioner_profile_id",
                principalSchema: "profiles",
                principalTable: "health_practitioner_profiles",
                principalColumn: "profile_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_practitioner_role_assignments_healthcare_services_healthcar",
                schema: "practice",
                table: "practitioner_role_assignments",
                column: "healthcare_service_id",
                principalSchema: "practice",
                principalTable: "healthcare_services",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_practitioner_role_assignments_practices_practice_id",
                schema: "practice",
                table: "practitioner_role_assignments",
                column: "practice_id",
                principalSchema: "practice",
                principalTable: "practices",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_practitioner_specialties_health_practitioner_profiles_pract",
                schema: "profiles",
                table: "practitioner_specialties",
                column: "practitioner_profile_id",
                principalSchema: "profiles",
                principalTable: "health_practitioner_profiles",
                principalColumn: "profile_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_practitioner_specialties_professional_credentials_supportin",
                schema: "profiles",
                table: "practitioner_specialties",
                column: "supporting_credential_id",
                principalSchema: "profiles",
                principalTable: "professional_credentials",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_practitioner_support_assignments_practitioner_role_assignme",
                schema: "practice",
                table: "practitioner_support_assignments",
                column: "practitioner_role_assignment_id",
                principalSchema: "practice",
                principalTable: "practitioner_role_assignments",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_prior_authorization_determinations_prior_authorization_item",
                schema: "insurance",
                table: "prior_authorization_determinations",
                column: "prior_authorization_item_id",
                principalSchema: "insurance",
                principalTable: "prior_authorization_items",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_prior_authorization_determinations_prior_authorization_requ",
                schema: "insurance",
                table: "prior_authorization_determinations",
                column: "prior_authorization_request_id",
                principalSchema: "insurance",
                principalTable: "prior_authorization_requests",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_prior_authorization_items_prior_authorization_requests_prio",
                schema: "insurance",
                table: "prior_authorization_items",
                column: "prior_authorization_request_id",
                principalSchema: "insurance",
                principalTable: "prior_authorization_requests",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_prior_authorization_requests_patient_coverages_patient_cove",
                schema: "insurance",
                table: "prior_authorization_requests",
                column: "patient_coverage_id",
                principalSchema: "insurance",
                principalTable: "patient_coverages",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_procedures_encounters_encounter_id",
                schema: "clinical",
                table: "procedures",
                column: "encounter_id",
                principalSchema: "clinical",
                principalTable: "encounters",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_professional_credentials_health_practitioner_profiles_pract",
                schema: "profiles",
                table: "professional_credentials",
                column: "practitioner_profile_id",
                principalSchema: "profiles",
                principalTable: "health_practitioner_profiles",
                principalColumn: "profile_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_profile_follows_public_profiles_followed_public_profile_id",
                schema: "community",
                table: "profile_follows",
                column: "followed_public_profile_id",
                principalSchema: "community",
                principalTable: "public_profiles",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_provider_attribute_mappings_identity_providers_provider_id",
                schema: "auth_providers",
                table: "provider_attribute_mappings",
                column: "provider_id",
                principalSchema: "auth_providers",
                principalTable: "identity_providers",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_provider_channel_configs_message_channels_channel_id",
                schema: "messaging",
                table: "provider_channel_configs",
                column: "channel_id",
                principalSchema: "messaging",
                principalTable: "message_channels",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_provider_channel_configs_messaging_providers_provider_id",
                schema: "messaging",
                table: "provider_channel_configs",
                column: "provider_id",
                principalSchema: "messaging",
                principalTable: "messaging_providers",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_provider_connections_external_providers_provider_id",
                schema: "integrations",
                table: "provider_connections",
                column: "provider_id",
                principalSchema: "integrations",
                principalTable: "external_providers",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_provider_credentials_provider_connections_connection_id",
                schema: "integrations",
                table: "provider_credentials",
                column: "connection_id",
                principalSchema: "integrations",
                principalTable: "provider_connections",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_provider_networks_insurance_carriers_insurance_carrier_id",
                schema: "insurance",
                table: "provider_networks",
                column: "insurance_carrier_id",
                principalSchema: "insurance",
                principalTable: "insurance_carriers",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_provider_operator_profiles_user_profiles_profile_id",
                schema: "profiles",
                table: "provider_operator_profiles",
                column: "profile_id",
                principalSchema: "profiles",
                principalTable: "user_profiles",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_provider_protocol_configs_identity_providers_provider_id",
                schema: "auth_providers",
                table: "provider_protocol_configs",
                column: "provider_id",
                principalSchema: "auth_providers",
                principalTable: "identity_providers",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_provider_signing_keys_identity_providers_provider_id",
                schema: "auth_providers",
                table: "provider_signing_keys",
                column: "provider_id",
                principalSchema: "auth_providers",
                principalTable: "identity_providers",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_provider_tenant_bindings_identity_providers_provider_id",
                schema: "auth_providers",
                table: "provider_tenant_bindings",
                column: "provider_id",
                principalSchema: "auth_providers",
                principalTable: "identity_providers",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_provisioning_rules_identity_providers_provider_id",
                schema: "auth_providers",
                table: "provisioning_rules",
                column: "provider_id",
                principalSchema: "auth_providers",
                principalTable: "identity_providers",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_purchases_journal_transactions_transaction_id",
                schema: "accounting",
                table: "purchases",
                column: "transaction_id",
                principalSchema: "accounting",
                principalTable: "journal_transactions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_queued_jobs_message_queues_queue_id",
                schema: "messaging",
                table: "queued_jobs",
                column: "queue_id",
                principalSchema: "messaging",
                principalTable: "message_queues",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_read_model_dependencies_read_model_definitions_read_model_d",
                schema: "read_models",
                table: "read_model_dependencies",
                column: "read_model_definition_id",
                principalSchema: "read_models",
                principalTable: "read_model_definitions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_read_model_refresh_runs_read_model_definitions_read_model_d",
                schema: "read_models",
                table: "read_model_refresh_runs",
                column: "read_model_definition_id",
                principalSchema: "read_models",
                principalTable: "read_model_definitions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_recipient_preferences_message_channels_channel_id",
                schema: "messaging",
                table: "recipient_preferences",
                column: "channel_id",
                principalSchema: "messaging",
                principalTable: "message_channels",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_refresh_tokens_sessions_session_id",
                schema: "iam",
                table: "refresh_tokens",
                column: "session_id",
                principalSchema: "iam",
                principalTable: "sessions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_reimbursements_insurance_claims_claim_id",
                schema: "billing",
                table: "reimbursements",
                column: "claim_id",
                principalSchema: "billing",
                principalTable: "insurance_claims",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_related_persons_patient_profiles_patient_profile_id",
                schema: "profiles",
                table: "related_persons",
                column: "patient_profile_id",
                principalSchema: "profiles",
                principalTable: "patient_profiles",
                principalColumn: "profile_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_report_columns_report_definitions_report_definition_id",
                schema: "reporting",
                table: "report_columns",
                column: "report_definition_id",
                principalSchema: "reporting",
                principalTable: "report_definitions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_report_definitions_report_data_sources_data_source_id",
                schema: "reporting",
                table: "report_definitions",
                column: "data_source_id",
                principalSchema: "reporting",
                principalTable: "report_data_sources",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_report_distributions_report_executions_report_execution_id",
                schema: "reporting",
                table: "report_distributions",
                column: "report_execution_id",
                principalSchema: "reporting",
                principalTable: "report_executions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_report_distributions_report_schedules_schedule_id",
                schema: "reporting",
                table: "report_distributions",
                column: "schedule_id",
                principalSchema: "reporting",
                principalTable: "report_schedules",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_report_executions_report_definitions_report_definition_id",
                schema: "reporting",
                table: "report_executions",
                column: "report_definition_id",
                principalSchema: "reporting",
                principalTable: "report_definitions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_report_executions_report_schedules_schedule_id",
                schema: "reporting",
                table: "report_executions",
                column: "schedule_id",
                principalSchema: "reporting",
                principalTable: "report_schedules",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_report_executions_report_versions_report_version_id",
                schema: "reporting",
                table: "report_executions",
                column: "report_version_id",
                principalSchema: "reporting",
                principalTable: "report_versions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_report_parameters_report_definitions_report_definition_id",
                schema: "reporting",
                table: "report_parameters",
                column: "report_definition_id",
                principalSchema: "reporting",
                principalTable: "report_definitions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_report_schedules_report_definitions_report_definition_id",
                schema: "reporting",
                table: "report_schedules",
                column: "report_definition_id",
                principalSchema: "reporting",
                principalTable: "report_definitions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_report_snapshots_report_executions_report_execution_id",
                schema: "reporting",
                table: "report_snapshots",
                column: "report_execution_id",
                principalSchema: "reporting",
                principalTable: "report_executions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_report_subscriptions_report_schedules_report_schedule_id",
                schema: "reporting",
                table: "report_subscriptions",
                column: "report_schedule_id",
                principalSchema: "reporting",
                principalTable: "report_schedules",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_report_versions_report_definitions_report_definition_id",
                schema: "reporting",
                table: "report_versions",
                column: "report_definition_id",
                principalSchema: "reporting",
                principalTable: "report_definitions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_request_payloads_test_case_results_test_case_result_id",
                schema: "qa_lab",
                table: "request_payloads",
                column: "test_case_result_id",
                principalSchema: "qa_lab",
                principalTable: "test_case_results",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_resource_scope_grants_permissions_permission_id",
                schema: "authz",
                table: "resource_scope_grants",
                column: "permission_id",
                principalSchema: "authz",
                principalTable: "permissions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_response_payloads_request_payloads_request_payload_id",
                schema: "qa_lab",
                table: "response_payloads",
                column: "request_payload_id",
                principalSchema: "qa_lab",
                principalTable: "request_payloads",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_response_payloads_test_case_results_test_case_result_id",
                schema: "qa_lab",
                table: "response_payloads",
                column: "test_case_result_id",
                principalSchema: "qa_lab",
                principalTable: "test_case_results",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_restore_test_runs_backup_policies_backup_policy_id",
                schema: "system_ops",
                table: "restore_test_runs",
                column: "backup_policy_id",
                principalSchema: "system_ops",
                principalTable: "backup_policies",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_retention_executions_entity_registry_entity_registry_id",
                schema: "system_ops",
                table: "retention_executions",
                column: "entity_registry_id",
                principalSchema: "system_ops",
                principalTable: "entity_registry",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_retention_executions_retention_policies_retention_policy_id",
                schema: "system_ops",
                table: "retention_executions",
                column: "retention_policy_id",
                principalSchema: "system_ops",
                principalTable: "retention_policies",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_review_dimension_scores_service_reviews_review_id",
                schema: "community",
                table: "review_dimension_scores",
                column: "review_id",
                principalSchema: "community",
                principalTable: "service_reviews",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_review_responses_service_reviews_review_id",
                schema: "community",
                table: "review_responses",
                column: "review_id",
                principalSchema: "community",
                principalTable: "service_reviews",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_role_permissions_permissions_permission_id",
                schema: "authz",
                table: "role_permissions",
                column: "permission_id",
                principalSchema: "authz",
                principalTable: "permissions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_role_permissions_roles_role_id",
                schema: "authz",
                table: "role_permissions",
                column: "role_id",
                principalSchema: "authz",
                principalTable: "roles",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_roles_roles_parent_role_id",
                schema: "authz",
                table: "roles",
                column: "parent_role_id",
                principalSchema: "authz",
                principalTable: "roles",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_run_artifacts_test_runs_test_run_id",
                schema: "qa_lab",
                table: "run_artifacts",
                column: "test_run_id",
                principalSchema: "qa_lab",
                principalTable: "test_runs",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_sales_journal_transactions_transaction_id",
                schema: "accounting",
                table: "sales",
                column: "transaction_id",
                principalSchema: "accounting",
                principalTable: "journal_transactions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_schedule_rules_schedule_templates_schedule_template_id",
                schema: "scheduling",
                table: "schedule_rules",
                column: "schedule_template_id",
                principalSchema: "scheduling",
                principalTable: "schedule_templates",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_schedule_templates_booking_policies_booking_policy_id",
                schema: "scheduling",
                table: "schedule_templates",
                column: "booking_policy_id",
                principalSchema: "scheduling",
                principalTable: "booking_policies",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_schedule_templates_practitioner_schedules_practitioner_sche",
                schema: "scheduling",
                table: "schedule_templates",
                column: "practitioner_schedule_id",
                principalSchema: "clinical_ext",
                principalTable: "practitioner_schedules",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_schedule_templates_schedulable_resources_resource_id",
                schema: "scheduling",
                table: "schedule_templates",
                column: "resource_id",
                principalSchema: "scheduling",
                principalTable: "schedulable_resources",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_secretary_profiles_user_profiles_profile_id",
                schema: "profiles",
                table: "secretary_profiles",
                column: "profile_id",
                principalSchema: "profiles",
                principalTable: "user_profiles",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_security_events_users_user_id",
                schema: "iam",
                table: "security_events",
                column: "user_id",
                principalSchema: "iam",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_service_requests_encounters_encounter_id",
                schema: "clinical",
                table: "service_requests",
                column: "encounter_id",
                principalSchema: "clinical",
                principalTable: "encounters",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_sessions_devices_device_id",
                schema: "iam",
                table: "sessions",
                column: "device_id",
                principalSchema: "iam",
                principalTable: "devices",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_sessions_users_user_id",
                schema: "iam",
                table: "sessions",
                column: "user_id",
                principalSchema: "iam",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_settlement_lines_gateway_settlements_settlement_id",
                schema: "payments",
                table: "settlement_lines",
                column: "settlement_id",
                principalSchema: "payments",
                principalTable: "gateway_settlements",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_settlement_lines_payment_transactions_payment_transaction_id",
                schema: "payments",
                table: "settlement_lines",
                column: "payment_transaction_id",
                principalSchema: "payments",
                principalTable: "payment_transactions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_shipment_handoffs_shipments_shipment_id",
                schema: "tracking",
                table: "shipment_handoffs",
                column: "shipment_id",
                principalSchema: "tracking",
                principalTable: "shipments",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_shipments_tracking_carriers_carrier_id",
                schema: "tracking",
                table: "shipments",
                column: "carrier_id",
                principalSchema: "tracking",
                principalTable: "tracking_carriers",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_slot_holds_bookable_slots_bookable_slot_id",
                schema: "scheduling",
                table: "slot_holds",
                column: "bookable_slot_id",
                principalSchema: "scheduling",
                principalTable: "bookable_slots",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_social_posts_public_profiles_author_public_profile_id",
                schema: "community",
                table: "social_posts",
                column: "author_public_profile_id",
                principalSchema: "community",
                principalTable: "public_profiles",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_specimen_processing_steps_specimens_specimen_id",
                schema: "diagnostics",
                table: "specimen_processing_steps",
                column: "specimen_id",
                principalSchema: "diagnostics",
                principalTable: "specimens",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_system_context_bindings_system_contexts_system_context_id",
                schema: "system_context",
                table: "system_context_bindings",
                column: "system_context_id",
                principalSchema: "system_context",
                principalTable: "system_contexts",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_system_context_inputs_system_context_versions_system_contex",
                schema: "system_context",
                table: "system_context_inputs",
                column: "system_context_version_id",
                principalSchema: "system_context",
                principalTable: "system_context_versions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_system_context_refresh_runs_system_contexts_system_context_",
                schema: "system_context",
                table: "system_context_refresh_runs",
                column: "system_context_id",
                principalSchema: "system_context",
                principalTable: "system_contexts",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_system_context_versions_system_context_refresh_runs_refresh",
                schema: "system_context",
                table: "system_context_versions",
                column: "refresh_run_id",
                principalSchema: "system_context",
                principalTable: "system_context_refresh_runs",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_system_context_versions_system_contexts_system_context_id",
                schema: "system_context",
                table: "system_context_versions",
                column: "system_context_id",
                principalSchema: "system_context",
                principalTable: "system_contexts",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_targeting_specs_ad_accounts_ad_account_id",
                schema: "ads",
                table: "targeting_specs",
                column: "ad_account_id",
                principalSchema: "ads",
                principalTable: "ad_accounts",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_tenant_catalog_policies_value_sets_value_set_id",
                schema: "terminology",
                table: "tenant_catalog_policies",
                column: "value_set_id",
                principalSchema: "terminology",
                principalTable: "value_sets",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_tenant_concept_config_catalog_concepts_concept_id",
                schema: "terminology",
                table: "tenant_concept_config",
                column: "concept_id",
                principalSchema: "terminology",
                principalTable: "catalog_concepts",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_tenant_memberships_tenants_tenant_id",
                schema: "directory",
                table: "tenant_memberships",
                column: "tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_tenant_residency_bindings_data_residency_policies_residency",
                schema: "system_ops",
                table: "tenant_residency_bindings",
                column: "residency_policy_id",
                principalSchema: "system_ops",
                principalTable: "data_residency_policies",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_tenants_tenants_parent_tenant_id",
                schema: "directory",
                table: "tenants",
                column: "parent_tenant_id",
                principalSchema: "directory",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_test_assertions_test_cases_test_case_id",
                schema: "qa_lab",
                table: "test_assertions",
                column: "test_case_id",
                principalSchema: "qa_lab",
                principalTable: "test_cases",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_test_case_results_test_cases_test_case_id",
                schema: "qa_lab",
                table: "test_case_results",
                column: "test_case_id",
                principalSchema: "qa_lab",
                principalTable: "test_cases",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_test_case_results_test_runs_test_run_id",
                schema: "qa_lab",
                table: "test_case_results",
                column: "test_run_id",
                principalSchema: "qa_lab",
                principalTable: "test_runs",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_test_cases_test_suites_suite_id",
                schema: "qa_lab",
                table: "test_cases",
                column: "suite_id",
                principalSchema: "qa_lab",
                principalTable: "test_suites",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_test_fixtures_test_cases_test_case_id",
                schema: "qa_lab",
                table: "test_fixtures",
                column: "test_case_id",
                principalSchema: "qa_lab",
                principalTable: "test_cases",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_test_fixtures_test_suites_suite_id",
                schema: "qa_lab",
                table: "test_fixtures",
                column: "suite_id",
                principalSchema: "qa_lab",
                principalTable: "test_suites",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_test_runs_test_environments_environment_id",
                schema: "qa_lab",
                table: "test_runs",
                column: "environment_id",
                principalSchema: "qa_lab",
                principalTable: "test_environments",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_test_runs_test_suites_suite_id",
                schema: "qa_lab",
                table: "test_runs",
                column: "suite_id",
                principalSchema: "qa_lab",
                principalTable: "test_suites",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_time_off_requests_employees_employee_id",
                schema: "erp",
                table: "time_off_requests",
                column: "employee_id",
                principalSchema: "accounting",
                principalTable: "employees",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_tracking_consents_tracking_purpose_definitions_purpose_defi",
                schema: "telemetry",
                table: "tracking_consents",
                column: "purpose_definition_id",
                principalSchema: "telemetry",
                principalTable: "tracking_purpose_definitions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_tracking_disclosure_acceptances_tracking_disclosure_version",
                schema: "telemetry",
                table: "tracking_disclosure_acceptances",
                column: "tracking_disclosure_version_id",
                principalSchema: "telemetry",
                principalTable: "tracking_disclosure_versions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_tracking_events_milestone_definitions_milestone_definition_",
                schema: "tracking",
                table: "tracking_events",
                column: "milestone_definition_id",
                principalSchema: "tracking",
                principalTable: "milestone_definitions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_tracking_events_trackable_subjects_trackable_subject_id",
                schema: "tracking",
                table: "tracking_events",
                column: "trackable_subject_id",
                principalSchema: "tracking",
                principalTable: "trackable_subjects",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_tracking_pixels_business_managers_business_manager_id",
                schema: "ads",
                table: "tracking_pixels",
                column: "business_manager_id",
                principalSchema: "ads",
                principalTable: "business_managers",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_tracking_sessions_tracked_subjects_tracked_subject_id",
                schema: "geo",
                table: "tracking_sessions",
                column: "tracked_subject_id",
                principalSchema: "geo",
                principalTable: "tracked_subjects",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_transaction_files_journal_transactions_transaction_id",
                schema: "accounting",
                table: "transaction_files",
                column: "transaction_id",
                principalSchema: "accounting",
                principalTable: "journal_transactions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_trips_tracking_sessions_tracking_session_id",
                schema: "geo",
                table: "trips",
                column: "tracking_session_id",
                principalSchema: "geo",
                principalTable: "tracking_sessions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_user_activity_event_properties_user_activity_events_user_ac",
                schema: "telemetry",
                table: "user_activity_event_properties",
                column: "user_activity_event_id",
                principalSchema: "telemetry",
                principalTable: "user_activity_events",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_user_activity_events_activity_event_schema_definitions_even",
                schema: "telemetry",
                table: "user_activity_events",
                column: "event_schema_definition_id",
                principalSchema: "telemetry",
                principalTable: "activity_event_schema_definitions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_user_activity_events_analytics_subjects_analytics_subject_id",
                schema: "telemetry",
                table: "user_activity_events",
                column: "analytics_subject_id",
                principalSchema: "telemetry",
                principalTable: "analytics_subjects",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_user_global_roles_users_user_id",
                schema: "iam",
                table: "user_global_roles",
                column: "user_id",
                principalSchema: "iam",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_user_permission_grants_permissions_permission_id",
                schema: "authz",
                table: "user_permission_grants",
                column: "permission_id",
                principalSchema: "authz",
                principalTable: "permissions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_user_role_assignments_roles_role_id",
                schema: "authz",
                table: "user_role_assignments",
                column: "role_id",
                principalSchema: "authz",
                principalTable: "roles",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_value_set_members_catalog_concepts_concept_id",
                schema: "terminology",
                table: "value_set_members",
                column: "concept_id",
                principalSchema: "terminology",
                principalTable: "catalog_concepts",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_value_set_members_value_set_versions_value_set_version_id",
                schema: "terminology",
                table: "value_set_members",
                column: "value_set_version_id",
                principalSchema: "terminology",
                principalTable: "value_set_versions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_value_set_rules_code_systems_code_system_id",
                schema: "terminology",
                table: "value_set_rules",
                column: "code_system_id",
                principalSchema: "terminology",
                principalTable: "code_systems",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_value_set_rules_value_set_versions_value_set_version_id",
                schema: "terminology",
                table: "value_set_rules",
                column: "value_set_version_id",
                principalSchema: "terminology",
                principalTable: "value_set_versions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_value_set_versions_value_sets_value_set_id",
                schema: "terminology",
                table: "value_set_versions",
                column: "value_set_id",
                principalSchema: "terminology",
                principalTable: "value_sets",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_waitlist_entries_schedulable_resources_resource_id",
                schema: "scheduling",
                table: "waitlist_entries",
                column: "resource_id",
                principalSchema: "scheduling",
                principalTable: "schedulable_resources",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_web_vitals_client_contexts_client_context_id",
                schema: "telemetry",
                table: "web_vitals",
                column: "client_context_id",
                principalSchema: "telemetry",
                principalTable: "client_contexts",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_webhook_delivery_evidence_contract_webhook_subscriptions_we",
                schema: "integrations",
                table: "webhook_delivery_evidence",
                column: "webhook_subscription_id",
                principalSchema: "integrations",
                principalTable: "contract_webhook_subscriptions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_webhook_subscriptions_external_providers_provider_id",
                schema: "integrations",
                table: "webhook_subscriptions",
                column: "provider_id",
                principalSchema: "integrations",
                principalTable: "external_providers",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_account_groups_account_groups_parent_group_id",
                schema: "accounting",
                table: "account_groups");

            migrationBuilder.DropForeignKey(
                name: "fk_account_link_requests_identity_providers_provider_id",
                schema: "auth_providers",
                table: "account_link_requests");

            migrationBuilder.DropForeignKey(
                name: "fk_accounts_account_groups_account_group_id",
                schema: "accounting",
                table: "accounts");

            migrationBuilder.DropForeignKey(
                name: "fk_accounts_accounts_parent_account_id",
                schema: "accounting",
                table: "accounts");

            migrationBuilder.DropForeignKey(
                name: "fk_activity_event_schema_definitions_tracking_purpose_definiti",
                schema: "telemetry",
                table: "activity_event_schema_definitions");

            migrationBuilder.DropForeignKey(
                name: "fk_ad_account_users_ad_accounts_ad_account_id",
                schema: "ads",
                table: "ad_account_users");

            migrationBuilder.DropForeignKey(
                name: "fk_ad_accounts_business_managers_business_manager_id",
                schema: "ads",
                table: "ad_accounts");

            migrationBuilder.DropForeignKey(
                name: "fk_ad_billing_events_ad_accounts_ad_account_id",
                schema: "ads",
                table: "ad_billing_events");

            migrationBuilder.DropForeignKey(
                name: "fk_ad_creatives_ad_accounts_ad_account_id",
                schema: "ads",
                table: "ad_creatives");

            migrationBuilder.DropForeignKey(
                name: "fk_ad_invoice_lines_ad_invoices_ad_invoice_id",
                schema: "ads",
                table: "ad_invoice_lines");

            migrationBuilder.DropForeignKey(
                name: "fk_ad_invoices_ad_accounts_ad_account_id",
                schema: "ads",
                table: "ad_invoices");

            migrationBuilder.DropForeignKey(
                name: "fk_ad_placements_ad_sets_ad_set_id",
                schema: "ads",
                table: "ad_placements");

            migrationBuilder.DropForeignKey(
                name: "fk_ad_sets_campaigns_campaign_id",
                schema: "ads",
                table: "ad_sets");

            migrationBuilder.DropForeignKey(
                name: "fk_ad_sets_targeting_specs_targeting_spec_id",
                schema: "ads",
                table: "ad_sets");

            migrationBuilder.DropForeignKey(
                name: "fk_administrator_profiles_user_profiles_profile_id",
                schema: "profiles",
                table: "administrator_profiles");

            migrationBuilder.DropForeignKey(
                name: "fk_ads_ad_creatives_creative_id",
                schema: "ads",
                table: "ads");

            migrationBuilder.DropForeignKey(
                name: "fk_ads_ad_sets_ad_set_id",
                schema: "ads",
                table: "ads");

            migrationBuilder.DropForeignKey(
                name: "fk_appointment_bookings_appointments_appointment_id",
                schema: "scheduling",
                table: "appointment_bookings");

            migrationBuilder.DropForeignKey(
                name: "fk_appointment_bookings_bookable_slots_bookable_slot_id",
                schema: "scheduling",
                table: "appointment_bookings");

            migrationBuilder.DropForeignKey(
                name: "fk_appointment_reminders_appointment_bookings_booking_id",
                schema: "scheduling",
                table: "appointment_reminders");

            migrationBuilder.DropForeignKey(
                name: "fk_artifacts_service_components_service_component_id",
                schema: "platform_ops",
                table: "artifacts");

            migrationBuilder.DropForeignKey(
                name: "fk_assertion_results_test_assertions_test_assertion_id",
                schema: "qa_lab",
                table: "assertion_results");

            migrationBuilder.DropForeignKey(
                name: "fk_assertion_results_test_case_results_test_case_result_id",
                schema: "qa_lab",
                table: "assertion_results");

            migrationBuilder.DropForeignKey(
                name: "fk_asset_depreciations_assets_asset_id",
                schema: "accounting",
                table: "asset_depreciations");

            migrationBuilder.DropForeignKey(
                name: "fk_attribution_settings_ad_accounts_ad_account_id",
                schema: "ads",
                table: "attribution_settings");

            migrationBuilder.DropForeignKey(
                name: "fk_authentication_credentials_users_user_id",
                schema: "iam",
                table: "authentication_credentials");

            migrationBuilder.DropForeignKey(
                name: "fk_availability_exceptions_schedulable_resources_resource_id",
                schema: "scheduling",
                table: "availability_exceptions");

            migrationBuilder.DropForeignKey(
                name: "fk_availability_slots_practitioner_schedules_schedule_id",
                schema: "clinical_ext",
                table: "availability_slots");

            migrationBuilder.DropForeignKey(
                name: "fk_bill_lines_bills_bill_id",
                schema: "billing",
                table: "bill_lines");

            migrationBuilder.DropForeignKey(
                name: "fk_bills_vendors_vendor_id",
                schema: "billing",
                table: "bills");

            migrationBuilder.DropForeignKey(
                name: "fk_bookable_slots_schedulable_resources_resource_id",
                schema: "scheduling",
                table: "bookable_slots");

            migrationBuilder.DropForeignKey(
                name: "fk_bookable_slots_schedule_templates_schedule_template_id",
                schema: "scheduling",
                table: "bookable_slots");

            migrationBuilder.DropForeignKey(
                name: "fk_booking_cancellations_appointment_bookings_booking_id",
                schema: "scheduling",
                table: "booking_cancellations");

            migrationBuilder.DropForeignKey(
                name: "fk_booking_reschedules_appointment_bookings_booking_id",
                schema: "scheduling",
                table: "booking_reschedules");

            migrationBuilder.DropForeignKey(
                name: "fk_branch_memberships_branches_branch_id",
                schema: "directory",
                table: "branch_memberships");

            migrationBuilder.DropForeignKey(
                name: "fk_branch_memberships_tenant_memberships_tenant_membership_id",
                schema: "directory",
                table: "branch_memberships");

            migrationBuilder.DropForeignKey(
                name: "fk_branches_tenants_tenant_id",
                schema: "directory",
                table: "branches");

            migrationBuilder.DropForeignKey(
                name: "fk_broker_carrier_agreements_insurance_brokers_insurance_broke",
                schema: "insurance",
                table: "broker_carrier_agreements");

            migrationBuilder.DropForeignKey(
                name: "fk_broker_carrier_agreements_insurance_carriers_insurance_carr",
                schema: "insurance",
                table: "broker_carrier_agreements");

            migrationBuilder.DropForeignKey(
                name: "fk_broker_clients_insurance_brokers_insurance_broker_id",
                schema: "insurance",
                table: "broker_clients");

            migrationBuilder.DropForeignKey(
                name: "fk_broker_commission_statements_broker_carrier_agreements_brok",
                schema: "insurance",
                table: "broker_commission_statements");

            migrationBuilder.DropForeignKey(
                name: "fk_broker_commission_statements_insurance_brokers_insurance_br",
                schema: "insurance",
                table: "broker_commission_statements");

            migrationBuilder.DropForeignKey(
                name: "fk_budget_lines_budgets_budget_id",
                schema: "billing",
                table: "budget_lines");

            migrationBuilder.DropForeignKey(
                name: "fk_campaigns_ad_accounts_ad_account_id",
                schema: "ads",
                table: "campaigns");

            migrationBuilder.DropForeignKey(
                name: "fk_care_plan_activities_care_plans_care_plan_id",
                schema: "chart",
                table: "care_plan_activities");

            migrationBuilder.DropForeignKey(
                name: "fk_care_spaces_care_spaces_parent_space_id",
                schema: "practice",
                table: "care_spaces");

            migrationBuilder.DropForeignKey(
                name: "fk_care_spaces_clinical_units_clinical_unit_id",
                schema: "practice",
                table: "care_spaces");

            migrationBuilder.DropForeignKey(
                name: "fk_care_spaces_practice_sites_practice_site_id",
                schema: "practice",
                table: "care_spaces");

            migrationBuilder.DropForeignKey(
                name: "fk_care_team_members_care_teams_care_team_id",
                schema: "clinical_ext",
                table: "care_team_members");

            migrationBuilder.DropForeignKey(
                name: "fk_catalog_concepts_code_system_versions_code_system_version_id",
                schema: "terminology",
                table: "catalog_concepts");

            migrationBuilder.DropForeignKey(
                name: "fk_catalog_import_batches_terminology_sources_source_id",
                schema: "terminology",
                table: "catalog_import_batches");

            migrationBuilder.DropForeignKey(
                name: "fk_chart_template_assignments_specialty_chart_templates_templa",
                schema: "chart",
                table: "chart_template_assignments");

            migrationBuilder.DropForeignKey(
                name: "fk_claim_adjudication_versions_insurance_claims_insurance_clai",
                schema: "insurance",
                table: "claim_adjudication_versions");

            migrationBuilder.DropForeignKey(
                name: "fk_claim_appeal_decisions_claim_disputes_claim_dispute_id",
                schema: "insurance",
                table: "claim_appeal_decisions");

            migrationBuilder.DropForeignKey(
                name: "fk_claim_disputes_insurance_claims_insurance_claim_id",
                schema: "insurance",
                table: "claim_disputes");

            migrationBuilder.DropForeignKey(
                name: "fk_claim_line_adjudications_claim_adjudication_versions_claim_",
                schema: "insurance",
                table: "claim_line_adjudications");

            migrationBuilder.DropForeignKey(
                name: "fk_claim_line_adjudications_insurance_claim_lines_insurance_cl",
                schema: "insurance",
                table: "claim_line_adjudications");

            migrationBuilder.DropForeignKey(
                name: "fk_claim_lines_insurance_claims_claim_id",
                schema: "billing",
                table: "claim_lines");

            migrationBuilder.DropForeignKey(
                name: "fk_clinical_alerts_cds_rules_rule_id",
                schema: "clinical_ext",
                table: "clinical_alerts");

            migrationBuilder.DropForeignKey(
                name: "fk_clinical_note_signatures_clinical_note_versions_clinical_no",
                schema: "chart",
                table: "clinical_note_signatures");

            migrationBuilder.DropForeignKey(
                name: "fk_clinical_note_versions_clinical_note_versions_supersedes_ve",
                schema: "chart",
                table: "clinical_note_versions");

            migrationBuilder.DropForeignKey(
                name: "fk_clinical_units_clinical_units_parent_unit_id",
                schema: "practice",
                table: "clinical_units");

            migrationBuilder.DropForeignKey(
                name: "fk_clinical_units_practice_sites_practice_site_id",
                schema: "practice",
                table: "clinical_units");

            migrationBuilder.DropForeignKey(
                name: "fk_code_system_versions_code_systems_code_system_id",
                schema: "terminology",
                table: "code_system_versions");

            migrationBuilder.DropForeignKey(
                name: "fk_code_systems_terminology_sources_source_id",
                schema: "terminology",
                table: "code_systems");

            migrationBuilder.DropForeignKey(
                name: "fk_component_tools_service_components_service_component_id",
                schema: "platform_ops",
                table: "component_tools");

            migrationBuilder.DropForeignKey(
                name: "fk_concept_properties_catalog_concepts_concept_id",
                schema: "terminology",
                table: "concept_properties");

            migrationBuilder.DropForeignKey(
                name: "fk_conditions_encounters_encounter_id",
                schema: "clinical",
                table: "conditions");

            migrationBuilder.DropForeignKey(
                name: "fk_consent_provisions_consents_consent_id",
                schema: "consent",
                table: "consent_provisions");

            migrationBuilder.DropForeignKey(
                name: "fk_context_collection_runs_context_agents_agent_id",
                schema: "health_context",
                table: "context_collection_runs");

            migrationBuilder.DropForeignKey(
                name: "fk_context_collection_runs_country_context_schedules_schedule_",
                schema: "health_context",
                table: "context_collection_runs");

            migrationBuilder.DropForeignKey(
                name: "fk_context_fact_evidence_context_source_observations_source_ob",
                schema: "health_context",
                table: "context_fact_evidence");

            migrationBuilder.DropForeignKey(
                name: "fk_context_fact_evidence_health_context_facts_health_context_f",
                schema: "health_context",
                table: "context_fact_evidence");

            migrationBuilder.DropForeignKey(
                name: "fk_context_quality_reviews_country_health_context_versions_con",
                schema: "health_context",
                table: "context_quality_reviews");

            migrationBuilder.DropForeignKey(
                name: "fk_context_source_observations_context_collection_runs_collect",
                schema: "health_context",
                table: "context_source_observations");

            migrationBuilder.DropForeignKey(
                name: "fk_context_source_observations_health_context_sources_source_id",
                schema: "health_context",
                table: "context_source_observations");

            migrationBuilder.DropForeignKey(
                name: "fk_contract_documents_contracts_contract_id",
                schema: "erp",
                table: "contract_documents");

            migrationBuilder.DropForeignKey(
                name: "fk_contract_line_items_contracts_contract_id",
                schema: "erp",
                table: "contract_line_items");

            migrationBuilder.DropForeignKey(
                name: "fk_contract_milestones_contracts_contract_id",
                schema: "erp",
                table: "contract_milestones");

            migrationBuilder.DropForeignKey(
                name: "fk_contract_parties_contracts_contract_id",
                schema: "erp",
                table: "contract_parties");

            migrationBuilder.DropForeignKey(
                name: "fk_contract_webhook_subscriptions_integration_contracts_integr",
                schema: "integrations",
                table: "contract_webhook_subscriptions");

            migrationBuilder.DropForeignKey(
                name: "fk_conversion_attributions_pixel_events_pixel_event_id",
                schema: "ads",
                table: "conversion_attributions");

            migrationBuilder.DropForeignKey(
                name: "fk_conversion_events_funnel_definitions_funnel_definition_id",
                schema: "telemetry",
                table: "conversion_events");

            migrationBuilder.DropForeignKey(
                name: "fk_conversion_events_session_journeys_session_journey_id",
                schema: "telemetry",
                table: "conversion_events");

            migrationBuilder.DropForeignKey(
                name: "fk_cost_center_maps_cost_centers_cost_center_id",
                schema: "accounting",
                table: "cost_center_maps");

            migrationBuilder.DropForeignKey(
                name: "fk_country_context_schedules_context_agents_agent_id",
                schema: "health_context",
                table: "country_context_schedules");

            migrationBuilder.DropForeignKey(
                name: "fk_country_health_context_versions_context_collection_runs_col",
                schema: "health_context",
                table: "country_health_context_versions");

            migrationBuilder.DropForeignKey(
                name: "fk_country_health_context_versions_country_health_contexts_cou",
                schema: "health_context",
                table: "country_health_context_versions");

            migrationBuilder.DropForeignKey(
                name: "fk_coverage_dependents_patient_coverages_patient_coverage_id",
                schema: "insurance",
                table: "coverage_dependents");

            migrationBuilder.DropForeignKey(
                name: "fk_coverage_eligibility_requests_patient_coverages_patient_cov",
                schema: "insurance",
                table: "coverage_eligibility_requests");

            migrationBuilder.DropForeignKey(
                name: "fk_coverage_eligibility_responses_coverage_eligibility_request",
                schema: "insurance",
                table: "coverage_eligibility_responses");

            migrationBuilder.DropForeignKey(
                name: "fk_creative_assets_ad_creatives_ad_creative_id",
                schema: "ads",
                table: "creative_assets");

            migrationBuilder.DropForeignKey(
                name: "fk_custom_audiences_ad_accounts_ad_account_id",
                schema: "ads",
                table: "custom_audiences");

            migrationBuilder.DropForeignKey(
                name: "fk_custom_audiences_custom_audiences_lookalike_source_audience",
                schema: "ads",
                table: "custom_audiences");

            migrationBuilder.DropForeignKey(
                name: "fk_custom_audiences_tracking_pixels_data_source_pixel_id",
                schema: "ads",
                table: "custom_audiences");

            migrationBuilder.DropForeignKey(
                name: "fk_dashboard_widgets_dashboards_dashboard_id",
                schema: "reporting",
                table: "dashboard_widgets");

            migrationBuilder.DropForeignKey(
                name: "fk_dashboard_widgets_report_definitions_report_definition_id",
                schema: "reporting",
                table: "dashboard_widgets");

            migrationBuilder.DropForeignKey(
                name: "fk_dead_letter_jobs_message_queues_queue_id",
                schema: "messaging",
                table: "dead_letter_jobs");

            migrationBuilder.DropForeignKey(
                name: "fk_dead_letter_jobs_queued_jobs_original_job_id",
                schema: "messaging",
                table: "dead_letter_jobs");

            migrationBuilder.DropForeignKey(
                name: "fk_delegated_access_approval_requests_practitioner_delegate_as",
                table: "delegated_access_approval_requests");

            migrationBuilder.DropForeignKey(
                name: "fk_delegated_access_grants_practitioner_delegate_assignments_p",
                table: "delegated_access_grants");

            migrationBuilder.DropForeignKey(
                name: "fk_delegated_permission_set_items_delegated_permission_sets_de",
                table: "delegated_permission_set_items");

            migrationBuilder.DropForeignKey(
                name: "fk_delegation_events_practitioner_delegate_assignments_practit",
                table: "delegation_events");

            migrationBuilder.DropForeignKey(
                name: "fk_delivery_proofs_shipments_shipment_id",
                schema: "tracking",
                table: "delivery_proofs");

            migrationBuilder.DropForeignKey(
                name: "fk_delivery_receipts_notification_deliveries_delivery_id",
                schema: "messaging",
                table: "delivery_receipts");

            migrationBuilder.DropForeignKey(
                name: "fk_delivery_status_snapshots_ad_accounts_ad_account_id",
                schema: "ads",
                table: "delivery_status_snapshots");

            migrationBuilder.DropForeignKey(
                name: "fk_departments_departments_parent_department_id",
                schema: "erp",
                table: "departments");

            migrationBuilder.DropForeignKey(
                name: "fk_deployments_artifacts_artifact_id",
                schema: "platform_ops",
                table: "deployments");

            migrationBuilder.DropForeignKey(
                name: "fk_deployments_service_components_service_component_id",
                schema: "platform_ops",
                table: "deployments");

            migrationBuilder.DropForeignKey(
                name: "fk_devices_users_user_id",
                schema: "iam",
                table: "devices");

            migrationBuilder.DropForeignKey(
                name: "fk_diagnostic_equipment_diagnostic_unit_sites_diagnostic_unit_",
                schema: "organization_extensions",
                table: "diagnostic_equipment");

            migrationBuilder.DropForeignKey(
                name: "fk_diagnostic_price_schedules_diagnostic_units_diagnostic_unit",
                schema: "organization_extensions",
                table: "diagnostic_price_schedules");

            migrationBuilder.DropForeignKey(
                name: "fk_diagnostic_release_events_diagnostic_report_versions_diagno",
                schema: "diagnostics",
                table: "diagnostic_release_events");

            migrationBuilder.DropForeignKey(
                name: "fk_diagnostic_report_files_diagnostic_report_versions_diagnost",
                schema: "diagnostics",
                table: "diagnostic_report_files");

            migrationBuilder.DropForeignKey(
                name: "fk_diagnostic_report_results_diagnostic_report_versions_diagno",
                schema: "diagnostics",
                table: "diagnostic_report_results");

            migrationBuilder.DropForeignKey(
                name: "fk_diagnostic_report_versions_diagnostic_report_versions_super",
                schema: "diagnostics",
                table: "diagnostic_report_versions");

            migrationBuilder.DropForeignKey(
                name: "fk_diagnostic_reports_service_requests_service_request_id",
                schema: "clinical",
                table: "diagnostic_reports");

            migrationBuilder.DropForeignKey(
                name: "fk_diagnostic_study_offerings_diagnostic_units_diagnostic_unit",
                schema: "organization_extensions",
                table: "diagnostic_study_offerings");

            migrationBuilder.DropForeignKey(
                name: "fk_diagnostic_study_prices_diagnostic_price_schedules_price_sc",
                schema: "organization_extensions",
                table: "diagnostic_study_prices");

            migrationBuilder.DropForeignKey(
                name: "fk_diagnostic_study_prices_diagnostic_study_offerings_diagnost",
                schema: "organization_extensions",
                table: "diagnostic_study_prices");

            migrationBuilder.DropForeignKey(
                name: "fk_diagnostic_unit_accreditations_diagnostic_units_diagnostic_",
                schema: "organization_extensions",
                table: "diagnostic_unit_accreditations");

            migrationBuilder.DropForeignKey(
                name: "fk_diagnostic_unit_practitioner_assignments_diagnostic_units_d",
                schema: "organization_extensions",
                table: "diagnostic_unit_practitioner_assignments");

            migrationBuilder.DropForeignKey(
                name: "fk_diagnostic_unit_sites_diagnostic_units_diagnostic_unit_id",
                schema: "organization_extensions",
                table: "diagnostic_unit_sites");

            migrationBuilder.DropForeignKey(
                name: "fk_diagnostic_unit_specialties_diagnostic_units_diagnostic_uni",
                schema: "organization_extensions",
                table: "diagnostic_unit_specialties");

            migrationBuilder.DropForeignKey(
                name: "fk_document_record_files_document_records_document_record_id",
                schema: "chart",
                table: "document_record_files");

            migrationBuilder.DropForeignKey(
                name: "fk_dynamic_enum_bindings_dynamic_enum_definitions_dynamic_enum",
                schema: "system_context",
                table: "dynamic_enum_bindings");

            migrationBuilder.DropForeignKey(
                name: "fk_dynamic_enum_bindings_system_contexts_system_context_id",
                schema: "system_context",
                table: "dynamic_enum_bindings");

            migrationBuilder.DropForeignKey(
                name: "fk_dynamic_enum_options_dynamic_enum_versions_dynamic_enum_ver",
                schema: "system_context",
                table: "dynamic_enum_options");

            migrationBuilder.DropForeignKey(
                name: "fk_dynamic_enum_versions_dynamic_enum_definitions_dynamic_enum",
                schema: "system_context",
                table: "dynamic_enum_versions");

            migrationBuilder.DropForeignKey(
                name: "fk_dynamic_field_sections_dynamic_field_sections_parent_sectio",
                schema: "forms",
                table: "dynamic_field_sections");

            migrationBuilder.DropForeignKey(
                name: "fk_emergency_staff_profiles_user_profiles_profile_id",
                schema: "profiles",
                table: "emergency_staff_profiles");

            migrationBuilder.DropForeignKey(
                name: "fk_employee_assignments_employment_records_employment_record_id",
                schema: "erp",
                table: "employee_assignments");

            migrationBuilder.DropForeignKey(
                name: "fk_employee_payments_employees_employee_id",
                schema: "accounting",
                table: "employee_payments");

            migrationBuilder.DropForeignKey(
                name: "fk_employee_payments_journal_transactions_transaction_id",
                schema: "accounting",
                table: "employee_payments");

            migrationBuilder.DropForeignKey(
                name: "fk_employment_records_contracts_contract_id",
                schema: "erp",
                table: "employment_records");

            migrationBuilder.DropForeignKey(
                name: "fk_employment_records_departments_department_id",
                schema: "erp",
                table: "employment_records");

            migrationBuilder.DropForeignKey(
                name: "fk_employment_records_positions_position_id",
                schema: "erp",
                table: "employment_records");

            migrationBuilder.DropForeignKey(
                name: "fk_encounter_locations_encounters_encounter_id",
                schema: "clinical",
                table: "encounter_locations");

            migrationBuilder.DropForeignKey(
                name: "fk_encounter_participants_encounters_encounter_id",
                schema: "clinical",
                table: "encounter_participants");

            migrationBuilder.DropForeignKey(
                name: "fk_encounters_appointments_appointment_id",
                schema: "clinical",
                table: "encounters");

            migrationBuilder.DropForeignKey(
                name: "fk_encounters_care_episodes_episode_id",
                schema: "clinical",
                table: "encounters");

            migrationBuilder.DropForeignKey(
                name: "fk_entity_registry_data_classifications_classification_id",
                schema: "system_ops",
                table: "entity_registry");

            migrationBuilder.DropForeignKey(
                name: "fk_entity_registry_data_domains_domain_id",
                schema: "system_ops",
                table: "entity_registry");

            migrationBuilder.DropForeignKey(
                name: "fk_eta_estimates_shipments_shipment_id",
                schema: "tracking",
                table: "eta_estimates");

            migrationBuilder.DropForeignKey(
                name: "fk_eta_estimates_trackable_subjects_trackable_subject_id",
                schema: "tracking",
                table: "eta_estimates");

            migrationBuilder.DropForeignKey(
                name: "fk_event_deliveries_domain_events_domain_event_id",
                schema: "messaging",
                table: "event_deliveries");

            migrationBuilder.DropForeignKey(
                name: "fk_event_deliveries_event_subscriptions_subscription_id",
                schema: "messaging",
                table: "event_deliveries");

            migrationBuilder.DropForeignKey(
                name: "fk_extension_target_policies_field_definition_sets_definition_",
                schema: "forms",
                table: "extension_target_policies");

            migrationBuilder.DropForeignKey(
                name: "fk_federated_identities_identity_providers_provider_id",
                schema: "auth_providers",
                table: "federated_identities");

            migrationBuilder.DropForeignKey(
                name: "fk_federated_login_attempts_identity_providers_provider_id",
                schema: "auth_providers",
                table: "federated_login_attempts");

            migrationBuilder.DropForeignKey(
                name: "fk_field_assignments_dynamic_field_sections_section_id",
                schema: "forms",
                table: "field_assignments");

            migrationBuilder.DropForeignKey(
                name: "fk_field_definition_set_versions_field_definition_sets_definit",
                schema: "forms",
                table: "field_definition_set_versions");

            migrationBuilder.DropForeignKey(
                name: "fk_field_permissions_roles_role_id",
                schema: "authz",
                table: "field_permissions");

            migrationBuilder.DropForeignKey(
                name: "fk_field_registry_anonymization_rules_anonymization_rule_id",
                schema: "system_ops",
                table: "field_registry");

            migrationBuilder.DropForeignKey(
                name: "fk_field_registry_data_classifications_classification_id",
                schema: "system_ops",
                table: "field_registry");

            migrationBuilder.DropForeignKey(
                name: "fk_field_registry_entity_registry_entity_registry_id",
                schema: "system_ops",
                table: "field_registry");

            migrationBuilder.DropForeignKey(
                name: "fk_field_set_members_field_definition_set_versions_definition_",
                schema: "forms",
                table: "field_set_members");

            migrationBuilder.DropForeignKey(
                name: "fk_field_value_audit_field_values_field_value_id",
                schema: "forms",
                table: "field_value_audit");

            migrationBuilder.DropForeignKey(
                name: "fk_field_values_field_assignments_assignment_id",
                schema: "forms",
                table: "field_values");

            migrationBuilder.DropForeignKey(
                name: "fk_field_values_field_values_supersedes_value_id",
                schema: "forms",
                table: "field_values");

            migrationBuilder.DropForeignKey(
                name: "fk_field_values_form_instances_form_instance_id",
                schema: "forms",
                table: "field_values");

            migrationBuilder.DropForeignKey(
                name: "fk_file_links_files_file_id",
                schema: "common",
                table: "file_links");

            migrationBuilder.DropForeignKey(
                name: "fk_file_versions_files_file_id",
                schema: "common",
                table: "file_versions");

            migrationBuilder.DropForeignKey(
                name: "fk_fiscal_periods_fiscal_years_fiscal_year_id",
                schema: "accounting",
                table: "fiscal_periods");

            migrationBuilder.DropForeignKey(
                name: "fk_gateway_connections_payment_gateways_gateway_id",
                schema: "payments",
                table: "gateway_connections");

            migrationBuilder.DropForeignKey(
                name: "fk_gateway_settlements_payment_gateways_gateway_id",
                schema: "payments",
                table: "gateway_settlements");

            migrationBuilder.DropForeignKey(
                name: "fk_geofence_events_geofences_geofence_id",
                schema: "geo",
                table: "geofence_events");

            migrationBuilder.DropForeignKey(
                name: "fk_geofence_events_tracked_subjects_tracked_subject_id",
                schema: "geo",
                table: "geofence_events");

            migrationBuilder.DropForeignKey(
                name: "fk_health_check_runs_deployments_deployment_id",
                schema: "platform_ops",
                table: "health_check_runs");

            migrationBuilder.DropForeignKey(
                name: "fk_health_check_runs_health_checks_health_check_id",
                schema: "platform_ops",
                table: "health_check_runs");

            migrationBuilder.DropForeignKey(
                name: "fk_health_checks_service_components_service_component_id",
                schema: "platform_ops",
                table: "health_checks");

            migrationBuilder.DropForeignKey(
                name: "fk_health_context_facts_country_health_context_versions_contex",
                schema: "health_context",
                table: "health_context_facts");

            migrationBuilder.DropForeignKey(
                name: "fk_health_incidents_health_checks_health_check_id",
                schema: "platform_ops",
                table: "health_incidents");

            migrationBuilder.DropForeignKey(
                name: "fk_health_incidents_service_components_service_component_id",
                schema: "platform_ops",
                table: "health_incidents");

            migrationBuilder.DropForeignKey(
                name: "fk_health_practitioner_profiles_user_profiles_profile_id",
                schema: "profiles",
                table: "health_practitioner_profiles");

            migrationBuilder.DropForeignKey(
                name: "fk_healthcare_services_practices_practice_id",
                schema: "practice",
                table: "healthcare_services");

            migrationBuilder.DropForeignKey(
                name: "fk_hospital_service_lines_hospitals_hospital_id",
                schema: "organization_extensions",
                table: "hospital_service_lines");

            migrationBuilder.DropForeignKey(
                name: "fk_identity_assertions_identity_verification_cases_identity_ve",
                schema: "identity_assurance",
                table: "identity_assertions");

            migrationBuilder.DropForeignKey(
                name: "fk_identity_authority_endpoints_identity_authorities_identity_",
                schema: "identity_assurance",
                table: "identity_authority_endpoints");

            migrationBuilder.DropForeignKey(
                name: "fk_identity_check_results_identity_checks_identity_check_id",
                schema: "identity_assurance",
                table: "identity_check_results");

            migrationBuilder.DropForeignKey(
                name: "fk_identity_checks_identity_verification_cases_identity_verifi",
                schema: "identity_assurance",
                table: "identity_checks");

            migrationBuilder.DropForeignKey(
                name: "fk_identity_evidence_records_identity_verification_cases_ident",
                schema: "identity_assurance",
                table: "identity_evidence_records");

            migrationBuilder.DropForeignKey(
                name: "fk_identity_fraud_signals_identity_verification_cases_identity",
                schema: "identity_assurance",
                table: "identity_fraud_signals");

            migrationBuilder.DropForeignKey(
                name: "fk_identity_manual_review_cases_identity_verification_cases_id",
                schema: "identity_assurance",
                table: "identity_manual_review_cases");

            migrationBuilder.DropForeignKey(
                name: "fk_identity_verification_attempts_identity_verification_cases_",
                schema: "identity_assurance",
                table: "identity_verification_attempts");

            migrationBuilder.DropForeignKey(
                name: "fk_identity_verification_cases_identity_verification_policies_",
                schema: "identity_assurance",
                table: "identity_verification_cases");

            migrationBuilder.DropForeignKey(
                name: "fk_imaging_instances_imaging_series_imaging_series_id",
                schema: "diagnostics",
                table: "imaging_instances");

            migrationBuilder.DropForeignKey(
                name: "fk_imaging_series_imaging_studies_imaging_study_id",
                schema: "diagnostics",
                table: "imaging_series");

            migrationBuilder.DropForeignKey(
                name: "fk_imaging_studies_imaging_endpoints_imaging_endpoint_id",
                schema: "diagnostics",
                table: "imaging_studies");

            migrationBuilder.DropForeignKey(
                name: "fk_inbound_messages_provider_connections_connection_id",
                schema: "integrations",
                table: "inbound_messages");

            migrationBuilder.DropForeignKey(
                name: "fk_insights_daily_ad_accounts_ad_account_id",
                schema: "ads",
                table: "insights_daily");

            migrationBuilder.DropForeignKey(
                name: "fk_insurance_claim_lines_insurance_claims_insurance_claim_id",
                schema: "insurance",
                table: "insurance_claim_lines");

            migrationBuilder.DropForeignKey(
                name: "fk_insurance_claims_insurance_carriers_insurance_carrier_id",
                schema: "insurance",
                table: "insurance_claims");

            migrationBuilder.DropForeignKey(
                name: "fk_insurance_claims_patient_coverages_patient_coverage_id",
                schema: "insurance",
                table: "insurance_claims");

            migrationBuilder.DropForeignKey(
                name: "fk_insurance_plan_benefits_insurance_plans_insurance_plan_id",
                schema: "insurance",
                table: "insurance_plan_benefits");

            migrationBuilder.DropForeignKey(
                name: "fk_insurance_plans_insurance_products_insurance_product_id",
                schema: "insurance",
                table: "insurance_plans");

            migrationBuilder.DropForeignKey(
                name: "fk_insurance_products_insurance_carriers_insurance_carrier_id",
                schema: "insurance",
                table: "insurance_products");

            migrationBuilder.DropForeignKey(
                name: "fk_insurance_reconciliation_items_claim_adjudication_versions_",
                schema: "insurance",
                table: "insurance_reconciliation_items");

            migrationBuilder.DropForeignKey(
                name: "fk_insurance_reconciliation_items_insurance_claims_insurance_c",
                schema: "insurance",
                table: "insurance_reconciliation_items");

            migrationBuilder.DropForeignKey(
                name: "fk_insurance_reconciliation_items_insurance_reconciliation_bat",
                schema: "insurance",
                table: "insurance_reconciliation_items");

            migrationBuilder.DropForeignKey(
                name: "fk_insurance_representative_profiles_user_profiles_profile_id",
                schema: "profiles",
                table: "insurance_representative_profiles");

            migrationBuilder.DropForeignKey(
                name: "fk_integration_auth_profiles_integration_contracts_integration",
                schema: "integrations",
                table: "integration_auth_profiles");

            migrationBuilder.DropForeignKey(
                name: "fk_integration_contract_versions_integration_contracts_integra",
                schema: "integrations",
                table: "integration_contract_versions");

            migrationBuilder.DropForeignKey(
                name: "fk_integration_endpoints_external_providers_provider_id",
                schema: "integrations",
                table: "integration_endpoints");

            migrationBuilder.DropForeignKey(
                name: "fk_integration_exchange_attempts_integration_exchange_records_",
                schema: "integrations",
                table: "integration_exchange_attempts");

            migrationBuilder.DropForeignKey(
                name: "fk_integration_exchange_records_integration_contract_versions_",
                schema: "integrations",
                table: "integration_exchange_records");

            migrationBuilder.DropForeignKey(
                name: "fk_integration_field_mappings_integration_endpoints_endpoint_id",
                schema: "integrations",
                table: "integration_field_mappings");

            migrationBuilder.DropForeignKey(
                name: "fk_integration_idempotency_records_integration_contracts_integ",
                schema: "integrations",
                table: "integration_idempotency_records");

            migrationBuilder.DropForeignKey(
                name: "fk_integration_sync_cursors_integration_contracts_integration_",
                schema: "integrations",
                table: "integration_sync_cursors");

            migrationBuilder.DropForeignKey(
                name: "fk_inventory_count_lines_inventory_count_sessions_inventory_co",
                schema: "pharmacy",
                table: "inventory_count_lines");

            migrationBuilder.DropForeignKey(
                name: "fk_inventory_locations_inventory_locations_parent_location_id",
                schema: "pharmacy",
                table: "inventory_locations");

            migrationBuilder.DropForeignKey(
                name: "fk_inventory_movements_inventory_items_inventory_item_id",
                schema: "clinical_ext",
                table: "inventory_movements");

            migrationBuilder.DropForeignKey(
                name: "fk_inventory_recall_holds_inventory_lots_inventory_lot_id",
                schema: "pharmacy",
                table: "inventory_recall_holds");

            migrationBuilder.DropForeignKey(
                name: "fk_inventory_reservation_lines_inventory_reservations_inventor",
                schema: "pharmacy",
                table: "inventory_reservation_lines");

            migrationBuilder.DropForeignKey(
                name: "fk_inventory_serials_inventory_lots_inventory_lot_id",
                schema: "pharmacy",
                table: "inventory_serials");

            migrationBuilder.DropForeignKey(
                name: "fk_inventory_stock_positions_inventory_locations_inventory_loc",
                schema: "pharmacy",
                table: "inventory_stock_positions");

            migrationBuilder.DropForeignKey(
                name: "fk_inventory_stock_positions_inventory_lots_inventory_lot_id",
                schema: "pharmacy",
                table: "inventory_stock_positions");

            migrationBuilder.DropForeignKey(
                name: "fk_invoice_lines_invoices_invoice_id",
                schema: "billing",
                table: "invoice_lines");

            migrationBuilder.DropForeignKey(
                name: "fk_journal_transactions_fiscal_periods_fiscal_period_id",
                schema: "accounting",
                table: "journal_transactions");

            migrationBuilder.DropForeignKey(
                name: "fk_jurisdiction_authorizations_health_practitioner_profiles_pr",
                schema: "profiles",
                table: "jurisdiction_authorizations");

            migrationBuilder.DropForeignKey(
                name: "fk_ledger_entries_accounts_account_id",
                schema: "accounting",
                table: "ledger_entries");

            migrationBuilder.DropForeignKey(
                name: "fk_ledger_entries_cost_centers_cost_center_id",
                schema: "accounting",
                table: "ledger_entries");

            migrationBuilder.DropForeignKey(
                name: "fk_ledger_entries_journal_transactions_transaction_id",
                schema: "accounting",
                table: "ledger_entries");

            migrationBuilder.DropForeignKey(
                name: "fk_liability_payments_liabilities_liability_id",
                schema: "accounting",
                table: "liability_payments");

            migrationBuilder.DropForeignKey(
                name: "fk_location_pings_tracked_subjects_tracked_subject_id",
                schema: "geo",
                table: "location_pings");

            migrationBuilder.DropForeignKey(
                name: "fk_media_annotations_clinical_media_clinical_media_id",
                schema: "diagnostics",
                table: "media_annotations");

            migrationBuilder.DropForeignKey(
                name: "fk_medication_dispensation_lines_medication_dispensations_medi",
                schema: "pharmacy",
                table: "medication_dispensation_lines");

            migrationBuilder.DropForeignKey(
                name: "fk_medication_records_medication_requests_request_id",
                schema: "clinical",
                table: "medication_records");

            migrationBuilder.DropForeignKey(
                name: "fk_medication_requests_encounters_encounter_id",
                schema: "clinical",
                table: "medication_requests");

            migrationBuilder.DropForeignKey(
                name: "fk_message_responses_outbound_messages_outbound_message_id",
                schema: "integrations",
                table: "message_responses");

            migrationBuilder.DropForeignKey(
                name: "fk_message_retries_outbound_messages_outbound_message_id",
                schema: "integrations",
                table: "message_retries");

            migrationBuilder.DropForeignKey(
                name: "fk_message_templates_message_channels_channel_id",
                schema: "messaging",
                table: "message_templates");

            migrationBuilder.DropForeignKey(
                name: "fk_mfa_factors_users_user_id",
                schema: "iam",
                table: "mfa_factors");

            migrationBuilder.DropForeignKey(
                name: "fk_network_provider_memberships_provider_networks_provider_net",
                schema: "insurance",
                table: "network_provider_memberships");

            migrationBuilder.DropForeignKey(
                name: "fk_note_release_events_clinical_note_versions_clinical_note_ve",
                schema: "chart",
                table: "note_release_events");

            migrationBuilder.DropForeignKey(
                name: "fk_notification_deliveries_messaging_providers_provider_id",
                schema: "messaging",
                table: "notification_deliveries");

            migrationBuilder.DropForeignKey(
                name: "fk_notification_deliveries_notification_requests_notification_",
                schema: "messaging",
                table: "notification_deliveries");

            migrationBuilder.DropForeignKey(
                name: "fk_notification_requests_message_channels_channel_id",
                schema: "messaging",
                table: "notification_requests");

            migrationBuilder.DropForeignKey(
                name: "fk_notification_requests_message_templates_template_id",
                schema: "messaging",
                table: "notification_requests");

            migrationBuilder.DropForeignKey(
                name: "fk_observation_components_observations_observation_id",
                schema: "clinical",
                table: "observation_components");

            migrationBuilder.DropForeignKey(
                name: "fk_observation_specimens_specimens_specimen_id",
                schema: "diagnostics",
                table: "observation_specimens");

            migrationBuilder.DropForeignKey(
                name: "fk_observations_encounters_encounter_id",
                schema: "clinical",
                table: "observations");

            migrationBuilder.DropForeignKey(
                name: "fk_order_set_items_order_sets_order_set_id",
                schema: "clinical_ext",
                table: "order_set_items");

            migrationBuilder.DropForeignKey(
                name: "fk_outbound_messages_integration_endpoints_endpoint_id",
                schema: "integrations",
                table: "outbound_messages");

            migrationBuilder.DropForeignKey(
                name: "fk_outbound_messages_provider_connections_connection_id",
                schema: "integrations",
                table: "outbound_messages");

            migrationBuilder.DropForeignKey(
                name: "fk_outbox_messages_domain_events_domain_event_id",
                schema: "messaging",
                table: "outbox_messages");

            migrationBuilder.DropForeignKey(
                name: "fk_partner_relationships_ad_partners_partner_id",
                schema: "ads",
                table: "partner_relationships");

            migrationBuilder.DropForeignKey(
                name: "fk_partner_relationships_business_managers_business_manager_id",
                schema: "ads",
                table: "partner_relationships");

            migrationBuilder.DropForeignKey(
                name: "fk_patient_coverages_insurance_plans_insurance_plan_id",
                schema: "insurance",
                table: "patient_coverages");

            migrationBuilder.DropForeignKey(
                name: "fk_patient_explanations_of_benefit_insurance_claims_insurance_",
                schema: "insurance",
                table: "patient_explanations_of_benefit");

            migrationBuilder.DropForeignKey(
                name: "fk_patient_identity_links_patient_profiles_patient_profile_id",
                schema: "profiles",
                table: "patient_identity_links");

            migrationBuilder.DropForeignKey(
                name: "fk_patient_portal_proxies_patient_profiles_patient_profile_id",
                schema: "profiles",
                table: "patient_portal_proxies");

            migrationBuilder.DropForeignKey(
                name: "fk_patient_profiles_user_profiles_profile_id",
                schema: "profiles",
                table: "patient_profiles");

            migrationBuilder.DropForeignKey(
                name: "fk_payment_disputes_payment_transactions_payment_transaction_id",
                schema: "payments",
                table: "payment_disputes");

            migrationBuilder.DropForeignKey(
                name: "fk_payment_intents_gateway_connections_gateway_connection_id",
                schema: "payments",
                table: "payment_intents");

            migrationBuilder.DropForeignKey(
                name: "fk_payment_intents_invoices_invoice_id",
                schema: "payments",
                table: "payment_intents");

            migrationBuilder.DropForeignKey(
                name: "fk_payment_intents_payment_gateways_gateway_id",
                schema: "payments",
                table: "payment_intents");

            migrationBuilder.DropForeignKey(
                name: "fk_payment_intents_payment_methods_payment_method_id",
                schema: "payments",
                table: "payment_intents");

            migrationBuilder.DropForeignKey(
                name: "fk_payment_methods_payment_gateways_gateway_id",
                schema: "payments",
                table: "payment_methods");

            migrationBuilder.DropForeignKey(
                name: "fk_payment_transactions_payment_intents_payment_intent_id",
                schema: "payments",
                table: "payment_transactions");

            migrationBuilder.DropForeignKey(
                name: "fk_payment_webhook_events_payment_gateways_gateway_id",
                schema: "payments",
                table: "payment_webhook_events");

            migrationBuilder.DropForeignKey(
                name: "fk_payments_made_bills_bill_id",
                schema: "billing",
                table: "payments_made");

            migrationBuilder.DropForeignKey(
                name: "fk_payments_received_invoices_invoice_id",
                schema: "billing",
                table: "payments_received");

            migrationBuilder.DropForeignKey(
                name: "fk_payout_items_payouts_payout_id",
                schema: "payments",
                table: "payout_items");

            migrationBuilder.DropForeignKey(
                name: "fk_payouts_payment_gateways_gateway_id",
                schema: "payments",
                table: "payouts");

            migrationBuilder.DropForeignKey(
                name: "fk_permissions_permission_categories_category_id",
                schema: "authz",
                table: "permissions");

            migrationBuilder.DropForeignKey(
                name: "fk_pharmacy_external_product_mappings_pharmacy_integration_con",
                schema: "pharmacy",
                table: "pharmacy_external_product_mappings");

            migrationBuilder.DropForeignKey(
                name: "fk_pharmacy_external_product_mappings_pharmacy_products_pharma",
                schema: "pharmacy",
                table: "pharmacy_external_product_mappings");

            migrationBuilder.DropForeignKey(
                name: "fk_pharmacy_goods_receipt_lines_pharmacy_goods_receipts_pharma",
                schema: "pharmacy",
                table: "pharmacy_goods_receipt_lines");

            migrationBuilder.DropForeignKey(
                name: "fk_pharmacy_goods_receipts_pharmacy_purchase_orders_pharmacy_p",
                schema: "pharmacy",
                table: "pharmacy_goods_receipts");

            migrationBuilder.DropForeignKey(
                name: "fk_pharmacy_integration_connections_pharmacies_pharmacy_id",
                schema: "pharmacy",
                table: "pharmacy_integration_connections");

            migrationBuilder.DropForeignKey(
                name: "fk_pharmacy_inventory_sync_items_pharmacy_inventory_sync_batch",
                schema: "pharmacy",
                table: "pharmacy_inventory_sync_items");

            migrationBuilder.DropForeignKey(
                name: "fk_pharmacy_licenses_pharmacies_pharmacy_id",
                schema: "pharmacy",
                table: "pharmacy_licenses");

            migrationBuilder.DropForeignKey(
                name: "fk_pharmacy_price_lists_pharmacies_pharmacy_id",
                schema: "pharmacy",
                table: "pharmacy_price_lists");

            migrationBuilder.DropForeignKey(
                name: "fk_pharmacy_product_identifiers_pharmacy_products_pharmacy_pro",
                schema: "pharmacy",
                table: "pharmacy_product_identifiers");

            migrationBuilder.DropForeignKey(
                name: "fk_pharmacy_product_prices_pharmacy_price_lists_pharmacy_price",
                schema: "pharmacy",
                table: "pharmacy_product_prices");

            migrationBuilder.DropForeignKey(
                name: "fk_pharmacy_product_prices_pharmacy_products_pharmacy_product_",
                schema: "pharmacy",
                table: "pharmacy_product_prices");

            migrationBuilder.DropForeignKey(
                name: "fk_pharmacy_products_pharmacies_pharmacy_id",
                schema: "pharmacy",
                table: "pharmacy_products");

            migrationBuilder.DropForeignKey(
                name: "fk_pharmacy_purchase_order_lines_pharmacy_purchase_orders_phar",
                schema: "pharmacy",
                table: "pharmacy_purchase_order_lines");

            migrationBuilder.DropForeignKey(
                name: "fk_pharmacy_purchase_orders_pharmacy_suppliers_pharmacy_suppli",
                schema: "pharmacy",
                table: "pharmacy_purchase_orders");

            migrationBuilder.DropForeignKey(
                name: "fk_pharmacy_sites_pharmacies_pharmacy_id",
                schema: "pharmacy",
                table: "pharmacy_sites");

            migrationBuilder.DropForeignKey(
                name: "fk_physical_exam_findings_clinical_note_versions_clinical_note",
                schema: "chart",
                table: "physical_exam_findings");

            migrationBuilder.DropForeignKey(
                name: "fk_pixel_events_tracking_pixels_pixel_id",
                schema: "ads",
                table: "pixel_events");

            migrationBuilder.DropForeignKey(
                name: "fk_portal_view_bindings_portal_surfaces_portal_surface_id",
                schema: "read_models",
                table: "portal_view_bindings");

            migrationBuilder.DropForeignKey(
                name: "fk_portal_view_bindings_read_model_definitions_read_model_defi",
                schema: "read_models",
                table: "portal_view_bindings");

            migrationBuilder.DropForeignKey(
                name: "fk_positions_departments_department_id",
                schema: "erp",
                table: "positions");

            migrationBuilder.DropForeignKey(
                name: "fk_post_comments_post_comments_parent_comment_id",
                schema: "community",
                table: "post_comments");

            migrationBuilder.DropForeignKey(
                name: "fk_post_comments_social_posts_post_id",
                schema: "community",
                table: "post_comments");

            migrationBuilder.DropForeignKey(
                name: "fk_post_media_social_posts_post_id",
                schema: "community",
                table: "post_media");

            migrationBuilder.DropForeignKey(
                name: "fk_post_reactions_social_posts_post_id",
                schema: "community",
                table: "post_reactions");

            migrationBuilder.DropForeignKey(
                name: "fk_practice_accreditations_practices_practice_id",
                schema: "practice",
                table: "practice_accreditations");

            migrationBuilder.DropForeignKey(
                name: "fk_practice_settings_practices_practice_id",
                schema: "practice",
                table: "practice_settings");

            migrationBuilder.DropForeignKey(
                name: "fk_practice_sites_practices_practice_id",
                schema: "practice",
                table: "practice_sites");

            migrationBuilder.DropForeignKey(
                name: "fk_practitioner_delegate_assignments_delegated_permission_sets",
                table: "practitioner_delegate_assignments");

            migrationBuilder.DropForeignKey(
                name: "fk_practitioner_languages_health_practitioner_profiles_practit",
                schema: "profiles",
                table: "practitioner_languages");

            migrationBuilder.DropForeignKey(
                name: "fk_practitioner_role_assignments_healthcare_services_healthcar",
                schema: "practice",
                table: "practitioner_role_assignments");

            migrationBuilder.DropForeignKey(
                name: "fk_practitioner_role_assignments_practices_practice_id",
                schema: "practice",
                table: "practitioner_role_assignments");

            migrationBuilder.DropForeignKey(
                name: "fk_practitioner_specialties_health_practitioner_profiles_pract",
                schema: "profiles",
                table: "practitioner_specialties");

            migrationBuilder.DropForeignKey(
                name: "fk_practitioner_specialties_professional_credentials_supportin",
                schema: "profiles",
                table: "practitioner_specialties");

            migrationBuilder.DropForeignKey(
                name: "fk_practitioner_support_assignments_practitioner_role_assignme",
                schema: "practice",
                table: "practitioner_support_assignments");

            migrationBuilder.DropForeignKey(
                name: "fk_prior_authorization_determinations_prior_authorization_item",
                schema: "insurance",
                table: "prior_authorization_determinations");

            migrationBuilder.DropForeignKey(
                name: "fk_prior_authorization_determinations_prior_authorization_requ",
                schema: "insurance",
                table: "prior_authorization_determinations");

            migrationBuilder.DropForeignKey(
                name: "fk_prior_authorization_items_prior_authorization_requests_prio",
                schema: "insurance",
                table: "prior_authorization_items");

            migrationBuilder.DropForeignKey(
                name: "fk_prior_authorization_requests_patient_coverages_patient_cove",
                schema: "insurance",
                table: "prior_authorization_requests");

            migrationBuilder.DropForeignKey(
                name: "fk_procedures_encounters_encounter_id",
                schema: "clinical",
                table: "procedures");

            migrationBuilder.DropForeignKey(
                name: "fk_professional_credentials_health_practitioner_profiles_pract",
                schema: "profiles",
                table: "professional_credentials");

            migrationBuilder.DropForeignKey(
                name: "fk_profile_follows_public_profiles_followed_public_profile_id",
                schema: "community",
                table: "profile_follows");

            migrationBuilder.DropForeignKey(
                name: "fk_provider_attribute_mappings_identity_providers_provider_id",
                schema: "auth_providers",
                table: "provider_attribute_mappings");

            migrationBuilder.DropForeignKey(
                name: "fk_provider_channel_configs_message_channels_channel_id",
                schema: "messaging",
                table: "provider_channel_configs");

            migrationBuilder.DropForeignKey(
                name: "fk_provider_channel_configs_messaging_providers_provider_id",
                schema: "messaging",
                table: "provider_channel_configs");

            migrationBuilder.DropForeignKey(
                name: "fk_provider_connections_external_providers_provider_id",
                schema: "integrations",
                table: "provider_connections");

            migrationBuilder.DropForeignKey(
                name: "fk_provider_credentials_provider_connections_connection_id",
                schema: "integrations",
                table: "provider_credentials");

            migrationBuilder.DropForeignKey(
                name: "fk_provider_networks_insurance_carriers_insurance_carrier_id",
                schema: "insurance",
                table: "provider_networks");

            migrationBuilder.DropForeignKey(
                name: "fk_provider_operator_profiles_user_profiles_profile_id",
                schema: "profiles",
                table: "provider_operator_profiles");

            migrationBuilder.DropForeignKey(
                name: "fk_provider_protocol_configs_identity_providers_provider_id",
                schema: "auth_providers",
                table: "provider_protocol_configs");

            migrationBuilder.DropForeignKey(
                name: "fk_provider_signing_keys_identity_providers_provider_id",
                schema: "auth_providers",
                table: "provider_signing_keys");

            migrationBuilder.DropForeignKey(
                name: "fk_provider_tenant_bindings_identity_providers_provider_id",
                schema: "auth_providers",
                table: "provider_tenant_bindings");

            migrationBuilder.DropForeignKey(
                name: "fk_provisioning_rules_identity_providers_provider_id",
                schema: "auth_providers",
                table: "provisioning_rules");

            migrationBuilder.DropForeignKey(
                name: "fk_purchases_journal_transactions_transaction_id",
                schema: "accounting",
                table: "purchases");

            migrationBuilder.DropForeignKey(
                name: "fk_queued_jobs_message_queues_queue_id",
                schema: "messaging",
                table: "queued_jobs");

            migrationBuilder.DropForeignKey(
                name: "fk_read_model_dependencies_read_model_definitions_read_model_d",
                schema: "read_models",
                table: "read_model_dependencies");

            migrationBuilder.DropForeignKey(
                name: "fk_read_model_refresh_runs_read_model_definitions_read_model_d",
                schema: "read_models",
                table: "read_model_refresh_runs");

            migrationBuilder.DropForeignKey(
                name: "fk_recipient_preferences_message_channels_channel_id",
                schema: "messaging",
                table: "recipient_preferences");

            migrationBuilder.DropForeignKey(
                name: "fk_refresh_tokens_sessions_session_id",
                schema: "iam",
                table: "refresh_tokens");

            migrationBuilder.DropForeignKey(
                name: "fk_reimbursements_insurance_claims_claim_id",
                schema: "billing",
                table: "reimbursements");

            migrationBuilder.DropForeignKey(
                name: "fk_related_persons_patient_profiles_patient_profile_id",
                schema: "profiles",
                table: "related_persons");

            migrationBuilder.DropForeignKey(
                name: "fk_report_columns_report_definitions_report_definition_id",
                schema: "reporting",
                table: "report_columns");

            migrationBuilder.DropForeignKey(
                name: "fk_report_definitions_report_data_sources_data_source_id",
                schema: "reporting",
                table: "report_definitions");

            migrationBuilder.DropForeignKey(
                name: "fk_report_distributions_report_executions_report_execution_id",
                schema: "reporting",
                table: "report_distributions");

            migrationBuilder.DropForeignKey(
                name: "fk_report_distributions_report_schedules_schedule_id",
                schema: "reporting",
                table: "report_distributions");

            migrationBuilder.DropForeignKey(
                name: "fk_report_executions_report_definitions_report_definition_id",
                schema: "reporting",
                table: "report_executions");

            migrationBuilder.DropForeignKey(
                name: "fk_report_executions_report_schedules_schedule_id",
                schema: "reporting",
                table: "report_executions");

            migrationBuilder.DropForeignKey(
                name: "fk_report_executions_report_versions_report_version_id",
                schema: "reporting",
                table: "report_executions");

            migrationBuilder.DropForeignKey(
                name: "fk_report_parameters_report_definitions_report_definition_id",
                schema: "reporting",
                table: "report_parameters");

            migrationBuilder.DropForeignKey(
                name: "fk_report_schedules_report_definitions_report_definition_id",
                schema: "reporting",
                table: "report_schedules");

            migrationBuilder.DropForeignKey(
                name: "fk_report_snapshots_report_executions_report_execution_id",
                schema: "reporting",
                table: "report_snapshots");

            migrationBuilder.DropForeignKey(
                name: "fk_report_subscriptions_report_schedules_report_schedule_id",
                schema: "reporting",
                table: "report_subscriptions");

            migrationBuilder.DropForeignKey(
                name: "fk_report_versions_report_definitions_report_definition_id",
                schema: "reporting",
                table: "report_versions");

            migrationBuilder.DropForeignKey(
                name: "fk_request_payloads_test_case_results_test_case_result_id",
                schema: "qa_lab",
                table: "request_payloads");

            migrationBuilder.DropForeignKey(
                name: "fk_resource_scope_grants_permissions_permission_id",
                schema: "authz",
                table: "resource_scope_grants");

            migrationBuilder.DropForeignKey(
                name: "fk_response_payloads_request_payloads_request_payload_id",
                schema: "qa_lab",
                table: "response_payloads");

            migrationBuilder.DropForeignKey(
                name: "fk_response_payloads_test_case_results_test_case_result_id",
                schema: "qa_lab",
                table: "response_payloads");

            migrationBuilder.DropForeignKey(
                name: "fk_restore_test_runs_backup_policies_backup_policy_id",
                schema: "system_ops",
                table: "restore_test_runs");

            migrationBuilder.DropForeignKey(
                name: "fk_retention_executions_entity_registry_entity_registry_id",
                schema: "system_ops",
                table: "retention_executions");

            migrationBuilder.DropForeignKey(
                name: "fk_retention_executions_retention_policies_retention_policy_id",
                schema: "system_ops",
                table: "retention_executions");

            migrationBuilder.DropForeignKey(
                name: "fk_review_dimension_scores_service_reviews_review_id",
                schema: "community",
                table: "review_dimension_scores");

            migrationBuilder.DropForeignKey(
                name: "fk_review_responses_service_reviews_review_id",
                schema: "community",
                table: "review_responses");

            migrationBuilder.DropForeignKey(
                name: "fk_role_permissions_permissions_permission_id",
                schema: "authz",
                table: "role_permissions");

            migrationBuilder.DropForeignKey(
                name: "fk_role_permissions_roles_role_id",
                schema: "authz",
                table: "role_permissions");

            migrationBuilder.DropForeignKey(
                name: "fk_roles_roles_parent_role_id",
                schema: "authz",
                table: "roles");

            migrationBuilder.DropForeignKey(
                name: "fk_run_artifacts_test_runs_test_run_id",
                schema: "qa_lab",
                table: "run_artifacts");

            migrationBuilder.DropForeignKey(
                name: "fk_sales_journal_transactions_transaction_id",
                schema: "accounting",
                table: "sales");

            migrationBuilder.DropForeignKey(
                name: "fk_schedule_rules_schedule_templates_schedule_template_id",
                schema: "scheduling",
                table: "schedule_rules");

            migrationBuilder.DropForeignKey(
                name: "fk_schedule_templates_booking_policies_booking_policy_id",
                schema: "scheduling",
                table: "schedule_templates");

            migrationBuilder.DropForeignKey(
                name: "fk_schedule_templates_practitioner_schedules_practitioner_sche",
                schema: "scheduling",
                table: "schedule_templates");

            migrationBuilder.DropForeignKey(
                name: "fk_schedule_templates_schedulable_resources_resource_id",
                schema: "scheduling",
                table: "schedule_templates");

            migrationBuilder.DropForeignKey(
                name: "fk_secretary_profiles_user_profiles_profile_id",
                schema: "profiles",
                table: "secretary_profiles");

            migrationBuilder.DropForeignKey(
                name: "fk_security_events_users_user_id",
                schema: "iam",
                table: "security_events");

            migrationBuilder.DropForeignKey(
                name: "fk_service_requests_encounters_encounter_id",
                schema: "clinical",
                table: "service_requests");

            migrationBuilder.DropForeignKey(
                name: "fk_sessions_devices_device_id",
                schema: "iam",
                table: "sessions");

            migrationBuilder.DropForeignKey(
                name: "fk_sessions_users_user_id",
                schema: "iam",
                table: "sessions");

            migrationBuilder.DropForeignKey(
                name: "fk_settlement_lines_gateway_settlements_settlement_id",
                schema: "payments",
                table: "settlement_lines");

            migrationBuilder.DropForeignKey(
                name: "fk_settlement_lines_payment_transactions_payment_transaction_id",
                schema: "payments",
                table: "settlement_lines");

            migrationBuilder.DropForeignKey(
                name: "fk_shipment_handoffs_shipments_shipment_id",
                schema: "tracking",
                table: "shipment_handoffs");

            migrationBuilder.DropForeignKey(
                name: "fk_shipments_tracking_carriers_carrier_id",
                schema: "tracking",
                table: "shipments");

            migrationBuilder.DropForeignKey(
                name: "fk_slot_holds_bookable_slots_bookable_slot_id",
                schema: "scheduling",
                table: "slot_holds");

            migrationBuilder.DropForeignKey(
                name: "fk_social_posts_public_profiles_author_public_profile_id",
                schema: "community",
                table: "social_posts");

            migrationBuilder.DropForeignKey(
                name: "fk_specimen_processing_steps_specimens_specimen_id",
                schema: "diagnostics",
                table: "specimen_processing_steps");

            migrationBuilder.DropForeignKey(
                name: "fk_system_context_bindings_system_contexts_system_context_id",
                schema: "system_context",
                table: "system_context_bindings");

            migrationBuilder.DropForeignKey(
                name: "fk_system_context_inputs_system_context_versions_system_contex",
                schema: "system_context",
                table: "system_context_inputs");

            migrationBuilder.DropForeignKey(
                name: "fk_system_context_refresh_runs_system_contexts_system_context_",
                schema: "system_context",
                table: "system_context_refresh_runs");

            migrationBuilder.DropForeignKey(
                name: "fk_system_context_versions_system_context_refresh_runs_refresh",
                schema: "system_context",
                table: "system_context_versions");

            migrationBuilder.DropForeignKey(
                name: "fk_system_context_versions_system_contexts_system_context_id",
                schema: "system_context",
                table: "system_context_versions");

            migrationBuilder.DropForeignKey(
                name: "fk_targeting_specs_ad_accounts_ad_account_id",
                schema: "ads",
                table: "targeting_specs");

            migrationBuilder.DropForeignKey(
                name: "fk_tenant_catalog_policies_value_sets_value_set_id",
                schema: "terminology",
                table: "tenant_catalog_policies");

            migrationBuilder.DropForeignKey(
                name: "fk_tenant_concept_config_catalog_concepts_concept_id",
                schema: "terminology",
                table: "tenant_concept_config");

            migrationBuilder.DropForeignKey(
                name: "fk_tenant_memberships_tenants_tenant_id",
                schema: "directory",
                table: "tenant_memberships");

            migrationBuilder.DropForeignKey(
                name: "fk_tenant_residency_bindings_data_residency_policies_residency",
                schema: "system_ops",
                table: "tenant_residency_bindings");

            migrationBuilder.DropForeignKey(
                name: "fk_tenants_tenants_parent_tenant_id",
                schema: "directory",
                table: "tenants");

            migrationBuilder.DropForeignKey(
                name: "fk_test_assertions_test_cases_test_case_id",
                schema: "qa_lab",
                table: "test_assertions");

            migrationBuilder.DropForeignKey(
                name: "fk_test_case_results_test_cases_test_case_id",
                schema: "qa_lab",
                table: "test_case_results");

            migrationBuilder.DropForeignKey(
                name: "fk_test_case_results_test_runs_test_run_id",
                schema: "qa_lab",
                table: "test_case_results");

            migrationBuilder.DropForeignKey(
                name: "fk_test_cases_test_suites_suite_id",
                schema: "qa_lab",
                table: "test_cases");

            migrationBuilder.DropForeignKey(
                name: "fk_test_fixtures_test_cases_test_case_id",
                schema: "qa_lab",
                table: "test_fixtures");

            migrationBuilder.DropForeignKey(
                name: "fk_test_fixtures_test_suites_suite_id",
                schema: "qa_lab",
                table: "test_fixtures");

            migrationBuilder.DropForeignKey(
                name: "fk_test_runs_test_environments_environment_id",
                schema: "qa_lab",
                table: "test_runs");

            migrationBuilder.DropForeignKey(
                name: "fk_test_runs_test_suites_suite_id",
                schema: "qa_lab",
                table: "test_runs");

            migrationBuilder.DropForeignKey(
                name: "fk_time_off_requests_employees_employee_id",
                schema: "erp",
                table: "time_off_requests");

            migrationBuilder.DropForeignKey(
                name: "fk_tracking_consents_tracking_purpose_definitions_purpose_defi",
                schema: "telemetry",
                table: "tracking_consents");

            migrationBuilder.DropForeignKey(
                name: "fk_tracking_disclosure_acceptances_tracking_disclosure_version",
                schema: "telemetry",
                table: "tracking_disclosure_acceptances");

            migrationBuilder.DropForeignKey(
                name: "fk_tracking_events_milestone_definitions_milestone_definition_",
                schema: "tracking",
                table: "tracking_events");

            migrationBuilder.DropForeignKey(
                name: "fk_tracking_events_trackable_subjects_trackable_subject_id",
                schema: "tracking",
                table: "tracking_events");

            migrationBuilder.DropForeignKey(
                name: "fk_tracking_pixels_business_managers_business_manager_id",
                schema: "ads",
                table: "tracking_pixels");

            migrationBuilder.DropForeignKey(
                name: "fk_tracking_sessions_tracked_subjects_tracked_subject_id",
                schema: "geo",
                table: "tracking_sessions");

            migrationBuilder.DropForeignKey(
                name: "fk_transaction_files_journal_transactions_transaction_id",
                schema: "accounting",
                table: "transaction_files");

            migrationBuilder.DropForeignKey(
                name: "fk_trips_tracking_sessions_tracking_session_id",
                schema: "geo",
                table: "trips");

            migrationBuilder.DropForeignKey(
                name: "fk_user_activity_event_properties_user_activity_events_user_ac",
                schema: "telemetry",
                table: "user_activity_event_properties");

            migrationBuilder.DropForeignKey(
                name: "fk_user_activity_events_activity_event_schema_definitions_even",
                schema: "telemetry",
                table: "user_activity_events");

            migrationBuilder.DropForeignKey(
                name: "fk_user_activity_events_analytics_subjects_analytics_subject_id",
                schema: "telemetry",
                table: "user_activity_events");

            migrationBuilder.DropForeignKey(
                name: "fk_user_global_roles_users_user_id",
                schema: "iam",
                table: "user_global_roles");

            migrationBuilder.DropForeignKey(
                name: "fk_user_permission_grants_permissions_permission_id",
                schema: "authz",
                table: "user_permission_grants");

            migrationBuilder.DropForeignKey(
                name: "fk_user_role_assignments_roles_role_id",
                schema: "authz",
                table: "user_role_assignments");

            migrationBuilder.DropForeignKey(
                name: "fk_value_set_members_catalog_concepts_concept_id",
                schema: "terminology",
                table: "value_set_members");

            migrationBuilder.DropForeignKey(
                name: "fk_value_set_members_value_set_versions_value_set_version_id",
                schema: "terminology",
                table: "value_set_members");

            migrationBuilder.DropForeignKey(
                name: "fk_value_set_rules_code_systems_code_system_id",
                schema: "terminology",
                table: "value_set_rules");

            migrationBuilder.DropForeignKey(
                name: "fk_value_set_rules_value_set_versions_value_set_version_id",
                schema: "terminology",
                table: "value_set_rules");

            migrationBuilder.DropForeignKey(
                name: "fk_value_set_versions_value_sets_value_set_id",
                schema: "terminology",
                table: "value_set_versions");

            migrationBuilder.DropForeignKey(
                name: "fk_waitlist_entries_schedulable_resources_resource_id",
                schema: "scheduling",
                table: "waitlist_entries");

            migrationBuilder.DropForeignKey(
                name: "fk_web_vitals_client_contexts_client_context_id",
                schema: "telemetry",
                table: "web_vitals");

            migrationBuilder.DropForeignKey(
                name: "fk_webhook_delivery_evidence_contract_webhook_subscriptions_we",
                schema: "integrations",
                table: "webhook_delivery_evidence");

            migrationBuilder.DropForeignKey(
                name: "fk_webhook_subscriptions_external_providers_provider_id",
                schema: "integrations",
                table: "webhook_subscriptions");

            migrationBuilder.DropIndex(
                name: "ix_webhook_subscriptions_provider_id",
                schema: "integrations",
                table: "webhook_subscriptions");

            migrationBuilder.DropIndex(
                name: "ix_webhook_delivery_evidence_webhook_subscription_id",
                schema: "integrations",
                table: "webhook_delivery_evidence");

            migrationBuilder.DropIndex(
                name: "ix_web_vitals_client_context_id",
                schema: "telemetry",
                table: "web_vitals");

            migrationBuilder.DropIndex(
                name: "ix_waitlist_entries_resource_id",
                schema: "scheduling",
                table: "waitlist_entries");

            migrationBuilder.DropIndex(
                name: "ix_value_set_versions_value_set_id",
                schema: "terminology",
                table: "value_set_versions");

            migrationBuilder.DropIndex(
                name: "ix_value_set_rules_code_system_id",
                schema: "terminology",
                table: "value_set_rules");

            migrationBuilder.DropIndex(
                name: "ix_value_set_rules_value_set_version_id",
                schema: "terminology",
                table: "value_set_rules");

            migrationBuilder.DropIndex(
                name: "ix_value_set_members_concept_id",
                schema: "terminology",
                table: "value_set_members");

            migrationBuilder.DropIndex(
                name: "ix_value_set_members_value_set_version_id",
                schema: "terminology",
                table: "value_set_members");

            migrationBuilder.DropIndex(
                name: "ix_user_role_assignments_role_id",
                schema: "authz",
                table: "user_role_assignments");

            migrationBuilder.DropIndex(
                name: "ix_user_permission_grants_permission_id",
                schema: "authz",
                table: "user_permission_grants");

            migrationBuilder.DropIndex(
                name: "ix_user_global_roles_user_id",
                schema: "iam",
                table: "user_global_roles");

            migrationBuilder.DropIndex(
                name: "ix_user_activity_events_analytics_subject_id",
                schema: "telemetry",
                table: "user_activity_events");

            migrationBuilder.DropIndex(
                name: "ix_user_activity_events_event_schema_definition_id",
                schema: "telemetry",
                table: "user_activity_events");

            migrationBuilder.DropIndex(
                name: "ix_user_activity_event_properties_user_activity_event_id",
                schema: "telemetry",
                table: "user_activity_event_properties");

            migrationBuilder.DropIndex(
                name: "ix_trips_tracking_session_id",
                schema: "geo",
                table: "trips");

            migrationBuilder.DropIndex(
                name: "ix_transaction_files_transaction_id",
                schema: "accounting",
                table: "transaction_files");

            migrationBuilder.DropIndex(
                name: "ix_tracking_sessions_tracked_subject_id",
                schema: "geo",
                table: "tracking_sessions");

            migrationBuilder.DropIndex(
                name: "ix_tracking_pixels_business_manager_id",
                schema: "ads",
                table: "tracking_pixels");

            migrationBuilder.DropIndex(
                name: "ix_tracking_events_milestone_definition_id",
                schema: "tracking",
                table: "tracking_events");

            migrationBuilder.DropIndex(
                name: "ix_tracking_events_trackable_subject_id",
                schema: "tracking",
                table: "tracking_events");

            migrationBuilder.DropIndex(
                name: "ix_tracking_disclosure_acceptances_tracking_disclosure_version",
                schema: "telemetry",
                table: "tracking_disclosure_acceptances");

            migrationBuilder.DropIndex(
                name: "ix_tracking_consents_purpose_definition_id",
                schema: "telemetry",
                table: "tracking_consents");

            migrationBuilder.DropIndex(
                name: "ix_time_off_requests_employee_id",
                schema: "erp",
                table: "time_off_requests");

            migrationBuilder.DropIndex(
                name: "ix_test_runs_environment_id",
                schema: "qa_lab",
                table: "test_runs");

            migrationBuilder.DropIndex(
                name: "ix_test_runs_suite_id",
                schema: "qa_lab",
                table: "test_runs");

            migrationBuilder.DropIndex(
                name: "ix_test_fixtures_suite_id",
                schema: "qa_lab",
                table: "test_fixtures");

            migrationBuilder.DropIndex(
                name: "ix_test_fixtures_test_case_id",
                schema: "qa_lab",
                table: "test_fixtures");

            migrationBuilder.DropIndex(
                name: "ix_test_cases_suite_id",
                schema: "qa_lab",
                table: "test_cases");

            migrationBuilder.DropIndex(
                name: "ix_test_case_results_test_case_id",
                schema: "qa_lab",
                table: "test_case_results");

            migrationBuilder.DropIndex(
                name: "ix_test_case_results_test_run_id",
                schema: "qa_lab",
                table: "test_case_results");

            migrationBuilder.DropIndex(
                name: "ix_test_assertions_test_case_id",
                schema: "qa_lab",
                table: "test_assertions");

            migrationBuilder.DropIndex(
                name: "ix_tenants_parent_tenant_id",
                schema: "directory",
                table: "tenants");

            migrationBuilder.DropIndex(
                name: "ix_tenant_residency_bindings_residency_policy_id",
                schema: "system_ops",
                table: "tenant_residency_bindings");

            migrationBuilder.DropIndex(
                name: "ix_tenant_memberships_tenant_id",
                schema: "directory",
                table: "tenant_memberships");

            migrationBuilder.DropIndex(
                name: "ix_tenant_concept_config_concept_id",
                schema: "terminology",
                table: "tenant_concept_config");

            migrationBuilder.DropIndex(
                name: "ix_tenant_catalog_policies_value_set_id",
                schema: "terminology",
                table: "tenant_catalog_policies");

            migrationBuilder.DropIndex(
                name: "ix_targeting_specs_ad_account_id",
                schema: "ads",
                table: "targeting_specs");

            migrationBuilder.DropIndex(
                name: "ix_system_context_versions_refresh_run_id",
                schema: "system_context",
                table: "system_context_versions");

            migrationBuilder.DropIndex(
                name: "ix_system_context_versions_system_context_id",
                schema: "system_context",
                table: "system_context_versions");

            migrationBuilder.DropIndex(
                name: "ix_system_context_refresh_runs_system_context_id",
                schema: "system_context",
                table: "system_context_refresh_runs");

            migrationBuilder.DropIndex(
                name: "ix_system_context_inputs_system_context_version_id",
                schema: "system_context",
                table: "system_context_inputs");

            migrationBuilder.DropIndex(
                name: "ix_system_context_bindings_system_context_id",
                schema: "system_context",
                table: "system_context_bindings");

            migrationBuilder.DropIndex(
                name: "ix_specimen_processing_steps_specimen_id",
                schema: "diagnostics",
                table: "specimen_processing_steps");

            migrationBuilder.DropIndex(
                name: "ix_social_posts_author_public_profile_id",
                schema: "community",
                table: "social_posts");

            migrationBuilder.DropIndex(
                name: "ix_slot_holds_bookable_slot_id",
                schema: "scheduling",
                table: "slot_holds");

            migrationBuilder.DropIndex(
                name: "ix_shipments_carrier_id",
                schema: "tracking",
                table: "shipments");

            migrationBuilder.DropIndex(
                name: "ix_shipment_handoffs_shipment_id",
                schema: "tracking",
                table: "shipment_handoffs");

            migrationBuilder.DropIndex(
                name: "ix_settlement_lines_payment_transaction_id",
                schema: "payments",
                table: "settlement_lines");

            migrationBuilder.DropIndex(
                name: "ix_settlement_lines_settlement_id",
                schema: "payments",
                table: "settlement_lines");

            migrationBuilder.DropIndex(
                name: "ix_sessions_device_id",
                schema: "iam",
                table: "sessions");

            migrationBuilder.DropIndex(
                name: "ix_sessions_user_id",
                schema: "iam",
                table: "sessions");

            migrationBuilder.DropIndex(
                name: "ix_service_requests_encounter_id",
                schema: "clinical",
                table: "service_requests");

            migrationBuilder.DropIndex(
                name: "ix_security_events_user_id",
                schema: "iam",
                table: "security_events");

            migrationBuilder.DropIndex(
                name: "ix_schedule_templates_booking_policy_id",
                schema: "scheduling",
                table: "schedule_templates");

            migrationBuilder.DropIndex(
                name: "ix_schedule_templates_practitioner_schedule_id",
                schema: "scheduling",
                table: "schedule_templates");

            migrationBuilder.DropIndex(
                name: "ix_schedule_templates_resource_id",
                schema: "scheduling",
                table: "schedule_templates");

            migrationBuilder.DropIndex(
                name: "ix_schedule_rules_schedule_template_id",
                schema: "scheduling",
                table: "schedule_rules");

            migrationBuilder.DropIndex(
                name: "ix_sales_transaction_id",
                schema: "accounting",
                table: "sales");

            migrationBuilder.DropIndex(
                name: "ix_run_artifacts_test_run_id",
                schema: "qa_lab",
                table: "run_artifacts");

            migrationBuilder.DropIndex(
                name: "ix_roles_parent_role_id",
                schema: "authz",
                table: "roles");

            migrationBuilder.DropIndex(
                name: "ix_role_permissions_permission_id",
                schema: "authz",
                table: "role_permissions");

            migrationBuilder.DropIndex(
                name: "ix_role_permissions_role_id",
                schema: "authz",
                table: "role_permissions");

            migrationBuilder.DropIndex(
                name: "ix_review_responses_review_id",
                schema: "community",
                table: "review_responses");

            migrationBuilder.DropIndex(
                name: "ix_review_dimension_scores_review_id",
                schema: "community",
                table: "review_dimension_scores");

            migrationBuilder.DropIndex(
                name: "ix_retention_executions_entity_registry_id",
                schema: "system_ops",
                table: "retention_executions");

            migrationBuilder.DropIndex(
                name: "ix_retention_executions_retention_policy_id",
                schema: "system_ops",
                table: "retention_executions");

            migrationBuilder.DropIndex(
                name: "ix_restore_test_runs_backup_policy_id",
                schema: "system_ops",
                table: "restore_test_runs");

            migrationBuilder.DropIndex(
                name: "ix_response_payloads_request_payload_id",
                schema: "qa_lab",
                table: "response_payloads");

            migrationBuilder.DropIndex(
                name: "ix_response_payloads_test_case_result_id",
                schema: "qa_lab",
                table: "response_payloads");

            migrationBuilder.DropIndex(
                name: "ix_resource_scope_grants_permission_id",
                schema: "authz",
                table: "resource_scope_grants");

            migrationBuilder.DropIndex(
                name: "ix_request_payloads_test_case_result_id",
                schema: "qa_lab",
                table: "request_payloads");

            migrationBuilder.DropIndex(
                name: "ix_report_versions_report_definition_id",
                schema: "reporting",
                table: "report_versions");

            migrationBuilder.DropIndex(
                name: "ix_report_subscriptions_report_schedule_id",
                schema: "reporting",
                table: "report_subscriptions");

            migrationBuilder.DropIndex(
                name: "ix_report_snapshots_report_execution_id",
                schema: "reporting",
                table: "report_snapshots");

            migrationBuilder.DropIndex(
                name: "ix_report_schedules_report_definition_id",
                schema: "reporting",
                table: "report_schedules");

            migrationBuilder.DropIndex(
                name: "ix_report_parameters_report_definition_id",
                schema: "reporting",
                table: "report_parameters");

            migrationBuilder.DropIndex(
                name: "ix_report_executions_report_definition_id",
                schema: "reporting",
                table: "report_executions");

            migrationBuilder.DropIndex(
                name: "ix_report_executions_report_version_id",
                schema: "reporting",
                table: "report_executions");

            migrationBuilder.DropIndex(
                name: "ix_report_executions_schedule_id",
                schema: "reporting",
                table: "report_executions");

            migrationBuilder.DropIndex(
                name: "ix_report_distributions_report_execution_id",
                schema: "reporting",
                table: "report_distributions");

            migrationBuilder.DropIndex(
                name: "ix_report_distributions_schedule_id",
                schema: "reporting",
                table: "report_distributions");

            migrationBuilder.DropIndex(
                name: "ix_report_definitions_data_source_id",
                schema: "reporting",
                table: "report_definitions");

            migrationBuilder.DropIndex(
                name: "ix_report_columns_report_definition_id",
                schema: "reporting",
                table: "report_columns");

            migrationBuilder.DropIndex(
                name: "ix_related_persons_patient_profile_id",
                schema: "profiles",
                table: "related_persons");

            migrationBuilder.DropIndex(
                name: "ix_reimbursements_claim_id",
                schema: "billing",
                table: "reimbursements");

            migrationBuilder.DropIndex(
                name: "ix_refresh_tokens_session_id",
                schema: "iam",
                table: "refresh_tokens");

            migrationBuilder.DropIndex(
                name: "ix_recipient_preferences_channel_id",
                schema: "messaging",
                table: "recipient_preferences");

            migrationBuilder.DropIndex(
                name: "ix_read_model_refresh_runs_read_model_definition_id",
                schema: "read_models",
                table: "read_model_refresh_runs");

            migrationBuilder.DropIndex(
                name: "ix_read_model_dependencies_read_model_definition_id",
                schema: "read_models",
                table: "read_model_dependencies");

            migrationBuilder.DropIndex(
                name: "ix_queued_jobs_queue_id",
                schema: "messaging",
                table: "queued_jobs");

            migrationBuilder.DropIndex(
                name: "ix_purchases_transaction_id",
                schema: "accounting",
                table: "purchases");

            migrationBuilder.DropIndex(
                name: "ix_provisioning_rules_provider_id",
                schema: "auth_providers",
                table: "provisioning_rules");

            migrationBuilder.DropIndex(
                name: "ix_provider_tenant_bindings_provider_id",
                schema: "auth_providers",
                table: "provider_tenant_bindings");

            migrationBuilder.DropIndex(
                name: "ix_provider_signing_keys_provider_id",
                schema: "auth_providers",
                table: "provider_signing_keys");

            migrationBuilder.DropIndex(
                name: "ix_provider_protocol_configs_provider_id",
                schema: "auth_providers",
                table: "provider_protocol_configs");

            migrationBuilder.DropIndex(
                name: "ix_provider_networks_insurance_carrier_id",
                schema: "insurance",
                table: "provider_networks");

            migrationBuilder.DropIndex(
                name: "ix_provider_credentials_connection_id",
                schema: "integrations",
                table: "provider_credentials");

            migrationBuilder.DropIndex(
                name: "ix_provider_connections_provider_id",
                schema: "integrations",
                table: "provider_connections");

            migrationBuilder.DropIndex(
                name: "ix_provider_channel_configs_channel_id",
                schema: "messaging",
                table: "provider_channel_configs");

            migrationBuilder.DropIndex(
                name: "ix_provider_channel_configs_provider_id",
                schema: "messaging",
                table: "provider_channel_configs");

            migrationBuilder.DropIndex(
                name: "ix_provider_attribute_mappings_provider_id",
                schema: "auth_providers",
                table: "provider_attribute_mappings");

            migrationBuilder.DropIndex(
                name: "ix_profile_follows_followed_public_profile_id",
                schema: "community",
                table: "profile_follows");

            migrationBuilder.DropIndex(
                name: "ix_professional_credentials_practitioner_profile_id",
                schema: "profiles",
                table: "professional_credentials");

            migrationBuilder.DropIndex(
                name: "ix_procedures_encounter_id",
                schema: "clinical",
                table: "procedures");

            migrationBuilder.DropIndex(
                name: "ix_prior_authorization_requests_patient_coverage_id",
                schema: "insurance",
                table: "prior_authorization_requests");

            migrationBuilder.DropIndex(
                name: "ix_prior_authorization_items_prior_authorization_request_id",
                schema: "insurance",
                table: "prior_authorization_items");

            migrationBuilder.DropIndex(
                name: "ix_prior_authorization_determinations_prior_authorization_item",
                schema: "insurance",
                table: "prior_authorization_determinations");

            migrationBuilder.DropIndex(
                name: "ix_prior_authorization_determinations_prior_authorization_requ",
                schema: "insurance",
                table: "prior_authorization_determinations");

            migrationBuilder.DropIndex(
                name: "ix_practitioner_support_assignments_practitioner_role_assignme",
                schema: "practice",
                table: "practitioner_support_assignments");

            migrationBuilder.DropIndex(
                name: "ix_practitioner_specialties_practitioner_profile_id",
                schema: "profiles",
                table: "practitioner_specialties");

            migrationBuilder.DropIndex(
                name: "ix_practitioner_specialties_supporting_credential_id",
                schema: "profiles",
                table: "practitioner_specialties");

            migrationBuilder.DropIndex(
                name: "ix_practitioner_role_assignments_healthcare_service_id",
                schema: "practice",
                table: "practitioner_role_assignments");

            migrationBuilder.DropIndex(
                name: "ix_practitioner_role_assignments_practice_id",
                schema: "practice",
                table: "practitioner_role_assignments");

            migrationBuilder.DropIndex(
                name: "ix_practitioner_languages_practitioner_profile_id",
                schema: "profiles",
                table: "practitioner_languages");

            migrationBuilder.DropIndex(
                name: "ix_practitioner_delegate_assignments_delegated_permission_set_",
                table: "practitioner_delegate_assignments");

            migrationBuilder.DropIndex(
                name: "ix_practice_sites_practice_id",
                schema: "practice",
                table: "practice_sites");

            migrationBuilder.DropIndex(
                name: "ix_practice_settings_practice_id",
                schema: "practice",
                table: "practice_settings");

            migrationBuilder.DropIndex(
                name: "ix_practice_accreditations_practice_id",
                schema: "practice",
                table: "practice_accreditations");

            migrationBuilder.DropIndex(
                name: "ix_post_reactions_post_id",
                schema: "community",
                table: "post_reactions");

            migrationBuilder.DropIndex(
                name: "ix_post_media_post_id",
                schema: "community",
                table: "post_media");

            migrationBuilder.DropIndex(
                name: "ix_post_comments_parent_comment_id",
                schema: "community",
                table: "post_comments");

            migrationBuilder.DropIndex(
                name: "ix_post_comments_post_id",
                schema: "community",
                table: "post_comments");

            migrationBuilder.DropIndex(
                name: "ix_positions_department_id",
                schema: "erp",
                table: "positions");

            migrationBuilder.DropIndex(
                name: "ix_portal_view_bindings_portal_surface_id",
                schema: "read_models",
                table: "portal_view_bindings");

            migrationBuilder.DropIndex(
                name: "ix_portal_view_bindings_read_model_definition_id",
                schema: "read_models",
                table: "portal_view_bindings");

            migrationBuilder.DropIndex(
                name: "ix_pixel_events_pixel_id",
                schema: "ads",
                table: "pixel_events");

            migrationBuilder.DropIndex(
                name: "ix_physical_exam_findings_clinical_note_version_id",
                schema: "chart",
                table: "physical_exam_findings");

            migrationBuilder.DropIndex(
                name: "ix_pharmacy_sites_pharmacy_id",
                schema: "pharmacy",
                table: "pharmacy_sites");

            migrationBuilder.DropIndex(
                name: "ix_pharmacy_purchase_orders_pharmacy_supplier_id",
                schema: "pharmacy",
                table: "pharmacy_purchase_orders");

            migrationBuilder.DropIndex(
                name: "ix_pharmacy_purchase_order_lines_pharmacy_purchase_order_id",
                schema: "pharmacy",
                table: "pharmacy_purchase_order_lines");

            migrationBuilder.DropIndex(
                name: "ix_pharmacy_products_pharmacy_id",
                schema: "pharmacy",
                table: "pharmacy_products");

            migrationBuilder.DropIndex(
                name: "ix_pharmacy_product_prices_pharmacy_price_list_id",
                schema: "pharmacy",
                table: "pharmacy_product_prices");

            migrationBuilder.DropIndex(
                name: "ix_pharmacy_product_prices_pharmacy_product_id",
                schema: "pharmacy",
                table: "pharmacy_product_prices");

            migrationBuilder.DropIndex(
                name: "ix_pharmacy_product_identifiers_pharmacy_product_id",
                schema: "pharmacy",
                table: "pharmacy_product_identifiers");

            migrationBuilder.DropIndex(
                name: "ix_pharmacy_price_lists_pharmacy_id",
                schema: "pharmacy",
                table: "pharmacy_price_lists");

            migrationBuilder.DropIndex(
                name: "ix_pharmacy_licenses_pharmacy_id",
                schema: "pharmacy",
                table: "pharmacy_licenses");

            migrationBuilder.DropIndex(
                name: "ix_pharmacy_inventory_sync_items_pharmacy_inventory_sync_batch",
                schema: "pharmacy",
                table: "pharmacy_inventory_sync_items");

            migrationBuilder.DropIndex(
                name: "ix_pharmacy_integration_connections_pharmacy_id",
                schema: "pharmacy",
                table: "pharmacy_integration_connections");

            migrationBuilder.DropIndex(
                name: "ix_pharmacy_goods_receipts_pharmacy_purchase_order_id",
                schema: "pharmacy",
                table: "pharmacy_goods_receipts");

            migrationBuilder.DropIndex(
                name: "ix_pharmacy_goods_receipt_lines_pharmacy_goods_receipt_id",
                schema: "pharmacy",
                table: "pharmacy_goods_receipt_lines");

            migrationBuilder.DropIndex(
                name: "ix_pharmacy_external_product_mappings_pharmacy_integration_con",
                schema: "pharmacy",
                table: "pharmacy_external_product_mappings");

            migrationBuilder.DropIndex(
                name: "ix_pharmacy_external_product_mappings_pharmacy_product_id",
                schema: "pharmacy",
                table: "pharmacy_external_product_mappings");

            migrationBuilder.DropIndex(
                name: "ix_permissions_category_id",
                schema: "authz",
                table: "permissions");

            migrationBuilder.DropIndex(
                name: "ix_payouts_gateway_id",
                schema: "payments",
                table: "payouts");

            migrationBuilder.DropIndex(
                name: "ix_payout_items_payout_id",
                schema: "payments",
                table: "payout_items");

            migrationBuilder.DropIndex(
                name: "ix_payments_received_invoice_id",
                schema: "billing",
                table: "payments_received");

            migrationBuilder.DropIndex(
                name: "ix_payments_made_bill_id",
                schema: "billing",
                table: "payments_made");

            migrationBuilder.DropIndex(
                name: "ix_payment_webhook_events_gateway_id",
                schema: "payments",
                table: "payment_webhook_events");

            migrationBuilder.DropIndex(
                name: "ix_payment_transactions_payment_intent_id",
                schema: "payments",
                table: "payment_transactions");

            migrationBuilder.DropIndex(
                name: "ix_payment_methods_gateway_id",
                schema: "payments",
                table: "payment_methods");

            migrationBuilder.DropIndex(
                name: "ix_payment_intents_gateway_connection_id",
                schema: "payments",
                table: "payment_intents");

            migrationBuilder.DropIndex(
                name: "ix_payment_intents_gateway_id",
                schema: "payments",
                table: "payment_intents");

            migrationBuilder.DropIndex(
                name: "ix_payment_intents_invoice_id",
                schema: "payments",
                table: "payment_intents");

            migrationBuilder.DropIndex(
                name: "ix_payment_intents_payment_method_id",
                schema: "payments",
                table: "payment_intents");

            migrationBuilder.DropIndex(
                name: "ix_payment_disputes_payment_transaction_id",
                schema: "payments",
                table: "payment_disputes");

            migrationBuilder.DropIndex(
                name: "ix_patient_portal_proxies_patient_profile_id",
                schema: "profiles",
                table: "patient_portal_proxies");

            migrationBuilder.DropIndex(
                name: "ix_patient_identity_links_patient_profile_id",
                schema: "profiles",
                table: "patient_identity_links");

            migrationBuilder.DropIndex(
                name: "ix_patient_explanations_of_benefit_insurance_claim_id",
                schema: "insurance",
                table: "patient_explanations_of_benefit");

            migrationBuilder.DropIndex(
                name: "ix_patient_coverages_insurance_plan_id",
                schema: "insurance",
                table: "patient_coverages");

            migrationBuilder.DropIndex(
                name: "ix_partner_relationships_business_manager_id",
                schema: "ads",
                table: "partner_relationships");

            migrationBuilder.DropIndex(
                name: "ix_partner_relationships_partner_id",
                schema: "ads",
                table: "partner_relationships");

            migrationBuilder.DropIndex(
                name: "ix_outbox_messages_domain_event_id",
                schema: "messaging",
                table: "outbox_messages");

            migrationBuilder.DropIndex(
                name: "ix_outbound_messages_connection_id",
                schema: "integrations",
                table: "outbound_messages");

            migrationBuilder.DropIndex(
                name: "ix_outbound_messages_endpoint_id",
                schema: "integrations",
                table: "outbound_messages");

            migrationBuilder.DropIndex(
                name: "ix_order_set_items_order_set_id",
                schema: "clinical_ext",
                table: "order_set_items");

            migrationBuilder.DropIndex(
                name: "ix_observations_encounter_id",
                schema: "clinical",
                table: "observations");

            migrationBuilder.DropIndex(
                name: "ix_observation_specimens_specimen_id",
                schema: "diagnostics",
                table: "observation_specimens");

            migrationBuilder.DropIndex(
                name: "ix_observation_components_observation_id",
                schema: "clinical",
                table: "observation_components");

            migrationBuilder.DropIndex(
                name: "ix_notification_requests_channel_id",
                schema: "messaging",
                table: "notification_requests");

            migrationBuilder.DropIndex(
                name: "ix_notification_requests_template_id",
                schema: "messaging",
                table: "notification_requests");

            migrationBuilder.DropIndex(
                name: "ix_notification_deliveries_notification_request_id",
                schema: "messaging",
                table: "notification_deliveries");

            migrationBuilder.DropIndex(
                name: "ix_notification_deliveries_provider_id",
                schema: "messaging",
                table: "notification_deliveries");

            migrationBuilder.DropIndex(
                name: "ix_note_release_events_clinical_note_version_id",
                schema: "chart",
                table: "note_release_events");

            migrationBuilder.DropIndex(
                name: "ix_network_provider_memberships_provider_network_id",
                schema: "insurance",
                table: "network_provider_memberships");

            migrationBuilder.DropIndex(
                name: "ix_mfa_factors_user_id",
                schema: "iam",
                table: "mfa_factors");

            migrationBuilder.DropIndex(
                name: "ix_message_templates_channel_id",
                schema: "messaging",
                table: "message_templates");

            migrationBuilder.DropIndex(
                name: "ix_message_retries_outbound_message_id",
                schema: "integrations",
                table: "message_retries");

            migrationBuilder.DropIndex(
                name: "ix_message_responses_outbound_message_id",
                schema: "integrations",
                table: "message_responses");

            migrationBuilder.DropIndex(
                name: "ix_medication_requests_encounter_id",
                schema: "clinical",
                table: "medication_requests");

            migrationBuilder.DropIndex(
                name: "ix_medication_records_request_id",
                schema: "clinical",
                table: "medication_records");

            migrationBuilder.DropIndex(
                name: "ix_medication_dispensation_lines_medication_dispensation_id",
                schema: "pharmacy",
                table: "medication_dispensation_lines");

            migrationBuilder.DropIndex(
                name: "ix_media_annotations_clinical_media_id",
                schema: "diagnostics",
                table: "media_annotations");

            migrationBuilder.DropIndex(
                name: "ix_location_pings_tracked_subject_id",
                schema: "geo",
                table: "location_pings");

            migrationBuilder.DropIndex(
                name: "ix_liability_payments_liability_id",
                schema: "accounting",
                table: "liability_payments");

            migrationBuilder.DropIndex(
                name: "ix_ledger_entries_account_id",
                schema: "accounting",
                table: "ledger_entries");

            migrationBuilder.DropIndex(
                name: "ix_ledger_entries_cost_center_id",
                schema: "accounting",
                table: "ledger_entries");

            migrationBuilder.DropIndex(
                name: "ix_ledger_entries_transaction_id",
                schema: "accounting",
                table: "ledger_entries");

            migrationBuilder.DropIndex(
                name: "ix_jurisdiction_authorizations_practitioner_profile_id",
                schema: "profiles",
                table: "jurisdiction_authorizations");

            migrationBuilder.DropIndex(
                name: "ix_journal_transactions_fiscal_period_id",
                schema: "accounting",
                table: "journal_transactions");

            migrationBuilder.DropIndex(
                name: "ix_invoice_lines_invoice_id",
                schema: "billing",
                table: "invoice_lines");

            migrationBuilder.DropIndex(
                name: "ix_inventory_stock_positions_inventory_location_id",
                schema: "pharmacy",
                table: "inventory_stock_positions");

            migrationBuilder.DropIndex(
                name: "ix_inventory_stock_positions_inventory_lot_id",
                schema: "pharmacy",
                table: "inventory_stock_positions");

            migrationBuilder.DropIndex(
                name: "ix_inventory_serials_inventory_lot_id",
                schema: "pharmacy",
                table: "inventory_serials");

            migrationBuilder.DropIndex(
                name: "ix_inventory_reservation_lines_inventory_reservation_id",
                schema: "pharmacy",
                table: "inventory_reservation_lines");

            migrationBuilder.DropIndex(
                name: "ix_inventory_recall_holds_inventory_lot_id",
                schema: "pharmacy",
                table: "inventory_recall_holds");

            migrationBuilder.DropIndex(
                name: "ix_inventory_movements_inventory_item_id",
                schema: "clinical_ext",
                table: "inventory_movements");

            migrationBuilder.DropIndex(
                name: "ix_inventory_locations_parent_location_id",
                schema: "pharmacy",
                table: "inventory_locations");

            migrationBuilder.DropIndex(
                name: "ix_inventory_count_lines_inventory_count_session_id",
                schema: "pharmacy",
                table: "inventory_count_lines");

            migrationBuilder.DropIndex(
                name: "ix_integration_sync_cursors_integration_contract_id",
                schema: "integrations",
                table: "integration_sync_cursors");

            migrationBuilder.DropIndex(
                name: "ix_integration_idempotency_records_integration_contract_id",
                schema: "integrations",
                table: "integration_idempotency_records");

            migrationBuilder.DropIndex(
                name: "ix_integration_field_mappings_endpoint_id",
                schema: "integrations",
                table: "integration_field_mappings");

            migrationBuilder.DropIndex(
                name: "ix_integration_exchange_records_integration_contract_version_id",
                schema: "integrations",
                table: "integration_exchange_records");

            migrationBuilder.DropIndex(
                name: "ix_integration_exchange_attempts_integration_exchange_record_id",
                schema: "integrations",
                table: "integration_exchange_attempts");

            migrationBuilder.DropIndex(
                name: "ix_integration_endpoints_provider_id",
                schema: "integrations",
                table: "integration_endpoints");

            migrationBuilder.DropIndex(
                name: "ix_integration_contract_versions_integration_contract_id",
                schema: "integrations",
                table: "integration_contract_versions");

            migrationBuilder.DropIndex(
                name: "ix_integration_auth_profiles_integration_contract_id",
                schema: "integrations",
                table: "integration_auth_profiles");

            migrationBuilder.DropIndex(
                name: "ix_insurance_reconciliation_items_claim_adjudication_version_id",
                schema: "insurance",
                table: "insurance_reconciliation_items");

            migrationBuilder.DropIndex(
                name: "ix_insurance_reconciliation_items_insurance_claim_id",
                schema: "insurance",
                table: "insurance_reconciliation_items");

            migrationBuilder.DropIndex(
                name: "ix_insurance_reconciliation_items_insurance_reconciliation_bat",
                schema: "insurance",
                table: "insurance_reconciliation_items");

            migrationBuilder.DropIndex(
                name: "ix_insurance_products_insurance_carrier_id",
                schema: "insurance",
                table: "insurance_products");

            migrationBuilder.DropIndex(
                name: "ix_insurance_plans_insurance_product_id",
                schema: "insurance",
                table: "insurance_plans");

            migrationBuilder.DropIndex(
                name: "ix_insurance_plan_benefits_insurance_plan_id",
                schema: "insurance",
                table: "insurance_plan_benefits");

            migrationBuilder.DropIndex(
                name: "ix_insurance_claims_insurance_carrier_id",
                schema: "insurance",
                table: "insurance_claims");

            migrationBuilder.DropIndex(
                name: "ix_insurance_claims_patient_coverage_id",
                schema: "insurance",
                table: "insurance_claims");

            migrationBuilder.DropIndex(
                name: "ix_insurance_claim_lines_insurance_claim_id",
                schema: "insurance",
                table: "insurance_claim_lines");

            migrationBuilder.DropIndex(
                name: "ix_insights_daily_ad_account_id",
                schema: "ads",
                table: "insights_daily");

            migrationBuilder.DropIndex(
                name: "ix_inbound_messages_connection_id",
                schema: "integrations",
                table: "inbound_messages");

            migrationBuilder.DropIndex(
                name: "ix_imaging_studies_imaging_endpoint_id",
                schema: "diagnostics",
                table: "imaging_studies");

            migrationBuilder.DropIndex(
                name: "ix_imaging_series_imaging_study_id",
                schema: "diagnostics",
                table: "imaging_series");

            migrationBuilder.DropIndex(
                name: "ix_imaging_instances_imaging_series_id",
                schema: "diagnostics",
                table: "imaging_instances");

            migrationBuilder.DropIndex(
                name: "ix_identity_verification_cases_identity_verification_policy_id",
                schema: "identity_assurance",
                table: "identity_verification_cases");

            migrationBuilder.DropIndex(
                name: "ix_identity_verification_attempts_identity_verification_case_id",
                schema: "identity_assurance",
                table: "identity_verification_attempts");

            migrationBuilder.DropIndex(
                name: "ix_identity_manual_review_cases_identity_verification_case_id",
                schema: "identity_assurance",
                table: "identity_manual_review_cases");

            migrationBuilder.DropIndex(
                name: "ix_identity_fraud_signals_identity_verification_case_id",
                schema: "identity_assurance",
                table: "identity_fraud_signals");

            migrationBuilder.DropIndex(
                name: "ix_identity_evidence_records_identity_verification_case_id",
                schema: "identity_assurance",
                table: "identity_evidence_records");

            migrationBuilder.DropIndex(
                name: "ix_identity_checks_identity_verification_case_id",
                schema: "identity_assurance",
                table: "identity_checks");

            migrationBuilder.DropIndex(
                name: "ix_identity_check_results_identity_check_id",
                schema: "identity_assurance",
                table: "identity_check_results");

            migrationBuilder.DropIndex(
                name: "ix_identity_authority_endpoints_identity_authority_id",
                schema: "identity_assurance",
                table: "identity_authority_endpoints");

            migrationBuilder.DropIndex(
                name: "ix_identity_assertions_identity_verification_case_id",
                schema: "identity_assurance",
                table: "identity_assertions");

            migrationBuilder.DropIndex(
                name: "ix_hospital_service_lines_hospital_id",
                schema: "organization_extensions",
                table: "hospital_service_lines");

            migrationBuilder.DropIndex(
                name: "ix_healthcare_services_practice_id",
                schema: "practice",
                table: "healthcare_services");

            migrationBuilder.DropIndex(
                name: "ix_health_incidents_health_check_id",
                schema: "platform_ops",
                table: "health_incidents");

            migrationBuilder.DropIndex(
                name: "ix_health_incidents_service_component_id",
                schema: "platform_ops",
                table: "health_incidents");

            migrationBuilder.DropIndex(
                name: "ix_health_context_facts_context_version_id",
                schema: "health_context",
                table: "health_context_facts");

            migrationBuilder.DropIndex(
                name: "ix_health_checks_service_component_id",
                schema: "platform_ops",
                table: "health_checks");

            migrationBuilder.DropIndex(
                name: "ix_health_check_runs_deployment_id",
                schema: "platform_ops",
                table: "health_check_runs");

            migrationBuilder.DropIndex(
                name: "ix_health_check_runs_health_check_id",
                schema: "platform_ops",
                table: "health_check_runs");

            migrationBuilder.DropIndex(
                name: "ix_geofence_events_geofence_id",
                schema: "geo",
                table: "geofence_events");

            migrationBuilder.DropIndex(
                name: "ix_geofence_events_tracked_subject_id",
                schema: "geo",
                table: "geofence_events");

            migrationBuilder.DropIndex(
                name: "ix_gateway_settlements_gateway_id",
                schema: "payments",
                table: "gateway_settlements");

            migrationBuilder.DropIndex(
                name: "ix_gateway_connections_gateway_id",
                schema: "payments",
                table: "gateway_connections");

            migrationBuilder.DropIndex(
                name: "ix_fiscal_periods_fiscal_year_id",
                schema: "accounting",
                table: "fiscal_periods");

            migrationBuilder.DropIndex(
                name: "ix_file_versions_file_id",
                schema: "common",
                table: "file_versions");

            migrationBuilder.DropIndex(
                name: "ix_file_links_file_id",
                schema: "common",
                table: "file_links");

            migrationBuilder.DropIndex(
                name: "ix_field_values_assignment_id",
                schema: "forms",
                table: "field_values");

            migrationBuilder.DropIndex(
                name: "ix_field_values_form_instance_id",
                schema: "forms",
                table: "field_values");

            migrationBuilder.DropIndex(
                name: "ix_field_values_supersedes_value_id",
                schema: "forms",
                table: "field_values");

            migrationBuilder.DropIndex(
                name: "ix_field_value_audit_field_value_id",
                schema: "forms",
                table: "field_value_audit");

            migrationBuilder.DropIndex(
                name: "ix_field_set_members_definition_set_version_id",
                schema: "forms",
                table: "field_set_members");

            migrationBuilder.DropIndex(
                name: "ix_field_registry_anonymization_rule_id",
                schema: "system_ops",
                table: "field_registry");

            migrationBuilder.DropIndex(
                name: "ix_field_registry_classification_id",
                schema: "system_ops",
                table: "field_registry");

            migrationBuilder.DropIndex(
                name: "ix_field_registry_entity_registry_id",
                schema: "system_ops",
                table: "field_registry");

            migrationBuilder.DropIndex(
                name: "ix_field_permissions_role_id",
                schema: "authz",
                table: "field_permissions");

            migrationBuilder.DropIndex(
                name: "ix_field_definition_set_versions_definition_set_id",
                schema: "forms",
                table: "field_definition_set_versions");

            migrationBuilder.DropIndex(
                name: "ix_field_assignments_section_id",
                schema: "forms",
                table: "field_assignments");

            migrationBuilder.DropIndex(
                name: "ix_federated_login_attempts_provider_id",
                schema: "auth_providers",
                table: "federated_login_attempts");

            migrationBuilder.DropIndex(
                name: "ix_federated_identities_provider_id",
                schema: "auth_providers",
                table: "federated_identities");

            migrationBuilder.DropIndex(
                name: "ix_extension_target_policies_definition_set_id",
                schema: "forms",
                table: "extension_target_policies");

            migrationBuilder.DropIndex(
                name: "ix_event_deliveries_domain_event_id",
                schema: "messaging",
                table: "event_deliveries");

            migrationBuilder.DropIndex(
                name: "ix_event_deliveries_subscription_id",
                schema: "messaging",
                table: "event_deliveries");

            migrationBuilder.DropIndex(
                name: "ix_eta_estimates_shipment_id",
                schema: "tracking",
                table: "eta_estimates");

            migrationBuilder.DropIndex(
                name: "ix_eta_estimates_trackable_subject_id",
                schema: "tracking",
                table: "eta_estimates");

            migrationBuilder.DropIndex(
                name: "ix_entity_registry_classification_id",
                schema: "system_ops",
                table: "entity_registry");

            migrationBuilder.DropIndex(
                name: "ix_entity_registry_domain_id",
                schema: "system_ops",
                table: "entity_registry");

            migrationBuilder.DropIndex(
                name: "ix_encounters_appointment_id",
                schema: "clinical",
                table: "encounters");

            migrationBuilder.DropIndex(
                name: "ix_encounters_episode_id",
                schema: "clinical",
                table: "encounters");

            migrationBuilder.DropIndex(
                name: "ix_encounter_participants_encounter_id",
                schema: "clinical",
                table: "encounter_participants");

            migrationBuilder.DropIndex(
                name: "ix_encounter_locations_encounter_id",
                schema: "clinical",
                table: "encounter_locations");

            migrationBuilder.DropIndex(
                name: "ix_employment_records_contract_id",
                schema: "erp",
                table: "employment_records");

            migrationBuilder.DropIndex(
                name: "ix_employment_records_department_id",
                schema: "erp",
                table: "employment_records");

            migrationBuilder.DropIndex(
                name: "ix_employment_records_position_id",
                schema: "erp",
                table: "employment_records");

            migrationBuilder.DropIndex(
                name: "ix_employee_payments_employee_id",
                schema: "accounting",
                table: "employee_payments");

            migrationBuilder.DropIndex(
                name: "ix_employee_payments_transaction_id",
                schema: "accounting",
                table: "employee_payments");

            migrationBuilder.DropIndex(
                name: "ix_employee_assignments_employment_record_id",
                schema: "erp",
                table: "employee_assignments");

            migrationBuilder.DropIndex(
                name: "ix_dynamic_field_sections_parent_section_id",
                schema: "forms",
                table: "dynamic_field_sections");

            migrationBuilder.DropIndex(
                name: "ix_dynamic_enum_versions_dynamic_enum_definition_id",
                schema: "system_context",
                table: "dynamic_enum_versions");

            migrationBuilder.DropIndex(
                name: "ix_dynamic_enum_options_dynamic_enum_version_id",
                schema: "system_context",
                table: "dynamic_enum_options");

            migrationBuilder.DropIndex(
                name: "ix_dynamic_enum_bindings_dynamic_enum_definition_id",
                schema: "system_context",
                table: "dynamic_enum_bindings");

            migrationBuilder.DropIndex(
                name: "ix_dynamic_enum_bindings_system_context_id",
                schema: "system_context",
                table: "dynamic_enum_bindings");

            migrationBuilder.DropIndex(
                name: "ix_document_record_files_document_record_id",
                schema: "chart",
                table: "document_record_files");

            migrationBuilder.DropIndex(
                name: "ix_diagnostic_unit_specialties_diagnostic_unit_id",
                schema: "organization_extensions",
                table: "diagnostic_unit_specialties");

            migrationBuilder.DropIndex(
                name: "ix_diagnostic_unit_sites_diagnostic_unit_id",
                schema: "organization_extensions",
                table: "diagnostic_unit_sites");

            migrationBuilder.DropIndex(
                name: "ix_diagnostic_unit_practitioner_assignments_diagnostic_unit_id",
                schema: "organization_extensions",
                table: "diagnostic_unit_practitioner_assignments");

            migrationBuilder.DropIndex(
                name: "ix_diagnostic_unit_accreditations_diagnostic_unit_id",
                schema: "organization_extensions",
                table: "diagnostic_unit_accreditations");

            migrationBuilder.DropIndex(
                name: "ix_diagnostic_study_prices_diagnostic_study_offering_id",
                schema: "organization_extensions",
                table: "diagnostic_study_prices");

            migrationBuilder.DropIndex(
                name: "ix_diagnostic_study_prices_price_schedule_id",
                schema: "organization_extensions",
                table: "diagnostic_study_prices");

            migrationBuilder.DropIndex(
                name: "ix_diagnostic_study_offerings_diagnostic_unit_id",
                schema: "organization_extensions",
                table: "diagnostic_study_offerings");

            migrationBuilder.DropIndex(
                name: "ix_diagnostic_reports_service_request_id",
                schema: "clinical",
                table: "diagnostic_reports");

            migrationBuilder.DropIndex(
                name: "ix_diagnostic_report_versions_supersedes_version_id",
                schema: "diagnostics",
                table: "diagnostic_report_versions");

            migrationBuilder.DropIndex(
                name: "ix_diagnostic_report_results_diagnostic_report_version_id",
                schema: "diagnostics",
                table: "diagnostic_report_results");

            migrationBuilder.DropIndex(
                name: "ix_diagnostic_report_files_diagnostic_report_version_id",
                schema: "diagnostics",
                table: "diagnostic_report_files");

            migrationBuilder.DropIndex(
                name: "ix_diagnostic_release_events_diagnostic_report_version_id",
                schema: "diagnostics",
                table: "diagnostic_release_events");

            migrationBuilder.DropIndex(
                name: "ix_diagnostic_price_schedules_diagnostic_unit_id",
                schema: "organization_extensions",
                table: "diagnostic_price_schedules");

            migrationBuilder.DropIndex(
                name: "ix_diagnostic_equipment_diagnostic_unit_site_id",
                schema: "organization_extensions",
                table: "diagnostic_equipment");

            migrationBuilder.DropIndex(
                name: "ix_devices_user_id",
                schema: "iam",
                table: "devices");

            migrationBuilder.DropIndex(
                name: "ix_deployments_artifact_id",
                schema: "platform_ops",
                table: "deployments");

            migrationBuilder.DropIndex(
                name: "ix_deployments_service_component_id",
                schema: "platform_ops",
                table: "deployments");

            migrationBuilder.DropIndex(
                name: "ix_departments_parent_department_id",
                schema: "erp",
                table: "departments");

            migrationBuilder.DropIndex(
                name: "ix_delivery_status_snapshots_ad_account_id",
                schema: "ads",
                table: "delivery_status_snapshots");

            migrationBuilder.DropIndex(
                name: "ix_delivery_receipts_delivery_id",
                schema: "messaging",
                table: "delivery_receipts");

            migrationBuilder.DropIndex(
                name: "ix_delivery_proofs_shipment_id",
                schema: "tracking",
                table: "delivery_proofs");

            migrationBuilder.DropIndex(
                name: "ix_delegation_events_practitioner_delegate_assignment_id",
                table: "delegation_events");

            migrationBuilder.DropIndex(
                name: "ix_delegated_permission_set_items_delegated_permission_set_id",
                table: "delegated_permission_set_items");

            migrationBuilder.DropIndex(
                name: "ix_delegated_access_grants_practitioner_delegate_assignment_id",
                table: "delegated_access_grants");

            migrationBuilder.DropIndex(
                name: "ix_delegated_access_approval_requests_practitioner_delegate_as",
                table: "delegated_access_approval_requests");

            migrationBuilder.DropIndex(
                name: "ix_dead_letter_jobs_original_job_id",
                schema: "messaging",
                table: "dead_letter_jobs");

            migrationBuilder.DropIndex(
                name: "ix_dead_letter_jobs_queue_id",
                schema: "messaging",
                table: "dead_letter_jobs");

            migrationBuilder.DropIndex(
                name: "ix_dashboard_widgets_dashboard_id",
                schema: "reporting",
                table: "dashboard_widgets");

            migrationBuilder.DropIndex(
                name: "ix_dashboard_widgets_report_definition_id",
                schema: "reporting",
                table: "dashboard_widgets");

            migrationBuilder.DropIndex(
                name: "ix_custom_audiences_ad_account_id",
                schema: "ads",
                table: "custom_audiences");

            migrationBuilder.DropIndex(
                name: "ix_custom_audiences_data_source_pixel_id",
                schema: "ads",
                table: "custom_audiences");

            migrationBuilder.DropIndex(
                name: "ix_custom_audiences_lookalike_source_audience_id",
                schema: "ads",
                table: "custom_audiences");

            migrationBuilder.DropIndex(
                name: "ix_creative_assets_ad_creative_id",
                schema: "ads",
                table: "creative_assets");

            migrationBuilder.DropIndex(
                name: "ix_coverage_eligibility_responses_coverage_eligibility_request",
                schema: "insurance",
                table: "coverage_eligibility_responses");

            migrationBuilder.DropIndex(
                name: "ix_coverage_eligibility_requests_patient_coverage_id",
                schema: "insurance",
                table: "coverage_eligibility_requests");

            migrationBuilder.DropIndex(
                name: "ix_coverage_dependents_patient_coverage_id",
                schema: "insurance",
                table: "coverage_dependents");

            migrationBuilder.DropIndex(
                name: "ix_country_health_context_versions_collection_run_id",
                schema: "health_context",
                table: "country_health_context_versions");

            migrationBuilder.DropIndex(
                name: "ix_country_health_context_versions_country_health_context_id",
                schema: "health_context",
                table: "country_health_context_versions");

            migrationBuilder.DropIndex(
                name: "ix_country_context_schedules_agent_id",
                schema: "health_context",
                table: "country_context_schedules");

            migrationBuilder.DropIndex(
                name: "ix_cost_center_maps_cost_center_id",
                schema: "accounting",
                table: "cost_center_maps");

            migrationBuilder.DropIndex(
                name: "ix_conversion_events_funnel_definition_id",
                schema: "telemetry",
                table: "conversion_events");

            migrationBuilder.DropIndex(
                name: "ix_conversion_events_session_journey_id",
                schema: "telemetry",
                table: "conversion_events");

            migrationBuilder.DropIndex(
                name: "ix_conversion_attributions_pixel_event_id",
                schema: "ads",
                table: "conversion_attributions");

            migrationBuilder.DropIndex(
                name: "ix_contract_webhook_subscriptions_integration_contract_id",
                schema: "integrations",
                table: "contract_webhook_subscriptions");

            migrationBuilder.DropIndex(
                name: "ix_contract_parties_contract_id",
                schema: "erp",
                table: "contract_parties");

            migrationBuilder.DropIndex(
                name: "ix_contract_milestones_contract_id",
                schema: "erp",
                table: "contract_milestones");

            migrationBuilder.DropIndex(
                name: "ix_contract_line_items_contract_id",
                schema: "erp",
                table: "contract_line_items");

            migrationBuilder.DropIndex(
                name: "ix_contract_documents_contract_id",
                schema: "erp",
                table: "contract_documents");

            migrationBuilder.DropIndex(
                name: "ix_context_source_observations_collection_run_id",
                schema: "health_context",
                table: "context_source_observations");

            migrationBuilder.DropIndex(
                name: "ix_context_source_observations_source_id",
                schema: "health_context",
                table: "context_source_observations");

            migrationBuilder.DropIndex(
                name: "ix_context_quality_reviews_context_version_id",
                schema: "health_context",
                table: "context_quality_reviews");

            migrationBuilder.DropIndex(
                name: "ix_context_fact_evidence_health_context_fact_id",
                schema: "health_context",
                table: "context_fact_evidence");

            migrationBuilder.DropIndex(
                name: "ix_context_fact_evidence_source_observation_id",
                schema: "health_context",
                table: "context_fact_evidence");

            migrationBuilder.DropIndex(
                name: "ix_context_collection_runs_agent_id",
                schema: "health_context",
                table: "context_collection_runs");

            migrationBuilder.DropIndex(
                name: "ix_context_collection_runs_schedule_id",
                schema: "health_context",
                table: "context_collection_runs");

            migrationBuilder.DropIndex(
                name: "ix_consent_provisions_consent_id",
                schema: "consent",
                table: "consent_provisions");

            migrationBuilder.DropIndex(
                name: "ix_conditions_encounter_id",
                schema: "clinical",
                table: "conditions");

            migrationBuilder.DropIndex(
                name: "ix_concept_properties_concept_id",
                schema: "terminology",
                table: "concept_properties");

            migrationBuilder.DropIndex(
                name: "ix_component_tools_service_component_id",
                schema: "platform_ops",
                table: "component_tools");

            migrationBuilder.DropIndex(
                name: "ix_code_systems_source_id",
                schema: "terminology",
                table: "code_systems");

            migrationBuilder.DropIndex(
                name: "ix_code_system_versions_code_system_id",
                schema: "terminology",
                table: "code_system_versions");

            migrationBuilder.DropIndex(
                name: "ix_clinical_units_parent_unit_id",
                schema: "practice",
                table: "clinical_units");

            migrationBuilder.DropIndex(
                name: "ix_clinical_units_practice_site_id",
                schema: "practice",
                table: "clinical_units");

            migrationBuilder.DropIndex(
                name: "ix_clinical_note_versions_supersedes_version_id",
                schema: "chart",
                table: "clinical_note_versions");

            migrationBuilder.DropIndex(
                name: "ix_clinical_note_signatures_clinical_note_version_id",
                schema: "chart",
                table: "clinical_note_signatures");

            migrationBuilder.DropIndex(
                name: "ix_clinical_alerts_rule_id",
                schema: "clinical_ext",
                table: "clinical_alerts");

            migrationBuilder.DropIndex(
                name: "ix_claim_lines_claim_id",
                schema: "billing",
                table: "claim_lines");

            migrationBuilder.DropIndex(
                name: "ix_claim_line_adjudications_claim_adjudication_version_id",
                schema: "insurance",
                table: "claim_line_adjudications");

            migrationBuilder.DropIndex(
                name: "ix_claim_line_adjudications_insurance_claim_line_id",
                schema: "insurance",
                table: "claim_line_adjudications");

            migrationBuilder.DropIndex(
                name: "ix_claim_disputes_insurance_claim_id",
                schema: "insurance",
                table: "claim_disputes");

            migrationBuilder.DropIndex(
                name: "ix_claim_appeal_decisions_claim_dispute_id",
                schema: "insurance",
                table: "claim_appeal_decisions");

            migrationBuilder.DropIndex(
                name: "ix_claim_adjudication_versions_insurance_claim_id",
                schema: "insurance",
                table: "claim_adjudication_versions");

            migrationBuilder.DropIndex(
                name: "ix_chart_template_assignments_template_id",
                schema: "chart",
                table: "chart_template_assignments");

            migrationBuilder.DropIndex(
                name: "ix_catalog_import_batches_source_id",
                schema: "terminology",
                table: "catalog_import_batches");

            migrationBuilder.DropIndex(
                name: "ix_catalog_concepts_code_system_version_id",
                schema: "terminology",
                table: "catalog_concepts");

            migrationBuilder.DropIndex(
                name: "ix_care_team_members_care_team_id",
                schema: "clinical_ext",
                table: "care_team_members");

            migrationBuilder.DropIndex(
                name: "ix_care_spaces_clinical_unit_id",
                schema: "practice",
                table: "care_spaces");

            migrationBuilder.DropIndex(
                name: "ix_care_spaces_parent_space_id",
                schema: "practice",
                table: "care_spaces");

            migrationBuilder.DropIndex(
                name: "ix_care_spaces_practice_site_id",
                schema: "practice",
                table: "care_spaces");

            migrationBuilder.DropIndex(
                name: "ix_care_plan_activities_care_plan_id",
                schema: "chart",
                table: "care_plan_activities");

            migrationBuilder.DropIndex(
                name: "ix_campaigns_ad_account_id",
                schema: "ads",
                table: "campaigns");

            migrationBuilder.DropIndex(
                name: "ix_budget_lines_budget_id",
                schema: "billing",
                table: "budget_lines");

            migrationBuilder.DropIndex(
                name: "ix_broker_commission_statements_broker_carrier_agreement_id",
                schema: "insurance",
                table: "broker_commission_statements");

            migrationBuilder.DropIndex(
                name: "ix_broker_commission_statements_insurance_broker_id",
                schema: "insurance",
                table: "broker_commission_statements");

            migrationBuilder.DropIndex(
                name: "ix_broker_clients_insurance_broker_id",
                schema: "insurance",
                table: "broker_clients");

            migrationBuilder.DropIndex(
                name: "ix_broker_carrier_agreements_insurance_broker_id",
                schema: "insurance",
                table: "broker_carrier_agreements");

            migrationBuilder.DropIndex(
                name: "ix_broker_carrier_agreements_insurance_carrier_id",
                schema: "insurance",
                table: "broker_carrier_agreements");

            migrationBuilder.DropIndex(
                name: "ix_branches_tenant_id",
                schema: "directory",
                table: "branches");

            migrationBuilder.DropIndex(
                name: "ix_branch_memberships_branch_id",
                schema: "directory",
                table: "branch_memberships");

            migrationBuilder.DropIndex(
                name: "ix_branch_memberships_tenant_membership_id",
                schema: "directory",
                table: "branch_memberships");

            migrationBuilder.DropIndex(
                name: "ix_booking_reschedules_booking_id",
                schema: "scheduling",
                table: "booking_reschedules");

            migrationBuilder.DropIndex(
                name: "ix_booking_cancellations_booking_id",
                schema: "scheduling",
                table: "booking_cancellations");

            migrationBuilder.DropIndex(
                name: "ix_bookable_slots_resource_id",
                schema: "scheduling",
                table: "bookable_slots");

            migrationBuilder.DropIndex(
                name: "ix_bookable_slots_schedule_template_id",
                schema: "scheduling",
                table: "bookable_slots");

            migrationBuilder.DropIndex(
                name: "ix_bills_vendor_id",
                schema: "billing",
                table: "bills");

            migrationBuilder.DropIndex(
                name: "ix_bill_lines_bill_id",
                schema: "billing",
                table: "bill_lines");

            migrationBuilder.DropIndex(
                name: "ix_availability_slots_schedule_id",
                schema: "clinical_ext",
                table: "availability_slots");

            migrationBuilder.DropIndex(
                name: "ix_availability_exceptions_resource_id",
                schema: "scheduling",
                table: "availability_exceptions");

            migrationBuilder.DropIndex(
                name: "ix_authentication_credentials_user_id",
                schema: "iam",
                table: "authentication_credentials");

            migrationBuilder.DropIndex(
                name: "ix_attribution_settings_ad_account_id",
                schema: "ads",
                table: "attribution_settings");

            migrationBuilder.DropIndex(
                name: "ix_asset_depreciations_asset_id",
                schema: "accounting",
                table: "asset_depreciations");

            migrationBuilder.DropIndex(
                name: "ix_assertion_results_test_assertion_id",
                schema: "qa_lab",
                table: "assertion_results");

            migrationBuilder.DropIndex(
                name: "ix_assertion_results_test_case_result_id",
                schema: "qa_lab",
                table: "assertion_results");

            migrationBuilder.DropIndex(
                name: "ix_artifacts_service_component_id",
                schema: "platform_ops",
                table: "artifacts");

            migrationBuilder.DropIndex(
                name: "ix_appointment_reminders_booking_id",
                schema: "scheduling",
                table: "appointment_reminders");

            migrationBuilder.DropIndex(
                name: "ix_appointment_bookings_appointment_id",
                schema: "scheduling",
                table: "appointment_bookings");

            migrationBuilder.DropIndex(
                name: "ix_appointment_bookings_bookable_slot_id",
                schema: "scheduling",
                table: "appointment_bookings");

            migrationBuilder.DropIndex(
                name: "ix_ads_ad_set_id",
                schema: "ads",
                table: "ads");

            migrationBuilder.DropIndex(
                name: "ix_ads_creative_id",
                schema: "ads",
                table: "ads");

            migrationBuilder.DropIndex(
                name: "ix_ad_sets_campaign_id",
                schema: "ads",
                table: "ad_sets");

            migrationBuilder.DropIndex(
                name: "ix_ad_sets_targeting_spec_id",
                schema: "ads",
                table: "ad_sets");

            migrationBuilder.DropIndex(
                name: "ix_ad_placements_ad_set_id",
                schema: "ads",
                table: "ad_placements");

            migrationBuilder.DropIndex(
                name: "ix_ad_invoices_ad_account_id",
                schema: "ads",
                table: "ad_invoices");

            migrationBuilder.DropIndex(
                name: "ix_ad_invoice_lines_ad_invoice_id",
                schema: "ads",
                table: "ad_invoice_lines");

            migrationBuilder.DropIndex(
                name: "ix_ad_creatives_ad_account_id",
                schema: "ads",
                table: "ad_creatives");

            migrationBuilder.DropIndex(
                name: "ix_ad_billing_events_ad_account_id",
                schema: "ads",
                table: "ad_billing_events");

            migrationBuilder.DropIndex(
                name: "ix_ad_accounts_business_manager_id",
                schema: "ads",
                table: "ad_accounts");

            migrationBuilder.DropIndex(
                name: "ix_ad_account_users_ad_account_id",
                schema: "ads",
                table: "ad_account_users");

            migrationBuilder.DropIndex(
                name: "ix_activity_event_schema_definitions_purpose_definition_id",
                schema: "telemetry",
                table: "activity_event_schema_definitions");

            migrationBuilder.DropIndex(
                name: "ix_accounts_account_group_id",
                schema: "accounting",
                table: "accounts");

            migrationBuilder.DropIndex(
                name: "ix_accounts_parent_account_id",
                schema: "accounting",
                table: "accounts");

            migrationBuilder.DropIndex(
                name: "ix_account_link_requests_provider_id",
                schema: "auth_providers",
                table: "account_link_requests");

            migrationBuilder.DropIndex(
                name: "ix_account_groups_parent_group_id",
                schema: "accounting",
                table: "account_groups");
        }
    }
}

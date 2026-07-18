using System;
using System.Net;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Salud.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "authz");

            migrationBuilder.EnsureSchema(
                name: "accounting");

            migrationBuilder.EnsureSchema(
                name: "auth_providers");

            migrationBuilder.EnsureSchema(
                name: "audit");

            migrationBuilder.EnsureSchema(
                name: "telemetry");

            migrationBuilder.EnsureSchema(
                name: "ads");

            migrationBuilder.EnsureSchema(
                name: "common");

            migrationBuilder.EnsureSchema(
                name: "profiles");

            migrationBuilder.EnsureSchema(
                name: "clinical");

            migrationBuilder.EnsureSchema(
                name: "system_ops");

            migrationBuilder.EnsureSchema(
                name: "scheduling");

            migrationBuilder.EnsureSchema(
                name: "platform_ops");

            migrationBuilder.EnsureSchema(
                name: "qa_lab");

            migrationBuilder.EnsureSchema(
                name: "iam");

            migrationBuilder.EnsureSchema(
                name: "clinical_ext");

            migrationBuilder.EnsureSchema(
                name: "billing");

            migrationBuilder.EnsureSchema(
                name: "directory");

            migrationBuilder.EnsureSchema(
                name: "insurance");

            migrationBuilder.EnsureSchema(
                name: "chart");

            migrationBuilder.EnsureSchema(
                name: "practice");

            migrationBuilder.EnsureSchema(
                name: "terminology");

            migrationBuilder.EnsureSchema(
                name: "diagnostics");

            migrationBuilder.EnsureSchema(
                name: "consent");

            migrationBuilder.EnsureSchema(
                name: "community");

            migrationBuilder.EnsureSchema(
                name: "health_context");

            migrationBuilder.EnsureSchema(
                name: "erp");

            migrationBuilder.EnsureSchema(
                name: "integrations");

            migrationBuilder.EnsureSchema(
                name: "reporting");

            migrationBuilder.EnsureSchema(
                name: "messaging");

            migrationBuilder.EnsureSchema(
                name: "tracking");

            migrationBuilder.EnsureSchema(
                name: "organization_extensions");

            migrationBuilder.EnsureSchema(
                name: "system_context");

            migrationBuilder.EnsureSchema(
                name: "forms");

            migrationBuilder.EnsureSchema(
                name: "payments");

            migrationBuilder.EnsureSchema(
                name: "geo");

            migrationBuilder.EnsureSchema(
                name: "identity_assurance");

            migrationBuilder.EnsureSchema(
                name: "pharmacy");

            migrationBuilder.EnsureSchema(
                name: "read_models");

            migrationBuilder.CreateTable(
                name: "access_policies",
                schema: "authz",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    effect_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    target_resource = table.Column<string>(type: "text", nullable: true),
                    condition_json = table.Column<string>(type: "jsonb", nullable: true),
                    priority = table.Column<int>(type: "integer", nullable: true),
                    state_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_access_policies", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "account_groups",
                schema: "accounting",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    practice_id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    parent_group_id = table.Column<Guid>(type: "uuid", nullable: true),
                    account_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    ordinal = table.Column<int>(type: "integer", nullable: true),
                    is_system = table.Column<bool>(type: "boolean", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_account_groups", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "account_link_requests",
                schema: "auth_providers",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    provider_id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    external_subject = table.Column<string>(type: "text", nullable: false),
                    link_token_hash = table.Column<string>(type: "text", nullable: false),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    expires_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    completed_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_account_link_requests", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "accounts",
                schema: "accounting",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    practice_id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    account_group_id = table.Column<Guid>(type: "uuid", nullable: true),
                    account_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    normal_balance_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    parent_account_id = table.Column<Guid>(type: "uuid", nullable: true),
                    currency_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    is_configurable = table.Column<bool>(type: "boolean", nullable: false),
                    is_system = table.Column<bool>(type: "boolean", nullable: true),
                    is_postable = table.Column<bool>(type: "boolean", nullable: false),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_accounts", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "accounts_history",
                schema: "audit",
                columns: table => new
                {
                    history_id = table.Column<Guid>(type: "uuid", nullable: false),
                    account_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_no = table.Column<int>(type: "integer", nullable: false),
                    operation_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    data_snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    changed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    change_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_accounts_history", x => x.history_id);
                });

            migrationBuilder.CreateTable(
                name: "activity_event_schema_definitions",
                schema: "telemetry",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    event_name = table.Column<string>(type: "text", nullable: false),
                    schema_version = table.Column<int>(type: "integer", nullable: false),
                    purpose_definition_id = table.Column<Guid>(type: "uuid", nullable: false),
                    portal_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    property_schema_json = table.Column<string>(type: "jsonb", nullable: true),
                    prohibited_property_patterns_json = table.Column<string>(type: "jsonb", nullable: true),
                    pii_classification_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    phi_allowed = table.Column<bool>(type: "boolean", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    effective_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    effective_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_activity_event_schema_definitions", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "ad_account_users",
                schema: "ads",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    ad_account_id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    partner_id = table.Column<Guid>(type: "uuid", nullable: true),
                    role_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tasks_json = table.Column<string>(type: "jsonb", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ad_account_users", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "ad_accounts",
                schema: "ads",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    business_manager_id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    external_account_ref = table.Column<string>(type: "text", nullable: false),
                    currency_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    time_zone = table.Column<string>(type: "text", nullable: true),
                    account_status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    spend_cap_amount = table.Column<decimal>(type: "numeric", nullable: true),
                    amount_spent = table.Column<decimal>(type: "numeric", nullable: true),
                    funding_payment_method_id = table.Column<Guid>(type: "uuid", nullable: true),
                    disable_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ad_accounts", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "ad_accounts_history",
                schema: "audit",
                columns: table => new
                {
                    history_id = table.Column<Guid>(type: "uuid", nullable: false),
                    ad_account_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_no = table.Column<int>(type: "integer", nullable: false),
                    operation_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    data_snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    changed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    change_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ad_accounts_history", x => x.history_id);
                });

            migrationBuilder.CreateTable(
                name: "ad_billing_events",
                schema: "ads",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    ad_account_id = table.Column<Guid>(type: "uuid", nullable: false),
                    billing_event_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    amount = table.Column<decimal>(type: "numeric", nullable: false),
                    currency_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    period_start = table.Column<DateOnly>(type: "date", nullable: true),
                    period_end = table.Column<DateOnly>(type: "date", nullable: true),
                    external_billing_ref = table.Column<string>(type: "text", nullable: true),
                    occurred_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    recorded_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ad_billing_events", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "ad_creatives",
                schema: "ads",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    ad_account_id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    format_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    title = table.Column<string>(type: "text", nullable: true),
                    body = table.Column<string>(type: "text", nullable: true),
                    call_to_action_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    link_url = table.Column<string>(type: "text", nullable: true),
                    display_url = table.Column<string>(type: "text", nullable: true),
                    object_story_json = table.Column<string>(type: "jsonb", nullable: true),
                    primary_media_file_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ad_creatives", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "ad_creatives_history",
                schema: "audit",
                columns: table => new
                {
                    history_id = table.Column<Guid>(type: "uuid", nullable: false),
                    ad_creative_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_no = table.Column<int>(type: "integer", nullable: false),
                    operation_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    data_snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    changed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    change_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ad_creatives_history", x => x.history_id);
                });

            migrationBuilder.CreateTable(
                name: "ad_invoice_lines",
                schema: "ads",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    ad_invoice_id = table.Column<Guid>(type: "uuid", nullable: false),
                    campaign_ref_id = table.Column<Guid>(type: "uuid", nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    impressions = table.Column<long>(type: "bigint", nullable: true),
                    clicks = table.Column<long>(type: "bigint", nullable: true),
                    amount = table.Column<decimal>(type: "numeric", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ad_invoice_lines", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "ad_invoices",
                schema: "ads",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    ad_account_id = table.Column<Guid>(type: "uuid", nullable: false),
                    invoice_number = table.Column<string>(type: "text", nullable: false),
                    period_start = table.Column<DateOnly>(type: "date", nullable: false),
                    period_end = table.Column<DateOnly>(type: "date", nullable: false),
                    subtotal = table.Column<decimal>(type: "numeric", nullable: true),
                    tax_total = table.Column<decimal>(type: "numeric", nullable: true),
                    total = table.Column<decimal>(type: "numeric", nullable: true),
                    currency_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    payment_intent_id = table.Column<Guid>(type: "uuid", nullable: true),
                    issued_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ad_invoices", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "ad_partners",
                schema: "ads",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    partner_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    external_partner_ref = table.Column<string>(type: "text", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    contact_json = table.Column<string>(type: "jsonb", nullable: true),
                    state_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ad_partners", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "ad_placements",
                schema: "ads",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    ad_set_id = table.Column<Guid>(type: "uuid", nullable: false),
                    platform_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    position_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    device_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    is_enabled = table.Column<bool>(type: "boolean", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ad_placements", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "ad_sets",
                schema: "ads",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    campaign_id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    optimization_goal_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    billing_event_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    bid_amount = table.Column<decimal>(type: "numeric", nullable: true),
                    bid_strategy_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    daily_budget = table.Column<decimal>(type: "numeric", nullable: true),
                    lifetime_budget = table.Column<decimal>(type: "numeric", nullable: true),
                    targeting_spec_id = table.Column<Guid>(type: "uuid", nullable: true),
                    promoted_object_json = table.Column<string>(type: "jsonb", nullable: true),
                    pacing_type_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    effective_status_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    start_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    end_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    external_adset_ref = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ad_sets", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "ad_sets_history",
                schema: "audit",
                columns: table => new
                {
                    history_id = table.Column<Guid>(type: "uuid", nullable: false),
                    ad_set_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_no = table.Column<int>(type: "integer", nullable: false),
                    operation_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    data_snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    changed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    change_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ad_sets_history", x => x.history_id);
                });

            migrationBuilder.CreateTable(
                name: "addresses",
                schema: "common",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    owner_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    owner_id = table.Column<Guid>(type: "uuid", nullable: false),
                    use_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    type_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    lines = table.Column<string>(type: "text", nullable: true),
                    city = table.Column<string>(type: "text", nullable: true),
                    administrative_area_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    postal_code = table.Column<string>(type: "text", nullable: true),
                    country_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    latitude = table.Column<decimal>(type: "numeric", nullable: true),
                    longitude = table.Column<decimal>(type: "numeric", nullable: true),
                    valid_from = table.Column<DateOnly>(type: "date", nullable: true),
                    valid_to = table.Column<DateOnly>(type: "date", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_addresses", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "administrator_profiles",
                schema: "profiles",
                columns: table => new
                {
                    profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    administrator_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    administrative_level_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_administrator_profiles", x => x.profile_id);
                });

            migrationBuilder.CreateTable(
                name: "ads",
                schema: "ads",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    ad_set_id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    creative_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tracking_specs_json = table.Column<string>(type: "jsonb", nullable: true),
                    conversion_domain = table.Column<string>(type: "text", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    effective_status_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    review_feedback_json = table.Column<string>(type: "jsonb", nullable: true),
                    external_ad_ref = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ads", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "ads_history",
                schema: "audit",
                columns: table => new
                {
                    history_id = table.Column<Guid>(type: "uuid", nullable: false),
                    ad_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_no = table.Column<int>(type: "integer", nullable: false),
                    operation_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    data_snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    changed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    change_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ads_history", x => x.history_id);
                });

            migrationBuilder.CreateTable(
                name: "allergy_intolerances",
                schema: "clinical",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    patient_profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    substance_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    type_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    category_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    criticality_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    clinical_status_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    verification_status_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_allergy_intolerances", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "allergy_intolerances_history",
                schema: "audit",
                columns: table => new
                {
                    history_id = table.Column<Guid>(type: "uuid", nullable: false),
                    allergy_intolerance_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_no = table.Column<int>(type: "integer", nullable: false),
                    operation_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    data_snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    changed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    change_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_allergy_intolerances_history", x => x.history_id);
                });

            migrationBuilder.CreateTable(
                name: "allergy_reactions",
                schema: "clinical",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    allergy_id = table.Column<Guid>(type: "uuid", nullable: false),
                    manifestation_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    severity_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    description = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_allergy_reactions", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "analytics_governance_log",
                schema: "audit",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    actor_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    action_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    purpose_definition_id = table.Column<Guid>(type: "uuid", nullable: true),
                    export_reference = table.Column<string>(type: "text", nullable: true),
                    affected_subject_count = table.Column<long>(type: "bigint", nullable: true),
                    query_hash = table.Column<string>(type: "text", nullable: true),
                    approval_status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    occurred_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_analytics_governance_log", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "analytics_subjects",
                schema: "telemetry",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    patient_profile_id = table.Column<Guid>(type: "uuid", nullable: true),
                    pseudonymous_subject_key = table.Column<string>(type: "text", nullable: false),
                    key_version = table.Column<int>(type: "integer", nullable: true),
                    rotated_from_subject_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_from_consent_id = table.Column<Guid>(type: "uuid", nullable: true),
                    deactivated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_analytics_subjects", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "anonymization_rules",
                schema: "system_ops",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "text", nullable: false),
                    technique_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    parameters_json = table.Column<string>(type: "jsonb", nullable: true),
                    description = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_anonymization_rules", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "appointment_bookings",
                schema: "scheduling",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    patient_profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    bookable_slot_id = table.Column<Guid>(type: "uuid", nullable: false),
                    resource_id = table.Column<Guid>(type: "uuid", nullable: true),
                    appointment_id = table.Column<Guid>(type: "uuid", nullable: true),
                    service_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    booking_channel_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    booked_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    confirmed_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    checked_in_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    reason_text = table.Column<string>(type: "text", nullable: true),
                    booking_policy_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_appointment_bookings", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "appointment_bookings_history",
                schema: "audit",
                columns: table => new
                {
                    history_id = table.Column<Guid>(type: "uuid", nullable: false),
                    appointment_booking_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_no = table.Column<int>(type: "integer", nullable: false),
                    operation_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    data_snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    changed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    change_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_appointment_bookings_history", x => x.history_id);
                });

            migrationBuilder.CreateTable(
                name: "appointment_reminders",
                schema: "scheduling",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    booking_id = table.Column<Guid>(type: "uuid", nullable: false),
                    channel_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    offset_minutes = table.Column<int>(type: "integer", nullable: false),
                    scheduled_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    sent_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    notification_request_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_appointment_reminders", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "appointments",
                schema: "clinical",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    patient_profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    practitioner_profile_id = table.Column<Guid>(type: "uuid", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    branch_id = table.Column<Guid>(type: "uuid", nullable: true),
                    type_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    channel_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    start_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    end_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    reason_text = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_appointments", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "artifacts",
                schema: "platform_ops",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    service_component_id = table.Column<Guid>(type: "uuid", nullable: true),
                    produced_by_tool_id = table.Column<Guid>(type: "uuid", nullable: true),
                    artifact_ref = table.Column<string>(type: "text", nullable: false),
                    artifact_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    version = table.Column<string>(type: "text", nullable: true),
                    semver = table.Column<string>(type: "text", nullable: true),
                    git_ref = table.Column<string>(type: "text", nullable: true),
                    commit_sha = table.Column<string>(type: "text", nullable: true),
                    content_hash = table.Column<string>(type: "text", nullable: true),
                    storage_uri = table.Column<string>(type: "text", nullable: true),
                    file_id = table.Column<Guid>(type: "uuid", nullable: true),
                    size_bytes = table.Column<int>(type: "integer", nullable: true),
                    is_immutable = table.Column<bool>(type: "boolean", nullable: true),
                    built_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    state_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_artifacts", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "assertion_results",
                schema: "qa_lab",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    test_case_result_id = table.Column<Guid>(type: "uuid", nullable: false),
                    test_assertion_id = table.Column<Guid>(type: "uuid", nullable: false),
                    passed = table.Column<bool>(type: "boolean", nullable: false),
                    actual_value = table.Column<string>(type: "text", nullable: true),
                    message = table.Column<string>(type: "text", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    recorded_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_assertion_results", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "asset_depreciations",
                schema: "accounting",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    asset_id = table.Column<Guid>(type: "uuid", nullable: false),
                    fiscal_period_id = table.Column<Guid>(type: "uuid", nullable: false),
                    amount = table.Column<decimal>(type: "numeric", nullable: false),
                    book_value_after = table.Column<decimal>(type: "numeric", nullable: true),
                    transaction_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_asset_depreciations", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "assets",
                schema: "accounting",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    practice_id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    asset_type_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    account_id = table.Column<Guid>(type: "uuid", nullable: true),
                    acquisition_date = table.Column<DateOnly>(type: "date", nullable: true),
                    acquisition_cost = table.Column<decimal>(type: "numeric", nullable: true),
                    depreciation_method_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    useful_life_months = table.Column<int>(type: "integer", nullable: true),
                    salvage_value = table.Column<decimal>(type: "numeric", nullable: true),
                    accumulated_depreciation = table.Column<decimal>(type: "numeric", nullable: true),
                    book_value = table.Column<decimal>(type: "numeric", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_assets", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "assets_history",
                schema: "audit",
                columns: table => new
                {
                    history_id = table.Column<Guid>(type: "uuid", nullable: false),
                    asset_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_no = table.Column<int>(type: "integer", nullable: false),
                    operation_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    data_snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    changed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    change_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_assets_history", x => x.history_id);
                });

            migrationBuilder.CreateTable(
                name: "attribution_settings",
                schema: "ads",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    ad_account_id = table.Column<Guid>(type: "uuid", nullable: false),
                    click_window_days = table.Column<int>(type: "integer", nullable: false),
                    view_window_days = table.Column<int>(type: "integer", nullable: false),
                    attribution_model_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    is_default = table.Column<bool>(type: "boolean", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_attribution_settings", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "audit_log",
                schema: "audit",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    branch_id = table.Column<Guid>(type: "uuid", nullable: true),
                    action = table.Column<string>(type: "text", nullable: false),
                    entity = table.Column<string>(type: "text", nullable: false),
                    entity_id = table.Column<Guid>(type: "uuid", nullable: true),
                    outcome_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    ip = table.Column<IPAddress>(type: "inet", nullable: true),
                    device_id = table.Column<Guid>(type: "uuid", nullable: true),
                    previous_hash = table.Column<string>(type: "text", nullable: true),
                    record_hash = table.Column<string>(type: "text", nullable: false),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    recorded_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_audit_log", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "authentication_credentials",
                schema: "iam",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    method_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    external_subject = table.Column<string>(type: "text", nullable: true),
                    secret_hash = table.Column<string>(type: "text", nullable: true),
                    hash_algorithm_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    public_key = table.Column<string>(type: "text", nullable: true),
                    identity_provider = table.Column<string>(type: "text", nullable: true),
                    state_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    last_used_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    expires_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_authentication_credentials", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "availability_exceptions",
                schema: "scheduling",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    resource_id = table.Column<Guid>(type: "uuid", nullable: false),
                    exception_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    start_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    end_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    reason = table.Column<string>(type: "text", nullable: true),
                    is_available = table.Column<bool>(type: "boolean", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_availability_exceptions", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "availability_slots",
                schema: "clinical_ext",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    schedule_id = table.Column<Guid>(type: "uuid", nullable: true),
                    practitioner_profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    care_space_id = table.Column<Guid>(type: "uuid", nullable: true),
                    start_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    end_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    appointment_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_availability_slots", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "backup_policies",
                schema: "system_ops",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    resource_scope_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    backup_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    rpo_seconds = table.Column<int>(type: "integer", nullable: true),
                    rto_seconds = table.Column<int>(type: "integer", nullable: true),
                    retention_days = table.Column<int>(type: "integer", nullable: true),
                    immutable_copy_required = table.Column<bool>(type: "boolean", nullable: true),
                    encryption_required = table.Column<bool>(type: "boolean", nullable: true),
                    restore_test_frequency_days = table.Column<int>(type: "integer", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_backup_policies", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "bill_lines",
                schema: "billing",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    bill_id = table.Column<Guid>(type: "uuid", nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    quantity = table.Column<decimal>(type: "numeric", nullable: false),
                    unit_price = table.Column<decimal>(type: "numeric", nullable: false),
                    tax_amount = table.Column<decimal>(type: "numeric", nullable: true),
                    line_total = table.Column<decimal>(type: "numeric", nullable: true),
                    expense_account_id = table.Column<Guid>(type: "uuid", nullable: true),
                    cost_center_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_bill_lines", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "bills",
                schema: "billing",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    practice_id = table.Column<Guid>(type: "uuid", nullable: false),
                    vendor_id = table.Column<Guid>(type: "uuid", nullable: false),
                    bill_number = table.Column<string>(type: "text", nullable: false),
                    issue_date = table.Column<DateOnly>(type: "date", nullable: false),
                    due_date = table.Column<DateOnly>(type: "date", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    subtotal = table.Column<decimal>(type: "numeric", nullable: true),
                    tax_total = table.Column<decimal>(type: "numeric", nullable: true),
                    total = table.Column<decimal>(type: "numeric", nullable: true),
                    paid_total = table.Column<decimal>(type: "numeric", nullable: true),
                    balance = table.Column<decimal>(type: "numeric", nullable: true),
                    transaction_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_bills", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "bills_history",
                schema: "audit",
                columns: table => new
                {
                    history_id = table.Column<Guid>(type: "uuid", nullable: false),
                    bill_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_no = table.Column<int>(type: "integer", nullable: false),
                    operation_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    data_snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    changed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    change_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_bills_history", x => x.history_id);
                });

            migrationBuilder.CreateTable(
                name: "bookable_slots",
                schema: "scheduling",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    resource_id = table.Column<Guid>(type: "uuid", nullable: false),
                    schedule_template_id = table.Column<Guid>(type: "uuid", nullable: true),
                    service_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    start_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    end_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    capacity = table.Column<int>(type: "integer", nullable: false),
                    remaining_capacity = table.Column<int>(type: "integer", nullable: false),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_bookable_slots", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "booking_cancellations",
                schema: "scheduling",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    booking_id = table.Column<Guid>(type: "uuid", nullable: false),
                    reason_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    cancelled_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    is_no_show = table.Column<bool>(type: "boolean", nullable: true),
                    fee_amount = table.Column<decimal>(type: "numeric", nullable: true),
                    currency_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    fee_payment_intent_id = table.Column<Guid>(type: "uuid", nullable: true),
                    cancelled_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_booking_cancellations", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "booking_policies",
                schema: "scheduling",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    practice_id = table.Column<Guid>(type: "uuid", nullable: true),
                    code = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    min_notice_minutes = table.Column<int>(type: "integer", nullable: true),
                    max_advance_days = table.Column<int>(type: "integer", nullable: true),
                    cancellation_window_minutes = table.Column<int>(type: "integer", nullable: true),
                    no_show_fee_amount = table.Column<decimal>(type: "numeric", nullable: true),
                    currency_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    allow_overbooking = table.Column<bool>(type: "boolean", nullable: true),
                    max_active_per_patient = table.Column<int>(type: "integer", nullable: true),
                    hold_ttl_seconds = table.Column<int>(type: "integer", nullable: true),
                    state_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_booking_policies", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "booking_policies_history",
                schema: "audit",
                columns: table => new
                {
                    history_id = table.Column<Guid>(type: "uuid", nullable: false),
                    booking_policy_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_no = table.Column<int>(type: "integer", nullable: false),
                    operation_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    data_snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    changed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    change_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_booking_policies_history", x => x.history_id);
                });

            migrationBuilder.CreateTable(
                name: "booking_reschedules",
                schema: "scheduling",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    booking_id = table.Column<Guid>(type: "uuid", nullable: false),
                    from_slot_id = table.Column<Guid>(type: "uuid", nullable: false),
                    to_slot_id = table.Column<Guid>(type: "uuid", nullable: false),
                    reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    rescheduled_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    occurred_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    recorded_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_booking_reschedules", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "branch_memberships",
                schema: "directory",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_membership_id = table.Column<Guid>(type: "uuid", nullable: false),
                    branch_id = table.Column<Guid>(type: "uuid", nullable: false),
                    local_role_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_branch_memberships", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "branches",
                schema: "directory",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    branch_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    time_zone = table.Column<string>(type: "text", nullable: true),
                    latitude = table.Column<decimal>(type: "numeric", nullable: true),
                    longitude = table.Column<decimal>(type: "numeric", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_branches", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "broker_carrier_agreements",
                schema: "insurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    insurance_broker_id = table.Column<Guid>(type: "uuid", nullable: false),
                    insurance_carrier_id = table.Column<Guid>(type: "uuid", nullable: false),
                    agreement_code = table.Column<string>(type: "text", nullable: false),
                    commission_model_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    effective_from = table.Column<DateOnly>(type: "date", nullable: true),
                    effective_to = table.Column<DateOnly>(type: "date", nullable: true),
                    contract_file_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_broker_carrier_agreements", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "broker_clients",
                schema: "insurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    insurance_broker_id = table.Column<Guid>(type: "uuid", nullable: false),
                    patient_profile_id = table.Column<Guid>(type: "uuid", nullable: true),
                    employer_group_id = table.Column<Guid>(type: "uuid", nullable: true),
                    client_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    assigned_broker_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    effective_from = table.Column<DateOnly>(type: "date", nullable: true),
                    effective_to = table.Column<DateOnly>(type: "date", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_broker_clients", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "broker_commission_statements",
                schema: "insurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    insurance_broker_id = table.Column<Guid>(type: "uuid", nullable: false),
                    broker_carrier_agreement_id = table.Column<Guid>(type: "uuid", nullable: false),
                    period_start = table.Column<DateOnly>(type: "date", nullable: false),
                    period_end = table.Column<DateOnly>(type: "date", nullable: false),
                    gross_premium_amount = table.Column<decimal>(type: "numeric", nullable: true),
                    commission_amount = table.Column<decimal>(type: "numeric", nullable: true),
                    currency_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_broker_commission_statements", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "budget_lines",
                schema: "billing",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    budget_id = table.Column<Guid>(type: "uuid", nullable: false),
                    account_id = table.Column<Guid>(type: "uuid", nullable: false),
                    cost_center_id = table.Column<Guid>(type: "uuid", nullable: true),
                    fiscal_period_id = table.Column<Guid>(type: "uuid", nullable: true),
                    amount = table.Column<decimal>(type: "numeric", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_budget_lines", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "budget_schedules",
                schema: "ads",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    entity_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    entity_ref_id = table.Column<Guid>(type: "uuid", nullable: false),
                    budget_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    amount = table.Column<decimal>(type: "numeric", nullable: false),
                    currency_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_budget_schedules", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "budgets",
                schema: "billing",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    practice_id = table.Column<Guid>(type: "uuid", nullable: false),
                    fiscal_year_id = table.Column<Guid>(type: "uuid", nullable: true),
                    name = table.Column<string>(type: "text", nullable: false),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_budgets", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "business_managers",
                schema: "ads",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    name = table.Column<string>(type: "text", nullable: false),
                    external_business_ref = table.Column<string>(type: "text", nullable: false),
                    owner_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    vertical_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    primary_country_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    state_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_business_managers", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "campaigns",
                schema: "ads",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    ad_account_id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    objective_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    buying_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    special_ad_categories_json = table.Column<string>(type: "jsonb", nullable: true),
                    daily_budget = table.Column<decimal>(type: "numeric", nullable: true),
                    lifetime_budget = table.Column<decimal>(type: "numeric", nullable: true),
                    spend_cap = table.Column<decimal>(type: "numeric", nullable: true),
                    bid_strategy_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    effective_status_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    start_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    stop_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    external_campaign_ref = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_campaigns", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "campaigns_history",
                schema: "audit",
                columns: table => new
                {
                    history_id = table.Column<Guid>(type: "uuid", nullable: false),
                    campaign_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_no = table.Column<int>(type: "integer", nullable: false),
                    operation_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    data_snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    changed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    change_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_campaigns_history", x => x.history_id);
                });

            migrationBuilder.CreateTable(
                name: "care_episodes",
                schema: "clinical",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    patient_profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    responsible_practitioner_id = table.Column<Guid>(type: "uuid", nullable: true),
                    type_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    start_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    end_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_care_episodes", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "care_gaps",
                schema: "clinical_ext",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    patient_profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    gap_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    measure_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    due_date = table.Column<DateOnly>(type: "date", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    closed_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    closed_by_resource_type = table.Column<string>(type: "text", nullable: true),
                    closed_by_resource_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_care_gaps", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "care_plan_activities",
                schema: "chart",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    care_plan_id = table.Column<Guid>(type: "uuid", nullable: false),
                    activity_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    scheduled_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    detail_text = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_care_plan_activities", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "care_plans",
                schema: "chart",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    patient_profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    condition_id = table.Column<Guid>(type: "uuid", nullable: true),
                    encounter_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    intent_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    goal_text = table.Column<string>(type: "text", nullable: true),
                    start_date = table.Column<DateOnly>(type: "date", nullable: true),
                    end_date = table.Column<DateOnly>(type: "date", nullable: true),
                    author_profile_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_care_plans", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "care_plans_history",
                schema: "audit",
                columns: table => new
                {
                    history_id = table.Column<Guid>(type: "uuid", nullable: false),
                    care_plan_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_no = table.Column<int>(type: "integer", nullable: false),
                    operation_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    data_snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    changed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    change_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_care_plans_history", x => x.history_id);
                });

            migrationBuilder.CreateTable(
                name: "care_spaces",
                schema: "practice",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    practice_site_id = table.Column<Guid>(type: "uuid", nullable: false),
                    clinical_unit_id = table.Column<Guid>(type: "uuid", nullable: true),
                    parent_space_id = table.Column<Guid>(type: "uuid", nullable: true),
                    code = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    space_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    capacity = table.Column<int>(type: "integer", nullable: true),
                    operational_status_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_care_spaces", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "care_spaces_history",
                schema: "audit",
                columns: table => new
                {
                    history_id = table.Column<Guid>(type: "uuid", nullable: false),
                    care_space_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_no = table.Column<int>(type: "integer", nullable: false),
                    operation_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    data_snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    changed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    change_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_care_spaces_history", x => x.history_id);
                });

            migrationBuilder.CreateTable(
                name: "care_team_members",
                schema: "clinical_ext",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    care_team_id = table.Column<Guid>(type: "uuid", nullable: false),
                    practitioner_profile_id = table.Column<Guid>(type: "uuid", nullable: true),
                    related_person_id = table.Column<Guid>(type: "uuid", nullable: true),
                    member_role_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    is_responsible = table.Column<bool>(type: "boolean", nullable: true),
                    period_start = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    period_end = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_care_team_members", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "care_teams",
                schema: "clinical_ext",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    patient_profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    episode_id = table.Column<Guid>(type: "uuid", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "text", nullable: true),
                    category_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    period_start = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    period_end = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_care_teams", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "care_teams_history",
                schema: "audit",
                columns: table => new
                {
                    history_id = table.Column<Guid>(type: "uuid", nullable: false),
                    care_team_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_no = table.Column<int>(type: "integer", nullable: false),
                    operation_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    data_snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    changed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    change_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_care_teams_history", x => x.history_id);
                });

            migrationBuilder.CreateTable(
                name: "catalog_concepts",
                schema: "terminology",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code_system_version_id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "text", nullable: false),
                    display = table.Column<string>(type: "text", nullable: false),
                    definition = table.Column<string>(type: "text", nullable: true),
                    @abstract = table.Column<bool>(name: "abstract", type: "boolean", nullable: true),
                    selectable = table.Column<bool>(type: "boolean", nullable: true),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    replaced_by_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    state_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_catalog_concepts", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "catalog_import_batches",
                schema: "terminology",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    source_id = table.Column<Guid>(type: "uuid", nullable: false),
                    code_system_version_id = table.Column<Guid>(type: "uuid", nullable: true),
                    file_id = table.Column<Guid>(type: "uuid", nullable: true),
                    state_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    started_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    finished_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    total_read = table.Column<long>(type: "bigint", nullable: true),
                    total_inserted = table.Column<long>(type: "bigint", nullable: true),
                    total_errors = table.Column<long>(type: "bigint", nullable: true),
                    checksum = table.Column<string>(type: "text", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    recorded_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_catalog_import_batches", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "cds_rules",
                schema: "clinical_ext",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    code = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    rule_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    severity_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    logic_json = table.Column<string>(type: "jsonb", nullable: true),
                    message_template = table.Column<string>(type: "text", nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    version = table.Column<int>(type: "integer", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_cds_rules", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "cds_rules_history",
                schema: "audit",
                columns: table => new
                {
                    history_id = table.Column<Guid>(type: "uuid", nullable: false),
                    cds_rule_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_no = table.Column<int>(type: "integer", nullable: false),
                    operation_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    data_snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    changed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    change_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_cds_rules_history", x => x.history_id);
                });

            migrationBuilder.CreateTable(
                name: "chart_template_assignments",
                schema: "chart",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    template_id = table.Column<Guid>(type: "uuid", nullable: false),
                    practice_id = table.Column<Guid>(type: "uuid", nullable: true),
                    practitioner_profile_id = table.Column<Guid>(type: "uuid", nullable: true),
                    is_default = table.Column<bool>(type: "boolean", nullable: false),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_chart_template_assignments", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "claim_adjudication_versions",
                schema: "insurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    insurance_claim_id = table.Column<Guid>(type: "uuid", nullable: false),
                    adjudication_version = table.Column<int>(type: "integer", nullable: false),
                    outcome_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    disposition_text = table.Column<string>(type: "text", nullable: true),
                    total_approved_amount = table.Column<decimal>(type: "numeric", nullable: true),
                    total_patient_amount = table.Column<decimal>(type: "numeric", nullable: true),
                    total_denied_amount = table.Column<decimal>(type: "numeric", nullable: true),
                    supersedes_version_id = table.Column<Guid>(type: "uuid", nullable: true),
                    adjudicated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    adjudicated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_claim_adjudication_versions", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "claim_appeal_decisions",
                schema: "insurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    claim_dispute_id = table.Column<Guid>(type: "uuid", nullable: false),
                    appeal_level_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    decision_version = table.Column<int>(type: "integer", nullable: false),
                    decision_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    adjusted_amount = table.Column<decimal>(type: "numeric", nullable: true),
                    currency_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    rationale_text = table.Column<string>(type: "text", nullable: true),
                    supersedes_decision_id = table.Column<Guid>(type: "uuid", nullable: true),
                    decided_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    decided_by_reviewer_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_claim_appeal_decisions", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "claim_disputes",
                schema: "insurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    insurance_claim_id = table.Column<Guid>(type: "uuid", nullable: false),
                    claim_adjudication_version_id = table.Column<Guid>(type: "uuid", nullable: true),
                    dispute_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    dispute_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    initiated_by_party_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    initiated_by_entity_id = table.Column<Guid>(type: "uuid", nullable: true),
                    supporting_evidence_file_id = table.Column<Guid>(type: "uuid", nullable: true),
                    filing_deadline = table.Column<DateOnly>(type: "date", nullable: true),
                    submitted_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_claim_disputes", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "claim_line_adjudications",
                schema: "insurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    claim_adjudication_version_id = table.Column<Guid>(type: "uuid", nullable: false),
                    insurance_claim_line_id = table.Column<Guid>(type: "uuid", nullable: false),
                    decision_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    approved_amount = table.Column<decimal>(type: "numeric", nullable: true),
                    patient_amount = table.Column<decimal>(type: "numeric", nullable: true),
                    denied_amount = table.Column<decimal>(type: "numeric", nullable: true),
                    reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_claim_line_adjudications", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "claim_lines",
                schema: "billing",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    claim_id = table.Column<Guid>(type: "uuid", nullable: false),
                    service_id = table.Column<Guid>(type: "uuid", nullable: true),
                    code_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    quantity = table.Column<decimal>(type: "numeric", nullable: false),
                    amount_claimed = table.Column<decimal>(type: "numeric", nullable: true),
                    amount_approved = table.Column<decimal>(type: "numeric", nullable: true),
                    denial_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_claim_lines", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "claim_reversals",
                schema: "insurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    insurance_claim_id = table.Column<Guid>(type: "uuid", nullable: false),
                    reversed_adjudication_version_id = table.Column<Guid>(type: "uuid", nullable: false),
                    reversal_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    reversal_amount = table.Column<decimal>(type: "numeric", nullable: true),
                    currency_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    replacement_claim_id = table.Column<Guid>(type: "uuid", nullable: true),
                    idempotency_key = table.Column<string>(type: "text", nullable: true),
                    occurred_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    recorded_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_claim_reversals", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "client_contexts",
                schema: "telemetry",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    session_journey_id = table.Column<Guid>(type: "uuid", nullable: true),
                    analytics_subject_id = table.Column<Guid>(type: "uuid", nullable: true),
                    session_id = table.Column<Guid>(type: "uuid", nullable: true),
                    portal_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    device_type_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    os_family_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    browser_family_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    app_version = table.Column<string>(type: "text", nullable: true),
                    screen_class = table.Column<string>(type: "text", nullable: true),
                    viewport_bucket = table.Column<string>(type: "text", nullable: true),
                    locale = table.Column<string>(type: "text", nullable: true),
                    timezone_offset_minutes = table.Column<int>(type: "integer", nullable: true),
                    country_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    region_coarse = table.Column<string>(type: "text", nullable: true),
                    ip_prefix_hash = table.Column<string>(type: "text", nullable: true),
                    user_agent_hash = table.Column<string>(type: "text", nullable: true),
                    is_bot = table.Column<bool>(type: "boolean", nullable: true),
                    data_classification_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_client_contexts", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "clinical_access_grants",
                schema: "authz",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    patient_profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    granted_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    branch_id = table.Column<Guid>(type: "uuid", nullable: true),
                    encounter_id = table.Column<Guid>(type: "uuid", nullable: true),
                    consent_id = table.Column<Guid>(type: "uuid", nullable: true),
                    reason_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    access_level_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    state_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_clinical_access_grants", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "clinical_alerts",
                schema: "clinical_ext",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    patient_profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    encounter_id = table.Column<Guid>(type: "uuid", nullable: true),
                    alert_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    severity_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    source_resource_type = table.Column<string>(type: "text", nullable: true),
                    source_resource_id = table.Column<Guid>(type: "uuid", nullable: true),
                    trigger_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    rule_id = table.Column<Guid>(type: "uuid", nullable: true),
                    detail_text = table.Column<string>(type: "text", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    overridden_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    override_reason = table.Column<string>(type: "text", nullable: true),
                    overridden_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    detected_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_clinical_alerts", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "clinical_alerts_history",
                schema: "audit",
                columns: table => new
                {
                    history_id = table.Column<Guid>(type: "uuid", nullable: false),
                    clinical_alert_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_no = table.Column<int>(type: "integer", nullable: false),
                    operation_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    data_snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    changed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    change_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_clinical_alerts_history", x => x.history_id);
                });

            migrationBuilder.CreateTable(
                name: "clinical_media",
                schema: "diagnostics",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    patient_profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    encounter_id = table.Column<Guid>(type: "uuid", nullable: true),
                    diagnostic_report_id = table.Column<Guid>(type: "uuid", nullable: true),
                    media_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    body_site_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    view_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    file_id = table.Column<Guid>(type: "uuid", nullable: false),
                    captured_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    captured_by_profile_id = table.Column<Guid>(type: "uuid", nullable: true),
                    device_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    patient_visibility_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_clinical_media", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "clinical_note_headers",
                schema: "chart",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    patient_profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    encounter_id = table.Column<Guid>(type: "uuid", nullable: true),
                    note_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    lifecycle_status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    current_version_id = table.Column<Guid>(type: "uuid", nullable: true),
                    current_released_version_id = table.Column<Guid>(type: "uuid", nullable: true),
                    patient_release_status_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    confidentiality_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_clinical_note_headers", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "clinical_note_headers_history",
                schema: "audit",
                columns: table => new
                {
                    history_id = table.Column<Guid>(type: "uuid", nullable: false),
                    clinical_note_header_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_no = table.Column<int>(type: "integer", nullable: false),
                    operation_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    data_snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    changed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    change_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_clinical_note_headers_history", x => x.history_id);
                });

            migrationBuilder.CreateTable(
                name: "clinical_note_signatures",
                schema: "chart",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    clinical_note_version_id = table.Column<Guid>(type: "uuid", nullable: false),
                    signer_profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    signature_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    signature_value_encrypted = table.Column<string>(type: "text", nullable: true),
                    certificate_thumbprint = table.Column<string>(type: "text", nullable: true),
                    signed_content_hash = table.Column<string>(type: "text", nullable: true),
                    signed_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_clinical_note_signatures", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "clinical_note_versions",
                schema: "chart",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    clinical_note_id = table.Column<Guid>(type: "uuid", nullable: false),
                    version_number = table.Column<int>(type: "integer", nullable: false),
                    author_profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    chief_complaint_text = table.Column<string>(type: "text", nullable: true),
                    subjective_text = table.Column<string>(type: "text", nullable: true),
                    objective_text = table.Column<string>(type: "text", nullable: true),
                    assessment_text = table.Column<string>(type: "text", nullable: true),
                    plan_text = table.Column<string>(type: "text", nullable: true),
                    supersedes_version_id = table.Column<Guid>(type: "uuid", nullable: true),
                    amendment_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    amendment_reason_text = table.Column<string>(type: "text", nullable: true),
                    signed_by_profile_id = table.Column<Guid>(type: "uuid", nullable: true),
                    signed_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    content_hash = table.Column<string>(type: "text", nullable: true),
                    release_eligibility_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    recorded_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_clinical_note_versions", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "clinical_units",
                schema: "practice",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    practice_site_id = table.Column<Guid>(type: "uuid", nullable: false),
                    parent_unit_id = table.Column<Guid>(type: "uuid", nullable: true),
                    code = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    unit_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    specialty_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    service_mode_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_clinical_units", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "clinical_units_history",
                schema: "audit",
                columns: table => new
                {
                    history_id = table.Column<Guid>(type: "uuid", nullable: false),
                    clinical_unit_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_no = table.Column<int>(type: "integer", nullable: false),
                    operation_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    data_snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    changed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    change_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_clinical_units_history", x => x.history_id);
                });

            migrationBuilder.CreateTable(
                name: "code_system_versions",
                schema: "terminology",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code_system_id = table.Column<Guid>(type: "uuid", nullable: false),
                    version = table.Column<string>(type: "text", nullable: false),
                    published_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    checksum = table.Column<string>(type: "text", nullable: true),
                    is_default = table.Column<bool>(type: "boolean", nullable: true),
                    state_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_code_system_versions", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "code_systems",
                schema: "terminology",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    source_id = table.Column<Guid>(type: "uuid", nullable: false),
                    internal_code = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    canonical_url = table.Column<string>(type: "text", nullable: false),
                    oid = table.Column<string>(type: "text", nullable: true),
                    content_type_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    case_sensitive = table.Column<bool>(type: "boolean", nullable: true),
                    supports_composition = table.Column<bool>(type: "boolean", nullable: true),
                    state_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_code_systems", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "component_tools",
                schema: "platform_ops",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    service_component_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tool_id = table.Column<Guid>(type: "uuid", nullable: false),
                    usage_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    pinned_version = table.Column<string>(type: "text", nullable: true),
                    is_primary = table.Column<bool>(type: "boolean", nullable: true),
                    notes = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_component_tools", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "concept_designations",
                schema: "terminology",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    language_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    designation_type_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    value = table.Column<string>(type: "text", nullable: false),
                    preferred = table.Column<bool>(type: "boolean", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_concept_designations", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "concept_maps",
                schema: "terminology",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    source_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    target_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    equivalence_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    context = table.Column<string>(type: "text", nullable: true),
                    version = table.Column<string>(type: "text", nullable: true),
                    state_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_concept_maps", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "concept_properties",
                schema: "terminology",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    property_code = table.Column<string>(type: "text", nullable: false),
                    data_type = table.Column<string>(type: "text", nullable: false),
                    value_json = table.Column<string>(type: "jsonb", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_concept_properties", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "concept_relationships",
                schema: "terminology",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    source_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    target_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    relationship_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    ordinal = table.Column<int>(type: "integer", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_concept_relationships", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "conditions",
                schema: "clinical",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    patient_profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    encounter_id = table.Column<Guid>(type: "uuid", nullable: true),
                    code_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    category_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    clinical_status_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    verification_status_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    severity_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    laterality_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    onset_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    resolved_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    recorded_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_conditions", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "conditions_history",
                schema: "audit",
                columns: table => new
                {
                    history_id = table.Column<Guid>(type: "uuid", nullable: false),
                    condition_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_no = table.Column<int>(type: "integer", nullable: false),
                    operation_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    data_snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    changed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    change_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_conditions_history", x => x.history_id);
                });

            migrationBuilder.CreateTable(
                name: "consent_provisions",
                schema: "consent",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    consent_id = table.Column<Guid>(type: "uuid", nullable: false),
                    type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    action_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    purpose = table.Column<string>(type: "text", nullable: true),
                    data_class_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    actor_tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    actor_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_consent_provisions", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "consents",
                schema: "consent",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    patient_profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    granted_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    category_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    scope_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    legal_basis_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    policy_uri = table.Column<string>(type: "text", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    document_file_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_consents", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "consents_history",
                schema: "audit",
                columns: table => new
                {
                    history_id = table.Column<Guid>(type: "uuid", nullable: false),
                    consent_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_no = table.Column<int>(type: "integer", nullable: false),
                    operation_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    data_snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    changed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    change_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_consents_history", x => x.history_id);
                });

            migrationBuilder.CreateTable(
                name: "contact_points",
                schema: "common",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    owner_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    owner_id = table.Column<Guid>(type: "uuid", nullable: false),
                    system_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    value = table.Column<string>(type: "text", nullable: false),
                    use_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    rank = table.Column<int>(type: "integer", nullable: true),
                    verified = table.Column<bool>(type: "boolean", nullable: true),
                    valid_from = table.Column<DateOnly>(type: "date", nullable: true),
                    valid_to = table.Column<DateOnly>(type: "date", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_contact_points", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "content_reports",
                schema: "community",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    reporter_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    target_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    target_id = table.Column<Guid>(type: "uuid", nullable: false),
                    reason_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    detail_text = table.Column<string>(type: "text", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    assigned_moderator_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    resolved_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_content_reports", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "context_agents",
                schema: "health_context",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    agent_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    provider_id = table.Column<Guid>(type: "uuid", nullable: true),
                    implementation_ref = table.Column<string>(type: "text", nullable: true),
                    owner_tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    last_heartbeat_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_context_agents", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "context_collection_runs",
                schema: "health_context",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    schedule_id = table.Column<Guid>(type: "uuid", nullable: true),
                    agent_id = table.Column<Guid>(type: "uuid", nullable: false),
                    country_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    idempotency_key = table.Column<string>(type: "text", nullable: false),
                    trigger_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    started_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    finished_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    source_count = table.Column<int>(type: "integer", nullable: true),
                    observations_read = table.Column<long>(type: "bigint", nullable: true),
                    observations_accepted = table.Column<long>(type: "bigint", nullable: true),
                    observations_rejected = table.Column<long>(type: "bigint", nullable: true),
                    continuation_cursor_json = table.Column<string>(type: "jsonb", nullable: true),
                    error_summary = table.Column<string>(type: "text", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    recorded_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_context_collection_runs", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "context_fact_evidence",
                schema: "health_context",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    health_context_fact_id = table.Column<Guid>(type: "uuid", nullable: false),
                    source_observation_id = table.Column<Guid>(type: "uuid", nullable: false),
                    evidence_locator_json = table.Column<string>(type: "jsonb", nullable: true),
                    relevance_score = table.Column<decimal>(type: "numeric", nullable: true),
                    evidence_hash = table.Column<string>(type: "text", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    recorded_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_context_fact_evidence", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "context_quality_reviews",
                schema: "health_context",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    context_version_id = table.Column<Guid>(type: "uuid", nullable: false),
                    reviewer_agent_id = table.Column<Guid>(type: "uuid", nullable: true),
                    reviewed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    review_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    outcome_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    issues_json = table.Column<string>(type: "jsonb", nullable: true),
                    notes = table.Column<string>(type: "text", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_context_quality_reviews", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "context_source_observations",
                schema: "health_context",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    collection_run_id = table.Column<Guid>(type: "uuid", nullable: false),
                    source_id = table.Column<Guid>(type: "uuid", nullable: false),
                    country_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    source_locator = table.Column<string>(type: "text", nullable: false),
                    published_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    retrieved_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    media_type = table.Column<string>(type: "text", nullable: true),
                    raw_payload_file_id = table.Column<Guid>(type: "uuid", nullable: true),
                    extracted_payload_json = table.Column<string>(type: "jsonb", nullable: true),
                    content_hash = table.Column<string>(type: "text", nullable: false),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    recorded_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_context_source_observations", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "contract_documents",
                schema: "erp",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    contract_id = table.Column<Guid>(type: "uuid", nullable: false),
                    document_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    file_id = table.Column<Guid>(type: "uuid", nullable: false),
                    version = table.Column<int>(type: "integer", nullable: true),
                    is_signed = table.Column<bool>(type: "boolean", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_contract_documents", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "contract_line_items",
                schema: "erp",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    contract_id = table.Column<Guid>(type: "uuid", nullable: false),
                    description = table.Column<string>(type: "text", nullable: false),
                    service_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    quantity = table.Column<decimal>(type: "numeric", nullable: true),
                    unit_price = table.Column<decimal>(type: "numeric", nullable: true),
                    currency_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recurrence_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    account_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_contract_line_items", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "contract_milestones",
                schema: "erp",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    contract_id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    due_date = table.Column<DateOnly>(type: "date", nullable: true),
                    amount = table.Column<decimal>(type: "numeric", nullable: true),
                    currency_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    completed_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_contract_milestones", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "contract_parties",
                schema: "erp",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    contract_id = table.Column<Guid>(type: "uuid", nullable: false),
                    party_role_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    party_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    party_ref_type = table.Column<string>(type: "text", nullable: true),
                    party_ref_id = table.Column<Guid>(type: "uuid", nullable: true),
                    party_name = table.Column<string>(type: "text", nullable: true),
                    signatory_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    signed_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_contract_parties", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "contract_webhook_subscriptions",
                schema: "integrations",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    integration_contract_id = table.Column<Guid>(type: "uuid", nullable: false),
                    event_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    callback_uri = table.Column<string>(type: "text", nullable: true),
                    signing_key_reference = table.Column<string>(type: "text", nullable: true),
                    secret_reference = table.Column<string>(type: "text", nullable: true),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_contract_webhook_subscriptions", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "contracts",
                schema: "erp",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    contract_number = table.Column<string>(type: "text", nullable: false),
                    contract_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    title = table.Column<string>(type: "text", nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    counterparty_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    counterparty_ref_type = table.Column<string>(type: "text", nullable: true),
                    counterparty_ref_id = table.Column<Guid>(type: "uuid", nullable: true),
                    counterparty_name = table.Column<string>(type: "text", nullable: true),
                    start_date = table.Column<DateOnly>(type: "date", nullable: false),
                    end_date = table.Column<DateOnly>(type: "date", nullable: true),
                    renewal_type_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    notice_period_days = table.Column<int>(type: "integer", nullable: true),
                    total_value = table.Column<decimal>(type: "numeric", nullable: true),
                    currency_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    governing_jurisdiction_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    owner_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_contracts", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "contracts_history",
                schema: "audit",
                columns: table => new
                {
                    history_id = table.Column<Guid>(type: "uuid", nullable: false),
                    contract_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_no = table.Column<int>(type: "integer", nullable: false),
                    operation_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    data_snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    changed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    change_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_contracts_history", x => x.history_id);
                });

            migrationBuilder.CreateTable(
                name: "conversion_attributions",
                schema: "ads",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    pixel_event_id = table.Column<Guid>(type: "uuid", nullable: false),
                    ad_ref_id = table.Column<Guid>(type: "uuid", nullable: true),
                    campaign_ref_id = table.Column<Guid>(type: "uuid", nullable: true),
                    attribution_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    attributed_value = table.Column<decimal>(type: "numeric", nullable: true),
                    currency_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    attributed_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    recorded_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_conversion_attributions", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "conversion_events",
                schema: "telemetry",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    funnel_definition_id = table.Column<Guid>(type: "uuid", nullable: false),
                    analytics_subject_id = table.Column<Guid>(type: "uuid", nullable: false),
                    session_journey_id = table.Column<Guid>(type: "uuid", nullable: true),
                    completion_event_id = table.Column<Guid>(type: "uuid", nullable: true),
                    converted_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    attribution_json = table.Column<string>(type: "jsonb", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_conversion_events", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "coordination_of_benefits",
                schema: "insurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    patient_profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    primary_patient_coverage_id = table.Column<Guid>(type: "uuid", nullable: false),
                    secondary_patient_coverage_id = table.Column<Guid>(type: "uuid", nullable: true),
                    tertiary_patient_coverage_id = table.Column<Guid>(type: "uuid", nullable: true),
                    cob_rule_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    determination_version = table.Column<int>(type: "integer", nullable: false),
                    determined_by_authority_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    effective_from = table.Column<DateOnly>(type: "date", nullable: false),
                    effective_to = table.Column<DateOnly>(type: "date", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_coordination_of_benefits", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "cost_center_maps",
                schema: "accounting",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    practice_id = table.Column<Guid>(type: "uuid", nullable: false),
                    source_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    source_id = table.Column<Guid>(type: "uuid", nullable: false),
                    cost_center_id = table.Column<Guid>(type: "uuid", nullable: false),
                    allocation_percent = table.Column<decimal>(type: "numeric", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_cost_center_maps", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "cost_centers",
                schema: "accounting",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    practice_id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    parent_cost_center_id = table.Column<Guid>(type: "uuid", nullable: true),
                    practitioner_profile_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_cost_centers", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "country_context_schedules",
                schema: "health_context",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    country_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    agent_id = table.Column<Guid>(type: "uuid", nullable: false),
                    schedule_expression = table.Column<string>(type: "text", nullable: false),
                    timezone_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    lookback_days = table.Column<int>(type: "integer", nullable: true),
                    freshness_ttl_seconds = table.Column<int>(type: "integer", nullable: true),
                    next_run_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    last_success_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_country_context_schedules", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "country_health_context_versions",
                schema: "health_context",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    country_health_context_id = table.Column<Guid>(type: "uuid", nullable: false),
                    version_number = table.Column<int>(type: "integer", nullable: false),
                    collection_run_id = table.Column<Guid>(type: "uuid", nullable: false),
                    schema_version = table.Column<string>(type: "text", nullable: false),
                    summary = table.Column<string>(type: "text", nullable: true),
                    context_payload_json = table.Column<string>(type: "jsonb", nullable: false),
                    observed_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    effective_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    effective_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    expires_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    confidence_score = table.Column<decimal>(type: "numeric", nullable: true),
                    content_hash = table.Column<string>(type: "text", nullable: false),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    recorded_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_country_health_context_versions", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "country_health_contexts",
                schema: "health_context",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    country_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    context_domain_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    context_key = table.Column<string>(type: "text", nullable: false),
                    title = table.Column<string>(type: "text", nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    current_version_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_country_health_contexts", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "coverage_dependents",
                schema: "insurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    patient_coverage_id = table.Column<Guid>(type: "uuid", nullable: false),
                    dependent_patient_profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    relationship_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    effective_from = table.Column<DateOnly>(type: "date", nullable: true),
                    effective_to = table.Column<DateOnly>(type: "date", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_coverage_dependents", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "coverage_eligibility_requests",
                schema: "insurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    patient_coverage_id = table.Column<Guid>(type: "uuid", nullable: false),
                    requesting_provider_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    requesting_provider_entity_id = table.Column<Guid>(type: "uuid", nullable: true),
                    service_date = table.Column<DateOnly>(type: "date", nullable: true),
                    purpose_value_set_id = table.Column<Guid>(type: "uuid", nullable: true),
                    idempotency_key = table.Column<string>(type: "text", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    requested_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_coverage_eligibility_requests", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "coverage_eligibility_responses",
                schema: "insurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    coverage_eligibility_request_id = table.Column<Guid>(type: "uuid", nullable: false),
                    response_version = table.Column<int>(type: "integer", nullable: false),
                    in_force = table.Column<bool>(type: "boolean", nullable: false),
                    benefit_summary_json = table.Column<string>(type: "jsonb", nullable: true),
                    authorization_requirements_json = table.Column<string>(type: "jsonb", nullable: true),
                    response_reference = table.Column<string>(type: "text", nullable: true),
                    outcome_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    responded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    responded_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_coverage_eligibility_responses", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "creative_assets",
                schema: "ads",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    ad_creative_id = table.Column<Guid>(type: "uuid", nullable: false),
                    asset_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    file_id = table.Column<Guid>(type: "uuid", nullable: true),
                    external_asset_ref = table.Column<string>(type: "text", nullable: true),
                    hash = table.Column<string>(type: "text", nullable: true),
                    width = table.Column<int>(type: "integer", nullable: true),
                    height = table.Column<int>(type: "integer", nullable: true),
                    duration_s = table.Column<int>(type: "integer", nullable: true),
                    ordinal = table.Column<int>(type: "integer", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_creative_assets", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "cross_border_transfer_events",
                schema: "system_ops",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    data_category_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    source_region_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    destination_region_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    transfer_basis_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    recipient_tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    transfer_reference = table.Column<string>(type: "text", nullable: true),
                    approved_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_cross_border_transfer_events", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "custom_audiences",
                schema: "ads",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    ad_account_id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    audience_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    subtype_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    source_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    rule_json = table.Column<string>(type: "jsonb", nullable: true),
                    lookalike_source_audience_id = table.Column<Guid>(type: "uuid", nullable: true),
                    lookalike_spec_json = table.Column<string>(type: "jsonb", nullable: true),
                    approximate_count = table.Column<long>(type: "bigint", nullable: true),
                    data_source_pixel_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    external_audience_ref = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_custom_audiences", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "custom_audiences_history",
                schema: "audit",
                columns: table => new
                {
                    history_id = table.Column<Guid>(type: "uuid", nullable: false),
                    custom_audience_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_no = table.Column<int>(type: "integer", nullable: false),
                    operation_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    data_snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    changed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    change_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_custom_audiences_history", x => x.history_id);
                });

            migrationBuilder.CreateTable(
                name: "dashboard_widgets",
                schema: "reporting",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    dashboard_id = table.Column<Guid>(type: "uuid", nullable: false),
                    report_definition_id = table.Column<Guid>(type: "uuid", nullable: true),
                    widget_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    title = table.Column<string>(type: "text", nullable: false),
                    visualization_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    config_json = table.Column<string>(type: "jsonb", nullable: true),
                    position_json = table.Column<string>(type: "jsonb", nullable: true),
                    ordinal = table.Column<int>(type: "integer", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_dashboard_widgets", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "dashboards",
                schema: "reporting",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    code = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    layout_json = table.Column<string>(type: "jsonb", nullable: true),
                    required_permission_id = table.Column<Guid>(type: "uuid", nullable: true),
                    state_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_dashboards", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "data_access_log",
                schema: "audit",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    patient_profile_id = table.Column<Guid>(type: "uuid", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    purpose = table.Column<string>(type: "text", nullable: true),
                    legal_basis_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    resource_type = table.Column<string>(type: "text", nullable: true),
                    resource_id = table.Column<Guid>(type: "uuid", nullable: true),
                    action_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    recorded_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_data_access_log", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "data_classifications",
                schema: "system_ops",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    rank = table.Column<int>(type: "integer", nullable: true),
                    is_pii = table.Column<bool>(type: "boolean", nullable: true),
                    is_phi = table.Column<bool>(type: "boolean", nullable: true),
                    handling_rules_json = table.Column<string>(type: "jsonb", nullable: false),
                    state_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_data_classifications", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "data_domains",
                schema: "system_ops",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    owner_team = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_data_domains", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "data_residency_policies",
                schema: "system_ops",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "text", nullable: false),
                    jurisdiction_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    data_classification_id = table.Column<Guid>(type: "uuid", nullable: false),
                    allowed_storage_region_value_set_id = table.Column<Guid>(type: "uuid", nullable: false),
                    allowed_processing_region_value_set_id = table.Column<Guid>(type: "uuid", nullable: true),
                    cross_border_transfer_basis_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    transfer_impact_assessment_required = table.Column<bool>(type: "boolean", nullable: true),
                    encryption_key_region_locked = table.Column<bool>(type: "boolean", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_data_residency_policies", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "dead_letter_jobs",
                schema: "messaging",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    queue_id = table.Column<Guid>(type: "uuid", nullable: false),
                    original_job_id = table.Column<Guid>(type: "uuid", nullable: false),
                    failure_reason_text = table.Column<string>(type: "text", nullable: false),
                    payload_json = table.Column<string>(type: "jsonb", nullable: false),
                    attempts = table.Column<int>(type: "integer", nullable: false),
                    failed_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    recorded_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_dead_letter_jobs", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "delegated_access_approval_requests",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    practitioner_delegate_assignment_id = table.Column<Guid>(type: "uuid", nullable: false),
                    requested_permission_id = table.Column<Guid>(type: "uuid", nullable: false),
                    patient_profile_id = table.Column<Guid>(type: "uuid", nullable: true),
                    encounter_id = table.Column<Guid>(type: "uuid", nullable: true),
                    reason_text = table.Column<string>(type: "text", nullable: true),
                    requested_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    decided_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    decided_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    decision_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_delegated_access_approval_requests", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "delegated_access_audit_log",
                schema: "audit",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    delegate_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    delegating_practitioner_profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    delegated_assignment_id = table.Column<Guid>(type: "uuid", nullable: true),
                    patient_profile_id = table.Column<Guid>(type: "uuid", nullable: true),
                    resource_type_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    resource_id = table.Column<Guid>(type: "uuid", nullable: true),
                    action_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    outcome_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    occurred_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_delegated_access_audit_log", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "delegated_access_grants",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    practitioner_delegate_assignment_id = table.Column<Guid>(type: "uuid", nullable: false),
                    grant_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    purpose_of_use_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    patient_profile_id = table.Column<Guid>(type: "uuid", nullable: true),
                    encounter_id = table.Column<Guid>(type: "uuid", nullable: true),
                    resource_type_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    approved_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_delegated_access_grants", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "delegated_permission_set_items",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    delegated_permission_set_id = table.Column<Guid>(type: "uuid", nullable: false),
                    permission_id = table.Column<Guid>(type: "uuid", nullable: false),
                    constraint_json = table.Column<string>(type: "jsonb", nullable: true),
                    requires_step_up_authentication = table.Column<bool>(type: "boolean", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_delegated_permission_set_items", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "delegated_permission_sets",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    delegate_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    version_number = table.Column<int>(type: "integer", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_delegated_permission_sets", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "delegation_events",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    practitioner_delegate_assignment_id = table.Column<Guid>(type: "uuid", nullable: false),
                    event_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    actor_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    target_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    previous_state_hash = table.Column<string>(type: "text", nullable: true),
                    new_state_hash = table.Column<string>(type: "text", nullable: true),
                    occurred_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_delegation_events", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "delivery_proofs",
                schema: "tracking",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    shipment_id = table.Column<Guid>(type: "uuid", nullable: false),
                    proof_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    recipient_name = table.Column<string>(type: "text", nullable: true),
                    signature_file_id = table.Column<Guid>(type: "uuid", nullable: true),
                    photo_file_id = table.Column<Guid>(type: "uuid", nullable: true),
                    latitude = table.Column<decimal>(type: "numeric", nullable: true),
                    longitude = table.Column<decimal>(type: "numeric", nullable: true),
                    captured_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_delivery_proofs", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "delivery_receipts",
                schema: "messaging",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    delivery_id = table.Column<Guid>(type: "uuid", nullable: false),
                    receipt_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    provider_status = table.Column<string>(type: "text", nullable: true),
                    raw_payload_json = table.Column<string>(type: "jsonb", nullable: true),
                    occurred_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    recorded_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_delivery_receipts", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "delivery_status_snapshots",
                schema: "ads",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    ad_account_id = table.Column<Guid>(type: "uuid", nullable: false),
                    entity_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    entity_ref_id = table.Column<Guid>(type: "uuid", nullable: false),
                    effective_status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    review_status_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    issues_json = table.Column<string>(type: "jsonb", nullable: true),
                    captured_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    recorded_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_delivery_status_snapshots", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "departments",
                schema: "erp",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    parent_department_id = table.Column<Guid>(type: "uuid", nullable: true),
                    manager_employee_id = table.Column<Guid>(type: "uuid", nullable: true),
                    cost_center_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_departments", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "departments_history",
                schema: "audit",
                columns: table => new
                {
                    history_id = table.Column<Guid>(type: "uuid", nullable: false),
                    department_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_no = table.Column<int>(type: "integer", nullable: false),
                    operation_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    data_snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    changed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    change_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_departments_history", x => x.history_id);
                });

            migrationBuilder.CreateTable(
                name: "deployments",
                schema: "platform_ops",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    service_component_id = table.Column<Guid>(type: "uuid", nullable: false),
                    artifact_id = table.Column<Guid>(type: "uuid", nullable: false),
                    environment_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    deployment_number = table.Column<string>(type: "text", nullable: false),
                    strategy_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    deployed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    git_ref = table.Column<string>(type: "text", nullable: true),
                    started_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    finished_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    is_current = table.Column<bool>(type: "boolean", nullable: true),
                    rollback_of_deployment_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_deployments", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "devices",
                schema: "iam",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    device_fingerprint = table.Column<string>(type: "text", nullable: true),
                    platform_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    name = table.Column<string>(type: "text", nullable: true),
                    push_token_encrypted = table.Column<string>(type: "text", nullable: true),
                    trusted = table.Column<bool>(type: "boolean", nullable: true),
                    last_seen_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_devices", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "diagnostic_equipment",
                schema: "organization_extensions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    diagnostic_unit_site_id = table.Column<Guid>(type: "uuid", nullable: false),
                    equipment_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    manufacturer = table.Column<string>(type: "text", nullable: true),
                    model = table.Column<string>(type: "text", nullable: true),
                    serial_number = table.Column<string>(type: "text", nullable: true),
                    modality_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    last_calibration_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    next_calibration_due_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    operational_status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_diagnostic_equipment", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "diagnostic_price_schedules",
                schema: "organization_extensions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    diagnostic_unit_id = table.Column<Guid>(type: "uuid", nullable: false),
                    diagnostic_unit_site_id = table.Column<Guid>(type: "uuid", nullable: true),
                    code = table.Column<string>(type: "text", nullable: false),
                    price_schedule_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    insurer_tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    broker_tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    currency_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    public_visibility = table.Column<bool>(type: "boolean", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_diagnostic_price_schedules", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "diagnostic_release_events",
                schema: "diagnostics",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    diagnostic_report_version_id = table.Column<Guid>(type: "uuid", nullable: true),
                    imaging_study_id = table.Column<Guid>(type: "uuid", nullable: true),
                    action_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    patient_visibility_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    policy_version = table.Column<string>(type: "text", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    recorded_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_diagnostic_release_events", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "diagnostic_report_files",
                schema: "diagnostics",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    diagnostic_report_version_id = table.Column<Guid>(type: "uuid", nullable: false),
                    file_id = table.Column<Guid>(type: "uuid", nullable: false),
                    content_role_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    presentation_format_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    ordinal = table.Column<int>(type: "integer", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_diagnostic_report_files", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "diagnostic_report_results",
                schema: "diagnostics",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    diagnostic_report_version_id = table.Column<Guid>(type: "uuid", nullable: false),
                    observation_id = table.Column<Guid>(type: "uuid", nullable: false),
                    result_role_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    ordinal = table.Column<int>(type: "integer", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_diagnostic_report_results", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "diagnostic_report_versions",
                schema: "diagnostics",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    diagnostic_report_id = table.Column<Guid>(type: "uuid", nullable: false),
                    version_number = table.Column<int>(type: "integer", nullable: false),
                    clinical_status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    conclusion_text = table.Column<string>(type: "text", nullable: true),
                    issued_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    performer_tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    author_profile_id = table.Column<Guid>(type: "uuid", nullable: true),
                    supersedes_version_id = table.Column<Guid>(type: "uuid", nullable: true),
                    amendment_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    amendment_reason_text = table.Column<string>(type: "text", nullable: true),
                    content_hash = table.Column<string>(type: "text", nullable: true),
                    release_eligibility_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    recorded_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_diagnostic_report_versions", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "diagnostic_reports",
                schema: "clinical",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    patient_profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    service_request_id = table.Column<Guid>(type: "uuid", nullable: true),
                    encounter_id = table.Column<Guid>(type: "uuid", nullable: true),
                    code_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    category_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    lifecycle_status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    current_version_id = table.Column<Guid>(type: "uuid", nullable: true),
                    current_released_version_id = table.Column<Guid>(type: "uuid", nullable: true),
                    result_release_status_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_diagnostic_reports", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "diagnostic_reports_history",
                schema: "audit",
                columns: table => new
                {
                    history_id = table.Column<Guid>(type: "uuid", nullable: false),
                    diagnostic_report_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_no = table.Column<int>(type: "integer", nullable: false),
                    operation_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    data_snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    changed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    change_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_diagnostic_reports_history", x => x.history_id);
                });

            migrationBuilder.CreateTable(
                name: "diagnostic_study_components",
                schema: "organization_extensions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    parent_offering_id = table.Column<Guid>(type: "uuid", nullable: false),
                    component_offering_id = table.Column<Guid>(type: "uuid", nullable: false),
                    component_role_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    quantity = table.Column<decimal>(type: "numeric", nullable: true),
                    ordinal = table.Column<int>(type: "integer", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_diagnostic_study_components", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "diagnostic_study_offerings",
                schema: "organization_extensions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    diagnostic_unit_id = table.Column<Guid>(type: "uuid", nullable: false),
                    diagnostic_unit_site_id = table.Column<Guid>(type: "uuid", nullable: true),
                    study_code = table.Column<string>(type: "text", nullable: false),
                    study_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    modality_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    body_site_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    specimen_type_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    display_name = table.Column<string>(type: "text", nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    preparation_instructions = table.Column<string>(type: "text", nullable: true),
                    expected_duration_minutes = table.Column<int>(type: "integer", nullable: true),
                    expected_turnaround_minutes = table.Column<int>(type: "integer", nullable: true),
                    requires_medical_order = table.Column<bool>(type: "boolean", nullable: true),
                    requires_prior_authorization = table.Column<bool>(type: "boolean", nullable: true),
                    home_collection_eligible = table.Column<bool>(type: "boolean", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_diagnostic_study_offerings", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "diagnostic_study_prices",
                schema: "organization_extensions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    price_schedule_id = table.Column<Guid>(type: "uuid", nullable: false),
                    diagnostic_study_offering_id = table.Column<Guid>(type: "uuid", nullable: false),
                    version_number = table.Column<int>(type: "integer", nullable: false),
                    base_amount = table.Column<decimal>(type: "numeric", nullable: false),
                    patient_amount = table.Column<decimal>(type: "numeric", nullable: true),
                    insurer_amount = table.Column<decimal>(type: "numeric", nullable: true),
                    tax_amount = table.Column<decimal>(type: "numeric", nullable: true),
                    discount_factor = table.Column<decimal>(type: "numeric", nullable: true),
                    pricing_rule_json = table.Column<string>(type: "jsonb", nullable: true),
                    effective_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    effective_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    recorded_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_diagnostic_study_prices", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "diagnostic_study_prices_history",
                schema: "audit",
                columns: table => new
                {
                    history_id = table.Column<Guid>(type: "uuid", nullable: false),
                    diagnostic_study_price_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_no = table.Column<int>(type: "integer", nullable: false),
                    operation_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    data_snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    changed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    change_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_diagnostic_study_prices_history", x => x.history_id);
                });

            migrationBuilder.CreateTable(
                name: "diagnostic_unit_accreditations",
                schema: "organization_extensions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    diagnostic_unit_id = table.Column<Guid>(type: "uuid", nullable: false),
                    diagnostic_unit_site_id = table.Column<Guid>(type: "uuid", nullable: true),
                    accreditation_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    accreditation_number = table.Column<string>(type: "text", nullable: true),
                    issuer_tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    valid_from = table.Column<DateOnly>(type: "date", nullable: true),
                    valid_to = table.Column<DateOnly>(type: "date", nullable: true),
                    evidence_file_id = table.Column<Guid>(type: "uuid", nullable: true),
                    verification_status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_diagnostic_unit_accreditations", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "diagnostic_unit_practitioner_assignments",
                schema: "organization_extensions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    diagnostic_unit_id = table.Column<Guid>(type: "uuid", nullable: false),
                    practitioner_role_assignment_id = table.Column<Guid>(type: "uuid", nullable: false),
                    diagnostic_unit_site_id = table.Column<Guid>(type: "uuid", nullable: true),
                    specialty_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    assignment_role_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    may_validate_results = table.Column<bool>(type: "boolean", nullable: true),
                    may_sign_reports = table.Column<bool>(type: "boolean", nullable: true),
                    valid_from = table.Column<DateOnly>(type: "date", nullable: true),
                    valid_to = table.Column<DateOnly>(type: "date", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_diagnostic_unit_practitioner_assignments", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "diagnostic_unit_sites",
                schema: "organization_extensions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    diagnostic_unit_id = table.Column<Guid>(type: "uuid", nullable: false),
                    practice_site_id = table.Column<Guid>(type: "uuid", nullable: false),
                    site_role_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    accession_prefix = table.Column<string>(type: "text", nullable: true),
                    sample_collection_available = table.Column<bool>(type: "boolean", nullable: true),
                    imaging_available = table.Column<bool>(type: "boolean", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_diagnostic_unit_sites", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "diagnostic_unit_specialties",
                schema: "organization_extensions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    diagnostic_unit_id = table.Column<Guid>(type: "uuid", nullable: false),
                    specialty_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    is_primary = table.Column<bool>(type: "boolean", nullable: true),
                    verification_status_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    valid_from = table.Column<DateOnly>(type: "date", nullable: true),
                    valid_to = table.Column<DateOnly>(type: "date", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_diagnostic_unit_specialties", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "diagnostic_units",
                schema: "organization_extensions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    practice_id = table.Column<Guid>(type: "uuid", nullable: true),
                    primary_practice_site_id = table.Column<Guid>(type: "uuid", nullable: true),
                    code = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    diagnostic_unit_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    ownership_type_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    public_profile_id = table.Column<Guid>(type: "uuid", nullable: true),
                    accepts_external_orders = table.Column<bool>(type: "boolean", nullable: true),
                    walk_in_available = table.Column<bool>(type: "boolean", nullable: true),
                    home_collection_available = table.Column<bool>(type: "boolean", nullable: true),
                    verification_status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_diagnostic_units", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "document_record_files",
                schema: "chart",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    document_record_id = table.Column<Guid>(type: "uuid", nullable: false),
                    file_id = table.Column<Guid>(type: "uuid", nullable: false),
                    content_role_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    ordinal = table.Column<int>(type: "integer", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_document_record_files", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "document_records",
                schema: "chart",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    patient_profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    encounter_id = table.Column<Guid>(type: "uuid", nullable: true),
                    category_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    title = table.Column<string>(type: "text", nullable: false),
                    source_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    document_date = table.Column<DateOnly>(type: "date", nullable: true),
                    author_text = table.Column<string>(type: "text", nullable: true),
                    is_external = table.Column<bool>(type: "boolean", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    confidentiality_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    patient_visibility_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_document_records", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "document_records_history",
                schema: "audit",
                columns: table => new
                {
                    history_id = table.Column<Guid>(type: "uuid", nullable: false),
                    document_record_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_no = table.Column<int>(type: "integer", nullable: false),
                    operation_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    data_snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    changed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    change_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_document_records_history", x => x.history_id);
                });

            migrationBuilder.CreateTable(
                name: "domain_events",
                schema: "messaging",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    event_type = table.Column<string>(type: "text", nullable: false),
                    event_version = table.Column<int>(type: "integer", nullable: false),
                    aggregate_type = table.Column<string>(type: "text", nullable: false),
                    aggregate_id = table.Column<Guid>(type: "uuid", nullable: false),
                    payload_json = table.Column<string>(type: "jsonb", nullable: false),
                    metadata_json = table.Column<string>(type: "jsonb", nullable: true),
                    correlation_id = table.Column<string>(type: "text", nullable: false),
                    causation_id = table.Column<Guid>(type: "uuid", nullable: true),
                    occurred_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    recorded_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_domain_events", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "draft_records",
                schema: "system_ops",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    schema_name = table.Column<string>(type: "text", nullable: false),
                    table_name = table.Column<string>(type: "text", nullable: false),
                    target_record_id = table.Column<Guid>(type: "uuid", nullable: true),
                    owner_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    draft_label = table.Column<string>(type: "text", nullable: true),
                    payload_json = table.Column<string>(type: "jsonb", nullable: false),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    schema_version = table.Column<int>(type: "integer", nullable: true),
                    published_record_id = table.Column<Guid>(type: "uuid", nullable: true),
                    expires_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_draft_records", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "drug_interactions",
                schema: "clinical_ext",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    substance_a_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    substance_b_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    severity_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    mechanism_text = table.Column<string>(type: "text", nullable: true),
                    management_text = table.Column<string>(type: "text", nullable: true),
                    evidence_level_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    source = table.Column<string>(type: "text", nullable: true),
                    source_version = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_drug_interactions", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "dsar_requests",
                schema: "audit",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    jurisdiction_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    requested_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    completed_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    result_file_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_dsar_requests", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "dynamic_enum_bindings",
                schema: "system_context",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    dynamic_enum_definition_id = table.Column<Guid>(type: "uuid", nullable: false),
                    target_schema_name = table.Column<string>(type: "text", nullable: false),
                    target_entity_name = table.Column<string>(type: "text", nullable: false),
                    target_field_name = table.Column<string>(type: "text", nullable: false),
                    system_context_id = table.Column<Guid>(type: "uuid", nullable: true),
                    required = table.Column<bool>(type: "boolean", nullable: true),
                    fallback_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    validation_mode_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_dynamic_enum_bindings", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "dynamic_enum_definitions",
                schema: "system_context",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    value_set_id = table.Column<Guid>(type: "uuid", nullable: false),
                    scope_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    country_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    selection_mode_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    allow_tenant_extension = table.Column<bool>(type: "boolean", nullable: true),
                    allow_custom_value = table.Column<bool>(type: "boolean", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_dynamic_enum_definitions", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "dynamic_enum_options",
                schema: "system_context",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    dynamic_enum_version_id = table.Column<Guid>(type: "uuid", nullable: false),
                    concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "text", nullable: false),
                    display = table.Column<string>(type: "text", nullable: false),
                    ordinal = table.Column<int>(type: "integer", nullable: true),
                    is_default = table.Column<bool>(type: "boolean", nullable: true),
                    enabled = table.Column<bool>(type: "boolean", nullable: true),
                    metadata_json = table.Column<string>(type: "jsonb", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    recorded_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_dynamic_enum_options", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "dynamic_enum_versions",
                schema: "system_context",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    dynamic_enum_definition_id = table.Column<Guid>(type: "uuid", nullable: false),
                    version_number = table.Column<int>(type: "integer", nullable: false),
                    value_set_version_id = table.Column<Guid>(type: "uuid", nullable: false),
                    schema_version = table.Column<string>(type: "text", nullable: false),
                    cache_token = table.Column<string>(type: "text", nullable: true),
                    effective_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    effective_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    recorded_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_dynamic_enum_versions", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "dynamic_field_definitions",
                schema: "forms",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    data_type = table.Column<string>(type: "text", nullable: false),
                    data_use_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    sensitivity_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    semantic_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    value_set_id = table.Column<Guid>(type: "uuid", nullable: true),
                    unit_value_set_id = table.Column<Guid>(type: "uuid", nullable: true),
                    cardinality_min = table.Column<int>(type: "integer", nullable: true),
                    cardinality_max = table.Column<int>(type: "integer", nullable: true),
                    length_min = table.Column<int>(type: "integer", nullable: true),
                    length_max = table.Column<int>(type: "integer", nullable: true),
                    num_precision = table.Column<int>(type: "integer", nullable: true),
                    num_scale = table.Column<int>(type: "integer", nullable: true),
                    min_value_decimal = table.Column<decimal>(type: "numeric", nullable: true),
                    max_value_decimal = table.Column<decimal>(type: "numeric", nullable: true),
                    regex = table.Column<string>(type: "text", nullable: true),
                    default_value_json = table.Column<string>(type: "jsonb", nullable: true),
                    keeps_history = table.Column<bool>(type: "boolean", nullable: true),
                    computed = table.Column<bool>(type: "boolean", nullable: true),
                    computation_expression = table.Column<string>(type: "text", nullable: true),
                    fhir_path = table.Column<string>(type: "text", nullable: true),
                    fhir_extension_url = table.Column<string>(type: "text", nullable: true),
                    schema_version = table.Column<int>(type: "integer", nullable: true),
                    state_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_dynamic_field_definitions", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "dynamic_field_sections",
                schema: "forms",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    parent_section_id = table.Column<Guid>(type: "uuid", nullable: true),
                    ordinal = table.Column<int>(type: "integer", nullable: true),
                    state_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_dynamic_field_sections", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "emergency_staff_profiles",
                schema: "profiles",
                columns: table => new
                {
                    profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    staff_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    availability_status_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_emergency_staff_profiles", x => x.profile_id);
                });

            migrationBuilder.CreateTable(
                name: "employee_assignments",
                schema: "erp",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    employment_record_id = table.Column<Guid>(type: "uuid", nullable: false),
                    assignment_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    practice_id = table.Column<Guid>(type: "uuid", nullable: true),
                    branch_id = table.Column<Guid>(type: "uuid", nullable: true),
                    department_id = table.Column<Guid>(type: "uuid", nullable: true),
                    allocation_percent = table.Column<decimal>(type: "numeric", nullable: true),
                    valid_from = table.Column<DateOnly>(type: "date", nullable: true),
                    valid_to = table.Column<DateOnly>(type: "date", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_employee_assignments", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "employee_payments",
                schema: "accounting",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    employee_id = table.Column<Guid>(type: "uuid", nullable: false),
                    fiscal_period_id = table.Column<Guid>(type: "uuid", nullable: true),
                    transaction_id = table.Column<Guid>(type: "uuid", nullable: true),
                    gross_amount = table.Column<decimal>(type: "numeric", nullable: false),
                    deductions = table.Column<decimal>(type: "numeric", nullable: true),
                    net_amount = table.Column<decimal>(type: "numeric", nullable: true),
                    paid_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_employee_payments", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "employees",
                schema: "accounting",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    practice_id = table.Column<Guid>(type: "uuid", nullable: false),
                    person_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    full_name = table.Column<string>(type: "text", nullable: false),
                    role_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    hire_date = table.Column<DateOnly>(type: "date", nullable: true),
                    base_salary = table.Column<decimal>(type: "numeric", nullable: true),
                    currency_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    payment_method_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_employees", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "employer_groups",
                schema: "insurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    group_code = table.Column<string>(type: "text", nullable: false),
                    legal_name = table.Column<string>(type: "text", nullable: false),
                    tax_identifier = table.Column<string>(type: "text", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_employer_groups", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "employment_records",
                schema: "erp",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    employee_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    position_id = table.Column<Guid>(type: "uuid", nullable: true),
                    department_id = table.Column<Guid>(type: "uuid", nullable: true),
                    employment_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    manager_employee_id = table.Column<Guid>(type: "uuid", nullable: true),
                    start_date = table.Column<DateOnly>(type: "date", nullable: false),
                    end_date = table.Column<DateOnly>(type: "date", nullable: true),
                    fte_ratio = table.Column<decimal>(type: "numeric", nullable: true),
                    base_salary = table.Column<decimal>(type: "numeric", nullable: true),
                    currency_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    contract_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_employment_records", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "employment_records_history",
                schema: "audit",
                columns: table => new
                {
                    history_id = table.Column<Guid>(type: "uuid", nullable: false),
                    employment_record_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_no = table.Column<int>(type: "integer", nullable: false),
                    operation_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    data_snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    changed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    change_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_employment_records_history", x => x.history_id);
                });

            migrationBuilder.CreateTable(
                name: "encounter_locations",
                schema: "clinical",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    encounter_id = table.Column<Guid>(type: "uuid", nullable: false),
                    practice_site_id = table.Column<Guid>(type: "uuid", nullable: false),
                    clinical_unit_id = table.Column<Guid>(type: "uuid", nullable: true),
                    care_space_id = table.Column<Guid>(type: "uuid", nullable: true),
                    location_status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    period_start = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    period_end = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_encounter_locations", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "encounter_participants",
                schema: "clinical",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    encounter_id = table.Column<Guid>(type: "uuid", nullable: false),
                    practitioner_profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    participant_role_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    practitioner_role_assignment_id = table.Column<Guid>(type: "uuid", nullable: true),
                    period_start = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    period_end = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    is_responsible = table.Column<bool>(type: "boolean", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_encounter_participants", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "encounters",
                schema: "clinical",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    patient_profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    episode_id = table.Column<Guid>(type: "uuid", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    branch_id = table.Column<Guid>(type: "uuid", nullable: true),
                    primary_practitioner_id = table.Column<Guid>(type: "uuid", nullable: true),
                    class_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    type_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    reason_text = table.Column<string>(type: "text", nullable: true),
                    start_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    end_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    appointment_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_encounters", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "entity_registry",
                schema: "system_ops",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    schema_name = table.Column<string>(type: "text", nullable: false),
                    table_name = table.Column<string>(type: "text", nullable: false),
                    domain_id = table.Column<Guid>(type: "uuid", nullable: true),
                    classification_id = table.Column<Guid>(type: "uuid", nullable: true),
                    is_append_only = table.Column<bool>(type: "boolean", nullable: false),
                    is_soft_delete = table.Column<bool>(type: "boolean", nullable: false),
                    has_history = table.Column<bool>(type: "boolean", nullable: false),
                    history_table = table.Column<string>(type: "text", nullable: true),
                    retention_policy_id = table.Column<Guid>(type: "uuid", nullable: true),
                    write_policy_id = table.Column<Guid>(type: "uuid", nullable: true),
                    owner_team = table.Column<string>(type: "text", nullable: true),
                    contains_pii = table.Column<bool>(type: "boolean", nullable: true),
                    contains_phi = table.Column<bool>(type: "boolean", nullable: true),
                    state_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_entity_registry", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "eta_estimates",
                schema: "tracking",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    trackable_subject_id = table.Column<Guid>(type: "uuid", nullable: false),
                    shipment_id = table.Column<Guid>(type: "uuid", nullable: true),
                    estimated_arrival_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    confidence_pct = table.Column<int>(type: "integer", nullable: true),
                    method_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    computed_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    recorded_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_eta_estimates", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "event_deliveries",
                schema: "messaging",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    domain_event_id = table.Column<Guid>(type: "uuid", nullable: false),
                    subscription_id = table.Column<Guid>(type: "uuid", nullable: false),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    attempt_number = table.Column<int>(type: "integer", nullable: false),
                    error_text = table.Column<string>(type: "text", nullable: true),
                    handled_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    recorded_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_event_deliveries", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "event_subscriptions",
                schema: "messaging",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    subscriber_code = table.Column<string>(type: "text", nullable: false),
                    event_type = table.Column<string>(type: "text", nullable: false),
                    event_version = table.Column<int>(type: "integer", nullable: true),
                    delivery_mode_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    target_queue = table.Column<string>(type: "text", nullable: true),
                    filter_json = table.Column<string>(type: "jsonb", nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    state_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_event_subscriptions", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "event_subscriptions_history",
                schema: "audit",
                columns: table => new
                {
                    history_id = table.Column<Guid>(type: "uuid", nullable: false),
                    event_subscription_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_no = table.Column<int>(type: "integer", nullable: false),
                    operation_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    data_snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    changed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    change_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_event_subscriptions_history", x => x.history_id);
                });

            migrationBuilder.CreateTable(
                name: "exchange_rates",
                schema: "billing",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    from_currency_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    to_currency_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    rate = table.Column<decimal>(type: "numeric", nullable: false),
                    valid_on = table.Column<DateOnly>(type: "date", nullable: false),
                    source = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_exchange_rates", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "extension_target_policies",
                schema: "forms",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    target_resource_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    definition_set_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    jurisdiction_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    allow_tenant_fields = table.Column<bool>(type: "boolean", nullable: true),
                    allow_vendor_fields = table.Column<bool>(type: "boolean", nullable: true),
                    maximum_fields = table.Column<int>(type: "integer", nullable: true),
                    maximum_payload_bytes = table.Column<int>(type: "integer", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_extension_target_policies", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "external_providers",
                schema: "integrations",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    provider_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    base_url = table.Column<string>(type: "text", nullable: true),
                    auth_type_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    doc_url = table.Column<string>(type: "text", nullable: true),
                    state_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_external_providers", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "facility_licenses",
                schema: "organization_extensions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    practice_site_id = table.Column<Guid>(type: "uuid", nullable: true),
                    facility_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    license_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    license_number = table.Column<string>(type: "text", nullable: false),
                    issuing_authority_tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    issuing_authority_name = table.Column<string>(type: "text", nullable: true),
                    jurisdiction_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    valid_from = table.Column<DateOnly>(type: "date", nullable: true),
                    valid_to = table.Column<DateOnly>(type: "date", nullable: true),
                    evidence_file_id = table.Column<Guid>(type: "uuid", nullable: true),
                    verification_status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_facility_licenses", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "family_member_history",
                schema: "clinical_ext",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    patient_profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    relationship_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    condition_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    onset_age_years = table.Column<int>(type: "integer", nullable: true),
                    deceased = table.Column<bool>(type: "boolean", nullable: true),
                    deceased_age_years = table.Column<int>(type: "integer", nullable: true),
                    note_text = table.Column<string>(type: "text", nullable: true),
                    recorded_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_family_member_history", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "federated_identities",
                schema: "auth_providers",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    provider_id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    external_subject = table.Column<string>(type: "text", nullable: false),
                    external_email = table.Column<string>(type: "text", nullable: true),
                    display_name = table.Column<string>(type: "text", nullable: true),
                    linked_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    last_login_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    raw_claims_json = table.Column<string>(type: "jsonb", nullable: true),
                    state_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_federated_identities", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "federated_identities_history",
                schema: "audit",
                columns: table => new
                {
                    history_id = table.Column<Guid>(type: "uuid", nullable: false),
                    federated_identity_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_no = table.Column<int>(type: "integer", nullable: false),
                    operation_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    data_snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    changed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    change_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_federated_identities_history", x => x.history_id);
                });

            migrationBuilder.CreateTable(
                name: "federated_login_attempts",
                schema: "auth_providers",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    provider_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    external_subject = table.Column<string>(type: "text", nullable: true),
                    outcome_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    failure_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    ip = table.Column<IPAddress>(type: "inet", nullable: true),
                    user_agent = table.Column<string>(type: "text", nullable: true),
                    request_id = table.Column<string>(type: "text", nullable: true),
                    occurred_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    recorded_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_federated_login_attempts", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "field_assignments",
                schema: "forms",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    field_id = table.Column<Guid>(type: "uuid", nullable: false),
                    target_resource_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    profile_type_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    branch_id = table.Column<Guid>(type: "uuid", nullable: true),
                    section_id = table.Column<Guid>(type: "uuid", nullable: false),
                    required = table.Column<bool>(type: "boolean", nullable: false),
                    visible = table.Column<bool>(type: "boolean", nullable: false),
                    editable = table.Column<bool>(type: "boolean", nullable: false),
                    ordinal = table.Column<int>(type: "integer", nullable: true),
                    read_role_value_set_id = table.Column<Guid>(type: "uuid", nullable: true),
                    write_role_value_set_id = table.Column<Guid>(type: "uuid", nullable: true),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    state_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_field_assignments", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "field_definition_localizations",
                schema: "forms",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    field_id = table.Column<Guid>(type: "uuid", nullable: false),
                    language_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    label = table.Column<string>(type: "text", nullable: true),
                    help_text = table.Column<string>(type: "text", nullable: true),
                    placeholder = table.Column<string>(type: "text", nullable: true),
                    validation_message = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_field_definition_localizations", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "field_definition_set_versions",
                schema: "forms",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    definition_set_id = table.Column<Guid>(type: "uuid", nullable: false),
                    semantic_version = table.Column<string>(type: "text", nullable: false),
                    schema_hash = table.Column<string>(type: "text", nullable: false),
                    effective_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    effective_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    publication_status_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    compatibility_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    fhir_structure_definition_url = table.Column<string>(type: "text", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    recorded_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_field_definition_set_versions", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "field_definition_sets",
                schema: "forms",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    namespace_uri = table.Column<string>(type: "text", nullable: false),
                    code = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    owner_tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    owner_organization_text = table.Column<string>(type: "text", nullable: true),
                    target_domain_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_field_definition_sets", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "field_dependencies",
                schema: "forms",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    target_field_id = table.Column<Guid>(type: "uuid", nullable: false),
                    source_field_id = table.Column<Guid>(type: "uuid", nullable: false),
                    operator_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    comparison_value_json = table.Column<string>(type: "jsonb", nullable: true),
                    behavior_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    logical_group = table.Column<string>(type: "text", nullable: true),
                    ordinal = table.Column<int>(type: "integer", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_field_dependencies", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "field_permissions",
                schema: "authz",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    role_id = table.Column<Guid>(type: "uuid", nullable: false),
                    entity = table.Column<string>(type: "text", nullable: false),
                    column_name = table.Column<string>(type: "text", nullable: false),
                    can_read = table.Column<bool>(type: "boolean", nullable: false),
                    can_write = table.Column<bool>(type: "boolean", nullable: false),
                    mask_strategy_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    condition_json = table.Column<string>(type: "jsonb", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_field_permissions", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "field_registry",
                schema: "system_ops",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    entity_registry_id = table.Column<Guid>(type: "uuid", nullable: false),
                    column_name = table.Column<string>(type: "text", nullable: false),
                    classification_id = table.Column<Guid>(type: "uuid", nullable: true),
                    is_pii = table.Column<bool>(type: "boolean", nullable: true),
                    is_phi = table.Column<bool>(type: "boolean", nullable: true),
                    masking_strategy_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    anonymization_rule_id = table.Column<Guid>(type: "uuid", nullable: true),
                    notes = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_field_registry", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "field_schema_migrations",
                schema: "forms",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    definition_set_id = table.Column<Guid>(type: "uuid", nullable: false),
                    from_version_id = table.Column<Guid>(type: "uuid", nullable: false),
                    to_version_id = table.Column<Guid>(type: "uuid", nullable: false),
                    migration_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    transformation_expression = table.Column<string>(type: "text", nullable: true),
                    validation_expression = table.Column<string>(type: "text", nullable: true),
                    rollback_expression = table.Column<string>(type: "text", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_field_schema_migrations", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "field_set_members",
                schema: "forms",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    definition_set_version_id = table.Column<Guid>(type: "uuid", nullable: false),
                    field_id = table.Column<Guid>(type: "uuid", nullable: false),
                    section_id = table.Column<Guid>(type: "uuid", nullable: true),
                    required = table.Column<bool>(type: "boolean", nullable: true),
                    ordinal = table.Column<int>(type: "integer", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_field_set_members", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "field_validation_rules",
                schema: "forms",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    field_id = table.Column<Guid>(type: "uuid", nullable: false),
                    rule_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    operator_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    parameters_json = table.Column<string>(type: "jsonb", nullable: false),
                    error_message = table.Column<string>(type: "text", nullable: true),
                    severity_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    ordinal = table.Column<int>(type: "integer", nullable: true),
                    active = table.Column<bool>(type: "boolean", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_field_validation_rules", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "field_value_access_rules",
                schema: "forms",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    field_id = table.Column<Guid>(type: "uuid", nullable: false),
                    assignment_id = table.Column<Guid>(type: "uuid", nullable: true),
                    purpose_of_use_value_set_id = table.Column<Guid>(type: "uuid", nullable: false),
                    read_role_value_set_id = table.Column<Guid>(type: "uuid", nullable: true),
                    write_role_value_set_id = table.Column<Guid>(type: "uuid", nullable: true),
                    consent_category_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    mask_strategy_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    break_glass_allowed = table.Column<bool>(type: "boolean", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_field_value_access_rules", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "field_value_audit",
                schema: "forms",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    field_value_id = table.Column<Guid>(type: "uuid", nullable: false),
                    action_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    previous_snapshot_json = table.Column<string>(type: "jsonb", nullable: true),
                    new_snapshot_json = table.Column<string>(type: "jsonb", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    recorded_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_field_value_audit", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "field_value_provenance",
                schema: "forms",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    field_value_id = table.Column<Guid>(type: "uuid", nullable: false),
                    source_system_uri = table.Column<string>(type: "text", nullable: true),
                    source_resource_type = table.Column<string>(type: "text", nullable: true),
                    source_resource_id = table.Column<string>(type: "text", nullable: true),
                    source_version = table.Column<string>(type: "text", nullable: true),
                    import_batch_id = table.Column<Guid>(type: "uuid", nullable: true),
                    author_profile_id = table.Column<Guid>(type: "uuid", nullable: true),
                    entered_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    verification_status_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    confidence_score = table.Column<decimal>(type: "numeric", nullable: true),
                    content_hash = table.Column<string>(type: "text", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    recorded_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_field_value_provenance", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "field_values",
                schema: "forms",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    form_instance_id = table.Column<Guid>(type: "uuid", nullable: false),
                    resource_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    resource_id = table.Column<Guid>(type: "uuid", nullable: false),
                    field_id = table.Column<Guid>(type: "uuid", nullable: false),
                    assignment_id = table.Column<Guid>(type: "uuid", nullable: true),
                    instance_group_id = table.Column<Guid>(type: "uuid", nullable: true),
                    ordinal = table.Column<int>(type: "integer", nullable: false),
                    value_string = table.Column<string>(type: "text", nullable: true),
                    value_text = table.Column<string>(type: "text", nullable: true),
                    value_integer = table.Column<long>(type: "bigint", nullable: true),
                    value_decimal = table.Column<decimal>(type: "numeric", nullable: true),
                    value_boolean = table.Column<bool>(type: "boolean", nullable: true),
                    value_date = table.Column<DateOnly>(type: "date", nullable: true),
                    value_datetime = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    value_time = table.Column<TimeOnly>(type: "time", nullable: true),
                    value_url = table.Column<string>(type: "text", nullable: true),
                    value_json = table.Column<string>(type: "jsonb", nullable: true),
                    value_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    value_reference_type = table.Column<string>(type: "text", nullable: true),
                    value_reference_id = table.Column<Guid>(type: "uuid", nullable: true),
                    file_id = table.Column<Guid>(type: "uuid", nullable: true),
                    unit_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    data_source_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    value_status_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    effective_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    effective_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    value_version = table.Column<int>(type: "integer", nullable: true),
                    supersedes_value_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_field_values", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "file_derivatives",
                schema: "common",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    source_file_version_id = table.Column<Guid>(type: "uuid", nullable: false),
                    derivative_file_version_id = table.Column<Guid>(type: "uuid", nullable: false),
                    derivative_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    generation_profile = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_file_derivatives", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "file_links",
                schema: "common",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    file_id = table.Column<Guid>(type: "uuid", nullable: false),
                    owner_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    owner_id = table.Column<Guid>(type: "uuid", nullable: false),
                    link_role_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    visibility_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_file_links", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "file_versions",
                schema: "common",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    file_id = table.Column<Guid>(type: "uuid", nullable: false),
                    version_number = table.Column<int>(type: "integer", nullable: false),
                    storage_provider_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    storage_region_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    bucket_or_container = table.Column<string>(type: "text", nullable: true),
                    object_key = table.Column<string>(type: "text", nullable: true),
                    object_version = table.Column<string>(type: "text", nullable: true),
                    storage_uri = table.Column<string>(type: "text", nullable: false),
                    external_source_uri = table.Column<string>(type: "text", nullable: true),
                    mime_type = table.Column<string>(type: "text", nullable: false),
                    size_bytes = table.Column<long>(type: "bigint", nullable: false),
                    checksum_algorithm_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    content_hash = table.Column<string>(type: "text", nullable: false),
                    encryption_status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    encryption_key_reference = table.Column<string>(type: "text", nullable: true),
                    malware_scan_status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    integrity_status_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    uploaded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    verified_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    recorded_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_file_versions", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "files",
                schema: "common",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    category_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    title = table.Column<string>(type: "text", nullable: true),
                    original_name = table.Column<string>(type: "text", nullable: true),
                    sensitivity_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    lifecycle_status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    current_version_id = table.Column<Guid>(type: "uuid", nullable: true),
                    retention_class_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    legal_hold_until = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_files", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "financial_kpi_snapshots",
                schema: "billing",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    practice_id = table.Column<Guid>(type: "uuid", nullable: false),
                    fiscal_period_id = table.Column<Guid>(type: "uuid", nullable: true),
                    kpi_code = table.Column<string>(type: "text", nullable: false),
                    value_numeric = table.Column<decimal>(type: "numeric", nullable: false),
                    dimension_json = table.Column<string>(type: "jsonb", nullable: true),
                    computed_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    recorded_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_financial_kpi_snapshots", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "fiscal_periods",
                schema: "accounting",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    fiscal_year_id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "text", nullable: false),
                    start_date = table.Column<DateOnly>(type: "date", nullable: false),
                    end_date = table.Column<DateOnly>(type: "date", nullable: false),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_fiscal_periods", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "fiscal_years",
                schema: "accounting",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    practice_id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "text", nullable: false),
                    start_date = table.Column<DateOnly>(type: "date", nullable: false),
                    end_date = table.Column<DateOnly>(type: "date", nullable: false),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_fiscal_years", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "form_instances",
                schema: "forms",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    resource_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    resource_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_context_id = table.Column<Guid>(type: "uuid", nullable: true),
                    schema_version = table.Column<int>(type: "integer", nullable: false),
                    state_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    closed_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_form_instances", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "funnel_definitions",
                schema: "telemetry",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    funnel_code = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    portal_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    purpose_definition_id = table.Column<Guid>(type: "uuid", nullable: false),
                    version_number = table.Column<int>(type: "integer", nullable: false),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_funnel_definitions", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "funnel_steps",
                schema: "telemetry",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    funnel_definition_id = table.Column<Guid>(type: "uuid", nullable: false),
                    step_number = table.Column<int>(type: "integer", nullable: false),
                    event_schema_definition_id = table.Column<Guid>(type: "uuid", nullable: false),
                    qualification_rule_json = table.Column<string>(type: "jsonb", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_funnel_steps", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "gateway_connections",
                schema: "payments",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    gateway_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    practice_id = table.Column<Guid>(type: "uuid", nullable: true),
                    environment_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    merchant_ref = table.Column<string>(type: "text", nullable: true),
                    credential_id = table.Column<Guid>(type: "uuid", nullable: true),
                    config_json = table.Column<string>(type: "jsonb", nullable: true),
                    webhook_secret_ref = table.Column<string>(type: "text", nullable: true),
                    state_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_gateway_connections", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "gateway_settlements",
                schema: "payments",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    gateway_id = table.Column<Guid>(type: "uuid", nullable: false),
                    settlement_ref = table.Column<string>(type: "text", nullable: false),
                    gross_amount = table.Column<decimal>(type: "numeric", nullable: false),
                    fee_amount = table.Column<decimal>(type: "numeric", nullable: false),
                    net_amount = table.Column<decimal>(type: "numeric", nullable: false),
                    currency_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    settled_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    journal_transaction_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_gateway_settlements", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "geofence_events",
                schema: "geo",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    geofence_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tracked_subject_id = table.Column<Guid>(type: "uuid", nullable: false),
                    event_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    location_ping_id = table.Column<Guid>(type: "uuid", nullable: true),
                    occurred_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    recorded_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_geofence_events", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "geofences",
                schema: "geo",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    shape_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    geometry_json = table.Column<string>(type: "jsonb", nullable: true),
                    radius_m = table.Column<decimal>(type: "numeric", nullable: true),
                    center_lat = table.Column<decimal>(type: "numeric", nullable: true),
                    center_lng = table.Column<decimal>(type: "numeric", nullable: true),
                    state_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_geofences", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "governance_change_log",
                schema: "system_ops",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    target_type = table.Column<string>(type: "text", nullable: false),
                    target_id = table.Column<Guid>(type: "uuid", nullable: false),
                    action_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    changed_by_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    previous_snapshot_json = table.Column<string>(type: "jsonb", nullable: true),
                    new_snapshot_json = table.Column<string>(type: "jsonb", nullable: true),
                    reason = table.Column<string>(type: "text", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    recorded_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_governance_change_log", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "health_check_runs",
                schema: "platform_ops",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    health_check_id = table.Column<Guid>(type: "uuid", nullable: false),
                    service_component_id = table.Column<Guid>(type: "uuid", nullable: true),
                    deployment_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    latency_ms = table.Column<int>(type: "integer", nullable: true),
                    http_status = table.Column<int>(type: "integer", nullable: true),
                    observed_value = table.Column<string>(type: "text", nullable: true),
                    message = table.Column<string>(type: "text", nullable: true),
                    run_source_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    started_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    finished_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    recorded_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_health_check_runs", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "health_checks",
                schema: "platform_ops",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    service_component_id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    check_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    target_kind_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    target_ref = table.Column<string>(type: "text", nullable: true),
                    expected_result = table.Column<string>(type: "text", nullable: true),
                    interval_seconds = table.Column<int>(type: "integer", nullable: true),
                    timeout_ms = table.Column<int>(type: "integer", nullable: true),
                    healthy_threshold = table.Column<int>(type: "integer", nullable: true),
                    unhealthy_threshold = table.Column<int>(type: "integer", nullable: true),
                    severity_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    is_enabled = table.Column<bool>(type: "boolean", nullable: true),
                    state_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_health_checks", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "health_context_facts",
                schema: "health_context",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    context_version_id = table.Column<Guid>(type: "uuid", nullable: false),
                    fact_key = table.Column<string>(type: "text", nullable: false),
                    metric_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    value_type = table.Column<string>(type: "text", nullable: false),
                    value_json = table.Column<string>(type: "jsonb", nullable: false),
                    unit_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    period_start = table.Column<DateOnly>(type: "date", nullable: true),
                    period_end = table.Column<DateOnly>(type: "date", nullable: true),
                    confidence_score = table.Column<decimal>(type: "numeric", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    recorded_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_health_context_facts", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "health_context_sources",
                schema: "health_context",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    source_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    owner_name = table.Column<string>(type: "text", nullable: true),
                    canonical_url = table.Column<string>(type: "text", nullable: true),
                    country_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    license_text = table.Column<string>(type: "text", nullable: true),
                    trust_tier_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_health_context_sources", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "health_incidents",
                schema: "platform_ops",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    service_component_id = table.Column<Guid>(type: "uuid", nullable: false),
                    health_check_id = table.Column<Guid>(type: "uuid", nullable: true),
                    incident_number = table.Column<string>(type: "text", nullable: false),
                    severity_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    title = table.Column<string>(type: "text", nullable: false),
                    detected_by_run_id = table.Column<Guid>(type: "uuid", nullable: true),
                    opened_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    acknowledged_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    resolved_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    root_cause_text = table.Column<string>(type: "text", nullable: true),
                    resolution_text = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_health_incidents", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "health_practitioner_profiles",
                schema: "profiles",
                columns: table => new
                {
                    profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    practitioner_code = table.Column<string>(type: "text", nullable: false),
                    practitioner_category_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    professional_title = table.Column<string>(type: "text", nullable: true),
                    verification_status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    practice_status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    professional_bio = table.Column<string>(type: "text", nullable: true),
                    photo_file_id = table.Column<Guid>(type: "uuid", nullable: true),
                    accepts_new_patients = table.Column<bool>(type: "boolean", nullable: true),
                    telehealth_available = table.Column<bool>(type: "boolean", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_health_practitioner_profiles", x => x.profile_id);
                });

            migrationBuilder.CreateTable(
                name: "health_practitioner_profiles_history",
                schema: "audit",
                columns: table => new
                {
                    history_id = table.Column<Guid>(type: "uuid", nullable: false),
                    health_practitioner_profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_no = table.Column<int>(type: "integer", nullable: false),
                    operation_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    data_snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    changed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    change_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_health_practitioner_profiles_history", x => x.history_id);
                });

            migrationBuilder.CreateTable(
                name: "healthcare_services",
                schema: "practice",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    practice_id = table.Column<Guid>(type: "uuid", nullable: false),
                    practice_site_id = table.Column<Guid>(type: "uuid", nullable: true),
                    clinical_unit_id = table.Column<Guid>(type: "uuid", nullable: true),
                    service_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    specialty_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    referral_required = table.Column<bool>(type: "boolean", nullable: true),
                    appointment_required = table.Column<bool>(type: "boolean", nullable: true),
                    telehealth_available = table.Column<bool>(type: "boolean", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_healthcare_services", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "hospital_service_lines",
                schema: "organization_extensions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    hospital_id = table.Column<Guid>(type: "uuid", nullable: false),
                    clinical_unit_id = table.Column<Guid>(type: "uuid", nullable: true),
                    healthcare_service_id = table.Column<Guid>(type: "uuid", nullable: true),
                    service_line_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    specialty_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    acuity_level_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    referral_required = table.Column<bool>(type: "boolean", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_hospital_service_lines", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "hospitals",
                schema: "organization_extensions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    practice_id = table.Column<Guid>(type: "uuid", nullable: false),
                    primary_practice_site_id = table.Column<Guid>(type: "uuid", nullable: true),
                    public_profile_id = table.Column<Guid>(type: "uuid", nullable: true),
                    hospital_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    care_level_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    ownership_type_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    teaching_status_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    emergency_capability_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    licensed_bed_capacity = table.Column<int>(type: "integer", nullable: true),
                    operational_bed_capacity = table.Column<int>(type: "integer", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_hospitals", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "identifiers",
                schema: "common",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    owner_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    owner_id = table.Column<Guid>(type: "uuid", nullable: false),
                    use_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    system = table.Column<string>(type: "text", nullable: true),
                    value = table.Column<string>(type: "text", nullable: false),
                    issuer_country_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    assigner_tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    valid_from = table.Column<DateOnly>(type: "date", nullable: true),
                    valid_to = table.Column<DateOnly>(type: "date", nullable: true),
                    state_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_identifiers", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "identity_assertions",
                schema: "identity_assurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    identity_verification_case_id = table.Column<Guid>(type: "uuid", nullable: false),
                    issuer_identity_authority_id = table.Column<Guid>(type: "uuid", nullable: false),
                    subject_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    subject_entity_id = table.Column<Guid>(type: "uuid", nullable: false),
                    assertion_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    assurance_level_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    assertion_identifier = table.Column<string>(type: "text", nullable: true),
                    assertion_hash = table.Column<string>(type: "text", nullable: true),
                    issued_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    expires_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    revoked_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    revocation_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_identity_assertions", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "identity_authorities",
                schema: "identity_assurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    authority_code = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    authority_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    jurisdiction_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    assurance_framework_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    verification_status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_identity_authorities", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "identity_authority_endpoints",
                schema: "identity_assurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    identity_authority_id = table.Column<Guid>(type: "uuid", nullable: false),
                    integration_endpoint_id = table.Column<Guid>(type: "uuid", nullable: false),
                    capability_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    assurance_level_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    request_contract_version = table.Column<string>(type: "text", nullable: true),
                    response_contract_version = table.Column<string>(type: "text", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_identity_authority_endpoints", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "identity_check_results",
                schema: "identity_assurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    identity_check_id = table.Column<Guid>(type: "uuid", nullable: false),
                    result_version = table.Column<int>(type: "integer", nullable: false),
                    result_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    match_score = table.Column<decimal>(type: "numeric", nullable: true),
                    discrepancy_codes_json = table.Column<string>(type: "jsonb", nullable: true),
                    source_response_hash = table.Column<string>(type: "text", nullable: true),
                    supersedes_result_id = table.Column<Guid>(type: "uuid", nullable: true),
                    checked_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    checked_by_actor_type_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    checked_by_actor_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_identity_check_results", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "identity_checks",
                schema: "identity_assurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    identity_verification_case_id = table.Column<Guid>(type: "uuid", nullable: false),
                    check_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    authority_id = table.Column<Guid>(type: "uuid", nullable: true),
                    required = table.Column<bool>(type: "boolean", nullable: true),
                    check_sequence = table.Column<int>(type: "integer", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_identity_checks", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "identity_evidence_records",
                schema: "identity_assurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    identity_verification_case_id = table.Column<Guid>(type: "uuid", nullable: false),
                    evidence_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    issuer_authority_id = table.Column<Guid>(type: "uuid", nullable: true),
                    evidence_identifier_hash = table.Column<string>(type: "text", nullable: true),
                    evidence_file_id = table.Column<Guid>(type: "uuid", nullable: true),
                    encrypted_evidence_reference = table.Column<string>(type: "text", nullable: true),
                    evidence_quality_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    issued_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    expires_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    collected_under_consent_id = table.Column<Guid>(type: "uuid", nullable: true),
                    verification_status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_identity_evidence_records", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "identity_fraud_signals",
                schema: "identity_assurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    identity_verification_case_id = table.Column<Guid>(type: "uuid", nullable: false),
                    signal_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    severity_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    confidence_score = table.Column<decimal>(type: "numeric", nullable: true),
                    source_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    evidence_reference = table.Column<string>(type: "text", nullable: true),
                    detected_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    resolved_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    resolution_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_identity_fraud_signals", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "identity_manual_review_cases",
                schema: "identity_assurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    identity_verification_case_id = table.Column<Guid>(type: "uuid", nullable: false),
                    review_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    assigned_to_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    opened_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    decided_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    decision_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    decision_reason = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_identity_manual_review_cases", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "identity_providers",
                schema: "auth_providers",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    code = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    protocol_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    provider_category_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    issuer = table.Column<string>(type: "text", nullable: true),
                    logo_file_id = table.Column<Guid>(type: "uuid", nullable: true),
                    is_global = table.Column<bool>(type: "boolean", nullable: true),
                    state_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_identity_providers", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "identity_providers_history",
                schema: "audit",
                columns: table => new
                {
                    history_id = table.Column<Guid>(type: "uuid", nullable: false),
                    identity_provider_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_no = table.Column<int>(type: "integer", nullable: false),
                    operation_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    data_snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    changed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    change_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_identity_providers_history", x => x.history_id);
                });

            migrationBuilder.CreateTable(
                name: "identity_verification_access_log",
                schema: "audit",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    verification_case_id = table.Column<Guid>(type: "uuid", nullable: false),
                    actor_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    action_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    evidence_type_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    data_disclosed_value_set_id = table.Column<Guid>(type: "uuid", nullable: true),
                    purpose_of_use_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    outcome_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    occurred_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_identity_verification_access_log", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "identity_verification_attempts",
                schema: "identity_assurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    identity_verification_case_id = table.Column<Guid>(type: "uuid", nullable: false),
                    identity_authority_endpoint_id = table.Column<Guid>(type: "uuid", nullable: false),
                    attempt_number = table.Column<int>(type: "integer", nullable: false),
                    request_message_id = table.Column<Guid>(type: "uuid", nullable: true),
                    response_message_id = table.Column<Guid>(type: "uuid", nullable: true),
                    idempotency_key = table.Column<string>(type: "text", nullable: true),
                    started_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    completed_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    outcome_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    technical_error_code = table.Column<string>(type: "text", nullable: true),
                    retry_eligible = table.Column<bool>(type: "boolean", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_identity_verification_attempts", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "identity_verification_cases",
                schema: "identity_assurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    subject_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    subject_entity_id = table.Column<Guid>(type: "uuid", nullable: false),
                    identity_verification_policy_id = table.Column<Guid>(type: "uuid", nullable: false),
                    requested_assurance_level_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    risk_score = table.Column<decimal>(type: "numeric", nullable: true),
                    opened_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    completed_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    expires_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    correlation_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_identity_verification_cases", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "identity_verification_policies",
                schema: "identity_assurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    policy_code = table.Column<string>(type: "text", nullable: false),
                    subject_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    transaction_risk_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    required_identity_assurance_level_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    required_authenticator_assurance_level_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    required_federation_assurance_level_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    evidence_requirements_json = table.Column<string>(type: "jsonb", nullable: true),
                    fraud_controls_json = table.Column<string>(type: "jsonb", nullable: true),
                    version_number = table.Column<int>(type: "integer", nullable: false),
                    effective_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    effective_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_identity_verification_policies", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "imaging_endpoints",
                schema: "diagnostics",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    endpoint_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    base_uri = table.Column<string>(type: "text", nullable: false),
                    connection_id = table.Column<Guid>(type: "uuid", nullable: true),
                    storage_region_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    dicom_conformance_statement_uri = table.Column<string>(type: "text", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_imaging_endpoints", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "imaging_instances",
                schema: "diagnostics",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    imaging_series_id = table.Column<Guid>(type: "uuid", nullable: false),
                    dicom_sop_instance_uid = table.Column<string>(type: "text", nullable: false),
                    sop_class_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    instance_number = table.Column<int>(type: "integer", nullable: true),
                    frames_count = table.Column<int>(type: "integer", nullable: true),
                    retrieval_uri = table.Column<string>(type: "text", nullable: true),
                    metadata_hash = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_imaging_instances", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "imaging_series",
                schema: "diagnostics",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    imaging_study_id = table.Column<Guid>(type: "uuid", nullable: false),
                    dicom_series_instance_uid = table.Column<string>(type: "text", nullable: false),
                    modality_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    body_site_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    laterality_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    series_number = table.Column<int>(type: "integer", nullable: true),
                    description = table.Column<string>(type: "text", nullable: true),
                    number_of_instances = table.Column<int>(type: "integer", nullable: true),
                    started_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_imaging_series", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "imaging_studies",
                schema: "diagnostics",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    patient_profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    encounter_id = table.Column<Guid>(type: "uuid", nullable: true),
                    service_request_id = table.Column<Guid>(type: "uuid", nullable: true),
                    diagnostic_report_id = table.Column<Guid>(type: "uuid", nullable: true),
                    imaging_endpoint_id = table.Column<Guid>(type: "uuid", nullable: false),
                    dicom_study_instance_uid = table.Column<string>(type: "text", nullable: false),
                    accession_number = table.Column<string>(type: "text", nullable: true),
                    modality_value_set_id = table.Column<Guid>(type: "uuid", nullable: true),
                    body_site_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    started_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    number_of_series = table.Column<int>(type: "integer", nullable: true),
                    number_of_instances = table.Column<int>(type: "integer", nullable: true),
                    referring_practitioner_profile_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_imaging_studies", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "imaging_studies_history",
                schema: "audit",
                columns: table => new
                {
                    history_id = table.Column<Guid>(type: "uuid", nullable: false),
                    imaging_study_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_no = table.Column<int>(type: "integer", nullable: false),
                    operation_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    data_snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    changed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    change_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_imaging_studies_history", x => x.history_id);
                });

            migrationBuilder.CreateTable(
                name: "immunization_schedules",
                schema: "clinical_ext",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    vaccine_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    recommended_age_days = table.Column<int>(type: "integer", nullable: true),
                    dose_number = table.Column<int>(type: "integer", nullable: true),
                    interval_days = table.Column<int>(type: "integer", nullable: true),
                    jurisdiction_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_immunization_schedules", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "immunizations",
                schema: "clinical",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    patient_profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    vaccine_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    dose_number = table.Column<int>(type: "integer", nullable: true),
                    lot_number = table.Column<string>(type: "text", nullable: true),
                    route_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    administered_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    administered_by_profile_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_immunizations", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "inbound_messages",
                schema: "integrations",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    connection_id = table.Column<Guid>(type: "uuid", nullable: false),
                    endpoint_id = table.Column<Guid>(type: "uuid", nullable: true),
                    correlation_id = table.Column<string>(type: "text", nullable: true),
                    payload_json = table.Column<string>(type: "jsonb", nullable: false),
                    signature = table.Column<string>(type: "text", nullable: true),
                    payload_version = table.Column<int>(type: "integer", nullable: false),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    received_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_inbound_messages", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "inbound_messages_history",
                schema: "audit",
                columns: table => new
                {
                    history_id = table.Column<Guid>(type: "uuid", nullable: false),
                    inbound_message_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_no = table.Column<int>(type: "integer", nullable: false),
                    operation_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    data_snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    changed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    change_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_inbound_messages_history", x => x.history_id);
                });

            migrationBuilder.CreateTable(
                name: "infrastructure_items",
                schema: "accounting",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    practice_id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    category_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    asset_id = table.Column<Guid>(type: "uuid", nullable: true),
                    branch_id = table.Column<Guid>(type: "uuid", nullable: true),
                    location_text = table.Column<string>(type: "text", nullable: true),
                    acquisition_cost = table.Column<decimal>(type: "numeric", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_infrastructure_items", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "insights_daily",
                schema: "ads",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    ad_account_id = table.Column<Guid>(type: "uuid", nullable: false),
                    entity_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    entity_ref_id = table.Column<Guid>(type: "uuid", nullable: false),
                    stat_date = table.Column<DateOnly>(type: "date", nullable: false),
                    impressions = table.Column<long>(type: "bigint", nullable: true),
                    reach = table.Column<long>(type: "bigint", nullable: true),
                    clicks = table.Column<long>(type: "bigint", nullable: true),
                    unique_clicks = table.Column<long>(type: "bigint", nullable: true),
                    spend = table.Column<decimal>(type: "numeric", nullable: true),
                    currency_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    conversions = table.Column<long>(type: "bigint", nullable: true),
                    conversion_value = table.Column<decimal>(type: "numeric", nullable: true),
                    ctr = table.Column<decimal>(type: "numeric", nullable: true),
                    cpc = table.Column<decimal>(type: "numeric", nullable: true),
                    cpm = table.Column<decimal>(type: "numeric", nullable: true),
                    frequency = table.Column<decimal>(type: "numeric", nullable: true),
                    video_views = table.Column<long>(type: "bigint", nullable: true),
                    breakdown_json = table.Column<string>(type: "jsonb", nullable: true),
                    source_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    recorded_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_insights_daily", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "insurance_brokers",
                schema: "insurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    broker_code = table.Column<string>(type: "text", nullable: false),
                    legal_name = table.Column<string>(type: "text", nullable: false),
                    license_number = table.Column<string>(type: "text", nullable: true),
                    jurisdiction_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    public_profile_id = table.Column<Guid>(type: "uuid", nullable: true),
                    verification_status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_insurance_brokers", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "insurance_carriers",
                schema: "insurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    carrier_code = table.Column<string>(type: "text", nullable: false),
                    legal_name = table.Column<string>(type: "text", nullable: false),
                    regulator_identifier = table.Column<string>(type: "text", nullable: true),
                    jurisdiction_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    public_profile_id = table.Column<Guid>(type: "uuid", nullable: true),
                    verification_status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_insurance_carriers", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "insurance_claim_lines",
                schema: "insurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    insurance_claim_id = table.Column<Guid>(type: "uuid", nullable: false),
                    line_sequence = table.Column<int>(type: "integer", nullable: false),
                    service_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    diagnostic_study_offering_id = table.Column<Guid>(type: "uuid", nullable: true),
                    medication_dispensation_line_id = table.Column<Guid>(type: "uuid", nullable: true),
                    quantity = table.Column<decimal>(type: "numeric", nullable: true),
                    billed_amount = table.Column<decimal>(type: "numeric", nullable: true),
                    patient_responsibility_amount = table.Column<decimal>(type: "numeric", nullable: true),
                    supporting_clinical_reference = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_insurance_claim_lines", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "insurance_claims",
                schema: "billing",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    practice_id = table.Column<Guid>(type: "uuid", nullable: false),
                    patient_profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    insurer_tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    encounter_id = table.Column<Guid>(type: "uuid", nullable: true),
                    invoice_id = table.Column<Guid>(type: "uuid", nullable: true),
                    claim_number = table.Column<string>(type: "text", nullable: false),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    submitted_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    total_claimed = table.Column<decimal>(type: "numeric", nullable: true),
                    total_approved = table.Column<decimal>(type: "numeric", nullable: true),
                    total_reimbursed = table.Column<decimal>(type: "numeric", nullable: true),
                    patient_responsibility = table.Column<decimal>(type: "numeric", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_insurance_claims", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "insurance_claims",
                schema: "insurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    insurance_carrier_id = table.Column<Guid>(type: "uuid", nullable: false),
                    patient_coverage_id = table.Column<Guid>(type: "uuid", nullable: false),
                    billing_provider_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    billing_provider_entity_id = table.Column<Guid>(type: "uuid", nullable: false),
                    encounter_id = table.Column<Guid>(type: "uuid", nullable: true),
                    prior_authorization_request_id = table.Column<Guid>(type: "uuid", nullable: true),
                    claim_identifier = table.Column<string>(type: "text", nullable: false),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    submitted_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    total_amount = table.Column<decimal>(type: "numeric", nullable: true),
                    currency_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    idempotency_key = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_insurance_claims", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "insurance_claims_history",
                schema: "audit",
                columns: table => new
                {
                    history_id = table.Column<Guid>(type: "uuid", nullable: false),
                    insurance_claim_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_no = table.Column<int>(type: "integer", nullable: false),
                    operation_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    data_snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    changed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    change_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_insurance_claims_history", x => x.history_id);
                });

            migrationBuilder.CreateTable(
                name: "insurance_decision_access_log",
                schema: "audit",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    insurance_carrier_id = table.Column<Guid>(type: "uuid", nullable: false),
                    actor_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    patient_profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    claim_id = table.Column<Guid>(type: "uuid", nullable: true),
                    authorization_request_id = table.Column<Guid>(type: "uuid", nullable: true),
                    action_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    purpose_of_use_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    outcome_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    occurred_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_insurance_decision_access_log", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "insurance_plan_benefits",
                schema: "insurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    insurance_plan_id = table.Column<Guid>(type: "uuid", nullable: false),
                    benefit_category_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    service_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    coverage_percent = table.Column<decimal>(type: "numeric", nullable: true),
                    copay_amount = table.Column<decimal>(type: "numeric", nullable: true),
                    deductible_amount = table.Column<decimal>(type: "numeric", nullable: true),
                    annual_limit_amount = table.Column<decimal>(type: "numeric", nullable: true),
                    requires_prior_authorization = table.Column<bool>(type: "boolean", nullable: true),
                    eligibility_rule_json = table.Column<string>(type: "jsonb", nullable: true),
                    effective_from = table.Column<DateOnly>(type: "date", nullable: false),
                    effective_to = table.Column<DateOnly>(type: "date", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_insurance_plan_benefits", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "insurance_plans",
                schema: "insurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    insurance_product_id = table.Column<Guid>(type: "uuid", nullable: false),
                    plan_code = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    plan_type_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    currency_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    effective_from = table.Column<DateOnly>(type: "date", nullable: true),
                    effective_to = table.Column<DateOnly>(type: "date", nullable: true),
                    policy_document_file_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_insurance_plans", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "insurance_products",
                schema: "insurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    insurance_carrier_id = table.Column<Guid>(type: "uuid", nullable: false),
                    product_code = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    product_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    market_segment_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    jurisdiction_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_insurance_products", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "insurance_reconciliation_batches",
                schema: "insurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    insurance_carrier_id = table.Column<Guid>(type: "uuid", nullable: false),
                    provider_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    provider_entity_id = table.Column<Guid>(type: "uuid", nullable: false),
                    period_start = table.Column<DateOnly>(type: "date", nullable: false),
                    period_end = table.Column<DateOnly>(type: "date", nullable: false),
                    total_claimed_amount = table.Column<decimal>(type: "numeric", nullable: true),
                    total_approved_amount = table.Column<decimal>(type: "numeric", nullable: true),
                    total_paid_amount = table.Column<decimal>(type: "numeric", nullable: true),
                    currency_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_insurance_reconciliation_batches", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "insurance_reconciliation_items",
                schema: "insurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    insurance_reconciliation_batch_id = table.Column<Guid>(type: "uuid", nullable: false),
                    insurance_claim_id = table.Column<Guid>(type: "uuid", nullable: false),
                    claim_adjudication_version_id = table.Column<Guid>(type: "uuid", nullable: false),
                    expected_amount = table.Column<decimal>(type: "numeric", nullable: true),
                    accepted_amount = table.Column<decimal>(type: "numeric", nullable: true),
                    variance_amount = table.Column<decimal>(type: "numeric", nullable: true),
                    variance_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_insurance_reconciliation_items", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "insurance_representative_profiles",
                schema: "profiles",
                columns: table => new
                {
                    profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    representative_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    role_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_insurance_representative_profiles", x => x.profile_id);
                });

            migrationBuilder.CreateTable(
                name: "integration_auth_profiles",
                schema: "integrations",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    integration_contract_id = table.Column<Guid>(type: "uuid", nullable: false),
                    auth_profile_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    oauth_issuer_uri = table.Column<string>(type: "text", nullable: true),
                    client_identifier = table.Column<string>(type: "text", nullable: true),
                    credential_secret_reference = table.Column<string>(type: "text", nullable: true),
                    token_binding_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    mtls_certificate_reference = table.Column<string>(type: "text", nullable: true),
                    dpop_key_reference = table.Column<string>(type: "text", nullable: true),
                    scopes_json = table.Column<string>(type: "jsonb", nullable: true),
                    audience = table.Column<string>(type: "text", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_integration_auth_profiles", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "integration_contract_versions",
                schema: "integrations",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    integration_contract_id = table.Column<Guid>(type: "uuid", nullable: false),
                    version_number = table.Column<int>(type: "integer", nullable: false),
                    request_schema_file_id = table.Column<Guid>(type: "uuid", nullable: true),
                    response_schema_file_id = table.Column<Guid>(type: "uuid", nullable: true),
                    openapi_file_id = table.Column<Guid>(type: "uuid", nullable: true),
                    mapping_profile_id = table.Column<Guid>(type: "uuid", nullable: true),
                    effective_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    effective_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    contract_hash = table.Column<string>(type: "text", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_integration_contract_versions", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "integration_contracts",
                schema: "integrations",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    external_provider_id = table.Column<Guid>(type: "uuid", nullable: false),
                    contract_code = table.Column<string>(type: "text", nullable: false),
                    capability_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    data_classification_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    legal_basis_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    allowed_purpose_value_set_id = table.Column<Guid>(type: "uuid", nullable: true),
                    data_use_agreement_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_integration_contracts", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "integration_endpoints",
                schema: "integrations",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    provider_id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "text", nullable: false),
                    operation = table.Column<string>(type: "text", nullable: false),
                    http_method_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    path = table.Column<string>(type: "text", nullable: true),
                    request_schema_json = table.Column<string>(type: "jsonb", nullable: true),
                    response_schema_json = table.Column<string>(type: "jsonb", nullable: true),
                    version = table.Column<string>(type: "text", nullable: false),
                    timeout_ms = table.Column<int>(type: "integer", nullable: true),
                    state_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_integration_endpoints", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "integration_endpoints_history",
                schema: "audit",
                columns: table => new
                {
                    history_id = table.Column<Guid>(type: "uuid", nullable: false),
                    integration_endpoint_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_no = table.Column<int>(type: "integer", nullable: false),
                    operation_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    data_snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    changed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    change_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_integration_endpoints_history", x => x.history_id);
                });

            migrationBuilder.CreateTable(
                name: "integration_exchange_attempts",
                schema: "integrations",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    integration_exchange_record_id = table.Column<Guid>(type: "uuid", nullable: false),
                    attempt_number = table.Column<int>(type: "integer", nullable: false),
                    endpoint_id = table.Column<Guid>(type: "uuid", nullable: true),
                    started_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    completed_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    http_status = table.Column<int>(type: "integer", nullable: true),
                    provider_error_code = table.Column<string>(type: "text", nullable: true),
                    retry_decision_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    next_retry_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    trace_id = table.Column<string>(type: "text", nullable: true),
                    outcome_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_integration_exchange_attempts", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "integration_exchange_records",
                schema: "integrations",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    integration_contract_version_id = table.Column<Guid>(type: "uuid", nullable: false),
                    direction_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    message_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    business_identifier = table.Column<string>(type: "text", nullable: true),
                    idempotency_key = table.Column<string>(type: "text", nullable: true),
                    correlation_id = table.Column<Guid>(type: "uuid", nullable: true),
                    subject_type_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    subject_entity_id = table.Column<Guid>(type: "uuid", nullable: true),
                    request_hash = table.Column<string>(type: "text", nullable: true),
                    response_hash = table.Column<string>(type: "text", nullable: true),
                    payload_file_id = table.Column<Guid>(type: "uuid", nullable: true),
                    received_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    completed_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    outcome_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_integration_exchange_records", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "integration_field_mappings",
                schema: "integrations",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    endpoint_id = table.Column<Guid>(type: "uuid", nullable: false),
                    source_path = table.Column<string>(type: "text", nullable: false),
                    target_field = table.Column<string>(type: "text", nullable: false),
                    concept_map_id = table.Column<Guid>(type: "uuid", nullable: true),
                    transform_json = table.Column<string>(type: "jsonb", nullable: true),
                    direction_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_integration_field_mappings", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "integration_idempotency_records",
                schema: "integrations",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    integration_contract_id = table.Column<Guid>(type: "uuid", nullable: false),
                    idempotency_key = table.Column<string>(type: "text", nullable: false),
                    operation_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    request_hash = table.Column<string>(type: "text", nullable: true),
                    first_exchange_record_id = table.Column<Guid>(type: "uuid", nullable: true),
                    response_reference = table.Column<string>(type: "text", nullable: true),
                    expires_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_integration_idempotency_records", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "integration_sync_cursors",
                schema: "integrations",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    integration_contract_id = table.Column<Guid>(type: "uuid", nullable: false),
                    cursor_scope = table.Column<string>(type: "text", nullable: false),
                    cursor_value = table.Column<string>(type: "text", nullable: false),
                    watermark_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    last_successful_exchange_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_integration_sync_cursors", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "inventory_count_lines",
                schema: "pharmacy",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    inventory_count_session_id = table.Column<Guid>(type: "uuid", nullable: false),
                    pharmacy_product_id = table.Column<Guid>(type: "uuid", nullable: false),
                    inventory_lot_id = table.Column<Guid>(type: "uuid", nullable: true),
                    expected_quantity = table.Column<decimal>(type: "numeric", nullable: false),
                    counted_quantity = table.Column<decimal>(type: "numeric", nullable: false),
                    variance_quantity = table.Column<decimal>(type: "numeric", nullable: false),
                    variance_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    adjustment_ledger_entry_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_inventory_count_lines", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "inventory_count_sessions",
                schema: "pharmacy",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    pharmacy_site_id = table.Column<Guid>(type: "uuid", nullable: false),
                    inventory_location_id = table.Column<Guid>(type: "uuid", nullable: false),
                    count_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    freeze_mode_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    started_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    completed_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    approved_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    approved_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_inventory_count_sessions", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "inventory_items",
                schema: "clinical_ext",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    practice_id = table.Column<Guid>(type: "uuid", nullable: false),
                    product_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    name = table.Column<string>(type: "text", nullable: false),
                    lot_number = table.Column<string>(type: "text", nullable: true),
                    expiry_date = table.Column<DateOnly>(type: "date", nullable: true),
                    quantity_on_hand = table.Column<decimal>(type: "numeric", nullable: false),
                    unit_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    reorder_level = table.Column<decimal>(type: "numeric", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_inventory_items", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "inventory_ledger_entries",
                schema: "pharmacy",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    pharmacy_id = table.Column<Guid>(type: "uuid", nullable: false),
                    pharmacy_site_id = table.Column<Guid>(type: "uuid", nullable: false),
                    inventory_location_id = table.Column<Guid>(type: "uuid", nullable: false),
                    pharmacy_product_id = table.Column<Guid>(type: "uuid", nullable: false),
                    inventory_lot_id = table.Column<Guid>(type: "uuid", nullable: true),
                    inventory_serial_id = table.Column<Guid>(type: "uuid", nullable: true),
                    ledger_sequence = table.Column<long>(type: "bigint", nullable: false),
                    movement_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    quantity_delta = table.Column<decimal>(type: "numeric", nullable: false),
                    reservation_delta = table.Column<decimal>(type: "numeric", nullable: true),
                    quarantine_delta = table.Column<decimal>(type: "numeric", nullable: true),
                    unit_cost_amount = table.Column<decimal>(type: "numeric", nullable: true),
                    currency_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    source_type_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    source_id = table.Column<Guid>(type: "uuid", nullable: true),
                    idempotency_key = table.Column<string>(type: "text", nullable: true),
                    correlation_id = table.Column<Guid>(type: "uuid", nullable: true),
                    occurred_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    recorded_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_inventory_ledger_entries", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "inventory_locations",
                schema: "pharmacy",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    pharmacy_site_id = table.Column<Guid>(type: "uuid", nullable: false),
                    parent_location_id = table.Column<Guid>(type: "uuid", nullable: true),
                    code = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    location_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    temperature_zone_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    controlled_access = table.Column<bool>(type: "boolean", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_inventory_locations", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "inventory_lots",
                schema: "pharmacy",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    pharmacy_product_id = table.Column<Guid>(type: "uuid", nullable: false),
                    lot_number = table.Column<string>(type: "text", nullable: false),
                    manufacturer_lot_number = table.Column<string>(type: "text", nullable: true),
                    manufactured_at = table.Column<DateOnly>(type: "date", nullable: true),
                    expires_at = table.Column<DateOnly>(type: "date", nullable: true),
                    received_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    quarantine_status_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recall_status_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_inventory_lots", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "inventory_movements",
                schema: "clinical_ext",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    inventory_item_id = table.Column<Guid>(type: "uuid", nullable: false),
                    movement_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    quantity = table.Column<decimal>(type: "numeric", nullable: false),
                    related_resource_type = table.Column<string>(type: "text", nullable: true),
                    related_resource_id = table.Column<Guid>(type: "uuid", nullable: true),
                    occurred_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    recorded_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_inventory_movements", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "inventory_recall_holds",
                schema: "pharmacy",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    pharmacy_product_id = table.Column<Guid>(type: "uuid", nullable: false),
                    inventory_lot_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recall_reference = table.Column<string>(type: "text", nullable: false),
                    recall_class_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    hold_status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    initiated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    released_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    source_authority_tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_inventory_recall_holds", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "inventory_reservation_lines",
                schema: "pharmacy",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    inventory_reservation_id = table.Column<Guid>(type: "uuid", nullable: false),
                    pharmacy_product_id = table.Column<Guid>(type: "uuid", nullable: false),
                    inventory_lot_id = table.Column<Guid>(type: "uuid", nullable: true),
                    inventory_location_id = table.Column<Guid>(type: "uuid", nullable: true),
                    requested_quantity = table.Column<decimal>(type: "numeric", nullable: false),
                    reserved_quantity = table.Column<decimal>(type: "numeric", nullable: false),
                    fulfilled_quantity = table.Column<decimal>(type: "numeric", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_inventory_reservation_lines", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "inventory_reservations",
                schema: "pharmacy",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    pharmacy_id = table.Column<Guid>(type: "uuid", nullable: false),
                    pharmacy_site_id = table.Column<Guid>(type: "uuid", nullable: false),
                    patient_profile_id = table.Column<Guid>(type: "uuid", nullable: true),
                    medication_request_id = table.Column<Guid>(type: "uuid", nullable: true),
                    quotation_id = table.Column<Guid>(type: "uuid", nullable: true),
                    reservation_status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    expires_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    confirmed_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    released_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    idempotency_key = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_inventory_reservations", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "inventory_serials",
                schema: "pharmacy",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    inventory_lot_id = table.Column<Guid>(type: "uuid", nullable: false),
                    serial_number = table.Column<string>(type: "text", nullable: false),
                    verification_identifier = table.Column<string>(type: "text", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    current_inventory_location_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_inventory_serials", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "inventory_stock_positions",
                schema: "pharmacy",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    inventory_location_id = table.Column<Guid>(type: "uuid", nullable: false),
                    pharmacy_product_id = table.Column<Guid>(type: "uuid", nullable: false),
                    inventory_lot_id = table.Column<Guid>(type: "uuid", nullable: true),
                    on_hand_quantity = table.Column<decimal>(type: "numeric", nullable: false),
                    reserved_quantity = table.Column<decimal>(type: "numeric", nullable: false),
                    quarantine_quantity = table.Column<decimal>(type: "numeric", nullable: false),
                    available_quantity = table.Column<decimal>(type: "numeric", nullable: false),
                    last_ledger_sequence = table.Column<long>(type: "bigint", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_inventory_stock_positions", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "invoice_lines",
                schema: "billing",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    invoice_id = table.Column<Guid>(type: "uuid", nullable: false),
                    service_id = table.Column<Guid>(type: "uuid", nullable: true),
                    description = table.Column<string>(type: "text", nullable: true),
                    quantity = table.Column<decimal>(type: "numeric", nullable: false),
                    unit_price = table.Column<decimal>(type: "numeric", nullable: false),
                    discount = table.Column<decimal>(type: "numeric", nullable: true),
                    tax_code_id = table.Column<Guid>(type: "uuid", nullable: true),
                    tax_amount = table.Column<decimal>(type: "numeric", nullable: true),
                    line_total = table.Column<decimal>(type: "numeric", nullable: true),
                    income_account_id = table.Column<Guid>(type: "uuid", nullable: true),
                    cost_center_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_invoice_lines", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "invoices",
                schema: "billing",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    practice_id = table.Column<Guid>(type: "uuid", nullable: false),
                    invoice_number = table.Column<string>(type: "text", nullable: false),
                    patient_profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    encounter_id = table.Column<Guid>(type: "uuid", nullable: true),
                    issue_date = table.Column<DateOnly>(type: "date", nullable: false),
                    due_date = table.Column<DateOnly>(type: "date", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    subtotal = table.Column<decimal>(type: "numeric", nullable: true),
                    tax_total = table.Column<decimal>(type: "numeric", nullable: true),
                    discount_total = table.Column<decimal>(type: "numeric", nullable: true),
                    total = table.Column<decimal>(type: "numeric", nullable: true),
                    paid_total = table.Column<decimal>(type: "numeric", nullable: true),
                    balance = table.Column<decimal>(type: "numeric", nullable: true),
                    currency_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    transaction_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_invoices", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "invoices_history",
                schema: "audit",
                columns: table => new
                {
                    history_id = table.Column<Guid>(type: "uuid", nullable: false),
                    invoice_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_no = table.Column<int>(type: "integer", nullable: false),
                    operation_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    data_snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    changed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    change_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_invoices_history", x => x.history_id);
                });

            migrationBuilder.CreateTable(
                name: "journal_transactions",
                schema: "accounting",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    practice_id = table.Column<Guid>(type: "uuid", nullable: false),
                    transaction_number = table.Column<string>(type: "text", nullable: false),
                    transaction_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    transaction_date = table.Column<DateOnly>(type: "date", nullable: false),
                    fiscal_period_id = table.Column<Guid>(type: "uuid", nullable: true),
                    description = table.Column<string>(type: "text", nullable: true),
                    reference = table.Column<string>(type: "text", nullable: true),
                    source_document_type = table.Column<string>(type: "text", nullable: true),
                    source_document_id = table.Column<Guid>(type: "uuid", nullable: true),
                    currency_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    total_amount = table.Column<decimal>(type: "numeric", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    posted_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    posted_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_journal_transactions", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "journal_transactions_history",
                schema: "audit",
                columns: table => new
                {
                    history_id = table.Column<Guid>(type: "uuid", nullable: false),
                    journal_transaction_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_no = table.Column<int>(type: "integer", nullable: false),
                    operation_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    data_snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    changed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    change_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_journal_transactions_history", x => x.history_id);
                });

            migrationBuilder.CreateTable(
                name: "jurisdiction_authorizations",
                schema: "profiles",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    practitioner_profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    jurisdiction_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    license_number = table.Column<string>(type: "text", nullable: false),
                    regulatory_authority = table.Column<string>(type: "text", nullable: true),
                    practice_scope_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    state_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateOnly>(type: "date", nullable: true),
                    valid_to = table.Column<DateOnly>(type: "date", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_jurisdiction_authorizations", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "jurisdiction_authorizations_history",
                schema: "audit",
                columns: table => new
                {
                    history_id = table.Column<Guid>(type: "uuid", nullable: false),
                    jurisdiction_authorization_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_no = table.Column<int>(type: "integer", nullable: false),
                    operation_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    data_snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    changed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    change_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_jurisdiction_authorizations_history", x => x.history_id);
                });

            migrationBuilder.CreateTable(
                name: "ledger_entries",
                schema: "accounting",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    transaction_id = table.Column<Guid>(type: "uuid", nullable: false),
                    account_id = table.Column<Guid>(type: "uuid", nullable: false),
                    cost_center_id = table.Column<Guid>(type: "uuid", nullable: true),
                    direction_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    amount = table.Column<decimal>(type: "numeric", nullable: false),
                    currency_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    fx_rate = table.Column<decimal>(type: "numeric", nullable: true),
                    amount_base = table.Column<decimal>(type: "numeric", nullable: true),
                    line_no = table.Column<int>(type: "integer", nullable: false),
                    memo = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ledger_entries", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "legal_holds",
                schema: "system_ops",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    target_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    target_id = table.Column<Guid>(type: "uuid", nullable: false),
                    reason_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    authority_reference = table.Column<string>(type: "text", nullable: true),
                    starts_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    ends_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_legal_holds", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "liabilities",
                schema: "accounting",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    practice_id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    liability_type_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    account_id = table.Column<Guid>(type: "uuid", nullable: true),
                    principal_amount = table.Column<decimal>(type: "numeric", nullable: true),
                    outstanding_amount = table.Column<decimal>(type: "numeric", nullable: true),
                    interest_rate = table.Column<decimal>(type: "numeric", nullable: true),
                    start_date = table.Column<DateOnly>(type: "date", nullable: true),
                    due_date = table.Column<DateOnly>(type: "date", nullable: true),
                    creditor_name = table.Column<string>(type: "text", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_liabilities", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "liabilities_history",
                schema: "audit",
                columns: table => new
                {
                    history_id = table.Column<Guid>(type: "uuid", nullable: false),
                    liability_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_no = table.Column<int>(type: "integer", nullable: false),
                    operation_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    data_snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    changed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    change_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_liabilities_history", x => x.history_id);
                });

            migrationBuilder.CreateTable(
                name: "liability_payments",
                schema: "accounting",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    liability_id = table.Column<Guid>(type: "uuid", nullable: false),
                    transaction_id = table.Column<Guid>(type: "uuid", nullable: true),
                    amount = table.Column<decimal>(type: "numeric", nullable: false),
                    principal_component = table.Column<decimal>(type: "numeric", nullable: true),
                    interest_component = table.Column<decimal>(type: "numeric", nullable: true),
                    paid_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_liability_payments", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "location_pings",
                schema: "geo",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tracked_subject_id = table.Column<Guid>(type: "uuid", nullable: false),
                    device_id = table.Column<Guid>(type: "uuid", nullable: true),
                    latitude = table.Column<decimal>(type: "numeric", nullable: false),
                    longitude = table.Column<decimal>(type: "numeric", nullable: false),
                    accuracy_m = table.Column<decimal>(type: "numeric", nullable: true),
                    altitude_m = table.Column<decimal>(type: "numeric", nullable: true),
                    speed_mps = table.Column<decimal>(type: "numeric", nullable: true),
                    heading_deg = table.Column<decimal>(type: "numeric", nullable: true),
                    battery_pct = table.Column<int>(type: "integer", nullable: true),
                    network_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    captured_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    recorded_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_location_pings", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "media_annotations",
                schema: "diagnostics",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    clinical_media_id = table.Column<Guid>(type: "uuid", nullable: false),
                    imaging_instance_id = table.Column<Guid>(type: "uuid", nullable: true),
                    annotation_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    geometry_json = table.Column<string>(type: "jsonb", nullable: true),
                    label_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    label_text = table.Column<string>(type: "text", nullable: true),
                    confidence_score = table.Column<decimal>(type: "numeric", nullable: true),
                    author_profile_id = table.Column<Guid>(type: "uuid", nullable: true),
                    algorithm_model_reference = table.Column<string>(type: "text", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_media_annotations", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "medication_dispensation_lines",
                schema: "pharmacy",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    medication_dispensation_id = table.Column<Guid>(type: "uuid", nullable: false),
                    pharmacy_product_id = table.Column<Guid>(type: "uuid", nullable: false),
                    inventory_lot_id = table.Column<Guid>(type: "uuid", nullable: true),
                    inventory_serial_id = table.Column<Guid>(type: "uuid", nullable: true),
                    dispensed_quantity = table.Column<decimal>(type: "numeric", nullable: false),
                    unit_price_amount = table.Column<decimal>(type: "numeric", nullable: true),
                    patient_amount = table.Column<decimal>(type: "numeric", nullable: true),
                    insurer_amount = table.Column<decimal>(type: "numeric", nullable: true),
                    ledger_entry_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_medication_dispensation_lines", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "medication_dispensations",
                schema: "pharmacy",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    pharmacy_id = table.Column<Guid>(type: "uuid", nullable: false),
                    pharmacy_site_id = table.Column<Guid>(type: "uuid", nullable: false),
                    patient_profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    medication_request_id = table.Column<Guid>(type: "uuid", nullable: true),
                    insurance_claim_id = table.Column<Guid>(type: "uuid", nullable: true),
                    inventory_reservation_id = table.Column<Guid>(type: "uuid", nullable: true),
                    dispensation_status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    dispensed_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    dispenser_practitioner_profile_id = table.Column<Guid>(type: "uuid", nullable: true),
                    substitution_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    idempotency_key = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_medication_dispensations", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "medication_records",
                schema: "clinical",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    patient_profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    request_id = table.Column<Guid>(type: "uuid", nullable: true),
                    medication_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    record_type_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    dose_decimal = table.Column<decimal>(type: "numeric", nullable: true),
                    unit_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    administered_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    recorded_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_medication_records", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "medication_requests",
                schema: "clinical",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    patient_profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    encounter_id = table.Column<Guid>(type: "uuid", nullable: true),
                    medication_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    substance_atc_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    intent_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    prescriber_profile_id = table.Column<Guid>(type: "uuid", nullable: true),
                    dose_text = table.Column<string>(type: "text", nullable: true),
                    route_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    frequency_text = table.Column<string>(type: "text", nullable: true),
                    quantity_decimal = table.Column<decimal>(type: "numeric", nullable: true),
                    unit_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_medication_requests", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "medication_requests_history",
                schema: "audit",
                columns: table => new
                {
                    history_id = table.Column<Guid>(type: "uuid", nullable: false),
                    medication_request_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_no = table.Column<int>(type: "integer", nullable: false),
                    operation_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    data_snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    changed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    change_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_medication_requests_history", x => x.history_id);
                });

            migrationBuilder.CreateTable(
                name: "message_channels",
                schema: "messaging",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    channel_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    supports_templates = table.Column<bool>(type: "boolean", nullable: true),
                    state_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_message_channels", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "message_queues",
                schema: "messaging",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    default_priority = table.Column<int>(type: "integer", nullable: true),
                    default_max_attempts = table.Column<int>(type: "integer", nullable: true),
                    visibility_timeout_s = table.Column<int>(type: "integer", nullable: true),
                    dead_letter_queue_id = table.Column<Guid>(type: "uuid", nullable: true),
                    state_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_message_queues", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "message_responses",
                schema: "integrations",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    outbound_message_id = table.Column<Guid>(type: "uuid", nullable: false),
                    http_status = table.Column<int>(type: "integer", nullable: true),
                    response_payload_json = table.Column<string>(type: "jsonb", nullable: false),
                    latency_ms = table.Column<int>(type: "integer", nullable: true),
                    is_success = table.Column<bool>(type: "boolean", nullable: true),
                    received_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_message_responses", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "message_retries",
                schema: "integrations",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    outbound_message_id = table.Column<Guid>(type: "uuid", nullable: false),
                    attempt_number = table.Column<int>(type: "integer", nullable: false),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    error_text = table.Column<string>(type: "text", nullable: true),
                    request_snapshot_json = table.Column<string>(type: "jsonb", nullable: true),
                    payload_version = table.Column<int>(type: "integer", nullable: false),
                    attempted_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    next_retry_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_message_retries", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "message_retries_history",
                schema: "audit",
                columns: table => new
                {
                    history_id = table.Column<Guid>(type: "uuid", nullable: false),
                    message_retry_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_no = table.Column<int>(type: "integer", nullable: false),
                    operation_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    data_snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    changed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    change_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_message_retries_history", x => x.history_id);
                });

            migrationBuilder.CreateTable(
                name: "message_templates",
                schema: "messaging",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    code = table.Column<string>(type: "text", nullable: false),
                    channel_id = table.Column<Guid>(type: "uuid", nullable: false),
                    language_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    subject_template = table.Column<string>(type: "text", nullable: false),
                    body_template = table.Column<string>(type: "text", nullable: false),
                    variables_json = table.Column<string>(type: "jsonb", nullable: true),
                    provider_template_ref = table.Column<string>(type: "text", nullable: true),
                    version = table.Column<int>(type: "integer", nullable: false),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_message_templates", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "message_templates_history",
                schema: "audit",
                columns: table => new
                {
                    history_id = table.Column<Guid>(type: "uuid", nullable: false),
                    message_template_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_no = table.Column<int>(type: "integer", nullable: false),
                    operation_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    data_snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    changed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    change_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_message_templates_history", x => x.history_id);
                });

            migrationBuilder.CreateTable(
                name: "messaging_providers",
                schema: "messaging",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    provider_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    capabilities_json = table.Column<string>(type: "jsonb", nullable: true),
                    external_provider_id = table.Column<Guid>(type: "uuid", nullable: true),
                    state_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_messaging_providers", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "mfa_factors",
                schema: "iam",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    factor_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    label = table.Column<string>(type: "text", nullable: true),
                    secret_encrypted = table.Column<string>(type: "text", nullable: true),
                    state_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    verified_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_mfa_factors", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "milestone_definitions",
                schema: "tracking",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    subject_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    milestone_status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    ordinal = table.Column<int>(type: "integer", nullable: true),
                    is_terminal = table.Column<bool>(type: "boolean", nullable: true),
                    sla_minutes = table.Column<int>(type: "integer", nullable: true),
                    state_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_milestone_definitions", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "moderation_events",
                schema: "audit",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    target_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    target_id = table.Column<Guid>(type: "uuid", nullable: false),
                    action_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    policy_version = table.Column<string>(type: "text", nullable: true),
                    evidence_json = table.Column<string>(type: "jsonb", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    recorded_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_moderation_events", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "network_provider_memberships",
                schema: "insurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    provider_network_id = table.Column<Guid>(type: "uuid", nullable: false),
                    provider_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    provider_entity_id = table.Column<Guid>(type: "uuid", nullable: false),
                    practitioner_role_assignment_id = table.Column<Guid>(type: "uuid", nullable: true),
                    practice_id = table.Column<Guid>(type: "uuid", nullable: true),
                    hospital_id = table.Column<Guid>(type: "uuid", nullable: true),
                    diagnostic_unit_id = table.Column<Guid>(type: "uuid", nullable: true),
                    pharmacy_id = table.Column<Guid>(type: "uuid", nullable: true),
                    participation_level_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    contract_reference = table.Column<string>(type: "text", nullable: true),
                    effective_from = table.Column<DateOnly>(type: "date", nullable: true),
                    effective_to = table.Column<DateOnly>(type: "date", nullable: true),
                    verification_status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_network_provider_memberships", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "note_release_events",
                schema: "chart",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    clinical_note_version_id = table.Column<Guid>(type: "uuid", nullable: false),
                    action_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    patient_profile_id = table.Column<Guid>(type: "uuid", nullable: true),
                    resulting_visibility_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    policy_version = table.Column<string>(type: "text", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    recorded_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_note_release_events", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "notification_deliveries",
                schema: "messaging",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    notification_request_id = table.Column<Guid>(type: "uuid", nullable: false),
                    provider_id = table.Column<Guid>(type: "uuid", nullable: false),
                    channel_id = table.Column<Guid>(type: "uuid", nullable: false),
                    attempt_number = table.Column<int>(type: "integer", nullable: false),
                    provider_message_ref = table.Column<string>(type: "text", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    error_code = table.Column<string>(type: "text", nullable: true),
                    error_text = table.Column<string>(type: "text", nullable: true),
                    cost_amount = table.Column<decimal>(type: "numeric", nullable: true),
                    currency_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    sent_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_notification_deliveries", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "notification_requests",
                schema: "messaging",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recipient_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    recipient_address = table.Column<string>(type: "text", nullable: true),
                    channel_id = table.Column<Guid>(type: "uuid", nullable: false),
                    template_id = table.Column<Guid>(type: "uuid", nullable: true),
                    domain_event_id = table.Column<Guid>(type: "uuid", nullable: true),
                    payload_json = table.Column<string>(type: "jsonb", nullable: true),
                    debounce_key = table.Column<string>(type: "text", nullable: true),
                    priority = table.Column<int>(type: "integer", nullable: false),
                    category_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    related_resource_type = table.Column<string>(type: "text", nullable: true),
                    related_resource_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    scheduled_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    consent_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_notification_requests", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "notifications",
                schema: "clinical_ext",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    recipient_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    channel_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    category_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    template_code = table.Column<string>(type: "text", nullable: true),
                    subject = table.Column<string>(type: "text", nullable: true),
                    body_text = table.Column<string>(type: "text", nullable: true),
                    payload_json = table.Column<string>(type: "jsonb", nullable: true),
                    related_resource_type = table.Column<string>(type: "text", nullable: true),
                    related_resource_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    scheduled_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    sent_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    read_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_notifications", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "observation_components",
                schema: "clinical",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    observation_id = table.Column<Guid>(type: "uuid", nullable: false),
                    code_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    value_decimal = table.Column<decimal>(type: "numeric", nullable: true),
                    unit_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    value_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    interpretation_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_observation_components", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "observation_specimens",
                schema: "diagnostics",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    observation_id = table.Column<Guid>(type: "uuid", nullable: false),
                    specimen_id = table.Column<Guid>(type: "uuid", nullable: false),
                    relationship_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_observation_specimens", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "observations",
                schema: "clinical",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    patient_profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    encounter_id = table.Column<Guid>(type: "uuid", nullable: true),
                    category_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    code_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    value_type_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    value_decimal = table.Column<decimal>(type: "numeric", nullable: true),
                    unit_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    value_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    value_text = table.Column<string>(type: "text", nullable: true),
                    interpretation_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    method_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    effective_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    recorded_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    source_device_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_observations", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "order_set_items",
                schema: "clinical_ext",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    order_set_id = table.Column<Guid>(type: "uuid", nullable: false),
                    item_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    code_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    default_dose_text = table.Column<string>(type: "text", nullable: true),
                    default_route_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    default_frequency_text = table.Column<string>(type: "text", nullable: true),
                    is_selected_default = table.Column<bool>(type: "boolean", nullable: true),
                    ordinal = table.Column<int>(type: "integer", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_order_set_items", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "order_sets",
                schema: "clinical_ext",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    specialty_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    code = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    condition_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    version = table.Column<int>(type: "integer", nullable: false),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_order_sets", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "order_sets_history",
                schema: "audit",
                columns: table => new
                {
                    history_id = table.Column<Guid>(type: "uuid", nullable: false),
                    order_set_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_no = table.Column<int>(type: "integer", nullable: false),
                    operation_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    data_snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    changed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    change_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_order_sets_history", x => x.history_id);
                });

            migrationBuilder.CreateTable(
                name: "organization_affiliations",
                schema: "organization_extensions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    primary_tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    participating_tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    affiliation_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    host_practice_site_id = table.Column<Guid>(type: "uuid", nullable: true),
                    healthcare_service_id = table.Column<Guid>(type: "uuid", nullable: true),
                    contract_reference = table.Column<string>(type: "text", nullable: true),
                    data_use_agreement_id = table.Column<Guid>(type: "uuid", nullable: true),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_organization_affiliations", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "organization_affiliations_history",
                schema: "audit",
                columns: table => new
                {
                    history_id = table.Column<Guid>(type: "uuid", nullable: false),
                    organization_affiliation_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_no = table.Column<int>(type: "integer", nullable: false),
                    operation_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    data_snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    changed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    change_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_organization_affiliations_history", x => x.history_id);
                });

            migrationBuilder.CreateTable(
                name: "organization_data_boundaries",
                schema: "organization_extensions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    boundary_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    data_controller_tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    data_processor_tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    jurisdiction_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    residency_region_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    allowed_purpose_value_set_id = table.Column<Guid>(type: "uuid", nullable: true),
                    isolation_schema_name = table.Column<string>(type: "text", nullable: true),
                    isolation_policy_version = table.Column<string>(type: "text", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    effective_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    effective_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_organization_data_boundaries", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "organization_user_assignments",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_membership_id = table.Column<Guid>(type: "uuid", nullable: false),
                    practice_id = table.Column<Guid>(type: "uuid", nullable: true),
                    practice_site_id = table.Column<Guid>(type: "uuid", nullable: true),
                    clinical_unit_id = table.Column<Guid>(type: "uuid", nullable: true),
                    care_space_id = table.Column<Guid>(type: "uuid", nullable: true),
                    diagnostic_unit_id = table.Column<Guid>(type: "uuid", nullable: true),
                    pharmacy_id = table.Column<Guid>(type: "uuid", nullable: true),
                    assignment_role_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    access_scope_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    supervisor_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_organization_user_assignments", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "outbound_messages",
                schema: "integrations",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    connection_id = table.Column<Guid>(type: "uuid", nullable: false),
                    endpoint_id = table.Column<Guid>(type: "uuid", nullable: true),
                    correlation_id = table.Column<string>(type: "text", nullable: false),
                    idempotency_key = table.Column<string>(type: "text", nullable: true),
                    request_payload_json = table.Column<string>(type: "jsonb", nullable: false),
                    headers_json = table.Column<string>(type: "jsonb", nullable: true),
                    payload_version = table.Column<int>(type: "integer", nullable: false),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    scheduled_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    sent_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    source_resource_type = table.Column<string>(type: "text", nullable: true),
                    source_resource_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_outbound_messages", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "outbound_messages_history",
                schema: "audit",
                columns: table => new
                {
                    history_id = table.Column<Guid>(type: "uuid", nullable: false),
                    outbound_message_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_no = table.Column<int>(type: "integer", nullable: false),
                    operation_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    data_snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    changed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    change_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_outbound_messages_history", x => x.history_id);
                });

            migrationBuilder.CreateTable(
                name: "outbox_messages",
                schema: "messaging",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    domain_event_id = table.Column<Guid>(type: "uuid", nullable: false),
                    aggregate_type = table.Column<string>(type: "text", nullable: false),
                    aggregate_id = table.Column<Guid>(type: "uuid", nullable: false),
                    idempotency_key = table.Column<string>(type: "text", nullable: false),
                    payload_json = table.Column<string>(type: "jsonb", nullable: false),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    available_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    published_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    attempts = table.Column<int>(type: "integer", nullable: false),
                    max_attempts = table.Column<int>(type: "integer", nullable: false),
                    locked_by = table.Column<string>(type: "text", nullable: true),
                    lock_expires_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    last_error_text = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_outbox_messages", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "partner_relationships",
                schema: "ads",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    business_manager_id = table.Column<Guid>(type: "uuid", nullable: false),
                    partner_id = table.Column<Guid>(type: "uuid", nullable: false),
                    relationship_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    permissions_json = table.Column<string>(type: "jsonb", nullable: true),
                    shared_asset_scope_json = table.Column<string>(type: "jsonb", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_partner_relationships", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "patient_content_access_log",
                schema: "audit",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    patient_profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    resource_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    resource_id = table.Column<Guid>(type: "uuid", nullable: false),
                    resource_version_id = table.Column<Guid>(type: "uuid", nullable: true),
                    action_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    purpose_of_use_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    decision_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    policy_version = table.Column<string>(type: "text", nullable: true),
                    request_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    recorded_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_patient_content_access_log", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "patient_coverages",
                schema: "insurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    patient_profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    insurance_plan_id = table.Column<Guid>(type: "uuid", nullable: false),
                    insurance_broker_id = table.Column<Guid>(type: "uuid", nullable: true),
                    employer_group_id = table.Column<Guid>(type: "uuid", nullable: true),
                    member_identifier = table.Column<string>(type: "text", nullable: false),
                    policy_identifier = table.Column<string>(type: "text", nullable: true),
                    coverage_order = table.Column<int>(type: "integer", nullable: true),
                    relationship_to_subscriber_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    effective_from = table.Column<DateOnly>(type: "date", nullable: true),
                    effective_to = table.Column<DateOnly>(type: "date", nullable: true),
                    verification_status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_patient_coverages", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "patient_explanations_of_benefit",
                schema: "insurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    insurance_claim_id = table.Column<Guid>(type: "uuid", nullable: false),
                    claim_adjudication_version_id = table.Column<Guid>(type: "uuid", nullable: false),
                    patient_profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    document_record_id = table.Column<Guid>(type: "uuid", nullable: true),
                    published_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_patient_explanations_of_benefit", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "patient_identity_links",
                schema: "profiles",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    patient_profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    source_tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    source_patient_identifier = table.Column<string>(type: "text", nullable: false),
                    source_system_uri = table.Column<string>(type: "text", nullable: true),
                    link_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    confidence_score = table.Column<decimal>(type: "numeric", nullable: false),
                    verification_status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    verified_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    verified_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_patient_identity_links", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "patient_identity_links_history",
                schema: "audit",
                columns: table => new
                {
                    history_id = table.Column<Guid>(type: "uuid", nullable: false),
                    patient_identity_link_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_no = table.Column<int>(type: "integer", nullable: false),
                    operation_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    data_snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    changed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    change_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_patient_identity_links_history", x => x.history_id);
                });

            migrationBuilder.CreateTable(
                name: "patient_merge_events",
                schema: "profiles",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    surviving_patient_profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    merged_patient_profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    reason_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    decision_status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    approved_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    reversal_of_event_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    recorded_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_patient_merge_events", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "patient_portal_proxies",
                schema: "profiles",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    patient_profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    proxy_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    related_person_id = table.Column<Guid>(type: "uuid", nullable: true),
                    scope_value_set_id = table.Column<Guid>(type: "uuid", nullable: false),
                    legal_basis_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_patient_portal_proxies", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "patient_profiles",
                schema: "profiles",
                columns: table => new
                {
                    profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    patient_code = table.Column<string>(type: "text", nullable: false),
                    master_patient_index_code = table.Column<string>(type: "text", nullable: true),
                    birth_date = table.Column<DateOnly>(type: "date", nullable: true),
                    administrative_gender_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    sex_at_birth_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    gender_identity_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    abo_group_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    rh_factor_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    vital_status_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    deceased_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    insurance_status_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    nationality_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    clinical_language_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    record_linkage_status_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_patient_profiles", x => x.profile_id);
                });

            migrationBuilder.CreateTable(
                name: "patient_profiles_history",
                schema: "audit",
                columns: table => new
                {
                    history_id = table.Column<Guid>(type: "uuid", nullable: false),
                    patient_profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_no = table.Column<int>(type: "integer", nullable: false),
                    operation_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    data_snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    changed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    change_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_patient_profiles_history", x => x.history_id);
                });

            migrationBuilder.CreateTable(
                name: "patient_statements",
                schema: "billing",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    practice_id = table.Column<Guid>(type: "uuid", nullable: false),
                    patient_profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    period_start = table.Column<DateOnly>(type: "date", nullable: false),
                    period_end = table.Column<DateOnly>(type: "date", nullable: false),
                    opening_balance = table.Column<decimal>(type: "numeric", nullable: true),
                    charges = table.Column<decimal>(type: "numeric", nullable: true),
                    payments = table.Column<decimal>(type: "numeric", nullable: true),
                    closing_balance = table.Column<decimal>(type: "numeric", nullable: true),
                    generated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_patient_statements", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "payment_disputes",
                schema: "payments",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    payment_transaction_id = table.Column<Guid>(type: "uuid", nullable: false),
                    dispute_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    reason_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    amount = table.Column<decimal>(type: "numeric", nullable: false),
                    currency_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    evidence_file_id = table.Column<Guid>(type: "uuid", nullable: true),
                    gateway_dispute_ref = table.Column<string>(type: "text", nullable: true),
                    due_by = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    resolved_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_payment_disputes", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "payment_gateways",
                schema: "payments",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    gateway_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    capabilities_json = table.Column<string>(type: "jsonb", nullable: true),
                    supported_currencies_json = table.Column<string>(type: "jsonb", nullable: true),
                    external_provider_id = table.Column<Guid>(type: "uuid", nullable: true),
                    state_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_payment_gateways", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "payment_intents",
                schema: "payments",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    practice_id = table.Column<Guid>(type: "uuid", nullable: true),
                    gateway_id = table.Column<Guid>(type: "uuid", nullable: false),
                    gateway_connection_id = table.Column<Guid>(type: "uuid", nullable: true),
                    payment_method_id = table.Column<Guid>(type: "uuid", nullable: true),
                    purpose_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    invoice_id = table.Column<Guid>(type: "uuid", nullable: true),
                    source_ref_type = table.Column<string>(type: "text", nullable: true),
                    source_ref_id = table.Column<Guid>(type: "uuid", nullable: true),
                    amount = table.Column<decimal>(type: "numeric", nullable: false),
                    currency_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    idempotency_key = table.Column<string>(type: "text", nullable: false),
                    gateway_intent_ref = table.Column<string>(type: "text", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    client_secret_ref = table.Column<string>(type: "text", nullable: true),
                    expires_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_payment_intents", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "payment_intents_history",
                schema: "audit",
                columns: table => new
                {
                    history_id = table.Column<Guid>(type: "uuid", nullable: false),
                    payment_intent_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_no = table.Column<int>(type: "integer", nullable: false),
                    operation_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    data_snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    changed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    change_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_payment_intents_history", x => x.history_id);
                });

            migrationBuilder.CreateTable(
                name: "payment_methods",
                schema: "payments",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    owner_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    owner_ref_id = table.Column<Guid>(type: "uuid", nullable: false),
                    gateway_id = table.Column<Guid>(type: "uuid", nullable: false),
                    method_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    gateway_token = table.Column<string>(type: "text", nullable: false),
                    brand = table.Column<string>(type: "text", nullable: true),
                    last_four = table.Column<string>(type: "text", nullable: true),
                    expiry_month = table.Column<int>(type: "integer", nullable: true),
                    expiry_year = table.Column<int>(type: "integer", nullable: true),
                    holder_name = table.Column<string>(type: "text", nullable: true),
                    is_default = table.Column<bool>(type: "boolean", nullable: true),
                    billing_address_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_payment_methods", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "payment_methods_history",
                schema: "audit",
                columns: table => new
                {
                    history_id = table.Column<Guid>(type: "uuid", nullable: false),
                    payment_method_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_no = table.Column<int>(type: "integer", nullable: false),
                    operation_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    data_snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    changed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    change_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_payment_methods_history", x => x.history_id);
                });

            migrationBuilder.CreateTable(
                name: "payment_transactions",
                schema: "payments",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    payment_intent_id = table.Column<Guid>(type: "uuid", nullable: false),
                    gateway_id = table.Column<Guid>(type: "uuid", nullable: false),
                    transaction_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    gateway_transaction_ref = table.Column<string>(type: "text", nullable: true),
                    amount = table.Column<decimal>(type: "numeric", nullable: false),
                    currency_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    fee_amount = table.Column<decimal>(type: "numeric", nullable: true),
                    net_amount = table.Column<decimal>(type: "numeric", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    authorization_code = table.Column<string>(type: "text", nullable: true),
                    processed_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    failure_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    journal_transaction_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_payment_transactions", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "payment_transactions_history",
                schema: "audit",
                columns: table => new
                {
                    history_id = table.Column<Guid>(type: "uuid", nullable: false),
                    payment_transaction_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_no = table.Column<int>(type: "integer", nullable: false),
                    operation_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    data_snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    changed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    change_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_payment_transactions_history", x => x.history_id);
                });

            migrationBuilder.CreateTable(
                name: "payment_webhook_events",
                schema: "payments",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    gateway_id = table.Column<Guid>(type: "uuid", nullable: false),
                    gateway_connection_id = table.Column<Guid>(type: "uuid", nullable: true),
                    event_type = table.Column<string>(type: "text", nullable: false),
                    gateway_event_ref = table.Column<string>(type: "text", nullable: true),
                    payload_json = table.Column<string>(type: "jsonb", nullable: false),
                    signature = table.Column<string>(type: "text", nullable: true),
                    is_verified = table.Column<bool>(type: "boolean", nullable: true),
                    processed = table.Column<bool>(type: "boolean", nullable: true),
                    related_intent_id = table.Column<Guid>(type: "uuid", nullable: true),
                    received_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    recorded_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_payment_webhook_events", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "payments_made",
                schema: "billing",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    practice_id = table.Column<Guid>(type: "uuid", nullable: false),
                    bill_id = table.Column<Guid>(type: "uuid", nullable: true),
                    vendor_id = table.Column<Guid>(type: "uuid", nullable: true),
                    amount = table.Column<decimal>(type: "numeric", nullable: false),
                    method_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    paid_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    transaction_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_payments_made", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "payments_received",
                schema: "billing",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    practice_id = table.Column<Guid>(type: "uuid", nullable: false),
                    invoice_id = table.Column<Guid>(type: "uuid", nullable: true),
                    patient_profile_id = table.Column<Guid>(type: "uuid", nullable: true),
                    amount = table.Column<decimal>(type: "numeric", nullable: false),
                    method_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    received_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    reference = table.Column<string>(type: "text", nullable: true),
                    transaction_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_payments_received", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "payout_items",
                schema: "payments",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    payout_id = table.Column<Guid>(type: "uuid", nullable: false),
                    source_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    source_ref_id = table.Column<Guid>(type: "uuid", nullable: false),
                    amount = table.Column<decimal>(type: "numeric", nullable: false),
                    commission_amount = table.Column<decimal>(type: "numeric", nullable: true),
                    description = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_payout_items", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "payouts",
                schema: "payments",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    practice_id = table.Column<Guid>(type: "uuid", nullable: true),
                    payee_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    payee_ref_id = table.Column<Guid>(type: "uuid", nullable: false),
                    gateway_id = table.Column<Guid>(type: "uuid", nullable: false),
                    amount = table.Column<decimal>(type: "numeric", nullable: false),
                    currency_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    period_start = table.Column<DateOnly>(type: "date", nullable: false),
                    period_end = table.Column<DateOnly>(type: "date", nullable: false),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    scheduled_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    executed_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    destination_ref = table.Column<string>(type: "text", nullable: true),
                    gateway_payout_ref = table.Column<string>(type: "text", nullable: true),
                    journal_transaction_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_payouts", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "payouts_history",
                schema: "audit",
                columns: table => new
                {
                    history_id = table.Column<Guid>(type: "uuid", nullable: false),
                    payout_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_no = table.Column<int>(type: "integer", nullable: false),
                    operation_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    data_snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    changed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    change_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_payouts_history", x => x.history_id);
                });

            migrationBuilder.CreateTable(
                name: "performance_reviews",
                schema: "erp",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    employee_id = table.Column<Guid>(type: "uuid", nullable: false),
                    reviewer_employee_id = table.Column<Guid>(type: "uuid", nullable: true),
                    period_start = table.Column<DateOnly>(type: "date", nullable: false),
                    period_end = table.Column<DateOnly>(type: "date", nullable: false),
                    rating_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    score = table.Column<decimal>(type: "numeric", nullable: true),
                    summary_text = table.Column<string>(type: "text", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_performance_reviews", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "permission_categories",
                schema: "authz",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    ordinal = table.Column<int>(type: "integer", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_permission_categories", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "permissions",
                schema: "authz",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "text", nullable: false),
                    category_id = table.Column<Guid>(type: "uuid", nullable: true),
                    name = table.Column<string>(type: "text", nullable: false),
                    resource = table.Column<string>(type: "text", nullable: false),
                    action_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    default_scope_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    is_field_level = table.Column<bool>(type: "boolean", nullable: true),
                    is_dangerous = table.Column<bool>(type: "boolean", nullable: true),
                    state_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_permissions", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "pharmacies",
                schema: "pharmacy",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "text", nullable: false),
                    legal_name = table.Column<string>(type: "text", nullable: false),
                    trade_name = table.Column<string>(type: "text", nullable: true),
                    pharmacy_type_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    ownership_type_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    public_profile_id = table.Column<Guid>(type: "uuid", nullable: true),
                    default_currency_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    verification_status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_pharmacies", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "pharmacy_external_product_mappings",
                schema: "pharmacy",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    pharmacy_integration_connection_id = table.Column<Guid>(type: "uuid", nullable: false),
                    pharmacy_product_id = table.Column<Guid>(type: "uuid", nullable: false),
                    external_product_code = table.Column<string>(type: "text", nullable: false),
                    external_unit_code = table.Column<string>(type: "text", nullable: true),
                    mapping_version = table.Column<string>(type: "text", nullable: true),
                    verification_status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_pharmacy_external_product_mappings", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "pharmacy_goods_receipt_lines",
                schema: "pharmacy",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    pharmacy_goods_receipt_id = table.Column<Guid>(type: "uuid", nullable: false),
                    pharmacy_purchase_order_line_id = table.Column<Guid>(type: "uuid", nullable: false),
                    pharmacy_product_id = table.Column<Guid>(type: "uuid", nullable: false),
                    inventory_lot_id = table.Column<Guid>(type: "uuid", nullable: true),
                    inventory_location_id = table.Column<Guid>(type: "uuid", nullable: true),
                    received_quantity = table.Column<decimal>(type: "numeric", nullable: false),
                    accepted_quantity = table.Column<decimal>(type: "numeric", nullable: true),
                    rejected_quantity = table.Column<decimal>(type: "numeric", nullable: true),
                    unit_cost_amount = table.Column<decimal>(type: "numeric", nullable: true),
                    ledger_entry_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_pharmacy_goods_receipt_lines", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "pharmacy_goods_receipts",
                schema: "pharmacy",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    pharmacy_purchase_order_id = table.Column<Guid>(type: "uuid", nullable: false),
                    pharmacy_site_id = table.Column<Guid>(type: "uuid", nullable: false),
                    receipt_number = table.Column<string>(type: "text", nullable: false),
                    received_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    supplier_delivery_reference = table.Column<string>(type: "text", nullable: true),
                    source_document_file_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    idempotency_key = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_pharmacy_goods_receipts", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "pharmacy_integration_connections",
                schema: "pharmacy",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    pharmacy_id = table.Column<Guid>(type: "uuid", nullable: false),
                    pharmacy_site_id = table.Column<Guid>(type: "uuid", nullable: true),
                    connection_id = table.Column<Guid>(type: "uuid", nullable: false),
                    integration_mode_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    inventory_authority_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    supports_stock_query = table.Column<bool>(type: "boolean", nullable: true),
                    supports_price_query = table.Column<bool>(type: "boolean", nullable: true),
                    supports_reservation = table.Column<bool>(type: "boolean", nullable: true),
                    supports_dispense_confirmation = table.Column<bool>(type: "boolean", nullable: true),
                    manual_fallback_allowed = table.Column<bool>(type: "boolean", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_pharmacy_integration_connections", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "pharmacy_inventory_access_log",
                schema: "audit",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    pharmacy_id = table.Column<Guid>(type: "uuid", nullable: false),
                    actor_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    action_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    target_type_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    target_id = table.Column<Guid>(type: "uuid", nullable: true),
                    purpose_of_use_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    outcome_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    occurred_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    correlation_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_pharmacy_inventory_access_log", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "pharmacy_inventory_sync_batches",
                schema: "pharmacy",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    pharmacy_integration_connection_id = table.Column<Guid>(type: "uuid", nullable: false),
                    direction_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    source_batch_identifier = table.Column<string>(type: "text", nullable: false),
                    sync_cursor_before = table.Column<string>(type: "text", nullable: true),
                    sync_cursor_after = table.Column<string>(type: "text", nullable: true),
                    received_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    completed_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    item_count = table.Column<int>(type: "integer", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_pharmacy_inventory_sync_batches", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "pharmacy_inventory_sync_items",
                schema: "pharmacy",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    pharmacy_inventory_sync_batch_id = table.Column<Guid>(type: "uuid", nullable: false),
                    pharmacy_product_id = table.Column<Guid>(type: "uuid", nullable: true),
                    external_product_code = table.Column<string>(type: "text", nullable: true),
                    external_location_code = table.Column<string>(type: "text", nullable: true),
                    external_lot_number = table.Column<string>(type: "text", nullable: true),
                    external_quantity = table.Column<decimal>(type: "numeric", nullable: true),
                    normalized_quantity = table.Column<decimal>(type: "numeric", nullable: true),
                    idempotency_key = table.Column<string>(type: "text", nullable: true),
                    reconciliation_status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    error_code = table.Column<string>(type: "text", nullable: true),
                    error_detail = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_pharmacy_inventory_sync_items", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "pharmacy_licenses",
                schema: "pharmacy",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    pharmacy_id = table.Column<Guid>(type: "uuid", nullable: false),
                    pharmacy_site_id = table.Column<Guid>(type: "uuid", nullable: true),
                    license_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    license_number = table.Column<string>(type: "text", nullable: false),
                    issuing_authority_tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    jurisdiction_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    valid_from = table.Column<DateOnly>(type: "date", nullable: true),
                    valid_to = table.Column<DateOnly>(type: "date", nullable: true),
                    evidence_file_id = table.Column<Guid>(type: "uuid", nullable: true),
                    verification_status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_pharmacy_licenses", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "pharmacy_price_lists",
                schema: "pharmacy",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    pharmacy_id = table.Column<Guid>(type: "uuid", nullable: false),
                    pharmacy_site_id = table.Column<Guid>(type: "uuid", nullable: true),
                    code = table.Column<string>(type: "text", nullable: false),
                    price_list_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    insurer_tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    currency_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    public_visibility = table.Column<bool>(type: "boolean", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_pharmacy_price_lists", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "pharmacy_product_identifiers",
                schema: "pharmacy",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    pharmacy_product_id = table.Column<Guid>(type: "uuid", nullable: false),
                    identifier_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    identifier_value = table.Column<string>(type: "text", nullable: false),
                    assigning_authority_tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    jurisdiction_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    valid_from = table.Column<DateOnly>(type: "date", nullable: true),
                    valid_to = table.Column<DateOnly>(type: "date", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_pharmacy_product_identifiers", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "pharmacy_product_prices",
                schema: "pharmacy",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    pharmacy_price_list_id = table.Column<Guid>(type: "uuid", nullable: false),
                    pharmacy_product_id = table.Column<Guid>(type: "uuid", nullable: false),
                    version_number = table.Column<int>(type: "integer", nullable: false),
                    unit_amount = table.Column<decimal>(type: "numeric", nullable: false),
                    tax_amount = table.Column<decimal>(type: "numeric", nullable: true),
                    patient_amount = table.Column<decimal>(type: "numeric", nullable: true),
                    insurer_amount = table.Column<decimal>(type: "numeric", nullable: true),
                    minimum_quantity = table.Column<decimal>(type: "numeric", nullable: true),
                    effective_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    effective_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    recorded_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_pharmacy_product_prices", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "pharmacy_product_prices_history",
                schema: "audit",
                columns: table => new
                {
                    history_id = table.Column<Guid>(type: "uuid", nullable: false),
                    pharmacy_product_price_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_no = table.Column<int>(type: "integer", nullable: false),
                    operation_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    data_snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    changed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    change_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_pharmacy_product_prices_history", x => x.history_id);
                });

            migrationBuilder.CreateTable(
                name: "pharmacy_products",
                schema: "pharmacy",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    pharmacy_id = table.Column<Guid>(type: "uuid", nullable: false),
                    product_code = table.Column<string>(type: "text", nullable: false),
                    medication_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    inventory_item_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    manufacturer_tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    brand_name = table.Column<string>(type: "text", nullable: true),
                    generic_name = table.Column<string>(type: "text", nullable: true),
                    strength_text = table.Column<string>(type: "text", nullable: true),
                    dosage_form_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    package_size_text = table.Column<string>(type: "text", nullable: true),
                    requires_prescription = table.Column<bool>(type: "boolean", nullable: true),
                    cold_chain_required = table.Column<bool>(type: "boolean", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_pharmacy_products", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "pharmacy_purchase_order_lines",
                schema: "pharmacy",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    pharmacy_purchase_order_id = table.Column<Guid>(type: "uuid", nullable: false),
                    pharmacy_product_id = table.Column<Guid>(type: "uuid", nullable: false),
                    ordered_quantity = table.Column<decimal>(type: "numeric", nullable: false),
                    received_quantity = table.Column<decimal>(type: "numeric", nullable: true),
                    unit_cost_amount = table.Column<decimal>(type: "numeric", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_pharmacy_purchase_order_lines", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "pharmacy_purchase_orders",
                schema: "pharmacy",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    pharmacy_id = table.Column<Guid>(type: "uuid", nullable: false),
                    pharmacy_site_id = table.Column<Guid>(type: "uuid", nullable: false),
                    pharmacy_supplier_id = table.Column<Guid>(type: "uuid", nullable: false),
                    purchase_order_number = table.Column<string>(type: "text", nullable: false),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    ordered_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    expected_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    currency_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    idempotency_key = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_pharmacy_purchase_orders", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "pharmacy_sites",
                schema: "pharmacy",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    pharmacy_id = table.Column<Guid>(type: "uuid", nullable: false),
                    practice_site_id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    pharmacy_site_type_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    dispensing_mode_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    controlled_substance_capability_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    home_delivery_available = table.Column<bool>(type: "boolean", nullable: true),
                    pickup_available = table.Column<bool>(type: "boolean", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_pharmacy_sites", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "pharmacy_suppliers",
                schema: "pharmacy",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    pharmacy_id = table.Column<Guid>(type: "uuid", nullable: false),
                    supplier_tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    supplier_code = table.Column<string>(type: "text", nullable: true),
                    payment_terms_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_pharmacy_suppliers", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "physical_exam_findings",
                schema: "chart",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    clinical_note_version_id = table.Column<Guid>(type: "uuid", nullable: false),
                    body_system_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    finding_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    is_normal = table.Column<bool>(type: "boolean", nullable: true),
                    finding_text = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_physical_exam_findings", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "pixel_events",
                schema: "ads",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    pixel_id = table.Column<Guid>(type: "uuid", nullable: false),
                    event_name = table.Column<string>(type: "text", nullable: false),
                    event_source_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    event_source_url = table.Column<string>(type: "text", nullable: true),
                    action_source_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    user_data_hash_json = table.Column<string>(type: "jsonb", nullable: true),
                    custom_data_json = table.Column<string>(type: "jsonb", nullable: true),
                    value_amount = table.Column<decimal>(type: "numeric", nullable: true),
                    currency_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    event_id = table.Column<string>(type: "text", nullable: true),
                    dedupe_key = table.Column<string>(type: "text", nullable: true),
                    occurred_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    recorded_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_pixel_events", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "portal_surfaces",
                schema: "read_models",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    portal_code = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    portal_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    audience_role_value_set_id = table.Column<Guid>(type: "uuid", nullable: true),
                    tenant_scoped = table.Column<bool>(type: "boolean", nullable: true),
                    patient_scoped = table.Column<bool>(type: "boolean", nullable: true),
                    description = table.Column<string>(type: "text", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_portal_surfaces", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "portal_view_bindings",
                schema: "read_models",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    portal_surface_id = table.Column<Guid>(type: "uuid", nullable: false),
                    read_model_definition_id = table.Column<Guid>(type: "uuid", nullable: false),
                    page_code = table.Column<string>(type: "text", nullable: false),
                    required_permission_id = table.Column<Guid>(type: "uuid", nullable: true),
                    purpose_of_use_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    field_mask_policy_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_portal_view_bindings", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "positions",
                schema: "erp",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "text", nullable: false),
                    title = table.Column<string>(type: "text", nullable: false),
                    department_id = table.Column<Guid>(type: "uuid", nullable: true),
                    job_family_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    grade_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    is_managerial = table.Column<bool>(type: "boolean", nullable: true),
                    headcount_budget = table.Column<int>(type: "integer", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_positions", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "positions_history",
                schema: "audit",
                columns: table => new
                {
                    history_id = table.Column<Guid>(type: "uuid", nullable: false),
                    position_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_no = table.Column<int>(type: "integer", nullable: false),
                    operation_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    data_snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    changed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    change_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_positions_history", x => x.history_id);
                });

            migrationBuilder.CreateTable(
                name: "post_comments",
                schema: "community",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    post_id = table.Column<Guid>(type: "uuid", nullable: false),
                    parent_comment_id = table.Column<Guid>(type: "uuid", nullable: true),
                    author_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    author_public_profile_id = table.Column<Guid>(type: "uuid", nullable: true),
                    body_text = table.Column<string>(type: "text", nullable: false),
                    moderation_status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    edited_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_post_comments", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "post_media",
                schema: "community",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    post_id = table.Column<Guid>(type: "uuid", nullable: false),
                    file_id = table.Column<Guid>(type: "uuid", nullable: false),
                    media_role_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    alt_text = table.Column<string>(type: "text", nullable: true),
                    ordinal = table.Column<int>(type: "integer", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_post_media", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "post_reactions",
                schema: "community",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    post_id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    reaction_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_post_reactions", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "practice_accreditations",
                schema: "practice",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    practice_id = table.Column<Guid>(type: "uuid", nullable: false),
                    practice_site_id = table.Column<Guid>(type: "uuid", nullable: true),
                    accreditation_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    accreditation_number = table.Column<string>(type: "text", nullable: true),
                    issuer_tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    issuer_name = table.Column<string>(type: "text", nullable: true),
                    valid_from = table.Column<DateOnly>(type: "date", nullable: true),
                    valid_to = table.Column<DateOnly>(type: "date", nullable: true),
                    evidence_file_id = table.Column<Guid>(type: "uuid", nullable: true),
                    verification_status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_practice_accreditations", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "practice_settings",
                schema: "practice",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    practice_id = table.Column<Guid>(type: "uuid", nullable: false),
                    setting_key = table.Column<string>(type: "text", nullable: false),
                    value_json = table.Column<string>(type: "jsonb", nullable: false),
                    category_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_practice_settings", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "practice_sites",
                schema: "practice",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    practice_id = table.Column<Guid>(type: "uuid", nullable: false),
                    branch_id = table.Column<Guid>(type: "uuid", nullable: true),
                    code = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    site_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    physical_type_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    operational_status_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    time_zone = table.Column<string>(type: "text", nullable: true),
                    address_id = table.Column<Guid>(type: "uuid", nullable: true),
                    managing_tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_practice_sites", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "practice_sites_history",
                schema: "audit",
                columns: table => new
                {
                    history_id = table.Column<Guid>(type: "uuid", nullable: false),
                    practice_site_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_no = table.Column<int>(type: "integer", nullable: false),
                    operation_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    data_snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    changed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    change_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_practice_sites_history", x => x.history_id);
                });

            migrationBuilder.CreateTable(
                name: "practices",
                schema: "practice",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    admin_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    currency_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    time_zone = table.Column<string>(type: "text", nullable: true),
                    settings_json = table.Column<string>(type: "jsonb", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_practices", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "practices_history",
                schema: "audit",
                columns: table => new
                {
                    history_id = table.Column<Guid>(type: "uuid", nullable: false),
                    practice_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_no = table.Column<int>(type: "integer", nullable: false),
                    operation_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    data_snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    changed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    change_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_practices_history", x => x.history_id);
                });

            migrationBuilder.CreateTable(
                name: "practitioner_delegate_assignments",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    practitioner_role_assignment_id = table.Column<Guid>(type: "uuid", nullable: false),
                    delegate_user_assignment_id = table.Column<Guid>(type: "uuid", nullable: false),
                    delegated_permission_set_id = table.Column<Guid>(type: "uuid", nullable: false),
                    delegate_role_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    patient_scope_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    appointment_scope_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    may_view_clinical_content = table.Column<bool>(type: "boolean", nullable: true),
                    may_edit_drafts = table.Column<bool>(type: "boolean", nullable: true),
                    may_sign_clinical_content = table.Column<bool>(type: "boolean", nullable: true),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_practitioner_delegate_assignments", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "practitioner_languages",
                schema: "profiles",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    practitioner_profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    language_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    proficiency_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    clinical_interpretation_allowed = table.Column<bool>(type: "boolean", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_practitioner_languages", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "practitioner_role_assignments",
                schema: "practice",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    practitioner_profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    practice_id = table.Column<Guid>(type: "uuid", nullable: false),
                    practice_site_id = table.Column<Guid>(type: "uuid", nullable: true),
                    clinical_unit_id = table.Column<Guid>(type: "uuid", nullable: true),
                    healthcare_service_id = table.Column<Guid>(type: "uuid", nullable: true),
                    role_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    specialty_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    supervisor_practitioner_profile_id = table.Column<Guid>(type: "uuid", nullable: true),
                    revenue_share_percent = table.Column<decimal>(type: "numeric", nullable: true),
                    is_primary = table.Column<bool>(type: "boolean", nullable: true),
                    valid_from = table.Column<DateOnly>(type: "date", nullable: true),
                    valid_to = table.Column<DateOnly>(type: "date", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_practitioner_role_assignments", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "practitioner_role_assignments_history",
                schema: "audit",
                columns: table => new
                {
                    history_id = table.Column<Guid>(type: "uuid", nullable: false),
                    practitioner_role_assignment_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_no = table.Column<int>(type: "integer", nullable: false),
                    operation_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    data_snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    changed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    change_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_practitioner_role_assignments_history", x => x.history_id);
                });

            migrationBuilder.CreateTable(
                name: "practitioner_schedules",
                schema: "clinical_ext",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    practitioner_profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    practice_id = table.Column<Guid>(type: "uuid", nullable: true),
                    care_space_id = table.Column<Guid>(type: "uuid", nullable: true),
                    day_of_week = table.Column<int>(type: "integer", nullable: true),
                    start_time = table.Column<TimeOnly>(type: "time", nullable: true),
                    end_time = table.Column<TimeOnly>(type: "time", nullable: true),
                    slot_minutes = table.Column<int>(type: "integer", nullable: true),
                    valid_from = table.Column<DateOnly>(type: "date", nullable: true),
                    valid_to = table.Column<DateOnly>(type: "date", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_practitioner_schedules", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "practitioner_specialties",
                schema: "profiles",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    practitioner_profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    specialty_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    supporting_credential_id = table.Column<Guid>(type: "uuid", nullable: true),
                    specialty_role_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    is_primary = table.Column<bool>(type: "boolean", nullable: true),
                    board_certified = table.Column<bool>(type: "boolean", nullable: true),
                    practice_scope_text = table.Column<string>(type: "text", nullable: true),
                    verification_status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateOnly>(type: "date", nullable: true),
                    valid_to = table.Column<DateOnly>(type: "date", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_practitioner_specialties", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "practitioner_support_assignments",
                schema: "practice",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    practitioner_role_assignment_id = table.Column<Guid>(type: "uuid", nullable: false),
                    support_profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    support_role_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    scope_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    valid_from = table.Column<DateOnly>(type: "date", nullable: true),
                    valid_to = table.Column<DateOnly>(type: "date", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_practitioner_support_assignments", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "prior_authorization_determinations",
                schema: "insurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    prior_authorization_request_id = table.Column<Guid>(type: "uuid", nullable: false),
                    prior_authorization_item_id = table.Column<Guid>(type: "uuid", nullable: true),
                    determination_version = table.Column<int>(type: "integer", nullable: false),
                    decision_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    approved_quantity = table.Column<decimal>(type: "numeric", nullable: true),
                    approved_amount = table.Column<decimal>(type: "numeric", nullable: true),
                    denial_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    valid_from = table.Column<DateOnly>(type: "date", nullable: true),
                    valid_to = table.Column<DateOnly>(type: "date", nullable: true),
                    supporting_file_id = table.Column<Guid>(type: "uuid", nullable: true),
                    decided_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    decided_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_prior_authorization_determinations", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "prior_authorization_items",
                schema: "insurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    prior_authorization_request_id = table.Column<Guid>(type: "uuid", nullable: false),
                    item_sequence = table.Column<int>(type: "integer", nullable: false),
                    service_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    diagnostic_study_offering_id = table.Column<Guid>(type: "uuid", nullable: true),
                    pharmacy_product_id = table.Column<Guid>(type: "uuid", nullable: true),
                    requested_quantity = table.Column<decimal>(type: "numeric", nullable: true),
                    requested_amount = table.Column<decimal>(type: "numeric", nullable: true),
                    currency_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_prior_authorization_items", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "prior_authorization_requests",
                schema: "insurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    patient_coverage_id = table.Column<Guid>(type: "uuid", nullable: false),
                    service_request_id = table.Column<Guid>(type: "uuid", nullable: true),
                    medication_request_id = table.Column<Guid>(type: "uuid", nullable: true),
                    requesting_provider_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    requesting_provider_entity_id = table.Column<Guid>(type: "uuid", nullable: false),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    priority_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    submitted_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    idempotency_key = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_prior_authorization_requests", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "procedures",
                schema: "clinical",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    patient_profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    encounter_id = table.Column<Guid>(type: "uuid", nullable: true),
                    code_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    performer_profile_id = table.Column<Guid>(type: "uuid", nullable: true),
                    performed_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    note_text = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_procedures", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "professional_credentials",
                schema: "profiles",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    practitioner_profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    credential_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    number = table.Column<string>(type: "text", nullable: false),
                    issuing_authority_tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    issuing_institution_text = table.Column<string>(type: "text", nullable: true),
                    issuing_country_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    issue_date = table.Column<DateOnly>(type: "date", nullable: true),
                    expiry_date = table.Column<DateOnly>(type: "date", nullable: true),
                    state_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    file_id = table.Column<Guid>(type: "uuid", nullable: true),
                    verification_source_uri = table.Column<string>(type: "text", nullable: true),
                    verified_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    verified_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_professional_credentials", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "professional_credentials_history",
                schema: "audit",
                columns: table => new
                {
                    history_id = table.Column<Guid>(type: "uuid", nullable: false),
                    professional_credential_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_no = table.Column<int>(type: "integer", nullable: false),
                    operation_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    data_snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    changed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    change_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_professional_credentials_history", x => x.history_id);
                });

            migrationBuilder.CreateTable(
                name: "profile_follows",
                schema: "community",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    follower_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    followed_public_profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_profile_follows", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "provider_attribute_mappings",
                schema: "auth_providers",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    provider_id = table.Column<Guid>(type: "uuid", nullable: false),
                    source_claim = table.Column<string>(type: "text", nullable: false),
                    target_attribute = table.Column<string>(type: "text", nullable: false),
                    is_identifier = table.Column<bool>(type: "boolean", nullable: true),
                    transform_json = table.Column<string>(type: "jsonb", nullable: true),
                    required = table.Column<bool>(type: "boolean", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_provider_attribute_mappings", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "provider_channel_configs",
                schema: "messaging",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    provider_id = table.Column<Guid>(type: "uuid", nullable: false),
                    channel_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    sender_identity = table.Column<string>(type: "text", nullable: true),
                    credential_id = table.Column<Guid>(type: "uuid", nullable: true),
                    config_json = table.Column<string>(type: "jsonb", nullable: true),
                    priority = table.Column<int>(type: "integer", nullable: true),
                    rate_limit_per_min = table.Column<int>(type: "integer", nullable: true),
                    state_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_provider_channel_configs", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "provider_channel_configs_history",
                schema: "audit",
                columns: table => new
                {
                    history_id = table.Column<Guid>(type: "uuid", nullable: false),
                    provider_channel_config_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_no = table.Column<int>(type: "integer", nullable: false),
                    operation_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    data_snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    changed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    change_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_provider_channel_configs_history", x => x.history_id);
                });

            migrationBuilder.CreateTable(
                name: "provider_connections",
                schema: "integrations",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    provider_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    environment_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    config_json = table.Column<string>(type: "jsonb", nullable: true),
                    credential_id = table.Column<Guid>(type: "uuid", nullable: true),
                    state_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_provider_connections", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "provider_connections_history",
                schema: "audit",
                columns: table => new
                {
                    history_id = table.Column<Guid>(type: "uuid", nullable: false),
                    provider_connection_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_no = table.Column<int>(type: "integer", nullable: false),
                    operation_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    data_snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    changed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    change_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_provider_connections_history", x => x.history_id);
                });

            migrationBuilder.CreateTable(
                name: "provider_credentials",
                schema: "integrations",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    connection_id = table.Column<Guid>(type: "uuid", nullable: false),
                    secret_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    secret_ref = table.Column<string>(type: "text", nullable: true),
                    encrypted = table.Column<bool>(type: "boolean", nullable: true),
                    rotated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    expires_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    state_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_provider_credentials", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "provider_networks",
                schema: "insurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    insurance_carrier_id = table.Column<Guid>(type: "uuid", nullable: false),
                    network_code = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    network_type_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    effective_from = table.Column<DateOnly>(type: "date", nullable: true),
                    effective_to = table.Column<DateOnly>(type: "date", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_provider_networks", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "provider_operator_profiles",
                schema: "profiles",
                columns: table => new
                {
                    profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    operator_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    role_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_provider_operator_profiles", x => x.profile_id);
                });

            migrationBuilder.CreateTable(
                name: "provider_protocol_configs",
                schema: "auth_providers",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    provider_id = table.Column<Guid>(type: "uuid", nullable: false),
                    environment_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    client_id = table.Column<string>(type: "text", nullable: true),
                    client_secret_ref = table.Column<string>(type: "text", nullable: true),
                    authorize_url = table.Column<string>(type: "text", nullable: true),
                    token_url = table.Column<string>(type: "text", nullable: true),
                    userinfo_url = table.Column<string>(type: "text", nullable: true),
                    jwks_uri = table.Column<string>(type: "text", nullable: true),
                    metadata_url = table.Column<string>(type: "text", nullable: true),
                    saml_entity_id = table.Column<string>(type: "text", nullable: true),
                    saml_acs_url = table.Column<string>(type: "text", nullable: true),
                    scopes = table.Column<string>(type: "text", nullable: true),
                    response_type = table.Column<string>(type: "text", nullable: true),
                    token_endpoint_auth_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    pkce_required = table.Column<bool>(type: "boolean", nullable: true),
                    extra_config_json = table.Column<string>(type: "jsonb", nullable: true),
                    state_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_provider_protocol_configs", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "provider_protocol_configs_history",
                schema: "audit",
                columns: table => new
                {
                    history_id = table.Column<Guid>(type: "uuid", nullable: false),
                    provider_protocol_config_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_no = table.Column<int>(type: "integer", nullable: false),
                    operation_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    data_snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    changed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    change_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_provider_protocol_configs_history", x => x.history_id);
                });

            migrationBuilder.CreateTable(
                name: "provider_signing_keys",
                schema: "auth_providers",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    provider_id = table.Column<Guid>(type: "uuid", nullable: false),
                    key_id = table.Column<string>(type: "text", nullable: false),
                    key_use_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    algorithm = table.Column<string>(type: "text", nullable: false),
                    public_key = table.Column<string>(type: "text", nullable: false),
                    certificate = table.Column<string>(type: "text", nullable: true),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    state_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_provider_signing_keys", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "provider_tenant_bindings",
                schema: "auth_providers",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    provider_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    is_enabled = table.Column<bool>(type: "boolean", nullable: false),
                    auto_provision = table.Column<bool>(type: "boolean", nullable: true),
                    default_role_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    allowed_email_domains = table.Column<string>(type: "text", nullable: true),
                    just_in_time_provisioning = table.Column<bool>(type: "boolean", nullable: true),
                    ordinal = table.Column<int>(type: "integer", nullable: true),
                    state_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_provider_tenant_bindings", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "provider_tenant_bindings_history",
                schema: "audit",
                columns: table => new
                {
                    history_id = table.Column<Guid>(type: "uuid", nullable: false),
                    provider_tenant_binding_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_no = table.Column<int>(type: "integer", nullable: false),
                    operation_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    data_snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    changed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    change_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_provider_tenant_bindings_history", x => x.history_id);
                });

            migrationBuilder.CreateTable(
                name: "provisioning_rules",
                schema: "auth_providers",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    provider_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    priority = table.Column<int>(type: "integer", nullable: false),
                    condition_json = table.Column<string>(type: "jsonb", nullable: true),
                    assign_role_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    assign_tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    effect_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_provisioning_rules", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "public_profiles",
                schema: "community",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    target_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    target_id = table.Column<Guid>(type: "uuid", nullable: false),
                    slug = table.Column<string>(type: "text", nullable: false),
                    display_name = table.Column<string>(type: "text", nullable: false),
                    headline = table.Column<string>(type: "text", nullable: true),
                    biography = table.Column<string>(type: "text", nullable: true),
                    avatar_file_id = table.Column<Guid>(type: "uuid", nullable: true),
                    cover_file_id = table.Column<Guid>(type: "uuid", nullable: true),
                    verification_status_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    visibility_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    accepts_reviews = table.Column<bool>(type: "boolean", nullable: true),
                    comments_default_enabled = table.Column<bool>(type: "boolean", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_public_profiles", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "public_profiles_history",
                schema: "audit",
                columns: table => new
                {
                    history_id = table.Column<Guid>(type: "uuid", nullable: false),
                    public_profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_no = table.Column<int>(type: "integer", nullable: false),
                    operation_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    data_snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    changed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    change_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_public_profiles_history", x => x.history_id);
                });

            migrationBuilder.CreateTable(
                name: "purchases",
                schema: "accounting",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    practice_id = table.Column<Guid>(type: "uuid", nullable: false),
                    transaction_id = table.Column<Guid>(type: "uuid", nullable: true),
                    vendor_id = table.Column<Guid>(type: "uuid", nullable: true),
                    bill_id = table.Column<Guid>(type: "uuid", nullable: true),
                    purchase_date = table.Column<DateOnly>(type: "date", nullable: false),
                    subtotal = table.Column<decimal>(type: "numeric", nullable: true),
                    tax_total = table.Column<decimal>(type: "numeric", nullable: true),
                    total = table.Column<decimal>(type: "numeric", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_purchases", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "queued_jobs",
                schema: "messaging",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    queue_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    job_type = table.Column<string>(type: "text", nullable: false),
                    dedupe_key = table.Column<string>(type: "text", nullable: true),
                    priority = table.Column<int>(type: "integer", nullable: false),
                    payload_json = table.Column<string>(type: "jsonb", nullable: false),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    available_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    started_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    completed_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    attempts = table.Column<int>(type: "integer", nullable: false),
                    max_attempts = table.Column<int>(type: "integer", nullable: false),
                    locked_by = table.Column<string>(type: "text", nullable: true),
                    lock_expires_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    last_error_text = table.Column<string>(type: "text", nullable: true),
                    result_json = table.Column<string>(type: "jsonb", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_queued_jobs", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "rating_aggregates",
                schema: "community",
                columns: table => new
                {
                    target_public_profile_id = table.Column<Guid>(type: "uuid", nullable: true),
                    review_count = table.Column<long>(type: "bigint", nullable: true),
                    verified_review_count = table.Column<long>(type: "bigint", nullable: true),
                    overall_average = table.Column<decimal>(type: "numeric", nullable: true),
                    dimension_averages_json = table.Column<string>(type: "jsonb", nullable: true),
                    calculated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "read_model_definitions",
                schema: "read_models",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    schema_name = table.Column<string>(type: "text", nullable: false),
                    object_name = table.Column<string>(type: "text", nullable: false),
                    object_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    owning_module = table.Column<string>(type: "text", nullable: true),
                    purpose_text = table.Column<string>(type: "text", nullable: true),
                    refresh_mode_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    maximum_staleness_seconds = table.Column<int>(type: "integer", nullable: true),
                    contains_pii = table.Column<bool>(type: "boolean", nullable: true),
                    contains_phi = table.Column<bool>(type: "boolean", nullable: true),
                    security_barrier_required = table.Column<bool>(type: "boolean", nullable: true),
                    row_level_security_required = table.Column<bool>(type: "boolean", nullable: true),
                    definition_hash = table.Column<string>(type: "text", nullable: true),
                    version_number = table.Column<int>(type: "integer", nullable: false),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_read_model_definitions", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "read_model_dependencies",
                schema: "read_models",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    read_model_definition_id = table.Column<Guid>(type: "uuid", nullable: false),
                    source_schema_name = table.Column<string>(type: "text", nullable: false),
                    source_object_name = table.Column<string>(type: "text", nullable: false),
                    dependency_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    selected_columns_json = table.Column<string>(type: "jsonb", nullable: true),
                    filtering_rule_summary = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_read_model_dependencies", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "read_model_refresh_runs",
                schema: "read_models",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    read_model_definition_id = table.Column<Guid>(type: "uuid", nullable: false),
                    refresh_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    started_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    completed_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    rows_affected = table.Column<long>(type: "bigint", nullable: true),
                    source_watermark = table.Column<string>(type: "text", nullable: true),
                    result_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    error_code = table.Column<string>(type: "text", nullable: true),
                    correlation_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_read_model_refresh_runs", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "recipient_preferences",
                schema: "messaging",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    channel_id = table.Column<Guid>(type: "uuid", nullable: false),
                    category_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    opted_in = table.Column<bool>(type: "boolean", nullable: false),
                    quiet_hours_json = table.Column<string>(type: "jsonb", nullable: true),
                    language_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_recipient_preferences", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "record_revisions",
                schema: "system_ops",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    schema_name = table.Column<string>(type: "text", nullable: false),
                    table_name = table.Column<string>(type: "text", nullable: false),
                    record_id = table.Column<Guid>(type: "uuid", nullable: false),
                    row_version = table.Column<int>(type: "integer", nullable: false),
                    operation_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    data_snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    changed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    change_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    recorded_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_record_revisions", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "reference_ranges",
                schema: "clinical_ext",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    unit_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    sex_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    age_min_days = table.Column<int>(type: "integer", nullable: true),
                    age_max_days = table.Column<int>(type: "integer", nullable: true),
                    condition_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    low_value = table.Column<decimal>(type: "numeric", nullable: true),
                    high_value = table.Column<decimal>(type: "numeric", nullable: true),
                    critical_low = table.Column<decimal>(type: "numeric", nullable: true),
                    critical_high = table.Column<decimal>(type: "numeric", nullable: true),
                    interpretation_text = table.Column<string>(type: "text", nullable: true),
                    source = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_reference_ranges", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "referrals",
                schema: "clinical_ext",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    patient_profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    source_encounter_id = table.Column<Guid>(type: "uuid", nullable: true),
                    referring_profile_id = table.Column<Guid>(type: "uuid", nullable: true),
                    target_profile_id = table.Column<Guid>(type: "uuid", nullable: true),
                    target_tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    specialty_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    service_request_id = table.Column<Guid>(type: "uuid", nullable: true),
                    reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    reason_text = table.Column<string>(type: "text", nullable: true),
                    priority_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_until = table.Column<DateOnly>(type: "date", nullable: true),
                    responded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_referrals", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "referrals_history",
                schema: "audit",
                columns: table => new
                {
                    history_id = table.Column<Guid>(type: "uuid", nullable: false),
                    referral_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_no = table.Column<int>(type: "integer", nullable: false),
                    operation_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    data_snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    changed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    change_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_referrals_history", x => x.history_id);
                });

            migrationBuilder.CreateTable(
                name: "refresh_tokens",
                schema: "iam",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    session_id = table.Column<Guid>(type: "uuid", nullable: false),
                    token_hash = table.Column<string>(type: "text", nullable: false),
                    state_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    replaced_by_id = table.Column<Guid>(type: "uuid", nullable: true),
                    expires_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_refresh_tokens", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "refunds",
                schema: "payments",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    payment_transaction_id = table.Column<Guid>(type: "uuid", nullable: false),
                    amount = table.Column<decimal>(type: "numeric", nullable: false),
                    currency_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    reason_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    gateway_refund_ref = table.Column<string>(type: "text", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    processed_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    journal_transaction_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_refunds", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "reimbursements",
                schema: "billing",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    claim_id = table.Column<Guid>(type: "uuid", nullable: false),
                    amount = table.Column<decimal>(type: "numeric", nullable: false),
                    received_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    transaction_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_reimbursements", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "related_persons",
                schema: "profiles",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    patient_profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    linked_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    name = table.Column<string>(type: "text", nullable: true),
                    relationship_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    is_emergency_contact = table.Column<bool>(type: "boolean", nullable: false),
                    is_legal_guardian = table.Column<bool>(type: "boolean", nullable: false),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_related_persons", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "report_columns",
                schema: "reporting",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    report_definition_id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "text", nullable: false),
                    label = table.Column<string>(type: "text", nullable: false),
                    expression = table.Column<string>(type: "text", nullable: true),
                    data_type = table.Column<string>(type: "text", nullable: true),
                    aggregation_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    format_mask = table.Column<string>(type: "text", nullable: true),
                    is_visible = table.Column<bool>(type: "boolean", nullable: true),
                    ordinal = table.Column<int>(type: "integer", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_report_columns", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "report_data_sources",
                schema: "reporting",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    code = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    source_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    read_model_definition_id = table.Column<Guid>(type: "uuid", nullable: true),
                    view_name = table.Column<string>(type: "text", nullable: true),
                    spec_json = table.Column<string>(type: "jsonb", nullable: true),
                    row_security_json = table.Column<string>(type: "jsonb", nullable: true),
                    state_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_report_data_sources", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "report_definitions",
                schema: "reporting",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    code = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    category_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    data_source_id = table.Column<Guid>(type: "uuid", nullable: false),
                    query_spec_json = table.Column<string>(type: "jsonb", nullable: true),
                    default_output_format_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    required_permission_id = table.Column<Guid>(type: "uuid", nullable: true),
                    is_public = table.Column<bool>(type: "boolean", nullable: true),
                    current_version = table.Column<int>(type: "integer", nullable: false),
                    state_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_report_definitions", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "report_definitions_history",
                schema: "audit",
                columns: table => new
                {
                    history_id = table.Column<Guid>(type: "uuid", nullable: false),
                    report_definition_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_no = table.Column<int>(type: "integer", nullable: false),
                    operation_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    data_snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    changed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    change_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_report_definitions_history", x => x.history_id);
                });

            migrationBuilder.CreateTable(
                name: "report_distributions",
                schema: "reporting",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    schedule_id = table.Column<Guid>(type: "uuid", nullable: true),
                    report_execution_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recipient_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    recipient_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recipient_address = table.Column<string>(type: "text", nullable: true),
                    channel_id = table.Column<Guid>(type: "uuid", nullable: false),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    sent_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_report_distributions", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "report_executions",
                schema: "reporting",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    report_definition_id = table.Column<Guid>(type: "uuid", nullable: false),
                    report_version_id = table.Column<Guid>(type: "uuid", nullable: true),
                    schedule_id = table.Column<Guid>(type: "uuid", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    trigger_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    requested_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    parameters_json = table.Column<string>(type: "jsonb", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    started_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    finished_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    row_count = table.Column<long>(type: "bigint", nullable: true),
                    output_format_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    output_file_id = table.Column<Guid>(type: "uuid", nullable: true),
                    error_text = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_report_executions", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "report_parameters",
                schema: "reporting",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    report_definition_id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    data_type = table.Column<string>(type: "text", nullable: false),
                    required = table.Column<bool>(type: "boolean", nullable: true),
                    default_value_json = table.Column<string>(type: "jsonb", nullable: true),
                    value_set_id = table.Column<Guid>(type: "uuid", nullable: true),
                    ordinal = table.Column<int>(type: "integer", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_report_parameters", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "report_schedules",
                schema: "reporting",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    report_definition_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    name = table.Column<string>(type: "text", nullable: false),
                    cron_expression = table.Column<string>(type: "text", nullable: false),
                    time_zone = table.Column<string>(type: "text", nullable: true),
                    parameters_json = table.Column<string>(type: "jsonb", nullable: true),
                    output_format_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    is_enabled = table.Column<bool>(type: "boolean", nullable: true),
                    next_run_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    last_run_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    state_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_report_schedules", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "report_schedules_history",
                schema: "audit",
                columns: table => new
                {
                    history_id = table.Column<Guid>(type: "uuid", nullable: false),
                    report_schedule_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_no = table.Column<int>(type: "integer", nullable: false),
                    operation_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    data_snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    changed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    change_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_report_schedules_history", x => x.history_id);
                });

            migrationBuilder.CreateTable(
                name: "report_snapshots",
                schema: "reporting",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    report_execution_id = table.Column<Guid>(type: "uuid", nullable: false),
                    storage_uri = table.Column<string>(type: "text", nullable: false),
                    content_hash = table.Column<string>(type: "text", nullable: true),
                    row_count = table.Column<long>(type: "bigint", nullable: true),
                    size_bytes = table.Column<long>(type: "bigint", nullable: true),
                    expires_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_report_snapshots", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "report_subscriptions",
                schema: "reporting",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    report_schedule_id = table.Column<Guid>(type: "uuid", nullable: false),
                    subscriber_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    channel_id = table.Column<Guid>(type: "uuid", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_report_subscriptions", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "report_versions",
                schema: "reporting",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    report_definition_id = table.Column<Guid>(type: "uuid", nullable: false),
                    version = table.Column<int>(type: "integer", nullable: false),
                    spec_json = table.Column<string>(type: "jsonb", nullable: false),
                    change_note = table.Column<string>(type: "text", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    published_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_report_versions", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "request_payloads",
                schema: "qa_lab",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    test_case_result_id = table.Column<Guid>(type: "uuid", nullable: false),
                    direction_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    sequence_no = table.Column<int>(type: "integer", nullable: true),
                    http_method_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    target_url = table.Column<string>(type: "text", nullable: true),
                    headers_json = table.Column<string>(type: "jsonb", nullable: true),
                    body_json = table.Column<string>(type: "jsonb", nullable: false),
                    body_hash = table.Column<string>(type: "text", nullable: true),
                    size_bytes = table.Column<int>(type: "integer", nullable: true),
                    sent_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    recorded_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_request_payloads", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "resource_scope_grants",
                schema: "authz",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    subject_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    subject_id = table.Column<Guid>(type: "uuid", nullable: false),
                    permission_id = table.Column<Guid>(type: "uuid", nullable: false),
                    resource_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    resource_id = table.Column<Guid>(type: "uuid", nullable: false),
                    effect_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_resource_scope_grants", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "response_payloads",
                schema: "qa_lab",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    test_case_result_id = table.Column<Guid>(type: "uuid", nullable: false),
                    request_payload_id = table.Column<Guid>(type: "uuid", nullable: true),
                    http_status = table.Column<int>(type: "integer", nullable: true),
                    headers_json = table.Column<string>(type: "jsonb", nullable: true),
                    body_json = table.Column<string>(type: "jsonb", nullable: false),
                    body_hash = table.Column<string>(type: "text", nullable: true),
                    latency_ms = table.Column<int>(type: "integer", nullable: true),
                    size_bytes = table.Column<int>(type: "integer", nullable: true),
                    received_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    recorded_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_response_payloads", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "restore_test_runs",
                schema: "system_ops",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    backup_policy_id = table.Column<Guid>(type: "uuid", nullable: false),
                    backup_reference = table.Column<string>(type: "text", nullable: true),
                    outcome_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    measured_rpo_seconds = table.Column<int>(type: "integer", nullable: true),
                    measured_rto_seconds = table.Column<int>(type: "integer", nullable: true),
                    integrity_check_passed = table.Column<bool>(type: "boolean", nullable: true),
                    evidence_file_id = table.Column<Guid>(type: "uuid", nullable: true),
                    started_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    finished_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    recorded_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_restore_test_runs", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "retention_executions",
                schema: "system_ops",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    retention_policy_id = table.Column<Guid>(type: "uuid", nullable: false),
                    entity_registry_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    started_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    finished_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    total_scanned = table.Column<long>(type: "bigint", nullable: true),
                    total_deleted = table.Column<long>(type: "bigint", nullable: true),
                    total_anonymized = table.Column<long>(type: "bigint", nullable: true),
                    total_archived = table.Column<long>(type: "bigint", nullable: true),
                    error_text = table.Column<string>(type: "text", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    recorded_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_retention_executions", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "retention_policies",
                schema: "system_ops",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    retention_period_days = table.Column<int>(type: "integer", nullable: true),
                    legal_basis_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    disposition_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    jurisdiction_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    state_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_retention_policies", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "review_dimension_scores",
                schema: "community",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    review_id = table.Column<Guid>(type: "uuid", nullable: false),
                    dimension_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    score = table.Column<short>(type: "smallint", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_review_dimension_scores", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "review_responses",
                schema: "community",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    review_id = table.Column<Guid>(type: "uuid", nullable: false),
                    responder_public_profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    response_text = table.Column<string>(type: "text", nullable: false),
                    moderation_status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    published_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_review_responses", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "role_permissions",
                schema: "authz",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    role_id = table.Column<Guid>(type: "uuid", nullable: false),
                    permission_id = table.Column<Guid>(type: "uuid", nullable: false),
                    effect_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    scope_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    constraint_json = table.Column<string>(type: "jsonb", nullable: true),
                    field_value_set_id = table.Column<Guid>(type: "uuid", nullable: true),
                    state_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_role_permissions", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "roles",
                schema: "authz",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    code = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    parent_role_id = table.Column<Guid>(type: "uuid", nullable: true),
                    base_role_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    scope_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    is_system = table.Column<bool>(type: "boolean", nullable: false),
                    is_assignable = table.Column<bool>(type: "boolean", nullable: false),
                    priority = table.Column<int>(type: "integer", nullable: true),
                    state_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_roles", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "run_artifacts",
                schema: "qa_lab",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    test_run_id = table.Column<Guid>(type: "uuid", nullable: false),
                    test_case_result_id = table.Column<Guid>(type: "uuid", nullable: true),
                    artifact_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    file_id = table.Column<Guid>(type: "uuid", nullable: true),
                    label = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_run_artifacts", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "sales",
                schema: "accounting",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    practice_id = table.Column<Guid>(type: "uuid", nullable: false),
                    transaction_id = table.Column<Guid>(type: "uuid", nullable: true),
                    customer_type_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    customer_id = table.Column<Guid>(type: "uuid", nullable: true),
                    invoice_id = table.Column<Guid>(type: "uuid", nullable: true),
                    sale_date = table.Column<DateOnly>(type: "date", nullable: false),
                    subtotal = table.Column<decimal>(type: "numeric", nullable: true),
                    tax_total = table.Column<decimal>(type: "numeric", nullable: true),
                    total = table.Column<decimal>(type: "numeric", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_sales", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "schedulable_resources",
                schema: "scheduling",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    practice_id = table.Column<Guid>(type: "uuid", nullable: true),
                    resource_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    resource_ref_type = table.Column<string>(type: "text", nullable: false),
                    resource_ref_id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    time_zone = table.Column<string>(type: "text", nullable: true),
                    capacity = table.Column<int>(type: "integer", nullable: true),
                    state_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_schedulable_resources", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "schedule_rules",
                schema: "scheduling",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    schedule_template_id = table.Column<Guid>(type: "uuid", nullable: false),
                    day_of_week = table.Column<int>(type: "integer", nullable: false),
                    start_time = table.Column<TimeOnly>(type: "time", nullable: false),
                    end_time = table.Column<TimeOnly>(type: "time", nullable: false),
                    slot_minutes = table.Column<int>(type: "integer", nullable: true),
                    capacity_per_slot = table.Column<int>(type: "integer", nullable: true),
                    valid_from = table.Column<DateOnly>(type: "date", nullable: true),
                    valid_to = table.Column<DateOnly>(type: "date", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_schedule_rules", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "schedule_templates",
                schema: "scheduling",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    resource_id = table.Column<Guid>(type: "uuid", nullable: false),
                    practitioner_schedule_id = table.Column<Guid>(type: "uuid", nullable: true),
                    name = table.Column<string>(type: "text", nullable: false),
                    service_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    valid_from = table.Column<DateOnly>(type: "date", nullable: true),
                    valid_to = table.Column<DateOnly>(type: "date", nullable: true),
                    slot_minutes = table.Column<int>(type: "integer", nullable: true),
                    booking_policy_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_schedule_templates", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "schedule_templates_history",
                schema: "audit",
                columns: table => new
                {
                    history_id = table.Column<Guid>(type: "uuid", nullable: false),
                    schedule_template_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_no = table.Column<int>(type: "integer", nullable: false),
                    operation_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    data_snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    changed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    change_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_schedule_templates_history", x => x.history_id);
                });

            migrationBuilder.CreateTable(
                name: "secretary_profiles",
                schema: "profiles",
                columns: table => new
                {
                    profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    role_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_secretary_profiles", x => x.profile_id);
                });

            migrationBuilder.CreateTable(
                name: "security_events",
                schema: "iam",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    event_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    outcome_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    ip = table.Column<IPAddress>(type: "inet", nullable: true),
                    detail_json = table.Column<string>(type: "jsonb", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    recorded_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_security_events", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "service_catalog",
                schema: "billing",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    practice_id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    service_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    default_price = table.Column<decimal>(type: "numeric", nullable: false),
                    currency_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    tax_code_id = table.Column<Guid>(type: "uuid", nullable: true),
                    income_account_id = table.Column<Guid>(type: "uuid", nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_service_catalog", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "service_components",
                schema: "platform_ops",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    code = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    component_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    criticality_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    repository_url = table.Column<string>(type: "text", nullable: true),
                    owner_team = table.Column<string>(type: "text", nullable: true),
                    description = table.Column<string>(type: "text", nullable: true),
                    state_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_service_components", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "service_requests",
                schema: "clinical",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    patient_profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    encounter_id = table.Column<Guid>(type: "uuid", nullable: true),
                    code_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    category_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    intent_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    priority_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    requester_profile_id = table.Column<Guid>(type: "uuid", nullable: true),
                    performer_tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_service_requests", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "service_reviews",
                schema: "community",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    target_public_profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    reviewer_patient_profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    verified_encounter_id = table.Column<Guid>(type: "uuid", nullable: true),
                    overall_rating = table.Column<short>(type: "smallint", nullable: false),
                    title = table.Column<string>(type: "text", nullable: true),
                    review_text = table.Column<string>(type: "text", nullable: true),
                    reviewer_display_mode_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    verification_status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    moderation_status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    publication_status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    published_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    edited_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_service_reviews", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "service_reviews_history",
                schema: "audit",
                columns: table => new
                {
                    history_id = table.Column<Guid>(type: "uuid", nullable: false),
                    service_review_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_no = table.Column<int>(type: "integer", nullable: false),
                    operation_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    data_snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    changed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    change_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_service_reviews_history", x => x.history_id);
                });

            migrationBuilder.CreateTable(
                name: "session_journeys",
                schema: "telemetry",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    session_id = table.Column<Guid>(type: "uuid", nullable: false),
                    analytics_subject_id = table.Column<Guid>(type: "uuid", nullable: true),
                    portal_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    started_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    ended_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    entry_event_id = table.Column<Guid>(type: "uuid", nullable: true),
                    exit_event_id = table.Column<Guid>(type: "uuid", nullable: true),
                    event_count = table.Column<int>(type: "integer", nullable: true),
                    journey_status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_session_journeys", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "sessions",
                schema: "iam",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    device_id = table.Column<Guid>(type: "uuid", nullable: true),
                    token_id = table.Column<string>(type: "text", nullable: false),
                    ip = table.Column<IPAddress>(type: "inet", nullable: true),
                    geo_location = table.Column<string>(type: "text", nullable: true),
                    state_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    expires_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_sessions", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "settlement_lines",
                schema: "payments",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    settlement_id = table.Column<Guid>(type: "uuid", nullable: false),
                    payment_transaction_id = table.Column<Guid>(type: "uuid", nullable: true),
                    refund_id = table.Column<Guid>(type: "uuid", nullable: true),
                    amount = table.Column<decimal>(type: "numeric", nullable: false),
                    fee_amount = table.Column<decimal>(type: "numeric", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_settlement_lines", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "shipment_handoffs",
                schema: "tracking",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    shipment_id = table.Column<Guid>(type: "uuid", nullable: false),
                    handoff_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    from_party_type = table.Column<string>(type: "text", nullable: true),
                    from_party_id = table.Column<Guid>(type: "uuid", nullable: true),
                    to_party_type = table.Column<string>(type: "text", nullable: true),
                    to_party_id = table.Column<Guid>(type: "uuid", nullable: true),
                    location_text = table.Column<string>(type: "text", nullable: true),
                    occurred_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    recorded_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_shipment_handoffs", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "shipments",
                schema: "tracking",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    trackable_subject_id = table.Column<Guid>(type: "uuid", nullable: false),
                    carrier_id = table.Column<Guid>(type: "uuid", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    shipment_number = table.Column<string>(type: "text", nullable: false),
                    origin_address_id = table.Column<Guid>(type: "uuid", nullable: true),
                    destination_address_id = table.Column<Guid>(type: "uuid", nullable: true),
                    assigned_courier_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    tracked_subject_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    dispatched_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    estimated_arrival_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    delivered_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    distance_m = table.Column<decimal>(type: "numeric", nullable: true),
                    temperature_controlled = table.Column<bool>(type: "boolean", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_shipments", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "shipments_history",
                schema: "audit",
                columns: table => new
                {
                    history_id = table.Column<Guid>(type: "uuid", nullable: false),
                    shipment_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_no = table.Column<int>(type: "integer", nullable: false),
                    operation_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    data_snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    changed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    change_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_shipments_history", x => x.history_id);
                });

            migrationBuilder.CreateTable(
                name: "slot_holds",
                schema: "scheduling",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    bookable_slot_id = table.Column<Guid>(type: "uuid", nullable: false),
                    patient_profile_id = table.Column<Guid>(type: "uuid", nullable: true),
                    held_by_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    hold_token = table.Column<string>(type: "text", nullable: false),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    expires_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    released_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_slot_holds", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "social_history",
                schema: "clinical_ext",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    patient_profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    category_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    value_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    value_text = table.Column<string>(type: "text", nullable: true),
                    quantity_decimal = table.Column<decimal>(type: "numeric", nullable: true),
                    unit_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    effective_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    recorded_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_social_history", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "social_posts",
                schema: "community",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    author_public_profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    post_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    title = table.Column<string>(type: "text", nullable: true),
                    body_text = table.Column<string>(type: "text", nullable: false),
                    visibility_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    comments_enabled = table.Column<bool>(type: "boolean", nullable: true),
                    health_data_screening_status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    moderation_status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    publication_status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    published_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    edited_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_social_posts", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "social_posts_history",
                schema: "audit",
                columns: table => new
                {
                    history_id = table.Column<Guid>(type: "uuid", nullable: false),
                    social_post_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_no = table.Column<int>(type: "integer", nullable: false),
                    operation_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    data_snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    changed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    change_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_social_posts_history", x => x.history_id);
                });

            migrationBuilder.CreateTable(
                name: "specialty_chart_templates",
                schema: "chart",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    specialty_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    code = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    section_id = table.Column<Guid>(type: "uuid", nullable: true),
                    version = table.Column<int>(type: "integer", nullable: false),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_specialty_chart_templates", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "specimen_processing_steps",
                schema: "diagnostics",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    specimen_id = table.Column<Guid>(type: "uuid", nullable: false),
                    procedure_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    additive_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    description = table.Column<string>(type: "text", nullable: true),
                    performed_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    performer_profile_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_specimen_processing_steps", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "specimens",
                schema: "diagnostics",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    patient_profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    service_request_id = table.Column<Guid>(type: "uuid", nullable: true),
                    encounter_id = table.Column<Guid>(type: "uuid", nullable: true),
                    specimen_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    accession_identifier = table.Column<string>(type: "text", nullable: true),
                    body_site_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    collection_method_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    collected_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    received_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    collector_profile_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    container_type_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    quantity_decimal = table.Column<decimal>(type: "numeric", nullable: true),
                    quantity_unit_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_specimens", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "system_context_bindings",
                schema: "system_context",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    system_context_id = table.Column<Guid>(type: "uuid", nullable: false),
                    consumer_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    consumer_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    country_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    activation_rule_json = table.Column<string>(type: "jsonb", nullable: true),
                    priority = table.Column<int>(type: "integer", nullable: true),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_system_context_bindings", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "system_context_inputs",
                schema: "system_context",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    system_context_version_id = table.Column<Guid>(type: "uuid", nullable: false),
                    source_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    source_schema_name = table.Column<string>(type: "text", nullable: false),
                    source_entity_name = table.Column<string>(type: "text", nullable: false),
                    source_record_id = table.Column<Guid>(type: "uuid", nullable: false),
                    source_version_id = table.Column<Guid>(type: "uuid", nullable: true),
                    source_content_hash = table.Column<string>(type: "text", nullable: false),
                    source_freshness_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    precedence = table.Column<int>(type: "integer", nullable: true),
                    required = table.Column<bool>(type: "boolean", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    recorded_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_system_context_inputs", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "system_context_refresh_runs",
                schema: "system_context",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    system_context_id = table.Column<Guid>(type: "uuid", nullable: false),
                    idempotency_key = table.Column<string>(type: "text", nullable: false),
                    trigger_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    started_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    finished_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    input_count = table.Column<int>(type: "integer", nullable: true),
                    output_content_hash = table.Column<string>(type: "text", nullable: true),
                    error_summary = table.Column<string>(type: "text", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    recorded_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_system_context_refresh_runs", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "system_context_versions",
                schema: "system_context",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    system_context_id = table.Column<Guid>(type: "uuid", nullable: false),
                    version_number = table.Column<int>(type: "integer", nullable: false),
                    refresh_run_id = table.Column<Guid>(type: "uuid", nullable: true),
                    schema_version = table.Column<string>(type: "text", nullable: false),
                    context_json = table.Column<string>(type: "jsonb", nullable: false),
                    content_hash = table.Column<string>(type: "text", nullable: false),
                    generated_by_agent_id = table.Column<Guid>(type: "uuid", nullable: true),
                    effective_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    effective_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    expires_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    recorded_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_system_context_versions", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "system_contexts",
                schema: "system_context",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    context_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    scope_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    country_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    locale_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    current_version_id = table.Column<Guid>(type: "uuid", nullable: true),
                    refresh_policy_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_system_contexts", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "targeting_specs",
                schema: "ads",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    ad_account_id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "text", nullable: true),
                    geo_locations_json = table.Column<string>(type: "jsonb", nullable: true),
                    excluded_geo_locations_json = table.Column<string>(type: "jsonb", nullable: true),
                    age_min = table.Column<int>(type: "integer", nullable: true),
                    age_max = table.Column<int>(type: "integer", nullable: true),
                    genders_json = table.Column<string>(type: "jsonb", nullable: true),
                    interests_json = table.Column<string>(type: "jsonb", nullable: true),
                    behaviors_json = table.Column<string>(type: "jsonb", nullable: true),
                    demographics_json = table.Column<string>(type: "jsonb", nullable: true),
                    custom_audience_ids_json = table.Column<string>(type: "jsonb", nullable: true),
                    excluded_custom_audience_ids_json = table.Column<string>(type: "jsonb", nullable: true),
                    locales_json = table.Column<string>(type: "jsonb", nullable: true),
                    device_platforms_json = table.Column<string>(type: "jsonb", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_targeting_specs", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "tax_codes",
                schema: "billing",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    practice_id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    tax_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    rate_percent = table.Column<decimal>(type: "numeric", nullable: false),
                    jurisdiction_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    account_id = table.Column<Guid>(type: "uuid", nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_tax_codes", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "tax_periods",
                schema: "billing",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    practice_id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "text", nullable: false),
                    start_date = table.Column<DateOnly>(type: "date", nullable: false),
                    end_date = table.Column<DateOnly>(type: "date", nullable: false),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    filed_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    total_due = table.Column<decimal>(type: "numeric", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_tax_periods", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "tenant_catalog_policies",
                schema: "terminology",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    value_set_id = table.Column<Guid>(type: "uuid", nullable: false),
                    mode_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    allow_subset = table.Column<bool>(type: "boolean", nullable: true),
                    allow_alias = table.Column<bool>(type: "boolean", nullable: true),
                    allow_local_concepts = table.Column<bool>(type: "boolean", nullable: true),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_tenant_catalog_policies", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "tenant_concept_config",
                schema: "terminology",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    enabled = table.Column<bool>(type: "boolean", nullable: false),
                    alias_display = table.Column<string>(type: "text", nullable: true),
                    ordinal = table.Column<int>(type: "integer", nullable: true),
                    is_default = table.Column<bool>(type: "boolean", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_tenant_concept_config", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "tenant_memberships",
                schema: "directory",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    primary_branch_id = table.Column<Guid>(type: "uuid", nullable: true),
                    tenant_role_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    access_scope_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    start_date = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    end_date = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    invited_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_tenant_memberships", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "tenant_residency_bindings",
                schema: "system_ops",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    residency_policy_id = table.Column<Guid>(type: "uuid", nullable: false),
                    primary_region_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    disaster_recovery_region_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    effective_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    effective_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_tenant_residency_bindings", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "tenants",
                schema: "directory",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "text", nullable: false),
                    tenant_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    legal_name = table.Column<string>(type: "text", nullable: false),
                    trade_name = table.Column<string>(type: "text", nullable: true),
                    legal_entity_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    verification_status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    country_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    jurisdiction_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    data_residency_region_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    currency_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    time_zone = table.Column<string>(type: "text", nullable: true),
                    parent_tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_tenants", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "tenants_history",
                schema: "audit",
                columns: table => new
                {
                    history_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_no = table.Column<int>(type: "integer", nullable: false),
                    operation_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    data_snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    changed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    change_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_tenants_history", x => x.history_id);
                });

            migrationBuilder.CreateTable(
                name: "terminology_sources",
                schema: "terminology",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    source_type_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    owner = table.Column<string>(type: "text", nullable: true),
                    official_url = table.Column<string>(type: "text", nullable: true),
                    license = table.Column<string>(type: "text", nullable: true),
                    jurisdiction_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    state_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_terminology_sources", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "test_assertions",
                schema: "qa_lab",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    test_case_id = table.Column<Guid>(type: "uuid", nullable: false),
                    assertion_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    json_path = table.Column<string>(type: "text", nullable: true),
                    operator_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    expected_value = table.Column<string>(type: "text", nullable: true),
                    tolerance = table.Column<decimal>(type: "numeric", nullable: true),
                    ordinal = table.Column<int>(type: "integer", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_test_assertions", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "test_case_results",
                schema: "qa_lab",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    test_run_id = table.Column<Guid>(type: "uuid", nullable: false),
                    test_case_id = table.Column<Guid>(type: "uuid", nullable: false),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    duration_ms = table.Column<int>(type: "integer", nullable: true),
                    assertions_total = table.Column<int>(type: "integer", nullable: true),
                    assertions_passed = table.Column<int>(type: "integer", nullable: true),
                    assertions_failed = table.Column<int>(type: "integer", nullable: true),
                    error_type_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    error_text = table.Column<string>(type: "text", nullable: true),
                    stack_trace = table.Column<string>(type: "text", nullable: true),
                    started_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    finished_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_test_case_results", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "test_cases",
                schema: "qa_lab",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    suite_id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    case_type_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    endpoint_id = table.Column<Guid>(type: "uuid", nullable: true),
                    http_method_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    request_path = table.Column<string>(type: "text", nullable: true),
                    expected_http_status = table.Column<int>(type: "integer", nullable: true),
                    setup_json = table.Column<string>(type: "jsonb", nullable: true),
                    teardown_json = table.Column<string>(type: "jsonb", nullable: true),
                    ordinal = table.Column<int>(type: "integer", nullable: true),
                    is_critical = table.Column<bool>(type: "boolean", nullable: true),
                    state_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_test_cases", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "test_cases_history",
                schema: "audit",
                columns: table => new
                {
                    history_id = table.Column<Guid>(type: "uuid", nullable: false),
                    test_case_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_no = table.Column<int>(type: "integer", nullable: false),
                    operation_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    data_snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    changed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    change_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_test_cases_history", x => x.history_id);
                });

            migrationBuilder.CreateTable(
                name: "test_defects",
                schema: "qa_lab",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    test_case_id = table.Column<Guid>(type: "uuid", nullable: false),
                    test_case_result_id = table.Column<Guid>(type: "uuid", nullable: true),
                    defect_number = table.Column<string>(type: "text", nullable: false),
                    defect_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    severity_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    is_flaky = table.Column<bool>(type: "boolean", nullable: true),
                    failure_signature_hash = table.Column<string>(type: "text", nullable: true),
                    occurrences_count = table.Column<int>(type: "integer", nullable: true),
                    first_seen_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    last_seen_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    external_issue_ref = table.Column<string>(type: "text", nullable: true),
                    assigned_to_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    title = table.Column<string>(type: "text", nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    state_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_test_defects", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "test_environments",
                schema: "qa_lab",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    environment_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    base_url = table.Column<string>(type: "text", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    config_json = table.Column<string>(type: "jsonb", nullable: true),
                    is_production_safe = table.Column<bool>(type: "boolean", nullable: true),
                    state_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_test_environments", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "test_fixtures",
                schema: "qa_lab",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    suite_id = table.Column<Guid>(type: "uuid", nullable: true),
                    test_case_id = table.Column<Guid>(type: "uuid", nullable: true),
                    code = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    payload_json = table.Column<string>(type: "jsonb", nullable: false),
                    file_id = table.Column<Guid>(type: "uuid", nullable: true),
                    fixture_type_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_test_fixtures", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "test_runs",
                schema: "qa_lab",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    suite_id = table.Column<Guid>(type: "uuid", nullable: false),
                    environment_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    run_number = table.Column<string>(type: "text", nullable: false),
                    trigger_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    triggered_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    git_ref = table.Column<string>(type: "text", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    started_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    finished_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    total_cases = table.Column<int>(type: "integer", nullable: true),
                    total_passed = table.Column<int>(type: "integer", nullable: true),
                    total_failed = table.Column<int>(type: "integer", nullable: true),
                    total_skipped = table.Column<int>(type: "integer", nullable: true),
                    duration_ms = table.Column<int>(type: "integer", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_test_runs", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "test_schedules",
                schema: "qa_lab",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    suite_id = table.Column<Guid>(type: "uuid", nullable: false),
                    environment_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    code = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    cron_expression = table.Column<string>(type: "text", nullable: true),
                    timezone = table.Column<string>(type: "text", nullable: true),
                    trigger_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    concurrency_policy_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    is_enabled = table.Column<bool>(type: "boolean", nullable: true),
                    last_run_id = table.Column<Guid>(type: "uuid", nullable: true),
                    last_run_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    next_run_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    notify_channel_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    state_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_test_schedules", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "test_suites",
                schema: "qa_lab",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    code = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    target_system_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    suite_type_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    owner_team = table.Column<string>(type: "text", nullable: true),
                    version = table.Column<int>(type: "integer", nullable: false),
                    state_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_test_suites", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "test_suites_history",
                schema: "audit",
                columns: table => new
                {
                    history_id = table.Column<Guid>(type: "uuid", nullable: false),
                    test_suite_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_no = table.Column<int>(type: "integer", nullable: false),
                    operation_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    data_snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    changed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    change_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_test_suites_history", x => x.history_id);
                });

            migrationBuilder.CreateTable(
                name: "time_off_requests",
                schema: "erp",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    employee_id = table.Column<Guid>(type: "uuid", nullable: false),
                    leave_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    start_date = table.Column<DateOnly>(type: "date", nullable: false),
                    end_date = table.Column<DateOnly>(type: "date", nullable: false),
                    hours = table.Column<decimal>(type: "numeric", nullable: true),
                    reason = table.Column<string>(type: "text", nullable: true),
                    approver_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    approved_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_time_off_requests", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "tool_registry",
                schema: "platform_ops",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    code = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    tool_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    vendor = table.Column<string>(type: "text", nullable: true),
                    current_version = table.Column<string>(type: "text", nullable: true),
                    purpose = table.Column<string>(type: "text", nullable: true),
                    homepage_url = table.Column<string>(type: "text", nullable: true),
                    is_approved = table.Column<bool>(type: "boolean", nullable: true),
                    approved_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    state_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_tool_registry", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "trackable_subjects",
                schema: "tracking",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    subject_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    subject_ref_type = table.Column<string>(type: "text", nullable: false),
                    subject_ref_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tracking_number = table.Column<string>(type: "text", nullable: false),
                    current_status_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    current_milestone_id = table.Column<Guid>(type: "uuid", nullable: true),
                    priority_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    opened_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    closed_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    state_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_trackable_subjects", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "trackable_subjects_history",
                schema: "audit",
                columns: table => new
                {
                    history_id = table.Column<Guid>(type: "uuid", nullable: false),
                    trackable_subject_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_no = table.Column<int>(type: "integer", nullable: false),
                    operation_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    data_snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    changed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    change_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_trackable_subjects_history", x => x.history_id);
                });

            migrationBuilder.CreateTable(
                name: "tracked_subjects",
                schema: "geo",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    subject_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    subject_id = table.Column<Guid>(type: "uuid", nullable: false),
                    device_id = table.Column<Guid>(type: "uuid", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    state_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_tracked_subjects", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "tracking_carriers",
                schema: "tracking",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    code = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    carrier_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    contact_json = table.Column<string>(type: "jsonb", nullable: true),
                    external_provider_id = table.Column<Guid>(type: "uuid", nullable: true),
                    state_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_tracking_carriers", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "tracking_consents",
                schema: "telemetry",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    purpose_definition_id = table.Column<Guid>(type: "uuid", nullable: false),
                    decision_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    jurisdiction_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    consent_version = table.Column<string>(type: "text", nullable: true),
                    granted_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    withdrawn_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    evidence_hash = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_tracking_consents", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "tracking_disclosure_acceptances",
                schema: "telemetry",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tracking_disclosure_version_id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    session_id = table.Column<Guid>(type: "uuid", nullable: true),
                    accepted_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    ip_prefix_hash = table.Column<string>(type: "text", nullable: true),
                    user_agent_hash = table.Column<string>(type: "text", nullable: true),
                    acceptance_status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_tracking_disclosure_acceptances", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "tracking_disclosure_versions",
                schema: "telemetry",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    document_code = table.Column<string>(type: "text", nullable: false),
                    version_number = table.Column<int>(type: "integer", nullable: false),
                    jurisdiction_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    file_id = table.Column<Guid>(type: "uuid", nullable: true),
                    content_hash = table.Column<string>(type: "text", nullable: true),
                    effective_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    effective_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_tracking_disclosure_versions", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "tracking_events",
                schema: "tracking",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    trackable_subject_id = table.Column<Guid>(type: "uuid", nullable: false),
                    milestone_definition_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    location_text = table.Column<string>(type: "text", nullable: true),
                    latitude = table.Column<decimal>(type: "numeric", nullable: true),
                    longitude = table.Column<decimal>(type: "numeric", nullable: true),
                    location_ping_id = table.Column<Guid>(type: "uuid", nullable: true),
                    actor_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    source_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    occurred_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    recorded_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_tracking_events", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "tracking_pixels",
                schema: "ads",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    business_manager_id = table.Column<Guid>(type: "uuid", nullable: false),
                    ad_account_id = table.Column<Guid>(type: "uuid", nullable: true),
                    name = table.Column<string>(type: "text", nullable: false),
                    pixel_code = table.Column<string>(type: "text", nullable: false),
                    external_pixel_ref = table.Column<string>(type: "text", nullable: true),
                    state_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_tracking_pixels", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "tracking_purpose_definitions",
                schema: "telemetry",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    purpose_code = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    purpose_category_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    legal_basis_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    requires_consent = table.Column<bool>(type: "boolean", nullable: true),
                    permits_marketing_use = table.Column<bool>(type: "boolean", nullable: true),
                    permits_cross_tenant_aggregation = table.Column<bool>(type: "boolean", nullable: true),
                    default_retention_days = table.Column<int>(type: "integer", nullable: true),
                    version_number = table.Column<int>(type: "integer", nullable: false),
                    effective_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    effective_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_tracking_purpose_definitions", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "tracking_sessions",
                schema: "geo",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tracked_subject_id = table.Column<Guid>(type: "uuid", nullable: false),
                    purpose_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    related_resource_type = table.Column<string>(type: "text", nullable: true),
                    related_resource_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    started_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    ended_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_tracking_sessions", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "transaction_files",
                schema: "accounting",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    transaction_id = table.Column<Guid>(type: "uuid", nullable: false),
                    file_id = table.Column<Guid>(type: "uuid", nullable: false),
                    category_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_transaction_files", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "trips",
                schema: "geo",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tracking_session_id = table.Column<Guid>(type: "uuid", nullable: true),
                    origin_address_id = table.Column<Guid>(type: "uuid", nullable: true),
                    destination_address_id = table.Column<Guid>(type: "uuid", nullable: true),
                    distance_m = table.Column<decimal>(type: "numeric", nullable: true),
                    duration_s = table.Column<int>(type: "integer", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    started_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    ended_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_trips", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "user_activity_event_properties",
                schema: "telemetry",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_activity_event_id = table.Column<Guid>(type: "uuid", nullable: false),
                    property_name = table.Column<string>(type: "text", nullable: false),
                    value_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    value_string = table.Column<string>(type: "text", nullable: true),
                    value_number = table.Column<decimal>(type: "numeric", nullable: true),
                    value_boolean = table.Column<bool>(type: "boolean", nullable: true),
                    value_timestamp = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    value_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    value_hash = table.Column<string>(type: "text", nullable: true),
                    data_classification_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_user_activity_event_properties", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "user_activity_events",
                schema: "telemetry",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    event_schema_definition_id = table.Column<Guid>(type: "uuid", nullable: false),
                    analytics_subject_id = table.Column<Guid>(type: "uuid", nullable: true),
                    user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    session_id = table.Column<Guid>(type: "uuid", nullable: true),
                    device_id = table.Column<Guid>(type: "uuid", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    portal_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    event_name = table.Column<string>(type: "text", nullable: false),
                    event_idempotency_key = table.Column<string>(type: "text", nullable: false),
                    route_template = table.Column<string>(type: "text", nullable: true),
                    target_type_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    target_entity_id = table.Column<Guid>(type: "uuid", nullable: true),
                    occurred_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    received_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    correlation_id = table.Column<Guid>(type: "uuid", nullable: true),
                    consent_snapshot_id = table.Column<Guid>(type: "uuid", nullable: true),
                    security_audit_event_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_user_activity_events", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "user_global_roles",
                schema: "iam",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    role_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    state_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_user_global_roles", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "user_permission_grants",
                schema: "authz",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    permission_id = table.Column<Guid>(type: "uuid", nullable: false),
                    effect_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    scope_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    resource_selector_json = table.Column<string>(type: "jsonb", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    reason = table.Column<string>(type: "text", nullable: true),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    state_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_user_permission_grants", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "user_profiles",
                schema: "profiles",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    profile_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_user_profiles", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "user_role_assignments",
                schema: "authz",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    role_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    branch_id = table.Column<Guid>(type: "uuid", nullable: true),
                    practice_id = table.Column<Guid>(type: "uuid", nullable: true),
                    assigned_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_user_role_assignments", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "users",
                schema: "iam",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    display_name = table.Column<string>(type: "text", nullable: false),
                    preferred_language_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    time_zone = table.Column<string>(type: "text", nullable: true),
                    residence_country_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    data_residency_region_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    email_verified = table.Column<bool>(type: "boolean", nullable: true),
                    phone_verified = table.Column<bool>(type: "boolean", nullable: true),
                    mfa_status_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    legal_basis_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    privacy_accepted_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    privacy_policy_version = table.Column<string>(type: "text", nullable: true),
                    anonymized_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    last_login_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_users", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "users_history",
                schema: "audit",
                columns: table => new
                {
                    history_id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_no = table.Column<int>(type: "integer", nullable: false),
                    operation_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    data_snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    changed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    change_reason_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_users_history", x => x.history_id);
                });

            migrationBuilder.CreateTable(
                name: "value_set_members",
                schema: "terminology",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    value_set_version_id = table.Column<Guid>(type: "uuid", nullable: false),
                    concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    included = table.Column<bool>(type: "boolean", nullable: false),
                    ordinal = table.Column<int>(type: "integer", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_value_set_members", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "value_set_rules",
                schema: "terminology",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    value_set_version_id = table.Column<Guid>(type: "uuid", nullable: false),
                    code_system_id = table.Column<Guid>(type: "uuid", nullable: false),
                    operator_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    property = table.Column<string>(type: "text", nullable: true),
                    value = table.Column<string>(type: "text", nullable: true),
                    included = table.Column<bool>(type: "boolean", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_value_set_rules", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "value_set_versions",
                schema: "terminology",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    value_set_id = table.Column<Guid>(type: "uuid", nullable: false),
                    version = table.Column<string>(type: "text", nullable: false),
                    valid_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    valid_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    is_default = table.Column<bool>(type: "boolean", nullable: true),
                    state_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_value_set_versions", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "value_sets",
                schema: "terminology",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    internal_code = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    canonical_url = table.Column<string>(type: "text", nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    jurisdiction_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    state_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_value_sets", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "vendors",
                schema: "billing",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    practice_id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    tax_id = table.Column<string>(type: "text", nullable: true),
                    contact_json = table.Column<string>(type: "jsonb", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_vendors", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "virtual_encounters",
                schema: "clinical_ext",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    encounter_id = table.Column<Guid>(type: "uuid", nullable: false),
                    platform_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    meeting_url = table.Column<string>(type: "text", nullable: true),
                    meeting_id = table.Column<string>(type: "text", nullable: true),
                    recording_file_id = table.Column<Guid>(type: "uuid", nullable: true),
                    joined_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    ended_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_virtual_encounters", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "waitlist_entries",
                schema: "scheduling",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    patient_profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    resource_id = table.Column<Guid>(type: "uuid", nullable: true),
                    service_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    desired_from = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    desired_to = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    priority = table.Column<int>(type: "integer", nullable: false),
                    status_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    fulfilled_booking_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_waitlist_entries", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "web_vitals",
                schema: "telemetry",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_activity_event_id = table.Column<Guid>(type: "uuid", nullable: true),
                    session_journey_id = table.Column<Guid>(type: "uuid", nullable: true),
                    analytics_subject_id = table.Column<Guid>(type: "uuid", nullable: true),
                    client_context_id = table.Column<Guid>(type: "uuid", nullable: true),
                    portal_type_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    route_template = table.Column<string>(type: "text", nullable: true),
                    metric_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    metric_value = table.Column<decimal>(type: "numeric", nullable: true),
                    rating_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    navigation_type_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    measured_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_web_vitals", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "webhook_delivery_evidence",
                schema: "integrations",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    webhook_subscription_id = table.Column<Guid>(type: "uuid", nullable: false),
                    integration_exchange_record_id = table.Column<Guid>(type: "uuid", nullable: false),
                    signature_algorithm = table.Column<string>(type: "text", nullable: true),
                    signature_verification_concept_id = table.Column<Guid>(type: "uuid", nullable: true),
                    delivered_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    acknowledged_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    outcome_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_webhook_delivery_evidence", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "webhook_subscriptions",
                schema: "integrations",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    provider_id = table.Column<Guid>(type: "uuid", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    event_type = table.Column<string>(type: "text", nullable: false),
                    callback_url = table.Column<string>(type: "text", nullable: false),
                    secret_ref = table.Column<string>(type: "text", nullable: true),
                    state_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_webhook_subscriptions", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "write_policies",
                schema: "system_ops",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    insert_mode_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    update_mode_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    delete_mode_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    requires_reason = table.Column<bool>(type: "boolean", nullable: true),
                    requires_approval = table.Column<bool>(type: "boolean", nullable: true),
                    max_batch_size = table.Column<int>(type: "integer", nullable: true),
                    dual_control = table.Column<bool>(type: "boolean", nullable: true),
                    state_concept_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_write_policies", x => x.id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "access_policies",
                schema: "authz");

            migrationBuilder.DropTable(
                name: "account_groups",
                schema: "accounting");

            migrationBuilder.DropTable(
                name: "account_link_requests",
                schema: "auth_providers");

            migrationBuilder.DropTable(
                name: "accounts",
                schema: "accounting");

            migrationBuilder.DropTable(
                name: "accounts_history",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "activity_event_schema_definitions",
                schema: "telemetry");

            migrationBuilder.DropTable(
                name: "ad_account_users",
                schema: "ads");

            migrationBuilder.DropTable(
                name: "ad_accounts",
                schema: "ads");

            migrationBuilder.DropTable(
                name: "ad_accounts_history",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "ad_billing_events",
                schema: "ads");

            migrationBuilder.DropTable(
                name: "ad_creatives",
                schema: "ads");

            migrationBuilder.DropTable(
                name: "ad_creatives_history",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "ad_invoice_lines",
                schema: "ads");

            migrationBuilder.DropTable(
                name: "ad_invoices",
                schema: "ads");

            migrationBuilder.DropTable(
                name: "ad_partners",
                schema: "ads");

            migrationBuilder.DropTable(
                name: "ad_placements",
                schema: "ads");

            migrationBuilder.DropTable(
                name: "ad_sets",
                schema: "ads");

            migrationBuilder.DropTable(
                name: "ad_sets_history",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "addresses",
                schema: "common");

            migrationBuilder.DropTable(
                name: "administrator_profiles",
                schema: "profiles");

            migrationBuilder.DropTable(
                name: "ads",
                schema: "ads");

            migrationBuilder.DropTable(
                name: "ads_history",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "allergy_intolerances",
                schema: "clinical");

            migrationBuilder.DropTable(
                name: "allergy_intolerances_history",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "allergy_reactions",
                schema: "clinical");

            migrationBuilder.DropTable(
                name: "analytics_governance_log",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "analytics_subjects",
                schema: "telemetry");

            migrationBuilder.DropTable(
                name: "anonymization_rules",
                schema: "system_ops");

            migrationBuilder.DropTable(
                name: "appointment_bookings",
                schema: "scheduling");

            migrationBuilder.DropTable(
                name: "appointment_bookings_history",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "appointment_reminders",
                schema: "scheduling");

            migrationBuilder.DropTable(
                name: "appointments",
                schema: "clinical");

            migrationBuilder.DropTable(
                name: "artifacts",
                schema: "platform_ops");

            migrationBuilder.DropTable(
                name: "assertion_results",
                schema: "qa_lab");

            migrationBuilder.DropTable(
                name: "asset_depreciations",
                schema: "accounting");

            migrationBuilder.DropTable(
                name: "assets",
                schema: "accounting");

            migrationBuilder.DropTable(
                name: "assets_history",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "attribution_settings",
                schema: "ads");

            migrationBuilder.DropTable(
                name: "audit_log",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "authentication_credentials",
                schema: "iam");

            migrationBuilder.DropTable(
                name: "availability_exceptions",
                schema: "scheduling");

            migrationBuilder.DropTable(
                name: "availability_slots",
                schema: "clinical_ext");

            migrationBuilder.DropTable(
                name: "backup_policies",
                schema: "system_ops");

            migrationBuilder.DropTable(
                name: "bill_lines",
                schema: "billing");

            migrationBuilder.DropTable(
                name: "bills",
                schema: "billing");

            migrationBuilder.DropTable(
                name: "bills_history",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "bookable_slots",
                schema: "scheduling");

            migrationBuilder.DropTable(
                name: "booking_cancellations",
                schema: "scheduling");

            migrationBuilder.DropTable(
                name: "booking_policies",
                schema: "scheduling");

            migrationBuilder.DropTable(
                name: "booking_policies_history",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "booking_reschedules",
                schema: "scheduling");

            migrationBuilder.DropTable(
                name: "branch_memberships",
                schema: "directory");

            migrationBuilder.DropTable(
                name: "branches",
                schema: "directory");

            migrationBuilder.DropTable(
                name: "broker_carrier_agreements",
                schema: "insurance");

            migrationBuilder.DropTable(
                name: "broker_clients",
                schema: "insurance");

            migrationBuilder.DropTable(
                name: "broker_commission_statements",
                schema: "insurance");

            migrationBuilder.DropTable(
                name: "budget_lines",
                schema: "billing");

            migrationBuilder.DropTable(
                name: "budget_schedules",
                schema: "ads");

            migrationBuilder.DropTable(
                name: "budgets",
                schema: "billing");

            migrationBuilder.DropTable(
                name: "business_managers",
                schema: "ads");

            migrationBuilder.DropTable(
                name: "campaigns",
                schema: "ads");

            migrationBuilder.DropTable(
                name: "campaigns_history",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "care_episodes",
                schema: "clinical");

            migrationBuilder.DropTable(
                name: "care_gaps",
                schema: "clinical_ext");

            migrationBuilder.DropTable(
                name: "care_plan_activities",
                schema: "chart");

            migrationBuilder.DropTable(
                name: "care_plans",
                schema: "chart");

            migrationBuilder.DropTable(
                name: "care_plans_history",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "care_spaces",
                schema: "practice");

            migrationBuilder.DropTable(
                name: "care_spaces_history",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "care_team_members",
                schema: "clinical_ext");

            migrationBuilder.DropTable(
                name: "care_teams",
                schema: "clinical_ext");

            migrationBuilder.DropTable(
                name: "care_teams_history",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "catalog_concepts",
                schema: "terminology");

            migrationBuilder.DropTable(
                name: "catalog_import_batches",
                schema: "terminology");

            migrationBuilder.DropTable(
                name: "cds_rules",
                schema: "clinical_ext");

            migrationBuilder.DropTable(
                name: "cds_rules_history",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "chart_template_assignments",
                schema: "chart");

            migrationBuilder.DropTable(
                name: "claim_adjudication_versions",
                schema: "insurance");

            migrationBuilder.DropTable(
                name: "claim_appeal_decisions",
                schema: "insurance");

            migrationBuilder.DropTable(
                name: "claim_disputes",
                schema: "insurance");

            migrationBuilder.DropTable(
                name: "claim_line_adjudications",
                schema: "insurance");

            migrationBuilder.DropTable(
                name: "claim_lines",
                schema: "billing");

            migrationBuilder.DropTable(
                name: "claim_reversals",
                schema: "insurance");

            migrationBuilder.DropTable(
                name: "client_contexts",
                schema: "telemetry");

            migrationBuilder.DropTable(
                name: "clinical_access_grants",
                schema: "authz");

            migrationBuilder.DropTable(
                name: "clinical_alerts",
                schema: "clinical_ext");

            migrationBuilder.DropTable(
                name: "clinical_alerts_history",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "clinical_media",
                schema: "diagnostics");

            migrationBuilder.DropTable(
                name: "clinical_note_headers",
                schema: "chart");

            migrationBuilder.DropTable(
                name: "clinical_note_headers_history",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "clinical_note_signatures",
                schema: "chart");

            migrationBuilder.DropTable(
                name: "clinical_note_versions",
                schema: "chart");

            migrationBuilder.DropTable(
                name: "clinical_units",
                schema: "practice");

            migrationBuilder.DropTable(
                name: "clinical_units_history",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "code_system_versions",
                schema: "terminology");

            migrationBuilder.DropTable(
                name: "code_systems",
                schema: "terminology");

            migrationBuilder.DropTable(
                name: "component_tools",
                schema: "platform_ops");

            migrationBuilder.DropTable(
                name: "concept_designations",
                schema: "terminology");

            migrationBuilder.DropTable(
                name: "concept_maps",
                schema: "terminology");

            migrationBuilder.DropTable(
                name: "concept_properties",
                schema: "terminology");

            migrationBuilder.DropTable(
                name: "concept_relationships",
                schema: "terminology");

            migrationBuilder.DropTable(
                name: "conditions",
                schema: "clinical");

            migrationBuilder.DropTable(
                name: "conditions_history",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "consent_provisions",
                schema: "consent");

            migrationBuilder.DropTable(
                name: "consents",
                schema: "consent");

            migrationBuilder.DropTable(
                name: "consents_history",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "contact_points",
                schema: "common");

            migrationBuilder.DropTable(
                name: "content_reports",
                schema: "community");

            migrationBuilder.DropTable(
                name: "context_agents",
                schema: "health_context");

            migrationBuilder.DropTable(
                name: "context_collection_runs",
                schema: "health_context");

            migrationBuilder.DropTable(
                name: "context_fact_evidence",
                schema: "health_context");

            migrationBuilder.DropTable(
                name: "context_quality_reviews",
                schema: "health_context");

            migrationBuilder.DropTable(
                name: "context_source_observations",
                schema: "health_context");

            migrationBuilder.DropTable(
                name: "contract_documents",
                schema: "erp");

            migrationBuilder.DropTable(
                name: "contract_line_items",
                schema: "erp");

            migrationBuilder.DropTable(
                name: "contract_milestones",
                schema: "erp");

            migrationBuilder.DropTable(
                name: "contract_parties",
                schema: "erp");

            migrationBuilder.DropTable(
                name: "contract_webhook_subscriptions",
                schema: "integrations");

            migrationBuilder.DropTable(
                name: "contracts",
                schema: "erp");

            migrationBuilder.DropTable(
                name: "contracts_history",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "conversion_attributions",
                schema: "ads");

            migrationBuilder.DropTable(
                name: "conversion_events",
                schema: "telemetry");

            migrationBuilder.DropTable(
                name: "coordination_of_benefits",
                schema: "insurance");

            migrationBuilder.DropTable(
                name: "cost_center_maps",
                schema: "accounting");

            migrationBuilder.DropTable(
                name: "cost_centers",
                schema: "accounting");

            migrationBuilder.DropTable(
                name: "country_context_schedules",
                schema: "health_context");

            migrationBuilder.DropTable(
                name: "country_health_context_versions",
                schema: "health_context");

            migrationBuilder.DropTable(
                name: "country_health_contexts",
                schema: "health_context");

            migrationBuilder.DropTable(
                name: "coverage_dependents",
                schema: "insurance");

            migrationBuilder.DropTable(
                name: "coverage_eligibility_requests",
                schema: "insurance");

            migrationBuilder.DropTable(
                name: "coverage_eligibility_responses",
                schema: "insurance");

            migrationBuilder.DropTable(
                name: "creative_assets",
                schema: "ads");

            migrationBuilder.DropTable(
                name: "cross_border_transfer_events",
                schema: "system_ops");

            migrationBuilder.DropTable(
                name: "custom_audiences",
                schema: "ads");

            migrationBuilder.DropTable(
                name: "custom_audiences_history",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "dashboard_widgets",
                schema: "reporting");

            migrationBuilder.DropTable(
                name: "dashboards",
                schema: "reporting");

            migrationBuilder.DropTable(
                name: "data_access_log",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "data_classifications",
                schema: "system_ops");

            migrationBuilder.DropTable(
                name: "data_domains",
                schema: "system_ops");

            migrationBuilder.DropTable(
                name: "data_residency_policies",
                schema: "system_ops");

            migrationBuilder.DropTable(
                name: "dead_letter_jobs",
                schema: "messaging");

            migrationBuilder.DropTable(
                name: "delegated_access_approval_requests");

            migrationBuilder.DropTable(
                name: "delegated_access_audit_log",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "delegated_access_grants");

            migrationBuilder.DropTable(
                name: "delegated_permission_set_items");

            migrationBuilder.DropTable(
                name: "delegated_permission_sets");

            migrationBuilder.DropTable(
                name: "delegation_events");

            migrationBuilder.DropTable(
                name: "delivery_proofs",
                schema: "tracking");

            migrationBuilder.DropTable(
                name: "delivery_receipts",
                schema: "messaging");

            migrationBuilder.DropTable(
                name: "delivery_status_snapshots",
                schema: "ads");

            migrationBuilder.DropTable(
                name: "departments",
                schema: "erp");

            migrationBuilder.DropTable(
                name: "departments_history",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "deployments",
                schema: "platform_ops");

            migrationBuilder.DropTable(
                name: "devices",
                schema: "iam");

            migrationBuilder.DropTable(
                name: "diagnostic_equipment",
                schema: "organization_extensions");

            migrationBuilder.DropTable(
                name: "diagnostic_price_schedules",
                schema: "organization_extensions");

            migrationBuilder.DropTable(
                name: "diagnostic_release_events",
                schema: "diagnostics");

            migrationBuilder.DropTable(
                name: "diagnostic_report_files",
                schema: "diagnostics");

            migrationBuilder.DropTable(
                name: "diagnostic_report_results",
                schema: "diagnostics");

            migrationBuilder.DropTable(
                name: "diagnostic_report_versions",
                schema: "diagnostics");

            migrationBuilder.DropTable(
                name: "diagnostic_reports",
                schema: "clinical");

            migrationBuilder.DropTable(
                name: "diagnostic_reports_history",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "diagnostic_study_components",
                schema: "organization_extensions");

            migrationBuilder.DropTable(
                name: "diagnostic_study_offerings",
                schema: "organization_extensions");

            migrationBuilder.DropTable(
                name: "diagnostic_study_prices",
                schema: "organization_extensions");

            migrationBuilder.DropTable(
                name: "diagnostic_study_prices_history",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "diagnostic_unit_accreditations",
                schema: "organization_extensions");

            migrationBuilder.DropTable(
                name: "diagnostic_unit_practitioner_assignments",
                schema: "organization_extensions");

            migrationBuilder.DropTable(
                name: "diagnostic_unit_sites",
                schema: "organization_extensions");

            migrationBuilder.DropTable(
                name: "diagnostic_unit_specialties",
                schema: "organization_extensions");

            migrationBuilder.DropTable(
                name: "diagnostic_units",
                schema: "organization_extensions");

            migrationBuilder.DropTable(
                name: "document_record_files",
                schema: "chart");

            migrationBuilder.DropTable(
                name: "document_records",
                schema: "chart");

            migrationBuilder.DropTable(
                name: "document_records_history",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "domain_events",
                schema: "messaging");

            migrationBuilder.DropTable(
                name: "draft_records",
                schema: "system_ops");

            migrationBuilder.DropTable(
                name: "drug_interactions",
                schema: "clinical_ext");

            migrationBuilder.DropTable(
                name: "dsar_requests",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "dynamic_enum_bindings",
                schema: "system_context");

            migrationBuilder.DropTable(
                name: "dynamic_enum_definitions",
                schema: "system_context");

            migrationBuilder.DropTable(
                name: "dynamic_enum_options",
                schema: "system_context");

            migrationBuilder.DropTable(
                name: "dynamic_enum_versions",
                schema: "system_context");

            migrationBuilder.DropTable(
                name: "dynamic_field_definitions",
                schema: "forms");

            migrationBuilder.DropTable(
                name: "dynamic_field_sections",
                schema: "forms");

            migrationBuilder.DropTable(
                name: "emergency_staff_profiles",
                schema: "profiles");

            migrationBuilder.DropTable(
                name: "employee_assignments",
                schema: "erp");

            migrationBuilder.DropTable(
                name: "employee_payments",
                schema: "accounting");

            migrationBuilder.DropTable(
                name: "employees",
                schema: "accounting");

            migrationBuilder.DropTable(
                name: "employer_groups",
                schema: "insurance");

            migrationBuilder.DropTable(
                name: "employment_records",
                schema: "erp");

            migrationBuilder.DropTable(
                name: "employment_records_history",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "encounter_locations",
                schema: "clinical");

            migrationBuilder.DropTable(
                name: "encounter_participants",
                schema: "clinical");

            migrationBuilder.DropTable(
                name: "encounters",
                schema: "clinical");

            migrationBuilder.DropTable(
                name: "entity_registry",
                schema: "system_ops");

            migrationBuilder.DropTable(
                name: "eta_estimates",
                schema: "tracking");

            migrationBuilder.DropTable(
                name: "event_deliveries",
                schema: "messaging");

            migrationBuilder.DropTable(
                name: "event_subscriptions",
                schema: "messaging");

            migrationBuilder.DropTable(
                name: "event_subscriptions_history",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "exchange_rates",
                schema: "billing");

            migrationBuilder.DropTable(
                name: "extension_target_policies",
                schema: "forms");

            migrationBuilder.DropTable(
                name: "external_providers",
                schema: "integrations");

            migrationBuilder.DropTable(
                name: "facility_licenses",
                schema: "organization_extensions");

            migrationBuilder.DropTable(
                name: "family_member_history",
                schema: "clinical_ext");

            migrationBuilder.DropTable(
                name: "federated_identities",
                schema: "auth_providers");

            migrationBuilder.DropTable(
                name: "federated_identities_history",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "federated_login_attempts",
                schema: "auth_providers");

            migrationBuilder.DropTable(
                name: "field_assignments",
                schema: "forms");

            migrationBuilder.DropTable(
                name: "field_definition_localizations",
                schema: "forms");

            migrationBuilder.DropTable(
                name: "field_definition_set_versions",
                schema: "forms");

            migrationBuilder.DropTable(
                name: "field_definition_sets",
                schema: "forms");

            migrationBuilder.DropTable(
                name: "field_dependencies",
                schema: "forms");

            migrationBuilder.DropTable(
                name: "field_permissions",
                schema: "authz");

            migrationBuilder.DropTable(
                name: "field_registry",
                schema: "system_ops");

            migrationBuilder.DropTable(
                name: "field_schema_migrations",
                schema: "forms");

            migrationBuilder.DropTable(
                name: "field_set_members",
                schema: "forms");

            migrationBuilder.DropTable(
                name: "field_validation_rules",
                schema: "forms");

            migrationBuilder.DropTable(
                name: "field_value_access_rules",
                schema: "forms");

            migrationBuilder.DropTable(
                name: "field_value_audit",
                schema: "forms");

            migrationBuilder.DropTable(
                name: "field_value_provenance",
                schema: "forms");

            migrationBuilder.DropTable(
                name: "field_values",
                schema: "forms");

            migrationBuilder.DropTable(
                name: "file_derivatives",
                schema: "common");

            migrationBuilder.DropTable(
                name: "file_links",
                schema: "common");

            migrationBuilder.DropTable(
                name: "file_versions",
                schema: "common");

            migrationBuilder.DropTable(
                name: "files",
                schema: "common");

            migrationBuilder.DropTable(
                name: "financial_kpi_snapshots",
                schema: "billing");

            migrationBuilder.DropTable(
                name: "fiscal_periods",
                schema: "accounting");

            migrationBuilder.DropTable(
                name: "fiscal_years",
                schema: "accounting");

            migrationBuilder.DropTable(
                name: "form_instances",
                schema: "forms");

            migrationBuilder.DropTable(
                name: "funnel_definitions",
                schema: "telemetry");

            migrationBuilder.DropTable(
                name: "funnel_steps",
                schema: "telemetry");

            migrationBuilder.DropTable(
                name: "gateway_connections",
                schema: "payments");

            migrationBuilder.DropTable(
                name: "gateway_settlements",
                schema: "payments");

            migrationBuilder.DropTable(
                name: "geofence_events",
                schema: "geo");

            migrationBuilder.DropTable(
                name: "geofences",
                schema: "geo");

            migrationBuilder.DropTable(
                name: "governance_change_log",
                schema: "system_ops");

            migrationBuilder.DropTable(
                name: "health_check_runs",
                schema: "platform_ops");

            migrationBuilder.DropTable(
                name: "health_checks",
                schema: "platform_ops");

            migrationBuilder.DropTable(
                name: "health_context_facts",
                schema: "health_context");

            migrationBuilder.DropTable(
                name: "health_context_sources",
                schema: "health_context");

            migrationBuilder.DropTable(
                name: "health_incidents",
                schema: "platform_ops");

            migrationBuilder.DropTable(
                name: "health_practitioner_profiles",
                schema: "profiles");

            migrationBuilder.DropTable(
                name: "health_practitioner_profiles_history",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "healthcare_services",
                schema: "practice");

            migrationBuilder.DropTable(
                name: "hospital_service_lines",
                schema: "organization_extensions");

            migrationBuilder.DropTable(
                name: "hospitals",
                schema: "organization_extensions");

            migrationBuilder.DropTable(
                name: "identifiers",
                schema: "common");

            migrationBuilder.DropTable(
                name: "identity_assertions",
                schema: "identity_assurance");

            migrationBuilder.DropTable(
                name: "identity_authorities",
                schema: "identity_assurance");

            migrationBuilder.DropTable(
                name: "identity_authority_endpoints",
                schema: "identity_assurance");

            migrationBuilder.DropTable(
                name: "identity_check_results",
                schema: "identity_assurance");

            migrationBuilder.DropTable(
                name: "identity_checks",
                schema: "identity_assurance");

            migrationBuilder.DropTable(
                name: "identity_evidence_records",
                schema: "identity_assurance");

            migrationBuilder.DropTable(
                name: "identity_fraud_signals",
                schema: "identity_assurance");

            migrationBuilder.DropTable(
                name: "identity_manual_review_cases",
                schema: "identity_assurance");

            migrationBuilder.DropTable(
                name: "identity_providers",
                schema: "auth_providers");

            migrationBuilder.DropTable(
                name: "identity_providers_history",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "identity_verification_access_log",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "identity_verification_attempts",
                schema: "identity_assurance");

            migrationBuilder.DropTable(
                name: "identity_verification_cases",
                schema: "identity_assurance");

            migrationBuilder.DropTable(
                name: "identity_verification_policies",
                schema: "identity_assurance");

            migrationBuilder.DropTable(
                name: "imaging_endpoints",
                schema: "diagnostics");

            migrationBuilder.DropTable(
                name: "imaging_instances",
                schema: "diagnostics");

            migrationBuilder.DropTable(
                name: "imaging_series",
                schema: "diagnostics");

            migrationBuilder.DropTable(
                name: "imaging_studies",
                schema: "diagnostics");

            migrationBuilder.DropTable(
                name: "imaging_studies_history",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "immunization_schedules",
                schema: "clinical_ext");

            migrationBuilder.DropTable(
                name: "immunizations",
                schema: "clinical");

            migrationBuilder.DropTable(
                name: "inbound_messages",
                schema: "integrations");

            migrationBuilder.DropTable(
                name: "inbound_messages_history",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "infrastructure_items",
                schema: "accounting");

            migrationBuilder.DropTable(
                name: "insights_daily",
                schema: "ads");

            migrationBuilder.DropTable(
                name: "insurance_brokers",
                schema: "insurance");

            migrationBuilder.DropTable(
                name: "insurance_carriers",
                schema: "insurance");

            migrationBuilder.DropTable(
                name: "insurance_claim_lines",
                schema: "insurance");

            migrationBuilder.DropTable(
                name: "insurance_claims",
                schema: "billing");

            migrationBuilder.DropTable(
                name: "insurance_claims",
                schema: "insurance");

            migrationBuilder.DropTable(
                name: "insurance_claims_history",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "insurance_decision_access_log",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "insurance_plan_benefits",
                schema: "insurance");

            migrationBuilder.DropTable(
                name: "insurance_plans",
                schema: "insurance");

            migrationBuilder.DropTable(
                name: "insurance_products",
                schema: "insurance");

            migrationBuilder.DropTable(
                name: "insurance_reconciliation_batches",
                schema: "insurance");

            migrationBuilder.DropTable(
                name: "insurance_reconciliation_items",
                schema: "insurance");

            migrationBuilder.DropTable(
                name: "insurance_representative_profiles",
                schema: "profiles");

            migrationBuilder.DropTable(
                name: "integration_auth_profiles",
                schema: "integrations");

            migrationBuilder.DropTable(
                name: "integration_contract_versions",
                schema: "integrations");

            migrationBuilder.DropTable(
                name: "integration_contracts",
                schema: "integrations");

            migrationBuilder.DropTable(
                name: "integration_endpoints",
                schema: "integrations");

            migrationBuilder.DropTable(
                name: "integration_endpoints_history",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "integration_exchange_attempts",
                schema: "integrations");

            migrationBuilder.DropTable(
                name: "integration_exchange_records",
                schema: "integrations");

            migrationBuilder.DropTable(
                name: "integration_field_mappings",
                schema: "integrations");

            migrationBuilder.DropTable(
                name: "integration_idempotency_records",
                schema: "integrations");

            migrationBuilder.DropTable(
                name: "integration_sync_cursors",
                schema: "integrations");

            migrationBuilder.DropTable(
                name: "inventory_count_lines",
                schema: "pharmacy");

            migrationBuilder.DropTable(
                name: "inventory_count_sessions",
                schema: "pharmacy");

            migrationBuilder.DropTable(
                name: "inventory_items",
                schema: "clinical_ext");

            migrationBuilder.DropTable(
                name: "inventory_ledger_entries",
                schema: "pharmacy");

            migrationBuilder.DropTable(
                name: "inventory_locations",
                schema: "pharmacy");

            migrationBuilder.DropTable(
                name: "inventory_lots",
                schema: "pharmacy");

            migrationBuilder.DropTable(
                name: "inventory_movements",
                schema: "clinical_ext");

            migrationBuilder.DropTable(
                name: "inventory_recall_holds",
                schema: "pharmacy");

            migrationBuilder.DropTable(
                name: "inventory_reservation_lines",
                schema: "pharmacy");

            migrationBuilder.DropTable(
                name: "inventory_reservations",
                schema: "pharmacy");

            migrationBuilder.DropTable(
                name: "inventory_serials",
                schema: "pharmacy");

            migrationBuilder.DropTable(
                name: "inventory_stock_positions",
                schema: "pharmacy");

            migrationBuilder.DropTable(
                name: "invoice_lines",
                schema: "billing");

            migrationBuilder.DropTable(
                name: "invoices",
                schema: "billing");

            migrationBuilder.DropTable(
                name: "invoices_history",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "journal_transactions",
                schema: "accounting");

            migrationBuilder.DropTable(
                name: "journal_transactions_history",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "jurisdiction_authorizations",
                schema: "profiles");

            migrationBuilder.DropTable(
                name: "jurisdiction_authorizations_history",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "ledger_entries",
                schema: "accounting");

            migrationBuilder.DropTable(
                name: "legal_holds",
                schema: "system_ops");

            migrationBuilder.DropTable(
                name: "liabilities",
                schema: "accounting");

            migrationBuilder.DropTable(
                name: "liabilities_history",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "liability_payments",
                schema: "accounting");

            migrationBuilder.DropTable(
                name: "location_pings",
                schema: "geo");

            migrationBuilder.DropTable(
                name: "media_annotations",
                schema: "diagnostics");

            migrationBuilder.DropTable(
                name: "medication_dispensation_lines",
                schema: "pharmacy");

            migrationBuilder.DropTable(
                name: "medication_dispensations",
                schema: "pharmacy");

            migrationBuilder.DropTable(
                name: "medication_records",
                schema: "clinical");

            migrationBuilder.DropTable(
                name: "medication_requests",
                schema: "clinical");

            migrationBuilder.DropTable(
                name: "medication_requests_history",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "message_channels",
                schema: "messaging");

            migrationBuilder.DropTable(
                name: "message_queues",
                schema: "messaging");

            migrationBuilder.DropTable(
                name: "message_responses",
                schema: "integrations");

            migrationBuilder.DropTable(
                name: "message_retries",
                schema: "integrations");

            migrationBuilder.DropTable(
                name: "message_retries_history",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "message_templates",
                schema: "messaging");

            migrationBuilder.DropTable(
                name: "message_templates_history",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "messaging_providers",
                schema: "messaging");

            migrationBuilder.DropTable(
                name: "mfa_factors",
                schema: "iam");

            migrationBuilder.DropTable(
                name: "milestone_definitions",
                schema: "tracking");

            migrationBuilder.DropTable(
                name: "moderation_events",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "network_provider_memberships",
                schema: "insurance");

            migrationBuilder.DropTable(
                name: "note_release_events",
                schema: "chart");

            migrationBuilder.DropTable(
                name: "notification_deliveries",
                schema: "messaging");

            migrationBuilder.DropTable(
                name: "notification_requests",
                schema: "messaging");

            migrationBuilder.DropTable(
                name: "notifications",
                schema: "clinical_ext");

            migrationBuilder.DropTable(
                name: "observation_components",
                schema: "clinical");

            migrationBuilder.DropTable(
                name: "observation_specimens",
                schema: "diagnostics");

            migrationBuilder.DropTable(
                name: "observations",
                schema: "clinical");

            migrationBuilder.DropTable(
                name: "order_set_items",
                schema: "clinical_ext");

            migrationBuilder.DropTable(
                name: "order_sets",
                schema: "clinical_ext");

            migrationBuilder.DropTable(
                name: "order_sets_history",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "organization_affiliations",
                schema: "organization_extensions");

            migrationBuilder.DropTable(
                name: "organization_affiliations_history",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "organization_data_boundaries",
                schema: "organization_extensions");

            migrationBuilder.DropTable(
                name: "organization_user_assignments");

            migrationBuilder.DropTable(
                name: "outbound_messages",
                schema: "integrations");

            migrationBuilder.DropTable(
                name: "outbound_messages_history",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "outbox_messages",
                schema: "messaging");

            migrationBuilder.DropTable(
                name: "partner_relationships",
                schema: "ads");

            migrationBuilder.DropTable(
                name: "patient_content_access_log",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "patient_coverages",
                schema: "insurance");

            migrationBuilder.DropTable(
                name: "patient_explanations_of_benefit",
                schema: "insurance");

            migrationBuilder.DropTable(
                name: "patient_identity_links",
                schema: "profiles");

            migrationBuilder.DropTable(
                name: "patient_identity_links_history",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "patient_merge_events",
                schema: "profiles");

            migrationBuilder.DropTable(
                name: "patient_portal_proxies",
                schema: "profiles");

            migrationBuilder.DropTable(
                name: "patient_profiles",
                schema: "profiles");

            migrationBuilder.DropTable(
                name: "patient_profiles_history",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "patient_statements",
                schema: "billing");

            migrationBuilder.DropTable(
                name: "payment_disputes",
                schema: "payments");

            migrationBuilder.DropTable(
                name: "payment_gateways",
                schema: "payments");

            migrationBuilder.DropTable(
                name: "payment_intents",
                schema: "payments");

            migrationBuilder.DropTable(
                name: "payment_intents_history",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "payment_methods",
                schema: "payments");

            migrationBuilder.DropTable(
                name: "payment_methods_history",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "payment_transactions",
                schema: "payments");

            migrationBuilder.DropTable(
                name: "payment_transactions_history",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "payment_webhook_events",
                schema: "payments");

            migrationBuilder.DropTable(
                name: "payments_made",
                schema: "billing");

            migrationBuilder.DropTable(
                name: "payments_received",
                schema: "billing");

            migrationBuilder.DropTable(
                name: "payout_items",
                schema: "payments");

            migrationBuilder.DropTable(
                name: "payouts",
                schema: "payments");

            migrationBuilder.DropTable(
                name: "payouts_history",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "performance_reviews",
                schema: "erp");

            migrationBuilder.DropTable(
                name: "permission_categories",
                schema: "authz");

            migrationBuilder.DropTable(
                name: "permissions",
                schema: "authz");

            migrationBuilder.DropTable(
                name: "pharmacies",
                schema: "pharmacy");

            migrationBuilder.DropTable(
                name: "pharmacy_external_product_mappings",
                schema: "pharmacy");

            migrationBuilder.DropTable(
                name: "pharmacy_goods_receipt_lines",
                schema: "pharmacy");

            migrationBuilder.DropTable(
                name: "pharmacy_goods_receipts",
                schema: "pharmacy");

            migrationBuilder.DropTable(
                name: "pharmacy_integration_connections",
                schema: "pharmacy");

            migrationBuilder.DropTable(
                name: "pharmacy_inventory_access_log",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "pharmacy_inventory_sync_batches",
                schema: "pharmacy");

            migrationBuilder.DropTable(
                name: "pharmacy_inventory_sync_items",
                schema: "pharmacy");

            migrationBuilder.DropTable(
                name: "pharmacy_licenses",
                schema: "pharmacy");

            migrationBuilder.DropTable(
                name: "pharmacy_price_lists",
                schema: "pharmacy");

            migrationBuilder.DropTable(
                name: "pharmacy_product_identifiers",
                schema: "pharmacy");

            migrationBuilder.DropTable(
                name: "pharmacy_product_prices",
                schema: "pharmacy");

            migrationBuilder.DropTable(
                name: "pharmacy_product_prices_history",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "pharmacy_products",
                schema: "pharmacy");

            migrationBuilder.DropTable(
                name: "pharmacy_purchase_order_lines",
                schema: "pharmacy");

            migrationBuilder.DropTable(
                name: "pharmacy_purchase_orders",
                schema: "pharmacy");

            migrationBuilder.DropTable(
                name: "pharmacy_sites",
                schema: "pharmacy");

            migrationBuilder.DropTable(
                name: "pharmacy_suppliers",
                schema: "pharmacy");

            migrationBuilder.DropTable(
                name: "physical_exam_findings",
                schema: "chart");

            migrationBuilder.DropTable(
                name: "pixel_events",
                schema: "ads");

            migrationBuilder.DropTable(
                name: "portal_surfaces",
                schema: "read_models");

            migrationBuilder.DropTable(
                name: "portal_view_bindings",
                schema: "read_models");

            migrationBuilder.DropTable(
                name: "positions",
                schema: "erp");

            migrationBuilder.DropTable(
                name: "positions_history",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "post_comments",
                schema: "community");

            migrationBuilder.DropTable(
                name: "post_media",
                schema: "community");

            migrationBuilder.DropTable(
                name: "post_reactions",
                schema: "community");

            migrationBuilder.DropTable(
                name: "practice_accreditations",
                schema: "practice");

            migrationBuilder.DropTable(
                name: "practice_settings",
                schema: "practice");

            migrationBuilder.DropTable(
                name: "practice_sites",
                schema: "practice");

            migrationBuilder.DropTable(
                name: "practice_sites_history",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "practices",
                schema: "practice");

            migrationBuilder.DropTable(
                name: "practices_history",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "practitioner_delegate_assignments");

            migrationBuilder.DropTable(
                name: "practitioner_languages",
                schema: "profiles");

            migrationBuilder.DropTable(
                name: "practitioner_role_assignments",
                schema: "practice");

            migrationBuilder.DropTable(
                name: "practitioner_role_assignments_history",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "practitioner_schedules",
                schema: "clinical_ext");

            migrationBuilder.DropTable(
                name: "practitioner_specialties",
                schema: "profiles");

            migrationBuilder.DropTable(
                name: "practitioner_support_assignments",
                schema: "practice");

            migrationBuilder.DropTable(
                name: "prior_authorization_determinations",
                schema: "insurance");

            migrationBuilder.DropTable(
                name: "prior_authorization_items",
                schema: "insurance");

            migrationBuilder.DropTable(
                name: "prior_authorization_requests",
                schema: "insurance");

            migrationBuilder.DropTable(
                name: "procedures",
                schema: "clinical");

            migrationBuilder.DropTable(
                name: "professional_credentials",
                schema: "profiles");

            migrationBuilder.DropTable(
                name: "professional_credentials_history",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "profile_follows",
                schema: "community");

            migrationBuilder.DropTable(
                name: "provider_attribute_mappings",
                schema: "auth_providers");

            migrationBuilder.DropTable(
                name: "provider_channel_configs",
                schema: "messaging");

            migrationBuilder.DropTable(
                name: "provider_channel_configs_history",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "provider_connections",
                schema: "integrations");

            migrationBuilder.DropTable(
                name: "provider_connections_history",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "provider_credentials",
                schema: "integrations");

            migrationBuilder.DropTable(
                name: "provider_networks",
                schema: "insurance");

            migrationBuilder.DropTable(
                name: "provider_operator_profiles",
                schema: "profiles");

            migrationBuilder.DropTable(
                name: "provider_protocol_configs",
                schema: "auth_providers");

            migrationBuilder.DropTable(
                name: "provider_protocol_configs_history",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "provider_signing_keys",
                schema: "auth_providers");

            migrationBuilder.DropTable(
                name: "provider_tenant_bindings",
                schema: "auth_providers");

            migrationBuilder.DropTable(
                name: "provider_tenant_bindings_history",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "provisioning_rules",
                schema: "auth_providers");

            migrationBuilder.DropTable(
                name: "public_profiles",
                schema: "community");

            migrationBuilder.DropTable(
                name: "public_profiles_history",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "purchases",
                schema: "accounting");

            migrationBuilder.DropTable(
                name: "queued_jobs",
                schema: "messaging");

            migrationBuilder.DropTable(
                name: "rating_aggregates",
                schema: "community");

            migrationBuilder.DropTable(
                name: "read_model_definitions",
                schema: "read_models");

            migrationBuilder.DropTable(
                name: "read_model_dependencies",
                schema: "read_models");

            migrationBuilder.DropTable(
                name: "read_model_refresh_runs",
                schema: "read_models");

            migrationBuilder.DropTable(
                name: "recipient_preferences",
                schema: "messaging");

            migrationBuilder.DropTable(
                name: "record_revisions",
                schema: "system_ops");

            migrationBuilder.DropTable(
                name: "reference_ranges",
                schema: "clinical_ext");

            migrationBuilder.DropTable(
                name: "referrals",
                schema: "clinical_ext");

            migrationBuilder.DropTable(
                name: "referrals_history",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "refresh_tokens",
                schema: "iam");

            migrationBuilder.DropTable(
                name: "refunds",
                schema: "payments");

            migrationBuilder.DropTable(
                name: "reimbursements",
                schema: "billing");

            migrationBuilder.DropTable(
                name: "related_persons",
                schema: "profiles");

            migrationBuilder.DropTable(
                name: "report_columns",
                schema: "reporting");

            migrationBuilder.DropTable(
                name: "report_data_sources",
                schema: "reporting");

            migrationBuilder.DropTable(
                name: "report_definitions",
                schema: "reporting");

            migrationBuilder.DropTable(
                name: "report_definitions_history",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "report_distributions",
                schema: "reporting");

            migrationBuilder.DropTable(
                name: "report_executions",
                schema: "reporting");

            migrationBuilder.DropTable(
                name: "report_parameters",
                schema: "reporting");

            migrationBuilder.DropTable(
                name: "report_schedules",
                schema: "reporting");

            migrationBuilder.DropTable(
                name: "report_schedules_history",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "report_snapshots",
                schema: "reporting");

            migrationBuilder.DropTable(
                name: "report_subscriptions",
                schema: "reporting");

            migrationBuilder.DropTable(
                name: "report_versions",
                schema: "reporting");

            migrationBuilder.DropTable(
                name: "request_payloads",
                schema: "qa_lab");

            migrationBuilder.DropTable(
                name: "resource_scope_grants",
                schema: "authz");

            migrationBuilder.DropTable(
                name: "response_payloads",
                schema: "qa_lab");

            migrationBuilder.DropTable(
                name: "restore_test_runs",
                schema: "system_ops");

            migrationBuilder.DropTable(
                name: "retention_executions",
                schema: "system_ops");

            migrationBuilder.DropTable(
                name: "retention_policies",
                schema: "system_ops");

            migrationBuilder.DropTable(
                name: "review_dimension_scores",
                schema: "community");

            migrationBuilder.DropTable(
                name: "review_responses",
                schema: "community");

            migrationBuilder.DropTable(
                name: "role_permissions",
                schema: "authz");

            migrationBuilder.DropTable(
                name: "roles",
                schema: "authz");

            migrationBuilder.DropTable(
                name: "run_artifacts",
                schema: "qa_lab");

            migrationBuilder.DropTable(
                name: "sales",
                schema: "accounting");

            migrationBuilder.DropTable(
                name: "schedulable_resources",
                schema: "scheduling");

            migrationBuilder.DropTable(
                name: "schedule_rules",
                schema: "scheduling");

            migrationBuilder.DropTable(
                name: "schedule_templates",
                schema: "scheduling");

            migrationBuilder.DropTable(
                name: "schedule_templates_history",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "secretary_profiles",
                schema: "profiles");

            migrationBuilder.DropTable(
                name: "security_events",
                schema: "iam");

            migrationBuilder.DropTable(
                name: "service_catalog",
                schema: "billing");

            migrationBuilder.DropTable(
                name: "service_components",
                schema: "platform_ops");

            migrationBuilder.DropTable(
                name: "service_requests",
                schema: "clinical");

            migrationBuilder.DropTable(
                name: "service_reviews",
                schema: "community");

            migrationBuilder.DropTable(
                name: "service_reviews_history",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "session_journeys",
                schema: "telemetry");

            migrationBuilder.DropTable(
                name: "sessions",
                schema: "iam");

            migrationBuilder.DropTable(
                name: "settlement_lines",
                schema: "payments");

            migrationBuilder.DropTable(
                name: "shipment_handoffs",
                schema: "tracking");

            migrationBuilder.DropTable(
                name: "shipments",
                schema: "tracking");

            migrationBuilder.DropTable(
                name: "shipments_history",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "slot_holds",
                schema: "scheduling");

            migrationBuilder.DropTable(
                name: "social_history",
                schema: "clinical_ext");

            migrationBuilder.DropTable(
                name: "social_posts",
                schema: "community");

            migrationBuilder.DropTable(
                name: "social_posts_history",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "specialty_chart_templates",
                schema: "chart");

            migrationBuilder.DropTable(
                name: "specimen_processing_steps",
                schema: "diagnostics");

            migrationBuilder.DropTable(
                name: "specimens",
                schema: "diagnostics");

            migrationBuilder.DropTable(
                name: "system_context_bindings",
                schema: "system_context");

            migrationBuilder.DropTable(
                name: "system_context_inputs",
                schema: "system_context");

            migrationBuilder.DropTable(
                name: "system_context_refresh_runs",
                schema: "system_context");

            migrationBuilder.DropTable(
                name: "system_context_versions",
                schema: "system_context");

            migrationBuilder.DropTable(
                name: "system_contexts",
                schema: "system_context");

            migrationBuilder.DropTable(
                name: "targeting_specs",
                schema: "ads");

            migrationBuilder.DropTable(
                name: "tax_codes",
                schema: "billing");

            migrationBuilder.DropTable(
                name: "tax_periods",
                schema: "billing");

            migrationBuilder.DropTable(
                name: "tenant_catalog_policies",
                schema: "terminology");

            migrationBuilder.DropTable(
                name: "tenant_concept_config",
                schema: "terminology");

            migrationBuilder.DropTable(
                name: "tenant_memberships",
                schema: "directory");

            migrationBuilder.DropTable(
                name: "tenant_residency_bindings",
                schema: "system_ops");

            migrationBuilder.DropTable(
                name: "tenants",
                schema: "directory");

            migrationBuilder.DropTable(
                name: "tenants_history",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "terminology_sources",
                schema: "terminology");

            migrationBuilder.DropTable(
                name: "test_assertions",
                schema: "qa_lab");

            migrationBuilder.DropTable(
                name: "test_case_results",
                schema: "qa_lab");

            migrationBuilder.DropTable(
                name: "test_cases",
                schema: "qa_lab");

            migrationBuilder.DropTable(
                name: "test_cases_history",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "test_defects",
                schema: "qa_lab");

            migrationBuilder.DropTable(
                name: "test_environments",
                schema: "qa_lab");

            migrationBuilder.DropTable(
                name: "test_fixtures",
                schema: "qa_lab");

            migrationBuilder.DropTable(
                name: "test_runs",
                schema: "qa_lab");

            migrationBuilder.DropTable(
                name: "test_schedules",
                schema: "qa_lab");

            migrationBuilder.DropTable(
                name: "test_suites",
                schema: "qa_lab");

            migrationBuilder.DropTable(
                name: "test_suites_history",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "time_off_requests",
                schema: "erp");

            migrationBuilder.DropTable(
                name: "tool_registry",
                schema: "platform_ops");

            migrationBuilder.DropTable(
                name: "trackable_subjects",
                schema: "tracking");

            migrationBuilder.DropTable(
                name: "trackable_subjects_history",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "tracked_subjects",
                schema: "geo");

            migrationBuilder.DropTable(
                name: "tracking_carriers",
                schema: "tracking");

            migrationBuilder.DropTable(
                name: "tracking_consents",
                schema: "telemetry");

            migrationBuilder.DropTable(
                name: "tracking_disclosure_acceptances",
                schema: "telemetry");

            migrationBuilder.DropTable(
                name: "tracking_disclosure_versions",
                schema: "telemetry");

            migrationBuilder.DropTable(
                name: "tracking_events",
                schema: "tracking");

            migrationBuilder.DropTable(
                name: "tracking_pixels",
                schema: "ads");

            migrationBuilder.DropTable(
                name: "tracking_purpose_definitions",
                schema: "telemetry");

            migrationBuilder.DropTable(
                name: "tracking_sessions",
                schema: "geo");

            migrationBuilder.DropTable(
                name: "transaction_files",
                schema: "accounting");

            migrationBuilder.DropTable(
                name: "trips",
                schema: "geo");

            migrationBuilder.DropTable(
                name: "user_activity_event_properties",
                schema: "telemetry");

            migrationBuilder.DropTable(
                name: "user_activity_events",
                schema: "telemetry");

            migrationBuilder.DropTable(
                name: "user_global_roles",
                schema: "iam");

            migrationBuilder.DropTable(
                name: "user_permission_grants",
                schema: "authz");

            migrationBuilder.DropTable(
                name: "user_profiles",
                schema: "profiles");

            migrationBuilder.DropTable(
                name: "user_role_assignments",
                schema: "authz");

            migrationBuilder.DropTable(
                name: "users",
                schema: "iam");

            migrationBuilder.DropTable(
                name: "users_history",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "value_set_members",
                schema: "terminology");

            migrationBuilder.DropTable(
                name: "value_set_rules",
                schema: "terminology");

            migrationBuilder.DropTable(
                name: "value_set_versions",
                schema: "terminology");

            migrationBuilder.DropTable(
                name: "value_sets",
                schema: "terminology");

            migrationBuilder.DropTable(
                name: "vendors",
                schema: "billing");

            migrationBuilder.DropTable(
                name: "virtual_encounters",
                schema: "clinical_ext");

            migrationBuilder.DropTable(
                name: "waitlist_entries",
                schema: "scheduling");

            migrationBuilder.DropTable(
                name: "web_vitals",
                schema: "telemetry");

            migrationBuilder.DropTable(
                name: "webhook_delivery_evidence",
                schema: "integrations");

            migrationBuilder.DropTable(
                name: "webhook_subscriptions",
                schema: "integrations");

            migrationBuilder.DropTable(
                name: "write_policies",
                schema: "system_ops");
        }
    }
}

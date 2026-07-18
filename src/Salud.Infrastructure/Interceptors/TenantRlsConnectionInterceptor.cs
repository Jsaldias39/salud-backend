using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Salud.Infrastructure.Interceptors;

/// <summary>
/// Fija la variable de sesión que consumen las políticas Row-Level Security por tenant (regla §2/§3).
/// Al abrir cada conexión ejecuta <c>SET app.tenant_id = '...'</c>; las políticas RLS de PostgreSQL
/// (definidas en db/migrations) filtran por <c>current_setting('app.tenant_id')</c>.
///
/// TODO(RLS): las POLÍTICAS RLS en sí son una DECISIÓN FÍSICA ABIERTA (§5) y se escriben a mano en SQL;
/// este interceptor solo provee el contexto de tenant. El proveedor del tenant actual (del token/JWT)
/// se inyecta vía <see cref="ITenantContext"/> — implementación en la capa de aplicación.
/// </summary>
public sealed class TenantRlsConnectionInterceptor : DbConnectionInterceptor
{
    private readonly ITenantContext _tenant;

    public TenantRlsConnectionInterceptor(ITenantContext tenant) => _tenant = tenant;

    public override void ConnectionOpened(DbConnection connection, ConnectionEndEventData eventData)
    {
        ApplyTenant(connection);
        base.ConnectionOpened(connection, eventData);
    }

    public override async Task ConnectionOpenedAsync(
        DbConnection connection, ConnectionEndEventData eventData, CancellationToken cancellationToken = default)
    {
        await ApplyTenantAsync(connection, cancellationToken);
        await base.ConnectionOpenedAsync(connection, eventData, cancellationToken);
    }

    private void ApplyTenant(DbConnection connection)
    {
        var tenantId = _tenant.CurrentTenantId;
        if (tenantId is null) return; // conexiones sin tenant (jobs de sistema) — RLS debe contemplarlo.
        using var cmd = connection.CreateCommand();
        // set_config con parámetro evita inyección; is_local=false = dura toda la sesión/conexión.
        cmd.CommandText = "SELECT set_config('app.tenant_id', @tenant, false)";
        var p = cmd.CreateParameter();
        p.ParameterName = "tenant";
        p.Value = tenantId.ToString();
        cmd.Parameters.Add(p);
        cmd.ExecuteNonQuery();
    }

    private async Task ApplyTenantAsync(DbConnection connection, CancellationToken ct)
    {
        var tenantId = _tenant.CurrentTenantId;
        if (tenantId is null) return;
        await using var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT set_config('app.tenant_id', @tenant, false)";
        var p = cmd.CreateParameter();
        p.ParameterName = "tenant";
        p.Value = tenantId.ToString();
        cmd.Parameters.Add(p);
        await cmd.ExecuteNonQueryAsync(ct);
    }
}

/// <summary>Provee el tenant actual (desde el token/JWT). Implementar en la capa de aplicación.</summary>
public interface ITenantContext
{
    Guid? CurrentTenantId { get; }
}
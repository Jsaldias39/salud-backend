using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Salud.Domain.Common;

namespace Salud.Infrastructure.Interceptors;

/// <summary>
/// Guarda de aplicación para el estereotipo &lt;&lt;LOG&gt;&gt; / &lt;&lt;APPEND_ONLY&gt;&gt; (regla §2):
/// las entidades <see cref="IAppendOnly"/> solo admiten INSERT; nunca UPDATE ni DELETE.
///
/// Esto es la barrera en la capa ORM. La barrera DEFINITIVA es física (trigger/regla + permisos en la BD)
/// y está marcada como TODO en db/migrations (no se puede confiar solo en la app).
/// </summary>
public sealed class AppendOnlyGuardInterceptor : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(
        DbContextEventData eventData, InterceptionResult<int> result)
    {
        Guard(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData, InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        Guard(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private static void Guard(DbContext? ctx)
    {
        if (ctx is null) return;
        foreach (var entry in ctx.ChangeTracker.Entries())
        {
            if (entry.Entity is IAppendOnly &&
                (entry.State == EntityState.Modified || entry.State == EntityState.Deleted))
            {
                throw new InvalidOperationException(
                    $"Entidad append-only '{entry.Entity.GetType().Name}' no admite " +
                    $"{entry.State}. Solo INSERT (regla §2, <<LOG>>/<<APPEND_ONLY>>).");
            }
        }
    }
}
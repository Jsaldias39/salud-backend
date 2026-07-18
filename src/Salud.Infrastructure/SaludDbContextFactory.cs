using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Salud.Infrastructure.Interceptors;

namespace Salud.Infrastructure;

/// <summary>
/// Factory de diseño para `dotnet ef migrations add` / `database update`.
/// Cadena de conexión desde la variable de entorno SALUD_DB (o un valor local por defecto).
///
/// Convenciones aplicadas (regla §2):
///  - UseSnakeCaseNamingConvention(): PascalCase (C#) -> snake_case (Postgres) para todo lo no explícito.
///  - UseNetTopologySuite(): habilita el mapeo geography/geometry para el radar de 5 km (CU-07/20).
///    NOTA: los tipos PostGIS físicos son una DECISIÓN ABIERTA — ver db/migrations. Activar la extensión
///    postgis y migrar geo.location_pings a geography(Point,4326) NO está hecho aquí (no inventar).
/// </summary>
public sealed class SaludDbContextFactory : IDesignTimeDbContextFactory<SaludDbContext>
{
    public SaludDbContext CreateDbContext(string[] args)
    {
        var conn = Environment.GetEnvironmentVariable("SALUD_DB")
                   ?? "Host=localhost;Port=5432;Database=salud;Username=salud;Password=salud";

        var options = new DbContextOptionsBuilder<SaludDbContext>()
            .UseNpgsql(conn, npgsql =>
            {
                npgsql.MigrationsHistoryTable("__ef_migrations_history", "system_ops");
                // PostGIS instalado (3.6.2): habilita el mapeo espacial (geography/geometry) para consultas
                // con NetTopologySuite (p.ej. .IsWithinDistance(...)). La columna `geog` se mapea cuando se
                // agregue una propiedad Point a las entidades geo (hoy geog es out-of-band, ver 060_postgis.sql).
                npgsql.UseNetTopologySuite();
            })
            .UseSnakeCaseNamingConvention()
            // Guarda append-only (no requiere DI). El interceptor de RLS por tenant necesita ITenantContext
            // y se registra en el host real (AddDbContext), no en la factory de diseño.
            .AddInterceptors(new AppendOnlyGuardInterceptor())
            .Options;

        return new SaludDbContext(options);
    }
}
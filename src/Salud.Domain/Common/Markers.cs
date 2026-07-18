namespace Salud.Domain.Common;

// Interfaces marcadoras derivadas de las convenciones del modelo v3.3.3 (.agents/rules/modelo-salud.md §2).
// No agregan columnas: solo etiquetan a las entidades para que los interceptores de EF Core
// (RLS por tenant, guardas append-only) y el resto del backend puedan razonar sobre ellas.
//
// IMPORTANTE: los bloques de columnas (auditoría / append-only) se generan EXPLÍCITAMENTE en cada
// entidad tal como aparecen en el modelo (fidelidad 1:1 con el PlantUML), NO por herencia. Estas
// interfaces son puramente semánticas.

/// <summary>Toda entidad de negocio (PK <c>id uuid</c>). Subtipos usan <c>profile_id</c> como PK/FK.</summary>
public interface IEntity { }

/// <summary>
/// Tabla de negocio con el bloque de auditoría obligatorio: created_at/updated_at,
/// created_by_user_id/updated_by_user_id y row_version (locking optimista). Regla §2.
/// </summary>
public interface IAuditable : IEntity { }

/// <summary>
/// Estereotipo &lt;&lt;LOG&gt;&gt; / &lt;&lt;APPEND_ONLY&gt;&gt;: solo INSERT (nunca UPDATE/DELETE).
/// Reemplaza el bloque de auditoría por recorded_at / recorded_by_user_id. Regla §2.
/// El guard de solo-inserción se aplica vía interceptor de SaveChanges (ver Infrastructure).
/// </summary>
public interface IAppendOnly : IEntity { }

/// <summary>
/// Entidad tenant-scoped: lleva <c>tenant_id</c>. Debe filtrarse SIEMPRE por tenant y aplicar
/// Row-Level Security. Lo financiero se scopea además por practice.practices.id. Regla §2 / §3.
/// </summary>
public interface ITenantScoped : IEntity { }
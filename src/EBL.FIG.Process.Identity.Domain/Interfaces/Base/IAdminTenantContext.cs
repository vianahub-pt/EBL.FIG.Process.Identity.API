namespace EBL.FIG.Process.Identity.Domain.Interfaces.Base;

/// <summary>
/// Contexto para operações administrativas cross-tenant.
/// Quando activo, os interceptors EF Core activam IsSuperAdmin=1 no SESSION_CONTEXT do SQL Server,
/// fazendo bypass do RLS e permitindo ao BackOffice do tenant 1 gerir qualquer outro tenant.
/// </summary>
public interface IAdminTenantContext
{
    /// <summary>
    /// TenantId alvo da operação administrativa. Null quando não se está em contexto admin.
    /// </summary>
    int? TargetTenantId { get; }

    /// <summary>
    /// AppId alvo da operação administrativa. Null quando não fornecido.
    /// </summary>
    int? TargetAppId { get; }

    /// <summary>
    /// Indica se o contexto admin está activo para o request actual.
    /// </summary>
    bool IsActive { get; }

    /// <summary>
    /// Activa o contexto admin para o tenant e app indicados.
    /// </summary>
    void Activate(int targetTenantId, int? targetAppId = null);

    /// <summary>
    /// Desactiva o contexto admin.
    /// </summary>
    void Clear();
}

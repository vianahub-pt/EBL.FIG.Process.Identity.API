using EBL.FIG.Process.Identity.Domain.Interfaces.Base;

namespace EBL.FIG.Process.Identity.Infra.Data.Context;

/// <summary>
/// Implementação do contexto administrativo cross-tenant.
/// Scoped por request — activado pelos endpoints /v1/admin/tenants/{tenantId}/...
/// </summary>
public sealed class AdminTenantContext : IAdminTenantContext
{
    private int? _targetTenantId;
    private int? _targetAppId;

    public int? TargetTenantId => _targetTenantId;
    public int? TargetAppId => _targetAppId;
    public bool IsActive => _targetTenantId.HasValue;

    public void Activate(int targetTenantId, int? targetAppId = null)
    {
        _targetTenantId = targetTenantId;
        _targetAppId = targetAppId;
    }

    public void Clear()
    {
        _targetTenantId = null;
        _targetAppId = null;
    }
}

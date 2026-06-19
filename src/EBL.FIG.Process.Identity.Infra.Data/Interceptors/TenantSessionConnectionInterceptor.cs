using EBL.FIG.Process.Identity.Domain.Interfaces.Base;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging;
using System.Data.Common;

namespace EBL.FIG.Process.Identity.Infra.Data.Interceptors;

/// <summary>
/// Interceptor de conexão responsável por popular o SESSION_CONTEXT do SQL Server antes de qualquer
/// operação de banco de dados, garantindo o isolamento do RLS.
///
/// Regras de resolução (em ordem de prioridade):
///   1. Contexto admin activo (IAdminTenantContext) → IsSuperAdmin=1 + TenantId do alvo (bypass RLS)
///   2. Usuário autenticado → TenantId da claim 'tenant_id' do JWT
///   3. Usuário não autenticado (ex: login) → IRequestTenantContext (populado pelo AppService)
///   4. Nenhuma das anteriores → não seta SESSION_CONTEXT; RLS bloqueia o acesso
/// </summary>
public class TenantSessionConnectionInterceptor : DbConnectionInterceptor
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ILogger<TenantSessionConnectionInterceptor> _logger;
    private readonly IRequestTenantContext _requestTenantContext;
    private readonly IAdminTenantContext _adminTenantContext;

    public TenantSessionConnectionInterceptor(
        IHttpContextAccessor httpContextAccessor,
        ILogger<TenantSessionConnectionInterceptor> logger,
        IRequestTenantContext requestTenantContext,
        IAdminTenantContext adminTenantContext)
    {
        _httpContextAccessor = httpContextAccessor;
        _logger = logger;
        _requestTenantContext = requestTenantContext;
        _adminTenantContext = adminTenantContext;
    }

    public override async Task ConnectionOpenedAsync(
        DbConnection connection,
        ConnectionEndEventData eventData,
        CancellationToken cancellationToken = default)
    {
        await base.ConnectionOpenedAsync(connection, eventData, cancellationToken);

        if (connection is not SqlConnection)
            return;

        // Contexto admin activo: activar IsSuperAdmin e definir TenantId alvo
        if (_adminTenantContext.IsActive)
        {
            _logger.LogDebug("[RLS-Admin] Contexto admin activo. Activando IsSuperAdmin=1 e TenantId={TenantId}.", _adminTenantContext.TargetTenantId);
            await SetSuperAdminSessionContextAsync(connection, _adminTenantContext.TargetTenantId!.Value, cancellationToken);
            return;
        }

        var tenantId = ResolvetenantId();

        if (tenantId is null)
        {
            _logger.LogDebug("[RLS] TenantId não resolvido. SESSION_CONTEXT não será definido. RLS bloqueará o acesso.");
            return;
        }

        await SetTenantSessionContextAsync(connection, tenantId.Value, cancellationToken);
    }

    /// <summary>
    /// Resolve o TenantId para o request atual.
    /// Prioridade: claim JWT → IRequestTenantContext (payload do body, ex: login)
    /// </summary>
    private int? ResolvetenantId()
    {
        var httpContext = _httpContextAccessor.HttpContext;

        // 1. Contexto de job/background: sem HttpContext, usa IRequestTenantContext diretamente
        if (httpContext is null)
        {
            if (_requestTenantContext.TenantId.HasValue)
            {
                _logger.LogDebug("[RLS] TenantId resolvido via IRequestTenantContext (sem HttpContext): {TenantId}",
                    _requestTenantContext.TenantId.Value);
                return _requestTenantContext.TenantId.Value;
            }

            _logger.LogDebug("[RLS] Sem HttpContext e sem IRequestTenantContext definido. TenantId não resolvido.");
            return null;
        }

        var user = httpContext.User;

        // 2. Usuário autenticado: TenantId vem exclusivamente do claim do JWT
        if (user?.Identity?.IsAuthenticated == true)
        {
            var tenantClaim = user.FindFirst("tenant_id")
                           ?? user.FindFirst("tenantId")
                           ?? user.FindFirst("tenant");

            if (tenantClaim is not null && int.TryParse(tenantClaim.Value, out var tenantFromJwt))
            {
                _logger.LogDebug("[RLS] TenantId resolvido via JWT claim: {TenantId}", tenantFromJwt);
                return tenantFromJwt;
            }

            _logger.LogWarning("[RLS] Usuário autenticado sem claim tenant_id válida no token.");
            return null;
        }

        // 3. Usuário não autenticado: TenantId vem do IRequestTenantContext (ex: login, register)
        if (_requestTenantContext.TenantId.HasValue)
        {
            _logger.LogDebug("[RLS] TenantId resolvido via IRequestTenantContext (request não autenticado): {TenantId}",
                _requestTenantContext.TenantId.Value);
            return _requestTenantContext.TenantId.Value;
        }

        _logger.LogDebug("[RLS] Request não autenticado sem IRequestTenantContext definido. TenantId não resolvido.");
        return null;
    }

    /// <summary>
    /// Activa o modo SuperAdmin no SESSION_CONTEXT e define o TenantId alvo.
    /// Usado exclusivamente pelas rotas /v1/admin/tenants/{tenantId}/...
    /// </summary>
    private async Task SetSuperAdminSessionContextAsync(DbConnection connection, int targetTenantId, CancellationToken cancellationToken)
    {
        try
        {
            await using var cmdAdmin = connection.CreateCommand();
            cmdAdmin.CommandText =
                "EXEC sp_set_session_context @key=N'IsSuperAdmin', @value=@isSuperAdmin; " +
                "EXEC sp_set_session_context @key=N'TenantId', @value=@tenantId;";

            var pAdmin = cmdAdmin.CreateParameter();
            pAdmin.ParameterName = "@isSuperAdmin";
            pAdmin.Value = 1;
            cmdAdmin.Parameters.Add(pAdmin);

            var pTenant = cmdAdmin.CreateParameter();
            pTenant.ParameterName = "@tenantId";
            pTenant.Value = targetTenantId;
            cmdAdmin.Parameters.Add(pTenant);

            await cmdAdmin.ExecuteNonQueryAsync(cancellationToken);

            _logger.LogDebug("[RLS-Admin] SESSION_CONTEXT IsSuperAdmin=1, TenantId={TenantId} definido.", targetTenantId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "[RLS-Admin] Falha ao definir SESSION_CONTEXT admin para TenantId={TenantId}.", targetTenantId);
            throw;
        }
    }

    /// <summary>
    /// Executa o sp_set_session_context para definir o TenantId na sessão SQL Server.
    /// </summary>
    private async Task SetTenantSessionContextAsync(DbConnection connection, int tenantId, CancellationToken cancellationToken)
    {
        try
        {
            await using var cmd = connection.CreateCommand();
            cmd.CommandText = "EXEC sp_set_session_context @key=N'TenantId', @value=@tenantId;";

            var param = cmd.CreateParameter();
            param.ParameterName = "@tenantId";
            param.Value = tenantId;
            cmd.Parameters.Add(param);

            await cmd.ExecuteNonQueryAsync(cancellationToken);

            _logger.LogDebug("[RLS] SESSION_CONTEXT TenantId={TenantId} definido com sucesso.", tenantId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "[RLS] Falha ao definir SESSION_CONTEXT TenantId={TenantId}.", tenantId);
            throw;
        }
    }
}

using EBL.FIG.Common.Middleware.Lib.Notifications;
using EBL.FIG.Process.Identity.Application.Services;
using EBL.FIG.Process.Identity.Domain.Entities;
using EBL.FIG.Process.Identity.Domain.Interfaces;
using EBL.FIG.Process.Identity.Domain.Interfaces.Base;
using Microsoft.AspNetCore.Http;
using Moq;
using System.Security.Claims;

namespace EBL.FIG.Process.Identity.Tests.Application;

public class DashboardAppServiceTests
{
    private readonly Mock<IUserDataRepository>           _userRepoMock           = new();
    private readonly Mock<IAppDataRepository>            _appRepoMock            = new();
    private readonly Mock<IRoleDataRepository>           _roleRepoMock           = new();
    private readonly Mock<IActionDataRepository>         _actionRepoMock         = new();
    private readonly Mock<IResourceDataRepository>       _resourceRepoMock       = new();
    private readonly Mock<ITenantDataRepository>         _tenantRepoMock         = new();
    private readonly Mock<IRolePermissionDataRepository> _rolePermissionRepoMock = new();
    private readonly Mock<IUserRoleDataRepository>       _userRoleRepoMock       = new();
    private readonly Mock<ICurrentUserService>           _currentUserMock        = new();
    private readonly Mock<IHttpContextAccessor>          _httpContextAccessorMock = new();
    private readonly Mock<INotify>                       _notifyMock             = new();

    private const int TenantId = 1;
    private const int UserId   = 10;

    public DashboardAppServiceTests()
    {
        _currentUserMock.Setup(x => x.GetTenantId()).Returns(TenantId);
        _currentUserMock.Setup(x => x.GetUserId()).Returns(UserId);
    }

    // ── Factory ────────────────────────────────────────────────
    private DashboardAppService CreateSut() => new(
        _userRepoMock.Object,
        _appRepoMock.Object,
        _roleRepoMock.Object,
        _actionRepoMock.Object,
        _resourceRepoMock.Object,
        _tenantRepoMock.Object,
        _rolePermissionRepoMock.Object,
        _userRoleRepoMock.Object,
        _currentUserMock.Object,
        _httpContextAccessorMock.Object,
        _notifyMock.Object);

    // ── Helpers de entidades ───────────────────────────────────
    private static readonly System.Reflection.PropertyInfo _entityIdProp =
        typeof(EBL.FIG.Process.Identity.Domain.Base.Entity).GetProperty("Id")!;

    private static AppEntity BuildApp(int id = 1, bool active = true)
    {
        var e = new AppEntity(TenantId, $"App {id}", "desc", UserId);
        _entityIdProp.SetValue(e, id);
        if (!active)
            typeof(AppEntity).GetProperty("IsActive")!.SetValue(e, false);
        return e;
    }

    private static UserEntity BuildUser(int id = 1, bool active = true)
    {
        var e = new UserEntity(TenantId, $"User {id}", $"user{id}", "hash", null, null, UserId);
        _entityIdProp.SetValue(e, id);
        if (!active)
            typeof(UserEntity).GetProperty("IsActive")!.SetValue(e, false);
        return e;
    }

    private static RoleEntity BuildRole(int id = 1)
    {
        var e = new RoleEntity(TenantId, 1, $"Role {id}", "desc", UserId);
        _entityIdProp.SetValue(e, id);
        return e;
    }

    private static ActionEntity BuildAction(int id = 1)
    {
        var e = new ActionEntity(TenantId, 1, $"Action {id}", "desc", UserId);
        _entityIdProp.SetValue(e, id);
        return e;
    }

    private static ResourceEntity BuildResource(int id = 1)
    {
        var e = new ResourceEntity(TenantId, 1, $"Resource {id}", "desc", UserId);
        _entityIdProp.SetValue(e, id);
        return e;
    }

    private static RolePermissionEntity BuildRolePermission(int id = 1)
    {
        var e = new RolePermissionEntity(TenantId, 1, 1, 1, 1);
        typeof(RolePermissionEntity).GetProperty("Id")!.SetValue(e, id);
        return e;
    }

    private static UserRoleEntity BuildUserRole(int id = 1)
    {
        var e = new UserRoleEntity(TenantId, 1, 1, 1);
        typeof(UserRoleEntity).GetProperty("Id")!.SetValue(e, id);
        return e;
    }

    private static TenantEntity BuildTenant(int id = 1)
    {
        var e = new TenantEntity("Tenant " + id, "desc", "alias" + id, null, null, null, UserId);
        _entityIdProp.SetValue(e, id);
        return e;
    }

    /// <summary>
    /// Configura todos os repositórios com valores zero por defeito.
    /// </summary>
    private void SetupEmptyRepos()
    {
        _userRepoMock.Setup(x => x.GetAllAsync(TenantId, It.IsAny<CancellationToken>()))
                     .ReturnsAsync(new List<UserEntity>());
        _appRepoMock.Setup(x => x.GetAllAsync(TenantId, It.IsAny<CancellationToken>()))
                    .ReturnsAsync(new List<AppEntity>());
        _roleRepoMock.Setup(x => x.CountByTenantAsync(TenantId, It.IsAny<CancellationToken>()))
                     .ReturnsAsync(0);
        _actionRepoMock.Setup(x => x.CountByTenantAsync(TenantId, It.IsAny<CancellationToken>()))
                       .ReturnsAsync(0);
        _resourceRepoMock.Setup(x => x.CountByTenantAsync(TenantId, It.IsAny<CancellationToken>()))
                         .ReturnsAsync(0);
        _rolePermissionRepoMock.Setup(x => x.CountByTenantAsync(TenantId, It.IsAny<CancellationToken>()))
                               .ReturnsAsync(0);
        _userRoleRepoMock.Setup(x => x.CountByTenantAsync(TenantId, It.IsAny<CancellationToken>()))
                         .ReturnsAsync(0);
        _httpContextAccessorMock.Setup(x => x.HttpContext).Returns((HttpContext?)null);
    }

    /// <summary>
    /// Configura o HttpContext com os claims de roles especificados.
    /// </summary>
    private void SetupHttpContextWithRoles(params string[] roles)
    {
        var claims = roles.Select(r => new Claim(ClaimTypes.Role, r)).ToList();
        var identity = new ClaimsIdentity(claims, "Bearer");
        var principal = new ClaimsPrincipal(identity);

        var httpContextMock = new Mock<HttpContext>();
        httpContextMock.Setup(x => x.User).Returns(principal);
        _httpContextAccessorMock.Setup(x => x.HttpContext).Returns(httpContextMock.Object);
    }

    // ── Testes de KPIs ─────────────────────────────────────────

    [Fact(DisplayName = "GetDashboardAsync - Deve retornar KPIs corretos com dados preenchidos")]
    [Trait("Application", "")]
    public async Task GetDashboardAsync_ComDados_DeveRetornarKPIsCorretos()
    {
        // Arrange
        var apps  = new List<AppEntity>  { BuildApp(1, true), BuildApp(2, false) };
        var users = new List<UserEntity> { BuildUser(1, true), BuildUser(2, true), BuildUser(3, false) };

        _appRepoMock.Setup(x => x.GetAllAsync(TenantId, It.IsAny<CancellationToken>()))
                    .ReturnsAsync(apps);
        _userRepoMock.Setup(x => x.GetAllAsync(TenantId, It.IsAny<CancellationToken>()))
                     .ReturnsAsync(users);

        _roleRepoMock.Setup(x => x.CountByTenantAsync(TenantId, It.IsAny<CancellationToken>()))
                     .ReturnsAsync(3);
        _actionRepoMock.Setup(x => x.CountByTenantAsync(TenantId, It.IsAny<CancellationToken>()))
                       .ReturnsAsync(4);
        _resourceRepoMock.Setup(x => x.CountByTenantAsync(TenantId, It.IsAny<CancellationToken>()))
                         .ReturnsAsync(3);
        _rolePermissionRepoMock.Setup(x => x.CountByTenantAsync(TenantId, It.IsAny<CancellationToken>()))
                               .ReturnsAsync(3);
        _userRoleRepoMock.Setup(x => x.CountByTenantAsync(TenantId, It.IsAny<CancellationToken>()))
                         .ReturnsAsync(3);

        _httpContextAccessorMock.Setup(x => x.HttpContext).Returns((HttpContext?)null);

        var sut = CreateSut();

        // Act
        var result = await sut.GetDashboardAsync(CancellationToken.None);

        // Assert
        Assert.Equal(3, result.TotalUsers);
        Assert.Equal(2, result.TotalApps);
        Assert.Equal(3, result.TotalRoles);
        Assert.Equal(4, result.TotalActions);
        Assert.Equal(3, result.TotalResources);
        Assert.Equal(3, result.TotalPermissions);
        Assert.Equal(3, result.TotalAssignedRoles);
        Assert.Null(result.TotalTenants); // utilizador sem role Admin/BackOffice
    }

    [Fact(DisplayName = "GetDashboardAsync - Deve retornar TotalTenants preenchido para Admin")]
    [Trait("Application", "")]
    public async Task GetDashboardAsync_PerfilAdmin_DeveRetornarTotalTenants()
    {
        // Arrange
        SetupEmptyRepos();
        SetupHttpContextWithRoles("Admin");
        _tenantRepoMock.Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
                       .ReturnsAsync(new List<TenantEntity> { BuildTenant(1), BuildTenant(2), BuildTenant(3) });

        var sut = CreateSut();

        // Act
        var result = await sut.GetDashboardAsync(CancellationToken.None);

        // Assert
        Assert.NotNull(result.TotalTenants);
        Assert.Equal(3, result.TotalTenants);
    }

    [Fact(DisplayName = "GetDashboardAsync - Deve retornar TotalTenants preenchido para BackOffice")]
    [Trait("Application", "")]
    public async Task GetDashboardAsync_PerfilBackOffice_DeveRetornarTotalTenants()
    {
        // Arrange
        SetupEmptyRepos();
        SetupHttpContextWithRoles("BackOffice");
        _tenantRepoMock.Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
                       .ReturnsAsync(new List<TenantEntity> { BuildTenant(1) });

        var sut = CreateSut();

        // Act
        var result = await sut.GetDashboardAsync(CancellationToken.None);

        // Assert
        Assert.NotNull(result.TotalTenants);
        Assert.Equal(1, result.TotalTenants);
    }

    [Fact(DisplayName = "GetDashboardAsync - TotalTenants deve ser null para perfil Operator")]
    [Trait("Application", "")]
    public async Task GetDashboardAsync_PerfilOperator_TotalTenantDeveSerNull()
    {
        // Arrange
        SetupEmptyRepos();
        SetupHttpContextWithRoles("Operator");

        var sut = CreateSut();

        // Act
        var result = await sut.GetDashboardAsync(CancellationToken.None);

        // Assert
        Assert.Null(result.TotalTenants);
        _tenantRepoMock.Verify(x => x.GetAllAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    // ── Testes de Gráficos ─────────────────────────────────────

    [Fact(DisplayName = "GetDashboardAsync - Deve retornar UsersByStatus correto")]
    [Trait("Application", "")]
    public async Task GetDashboardAsync_ComUtilizadores_DeveRetornarUsersByStatus()
    {
        // Arrange
        SetupEmptyRepos();
        _userRepoMock.Setup(x => x.GetAllAsync(TenantId, It.IsAny<CancellationToken>()))
                     .ReturnsAsync(new List<UserEntity> { BuildUser(1, true), BuildUser(2, true), BuildUser(3, false) });

        var sut = CreateSut();

        // Act
        var result = await sut.GetDashboardAsync(CancellationToken.None);

        // Assert
        var ativo   = result.UsersByStatus.FirstOrDefault(x => x.Label == "Ativo");
        var inativo = result.UsersByStatus.FirstOrDefault(x => x.Label == "Inativo");

        Assert.NotNull(ativo);
        Assert.NotNull(inativo);
        Assert.Equal(2, ativo.Count);
        Assert.Equal(1, inativo.Count);
    }

    [Fact(DisplayName = "GetDashboardAsync - Deve retornar AppsByStatus correto")]
    [Trait("Application", "")]
    public async Task GetDashboardAsync_ComApps_DeveRetornarAppsByStatus()
    {
        // Arrange
        SetupEmptyRepos();
        _appRepoMock.Setup(x => x.GetAllAsync(TenantId, It.IsAny<CancellationToken>()))
                    .ReturnsAsync(new List<AppEntity> { BuildApp(1, true), BuildApp(2, false), BuildApp(3, false) });

        var sut = CreateSut();

        // Act
        var result = await sut.GetDashboardAsync(CancellationToken.None);

        // Assert
        var ativo   = result.AppsByStatus.FirstOrDefault(x => x.Label == "Ativo");
        var inativo = result.AppsByStatus.FirstOrDefault(x => x.Label == "Inativo");

        Assert.NotNull(ativo);
        Assert.NotNull(inativo);
        Assert.Equal(1, ativo.Count);
        Assert.Equal(2, inativo.Count);
    }

    [Fact(DisplayName = "GetDashboardAsync - Deve retornar RolesDistribution com 4 entradas")]
    [Trait("Application", "")]
    public async Task GetDashboardAsync_ComDados_DeveRetornarRolesDistributionCom4Entradas()
    {
        // Arrange
        SetupEmptyRepos();

        var sut = CreateSut();

        // Act
        var result = await sut.GetDashboardAsync(CancellationToken.None);

        // Assert
        Assert.Equal(4, result.RolesDistribution.Count());
        Assert.Contains(result.RolesDistribution, x => x.Label == "Funções");
        Assert.Contains(result.RolesDistribution, x => x.Label == "Ações");
        Assert.Contains(result.RolesDistribution, x => x.Label == "Recursos");
        Assert.Contains(result.RolesDistribution, x => x.Label == "Permissões de Função");
    }

    [Fact(DisplayName = "GetDashboardAsync - Deve retornar RolesAndPermissions com 4 entradas")]
    [Trait("Application", "")]
    public async Task GetDashboardAsync_ComDados_DeveRetornarRolesAndPermissionsCom4Entradas()
    {
        // Arrange
        SetupEmptyRepos();

        var sut = CreateSut();

        // Act
        var result = await sut.GetDashboardAsync(CancellationToken.None);

        // Assert
        Assert.Equal(4, result.RolesAndPermissions.Count());
        Assert.Contains(result.RolesAndPermissions, x => x.Label == "Utilizadores");
        Assert.Contains(result.RolesAndPermissions, x => x.Label == "Inquilinos");
        Assert.Contains(result.RolesAndPermissions, x => x.Label == "Funções de Utilizador");
        Assert.Contains(result.RolesAndPermissions, x => x.Label == "Aplicações");
    }

    // ── Cenário sem dados (zeros) ──────────────────────────────

    [Fact(DisplayName = "GetDashboardAsync - Cenário sem dados deve retornar zeros")]
    [Trait("Application", "")]
    public async Task GetDashboardAsync_SemDados_DeveRetornarZeros()
    {
        // Arrange
        SetupEmptyRepos();

        var sut = CreateSut();

        // Act
        var result = await sut.GetDashboardAsync(CancellationToken.None);

        // Assert
        Assert.Equal(0, result.TotalUsers);
        Assert.Equal(0, result.TotalApps);
        Assert.Equal(0, result.TotalRoles);
        Assert.Equal(0, result.TotalActions);
        Assert.Equal(0, result.TotalResources);
        Assert.Equal(0, result.TotalPermissions);
        Assert.Equal(0, result.TotalAssignedRoles);
        Assert.Null(result.TotalTenants);
        Assert.All(result.UsersByStatus,       x => Assert.Equal(0, x.Count));
        Assert.All(result.AppsByStatus,        x => Assert.Equal(0, x.Count));
        Assert.All(result.RolesDistribution,   x => Assert.Equal(0, x.Count));
        Assert.All(result.RolesAndPermissions, x => Assert.Equal(0, x.Count));
    }
}

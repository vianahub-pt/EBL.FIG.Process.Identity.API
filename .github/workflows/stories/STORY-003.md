---
id: STORY-003
type: STORY
title: "Endpoint de Dashboard com KPIs e dados para gráficos"
status: For Tests
priority: Medium
developer: dev-p
branch: feature/STORY-003-dashboard-kpis
pr: "feature/STORY-003-dashboard-kpis → main"
created_at: 2025-07-14
updated_at: 2025-07-15
---

# STORY-003 — Endpoint de Dashboard com KPIs e dados para gráficos

## Contexto

O frontend possui um ecrã de Dashboard que necessita de um único endpoint para popular todos os widgets:
- 8 cartões de KPI (totais)
- 4 gráficos (distribuição por status e por tipo)

Actualmente não existe nenhum endpoint `/v1/dashboard` na API. O frontend tem de fazer múltiplas chamadas individuais a cada recurso para obter contagens, o que é ineficiente e gera acoplamento desnecessário.

## Objetivo

Criar o endpoint `GET /v1/dashboard` que agrega, numa única resposta, todos os dados necessários para o Dashboard.

---

## Critérios de Aceite

- [ ] `GET /v1/dashboard` retorna `200 OK` com o DTO `DashboardResponse` devidamente preenchido.
- [ ] O DTO inclui os seguintes KPIs (contagens inteiras):
  - `TotalUsers` — total de utilizadores activos (não eliminados) do tenant
  - `TotalRoles` — total de funções activas do tenant
  - `TotalActions` — total de ações activas do tenant
  - `TotalResources` — total de recursos activos do tenant
  - `TotalApps` — total de aplicações activas do tenant
  - `TotalTenants` — total de inquilinos activos (apenas para Admin/BackOffice; outros recebem `null`)
  - `TotalPermissions` — total de permissões de função activas do tenant
  - `TotalAssignedRoles` — total de atribuições de função a utilizadores (UserRoles) do tenant
- [ ] O DTO inclui os seguintes dados para gráficos:
  - `UsersByStatus` — lista de `{ Label: string, Count: int }` com entradas `"Ativo"` e `"Inativo"` (contagem de utilizadores por `IsActive`)
  - `AppsByStatus` — lista de `{ Label: string, Count: int }` com entradas `"Ativo"` e `"Inativo"` (contagem de aplicações por `IsActive`)
  - `RolesDistribution` — lista de `{ Label: string, Count: int }` com as contagens de: Funções, Ações, Recursos, Permissões de Função
  - `RolesAndPermissions` — lista de `{ Label: string, Count: int }` com as contagens de: Utilizadores, Inquilinos, Funções de Utilizador, Aplicações
- [ ] O endpoint requer autenticação (`RequireAuthorization`).
- [ ] A autorização usa `CustomAuthorize` com perfis `"Admin,BackOffice,Manager,Operator"`, recurso `"Dashboard"`, acção `"Read"`.
- [ ] `TotalTenants` é preenchido apenas para `Admin` e `BackOffice`; para outros perfis retorna `null`.
- [ ] O endpoint segue o padrão `[EndpointMapper]` com `MapDashboardEndpoints`.
- [ ] O serviço segue o padrão `AppService` com `TenantId` e `UserId` extraídos do `ICurrentUserService`.
- [ ] Todos os repositórios existentes são reutilizados; não são criadas novas tabelas.
- [ ] Os dados são obtidos via `GetAllAsync` nos repositórios existentes + contagem em memória (sem adicionar métodos `CountAsync`).
- [ ] As mensagens de erro usam `ILocalizationService`.
- [ ] Build `dotnet build` passa sem erros ou warnings de obsolescência.
- [ ] Testes unitários cobrem: retorno correcto dos KPIs, retorno correcto dos dados de gráficos, cenário sem dados (zeros).
- [ ] Testes seguem o padrão `Metodo_Cenario_Resultado` com `[Fact(DisplayName = "...")]` e `[Trait("Application", "")]`.

---

## Definition of Ready

- [x] História escrita com critérios de aceite claros
- [x] Sem dependências externas bloqueantes
- [x] Sem nova entidade de domínio necessária
- [x] Sem migração de base de dados necessária
- [x] Repositórios existentes disponíveis: `IUserDataRepository`, `IRoleDataRepository`, `IActionDataRepository`, `IResourceDataRepository`, `IAppDataRepository`, `ITenantDataRepository`, `IRolePermissionDataRepository`, `IUserRoleDataRepository`

---

## Camadas Impactadas

| Camada | Artefacto |
|--------|-----------|
| `Domain` | Nenhum (sem nova entidade) |
| `Application` | `IDashboardAppService`, `DashboardAppService`, DTOs `DashboardResponse`, `ChartItemResponse` |
| `Api` | `DashboardEndpoint` com `[EndpointMapper]` |
| `Infra.IoC` | Registo de `IDashboardAppService` → `DashboardAppService` |

---

## Notas Técnicas

- Os repositórios de Roles, Actions, Resources e RolePermissions recebem `appId` como parâmetro. Para o Dashboard, agregar contagens de todos os apps do tenant: iterar os apps e somar as contagens, **ou** usar `GetAllAsync` a partir do `TenantId` disponível.
- Para `TotalTenants`: verificar claims do utilizador (`ICurrentUserService`) para determinar se o perfil é `Admin` ou `BackOffice`.
- Usar `AsNoTracking` (já garantido pelos repositórios existentes).
- Não expor dados de outros tenants — o RLS garante isolação automática.

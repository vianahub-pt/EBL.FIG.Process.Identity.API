---
id: STORY-001
title: "Validar implementação do CRUD de ações"
type: story
priority: Alta
severity: N/A
complexity: Média
status: For Deploy
developer: dev-s
branch: "N/A (workspace não é repositório git)"
pr: "N/A (workspace não é repositório git)"
created_at: 2026-06-05
updated_at: 2026-06-05
---

# STORY-001: Validar implementação do CRUD de ações

## Descrição
Como utilizador de BackOffice com permissões sobre **Actions**, quero validar e consolidar o CRUD de ações na Identity API, para que a gestão de permissões da aplicação seja consistente, segura e aderente ao comportamento esperado por tenant e aplicação.

## Classificação
- **Tipo:** story
- **Prioridade:** Alta
- **Severidade:** N/A
- **Complexidade sugerida pelo PO:** Média
- **Developer provável:** dev-p
- **Motivo da complexidade:** a funcionalidade já existe em múltiplas camadas, mas a validação exige revisão comportamental fim-a-fim de endpoints, regras de negócio, persistência, autorização e testes de regressão num contexto multi-tenant.

## Contexto
A codebase já contém o conceito de **Action** implementado nas camadas principais da solução:
- **Api:** `ActionEndpoint` expõe rotas em `/v1/actions` para listar, obter por id, paginar, criar, atualizar, ativar, desativar e apagar logicamente.
- **Application:** `ActionAppService` orquestra leitura/escrita, valida duplicidade por nome e resolve `TenantId`, `AppId` e `UserId` a partir do utilizador corrente.
- **Domain:** `ActionEntity` representa a ação com `Name`, `Description`, `IsActive` e `IsDeleted`; `ActionDomainService` aplica validações antes de persistir.
- **Infra.Data:** `ActionDataRepository` usa EF Core sobre a tabela `dbo.Actions`, com unicidade por `TenantId + AppId + Name` e filtro de soft delete.
- **Infra.IoC:** `DependencyInjection.cs` já regista `IActionAppService`, `IActionDomainService`, `IActionDataRepository` e `ActionValidator`.

A história deve orientar a validação da implementação existente do CRUD de ações, garantindo aderência ao padrão do projeto (Minimal API, FluentValidation, `INotify`, soft delete, autorização por policy/permissão e isolamento por tenant/app).

## Critérios de Aceite
- [ ] O recurso **Action** permite criar, consultar, listar/paginar, atualizar e apagar logicamente ações através dos endpoints `/v1/actions`.
- [ ] O CRUD respeita o contexto do utilizador autenticado (`TenantId` e `AppId`) e não expõe nem altera registos fora do tenant/aplicação corrente.
- [ ] A criação falha quando já existe uma ação ativa não apagada com o mesmo nome no mesmo `TenantId` e `AppId`.
- [ ] As validações de payload e de domínio são aplicadas de forma consistente para `Name` e `Description`, devolvendo resposta funcional através de `INotify`.
- [ ] A atualização só é permitida para ações existentes e não apagadas logicamente.
- [ ] A eliminação é lógica (`IsDeleted = true` e `IsActive = false`) e a ação deixa de surgir em listagens, paginação e obtenção por id.
- [ ] Os endpoints exigem autenticação e as permissões configuradas para `Actions` (`Read`, `Create`, `Update`, `Delete`).
- [ ] Existem testes automatizados suficientes para validar endpoint, application service, domain service, validators e repository do CRUD de ações.

## Cenários BDD

### Cenário de Sucesso
**Dado que** um utilizador autenticado do BackOffice tem permissão `Actions/Create` no tenant e aplicação correntes  
**Quando** envia um pedido `POST /v1/actions` com `Name` e `Description` válidos e únicos  
**Então** a API cria a ação com sucesso, associa o registo ao contexto corrente e o recurso fica disponível para consulta, paginação, atualização e eliminação lógica.

### Cenário de Insucesso
**Dado que** já existe uma ação com o mesmo `Name` no mesmo `TenantId` e `AppId`  
**Quando** o utilizador tenta criar novamente essa ação  
**Então** a API rejeita a operação, devolve notificação funcional apropriada e não persiste um registo duplicado.

### Cenários de Borda
- **Validação:** `Name` vazio, `Name` acima do limite suportado, `Description` obrigatória em domínio e acima do limite máximo.
- **Permissão:** utilizador sem autenticação ou sem permissão `Actions/*` recebe resposta de acesso negado.
- **Dados:** pedido de atualização/remoção para `id` inexistente ou já apagado devolve resposta funcional coerente com o padrão da API.
- **Isolamento:** ação existente noutro tenant ou noutra aplicação não pode ser lida nem alterada pelo contexto corrente.
- **Soft delete:** após `DELETE /v1/actions/{id}`, o registo não surge em `GET /v1/actions`, `GET /v1/actions/paged` e `GET /v1/actions/{id}`.

## Impacto Técnico
- **Camadas afetadas:** Api, Application, Domain, Infra.Data, Infra.IoC
- **Api:** validar `ActionEndpoint`, autorização `CustomAuthorize`, contratos HTTP, status codes e validators `CreateActionRouteValidator` / `UpdateActionRouteValidator`.
- **Application:** validar `IActionAppService` e `ActionAppService`, incluindo resolução de contexto (`ICurrentUserService`), duplicidade por nome e notificações via `INotify`.
- **Domain:** validar `ActionEntity`, `IActionDomainService`, `ActionDomainService` e `ActionValidator` com regras de criação, atualização e remoção lógica.
- **Infra.Data:** validar `ActionDataRepository`, filtros por `TenantId`, `AppId` e `IsDeleted`, bem como mapeamento EF `ActionMapping` e constraint única `UQ_Actions_Tenant_AppId_Name`.
- **Infra.IoC:** confirmar registos em `DependencyInjection.cs` e `RouteValidatorSetup.cs` para services, repository e validators envolvidos.
- **Endpoints:** `GET /v1/actions/`, `GET /v1/actions/{id}`, `GET /v1/actions/paged`, `POST /v1/actions/`, `PUT /v1/actions/{id}`, `DELETE /v1/actions/{id}`.
- **Entidades:** `ActionEntity`.
- **Serviços:** `ActionAppService`, `ActionDomainService`, `ActionDataRepository`.
- **Validações:** `CreateActionRouteValidator`, `UpdateActionRouteValidator`, `CreateActionValidator`, `UpdateActionValidator`, `DeleteActionValidator`.
- **Testes:** `ActionEndpointTests`, `ActionAppServiceTests`, `ActionDomainServiceTests`, `ActionDataRepositoryTests`, `ActionValidatorTests`, `ActionSubValidatorsTests`.
- **Localização:** reutilizar/validar chaves de mensagens de `Action` já existentes; adicionar apenas se forem necessárias mensagens em falta para fluxos CRUD.
- **Dependências:** EF Core 8, FluentValidation, AutoMapper, `INotify`, autenticação/autorização com policy `BackOffice` e permissões `Actions`.

## Definition of Ready
- [x] Requisitos de negócio claros
- [x] Critérios de aceite objetivos
- [x] Cenários de sucesso, insucesso e borda definidos
- [x] Contrato de endpoints conhecido (se aplicável)
- [x] Impacto por camada identificado
- [x] Prioridade definida
- [x] Severidade definida (quando bug)
- [x] Complexidade sugerida definida
- [x] Sem bloqueios para o Developer iniciar

## Notas de Implementação (Dev-S) — 2026-06-06

Correção dos 4 bugs/vulnerabilidades reportados pelo QA na validação do CRUD de Ações:

- **Bug 1 (Crítico — build quebrada):** Os DTOs de resposta de Auth (`ForgotPasswordResponse`, `ValidateResetTokenResponse`, `ResetPasswordResponse`) eram `record` posicionais, mas `ForgotPasswordAppService` usava object initializers / construtor sem parâmetros (CS7036). Convertidos para `record` com propriedades `init` e valores padrão. SRC volta a compilar.
- **Bug 2 (Alto — isolamento tenant/app):** No upload massivo (`ActionAppService.ProcessBulkItemsAsync`), a entidade era criada com `item.AppId` (valor controlado pelo CSV). Alterado para usar o `AppId` do utilizador autenticado (`ICurrentUserService`), garantindo isolamento por aplicação.
- **Bug 3 (Médio — inconsistência de validação):** Alinhados os validators de rota ao domínio:
  - `CreateActionRouteValidator`: `Description` agora `NotEmpty` + `MaxLength(255)`.
  - `UpdateActionRouteValidator`: `Name` passou de `MaxLength(200)` para `NotEmpty` + `MaxLength(50)`; `Description` agora `NotEmpty` + `MaxLength(255)`.
  - Adicionadas as chaves de localização correspondentes em `common.pt-PT/en-US/es-ES.json`.
- **Bug 4 (Alto — duplicidade no Update):** `UpdateAsync` não verificava duplicidade de nome funcionalmente (dependia da unique index → 500). Adicionada verificação via novo overload `IActionDataRepository.ExistsByNameAsync(tenantId, appId, name, excludeId, ct)` que exclui o próprio registo (evita falso-positivo em rename case-only sob collation case-insensitive) e notifica via `INotify` (`Application.Service.Action.Update.ResourceAlreadyExists`, 400).

### Validação
- `dotnet build` dos projetos **SRC**: **0 erros** (build restaurada).

### Pendências / Recomendações (fora do escopo desta história)
- **Projeto de testes pré-existente sem compilar:** `EBL.FIG.Process.Identity.Tests` apresenta ~175 erros de compilação **pré-existentes e não relacionados** com Ações (records posicionais vs. testes a usar `.With(init-only)` em `UserResponse`, `RoleResponse`, `TenantResponse`, `RolePermissionResponse`, `UpdateTenantRequest`, `UpdateSecretRequest`, etc.). Isto bloqueia a execução de `dotnet test`. Recomenda-se nova história para reabilitar a suíte de testes.
- **Unique index vs soft delete:** a `UQ_Actions_Tenant_AppId_Name` não filtra `IsDeleted`, enquanto `ExistsByNameAsync` filtra `!IsDeleted`. Um registo soft-deleted com o mesmo nome pode ainda violar a constraint no `SaveChanges`. Recomenda-se índice único filtrado (`WHERE IsDeleted = 0`) via migração e/ou tratamento de `DbUpdateException` → 409. Afeta Create/Update/Bulk (pré-existente).

## Notas de QA (Tentativa 2) — 2026-06-05

- Revalidação concluída por inspeção de código e build de `src/EBL.FIG.Process.Identity.Api/EBL.FIG.Process.Identity.Api.csproj`.
- Build SRC aprovada com **0 erros** (`Build succeeded with 24 warning(s)`).
- Os 4 bugs da tentativa 1 foram validados como corrigidos:
  1. DTOs Auth recompostos para `record` com propriedades `init`.
  2. Bulk upload passou a usar o `AppId` autenticado.
  3. Validators de rota alinhados com o domínio e localização.
  4. `UpdateAsync` trata duplicidade funcionalmente via `INotify`.
- Relatório QA atualizado em `.github/workflows/qa-reports/STORY-001-qa-report.md`.

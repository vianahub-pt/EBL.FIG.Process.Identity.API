---
story_id: STORY-001
status: APROVADO
date: 2026-06-05
developer: dev-s
pr: N/A
attempt: 2
---

# Relatório de QA — STORY-001

## Resumo
- **Status:** APROVADO
- **Data:** 2026-06-05
- **Developer:** dev-s
- **PR:** N/A
- **Tentativa:** 2

## Histórico de Tentativas
- **Tentativa 1:** reprovada por 4 bugs bloqueantes (build, isolamento `AppId` no bulk upload, inconsistência de validação e duplicidade funcional no update).
- **Tentativa 2:** revalidação concluída; os 4 bugs foram corrigidos por inspeção de código e build dos projetos SRC.

## Critérios de Aceite

| Critério | Status | Observação |
|----------|--------|------------|
| O recurso Action permite criar, consultar, listar/paginar, atualizar e apagar logicamente ações através dos endpoints `/v1/actions` | ✅ Aprovado | `ActionEndpoint` mantém `GET /`, `GET /{id}`, `GET /paged`, `POST /`, `PUT /{id}`, `DELETE /{id}` e `POST /bulk-upload` em `src/EBL.FIG.Process.Identity.Api/Endpoints/ActionEndpoint.cs`. |
| O CRUD respeita o contexto do utilizador autenticado (`TenantId` e `AppId`) e não expõe nem altera registos fora do tenant/aplicação corrente | ✅ Aprovado | `ProcessBulkItemsAsync` passou a criar `ActionEntity` com `TenantId` e `AppId` do contexto autenticado (`ActionAppService.cs`, linha 272), deixando de usar `item.AppId` do CSV. |
| A criação falha quando já existe uma ação ativa não apagada com o mesmo nome no mesmo `TenantId` e `AppId` | ✅ Aprovado | `CreateAsync` mantém verificação funcional via `_repo.ExistsByNameAsync(TenantId, AppId, request.Name, ct)` antes de persistir. |
| As validações de payload e de domínio são aplicadas de forma consistente para `Name` e `Description`, devolvendo resposta funcional através de `INotify` | ✅ Aprovado | `CreateActionRouteValidator` e `UpdateActionRouteValidator` agora alinham com o domínio: `Name` obrigatório + `MaxLength(50)` e `Description` obrigatória + `MaxLength(255)`. |
| A atualização só é permitida para ações existentes e não apagadas logicamente | ✅ Aprovado | `UpdateAsync` continua a obter a entidade por `TenantId`, `AppId`, `id` e `!IsDeleted` antes de atualizar. |
| A eliminação é lógica (`IsDeleted = true` e `IsActive = false`) e a ação deixa de surgir em listagens, paginação e obtenção por id | ✅ Aprovado | Sem regressão detetada; endpoint e repository mantêm o padrão de soft delete. |
| Os endpoints exigem autenticação e as permissões configuradas para `Actions` (`Read`, `Create`, `Update`, `Delete`) | ✅ Aprovado | `ActionEndpoint` mantém `RequireAuthorization()` e `CustomAuthorize(...)` por operação. |
| Existem testes automatizados suficientes para validar endpoint, application service, domain service, validators e repository do CRUD de ações | ⚠️ Fora do escopo | A suíte `EBL.FIG.Process.Identity.Tests` continua com erros de compilação pré-existentes e não relacionados com Ações; não usada como critério de reprovação nesta tentativa, conforme instrução explícita. |

## Validações Técnicas

| Comando | Status | Observação |
|---------|--------|------------|
| `dotnet build .\src\EBL.FIG.Process.Identity.Api\EBL.FIG.Process.Identity.Api.csproj -nologo` | ✅ Passou | Exit code `0`; resumo: `Build succeeded with 24 warning(s) in 14,1s`. O API project e todas as dependências SRC compilaram com **0 erros**. |
| `dotnet test` | N/A | Não executado como critério de decisão, devido à quebra pré-existente e fora do escopo no projeto de testes. |

### Evidência resumida do build SRC
```text
EBL.FIG.Process.Identity.Api net8.0 succeeded (1,8s)
Build succeeded with 24 warning(s) in 14,1s
```

## Verificações de Código

| Item | Status | Observação |
|------|--------|------------|
| `INotify` usado (sem `throw`) | ✅ | `ActionAppService.UpdateAsync` notifica conflito com `_notify.Add(..., 400)` nas linhas 101-105; não foi encontrada regressão para `throw` de erro de negócio nas correções validadas. |
| Chaves de localização (sem hardcoded) | ✅ | As novas regras de validação usam chaves `Api.Validator.Action.Create.*` e `Api.Validator.Action.Update.*` presentes em `common.pt-PT/en-US/es-ES.json` (linhas 51-58). |
| Contratos de endpoint preservados | ✅ | `ActionEndpoint` mantém as rotas e contratos HTTP do CRUD em `/v1/actions`. |
| FluentValidation correto | ✅ | Validators de rota alinhados com `CreateActionValidator` e `UpdateActionValidator` do domínio (`Name` 50; `Description` 255; ambos obrigatórios). |
| Interceptors tenant preservados | ✅ | Sem alterações detetadas na infraestrutura multi-tenant; a correção focou a aplicação do `AppId` autenticado no serviço de aplicação. |
| DI registada (se aplicável) | ✅ | O build dos SRC confirma integração sem erros; não foi encontrada regressão de DI nas áreas tocadas. |

## Evidências das 4 Correções

### Bug 1 — Build restaurada nos DTOs Auth
- **Estado:** ✅ Corrigido
- **Evidência de código:**
  - `ForgotPasswordResponse`, `ValidateResetTokenResponse` e `ResetPasswordResponse` foram convertidos para `record` com propriedades `init` e valores por omissão em:
    - `src/EBL.FIG.Process.Identity.Application/Dto/Response/Auth/ForgotPasswordResponse.cs`
    - `src/EBL.FIG.Process.Identity.Application/Dto/Response/Auth/ValidateResetTokenResponse.cs`
    - `src/EBL.FIG.Process.Identity.Application/Dto/Response/Auth/ResetPasswordResponse.cs`
  - `ForgotPasswordAppService` usa object initializers e construtor sem parâmetros (`ForgotPasswordAppService.cs`, linhas 58-61, 128, 137, 140, 152, 158, 164, 173, 184, 205-208), agora compatíveis com os DTOs.
- **Resultado:** o build SRC passou com 0 erros.

### Bug 2 — Isolamento `AppId` no bulk upload
- **Estado:** ✅ Corrigido
- **Evidência de código:**
```csharp
var entity = new ActionEntity(TenantId, AppId, item.Name, item.Description, _currentUser.GetUserId());
```
- **Ficheiro:** `src/EBL.FIG.Process.Identity.Application/Services/ActionAppService.cs` (linha 272)
- **Resultado:** o bulk upload passa a respeitar o `AppId` autenticado; `item.AppId` do CSV deixou de controlar a escrita.

### Bug 3 — Validators alinhados ao domínio e localização
- **Estado:** ✅ Corrigido
- **Evidência de código:**
  - `CreateActionRouteValidator.cs`
    - `Name`: `NotEmpty` + `MaximumLength(50)`
    - `Description`: `NotEmpty` + `MaximumLength(255)`
  - `UpdateActionRouteValidator.cs`
    - `Name`: `NotEmpty` + `MaximumLength(50)`
    - `Description`: `NotEmpty` + `MaximumLength(255)`
  - Domínio confirma as mesmas regras em:
    - `src/EBL.FIG.Process.Identity.Domain/Validators/Action/CreateActionValidator.cs`
    - `src/EBL.FIG.Process.Identity.Domain/Validators/Action/UpdateActionValidator.cs`
  - Chaves de localização presentes em:
    - `src/EBL.FIG.Process.Identity.Api/Localization/common.pt-PT.json`
    - `src/EBL.FIG.Process.Identity.Api/Localization/common.en-US.json`
    - `src/EBL.FIG.Process.Identity.Api/Localization/common.es-ES.json`
- **Resultado:** removida a divergência entre validação HTTP e domínio.

### Bug 4 — Duplicidade funcional no Update
- **Estado:** ✅ Corrigido
- **Evidência de código:**
```csharp
var nameInUse = await _repo.ExistsByNameAsync(TenantId, AppId, request.Name, id, ct);
if (nameInUse)
{
    _notify.Add(_localization.GetMessage("Application.Service.Action.Update.ResourceAlreadyExists"), 400);
    return false;
}
```
- **Ficheiros:**
  - `src/EBL.FIG.Process.Identity.Application/Services/ActionAppService.cs` (linhas 101-105)
  - `src/EBL.FIG.Process.Identity.Domain/Interfaces/IActionDataRepository.cs` (novo overload com `excludeId`)
  - `src/EBL.FIG.Process.Identity.Infra.Data/Repository/ActionDataRepository.cs` (linhas 82-87)
- **Resultado:** o conflito de nome no update passou a ser tratado funcionalmente via `INotify`, sem depender da unique constraint para falhar.

## Pendências Fora do Escopo

1. **Reabilitação da suíte de testes**
   - O projeto `EBL.FIG.Process.Identity.Tests` mantém erros de compilação pré-existentes e não relacionados com Ações (records posicionais vs `.With(init-only)` em vários DTOs/requests).
   - Recomendação: abrir história dedicada para repor a compilação e execução de `dotnet test`.

2. **Índice único filtrado vs soft delete**
   - A constraint `UQ_Actions_Tenant_AppId_Name` continua sem filtro por `IsDeleted`, enquanto a verificação funcional filtra `!IsDeleted`.
   - Recomendação: criar migração para índice único filtrado (`WHERE IsDeleted = 0`) e/ou tratar `DbUpdateException` como conflito funcional.

## Bugs Encontrados
- Nenhum bug novo bloqueante encontrado na tentativa 2.
- Nenhum dos 4 bugs reportados na tentativa 1 permaneceu reproduzível por inspeção de código + build SRC.

## Decisão Final

**APROVADO** — correções validadas na tentativa 2.  
De acordo com o fluxo oficial, após aprovação do QA a história segue para **`For Deploy`**.

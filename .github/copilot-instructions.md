# Copilot Instructions

## Idioma e Diretrizes Gerais
- Responder sempre em português (pt-PT).
- Não criar documentação a menos que seja explicitamente solicitado.
- Ao tratar desenvolvimento de APIs .NET, aplicar Arquitetura Hexagonal, SOLID, DDD e Clean Architecture.

## Regra de Stack — Sem Deprecated, Sem Experimental

- **Nunca** usar APIs, métodos ou tipos marcados como obsoletos (`[Obsolete]`/`CS0618`/`CS0619`).
- **Nunca** usar versões `alpha`, `beta`, `rc`, `preview` ou `nightly` de pacotes NuGet em produção.
- Sempre usar a versão estável (release) compatível com **.NET 8 LTS** em uso no projeto.
- **Corrigir imediatamente** qualquer warning de obsolescência no build antes de avançar.

## Comandos de Build e Testes

```bash
# Build da solução
dotnet build EBL.FIG.Process.Identity.sln

# Executar todos os testes
dotnet test EBL.FIG.Process.Identity.sln

# Executar um único teste (por nome)
dotnet test --filter "FullyQualifiedName~NomeDoTeste"

# Executar testes de uma classe específica
dotnet test --filter "ClassName~UserDomainServiceTests"

# Executar com cobertura de código
dotnet test --settings .runsettings --collect:"XPlat Code Coverage"

# Executar a API localmente
dotnet run --project src/EBL.FIG.Process.Identity.Api
```

## Arquitetura

O projeto segue Arquitetura Hexagonal (Ports & Adapters) com 7 projetos:

| Projeto | Responsabilidade |
|---|---|
| `Api` | Endpoints Minimal API, middlewares, configuração |
| `Application` | Application Services, DTOs, perfis AutoMapper |
| `Domain` | Entidades, Domain Services, interfaces de repositório, validators |
| `Infra.Data` | EF Core, repositórios, mapeamentos, interceptors |
| `Infra.Integration` | Integrações externas (e-mail) |
| `Infra.IoC` | Wiring centralizado de injeção de dependência |
| `Infra.Job` | Hangfire jobs e hosted services |

**Fluxo de uma requisição:**
`Endpoint → AppService → DomainService (validação) → Repository → SQL Server`

## Multi-Tenancy com RLS

Toda a isolação de dados é feita via **SQL Server Row-Level Security (RLS)**. O `TenantId` é injetado na sessão SQL antes de cada comando através de dois interceptors EF Core:
- `TenantSessionConnectionInterceptor` — na abertura de conexão
- `TenantSessionCommandInterceptor` — antes de cada comando (para conexões do pool)

Prioridade de resolução do `TenantId`:
1. Claim `tenant_id` / `tenantId` / `tenant` do JWT (utilizador autenticado)
2. `IRequestTenantContext` (endpoints não autenticados, ex: login)
3. Nenhum → RLS bloqueia o acesso

**Nunca** filtrar manualmente por `TenantId` nos repositórios sem passar o `tenantId` como parâmetro — todos os métodos de repositório recebem `tenantId` explicitamente.

## Padrões Principais

### Endpoints Minimal API
Todos os endpoints são classes estáticas com `[EndpointMapper]`. O registo é automático via reflexão em `MapEndpointsFromAssembly()`. A convenção de nome do método de mapeamento é `Map{ClassName}s`.

```csharp
[EndpointMapper]
public static class UserEndpoint
{
    public static void MapUserEndpoints(this IEndpointRouteBuilder app) { ... }
}
```

### Padrão de Resposta (INotify)
Os endpoints **nunca** retornam directamente — usam sempre `notify.CustomResponse(result)`:

```csharp
var result = await appService.CreateAsync(request, ct);
return notify.CustomResponse(result);
```

Erros são adicionados com `_notify.Add(mensagem, httpStatusCode)`. Os middlewares (`NotificationMiddleware`, `DomainExceptionMiddleware`, etc.) tratam a conversão para respostas HTTP.

### Validação de Domínio
Cada entidade tem um `IEntityDomainValidator<TEntity>` com métodos específicos por operação:
- `ValidateForCreateAsync` / `ValidateForUpdateAsync`
- `ValidateForActivateAsync` / `ValidateForDeactivateAsync`
- `ValidateForDeleteAsync` / `ValidateForRevokeAsync`

Os validators herdam de `AbstractValidator<TEntity>` (FluentValidation) e usam `ILocalizationService` para mensagens.

### Soft Delete
Deleção é sempre lógica. O padrão é:
```csharp
entity.Delete(userId);          // seta IsDeleted = true na entidade
await _domain.DeleteAsync(entity, ct);  // chama UpdateAsync no repositório
```
Todos os repositórios filtram sempre por `!x.IsDeleted`.

### Mensagens Localizadas
**Nunca** usar strings literais para mensagens de erro. Usar `ILocalizationService.GetMessage("Chave.Da.Mensagem")`. As chaves ficam em `src/EBL.FIG.Process.Identity.Api/Localization/common.{locale}.json`. Suporta `pt-PT`, `en-US` e `es-ES`.

### AppService — Padrão de Inicialização
Todo `AppService` extrai `TenantId` e `UserId` do `ICurrentUserService` no construtor:
```csharp
TenantId = _currentUser.GetTenantId();
UserId = _currentUser.GetUserId();
```

### Repositórios
Repositórios recebem o `IdentityDbContext` directamente. Usam `AsNoTracking()` em todas as leituras. O `Include` de navegação é feito no repositório, não no serviço.

## Testes

Framework: **xUnit** + **Moq** + **Microsoft.EntityFrameworkCore.InMemory**.

Convenção de estrutura de testes:
```csharp
private UserDomainService CreateSut() => new(_notifyMock.Object, _repoMock.Object, _validatorMock.Object);
```

Nomenclatura: `Metodo_Cenario_Resultado` (ex: `CreateAsync_ValidacaoFalha_DeveRetornarFalseENotificar`).

Usar `[Fact(DisplayName = "...")]` com `[Trait("Domain/Application/Api", "")]`.

Para set de propriedades protegidas nas entidades em testes:
```csharp
typeof(Entity).GetProperty("Id")!.SetValue(entity, id);
```

## Registar Novo Recurso (Checklist)

1. **Entidade** em `Domain/Entities/` herdando de `Entity`
2. **Validator** em `Domain/Validators/{Recurso}/` com classe base e validators por operação
3. **Interfaces de repositório** em `Domain/Interfaces/`
4. **Domain Service** em `Domain/Services/`
5. **DTOs** em `Application/Dto/Request|Response/{Recurso}/`
6. **AutoMapper Profile** em `Application/AutoMapper/`
7. **App Service** em `Application/Services/` + interface em `Application/Interfaces/`
8. **Repositório** em `Infra.Data/Repository/`
9. **EF Mapping** em `Infra.Data/Mappings/`
10. **DbSet** em `IdentityDbContext`
11. **Endpoint** em `Api/Endpoints/` com `[EndpointMapper]`
12. **Registos DI** em `Infra.IoC/DependencyInjection.cs`
13. **Mensagens** nos ficheiros de localização (`common.*.json`)

---

## Sistema de Agentes de IA

O projeto usa um sistema de agentes de IA adaptado para o Copilot CLI, com histórias e evidências armazenadas localmente.

### Estrutura de Agentes

| Agente | Ficheiro | Modelo | Papel |
|--------|----------|--------|-------|
| `Orquestrador` | `.github/agents/orquestrador.agent.md` | `claude-sonnet-4.6` | Coordena o fluxo, classifica complexidade, faz handoffs |
| `PO` | `.github/agents/po.agent.md` | `claude-sonnet-4.6` | Cria e refina histórias em `.github/workflows/stories/` |
| `Dev-J` | `.github/agents/dev-j.agent.md` | `claude-haiku-4.5` | Tarefas de baixa complexidade |
| `Dev-P` | `.github/agents/dev-p.agent.md` | `claude-sonnet-4.6` | Tarefas de média complexidade |
| `Dev-S` | `.github/agents/dev-s.agent.md` | `claude-opus-4.8` | Tarefas de alta complexidade/arquitetura |
| `QA` | `.github/agents/qa.agent.md` | `gpt-4.1` | Valida, aprova/reprova, gera relatórios |

### Fluxo

```
PO → Orquestrador → Developer (Junior | Pleno | Senior) → QA → Utilizador (review PR)
```

### Artefactos Locais

| Tipo | Pasta | Formato |
|------|-------|---------|
| Histórias / bugs / tasks | `.github/workflows/stories/` | `TIPO-NNN.md` |
| Relatórios de QA | `.github/workflows/qa-reports/` | `TIPO-NNN-qa-report.md` |

### Instruções Partilhadas

`.github/agents/kanban-flow.md` — fluxo, complexidade, reprovação, stack e convenções. Todos os agentes leem este ficheiro.

### Intervenção Humana

A única intervenção humana no ciclo de vida de uma história é na aprovação do PR e no merge; todo o processo restante deve ser contínuo e automatizado.

### Como Usar

No Copilot CLI, invocar um agente com `/agent NomeAgente` ou pela interface de agentes. Exemplo de fluxo típico:
1. Invocar `PO` para criar uma história → ficheiro criado em `.github/workflows/stories/`
2. Invocar `Orquestrador` passando o ID da história → classifica e aciona Developer
3. Developer implementa → atualiza status, cria PR
4. Invocar `QA` → valida, gera relatório, aprova/reprova

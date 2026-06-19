---
id: TASK-001
title: "Corrigir testes unitários quebrados por incompatibilidade com DTOs e records"
type: task
priority: Alta
severity: Alta
complexity: Média
status: In Progress
developer: dev-p
branch: ""
pr: ""
created_at: 2025-01-28
updated_at: 2025-01-28
---

# TASK-001: Corrigir testes unitários quebrados por incompatibilidade com DTOs e records

## Descrição

O build do projeto de testes `EBL.FIG.Process.Identity.Tests` falha com **175 erros** de compilação. Os erros foram introduzidos por alterações nos DTOs de resposta/request (conversão para `record` com construtores posicionais obrigatórios e propriedades `init`), que tornaram inválidos os testes que utilizam inicialização via `object initializer` (`{ Prop = value }`) e construtores sem todos os parâmetros.

## Problema Técnico

Existem **3 categorias de erro**:

### CS8852 — `Init-only property` atribuída fora de inicializador
Os testes usam o padrão `Builder<T>.CreateNew().With(x => x.Prop = value).Build()` em tipos `record` com propriedades `init`. O NBuilder não consegue atribuir propriedades `init` fora do inicializador de objecto.

**Ficheiros afectados:**
- `Api/ActionEndpointTests.cs`
- `Api/AppEndpointTests.cs`
- `Api/AuthEndpointTests.cs`
- `Api/JobEndpointTests.cs`
- `Api/JwtKeyEndpointTests.cs`
- `Api/ResourceEndpointTests.cs`
- `Api/RoleEndpointTests.cs`
- `Api/RolePermissionEndpointTests.cs`
- `Api/TenantEndpointTests.cs`
- `Api/UserEndpointTests.cs`
- `Api/UserRoleEndpointTests.cs`
- `Validations/Job/CreateJobRouteValidatorTests.cs`

**Exemplo:**
```csharp
// ❌ Antes (quebrado)
Builder<ActionResponse>.CreateNew()
    .With(x => x.Id = 1)
    .With(x => x.IsActive = true)
    .Build();

// ✅ Depois (correcto)
new ActionResponse(Id: 1, Name: "Test", IsActive: true);
```

### CS7036 — Construtor sem argumentos obrigatórios
Os testes instanciam DTOs de resposta com `new() { Prop = val }` ou `new()` sem passar todos os parâmetros do construtor posicional do `record`.

**Ficheiros afectados:**
- `Application/ActionAppServiceTests.cs`
- `Application/AppAppServiceTests.cs`
- `Application/JobAppServiceTests.cs`
- `Application/JwtKeyAppServiceTests.cs`
- `Application/ResourceAppServiceTests.cs`
- `Application/RoleAppServiceTests.cs`
- `Application/RolePermissionAppServiceTests.cs`
- `Application/TenantAppServiceTests.cs`
- `Application/UserAppServiceTests.cs`
- `Application/UserRoleAppServiceTests.cs`
- `Validations/Job/CreateJobRouteValidatorTests.cs`

**Exemplo:**
```csharp
// ❌ Antes (quebrado)
new AppResponse { Id = 1 }

// ✅ Depois (correcto)
new AppResponse(Id: 1, TenantId: 1, Name: "App", IsActive: true)
```

### CS1929 — `ReturnsAsync` com tipo errado (Moq + NBuilder)
Os testes usam `Builder<T>` para `record` que não suporta o padrão de atribuição, causando inferência errada de tipo no `.ReturnsAsync()`.

**Ficheiros afectados:**
- `Api/ActionEndpointTests.cs`
- `Api/AppEndpointTests.cs`
- `Api/ResourceEndpointTests.cs`
- `Api/RoleEndpointTests.cs`
- `Api/UserRoleEndpointTests.cs`

## DTOs Afectados (assinaturas actuais dos records)

| DTO | Assinatura |
|-----|-----------|
| `ActionResponse` | `record(int Id, string Name, bool IsActive)` |
| `AppResponse` | `record(int Id, int TenantId, string Name, bool IsActive)` |
| `JobResponse` | `record(int Id, string JobCategory, string JobName, string CronExpression, int Priority, bool IsActive)` |
| `UserRoleResponse` | `record(int Id, string UserName, string RoleName)` |
| `ResourceResponse` | `record(int Id, int AppId, string Name, bool IsActive)` |
| `RoleResponse` | `record(int Id, int AppId, string Name, bool IsActive)` |

## Definition of Ready

- [x] Erro técnico identificado e categorizado
- [x] Ficheiros de teste afectados listados
- [x] DTOs de produção levantados (sem alteração nos DTOs de produção)
- [x] Padrão de correcção definido
- [x] Sem impacto em código de produção — apenas ficheiros em `tests/`

## Critérios de Aceite

1. `dotnet build EBL.FIG.Process.Identity.sln` deve compilar com **0 erros**.
2. `dotnet test EBL.FIG.Process.Identity.sln` deve executar sem erros de compilação.
3. Nenhum ficheiro fora da pasta `tests/` deve ser alterado.
4. Os testes devem continuar a validar o mesmo comportamento (não remover asserções).
5. Substituir `Builder<T>.CreateNew().With(x => x.Prop = val).Build()` por instanciação directa do `record` com construtor posicional onde aplicável.
6. Substituir `new ResponseType { Prop = val }` por `new ResponseType(args...)` onde o DTO é um `record` posicional.

## Camadas Impactadas

- `tests/EBL.FIG.Process.Identity.Tests/Api/` — 11 ficheiros
- `tests/EBL.FIG.Process.Identity.Tests/Application/` — 10 ficheiros
- `tests/EBL.FIG.Process.Identity.Tests/Validations/Job/` — 1 ficheiro

## Notas

- **Não alterar** nenhum DTO de produção em `src/`.
- **Não remover** testes existentes — apenas corrigir a instanciação.
- Após correcções, executar `dotnet test` completo para garantir que não há regressões nos testes que passavam.

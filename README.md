# Identity API

API de autenticação e autorização multi-tenant baseada em **JWT com chaves RSA por tenant**, **RBAC** (Role-Based Access Control) e **Refresh Token com rotação automática**.

Construída com **.NET 8** utilizando **ASP.NET Core Minimal API**, seguindo **Arquitetura Hexagonal**, **DDD**, **SOLID** e **Clean Architecture**.

---

## Sumário

- [Visão Geral](#visão-geral)
- [Arquitetura](#arquitetura)
- [Pré-requisitos](#pré-requisitos)
- [Variáveis e Configuração](#variáveis-e-configuração)
- [Banco de Dados](#banco-de-dados)
- [Seed de Dados](#seed-de-dados)
- [Execução Local](#execução-local)
- [Autenticação](#autenticação)
- [Endpoints](#endpoints)
- [Exemplos de Chamadas](#exemplos-de-chamadas)
- [Casos de Uso Práticos](#casos-de-uso-práticos)

---

## VisÃ£o Geral

O Identity API Ã© o serviÃ§o central de identidade da plataforma EBL FIG. Ele gerencia:

- **Multi-tenancy**: cada tenant possui seus prÃ³prios usuÃ¡rios, roles, permissÃµes e chaves JWT RSA isoladas.
- **RBAC stateless**: permissÃµes sÃ£o embutidas no JWT â nenhuma consulta ao banco durante a autorizaÃ§Ã£o.
- **RotaÃ§Ã£o de Refresh Token**: cada uso gera um novo token e revoga o anterior.
- **Chaves JWT RSA por tenant**: cada tenant possui um par de chaves RSA (privada criptografada em banco, pÃºblica para validaÃ§Ã£o).
- **Hangfire**: agendamento de jobs com filas dinÃ¢micas por banco de dados.

---

## Arquitetura

```
Identity.Api/
âââ src/
â   âââ EBL.FIG.Process.Identity.Api           # Camada de entrada (Endpoints, Middleware, ConfiguraÃ§Ã£o)
â   âââ EBL.FIG.Process.Identity.Application   # Casos de uso, DTOs, Interfaces de Application
â   âââ EBL.FIG.Process.Identity.Domain        # Entidades, Value Objects, Interfaces de repositÃ³rio, ServiÃ§os de domÃ­nio
â   âââ EBL.FIG.Process.Identity.Infra.Data    # EF Core, RepositÃ³rios, Seeders, Context, Interceptores
â   âââ EBL.FIG.Process.Identity.Infra.IoC     # Registro de dependÃªncias
â   âââ EBL.FIG.Process.Identity.Infra.Integration  # IntegraÃ§Ãµes externas
â   âââ EBL.FIG.Process.Identity.Infra.Job     # Jobs Hangfire
âââ tests/
    âââ EBL.FIG.Process.Identity.Tests
```

---

## PrÃ©-requisitos

| Ferramenta | VersÃ£o mÃ­nima |
|---|---|
| .NET SDK | 8.0 |
| SQL Server | 2019 ou superior (Express funciona) |
| Visual Studio / Rider / VS Code | Qualquer versÃ£o recente |

---

## VariÃ¡veis e ConfiguraÃ§Ã£o

Crie o arquivo `src/EBL.FIG.Process.Identity.Api/appsettings.Development.json` com o conteÃºdo abaixo (nunca commitar credenciais reais):

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Initial Catalog=BDSDIDENTITY;User ID=sa;Password=SUA_SENHA;MultipleActiveResultSets=True;Max Pool Size=200;TrustServerCertificate=True;Connection Timeout=30;"
  },
  "Swagger": {
    "Enabled": true
  },
  "HangfireDashboard": {
    "Enabled": true,
    "RequireBasicAuth": false,
    "Username": "admin",
    "Password": "dev-only"
  },
  "Database": {
    "AutoMigrate": true
  },
  "Security": {
    "JwtMasterKey": "CHAVE-ALEATORIA-UUID-AQUI"
  },
  "JwtKeyManagement": {
    "EncryptionKey": "MESMA-CHAVE-ACIMA"
  },
  "JwtSettings": {
    "Issuer": "EBL.FIG.Process.Identity.Api",
    "Audience": "EBL.FIG.Process.Identity.Api",
    "AccessTokenExpirationMinutes": 60,
    "RefreshTokenExpirationDays": 30,
    "RequireHttpsMetadata": false,
    "ClockSkewMinutes": 1
  },
  "RateLimiting": {
    "EnableRateLimiting": false,
    "GeneralRules": {
      "PermitLimit": 1000,
      "Window": "00:01:00",
      "QueueLimit": 100
    },
    "AuthenticationEndpoints": {
      "PermitLimit": 100,
      "Window": "00:01:00",
      "QueueLimit": 20
    }
  },
  "Cors": {
    "EnableCors": true,
    "PolicyName": "IdentityCorsPolicy",
    "AllowedOrigins": [ "*" ],
    "AllowedMethods": [ "*" ],
    "AllowedHeaders": [ "*" ],
    "AllowCredentials": false,
    "MaxAge": 86400
  }
}
```

### DescriÃ§Ã£o das variÃ¡veis

| Chave | DescriÃ§Ã£o |
|---|---|
| `ConnectionStrings:DefaultConnection` | String de conexÃ£o principal (tabelas da aplicaÃ§Ã£o) |
| `Database:AutoMigrate` | `true` aplica migrations pendentes automaticamente na inicializaÃ§Ã£o |
| `Security:JwtMasterKey` | Chave mestra usada para **descriptografar** a chave RSA privada de cada tenant armazenada no banco |
| `JwtKeyManagement:EncryptionKey` | Mesma chave usada na **criptografia** da chave RSA privada ao gerar um novo par de chaves |
| `JwtSettings:Issuer` | Valor do claim `iss` do JWT |
| `JwtSettings:Audience` | Valor do claim `aud` do JWT |
| `JwtSettings:AccessTokenExpirationMinutes` | Validade do Access Token em minutos |
| `JwtSettings:RefreshTokenExpirationDays` | Validade do Refresh Token em dias |
| `JwtSettings:RequireHttpsMetadata` | `false` em desenvolvimento; `true` em produÃ§Ã£o |
| `JwtSettings:ClockSkewMinutes` | TolerÃ¢ncia de diferenÃ§a de relÃ³gio entre servidores (em minutos) |
| `Swagger:Enabled` | `true` habilita o Swagger UI â **nunca definir `true` em Production** |
| `HangfireDashboard:Enabled` | `true` habilita o dashboard â **nunca definir `true` em Production** |
| `HangfireDashboard:RequireBasicAuth` | Se `true`, exige usuÃ¡rio/senha para acessar `/hangfire` |
| `HangfireDashboard:Password` | Senha do Basic Auth â valores `changeme` e `dev-only` sÃ£o rejeitados em Production |
| `RateLimiting:EnableRateLimiting` | Ativa ou desativa o rate limiting globalmente |

---

## Banco de Dados

### CriaÃ§Ã£o via migrations (recomendado para desenvolvimento)

Com `Database:AutoMigrate: true`, a API aplica as migrations automaticamente ao iniciar.

Para aplicar manualmente via CLI:

```powershell
cd src\EBL.FIG.Process.Identity.Api

dotnet ef database update `
  --project ..\EBL.FIG.Process.Identity.Infra.Data\EBL.FIG.Process.Identity.Infra.Data.csproj `
  --startup-project .
```

Para criar uma nova migration:

```powershell
dotnet ef migrations add NomeDaMigration `
  --project ..\EBL.FIG.Process.Identity.Infra.Data\EBL.FIG.Process.Identity.Infra.Data.csproj `
  --startup-project .
```

### CriaÃ§Ã£o via script SQL

O script completo de criaÃ§Ã£o de tabelas estÃ¡ em `docs/sql/Create-Tables.sql`. Ele Ã© executado automaticamente na inicializaÃ§Ã£o se o arquivo existir. Para executar manualmente no SQL Server Management Studio:

```sql
USE BDSDIDENTITY;
GO
-- cole o conteÃºdo de docs/sql/Create-Tables.sql aqui
```

### Modelo de dados (resumo)

```
Tenants âââ¬ââ Apps
          âââ Users ââââ UserRoles ââââ Roles ââââ RolePermissions âââ¬ââ Resources
          â                                                           âââ Actions
          âââ JwtKeys
          âââ RefreshTokens
```

| Tabela | DescriÃ§Ã£o |
|---|---|
| `Tenants` | Clientes/organizaÃ§Ãµes isoladas no sistema |
| `Apps` | AplicaÃ§Ãµes registradas por tenant |
| `Users` | UsuÃ¡rios por tenant com hash de senha PBKDF2 |
| `Roles` | PapÃ©is por tenant e aplicaÃ§Ã£o |
| `Resources` | Recursos (ex: "Users", "Tenants") por app |
| `Actions` | AÃ§Ãµes (ex: "Read", "Create", "Delete") por app |
| `RolePermissions` | Mapeamento Role â Resource + Action |
| `UserRoles` | Mapeamento User â Role + App |
| `JwtKeys` | Par de chaves RSA por tenant (privada criptografada com AES) |
| `RefreshTokens` | Refresh tokens com suporte a revogaÃ§Ã£o e rotaÃ§Ã£o |

---

## Seed de Dados

O seed Ã© executado automaticamente na inicializaÃ§Ã£o junto com as migrations. Para implementar dados de seed, edite `src/EBL.FIG.Process.Identity.Infra.Data/Seeders/DatabaseSeeder.cs`.

### SequÃªncia mÃ­nima para funcionar (SQL manual)

Execute na ordem abaixo apÃ³s criar as tabelas:

```sql
-- 1. Tenant da prÃ³pria aplicaÃ§Ã£o Identity
INSERT INTO dbo.Tenants (Name, Description, Alias, IsActive, IsDeleted, AddedBy)
VALUES ('Identity', 'Tenant da aplicaÃ§Ã£o Identity', 'identity', 1, 0, 1);
-- Id gerado: 1

-- 2. App dentro do tenant
INSERT INTO dbo.Apps (TenantId, Name, Description, IsActive, IsDeleted, AddedBy)
VALUES (1, 'Identity API', 'API de autenticaÃ§Ã£o e autorizaÃ§Ã£o', 1, 0, 1);
-- Id gerado: 1

-- 3. Actions bÃ¡sicas
INSERT INTO dbo.Actions (TenantId, AppId, Name, Description, IsActive, IsDeleted, AddedBy)
VALUES
  (1, 1, 'Read',     'Leitura',           1, 0, 1),
  (1, 1, 'Create',   'CriaÃ§Ã£o',           1, 0, 1),
  (1, 1, 'Update',   'EdiÃ§Ã£o',            1, 0, 1),
  (1, 1, 'Delete',   'ExclusÃ£o',          1, 0, 1),
  (1, 1, 'GetActive','Obter ativo',       1, 0, 1),
  (1, 1, 'Revoke',   'Revogar',           1, 0, 1);

-- 4. Resources bÃ¡sicos
INSERT INTO dbo.Resources (TenantId, AppId, Name, Description, IsActive, IsDeleted, AddedBy)
VALUES
  (1, 1, 'Tenants',  'GestÃ£o de tenants',   1, 0, 1),
  (1, 1, 'Users',    'GestÃ£o de usuÃ¡rios',  1, 0, 1),
  (1, 1, 'Roles',    'GestÃ£o de papÃ©is',    1, 0, 1),
  (1, 1, 'JwtKeys',  'Chaves JWT',          1, 0, 1),
  (1, 1, 'Apps',     'GestÃ£o de apps',      1, 0, 1);

-- 5. Role Admin
INSERT INTO dbo.Roles (TenantId, AppId, Name, Description, IsActive, IsDeleted, AddedBy)
VALUES (1, 1, 'Admin', 'Administrador total', 1, 0, 1);
-- Id gerado: 1

-- 6. Criar o primeiro usuÃ¡rio via endpoint (ver seÃ§Ã£o ExecuÃ§Ã£o Local)
-- ApÃ³s registrar, anotar o UserId retornado e executar:

-- 7. Atribuir role Admin ao usuÃ¡rio (substituir <userId> pelo Id retornado no registro)
INSERT INTO dbo.UserRoles (TenantId, AppId, UserId, RoleId, IsActive, IsDeleted, AddedBy)
VALUES (1, 1, <userId>, 1, 1, 0, 1);
```

> **AtenÃ§Ã£o**: senhas nunca sÃ£o armazenadas em texto plano. Use sempre `POST /v1/auth/register` para criar usuÃ¡rios.

---

## ExecuÃ§Ã£o Local

```powershell
# 1. Restaurar dependÃªncias
dotnet restore

# 2. Build
dotnet build

# 3. Executar a API
cd src\EBL.FIG.Process.Identity.Api
dotnet run
```

A API estarÃ¡ disponÃ­vel em:
- HTTP: `http://localhost:5000`
- HTTPS: `https://localhost:5001`
- Swagger UI: `https://localhost:5001/swagger`
- Hangfire Dashboard: `https://localhost:5001/hangfire`

### Primeira execuÃ§Ã£o â checklist

1. Inicie a API â ela cria o banco e aplica as migrations automaticamente.
2. Execute o seed SQL da seÃ§Ã£o anterior (passos 1 a 5).
3. Crie a chave JWT RSA inicial para o tenant:
   ```
   POST /v1/admin/jwtkeys/1/create-initial
   ```
4. Registre o primeiro usuÃ¡rio:
   ```
   POST /v1/auth/register  { "tenantId": 1, "name": "admin", "secret": "SuaSenha@123" }
   ```
5. Execute o passo 7 do seed SQL para vincular a role Admin ao usuÃ¡rio criado.
6. FaÃ§a login e use o `accessToken` nas demais chamadas.

---

## AutenticaÃ§Ã£o

### Fluxo

```
1. POST /v1/auth/register    â cria usuÃ¡rio
2. POST /v1/auth/login       â retorna accessToken + refreshToken
3. [usar accessToken] â Authorization: Bearer {accessToken}
4. POST /v1/auth/refresh     â rotaciona refreshToken, retorna novos tokens
```

### JWT

- Algoritmo: **RS256** (RSA 2048 bits + SHA-256)
- Chave: par RSA **por tenant** â privada criptografada com AES no banco
- Claims no payload:

| Claim | DescriÃ§Ã£o |
|---|---|
| `sub` | ID do usuÃ¡rio |
| `name` | Nome do usuÃ¡rio |
| `tenantId` | ID do tenant |
| `appId` | ID da aplicaÃ§Ã£o |
| `role` | Nome(s) da(s) role(s) |
| `permissions` | Objeto JSON: `{ "users": ["read","create"], "tenants": ["read"] }` |
| `jti` | UUID Ãºnico do token (para auditoria) |
| `nbf` / `exp` | EmissÃ£o e expiraÃ§Ã£o |

### Refresh Token

- Gerado com **64 bytes aleatÃ³rios** via `RandomNumberGenerator` (CSPRNG).
- Armazenado como **hash SHA-256** no banco â o valor nunca persiste em texto.
- **RotaÃ§Ã£o automÃ¡tica**: cada `POST /refresh` revoga o token atual e emite um novo par.
- ExpiraÃ§Ã£o configurÃ¡vel via `JwtSettings:RefreshTokenExpirationDays`.

---

## Endpoints

### Auth â pÃºblico (sem JWT)

| MÃ©todo | Rota | Rate Limit | DescriÃ§Ã£o |
|---|---|---|---|
| `POST` | `/v1/auth/register` | `authentication` | Registra novo usuÃ¡rio |
| `POST` | `/v1/auth/login` | `authentication` | Autentica e retorna tokens |
| `POST` | `/v1/auth/refresh` | `refreshtoken` | Rotaciona refresh token |

### Tenants â requer JWT

| MÃ©todo | Rota | PermissÃ£o necessÃ¡ria |
|---|---|---|
| `GET` | `/v1/tenants` | Tenants / Read |
| `GET` | `/v1/tenants/{id}` | Tenants / Read |
| `GET` | `/v1/tenants/paged` | Tenants / Read |
| `POST` | `/v1/tenants` | Tenants / Create |
| `PUT` | `/v1/tenants/{id}` | Tenants / Update |
| `DELETE` | `/v1/tenants/{id}` | Tenants / Delete |

### JWT Keys â requer JWT (Admin)

| MÃ©todo | Rota | DescriÃ§Ã£o |
|---|---|---|
| `GET` | `/v1/admin/jwtkeys/{tenantId}` | Lista chaves do tenant |
| `GET` | `/v1/admin/jwtkeys/{tenantId}/active` | Retorna chave ativa |
| `POST` | `/v1/admin/jwtkeys/{tenantId}/create-initial` | Cria par RSA inicial (pÃºblico) |
| `PATCH` | `/v1/admin/jwtkeys/{id}/revoke` | Revoga uma chave |

> Os demais grupos (Users, Roles, Apps, Resources, Actions, RolePermissions, UserRoles, Jobs) seguem o mesmo padrÃ£o REST com autorizaÃ§Ã£o por recurso/aÃ§Ã£o via claims do JWT.

---

## Exemplos de Chamadas

### 1. Criar chave JWT RSA inicial para o tenant

```http
POST /v1/admin/jwtkeys/1/create-initial
```

**Resposta** `201 Created`

---

### 2. Registrar usuÃ¡rio

```http
POST /v1/auth/register
Content-Type: application/json

{
  "tenantId": 1,
  "name": "JoÃ£o Silva",
  "secret": "MinhaSenh@123"
}
```

**Resposta** `200 OK`
```json
{
  "userId": 2,
  "userName": "JoÃ£o Silva",
  "tenantId": 1,
  "roleId": 0,
  "roleName": null
}
```

---

### 3. Login

```http
POST /v1/auth/login
Content-Type: application/json

{
  "loginIdentifier": "JoÃ£o Silva",
  "password": "MinhaSenh@123"
}
```

**Resposta** `200 OK`
```json
{
  "accessToken": "eyJhbGciOiJSUzI1NiIsImtpZCI6IjEifQ...",
  "refreshToken": "dGhpcyBpcyBhIHJhbmRvbSByZWZyZXNoVG9rZW4...",
  "accessTokenExpiresAt": "2025-01-01T01:00:00Z",
  "refreshTokenExpiresAt": "2025-01-31T00:00:00Z",
  "tenantId": 1,
  "tenantName": "Identity",
  "appId": 1,
  "appName": "Identity API",
  "userId": 2,
  "userName": "JoÃ£o Silva",
  "roleId": 1,
  "roleName": "admin"
}
```

---

### 4. Chamada autenticada

```http
GET /v1/tenants
Authorization: Bearer eyJhbGciOiJSUzI1NiIsImtpZCI6IjEifQ...
```

---

### 5. Renovar tokens (Refresh)

```http
POST /v1/auth/refresh
Content-Type: application/json

{
  "tenantId": 1,
  "refreshToken": "dGhpcyBpcyBhIHJhbmRvbSByZWZyZXNoVG9rZW4..."
}
```

**Resposta** `200 OK` â retorna novo `accessToken` e novo `refreshToken`. O token anterior Ã© **revogado imediatamente**.

---

### 6. Criar tenant

```http
POST /v1/tenants
Authorization: Bearer {accessToken}
Content-Type: application/json

{
  "name": "Empresa ABC",
  "description": "Tenant da Empresa ABC",
  "alias": "abc",
  "urlImage": null,
  "settings": null,
  "remarks": null
}
```

**Resposta** `201 Created`

---

### 7. Revogar chave JWT de um tenant

```http
PATCH /v1/admin/jwtkeys/1/revoke
Authorization: Bearer {accessToken}
Content-Type: application/json

{
  "reason": "RotaÃ§Ã£o programada de chaves"
}
```

**Resposta** `200 OK`

---

### CÃ³digos de resposta padrÃ£o

| CÃ³digo | Significado |
|---|---|
| `200` | Sucesso com corpo |
| `201` | Criado com sucesso |
| `204` | Sucesso sem corpo |
| `400` | RequisiÃ§Ã£o invÃ¡lida (validaÃ§Ã£o de entrada) |
| `401` | NÃ£o autenticado / credenciais invÃ¡lidas |
| `403` | Autenticado, sem permissÃ£o para o recurso |
| `404` | Recurso nÃ£o encontrado |
| `409` | Conflito (ex: nome duplicado) |
| `410` | Recurso removido permanentemente |
| `429` | Rate limit atingido |
| `500` | Erro interno do servidor |

---

## EstratÃ©gia Multi-Tenant

A API implementa isolamento de dados por tenant utilizando **Row-Level Security (RLS)** no SQL Server, combinado com o mecanismo de `SESSION_CONTEXT`. Cada request opera exclusivamente sobre os dados do tenant correspondente, sem nenhuma lÃ³gica de filtro espalhada pelos repositÃ³rios.

### Conceitos Fundamentais

| Conceito | DescriÃ§Ã£o |
|---|---|
| **Tenant** | Empresa/organizaÃ§Ã£o cadastrada. Cada entidade de domÃ­nio pertence a um `TenantId`. |
| **RLS (Row-Level Security)** | PolÃ­tica aplicada no SQL Server que filtra automaticamente os dados com base no `SESSION_CONTEXT('TenantId')`. |
| **SESSION_CONTEXT** | VariÃ¡vel de sessÃ£o do SQL Server populada antes de cada operaÃ§Ã£o de banco, garantindo que o RLS saiba qual tenant estÃ¡ ativo. |
| **IRequestTenantContext** | Interface de domÃ­nio que carrega o `TenantId` resolvido para o request atual (lifetime `Scoped`). |

### ResoluÃ§Ã£o do TenantId

A resoluÃ§Ã£o segue uma ordem de prioridade aplicada tanto no `TenantSessionConnectionInterceptor` quanto no `TenantSessionCommandInterceptor`:

```
1. UsuÃ¡rio autenticado
   ââ Claim 'tenant_id' (ou 'tenantId' / 'tenant') extraÃ­da do JWT

2. UsuÃ¡rio nÃ£o autenticado (ex: login, register)
   ââ IRequestTenantContext populado pelo AppService a partir do body da requisiÃ§Ã£o

3. Nenhuma das anteriores
   ââ SESSION_CONTEXT nÃ£o Ã© definido â RLS bloqueia o acesso ao banco
```

> **Importante:** A aplicaÃ§Ã£o **nunca** concede acesso super-admin via `SESSION_CONTEXT`. O `TenantId` passado Ã© sempre o do tenant autenticado ou informado explicitamente no payload.

### Fluxo de um Request Autenticado

```
HTTP Request
    â
    ââ Middleware JWT â valida token, popula HttpContext.User
    â
    ââ Endpoint (Minimal API) â Application Service
    â
    ââ EF Core executa query
           â
           ââ TenantSessionConnectionInterceptor (ConnectionOpened)
           â     ââ LÃª claim 'tenant_id' do JWT
           â     ââ Executa: sp_set_session_context @key='TenantId', @value=<id>
           â
           ââ TenantSessionCommandInterceptor (ReaderExecuting / NonQueryExecuting / ScalarExecuting)
           â     ââ Garante SESSION_CONTEXT correto por comando (pool de conexÃµes)
           â
           ââ SQL Server aplica RLS â retorna apenas dados do tenant
```

### Fluxo de um Request NÃ£o Autenticado (ex: Login)

```
HTTP Request (POST /auth/login, body: { tenantId, username, password })
    â
    ââ AuthAppService â chama IRequestTenantContext.SetTenantId(body.TenantId)
    â
    ââ EF Core executa query
           â
           ââ TenantSessionConnectionInterceptor
           â     ââ HttpContext.User nÃ£o autenticado
           â     ââ LÃª IRequestTenantContext.TenantId
           â     ââ Executa: sp_set_session_context @key='TenantId', @value=<id>
           â
           ââ SQL Server aplica RLS
```

---

## Interceptors

Os interceptors sÃ£o implementaÃ§Ãµes do EF Core (`DbConnectionInterceptor` / `DbCommandInterceptor`) registrados como `Scoped` no container de DI e adicionados ao `DbContext` via `AddInterceptors()` no `Program.cs`.

### TenantSessionConnectionInterceptor

**Arquivo:** `src/EBL.FIG.Process.Identity.Infra.Data/Interceptors/TenantSessionConnectionInterceptor.cs`

Estende `DbConnectionInterceptor`. Intercepta o evento `ConnectionOpenedAsync` e popula o `SESSION_CONTEXT` do SQL Server com o `TenantId` resolvido no momento em que a conexÃ£o Ã© aberta.

**Quando Ã© executado:** Uma vez por abertura de conexÃ£o.

**LimitaÃ§Ã£o coberta pelo prÃ³ximo interceptor:** ConexÃµes reutilizadas do pool podem carregar o `SESSION_CONTEXT` de um request anterior â por isso o `TenantSessionCommandInterceptor` complementa a estratÃ©gia.

---

### TenantSessionCommandInterceptor

**Arquivo:** `src/EBL.FIG.Process.Identity.Infra.Data/Interceptors/TenantSessionCommandInterceptor.cs`

Estende `DbCommandInterceptor`. Intercepta todos os comandos SQL (`ReaderExecutingAsync`, `ScalarExecutingAsync`, `NonQueryExecutingAsync`) e garante que o `SESSION_CONTEXT` esteja correto **antes de cada execuÃ§Ã£o**, independentemente do reaproveitamento de conexÃ£o pelo pool.

**Quando Ã© executado:** Antes de cada comando SQL executado pelo EF Core.

**ProteÃ§Ã£o contra recursÃ£o:** Verifica se o comando jÃ¡ Ã© um `sp_set_session_context` e o ignora, evitando loop infinito.

---

### TelemetryInterceptor

**Arquivo:** `src/EBL.FIG.Process.Identity.Infra.Data/Interceptors/TelemetryInterceptor.cs`

Estende `DbCommandInterceptor`. Adiciona **logging e telemetria** para todas as operaÃ§Ãµes de banco de dados executadas pelo EF Core, tanto sÃ­ncronas quanto assÃ­ncronas (`ReaderExecuting`, `NonQueryExecuting`, `ScalarExecuting` e suas variantes `*Async`).

Utilizado para observabilidade e diagnÃ³stico de performance das queries.

---

### Registro dos Interceptors

Os interceptors sÃ£o registrados como `Scoped` no `DependencyInjection.cs` e adicionados ao `DbContext` no `Program.cs`:

```csharp
// DependencyInjection.cs
services.AddScoped<TenantSessionConnectionInterceptor>();
services.AddScoped<TenantSessionCommandInterceptor>();
services.AddScoped<TelemetryInterceptor>();

// Program.cs
builder.Services.AddDbContext<IdentityDbContext>((serviceProvider, options) =>
{
    options.UseSqlServer(connectionString);
    options.AddInterceptors(
        serviceProvider.GetRequiredService<TenantSessionConnectionInterceptor>(),
        serviceProvider.GetRequiredService<TenantSessionCommandInterceptor>(),
        serviceProvider.GetRequiredService<TelemetryInterceptor>()
    );
});
```

> **Por que `Scoped`?** Para que os interceptors tenham acesso ao `IRequestTenantContext` e ao `IHttpContextAccessor` com o ciclo de vida correto por request HTTP.

---

## Casos de Uso Práticos

### 1. Usuário humano interagindo com a própria aplicação Identity

Cenário: Um administrador faz login no Identity e gerencia usuários, perfis e permissões da plataforma.

**Passo 1  Login**

```http
POST /v1/auth/login
Content-Type: application/json

{
  "loginIdentifier": "admin@empresa.com",
  "password": "SenhaSegura@123"
}
```

Resposta:
```json
{
  "accessToken": "eyJhbGciOiJSUzI1NiIsImtpZCI6IjEifQ...",
  "refreshToken": "dGhpcyBpcyBhIHJhbmRvbSByZWZyZXNoVG9rZW4...",
  "accessTokenExpiresAt": "2025-06-01T01:00:00Z",
  "refreshTokenExpiresAt": "2025-07-01T00:00:00Z",
  "tenantId": 1,
  "userId": 1,
  "userName": "Administrador",
  "roleName": "Admin"
}
```

**Passo 2  Criar um novo usuário**

```http
POST /v1/users
Authorization: Bearer eyJhbGciOiJSUzI1NiIsImtpZCI6IjEifQ...
Content-Type: application/json

{
  "name": "Joao da Silva",
  "login": "joao.silva@empresa.com",
  "password": "Senha@456",
  "mail": "joao.silva@empresa.com"
}
```

Resposta: `201 Created`

**Passo 3  Atribuir um perfil ao novo usuário**

```http
POST /v1/user-roles
Authorization: Bearer eyJhbGciOiJSUzI1NiIsImtpZCI6IjEifQ...
Content-Type: application/json

{
  "userId": 42,
  "roleId": 3,
  "appId": 1
}
```

Resposta: `201 Created`

**Passo 4  Listar usuários com paginacao**

```http
GET /v1/users/paged?search=joao&isActive=true&page=1&pageSize=10&orderBy=Name&orderDirection=asc
Authorization: Bearer eyJhbGciOiJSUzI1NiIsImtpZCI6IjEifQ...
```

**Passo 5  Renovar o token antes de expirar**

```http
POST /v1/auth/refresh
Content-Type: application/json

{
  "tenantId": 1,
  "refreshToken": "dGhpcyBpcyBhIHJhbmRvbSByZWZyZXNoVG9rZW4..."
}
```

O token anterior e revogado imediatamente. Um novo par `accessToken` + `refreshToken` e retornado.

**Passo 6  Logout**

```http
POST /v1/auth/logout
Authorization: Bearer eyJhbGciOiJSUzI1NiIsImtpZCI6IjEifQ...
Content-Type: application/json

{
  "refreshToken": "dGhpcyBpcyBhIHJhbmRvbSByZWZyZXNoVG9rZW4..."
}
```

**Passo 7  Recuperar senha esquecida**

```http
POST /v1/auth/forgot-password
Content-Type: application/json

{
  "login": "joao.silva@empresa.com"
}
```

O Identity envia um e-mail com o link de redefinicao. O usuario valida o token recebido:

```http
GET /v1/auth/reset-password/validate?token=abc123&login=joao.silva@empresa.com
```

E redefine a senha:

```http
POST /v1/auth/reset-password
Content-Type: application/json

{
  "token": "abc123",
  "login": "joao.silva@empresa.com",
  "newPassword": "NovaSenha@789"
}
```

---

### 2. Usuário humano interagindo com aplicações controladas pelo Identity

Cenário: Um usuario faz login pelo Identity e acessa o sistema de ERP da empresa. O ERP valida o JWT emitido pelo Identity antes de liberar o acesso, sem precisar consultar o Identity a cada requisicao.

**Passo 1  Usuario faz login no Identity**

```http
POST /v1/auth/login
Content-Type: application/json

{
  "loginIdentifier": "joao.silva@empresa.com",
  "password": "Senha@456"
}
```

O JWT retornado contem no payload as claims de perfis e permissoes:

```json
{
  "sub": "42",
  "name": "Joao da Silva",
  "tenantId": "1",
  "appId": "2",
  "role": "Manager",
  "permissions": {
    "Orders":  ["Read", "Create"],
    "Reports": ["Read"]
  },
  "jti": "550e8400-e29b-41d4-a716-446655440000",
  "nbf": 1748736000,
  "exp": 1748739600
}
```

**Passo 2  O ERP obtem a chave publica RSA do tenant para validar o token**

O ERP realiza essa consulta tipicamente na inicializacao ou no primeiro acesso, cacheando a chave publica localmente:

```http
GET /v1/admin/jwtkeys/1/active
Authorization: Bearer {token_de_servico_do_erp}
```

Resposta:
```json
{
  "tenantId": 1,
  "publicKey": "-----BEGIN PUBLIC KEY-----\nMIIBIjAN...\n-----END PUBLIC KEY-----",
  "algorithm": "RS256",
  "isActive": true,
  "expiresAt": "2026-01-01T00:00:00Z"
}
```

**Passo 3  ERP valida o JWT localmente e autoriza a operacao**

Com a chave publica em cache, o ERP valida a assinatura RS256 do token sem nenhuma chamada de rede ao Identity. Com base nas claims `role` e `permissions`, o ERP decide se o usuario pode executar a operacao solicitada.

```http
GET https://api.erp.empresa.com/v1/orders
Authorization: Bearer eyJhbGciOiJSUzI1NiIsImtpZCI6IjEifQ...
```

O ERP extrai `permissions.Orders` do JWT e verifica se contem `"Read"` antes de retornar a listagem.

**Passo 4  Rotacao de chaves JWT**

Quando o Identity rotaciona as chaves RSA via job agendado (`JwtKeyRotationJob`), os tokens emitidos com a chave anterior continuam validos ate sua expiracao natural (`exp`). O ERP deve atualizar sua chave publica cacheada periodicamente ou ao receber erro de validacao `401`.

---

### 3. Usuario de aplicacao (machine-to-machine) interagindo com aplicacoes controladas pelo Identity

Cenario: Um servico de integracao (worker, microservico, scheduler externo) precisa acessar uma aplicacao protegida pelo Identity sem intervencao humana.

**Passo 1  O servico se autentica com suas credenciais de servico**

O usuario de servico e cadastrado no Identity como qualquer outro usuario, porem com um perfil dedicado que possui somente as permissoes necessarias (principio do menor privilegio).

```http
POST /v1/auth/login
Content-Type: application/json

{
  "loginIdentifier": "svc.integracao@empresa.com",
  "password": "S3cr3t@Service"
}
```

Resposta:
```json
{
  "accessToken": "eyJhbGciOiJSUzI1NiIsImtpZCI6IjEifQ...",
  "refreshToken": "b9c1d3e2-...",
  "accessTokenExpiresAt": "2025-06-01T01:00:00Z",
  "refreshTokenExpiresAt": "2025-07-01T00:00:00Z"
}
```

**Passo 2  O servico acessa a aplicacao de destino com o JWT**

```http
GET https://api.erp.empresa.com/v1/relatorios/consolidado
Authorization: Bearer eyJhbGciOiJSUzI1NiIsImtpZCI6IjEifQ...
```

A aplicacao de destino valida o token localmente usando a chave publica RSA do tenant, sem overhead de chamada ao Identity em cada requisicao.

**Passo 3  Renovacao automatica do token pelo servico**

O servico de integracao implementa logica de renovacao automatica baseada na data de expiracao retornada em `accessTokenExpiresAt`. Antes de expirar:

```http
POST /v1/auth/refresh
Content-Type: application/json

{
  "tenantId": 1,
  "refreshToken": "b9c1d3e2-..."
}
```

O Identity retorna um novo par de tokens e revoga o `refreshToken` anterior. O servico armazena o novo par de forma segura (variavel de ambiente, secret manager, etc.) e continua operando sem interrupcao.

**Passo 4  Gerenciamento do ciclo de vida das credenciais**

Para revogar o acesso de um servico de integracao sem afetar outros sistemas:

```http
PATCH /v1/users/99/deactivate
Authorization: Bearer {token_do_administrador}
```

A partir desse momento, qualquer tentativa de renovacao de token pelo servico e recusada com `401 Unauthorized` e novos logins sao bloqueados. Tokens JWT ja emitidos continuam validos ate sua expiracao natural. Para revogacao imediata, rotacione a chave RSA do tenant:

```http
POST /v1/admin/jwtkeys/1/rotate
Authorization: Bearer {token_do_administrador}
```

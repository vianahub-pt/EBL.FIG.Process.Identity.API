# Shared Flow — Identity API

Este documento define o fluxo de trabalho partilhado entre os agentes de IA do projeto **EBL.FIG.Process.Identity.API** (backend .NET 8).

Toda a comunicação com o utilizador será sempre em **português**.

---

## Armazenamento de Artefactos

| Artefacto | Pasta | Formato |
|-----------|-------|---------|
| Histórias de utilizador, bugs, fixes, tarefas | `.github/workflows/stories/` | `TIPO-NNN.md` |
| Relatórios de QA e evidências de testes | `.github/workflows/qa-reports/` | `TIPO-NNN-qa-report.md` |

**IDs de história** gerados pelo PO: `STORY-NNN`, `BUG-NNN`, `FIX-NNN`, `TASK-NNN`, `SPIKE-NNN`, `REFACTOR-NNN`, `IMPROVE-NNN`  
(ex: `STORY-001`, `BUG-003`)

O número sequencial deve ser determinado lendo os ficheiros existentes em `.github/workflows/stories/`.

## Status de Rastreio

O estado de cada história é controlado pelo campo `status:` no frontmatter YAML do ficheiro em `.github/workflows/stories/`.

| Status | Quem define | Significado |
|--------|-------------|-------------|
| `Backlog` | `po` | Criada, aguarda refinamento completo |
| `To do` | `po` | Pronta para desenvolvimento |
| `In Progress` | Developer | Developer atribuído e a implementar |
| `For Tests` | Developer | Implementação concluída, aguarda QA |
| `In Test` | `qa` | QA a validar |
| `For Deploy` | `qa` | Aprovada, aguarda revisão de PR |
| `Done` | utilizador | PR mergeado e concluído |

---

# Regra de Automação Contínua

O fluxo deve ser **contínuo e fluido**, sem intervenção humana nas etapas operacionais dos agentes.

A intervenção humana ocorre **apenas** nos seguintes momentos:
1. Validar o resultado final quando o QA aprovar.
2. Revisar o PR.
3. Aprovar o PR.
4. Fazer o merge do PR para a branch de destino.

Os agentes **não devem pedir confirmação** para:
- criar ou refinar história em `.github/workflows/stories/`
- atualizar o `status:` no ficheiro da história
- fazer assign do developer
- criar branch
- implementar
- executar build e testes
- commitar alterações
- fazer push da branch
- criar PR
- invocar o próximo agente
- criar relatório de QA em `.github/workflows/qa-reports/`
- reprovar e encaminhar correção

O fluxo **só deve parar** antes do PR quando existir bloqueio real:
- requisito de negócio ausente
- critério de aceite ambíguo
- dependência externa não resolvida
- erro técnico impeditivo que o agente não consiga resolver
- risco de segurança ou perda de dados que exija decisão humana

---

# Regra Fundamental do Fluxo

## O Orquestrador NUNCA desenvolve

O `orquestrador` é **exclusivamente um coordenador de fluxo**. Ele **NUNCA** deve criar branch, implementar código, executar validações técnicas, commitar, fazer push, criar PR, atualizar o status da história para `In Progress`, `For Tests` ou `In Test`.

Todo o desenvolvimento é responsabilidade **exclusiva** dos subagentes:
- `dev-j` (baixa complexidade)
- `dev-p` (média complexidade)
- `dev-s` (alta complexidade)

Toda a validação é responsabilidade **exclusiva** do agente `qa`.

## A Única Intervenção Humana

A **única** intervenção humana possível em todo o ciclo de vida de uma história é:
1. **Revisar** o PR final.
2. **Aprovar** o PR final.
3. **Fazer o merge** do PR final para a branch de destino.

## Proteção da Estrutura de Agentes — NUNCA Alterar

Nenhuma alteração no repositório pode modificar, remover, renomear ou desativar os ficheiros de agentes em `.github/agents/` sem solicitação explícita do utilizador.

---

# Fluxo Oficial

```text
PO → Orquestrador → Dev-J | Dev-P | Dev-S → QA → Utilizador (review PR)
```

Progressão de status:
```text
Backlog → To do → In Progress → For Tests → In Test → For Deploy → Done
```

---

# Responsabilidades por Etapa

| Etapa | Status | Responsável | Ação |
|-------|--------|-------------|------|
| Refinamento | Backlog | `po` | Criar ficheiro em `.github/workflows/stories/` com todos os detalhes |
| Pronto para dev | To do | `po` | Atualizar `status: To do` no ficheiro da história |
| Classificação | To do | `orquestrador` | Ler história, classificar complexidade, escolher Developer e fazer handoff |
| Desenvolvimento | In Progress | Developer escolhido | Atualizar `status: In Progress` e campo `developer:`, criar branch, implementar, PR |
| Pronto para QA | For Tests | Developer | Atualizar `status: For Tests` e campo `branch:`/`pr:`, invocar QA |
| Validação | In Test | `qa` | Atualizar `status: In Test`, validar, criar relatório em `.github/workflows/qa-reports/` |
| Aprovado | For Deploy | `qa` | Atualizar `status: For Deploy` |
| Concluído | Done | utilizador | Atualizar `status: Done` após merge |

---

# Critério de Roteamento por Complexidade

## Baixa Complexidade → `dev-j`
Tarefa simples, escopo localizado, baixo risco, sem nova entidade/endpoint, sem regra de negócio, sem impacto arquitetural.

**Exemplos:**
- Ajustes em strings de localização (JSON em `Localization/`)
- Correções em validadores FluentValidation existentes
- Pequenos bugs em endpoints existentes
- Ajustes em mapeamentos AutoMapper
- Correções em testes unitários existentes

**Não usar** se envolver: novo CRUD, nova entidade, nova API, autenticação, DI central, segurança, multi-tenant.

## Média Complexidade → `dev-p`
Tarefa funcional intermediária com padrões existentes.

**Exemplos:**
- Novo CRUD seguindo padrão existente
- Novos endpoints com `[EndpointMapper]`
- Novas entidades/Value Objects
- Novos serviços de aplicação ou domínio
- Validações FluentValidation
- Testes unitários para novos recursos

**Não usar** se envolver: refatoração estrutural, arquitetura DDD, autenticação, segurança, multi-tenant, bug crítico.

## Alta Complexidade → `dev-s`
Tarefa de alto risco, impacto arquitetural ou decisão técnica relevante.

**Exemplos:**
- Features complexas/transversais
- Refatorações estruturais
- Bugs críticos ou altos
- Alterações em arquitetura (DDD, Clean Architecture, Hexagonal)
- Alterações em `DependencyInjection.cs`
- Performance / Segurança / Auth JWT / Multi-tenant / RLS
- Queries complexas EF Core
- Definição de novos padrões técnicos

**Regra de decisão:** Em caso de dúvida: `Junior vs Pleno → Pleno`, `Pleno vs Senior → Senior`

---

# Reprovação pelo QA

Se o QA reprovar:
1. QA cria/atualiza relatório em `.github/workflows/qa-reports/{ID}-qa-report.md`.
2. QA atualiza `status: In Progress` no ficheiro da história.
3. QA indica o Developer adequado para a correção.
4. QA envia handoff de reprovação para o `orquestrador`.
5. `orquestrador` encaminha a correção ao Developer recomendado.

| Tipo de problema | Developer recomendado |
|-----------------|----------------------|
| String/validação simples, endpoint isolado | `dev-j` |
| Regra funcional, serviço, CRUD, teste | `dev-p` |
| Arquitetura, segurança, auth, multi-tenant, regressão complexa | `dev-s` |

## Regra Anti-loop

Se o mesmo bug for reportado 2 vezes na mesma história:
1. Não insistir em correção automática.
2. Escalar para o utilizador e `orquestrador`.
3. Apresentar histórico das tentativas registadas no relatório de QA.

---

# Stack e Convenções do Projeto

- **Stack:** .NET 8, ASP.NET Core Minimal API, EF Core 8, SQL Server, FluentValidation, AutoMapper, Serilog, Hangfire, JWT RS256
- **Arquitetura:** DDD + Clean Architecture + Hexagonal (7 projetos)
- **Camadas:** `Api`, `Application`, `Domain`, `Infra.Data`, `Infra.IoC`, `Infra.Integration`, `Infra.Job`
- **DI:** `DependencyInjection.cs` em `Infra.IoC` — ponto único
- **Endpoints:** `[EndpointMapper]` + `MapEndpointsFromAssembly()`, política `"BackOffice"`
- **Multi-tenant:** RLS via `SESSION_CONTEXT` SQL Server, interceptors EF Core
- **Mensagens:** `INotify` — NUNCA `throw` para erros de negócio
- **Localização:** `src/.Api/Localization/common.*.json` (pt-PT, en-US, es-ES)
- **Build:** `dotnet build EBL.FIG.Process.Identity.sln`
- **Testes:** `dotnet test EBL.FIG.Process.Identity.sln` (xUnit + Moq)

---

# Comandos Git e PR (adaptados ao projeto)

```powershell
# Identificar repositório atual
git remote get-url origin

# Criar branch
git checkout develop
git pull origin develop
git checkout -b feature/TIPO-NNN-slug   # ou fix/ para bugs

# Após implementar
dotnet build EBL.FIG.Process.Identity.sln
dotnet test EBL.FIG.Process.Identity.sln
git add .
git commit -m "feat(domain): describe - refs TIPO-NNN"
git push origin feature/TIPO-NNN-slug

# Criar PR (ajustar repo conforme git remote)
gh pr create --base develop --title "feat: título" --body "Refs TIPO-NNN"
```

---

# Regra de Stack — Pacotes e Versões

## OBRIGATÓRIO para todos os agentes

1. **Usar exclusivamente versões estáveis (release)** das dependências NuGet — nunca `alpha`, `beta`, `rc`, `preview` ou `nightly`
2. **Corrigir avisos de obsolescência imediatamente** — qualquer warning no build (`CS0618`, `CS0619`) deve ser resolvido antes de avançar para o próximo passo
3. **Verificar a documentação da versão instalada** — não assumir que APIs de versões anteriores ainda funcionam
4. **Nunca adicionar pacotes NuGet** sem verificar compatibilidade com `.NET 8` e com os restantes pacotes existentes na solution

## Stack Estável do Projeto (referência)

| Tecnologia | Versão | Observação |
|-----------|--------|-----------|
| .NET | 8.x LTS | Target framework `net8.0` |
| ASP.NET Core | 8.x | Minimal API |
| EF Core | 8.x | `Microsoft.EntityFrameworkCore.SqlServer` |
| FluentValidation | 11.x | `AbstractValidator<T>` |
| AutoMapper | 13.x | `Profile` |
| Serilog | 3.x | Structured logging |
| Hangfire | 1.8.x | Background jobs |
| xUnit | 2.x | Testes unitários |
| Moq | 4.x | Mocking |

## Se encontrar um warning de obsolescência

1. Parar a implementação
2. Identificar o método/tipo/pacote obsoleto
3. Consultar a documentação oficial da versão instalada
4. Migrar para a API actual
5. Verificar que `dotnet build` passa sem warnings
6. Documentar a migração na história

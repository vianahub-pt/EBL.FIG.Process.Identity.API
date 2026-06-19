---
id: TASK-002
title: "Criar pipeline de publicação da API no IIS local"
type: task
priority: Alta
severity: N/A
complexity: Média
status: For Tests
developer: dev-p
branch: feature/TASK-002-pipeline-publicacao-iis-local
pr: ""
created_at: 2025-07-18
updated_at: 2025-07-18
---

# TASK-002: Criar pipeline de publicação da API no IIS local

## Descrição

Criar os artefactos necessários para publicar a aplicação `EBL.FIG.Process.Identity.Api` num site IIS local da máquina de desenvolvimento/staging, de forma automatizada e repetível.

Deve ser possível executar a publicação com um único comando PowerShell.

## Contexto

- **Projeto alvo:** `src/EBL.FIG.Process.Identity.Api/EBL.FIG.Process.Identity.Api.csproj`
- **Framework:** .NET 8 (`net8.0`)
- **Servidor web:** IIS local (Windows)
- **Tipo de host:** `InProcess` (recomendado para ASP.NET Core no IIS)

## Critérios de Aceite

- [ ] Existe um `web.config` correto na raiz do projeto `Api` configurado para ASP.NET Core com `hostingModel="inprocess"`.
- [ ] Existe um publish profile `.pubxml` em `src/EBL.FIG.Process.Identity.Api/Properties/PublishProfiles/` para publicação em pasta local (`FileSystem`).
- [ ] Existe um script PowerShell `scripts/publish-iis-local.ps1` que:
  - Executa `dotnet publish` com o profile criado.
  - Para o site IIS antes da cópia dos ficheiros (se existir).
  - Copia os artefactos publicados para o caminho de destino configurável.
  - Reinicia o site IIS após a cópia.
- [ ] O script aceita parâmetros configuráveis:
  - `-SiteName` — nome do site no IIS (default: `EBL.Identity.API`)
  - `-PublishPath` — caminho de destino da publicação (default: `C:\inetpub\wwwroot\EBL.Identity.API`)
  - `-Configuration` — configuração de build (default: `Release`)
- [ ] O script valida se o módulo `WebAdministration` está disponível e apresenta mensagem de erro clara se não estiver.
- [ ] `dotnet build` passa sem erros após as alterações.
- [ ] Existe um `README-publish.md` em `scripts/` com instruções de uso.

## Camadas Impactadas

- `Api` — `web.config`, publish profile
- `scripts/` (nova pasta na raiz da solução) — script PowerShell e README

## Notas Técnicas

- O `web.config` deve usar o handler `aspNetCore` com `processPath="dotnet"` e argumento apontando para o assembly da Api.
- O publish profile deve usar `<PublishProvider>FileSystem</PublishProvider>` e `<DeleteExistingFiles>false</DeleteExistingFiles>` para não apagar `appsettings.*.json` existentes no servidor.
- O script deve usar `WebAdministration` (módulo IIS do Windows) para controlar o site.
- Não alterar nenhum ficheiro de código de produção (`*.cs`) nem configurações de ambiente (`appsettings.json`).

## Definition of Ready

- [x] ID atribuído: TASK-002
- [x] Descrição clara e objetiva
- [x] Critérios de aceite definidos e verificáveis
- [x] Camadas impactadas identificadas
- [x] Notas técnicas suficientes para implementação
- [x] Sem dependências externas bloqueantes

# Publicação no IIS Local — EBL.FIG.Process.Identity.Api

## Pré-requisitos

- Windows com IIS instalado
- Módulo **ASP.NET Core Module V2** (instalado com o [.NET Hosting Bundle](https://dotnet.microsoft.com/en-us/download/dotnet/8.0))
- PowerShell 5.1+ executado como **Administrador**
- .NET 8 SDK instalado na máquina

## Uso

```powershell
# A partir da raiz do repositório:
.\scripts\publish-iis-local.ps1
```

### Parâmetros opcionais

| Parâmetro | Descrição | Default |
|---|---|---|
| `-SiteName` | Nome do site no IIS | `EBL.Identity.API` |
| `-PublishPath` | Caminho de destino | `C:\inetpub\wwwroot\EBL.Identity.API` |
| `-Configuration` | Configuração de build | `Release` |

```powershell
# Exemplo com parâmetros explícitos:
.\scripts\publish-iis-local.ps1 `
    -SiteName "EBL.Identity.API" `
    -PublishPath "C:\inetpub\wwwroot\EBL.Identity.API" `
    -Configuration "Release"
```

## O que o script faz

1. Valida se o módulo `WebAdministration` está disponível.
2. Executa `dotnet publish` para `win-x64` sem self-contained.
3. Para o site IIS (se existir).
4. Copia os artefactos para o destino — **preserva `appsettings.*.json` já existentes** no servidor.
5. Reinicia o site IIS.

## Criar o site no IIS (primeira vez)

1. Abrir o **Gestor do IIS**.
2. Criar um novo site:
   - **Nome:** `EBL.Identity.API`
   - **Caminho físico:** `C:\inetpub\wwwroot\EBL.Identity.API`
   - **Porta:** a definir (ex: `5000`)
3. Em **Configurações Avançadas** do Application Pool:
   - **.NET CLR Version:** `No Managed Code`
4. Executar o script de publicação.

## Ficheiros relevantes

| Ficheiro | Descrição |
|---|---|
| `src/EBL.FIG.Process.Identity.Api/web.config` | Configuração IIS (aspNetCore handler, inprocess) |
| `src/EBL.FIG.Process.Identity.Api/Properties/PublishProfiles/IISLocal.pubxml` | Publish profile FileSystem |
| `scripts/publish-iis-local.ps1` | Script de publicação automatizada |

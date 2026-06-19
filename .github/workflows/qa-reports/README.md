# Relatórios de QA — Identity API

Esta pasta contém todos os relatórios de validação e evidências de testes do projeto **EBL.FIG.Process.Identity.API**.

## Convenção de Nomes

Cada relatório corresponde a uma história: `{ID-DA-HISTÓRIA}-qa-report.md`

Exemplos:
- `STORY-001-qa-report.md`
- `BUG-003-qa-report.md`

## Estrutura do Relatório

Ver o template abaixo — cada relatório inclui:
- Estado: APROVADO / REPROVADO / ESCALADO
- Critérios de aceite validados
- Resultado do `dotnet build` e `dotnet test`
- Bugs encontrados (com severidade e developer recomendado)
- Decisão final

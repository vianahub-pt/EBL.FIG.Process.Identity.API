# Histórias de Utilizador — Identity API

Esta pasta contém todas as histórias de utilizador, bugs, fixes e tarefas do projeto **EBL.FIG.Process.Identity.API**.

## Convenção de Nomes

| Tipo | Prefixo | Exemplo |
|------|---------|---------|
| História de utilizador | `STORY-` | `STORY-001.md` |
| Bug | `BUG-` | `BUG-001.md` |
| Fix técnico | `FIX-` | `FIX-001.md` |
| Tarefa técnica | `TASK-` | `TASK-001.md` |
| Investigação | `SPIKE-` | `SPIKE-001.md` |
| Refatoração | `REFACTOR-` | `REFACTOR-001.md` |
| Melhoria | `IMPROVE-` | `IMPROVE-001.md` |

O número sequencial deve ser determinado pelos ficheiros existentes nesta pasta.

## Status do Frontmatter

O campo `status:` no frontmatter YAML de cada ficheiro controla o estado da história:

- `Backlog` — criada, aguarda refinamento
- `To do` — pronta para desenvolvimento
- `In Progress` — developer a implementar
- `For Tests` — implementação concluída, aguarda QA
- `In Test` — QA a validar
- `For Deploy` — aprovada pelo QA, aguarda merge
- `Done` — concluída

## Template

Ver `_template-story.md` para o formato completo.

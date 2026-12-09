# Proposal

## Why

O roadmap ainda apresenta a **Fase 6 — Operação e entrega** como a próxima fase, mas o incremento de tema claro/escuro foi implementado e arquivado como `2026-12-08-fase-5-tema-claro-escuro`, correspondente ao incremento 5.1 da Fase 5. Isso cria ambiguidade sobre o que é a Fase 6 e deixa o status das fases já concluídas fora dos documentos. É necessário alinhar PRD, TDD e README ao que foi realmente entregue e deixar explícito o que continua futuro.

## What Changes

- Adicionar **status** às visões gerais de fases do PRD e do TDD: concluída ou pendente, com a referência de change arquivada quando existir.
- Reclassificar o tema claro/escuro como **incremento 5.1 da Fase 5 — Qualidade e experiência**, concluído, preservando a Fase 6 para “Operação e entrega”.
- Manter a sequência implementada **0–5** sem renumerar: Fundação, Domínio e persistência, Categorias, Notas, Lixeira e Qualidade e experiência.
- Manter a **Fase 6 — Operação e entrega** como a próxima fase pendente, sem antecipar seus entregáveis.
- Registrar um **histórico de changes arquivadas** mapeando cada diretório `YYYY-MM-DD-fase-N-...` à fase correspondente e sinalizando `2026-12-08-fase-5-tema-claro-escuro` como incremento 5.1.
- Documentar a regra de nomenclatura: mudanças fora da sequência de fases usam nome descritivo (por exemplo, `alinhar-roadmap-fases`) e não consomem números reservados a fases futuras.
- Adicionar uma lista de **evoluções pós-MVP** não numeradas (autenticação, paginação, busca, anexos, entre outras já registradas como em aberto), para não confundir backlog com fases.
- Atualizar o status do README para refletir “Fases 0–5 concluídas + incremento 5.1 de tema; Fase 6 pendente”.
- **Fora do escopo:** implementar ou alterar funcionalidades, renumerar fases já concluídas, renomear diretórios de changes arquivadas, alterar specs de comportamento ou criar novas fases numeradas.

## Capabilities

### New Capabilities

Nenhuma. A mudança é exclusivamente de documentação e roadmap, sem alteração de comportamento observável; por isso o `.openspec.yaml` declara `skip_specs: true`.

### Modified Capabilities

Nenhuma.

## Impact

- **Documentação:** `README.md`, `docs/prd.md` (seção 10 — Roadmap de entrega) e `docs/tdd.md` (seção 12 — Roadmap de implementação).
- **OpenSpec:** apenas artefatos de planejamento desta change; nenhuma spec principal é criada ou modificada.
- **Código, domínio, banco, APIs e assets:** sem alterações.
- **Rastreabilidade:** o histórico passa a ligar fases concluídas às changes arquivadas e a separar claramente o incremento 5.1 da Fase 6 futura.

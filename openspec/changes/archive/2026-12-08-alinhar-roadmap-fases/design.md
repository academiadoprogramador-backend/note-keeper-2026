# Design

## Context

Hoje o roadmap existe em dois lugares: `docs/tdd.md` §12 é a referência técnica e `docs/prd.md` §10 espelha as mesmas fases com foco no usuário. Nenhuma das tabelas registra status de conclusão nem liga a fase à change arquivada. O incremento de tema está registrado como `2026-12-08-fase-5-tema-claro-escuro`, correspondente ao incremento 5.1 da Fase 5, enquanto a Fase 6 do roadmap é “Operação e entrega”, ainda pendente. O README também cita apenas a Fase 5 e o tema como um incremento solto.

A motivação está em `proposal.md`; como a mudança é documental, não há spec de comportamento nem alteração de código.

## Goals / Non-Goals

**Goals:**

- Tornar a sequência 0–5 + incremento 5.1 + Fase 6 futura explícita e idêntica no PRD e no TDD.
- Registrar status e rastreabilidade das fases concluídas para as changes arquivadas.
- Eliminar a ambiguidade entre o incremento 5.1 de tema e a Fase 6 do roadmap.
- Definir uma regra de nomenclatura que impeça reutilizar números de fases futuras.
- Separar backlog pós-MVP de fases numeradas.

**Non-Goals:**

- Alterar o conteúdo técnico ou os critérios de saída das fases existentes.
- Renomear diretórios de changes já arquivadas.
- Introduzir novas fases numeradas, prazos ou histórias de usuário.
- Alterar código, specs de comportamento, domínio, banco ou APIs.

## Decisions

### 1. Manter 0–5 e transformar o tema em incremento 5.1

A sequência já implementada permanece numerada de 0 a 5. O tema claro/escuro passa a ser o **incremento 5.1 — Tema claro/escuro**, concluído dentro da Fase 5. A Fase 6 continua reservada para “Operação e entrega”.

- **Por que:** preserva o histórico e a rastreabilidade das fases já entregues, corrige a colisão com a Fase 6 e não exige renumerar mudanças arquivadas.
- **Alternativas descartadas:** renomear o tema para Fase 7 (consumiria um número futuro sem necessidade); mover o tema para a Fase 6 (anteciparia “Operação e entrega”); apagar a referência ao tema (perderia a rastreabilidade).

### 2. TDD §12 permanece a fonte única; PRD §10 espelha

As tabelas do TDD e do PRD passam a ter as mesmas fases, números e status. O TDD mantém os detalhes de entregáveis e critérios; o PRD mantém o resultado para o usuário.

- **Por que:** evita divergência entre os dois roadmaps e respeita a regra já documentada de que o TDD é a referência.
- **Alternativas descartadas:** manter duas listas independentes (já gerou a divergência atual); remover a tabela do PRD (perderia a visão de produto).

### 3. Adicionar colunas de status e registro

As visões gerais ganham `Status` (`Concluída` ou `Pendente`) e `Registro`, com o diretório da change arquivada quando houver. Fases sem change arquivada registram “implementada antes do fluxo OpenSpec” ou “—”.

Tabela-alvo:

| Fase | Nome | Status | Registro |
| --- | --- | --- | --- |
| 0 | Fundação | Concluída | Implementada antes do fluxo OpenSpec |
| 1 | Domínio e persistência | Concluída | Implementada antes do fluxo OpenSpec |
| 2 | Categorias | Concluída | `2026-12-01-fase-2-categorias` |
| 3 | Notas | Concluída | `2026-12-03-fase-3-notas` |
| 4 | Lixeira | Concluída | `2026-12-03-fase-4-lixeira` |
| 5 | Qualidade e experiência | Concluída | `2026-12-08-fase-5-qualidade-experiencia` |
| 5.1 | Tema claro/escuro (incremento) | Concluída | `2026-12-08-fase-5-tema-claro-escuro` |
| 6 | Operação e entrega | Pendente | — |

- **Por que:** o status deixa de depender de memória ou de inspeção do diretório `archive`; o registro liga cada fase à evidência.
- **Alternativas descartadas:** apenas uma nota de rodapé (pouco visível); status só no README (não cobre as tabelas de referência).

### 4. Vincular o tema ao incremento 5.1

A change arquivada `2026-12-08-fase-5-tema-claro-escuro` corresponde ao incremento 5.1 da Fase 5. O mapa de rastreabilidade e o README registram explicitamente esse vínculo, sem confundir o incremento com a Fase 6.

- **Por que:** o nome do diretório passa a refletir a fase a que a change pertence, preservando a rastreabilidade e a evidência de implementação.
- **Alternativas descartadas:** manter um identificador que sugerisse a Fase 6 (ambíguo); ocultar a change (perderia a evidência de implementação).

### 5. Regra de nomenclatura para mudanças fora da sequência

Mudanças alinhadas a uma fase usam `fase-N-<tema>`. Incrementos dentro de uma fase concluída reutilizam o número da fase (por exemplo, `fase-5-<tema>`) ou um nome descritivo. Mudanças transversais, de documentação ou de processo usam nome descritivo, como `alinhar-roadmap-fases`, e nunca o número de uma fase futura.

- **Por que:** impede que um incremento volte a ocupar o número reservado à próxima fase e deixa a intenção explícita no nome.
- **Alternativas descartadas:** deixar a regra implícita (foi a causa da colisão); exigir sempre um número de fase (engessa mudanças de processo).

### 6. Backlog pós-MVP separado das fases

Itens já registrados como em aberto — autenticação/multiusuário, paginação, busca textual, anexos, retenção automática da lixeira, entre outros — aparecem em uma lista de **evoluções pós-MVP**, sem numeração de fase.

- **Por que:** distingue o caminho de entrega do MVP de ideias futuras e evita que o backlog seja lido como sequência obrigatória.
- **Alternativas descartadas:** transformar cada item em fase (inventaria fases sem compromisso); omitir o backlog (perderia decisões já registradas).

### 7. Status do README alinhado à nova visão

O README passa a declarar: Fases 0–5 concluídas, incremento 5.1 de tema concluído e Fase 6 (Operação e entrega) pendente, com link para o roadmap do TDD.

- **Por que:** a primeira leitura do projeto deve refletir o estado real sem contradizer o roadmap.
- **Alternativas descartadas:** manter o texto atual (omite a Fase 6 pendente e sugere que o tema é a fase 6).

## Risks / Trade-offs

- **Divergência futura entre PRD e TDD** → manter as duas tabelas com as mesmas fases/status e revisar ambas na definição de pronto de cada fase.
- **Confusão entre o incremento 5.1 e a Fase 6** → registrar a correspondência no mapa de rastreabilidade e no README, mantendo o diretório nomeado pela fase a que pertence.
- **Status desatualizado após novas entregas** → incluir a atualização do status na definição de pronto e no follow-up de archive das próximas changes.
- **Backlog pós-MVP virar compromisso implícito** → rotular a lista como “não numerada, sem prazo” e manter as decisões em aberto no PRD/TDD.
- **Excesso de colunas nas tabelas** → limitar a `Status` e `Registro`, mantendo detalhes nas seções de cada fase.

## Migration Plan

- Alterar apenas `README.md`, `docs/prd.md` e `docs/tdd.md`.
- Não há migração de dados, deploy ou rollback técnico; a reversão é restaurar os textos anteriores.
- Após revisão, arquivar esta change como documentação, sem sincronizar specs (o `.openspec.yaml` declara `skip_specs: true`).

## Open Questions

Nenhuma pendência que altere as specs, a abordagem ou o fatiamento das tasks.

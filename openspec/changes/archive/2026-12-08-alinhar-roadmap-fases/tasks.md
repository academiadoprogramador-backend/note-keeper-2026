# Tasks

## 1. Alinhar o roadmap técnico (TDD)

- [x] 1.1 Atualizar `docs/tdd.md` §12.1 com a regra de nomenclatura: changes de fase usam `fase-N-<tema>`, incrementos reutilizam o número da fase e mudanças fora da sequência usam nome descritivo; verificar que a regra cita explicitamente que números de fases futuras não são reutilizados.
- [x] 1.2 Atualizar a tabela de visão geral §12.2 com as colunas `Status` e `Registro`, incluindo a linha `5.1 Tema claro/escuro (incremento)` como concluída e mantendo `6 Operação e entrega` como pendente; verificar que a tabela tem 8 linhas de fase (0–5, 5.1 e 6).
- [x] 1.3 Atualizar a tabela de marcos §12.3 para indicar M0–M5 concluídos e M6 pendente, coerente com a tabela de fases; verificar que nenhum marco concluído aponta para fase pendente.
- [x] 1.4 Adicionar em §12.9 uma subseção do incremento 5.1 com objetivo, entregáveis e critérios de saída concluídos, incluindo a referência à change `2026-12-08-fase-5-tema-claro-escuro`; verificar que o tema não aparece como uma Fase 6 independente.
- [x] 1.5 Adicionar um histórico de changes arquivadas mapeando `2026-12-01-fase-2-categorias`, `2026-12-03-fase-3-notas`, `2026-12-03-fase-4-lixeira`, `2026-12-08-fase-5-qualidade-experiencia` e `2026-12-08-fase-5-tema-claro-escuro` (este como incremento 5.1); verificar o mapeamento por inspeção.
- [x] 1.6 Adicionar em §12.12 uma lista de evoluções pós-MVP não numeradas (autenticação/multiusuário, paginação, busca, anexos, retenção automática e demais itens em aberto), deixando claro que não são fases nem têm prazo; verificar que a lista não usa numeração de fase.
- [x] 1.7 Verificar por busca no TDD que não há “Fase 6 — Tema”, que a Fase 6 é apenas “Operação e entrega” e que o status das fases coincide com o histórico de changes; registrar o resultado.

## 2. Alinhar o roadmap de produto (PRD)

- [x] 2.1 Atualizar `docs/prd.md` §10 com as mesmas fases, números, nomes, status e registros do TDD, incluindo a linha 5.1; verificar que a sequência é idêntica à §12.2 do TDD.
- [x] 2.2 Ajustar a nota da §10 para explicar que o tema é o incremento 5.1, que a Fase 6 (Operação e entrega) está pendente e que o TDD é a referência detalhada; verificar os links entre os documentos.
- [x] 2.3 Registrar na §10 que as evoluções pós-MVP são uma lista não numerada, sem prazo e sem compromisso de sequência; verificar que o texto não cria novas fases.
- [x] 2.4 Conferir por inspeção que as tabelas do PRD e do TDD têm os mesmos nomes e status de fase; registrar divergências e corrigi-las.

## 3. Atualizar o README

- [x] 3.1 Atualizar o bloco de status do `README.md` para “Fases 0–5 concluídas, incremento 5.1 de tema concluído e Fase 6 (Operação e entrega) pendente”, com link para o roadmap do TDD; verificar que o texto não chama o tema de Fase 6.
- [x] 3.2 Verificar por busca no README que não restam referências contraditórias ao tema como fase numerada; registrar o resultado.

## 4. Verificação final

- [x] 4.1 Executar `openspec validate alinhar-roadmap-fases --strict` e `git diff --check`; verificar que a change é válida e que não há problemas de whitespace.
- [x] 4.2 Conferir por busca/inspeção que PRD e TDD têm a mesma sequência (0–5, 5.1, 6), que o tema aparece como incremento 5.1 e que a Fase 6 permanece “Operação e entrega” pendente; registrar o resultado.

## Workflow follow-up

- Arquivar a change após a revisão, sem sincronizar specs (documentação com `skip_specs: true`).
- Verificar o resultado arquivado e a ausência de changes ativas.

# Proposal

## Why

A Fase 3 entregou o ciclo de vida das notas ativas, mas o usuário ainda não consegue remover uma nota com segurança nem recuperá-la de uma exclusão acidental. A Fase 4 fecha o ciclo de vida das notas com exclusão lógica, restauração e exclusão definitiva, conforme o PRD e o TDD.

## What Changes

- Adicionar à Aplicação os casos de uso de lixeira: mover nota ativa para a lixeira, listar notas na lixeira, restaurar e excluir definitivamente.
- Expor `POST /notas/{id}/excluir` para mover uma nota ativa para a lixeira, preenchendo `ExcluidaEm` e `AtualizadaEm` em UTC; a nota deixa de aparecer em `/notas`.
- Criar `LixeiraController` com `GET /lixeira`, `POST /lixeira/{id}/restaurar` e `POST /lixeira/{id}/excluir-definitivamente`.
- Criar ViewModels e view Razor da lixeira, listando apenas notas com `ExcluidaEm` preenchido e exibindo a data de exclusão.
- Restaurar uma nota limpa `ExcluidaEm`, atualiza `AtualizadaEm` e preserva os vínculos com categorias.
- Excluir definitivamente remove a nota e seus vínculos com categorias, permitido somente para notas que já estão na lixeira; a tentativa com nota ativa é recusada com mensagem de conflito.
- Exigir confirmação em view própria para mover para a lixeira e para excluir definitivamente, sem diálogo do navegador.
- Adicionar ações de excluir na listagem e no detalhe de notas e o item "Lixeira" na navegação principal, indicando a área ativa.
- Cobrir a fatia com testes unitários de Aplicação, testes de integração HTTP e testes de persistência, incluindo um teste específico de que a exclusão de categoria continua bloqueada por notas na lixeira.
- **Fora do escopo:** expiração automática da lixeira, restauração em massa, exclusão definitiva em massa, autenticação/multiusuário, paginação, busca e alterações de esquema ou migração.

## Capabilities

### New Capabilities

<!-- Nenhuma capability nova: a lixeira estende o ciclo de vida já pertencente a `notas`. -->

### Modified Capabilities

- `notas`: o ciclo de vida passa a incluir exclusão lógica, listagem da lixeira, restauração e exclusão definitiva, com as respectivas recusas e preservação de vínculos.
- `navegacao`: a navegação principal passa a oferecer acesso à Lixeira, além de Notas e Categorias, indicando a área ativa.

## Impact

- **Aplicação:** novos DTOs e casos de uso em `NoteKeeper.Aplicacao/Notas` (`ListarNaLixeiraAsync`, `ObterNaLixeiraAsync`, `MoverParaLixeiraAsync`, `RestaurarAsync`, `ExcluirDefinitivamenteAsync`) e resultado de operação para recusas de conflito.
- **Domínio:** reutiliza `Nota.MoverParaLixeira`, `Nota.Restaurar`, `EstaNaLixeira` e `ExcluidaEm` já implementados na Fase 1; não há alteração de invariantes.
- **Web:** `NotasController` ganha as ações de confirmação e exclusão; novo `LixeiraController`, ViewModels em `ViewModels`, views de confirmação em `Views/Notas` e `Views/Lixeira`, links nas views de notas e lixeira, ajuste em `Views/Shared/_Layout.cshtml` e nenhum registro novo de serviço além do controller.
- **Infraestrutura:** reutiliza `INotaRepositorio.ObterNaLixeiraAsync`, `ObterPorIdAsync(incluirExcluidas)` e `Remover`, já implementados; a exclusão física usa o cascade de `NotaCategoria`; sem migração.
- **Testes:** ampliação de `NotaServicoTestes`, `NotaRepositorioTestes`, `NotasControllerTestes`, novo `LixeiraControllerTestes` e reforço do teste de bloqueio de exclusão de categoria com nota na lixeira.
- **Produto:** a lixeira não expira automaticamente no MVP; a exclusão definitiva é manual e sempre confirmada.

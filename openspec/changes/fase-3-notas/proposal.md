# Proposal

## Why

A Fase 2 entregou o CRUD de categorias, mas a principal funcionalidade do produto — registrar e consultar notas — ainda não existe. A Fase 3 fecha o ciclo de vida das notas ativas e a consulta refinada para que o usuário consiga criar, listar, detalhar e editar notas, combinando prioridade e categorias, antes de a lixeira entrar na Fase 4.

## What Changes

- Adicionar casos de uso de notas na Aplicação: criar, listar com filtros, detalhar e editar, com DTOs e validações próprias.
- Criar `NotasController` com as rotas `GET/POST /notas/nova`, `GET /notas`, `GET /notas/{id}` e `GET/POST /notas/{id}/editar`.
- Criar ViewModels e views Razor `Index`, `Criar`, `Detalhes` e `Editar`, em português, com formulário de título, descrição, prioridade e checkboxes de categorias.
- Listar apenas notas ativas na ordenação padrão: prioridade decrescente (`Alta`, `Media`, `Baixa`) e, em empate, `CriadaEm` decrescente.
- Permitir filtros combináveis por `categoriaId` e `prioridade`, preservando os valores selecionados na tela e tratando parâmetros inválidos sem erro 500.
- Exibir estado vazio quando não houver notas ou nenhum resultado para os filtros.
- Validar título, prioridade e categorias selecionadas no servidor; categorias inexistentes ou repetidas impedem a gravação.
- Retornar 404 para nota inexistente ou na lixeira nas rotas de detalhe e edição.
- Exibir a contagem de notas ativas por categoria na listagem de categorias, conforme a proposta do PRD, sinalizando que a decisão de produto sobre contar ou não a lixeira continua em aberto.
- Evoluir a navegação principal com acesso a Notas e estado ativo, mantendo Categorias, e redirecionar `GET /` para `/notas`.
- Cobrir a fatia com testes unitários de aplicação e testes de integração HTTP.
- **Fora do escopo:** mover nota para a lixeira, restaurar, excluir definitivamente, exclusão de nota ativa, página personalizada de 404, paginação, busca textual, autenticação e alterações de esquema/migração.

## Capabilities

### New Capabilities

- `notas`: ciclo de vida das notas ativas (criação, listagem, detalhe e edição), incluindo validação de prioridade e categorias, ordenação padrão, filtros combináveis e feedback de erros.

### Modified Capabilities

- `categorias`: a listagem passa a exibir a quantidade de notas ativas por categoria, sem alterar a regra de bloqueio de exclusão que considera também a lixeira.
- `navegacao`: a navegação principal passa a oferecer acesso a Notas além de Categorias, indicando a área ativa.

## Impact

- **Aplicação:** novo serviço de notas e DTOs em `NoteKeeper.Aplicacao/Notas`; extensão de `INotaRepositorio` para consulta filtrada e de `ICategoriaRepositorio` para contagem de notas ativas por categoria.
- **Domínio:** reutiliza `Nota`, `PrioridadeNota` e `NotaCategoria` da Fase 1; nenhuma alteração de invariante é prevista.
- **Web:** `NotasController`, ViewModels em `ViewModels`, views em `Views/Notas`, ajustes em `Views/Categorias/Index.cshtml`, `Views/Shared/_Layout.cshtml`, `InicioController` e registro do serviço em `Program.cs`.
- **Infraestrutura:** novos métodos de consulta em `NotaRepositorio` e `CategoriaRepositorio`; sem migração, pois o esquema da Fase 1 já cobre notas, categorias e vínculos.
- **Testes:** testes unitários de aplicação com repositórios fake e testes de integração de rotas, formulários, validação, filtros, ordenação, 404, antiforgery e contagem de categorias.
- **Produto:** a contagem de notas por categoria será implementada contando apenas notas ativas (proposta do PRD) e ficará sinalizada para a decisão da questão 6; a regra de exclusão de categoria continua contando ativas e lixeira.

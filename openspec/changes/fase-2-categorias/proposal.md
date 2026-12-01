# Proposal

## Why

A Fase 1 entregou domínio, persistência e repositórios, mas ainda não há nenhuma funcionalidade acessível ao usuário. A Fase 2 precisa materializar a primeira fatia vertical do MVP — o CRUD de categorias — para validar o fluxo Web completo (controller → serviço → repositório → Razor), a unicidade case-insensitive e o bloqueio de exclusão com notas vinculadas antes de avançar para as notas.

## What Changes

- Adicionar casos de uso de categorias na camada de Aplicação: listar, criar, renomear e excluir, com DTOs e validações próprias.
- Criar `CategoriasController` com as rotas `/categorias`, `/categorias/nova`, `/categorias/{id}/editar` e `POST /categorias/{id}/excluir`.
- Criar ViewModels e views Razor `Index`, `Criar` e `Editar`, em português, com validação server-side e mensagens de feedback.
- Aplicar unicidade de título case-insensitive na Aplicação e tratar violação do índice único do banco como conflito amigável.
- Bloquear a exclusão de categoria com qualquer nota vinculada, ativa ou na lixeira, informando a quantidade de notas.
- Aplicar Post/Redirect/Get, antiforgery em todos os POST e página 404 para categoria inexistente.
- Evoluir o layout base com navegação principal que exponha a área de Categorias, utilizável em desktop e mobile.
- Cobrir a fatia com testes unitários de aplicação/domínio e testes de integração HTTP.
- **Fora do escopo:** contagem de notas na listagem de categorias (adiada para a Fase 3, conforme decisão do roadmap técnico), edição/exclusão de notas, lixeira, autenticação, paginação e busca textual.

## Capabilities

### New Capabilities

- `categorias`: comportamento de listagem, criação, renomeação e exclusão de categorias, incluindo normalização/unicidade do título, bloqueio de exclusão com notas vinculadas, validação e feedback.
- `navegacao`: casco da aplicação e navegação principal, com acesso à área de Categorias e layout responsivo.

### Modified Capabilities

Nenhuma capability existente é modificada; o projeto ainda não possui specs em `openspec/specs/`.

## Impact

- **Aplicação:** novos serviços/casos de uso, DTOs e validações em `NoteKeeper.Aplicacao/Categorias`.
- **Web:** `CategoriasController`, ViewModels em `Controllers`/`ViewModels`, views em `Views/Categorias`, ajustes em `Views/Shared/_Layout.cshtml` e no `Program.cs` para registrar os serviços.
- **Infraestrutura:** sem alteração de esquema ou migração; reutiliza `ICategoriaRepositorio` e `IUnidadeDeTrabalho` da Fase 1. Pode ser necessário ampliar o repositório para leitura de contagem apenas se a exclusão exigir (já existe `ContarNotasVinculadasAsync`).
- **Testes:** novos testes unitários de aplicação e testes de integração de rotas, formulários, redirects, antiforgery e 404.
- **Banco:** nenhuma migração nova; o índice único de `TituloNormalizado` da Fase 1 passa a ser exercitado pelos fluxos de criação e renomeação.

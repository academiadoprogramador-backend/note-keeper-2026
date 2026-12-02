# Tasks

## 1. Camada de Aplicação

- [x] 1.1 Criar `IRelogio` em `NoteKeeper.Aplicacao/Comum` e `RelogioSistema` em `NoteKeeper.Infraestrutura`; verificar que a solução compila com os novos tipos.
- [x] 1.2 Criar `CategoriaDto`, `ResultadoExclusaoCategoria` e `ICategoriaServico` em `NoteKeeper.Aplicacao/Categorias`; verificar que os contratos compilam e não referenciam EF Core ou ASP.NET Core.
- [x] 1.3 Implementar `CategoriaServico` com listar, obter, criar, renomear e excluir, usando `ICategoriaRepositorio`, `IUnidadeDeTrabalho` e `IRelogio`; verificar que o projeto de Aplicação continua dependendo apenas do Domínio.
- [x] 1.4 Escrever testes unitários de `CategoriaServico` com fakes de repositório/unidade de trabalho e relógio fixo, cobrindo normalização, criação, conflito de título, renomeação, categoria inexistente e exclusão bloqueada por notas; verificar com `dotnet test tests/NoteKeeper.TestesUnitarios --filter FullyQualifiedName~CategoriaServicoTestes`.

## 2. Camada Web

- [x] 2.1 Registrar `ICategoriaServico` e `IRelogio` no `Program.cs`; verificar que a aplicação inicia e o health check `/saude` continua respondendo 200.
- [x] 2.2 Criar `CategoriaListaViewModel` e `CategoriaFormularioViewModel` com Data Annotations em português e limites de 60 caracteres; verificar que os testes de integração de validação compilam e falham apenas pelo controller ausente.
- [x] 2.3 Implementar `CategoriasController` com `Index`, `Criar` (GET/POST), `Editar` (GET/POST) e `Excluir` (POST), tratando `null` como 404, conflito como erro no `ModelState`, PRG e `[ValidateAntiForgeryToken]`; verificar com os testes de integração do grupo.
- [x] 2.4 Criar as views `Views/Categorias/Index.cshtml`, `Criar.cshtml`, `Editar.cshtml` e o partial `_FormularioCategoria.cshtml`, com estado vazio, validação, confirmação de exclusão e textos em português; verificar acessando as três rotas manualmente.
- [x] 2.5 Atualizar `_Layout.cshtml` com navegação responsiva (marca, toggler e item Categorias com estado ativo) e exibição das mensagens `TempData["Sucesso"]`/`TempData["Erro"]`; verificar a navegação em `/categorias` e em viewport pequena.
- [x] 2.6 Adaptar `FabricaWebTestes` para receber uma connection string e substituir o `NoteKeeperDbContext`, e criar um helper para extrair o token antiforgery do HTML do formulário; verificar que os testes existentes de fumaça continuam passando.
- [x] 2.7 Escrever testes de integração HTTP de categorias cobrindo listagem/estado vazio, criação válida, erros de validação, título duplicado, edição válida, 404, exclusão de categoria vazia, exclusão bloqueada por nota ativa e por nota na lixeira, PRG com mensagens e POST sem antiforgery; verificar com `dotnet test tests/NoteKeeper.TestesIntegracao --filter FullyQualifiedName~CategoriasControllerTestes`.
- [x] 2.8 Atualizar o `README.md` com o status da Fase 2, as rotas de categorias e a cobertura de testes da fatia; verificar que os comandos e rotas documentados correspondem ao comportamento implementado.

## 3. Verificação da fatia

- [x] 3.1 Executar `dotnet build NoteKeeper.slnx -c Release` e verificar que não há erros nem violações da regra de dependência entre camadas.
- [x] 3.2 Executar `dotnet test NoteKeeper.slnx` com Docker ativo e verificar que toda a suíte passa, incluindo os testes da Fase 1.
- [x] 3.3 Verificar manualmente o fluxo completo: criar categoria, tentar duplicar com caixa diferente, renomear, excluir categoria vazia e tentar excluir categoria com nota ativa e com nota na lixeira.
- [x] 3.4 Confirmar que nenhum controller acessa `DbContext`, que todas as ações POST usam antiforgery e que nenhuma migração nova foi criada (o esquema da Fase 1 é suficiente).
- [x] 3.5 Executar `openspec validate fase-2-categorias --strict` e verificar que a mudança está válida.

## 4. Exclusão em página dedicada

- [x] 4.1 Adicionar `CategoriaExclusaoDto` e `ObterParaExclusaoAsync` à Aplicação e cobrir com testes unitários (categoria sem notas, com notas e inexistente); verificar com `dotnet test tests/NoteKeeper.TestesUnitarios --filter FullyQualifiedName~CategoriaServicoTestes`.
- [x] 4.2 Criar `CategoriaExclusaoViewModel` e implementar `Excluir` (GET) e `ExcluirConfirmado` (POST) no controller, com 404, PRG para a confirmação quando bloqueada e redirect para a lista no sucesso; verificar com os testes de integração do grupo.
- [x] 4.3 Criar `Views/Categorias/Excluir.cshtml` com título, bloqueio por notas e ações de confirmar/cancelar; substituir o formulário inline da `Index` por link para a confirmação; verificar as rotas manualmente.
- [x] 4.4 Atualizar os testes de integração de categorias para cobrir GET de confirmação sem/com notas, exclusão a partir da página, POST bloqueado com redirect, 404 em GET/POST e antiforgery; verificar com `dotnet test tests/NoteKeeper.TestesIntegracao --filter FullyQualifiedName~CategoriasControllerTestes`.
- [x] 4.5 Atualizar `README.md`, `docs/prd.md` (rota GET e comportamento) e `docs/tdd.md` (view `Excluir`) para refletir a página dedicada; verificar que as rotas documentadas correspondem à aplicação.
- [x] 4.6 Executar build Release, suíte completa, fluxo manual (incluindo confirmação bloqueada) e `openspec validate fase-2-categorias --strict`.

## Workflow follow-up

- Arquivar a mudança após a revisão e a implementação serem aceitas.
- Verificar o resultado arquivado em `openspec/specs/categorias` e `openspec/specs/navegacao`.

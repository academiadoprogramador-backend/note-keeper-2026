# Tasks

## 1. Persistência e contagem de categorias

- [ ] 1.1 Estender `INotaRepositorio.ObterAtivasAsync` com `categoriaId` e `prioridade` opcionais e implementar os filtros em `NotaRepositorio`, mantendo `ExcluidaEm == null`, `Include` de categorias e a ordenação explícita por prioridade e `CriadaEm`; ampliar `NotaRepositorioTestes` com filtros individuais, combinado e ordenação e verificar com `dotnet test tests/NoteKeeper.TestesIntegracao --filter FullyQualifiedName~NotaRepositorioTestes`.
- [ ] 1.2 Adicionar `ObterPorIdsAsync` e `ObterQuantidadesNotasAtivasAsync` a `ICategoriaRepositorio` e implementar em `CategoriaRepositorio`, com a contagem agrupada ignorando notas na lixeira; ampliar `CategoriaRepositorioTestes` e verificar com `dotnet test tests/NoteKeeper.TestesIntegracao --filter FullyQualifiedName~CategoriaRepositorioTestes`.
- [ ] 1.3 Criar `CategoriaListaDto` e alterar `ICategoriaServico.ListarAsync`/`CategoriaServico.ListarAsync` para combinar categorias com as contagens ativas; atualizar `CategoriaRepositorioFake` com os novos métodos e ajustar `CategoriaServicoTestes` para cobrir contagem ativa, categoria vazia e preservação da ordenação; verificar com `dotnet test tests/NoteKeeper.TestesUnitarios --filter FullyQualifiedName~CategoriaServicoTestes`.

## 2. Aplicação de notas

- [ ] 2.1 Criar `NotaDto`, `CategoriaResumoDto`, `INotaServico` e as constantes de mensagens em `NoteKeeper.Aplicacao/Notas`, garantindo que a Aplicação continue sem referências a EF Core ou ASP.NET Core; verificar com `dotnet build src/NoteKeeper.Aplicacao`.
- [ ] 2.2 Implementar `NotaServico` com listar, obter, criar e editar, resolvendo categorias por `ICategoriaRepositorio.ObterPorIdsAsync`, recusando categorias repetidas/inexistentes, usando `IRelogio` e `IUnidadeDeTrabalho` e retornando `null` para nota inexistente ou na lixeira; verificar que o projeto Web ainda compila após o registro previsto na tarefa 3.1.
- [ ] 2.3 Criar `NotaRepositorioFake` e `CategoriaRepositorioFake` (quando necessário) para os testes de aplicação e escrever `NotaServicoTestes` cobrindo criação sem categoria, com várias categorias, prioridade/título inválidos, categoria inexistente/repetida, listagem com filtros, detalhe, edição, atualização de `AtualizadaEm`, preservação de `CriadaEm` e nota inexistente/na lixeira; verificar com `dotnet test tests/NoteKeeper.TestesUnitarios --filter FullyQualifiedName~NotaServicoTestes`.

## 3. Web de notas

- [ ] 3.1 Criar `NotaIndexViewModel`, `NotaListaViewModel`, `NotaFormularioViewModel`, `NotaDetalhesViewModel` e `CategoriaOpcaoViewModel` com Data Annotations em português, limites 120/2.000 e `[BindNever]` nas opções de categoria; registrar `INotaServico` como scoped em `Program.cs` e verificar que a aplicação inicia e `/saude` responde 200.
- [ ] 3.2 Implementar `NotasController` com `Index`, `Criar` (GET/POST), `Detalhes` e `Editar` (GET/POST), incluindo parsing de filtros, mensagem de filtro inválido, 404 para nota inexistente/na lixeira, PRG e `[ValidateAntiForgeryToken]`; verificar a compilação e os testes de fumaça com `dotnet test tests/NoteKeeper.TestesIntegracao --filter FullyQualifiedName~SaudeTestes`.
- [ ] 3.3 Criar `Views/Notas/Index.cshtml` com formulário GET de filtros, tabela responsiva, badges de prioridade, categorias, ações e estados vazios (sem notas e sem resultado), preservando os filtros selecionados; verificar as rotas `/notas`, `/notas?prioridade=Alta` e filtros inválidos manualmente.
- [ ] 3.4 Criar `_FormularioNota.cshtml`, `Criar.cshtml`, `Editar.cshtml` e `Detalhes.cshtml`, com checkboxes de categorias, select de prioridade, validação, dados preservados e ações de salvar/cancelar; verificar a criação sem categoria, com várias categorias e a edição de uma nota existente manualmente.
- [ ] 3.5 Escrever `NotasControllerTestes` cobrindo listagem/estado vazio, ordenação, criação válida sem/com categorias, título/prioridade/categoria inválidos, detalhe, edição com atualização de `AtualizadaEm`, 404 em nota inexistente/lixeira, filtros individuais/combinados, filtros inválidos sem 500, preservação de seleção, PRG, mensagens e POST sem antiforgery; verificar com `dotnet test tests/NoteKeeper.TestesIntegracao --filter FullyQualifiedName~NotasControllerTestes`.

## 4. Contagem na listagem de categorias

- [ ] 4.1 Adicionar `QuantidadeNotasAtivas` a `CategoriaListaViewModel` e a coluna "Notas ativas" em `Views/Categorias/Index.cshtml`; mapear a contagem em `CategoriasController.Index`; ampliar `CategoriasControllerTestes` com contagem de notas ativas, nota na lixeira não somada e categoria sem notas; verificar com `dotnet test tests/NoteKeeper.TestesIntegracao --filter FullyQualifiedName~CategoriasControllerTestes`.
- [ ] 4.2 Confirmar que a contagem da listagem e a contagem de bloqueio de exclusão permanecem separadas: a listagem conta apenas ativas e a exclusão continua bloqueada por ativas e lixeira; verificar com os testes de `CategoriaServicoTestes` e `CategoriasControllerTestes`.

## 5. Navegação, página inicial e documentação

- [ ] 5.1 Atualizar `_Layout.cshtml` com os itens "Notas" e "Categorias", calculando `active` e `aria-current` pelo controller atual; cobrir a navegação em `NotasControllerTestes`/`CategoriasControllerTestes` e verificar que apenas a área atual fica ativa.
- [ ] 5.2 Alterar `InicioController.Index` para redirecionar para `Notas/Index` e adicionar teste de integração de `GET /` retornando redirect para `/notas`; verificar com `dotnet test tests/NoteKeeper.TestesIntegracao --filter FullyQualifiedName~SaudeTestes`.
- [ ] 5.3 Atualizar `README.md` com o status da Fase 3, rotas de notas, contagem de categorias e cobertura de testes; atualizar `docs/prd.md` para registrar que a contagem ativa é a proposta implementada e que a questão 6 segue em aberto; revisar `docs/tdd.md` quanto a rotas/visão de notas e verificar que os comandos e rotas documentados correspondem ao comportamento implementado.

## 6. Verificação integrada

- [ ] 6.1 Executar `dotnet build NoteKeeper.slnx -c Release` e verificar que não há erros nem violações da regra de dependência entre camadas.
- [ ] 6.2 Executar `dotnet test NoteKeeper.slnx` com Docker ativo e verificar que toda a suíte passa, incluindo as fases anteriores.
- [ ] 6.3 Verificar manualmente o fluxo completo: criar nota sem categoria e com várias, listar/filtrar por categoria e prioridade (inclusive combinados), abrir detalhe, editar, tentar editar nota na lixeira (404) e conferir a contagem na listagem de categorias.
- [ ] 6.4 Confirmar que nenhum controller acessa `DbContext`, que todos os POST de nota usam antiforgery, que a ordenação não depende da string persistida e que nenhuma migração nova foi criada.
- [ ] 6.5 Executar `openspec validate fase-3-notas --strict` e verificar que a mudança está válida.

## Workflow follow-up

- Arquivar a mudança após a revisão e a implementação serem aceitas.
- Verificar o resultado arquivado em `openspec/specs/notas`, `openspec/specs/categorias` e `openspec/specs/navegacao`.

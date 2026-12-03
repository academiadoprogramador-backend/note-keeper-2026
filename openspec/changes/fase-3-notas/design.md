# Design

## Context

Ver `proposal.md` — Why. A Fase 1 entregou `Nota`, `PrioridadeNota`, `NotaCategoria`, o mapeamento EF Core, `NotaRepositorio` e os índices de lixeira/prioridade. A Fase 2 entregou o CRUD de categorias, o padrão de serviço de aplicação por agregado, o `IRelogio`, o layout com feedback por `TempData` e a suíte de integração com `FabricaWebTestes`.

O que ainda falta para esta fase:

- `NoteKeeper.Aplicacao/Notas` só possui `INotaRepositorio`; não há serviço, DTOs ou validações de aplicação.
- `NotaRepositorio.ObterAtivasAsync` já ordena por prioridade explícita e `CriadaEm`, mas não aceita filtros.
- A Web não possui `NotasController`, ViewModels ou views de notas.
- A listagem de categorias não exibe contagem e `ICategoriaRepositorio` só conta todas as notas vinculadas (para o bloqueio de exclusão).
- `InicioController` ainda exibe uma página provisória.

As convenções de camadas, nomes, validação, testes e mensagens estão em `docs/tdd.md` (seções 4, 6, 7, 8, 9 e 10) e são normativas.

## Goals / Non-Goals

**Goals:**

- Entregar a fatia vertical completa de notas ativas: Aplicação → Web → views → testes.
- Manter controllers finos, sem `DbContext` e sem consultas diretas.
- Reutilizar as invariantes de `Nota` e a ordenação explícita de prioridade já existentes.
- Aplicar validação em três níveis (ViewModel, Aplicação e Domínio), PRG e antiforgery.
- Expor filtros combináveis com preservação de estado e tratamento amigável de valores inválidos.
- Exibir a contagem de notas ativas por categoria sem alterar a regra de bloqueio de exclusão.

**Non-Goals:**

- Mover para a lixeira, restaurar ou excluir notas (Fase 4).
- Editar notas na lixeira ou exibi-las na listagem/detalhe padrão.
- Página 404 personalizada, paginação, busca textual, ordenação configurável ou API JSON.
- Alterar o esquema, criar migração ou modificar invariantes de domínio.
- Decidir definitivamente a política de contagem de categorias; a implementação segue a proposta de contar apenas ativas e fica sinalizada para Produto.

## Decisions

### 1. Serviço único `INotaServico` em `NoteKeeper.Aplicacao/Notas`

Criar `INotaServico` e `NotaServico` com:

- `ListarAsync(Guid? categoriaId, PrioridadeNota? prioridade, CancellationToken)` → `IReadOnlyList<NotaDto>`.
- `ObterAsync(Guid id, CancellationToken)` → `NotaDto?`.
- `CriarAsync(string titulo, string? descricao, PrioridadeNota prioridade, IReadOnlyCollection<Guid> categoriaIds, CancellationToken)` → `NotaDto`.
- `EditarAsync(Guid id, string titulo, string? descricao, PrioridadeNota prioridade, IReadOnlyCollection<Guid> categoriaIds, CancellationToken)` → `NotaDto?`.

O serviço depende de `INotaRepositorio`, `ICategoriaRepositorio`, `IUnidadeDeTrabalho` e `IRelogio`. `NotaDto` carrega `Id`, `Titulo`, `Descricao`, `Prioridade`, `Categorias` (`CategoriaResumoDto` com `Id` e `Titulo`), `CriadaEm` e `AtualizadaEm`.

- **Por que:** segue o padrão já adotado em `CategoriaServico`, mantém a Web sem acesso ao domínio persistido e concentra a orquestração transacional.
- **Alternativas descartadas:** uma pasta/handler por caso de uso (o TDD sugere, mas a Fase 2 consolidou o padrão de serviço por agregado e a mudança criaria duas convenções); regra no controller (viola a direção de dependências e dificulta testes).

### 2. Categorias da nota validadas na Aplicação antes de salvar

`ICategoriaRepositorio` ganha `ObterPorIdsAsync(IEnumerable<Guid> ids, CancellationToken)`. O `NotaServico`:

1. normaliza a lista de identificadores;
2. recusa identificadores repetidos com `ExcecaoValidacaoDominio`;
3. busca as categorias e recusa quando a quantidade encontrada for menor que a solicitada, lançando `ExcecaoValidacaoDominio` com `MensagemCategoriaInvalida`;
4. só então cria/atualiza a nota e chama `DefinirCategorias`.

- **Por que:** o domínio só conhece `Categoria` já materializada; a existência é uma regra de aplicação. A checagem explícita também evita depender de `DbUpdateException` para uma entrada esperada.
- **Alternativas descartadas:** deixar o banco falhar por FK (erro 500 e mensagem ruim); buscar categoria por categoria dentro do domínio (acopla domínio a persistência).

### 3. Filtros na consulta e ordenação explícita

`INotaRepositorio.ObterAtivasAsync` passa a aceitar `Guid? categoriaId`, `PrioridadeNota? prioridade` e `CancellationToken`, mantendo `ExcluidaEm == null` e a ordenação:

```csharp
.OrderByDescending(nota =>
    nota.Prioridade == PrioridadeNota.Alta ? 3
    : nota.Prioridade == PrioridadeNota.Media ? 2
    : 1)
.ThenByDescending(nota => nota.CriadaEm)
```

O filtro de categoria usa `nota.Categorias.Any(categoria => categoria.Id == categoriaId)`; o de prioridade usa igualdade com o enum. As categorias continuam incluídas via `Include` para a listagem.

- **Por que:** atende ao TDD 6.6 e ao critério de que a ordenação não depende da ordem alfabética da string persistida. A assinatura com parâmetros opcionais preserva as chamadas existentes.
- **Alternativas descartadas:** ordenar em memória (perde o índice e cresce com o volume); filtrar depois do `ToListAsync` (desnecessário); criar uma consulta separada por combinação (duplicação).

### 4. Parsing e validação de filtros na Web

`NotasController.Index` recebe `string? categoriaId` e `string? prioridade` (não `Guid?`/enum) para controlar mensagens em português. O controller:

- tenta converter `categoriaId` com `Guid.TryParse`; se o formato for inválido, marca o filtro como inválido;
- quando o formato é válido, consulta `ICategoriaServico.ObterAsync` para distinguir categoria inexistente de categoria vazia;
- aceita `prioridade` somente quando o texto corresponde a `Baixa`, `Media` ou `Alta` (sem diferenciar caixa), rejeitando valores numéricos e desconhecidos;
- ignora apenas os filtros inválidos, mantém os válidos e envia a mensagem `Categoria ou prioridade inválida. Os filtros inválidos foram ignorados.`.

`NotaIndexViewModel` expõe `Notas`, `Categorias`, `CategoriaId`, `Prioridade`, `MensagemFiltroInvalido` e `TemFiltros`. A mensagem é renderizada na própria view, não via `TempData`, porque a requisição é GET e o estado precisa ser determinístico no teste.

- **Por que:** o model binding padrão de `Guid`/enum produz mensagens genéricas e pode transformar `categoriaId` malformado em `null` sem feedback. O parsing explícito garante 200 com mensagem amigável e preserva os filtros válidos.
- **Alternativas descartadas:** usar `Guid?` e confiar no ModelState (mensagem em inglês e perda do filtro); devolver 400 (contraria o critério de não gerar erro 500 e a expectativa de tela amigável); listar todas as notas ignorando todos os filtros ao primeiro erro (perde filtros válidos).

### 5. Contagem de notas ativas na listagem de categorias

Criar `CategoriaListaDto(Guid Id, string Titulo, int QuantidadeNotasAtivas)` e um novo método em `ICategoriaRepositorio`:

```csharp
Task<IReadOnlyDictionary<Guid, int>> ObterQuantidadesNotasAtivasAsync(
    CancellationToken cancellationToken = default);
```

A implementação agrupa `NotaCategorias` por `CategoriaId`, juntando `Notas` e filtrando `ExcluidaEm == null`, em uma única consulta. `CategoriaServico.ListarAsync` busca categorias e contagens e devolve `CategoriaListaDto`; o controller mapeia para `CategoriaListaViewModel(Id, Titulo, QuantidadeNotasAtivas)` e a view adiciona a coluna "Notas ativas".

`ObterAsync`, `RenomearAsync`, `ExcluirAsync` e o bloqueio de exclusão continuam usando `ContarNotasVinculadasAsync`, que inclui a lixeira. Não há alteração na regra de exclusão.

- **Por que:** a proposta do PRD é contar apenas ativas; uma consulta agregada evita N+1. Manter os dois métodos separados deixa explícito que a contagem da tela e a contagem de bloqueio têm políticas diferentes.
- **Alternativas descartadas:** reutilizar `ContarNotasVinculadasAsync` na listagem (contaria lixeira e contrariaria a proposta); carregar notas e contar em memória (mais dados e sem ganho); adicionar a contagem ao `CategoriaDto` existente (confunde o DTO de edição com o de listagem).

### 6. Estrutura Web de notas

- `NotasController` em `Controllers`, com `[Route("notas")]` e actions `Index`, `Criar` (GET/POST), `Detalhes`, `Editar` (GET/POST). POSTs com `[ValidateAntiForgeryToken]`.
- Rotas: `GET /notas`, `GET/POST /notas/nova`, `GET /notas/{id:guid}`, `GET/POST /notas/{id:guid}/editar`.
- ViewModels em `ViewModels`: `NotaIndexViewModel`, `NotaListaViewModel`, `NotaFormularioViewModel`, `NotaDetalhesViewModel`, `CategoriaOpcaoViewModel`.
- Views em `Views/Notas`: `Index.cshtml`, `Criar.cshtml`, `Detalhes.cshtml`, `Editar.cshtml` e o partial `_FormularioNota.cshtml`.
- `Index`: formulário GET de filtros, tabela responsiva com título, prioridade (badge), categorias, atualização e ações; estado vazio sem notas; estado vazio com filtros sem resultado; link "Nova nota".
- `Detalhes`: título, descrição, prioridade, categorias, `CriadaEm`, `AtualizadaEm`, ações de editar e voltar.
- `_FormularioNota`: título, descrição, select de prioridade e checkboxes de categorias, com validação e botões salvar/cancelar.
- `_Layout.cshtml`: itens "Notas" e "Categorias", com classe `active` e `aria-current` calculados pelo controller atual; "Notas" fica ativo em todo o `NotasController`.
- `InicioController.Index` passa a redirecionar para `Notas/Index`, conforme o mapa de rotas do PRD. A view `Views/Inicio/Index.cshtml` pode permanecer sem uso nesta fase.

- **Por que:** segue os nomes de actions/views do TDD 10.4 e o padrão visual da Fase 2; o partial evita duplicar o formulário entre criar e editar.
- **Alternativas descartadas:** AJAX/JSON (fora do MVP); filtros via POST (quebra a semântica de consulta e o compartilhamento de URL); uma view separada para cada ação de detalhe/edição (desnecessário).

### 7. ViewModel de nota e mensagens

`NotaFormularioViewModel`:

- `Guid? Id`;
- `Titulo` com `[Required]` e `[StringLength(120)]`;
- `Descricao` com `[StringLength(2000)]`;
- `Prioridade` como `string?` com `[Required]`, permitindo ao controller validar o valor e devolver mensagem em português;
- `CategoriasSelecionadas` como `List<Guid>`;
- `CategoriasDisponiveis` como `[BindNever] IReadOnlyList<CategoriaOpcaoViewModel>` para evitar overposting.

O controller converte `Prioridade` com `Enum.TryParse` + `Enum.IsDefined`; valor ausente ou inválido adiciona `ModelState` com `"Selecione uma prioridade válida."`. Categorias inexistentes/repetidas chegam como `ExcecaoValidacaoDominio` e são adicionadas ao `ModelState` do campo `CategoriasSelecionadas`. Erros de domínio de título/descrição também são convertidos em erro de campo, como em Categorias.

- **Por que:** prioridade como string evita a mensagem genérica de binding do enum e mantém o formulário reexibido com os dados. O `[BindNever]` impede que o cliente altere a lista de opções.
- **Alternativas descartadas:** enum no ViewModel (mensagem de binding fora do padrão PT-BR); validação apenas no domínio (perde mensagens por campo); ViewBag para categorias (menos tipado e mais frágil).

### 8. Detalhe/edição de nota na lixeira

As consultas de detalhe e edição usam `INotaRepositorio.ObterPorIdAsync(id)` sem `incluirExcluidas`, portanto nota na lixeira retorna `null` e o controller responde 404. A listagem usa apenas `ObterAtivasAsync`.

- **Por que:** atende ao critério de 404 para nota na lixeira na edição e mantém a lixeira isolada para a Fase 4.
- **Alternativas descartadas:** consultar com `incluirExcluidas` e checar `EstaNaLixeira` no controller (duplica a regra e permite esquecer a checagem).

### 9. Composição e registro

Registrar `INotaServico` como scoped em `Program.cs`. Nenhuma migração nova é necessária: `NotaConfiguracao` já cria tabela, índices e relacionamentos; a contagem usa o índice de `NotaCategoria.CategoriaId` e o filtro de ativas usa o índice de `Notas.ExcluidaEm`.

### 10. Testes

- **Unitários de Aplicação** (`NotaServicoTestes`): fakes de `INotaRepositorio`, `ICategoriaRepositorio`, `IUnidadeDeTrabalho` e relógio fixo. Cobrir criação sem/with várias categorias, prioridade inválida, título vazio/limite, categoria inexistente/repetida, listagem com filtros, detalhe, edição, atualização de `AtualizadaEm`, preservação de `CriadaEm`, nota inexistente e nota na lixeira.
- **Unitários de Categorias:** atualizar `CategoriaServicoTestes` para a contagem ativa e para o novo `CategoriaListaDto`.
- **Integração HTTP** (`NotasControllerTestes`): banco SQL Server isolado por teste, `AllowAutoRedirect = false`, helper de antiforgery existente. Cobrir listagem/ordenação/estado vazio, criação com/sem categorias, validações, categoria inexistente, detalhe, edição, 404 em nota inexistente/lixeira, filtros isolados/combinados, filtros inválidos, preservação de seleção, mensagens, PRG e POST sem antiforgery.
- **Integração de persistência:** ampliar `NotaRepositorioTestes` para filtros por categoria/prioridade/combinado; ampliar `CategoriaRepositorioTestes` para a contagem que ignora lixeira.
- **Navegação:** teste de `/` redirecionando para `/notas`, item Notas ativo, itens Notas/Categorias presentes e ausência de 500.

## Risks / Trade-offs

- **Contagem ativa versus política de produto em aberto** → implementar a proposta do PRD, exibir a coluna como "Notas ativas" e registrar no README/PRD que a questão 6 continua aberta; se Produto decidir incluir a lixeira, só a consulta de contagem da listagem muda.
- **Mensagem de filtro inválido em GET** → manter a mensagem no ViewModel e não em `TempData`, garantindo que o teste e a tela vejam o mesmo estado sem depender de sessão.
- **Categoria removida entre a validação e o `SaveChanges`** → a FK `ON DELETE RESTRICT` e a `UnidadeDeTrabalho` já convertem SQL 547 em conflito; o controller trata `ExcecaoDominio` como erro de formulário, sem 500.
- **Duplicidade de categorias em requisição maliciosa** → validar a lista na Aplicação antes de materializar; o domínio repete a checagem como defesa em profundidade.
- **N+1 na listagem de notas** → usar `Include` único e a ordenação no banco; a lista de categorias vem da mesma consulta.
- **Título de nota não colapsa espaços internos** → o domínio já define apenas `Trim`; não alterar a invariante nesta fase para não quebrar testes e contratos da Fase 1.
- **Root redirecionando para `/notas`** → a página provisória deixa de ser acessível; documentar no README e manter `/saude` e `/erro` inalterados.

## Migration Plan

1. Estender `INotaRepositorio` e `ICategoriaRepositorio` e implementar as consultas na Infraestrutura, sem migração.
2. Criar DTOs, `INotaServico` e `NotaServico`; ajustar `CategoriaListaDto`/`CategoriaServico`.
3. Registrar `INotaServico` em `Program.cs`.
4. Criar `NotasController`, ViewModels, views e partial; ajustar layout, listagem de categorias e `InicioController`.
5. Adicionar/atualizar testes unitários e de integração.
6. Executar `dotnet build`, a suíte e o fluxo manual; atualizar README, PRD (questão 6) e TDD se necessário.

Rollback: remover as rotas/views/serviço e reverter os métodos de consulta; nenhuma migração ou dado existente é alterado. A restauração da página inicial provisória é um único `return View()` em `InicioController`.

## Open Questions

- A política de contagem de notas por categoria (ativas versus ativas + lixeira) permanece em aberto com Produto (questão 6 do PRD). A implementação segue a proposta de contar apenas ativas e não bloqueia a fase; uma mudança futura fica restrita à consulta de listagem.

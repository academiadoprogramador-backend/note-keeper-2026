# Design

## Context

Ver `proposal.md` — Why. A Fase 1 deixou prontos domínio (`Categoria` com normalização e `TituloNormalizado`), persistência (`CategoriaRepositorio`, `UnidadeDeTrabalho`) e o índice único de `TituloNormalizado`. A camada de Aplicação ainda só expõe contratos de repositório; a Web só tem `InicioController` e o layout padrão. As convenções de código, camadas e testes estão em `docs/tdd.md` (seções 4, 7, 8, 9 e 10) e são normativas para esta fase.

Decisão registrada para esta fase: a contagem de notas na listagem de categorias fica para a Fase 3, conforme o roadmap técnico. A contagem de notas vinculadas continua sendo usada apenas para bloquear a exclusão, incluindo notas na lixeira.

## Goals / Non-Goals

**Goals:**

- Entregar a fatia vertical completa de categorias: Aplicação → Web → views → testes.
- Manter controllers finos, sem acesso a `DbContext` e sem regra de negócio.
- Expor mensagens e validações em português do Brasil, com PRG e antiforgery.
- Garantir unicidade case-insensitive na Aplicação e tratar a violação do índice único como conflito amigável.
- Deixar a fatia coberta por testes unitários de serviço e testes de integração HTTP reais.

**Non-Goals:**

- Contagem de notas na listagem (Fase 3).
- Edição, exclusão ou lixeira de notas (Fases 3 e 4).
- Página 404 personalizada e tratamento global de erros (Fase 5); nesta fase, recurso inexistente responde com status 404.
- Autenticação, paginação, busca, API JSON ou novas migrações.

## Decisions

### 1. Serviço de aplicação único para o CRUD de categorias

Criar `ICategoriaServico` e `CategoriaServico` em `NoteKeeper.Aplicacao/Categorias`, com métodos `ListarAsync`, `ObterAsync`, `CriarAsync`, `RenomearAsync` e `ExcluirAsync`. O serviço orquestra repositório + unidade de trabalho e devolve DTOs (`CategoriaDto`), mantendo a Web sem acesso ao domínio persistido.

- **Por que:** o TDD prevê "serviço de aplicação, DTOs e validações" e controllers finos. Um serviço por agregado é suficiente nesta fase.
- **Alternativas descartadas:** um handler por caso de uso (complexidade e dependência desnecessárias para o MVP); regra no controller (viola a regra de dependência e dificulta testes).

### 2. Resultado explícito para exclusão e `null` para não encontrado

`ObterAsync`/`RenomearAsync` devolvem `null` quando a categoria não existe; o controller traduz em `NotFound()`. `ExcluirAsync` devolve um resultado (`Excluida`, `NaoEncontrada` ou `PossuiNotas` com a quantidade), em vez de usar exceção para um desfecho de negócio esperado. Título duplicado continua lançando `ExcecaoConflitoDominio`, inclusive quando a violação vem do índice único.

- **Por que:** o bloqueio de exclusão precisa carregar a quantidade de notas para a mensagem e é um fluxo esperado, não excepcional.
- **Alternativas descartadas:** lançar exceção com a mensagem pronta (acopla texto de UI à Aplicação e dificulta o teste do número); devolver `bool` (perde o motivo e a contagem).

### 3. Relógio injetável para datas UTC

Adicionar `IRelogio` em `NoteKeeper.Aplicacao/Comum`, com `DateTime AgoraUtc`, e `RelogioSistema` na Infraestrutura. O serviço usa o relógio ao criar e renomear, e os testes unitários usam um relógio fixo.

- **Por que:** os casos de uso precisam de `CriadaEm`/`AtualizadaEm` determinísticos nos testes, sem duplicar `DateTime.UtcNow` pelo código.
- **Alternativas descartadas:** `Func<DateTime>` (menos explícito); usar `DateTime.UtcNow` direto (testes frágeis).

### 4. Validação em três níveis, com o servidor como fonte da verdade

- **ViewModel:** Data Annotations (`Required`, `StringLength(60)`) para feedback por campo.
- **Aplicação:** normalização via `Categoria.NormalizarTitulo`, verificação de duplicidade com `ExisteTituloAsync` e tradução de conflito.
- **Domínio:** invariantes de `Categoria.Criar`/`Renomear`.

O controller só adiciona erros ao `ModelState` e reexibe a view com status 200 quando a validação falha. A validação client-side permanece complementar.

- **Por que:** atende ao TDD (seção 8.1) e evita que a UI seja a única barreira.
- **Alternativas descartadas:** validar apenas no domínio (perde mensagens por campo e preservação de dados); validar apenas no ViewModel (não protege outras entradas).

### 5. Unicidade na Aplicação e no banco

O serviço verifica `ExisteTituloAsync` antes de salvar, ignorando o próprio `Id` na edição. A `UnidadeDeTrabalho` já converte SQL 2601/2627 em `ExcecaoConflitoDominio`; o controller captura essa exceção e devolve a mensagem "Já existe uma categoria com este título." no formulário. Para exclusão, SQL 547 também já é convertido em conflito.

- **Por que:** cobre requisições concorrentes sem depender só da verificação prévia.
- **Alternativas descartadas:** confiar apenas no índice único (erro 500 sem mensagem amigável); confiar apenas na verificação (corrida entre checagem e `DELETE`).

### 6. Estrutura Web

- `CategoriasController` em `Controllers`, actions `Index`, `Criar` (GET/POST), `Editar` (GET/POST) e `Excluir` (POST), com `[ValidateAntiForgeryToken]` nos POST.
- ViewModels em `ViewModels`: `CategoriaListaViewModel` (Id, Titulo) e `CategoriaFormularioViewModel` (Id opcional, Titulo com Data Annotations).
- Views em `Views/Categorias`: `Index.cshtml`, `Criar.cshtml` e `Editar.cshtml`, com um partial `_FormularioCategoria.cshtml` compartilhado.
- `_Layout.cshtml`: navbar com marca, toggler responsivo e item "Categorias" com estado ativo; área de alertas lendo `TempData["Sucesso"]`/`TempData["Erro"]`.
- Mensagens: `TempData` para sucesso/erro; `ModelState` para validação; confirmação via `onclick="return confirm(...)"` no formulário de exclusão.

- **Por que:** segue as convenções de nomes e pastas do TDD (seções 10.4) e mantém o fluxo PRG.
- **Alternativas descartadas:** retornar JSON/API (fora do MVP); usar AJAX para exclusão (dependência de JS desnecessária).

### 7. Composição e registro

Registrar em `Program.cs` o `ICategoriaServico` (scoped) e o `IRelogio` (singleton). Nenhuma migração nova é necessária; o esquema da Fase 1 já atende.

### 8. Testes

- **Unitários de Aplicação** (`NoteKeeper.TestesUnitarios/Aplicacao/CategoriaServicoTestes`): fakes manuais de `ICategoriaRepositorio` e `IUnidadeDeTrabalho` + relógio fixo, no padrão `Acao_Cenario_ResultadoEsperado`.
- **Integração HTTP** (`NoteKeeper.TestesIntegracao/Web/CategoriasControllerTestes`): banco SQL Server isolado por teste via `SqlServerTestesFixture`, `FabricaWebTestes` com connection string e sem auto-migração/seed, e `AllowAutoRedirect = false` para verificar redirects.
- A fábrica de testes ganha um construtor que recebe a connection string e substitui o registro do `NoteKeeperDbContext`.
- Antiforgery é exercitado de verdade: helper extrai o token do HTML do formulário e o envia no POST; um teste dedicado envia POST sem token e espera 400.
- Para o bloqueio de exclusão, o teste cria nota ativa e nota na lixeira diretamente pelo contexto do banco de teste, depois chama `POST /categorias/{id}/excluir`.

## Risks / Trade-offs

- **Acoplamento do texto de conflito à Aplicação** → manter a mensagem de duplicidade em um único ponto e reutilizá-la no `ModelState`; o texto de exclusão bloqueada fica no controller, pois depende do contexto da tela.
- **Testes de integração pesados (Testcontainers)** → reutilizar o container já compartilhado pela fixture e criar apenas o banco por teste, como na Fase 1.
- **Diferença entre contagem de bloqueio e listagem** → documentar que a listagem não exibe contagem nesta fase; a exclusão continua contando todas as notas, inclusive da lixeira.
- **Concorrência entre verificação e gravação** → o índice único e a tradução de SQL 2601/2627 cobrem a corrida; última escrita prevalece, conforme TD-16.
- **Sem página 404 personalizada nesta fase** → status 404 correto agora; a página amigável entra na Fase 5 sem alterar o contrato.

## Migration Plan

1. Adicionar contratos e serviço na Aplicação, sem alterar o esquema.
2. Registrar serviço e relógio em `Program.cs`.
3. Criar controller, ViewModels e views; ajustar o layout.
4. Adicionar testes unitários e de integração.
5. Executar `dotnet build` e a suíte; verificar o fluxo manual em `/categorias`.

Rollback: remover as rotas/views/serviço; nenhuma migração ou dado existente é alterado.

## Open Questions

- Nenhuma pendência que altere specs, abordagem ou tarefas. A contagem de notas na listagem e a política de contagem (ativas versus lixeira) permanecem para a decisão de produto da Fase 3.

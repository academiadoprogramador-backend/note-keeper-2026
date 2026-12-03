# Design

## Context

Ver `proposal.md` — Why. A Fase 1 já entregou `Nota.ExcluidaEm`, `Nota.EstaNaLixeira`, `Nota.MoverParaLixeira` e `Nota.Restaurar`, além de `INotaRepositorio.ObterNaLixeiraAsync`, `ObterPorIdAsync(incluirExcluidas)` e `Remover`. O mapeamento EF Core já define o índice `IX_Notas_ExcluidaEm` e o cascade de `NotaCategoria.NotaId` → `Notas.Id`. A Fase 2 entregou o padrão de confirmação de exclusão em página própria para categorias e o bloqueio que conta notas ativas e na lixeira. A Fase 3 entregou `NotasController`, `NotaServico`, DTOs, ViewModels, views e a suíte de integração HTTP.

O que falta para esta fase:

- `INotaServico`/`NotaServico` não expõem mover, listar, restaurar ou excluir definitivamente.
- `NotasController` não possui ação de exclusão e as views de listagem/detalhe não oferecem "Excluir".
- Não existe `LixeiraController`, ViewModel, view nem item de navegação.
- Não há testes unitários dos casos de uso da lixeira nem testes HTTP de `/lixeira`.

As convenções de camadas, rotas, mensagens, PRG, antiforgery e testes estão em `docs/tdd.md` (seções 4, 6, 7, 8, 9, 10 e 12.8) e em `docs/prd.md` (seções 5, 7 e 8) e são normativas.

## Goals / Non-Goals

**Goals:**

- Entregar a fatia vertical da lixeira: Aplicação → Web → views → testes.
- Manter controllers finos, sem acesso a `DbContext`, e reutilizar as invariantes de `Nota`.
- Distinguir "não encontrada" de "operação inválida para nota ativa" sem transformar regra de negócio em erro 500.
- Preservar vínculos com categorias na restauração e removê-los no cascade na exclusão definitiva.
- Confirmar as ações destrutivas sem criar rotas GET adicionais fora do mapa de rotas do PRD.
- Cobrir o bloqueio de exclusão de categoria por nota na lixeira com teste explícito.

**Non-Goals:**

- Expiração automática, limpeza agendada, restauração ou exclusão em massa.
- Página de confirmação dedicada para nota/lixeira (o mapa de rotas do PRD define apenas POST).
- Alterar o domínio, o esquema, os índices ou criar migração.
- Editar nota na lixeira, listar notas na lixeira em `/notas` ou permitir exclusão definitiva de nota ativa.
- Autenticação, multiusuário, paginação ou busca.

## Decisions

### 1. Casos de uso da lixeira em `INotaServico`/`NotaServico`

Estender o serviço existente em `NoteKeeper.Aplicacao/Notas` com:

```csharp
Task<ResultadoOperacaoNota> MoverParaLixeiraAsync(Guid id, CancellationToken);
Task<IReadOnlyList<NotaLixeiraDto>> ListarNaLixeiraAsync(CancellationToken);
Task<NotaLixeiraDto?> ObterNaLixeiraAsync(Guid id, CancellationToken);
Task<ResultadoOperacaoNota> RestaurarAsync(Guid id, CancellationToken);
Task<ResultadoOperacaoNota> ExcluirDefinitivamenteAsync(Guid id, CancellationToken);
```

Criar `StatusOperacaoNota` (`Sucesso`, `NaoEncontrada`, `NotaAtiva`) e `ResultadoOperacaoNota(StatusOperacaoNota Status)`. O serviço usa `IRelogio.AgoraUtc`, `INotaRepositorio` e `IUnidadeDeTrabalho`:

- mover busca a nota ativa com `ObterPorIdAsync(id)`, chama `MoverParaLixeira` e salva;
- restaurar e excluir definitivamente buscam com `incluirExcluidas: true`, verificam `EstaNaLixeira`, chamam `Restaurar` ou `Remover` e salvam;
- `ObterNaLixeiraAsync` busca com `incluirExcluidas: true` e retorna `null` para nota ativa ou inexistente, alimentando a view de confirmação da exclusão definitiva;
- nota ausente retorna `NaoEncontrada`; nota ativa nas operações de lixeira retorna `NotaAtiva`; sucesso retorna `Sucesso`.

- **Por que:** mantém o padrão de serviço por agregado da Fase 2/3, concentra a unidade de trabalho e dá ao controller um contrato explícito para 404, conflito e sucesso. Evita capturar `ExcecaoValidacaoDominio` para um caso esperado e evita 500.
- **Alternativas descartadas:** lógica no controller (viola a direção das dependências); deixar o domínio lançar e capturar no controller (mistura conflito esperado com erro de formulário); retornar `bool` (não distingue inexistente de nota ativa).

### 2. `NotaLixeiraDto` dedicado

Criar um record `NotaLixeiraDto(Guid Id, string Titulo, PrioridadeNota Prioridade, IReadOnlyList<CategoriaResumoDto> Categorias, DateTime ExcluidaEm)`. O mapeamento ordena as categorias por título, como em `NotaDto`. A listagem usa `ObterNaLixeiraAsync`, que já filtra `ExcluidaEm != null`, inclui categorias e ordena por `ExcluidaEm` decrescente.

- **Por que:** expõe apenas o que a tela precisa (incluindo a data de exclusão, que uma nota ativa não tem) e mantém o contrato da lixeira separado do contrato de notas ativas. Segue a separação já usada entre `CategoriaDto` e `CategoriaListaDto`.
- **Alternativas descartadas:** adicionar `ExcluidaEm` a `NotaDto` (obriga a tratar nulo em todas as telas ativas e mistura contratos); usar a entidade de domínio na view (acopla a Web ao domínio persistido).

### 3. `NotasController.Excluir` e atualização das views de notas

Adicionar duas ações sobre a mesma rota:

```csharp
[HttpGet("{id:guid}/excluir")]
public async Task<IActionResult> Excluir(Guid id, CancellationToken cancellationToken)

[HttpPost("{id:guid}/excluir")]
[ValidateAntiForgeryToken]
public async Task<IActionResult> ExcluirConfirmado(Guid id, CancellationToken cancellationToken)
```

O GET busca a nota ativa com `ObterAsync`, responde 404 para nota inexistente/na lixeira e devolve `NotaExclusaoViewModel` para `Views/Notas/Excluir.cshtml`, com título, categorias e ações confirmar/cancelar. O POST mapeia `NaoEncontrada` para `NotFound()`, `Sucesso` para `TempData["Sucesso"] = "Nota movida para a lixeira."` e redireciona para `Index`. As views `Notas/Index.cshtml` e `Notas/Detalhes.cshtml` passam a exibir um link "Excluir" para a view de confirmação.

- **Por que:** segue o padrão de confirmação em página própria já usado em Categorias e atende ao pedido de não usar diálogo do navegador. A rota POST permanece a mesma do PRD; o GET apenas antecede a confirmação.
- **Alternativas descartadas:** diálogo `confirm` nativo (substituído por decisão de produto); modal com AJAX (fora do MVP e sem URL própria de confirmação).

### 4. Confirmação das ações destrutivas em views próprias

Mover para a lixeira e excluir definitivamente passam por views dedicadas:

- `GET /notas/{id}/excluir` → `Views/Notas/Excluir.cshtml`; confirmação POST para a mesma rota.
- `GET /lixeira/{id}/excluir-definitivamente` → `Views/Lixeira/ExcluirDefinitivamente.cshtml`; confirmação POST para a mesma rota.

Os formulários usam o tag helper e antiforgery; cancelar retorna para `/notas` ou `/lixeira` sem executar a operação. A restauração continua sendo um POST direto, sem confirmação. Nenhuma view usa `onsubmit="return confirm(...)"`.

- **Por que:** oferece confirmação explícita, testável e com contexto (título, categorias e data de exclusão), sem depender de JavaScript. Segue o padrão de exclusão de categoria já existente no projeto.
- **Alternativas descartadas:** diálogo do navegador (não permite contexto nem aparência consistente); modal Bootstrap (mais JavaScript e sem rota própria).

### 5. `LixeiraController`, ViewModel e view

Criar `LixeiraController` em `Controllers` com `[Route("lixeira")]`:

- `GET /lixeira` → `Index`, que chama `ListarNaLixeiraAsync` e devolve `LixeiraIndexViewModel` com `Notas` (`NotaLixeiraViewModel`: `Id`, `Titulo`, `Prioridade`, `Categorias`, `ExcluidaEm`).
- `POST /lixeira/{id:guid}/restaurar` → `Restaurar`, com `[ValidateAntiForgeryToken]`; `NaoEncontrada` → 404; `NotaAtiva` → `TempData["Erro"] = "A nota não está na lixeira."` e redirect para `Index`; `Sucesso` → `TempData["Sucesso"] = "Nota restaurada com sucesso."` e redirect para `Index`.
- `GET /lixeira/{id:guid}/excluir-definitivamente` → `ExcluirDefinitivamente`, que chama `ObterNaLixeiraAsync`, responde 404 para nota ativa/inexistente e devolve a view de confirmação com título, categorias e data de exclusão.
- `POST /lixeira/{id:guid}/excluir-definitivamente` → `ExcluirDefinitivamenteConfirmado`, com `[ValidateAntiForgeryToken]`; `NaoEncontrada` → 404; `NotaAtiva` → `TempData["Erro"] = "Apenas notas na lixeira podem ser excluídas definitivamente."` e redirect para `Notas/Index`; `Sucesso` → `TempData["Sucesso"] = "Nota excluída definitivamente."` e redirect para `Index`.

A view `Views/Lixeira/Index.cshtml` usa tabela responsiva com título, prioridade (badge), categorias e data de exclusão, além do formulário de restauração e do link para a view de confirmação da exclusão definitiva. O estado vazio explica que não há notas na lixeira e oferece link para `/notas`.

- **Por que:** segue os nomes de controller/actions/rotas do TDD 10.4 e o padrão visual das Fases 2/3. O erro de nota ativa na exclusão definitiva volta para `/notas`, onde a nota realmente está, mantendo a mensagem visível.
- **Alternativas descartadas:** colocar as ações no `NotasController` (contraria o módulo Lixeira do TDD); devolver 409/400 (a aplicação usa PRG com mensagem amigável); redirecionar nota ativa para `/lixeira` (a nota não aparece lá).

### 6. Navegação principal

Atualizar `Views/Shared/_Layout.cshtml` para calcular `lixeiraAtivo` pelo controller atual e adicionar o item "Lixeira" (`asp-controller="Lixeira"`, `asp-action="Index"`), com `active` e `aria-current="page"` quando a área estiver ativa. "Notas" continua ativo apenas no `NotasController`.

- **Por que:** atende ao item de navegação do PRD e mantém a indicação de área ativa consistente com as Fases 2/3.
- **Alternativas descartadas:** marcar "Notas" como ativo também na lixeira (duas áreas ativas ao mesmo tempo); link sem estado ativo (quebra a expectativa de navegação).

### 7. Sem alterações de domínio, esquema ou categoria

A lixeira reutiliza `Nota.MoverParaLixeira`, `Nota.Restaurar`, `EstaNaLixeira`, `ExcluidaEm` e o cascade já configurado. `CategoriaRepositorio.ContarNotasVinculadasAsync` já conta `NotaCategoria` sem filtrar `ExcluidaEm`, e `CategoriaServico.ExcluirAsync` já usa essa contagem; portanto o bloqueio por nota na lixeira permanece e será coberto por teste explícito, sem mudança de código.

- **Por que:** a Fase 1 preparou o modelo justamente para esta fase; alterar o esquema criaria migração desnecessária e risco de regressão.
- **Alternativas descartadas:** adicionar filtro global de consulta (o TDD proíbe); recriar métodos de repositório (já existem e estão testados).

### 8. Testes

- **Unitários de Aplicação (`NotaServicoTestes`):** mover nota ativa (preenche `ExcluidaEm`/`AtualizadaEm`, preserva categorias), mover inexistente, listar somente lixeira na ordem de exclusão, obter nota da lixeira por identificador (e nulo para ativa/inexistente), restaurar (limpa `ExcluidaEm`, atualiza `AtualizadaEm`, preserva `CriadaEm` e categorias), restaurar inexistente/ativa, excluir definitivamente (remove do repositório), excluir ativa (recusa sem remover) e excluir inexistente.
- **Unitários de Categorias:** manter/realçar o teste de `ExcluirAsync` com contagem que inclui nota na lixeira, garantindo `PossuiNotas`.
- **Integração HTTP (`LixeiraControllerTestes`):** listagem somente de excluídas com data e ordem, estado vazio, view de confirmação da exclusão definitiva, 404 para nota ativa/inexistente, restauração com retorno a `/notas` e preservação de categorias, exclusão definitiva com remoção de vínculos, recusa de exclusão definitiva de nota ativa, antiforgery, PRG e mensagens; verificar que nenhuma página usa `confirm(...)`.
- **Integração HTTP (`NotasControllerTestes`):** links para a view de confirmação na listagem/detalhe, view de confirmação com título e categorias, 404 para nota ativa/inexistente na confirmação, POST de exclusão movendo para a lixeira e ausência de `confirm(...)`.
- **Persistência (`NotaRepositorioTestes`):** confirmar os testes já existentes de `ObterNaLixeiraAsync` (somente lixeira, ordem e categorias), `ObterPorIdAsync(incluirExcluidas)` e `Remover` com cascade; ampliar apenas se algum cenário faltar.
- **Categoria (`CategoriasControllerTestes`):** manter o teste `Excluir_ComNotaNaLixeira_DeveRedirecionarParaConfirmacaoBloqueada` como o teste específico exigido pelo TDD 12.8.

## Risks / Trade-offs

- **Duas rotas GET adicionais para confirmação** → são rotas de leitura, sem efeito colateral, e seguem o padrão já usado em Categorias; o PRD/TDD e o README devem listá-las.
- **Nota removida entre a leitura e o `SaveChanges`** → a operação retorna conflito/404 de forma amigável; não há concorrência otimista no MVP, conforme TDD 6.7.
- **Exclusão definitiva concorrente da restauração** → a última operação vence; o cascade é atômico na unidade de trabalho. Risco registrado como limitação do MVP.
- **Mensagem de nota ativa na exclusão definitiva redireciona para `/notas`** → escolha deliberada para manter a nota visível; o teste HTTP fixa esse contrato.
- **Categoria com nota na lixeira** → comportamento já implementado; o risco de regressão é mitigado pelo teste específico de serviço e de controller.

## Migration Plan

1. Adicionar `NotaLixeiraDto`, `StatusOperacaoNota`, `ResultadoOperacaoNota` e os métodos ao contrato/implementação de `INotaServico`/`NotaServico`.
2. Adicionar as actions GET/POST de `Excluir` ao `NotasController`, a view `Views/Notas/Excluir.cshtml` e os links nas views de notas.
3. Criar `LixeiraController` com as actions de listagem, restauração e confirmação/exclusão definitiva, os ViewModels e as views `Views/Lixeira/Index.cshtml` e `Views/Lixeira/ExcluirDefinitivamente.cshtml`.
4. Atualizar `_Layout.cshtml` com o item Lixeira e o estado ativo.
5. Ampliar os testes unitários e de integração; executar `dotnet build` e `dotnet test`.
6. Atualizar `README.md` e, se necessário, `docs/tdd.md`/`docs/prd.md` para refletir a Fase 4.

Rollback: remover as actions/views/rotas da lixeira e o item de navegação, mantendo o domínio e o esquema intactos. Nenhum dado existente é migrado; notas na lixeira continuam válidas e voltam a ser inacessíveis apenas pela interface.

## Open Questions

Nenhuma pendente. O mapa de rotas, as mensagens e o comportamento de confirmação foram resolvidos com base no PRD/TDD; a política de expiração automática permanece explicitamente fora do MVP.

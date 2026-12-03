# Tasks

## 1. Aplicação da lixeira

- [x] 1.1 Criar `NotaLixeiraDto`, `StatusOperacaoNota` e `ResultadoOperacaoNota` em `NoteKeeper.Aplicacao/Notas` e estender `INotaServico`/`NotaServico` com `MoverParaLixeiraAsync`, `ListarNaLixeiraAsync`, `ObterNaLixeiraAsync`, `RestaurarAsync` e `ExcluirDefinitivamenteAsync`, usando `IRelogio`, `INotaRepositorio` (incluindo `incluirExcluidas` e `Remover`) e `IUnidadeDeTrabalho`; verificar com `dotnet build src/NoteKeeper.Aplicacao`.
- [x] 1.2 Escrever os testes unitários de `NotaServicoTestes` para mover nota ativa (preenche `ExcluidaEm`/`AtualizadaEm` e preserva categorias), mover inexistente, listar somente a lixeira na ordem de exclusão, restaurar (limpa `ExcluidaEm`, atualiza `AtualizadaEm`, preserva `CriadaEm` e categorias), restaurar inexistente/ativa, excluir definitivamente, excluir ativa sem remover e excluir inexistente; verificar com `dotnet test tests/NoteKeeper.TestesUnitarios --filter FullyQualifiedName~NotaServicoTestes`.

## 2. Exclusão a partir da área de notas

- [x] 2.1 Adicionar a ação `Excluir` (`POST /notas/{id:guid}/excluir`, `[ValidateAntiForgeryToken]`) ao `NotasController`, mapeando `NaoEncontrada` para 404 e sucesso para `TempData["Sucesso"] = "Nota movida para a lixeira."` com redirect para `Index`; verificar a compilação com `dotnet build src/NoteKeeper.Web`.
- [x] 2.2 Adicionar o link "Excluir" para a view de confirmação nas views `Notas/Index.cshtml` e `Notas/Detalhes.cshtml`, mantendo as ações existentes de ver e editar e removendo o diálogo do navegador; verificar que as views renderizam o link para `/notas/{id}/excluir`.
- [x] 2.3 Criar `NotaExclusaoViewModel`, a ação GET `Excluir` e a view `Views/Notas/Excluir.cshtml` com título, categorias, ação de confirmar via POST e cancelar; verificar que a view renderiza o formulário antiforgery e não usa `confirm(...)`.

## 3. Web da lixeira

- [x] 3.1 Criar `LixeiraController` com `[Route("lixeira")]` e as actions `Index`, `Restaurar` e `ExcluirDefinitivamente`, incluindo `[ValidateAntiForgeryToken]`, mapeamento de 404, conflito de nota ativa e mensagens de sucesso/erro definidas no design; verificar a compilação com `dotnet build src/NoteKeeper.Web`.
- [x] 3.2 Criar `LixeiraIndexViewModel` e `NotaLixeiraViewModel` e a view `Views/Lixeira/Index.cshtml` com tabela responsiva (título, prioridade, categorias, data de exclusão), formulário de restauração, link para a view de confirmação da exclusão definitiva e estado vazio com link para `/notas`; verificar `GET /lixeira` vazia e com notas.
- [x] 3.3 Adicionar o item "Lixeira" à navegação de `Views/Shared/_Layout.cshtml`, calculando `active` e `aria-current` pelo controller atual, e confirmar que apenas a área atual fica ativa; verificar manualmente `/notas`, `/categorias` e `/lixeira`.
- [x] 3.4 Criar a ação GET `ExcluirDefinitivamente` usando `ObterNaLixeiraAsync` e a view `Views/Lixeira/ExcluirDefinitivamente.cshtml` com título, categorias, data de exclusão, aviso de irreversibilidade e ações confirmar/cancelar; verificar que a view renderiza o formulário antiforgery e não usa `confirm(...)`.

## 4. Testes de integração e regressão

- [x] 4.1 Criar `LixeiraControllerTestes` cobrindo listagem somente de excluídas com data e ordem, estado vazio, view de confirmação da exclusão definitiva, restauração com retorno a `/notas` e preservação de categorias, exclusão definitiva com remoção dos vínculos, recusa de exclusão definitiva de nota ativa, 404 em nota inexistente, antiforgery, PRG e mensagens; verificar com `dotnet test tests/NoteKeeper.TestesIntegracao --filter FullyQualifiedName~LixeiraControllerTestes`.
- [x] 4.2 Ampliar `NotasControllerTestes` com o link para a view de confirmação na listagem/detalhe, a própria view de confirmação, o POST de exclusão movendo a nota para a lixeira e o 404 para nota inexistente; verificar com `dotnet test tests/NoteKeeper.TestesIntegracao --filter FullyQualifiedName~NotasControllerTestes`.
- [x] 4.3 Garantir o teste específico de que a exclusão de categoria considera notas na lixeira, mantendo `Excluir_ComNotaNaLixeira_DeveRedirecionarParaConfirmacaoBloqueada` em `CategoriasControllerTestes` e, se necessário, adicionando o equivalente em `CategoriaServicoTestes`; verificar com `dotnet test tests/NoteKeeper.TestesIntegracao --filter FullyQualifiedName~CategoriasControllerTestes` e `dotnet test tests/NoteKeeper.TestesUnitarios --filter FullyQualifiedName~CategoriaServicoTestes`.
- [x] 4.4 Revisar `NotaRepositorioTestes` para confirmar a cobertura já existente de `ObterNaLixeiraAsync` (somente lixeira, ordem e categorias), `ObterPorIdAsync(incluirExcluidas)` e `Remover` com cascade, ampliando apenas cenários ausentes; verificar com `dotnet test tests/NoteKeeper.TestesIntegracao --filter FullyQualifiedName~NotaRepositorioTestes`.
- [x] 4.5 Escrever testes unitários de `ObterNaLixeiraAsync` para nota na lixeira, nota ativa e nota inexistente; verificar com `dotnet test tests/NoteKeeper.TestesUnitarios --filter FullyQualifiedName~NotaServicoTestes`.
- [x] 4.6 Ampliar os testes de integração para as views de confirmação: GET de envio para a lixeira e GET de exclusão definitiva, 404 para nota ativa/inexistente, presença de formulário antiforgery, cancelamento e ausência de `confirm(...)`; verificar com `dotnet test tests/NoteKeeper.TestesIntegracao --filter "FullyQualifiedName~LixeiraControllerTestes|FullyQualifiedName~NotasControllerTestes"`.

## 5. Documentação e verificação integrada

- [x] 5.1 Atualizar `README.md` com o status da Fase 4, rotas da lixeira, mensagens, confirmação das ações destrutivas e cobertura de testes; revisar `docs/tdd.md` e `docs/prd.md` para que rotas, mensagens e comportamento correspondam ao implementado; verificar que os comandos e rotas documentados funcionam como escritos.
- [x] 5.2 Executar `dotnet build NoteKeeper.slnx -c Release` e verificar que não há erros nem violações da regra de dependência entre camadas.
- [x] 5.3 Executar `dotnet test NoteKeeper.slnx` com Docker ativo e verificar que toda a suíte passa, incluindo as fases anteriores.
- [x] 5.4 Verificar manualmente o fluxo completo: abrir a view de confirmação de envio, confirmar a remoção de `/notas`, abrir `/lixeira`, restaurar e conferir o retorno com categorias, abrir a view de confirmação de exclusão definitiva, confirmar e conferir a remoção dos vínculos, tentar excluir definitivamente uma nota ativa e confirmar a recusa, e tentar excluir categoria com nota na lixeira.
- [x] 5.5 Confirmar que nenhum controller acessa `DbContext`, que todos os POST da lixeira e da exclusão de nota usam antiforgery, que as operações bem-sucedidas redirecionam e que nenhuma migração nova foi criada.
- [x] 5.6 Executar `openspec validate fase-4-lixeira --strict` e verificar que a mudança está válida.

## Workflow follow-up

- Arquivar a mudança após a revisão e a implementação serem aceitas.
- Verificar o resultado arquivado em `openspec/specs/notas` e `openspec/specs/navegacao`.

# Tasks

## 1. Aplicação da lixeira

- [ ] 1.1 Criar `NotaLixeiraDto`, `StatusOperacaoNota` e `ResultadoOperacaoNota` em `NoteKeeper.Aplicacao/Notas` e estender `INotaServico`/`NotaServico` com `MoverParaLixeiraAsync`, `ListarNaLixeiraAsync`, `RestaurarAsync` e `ExcluirDefinitivamenteAsync`, usando `IRelogio`, `INotaRepositorio` (incluindo `incluirExcluidas` e `Remover`) e `IUnidadeDeTrabalho`; verificar com `dotnet build src/NoteKeeper.Aplicacao`.
- [ ] 1.2 Escrever os testes unitários de `NotaServicoTestes` para mover nota ativa (preenche `ExcluidaEm`/`AtualizadaEm` e preserva categorias), mover inexistente, listar somente a lixeira na ordem de exclusão, restaurar (limpa `ExcluidaEm`, atualiza `AtualizadaEm`, preserva `CriadaEm` e categorias), restaurar inexistente/ativa, excluir definitivamente, excluir ativa sem remover e excluir inexistente; verificar com `dotnet test tests/NoteKeeper.TestesUnitarios --filter FullyQualifiedName~NotaServicoTestes`.

## 2. Exclusão a partir da área de notas

- [ ] 2.1 Adicionar a ação `Excluir` (`POST /notas/{id:guid}/excluir`, `[ValidateAntiForgeryToken]`) ao `NotasController`, mapeando `NaoEncontrada` para 404 e sucesso para `TempData["Sucesso"] = "Nota movida para a lixeira."` com redirect para `Index`; verificar a compilação com `dotnet build src/NoteKeeper.Web`.
- [ ] 2.2 Adicionar o formulário "Excluir" com confirmação às views `Notas/Index.cshtml` e `Notas/Detalhes.cshtml`, mantendo as ações existentes de ver e editar; verificar manualmente que a listagem e o detalhe renderizam o formulário POST e o atributo de confirmação.

## 3. Web da lixeira

- [ ] 3.1 Criar `LixeiraController` com `[Route("lixeira")]` e as actions `Index`, `Restaurar` e `ExcluirDefinitivamente`, incluindo `[ValidateAntiForgeryToken]`, mapeamento de 404, conflito de nota ativa e mensagens de sucesso/erro definidas no design; verificar a compilação com `dotnet build src/NoteKeeper.Web`.
- [ ] 3.2 Criar `LixeiraIndexViewModel` e `NotaLixeiraViewModel` e a view `Views/Lixeira/Index.cshtml` com tabela responsiva (título, prioridade, categorias, data de exclusão), ações "Restaurar" e "Excluir definitivamente" com confirmação e estado vazio com link para `/notas`; verificar manualmente `GET /lixeira` vazia e com notas.
- [ ] 3.3 Adicionar o item "Lixeira" à navegação de `Views/Shared/_Layout.cshtml`, calculando `active` e `aria-current` pelo controller atual, e confirmar que apenas a área atual fica ativa; verificar manualmente `/notas`, `/categorias` e `/lixeira`.

## 4. Testes de integração e regressão

- [ ] 4.1 Criar `LixeiraControllerTestes` cobrindo listagem somente de excluídas com data e ordem, estado vazio, restauração com retorno a `/notas` e preservação de categorias, exclusão definitiva com remoção dos vínculos, recusa de exclusão definitiva de nota ativa, 404 em nota inexistente, antiforgery, PRG, mensagens e confirmação no HTML; verificar com `dotnet test tests/NoteKeeper.TestesIntegracao --filter FullyQualifiedName~LixeiraControllerTestes`.
- [ ] 4.2 Ampliar `NotasControllerTestes` com a presença da ação "Excluir" e da confirmação na listagem/detalhe, o POST de exclusão movendo a nota para a lixeira e o 404 para nota inexistente; verificar com `dotnet test tests/NoteKeeper.TestesIntegracao --filter FullyQualifiedName~NotasControllerTestes`.
- [ ] 4.3 Garantir o teste específico de que a exclusão de categoria considera notas na lixeira, mantendo `Excluir_ComNotaNaLixeira_DeveRedirecionarParaConfirmacaoBloqueada` em `CategoriasControllerTestes` e, se necessário, adicionando o equivalente em `CategoriaServicoTestes`; verificar com `dotnet test tests/NoteKeeper.TestesIntegracao --filter FullyQualifiedName~CategoriasControllerTestes` e `dotnet test tests/NoteKeeper.TestesUnitarios --filter FullyQualifiedName~CategoriaServicoTestes`.
- [ ] 4.4 Revisar `NotaRepositorioTestes` para confirmar a cobertura já existente de `ObterNaLixeiraAsync` (somente lixeira, ordem e categorias), `ObterPorIdAsync(incluirExcluidas)` e `Remover` com cascade, ampliando apenas cenários ausentes; verificar com `dotnet test tests/NoteKeeper.TestesIntegracao --filter FullyQualifiedName~NotaRepositorioTestes`.

## 5. Documentação e verificação integrada

- [ ] 5.1 Atualizar `README.md` com o status da Fase 4, rotas da lixeira, mensagens, confirmação das ações destrutivas e cobertura de testes; revisar `docs/tdd.md` e `docs/prd.md` para que rotas, mensagens e comportamento correspondam ao implementado; verificar que os comandos e rotas documentados funcionam como escritos.
- [ ] 5.2 Executar `dotnet build NoteKeeper.slnx -c Release` e verificar que não há erros nem violações da regra de dependência entre camadas.
- [ ] 5.3 Executar `dotnet test NoteKeeper.slnx` com Docker ativo e verificar que toda a suíte passa, incluindo as fases anteriores.
- [ ] 5.4 Verificar manualmente o fluxo completo: excluir nota ativa, confirmar a remoção de `/notas`, abrir `/lixeira`, restaurar e conferir o retorno com categorias, excluir definitivamente e conferir a remoção dos vínculos, tentar excluir definitivamente uma nota ativa e confirmar a recusa, e tentar excluir categoria com nota na lixeira.
- [ ] 5.5 Confirmar que nenhum controller acessa `DbContext`, que todos os POST da lixeira e da exclusão de nota usam antiforgery, que as operações bem-sucedidas redirecionam e que nenhuma migração nova foi criada.
- [ ] 5.6 Executar `openspec validate fase-4-lixeira --strict` e verificar que a mudança está válida.

## Workflow follow-up

- Arquivar a mudança após a revisão e a implementação serem aceitas.
- Verificar o resultado arquivado em `openspec/specs/notas` e `openspec/specs/navegacao`.

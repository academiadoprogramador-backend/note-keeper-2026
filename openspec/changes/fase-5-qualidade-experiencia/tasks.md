# Tasks

## 1. Páginas de erro e status HTTP

- [x] 1.1 Configurar no `Program.cs` o `UseStatusCodePagesWithReExecute("/erro/{0}")`, o `UseDeveloperExceptionPage()` em `Development`, o `UseExceptionHandler("/erro")` fora de `Development` e o `RegistradorExcecoesMiddleware` antes do handler, com logging estruturado em português e sem dados sensíveis; verificar com `dotnet build src/NoteKeeper.Web` e `GET /erro` retornando status 500.
- [x] 1.2 Adicionar a sobrecarga `Erro(int statusCode)` ao `InicioController` (404 para `NaoEncontrado`, demais status para `Erro`) e criar `Views/Inicio/NaoEncontrado.cshtml` com mensagem amigável e links de volta; revisar `Views/Inicio/Erro.cshtml` para não expor detalhes internos; verificar `GET /rota-inexistente` com status 404 e `GET /erro` com status 500 pelo navegador.
- [x] 1.3 Escrever os testes unitários de `RegistradorExcecoesMiddleware`: exceção é registrada com método e caminho, não registra corpo/conteúdo sensível e é relançada; verificar com `dotnet test tests/NoteKeeper.TestesUnitarios --filter FullyQualifiedName~RegistradorExcecoesMiddlewareTestes`.
- [x] 1.4 Escrever `InicioControllerTestes`/`ErrosTestes` cobrindo `/erro` com status 500 e conteúdo genérico, ausência de stack trace, 404 amigável para nota, categoria e lixeira, e preservação do status 404 na reexecução; verificar com `dotnet test tests/NoteKeeper.TestesIntegracao --filter FullyQualifiedName~InicioControllerTestes`.
- [x] 1.5 Atualizar `README.md`, `docs/tdd.md` e `docs/prd.md` com as rotas de erro, o comportamento de 404/500, o logging e a ausência de detalhes internos; verificar que as rotas e os comandos documentados funcionam como escritos.

## 2. Data e hora no fuso configurado

- [x] 2.1 Adicionar `FusoHorario` ao `appsettings.json`, criar `IConversorDataHora`/`ConversorDataHora` em `NoteKeeper.Web`, registrar no `Program.cs` e tratar fuso inválido com fallback para UTC e aviso no log; verificar com `dotnet build src/NoteKeeper.Web`.
- [x] 2.2 Escrever `ConversorDataHoraTestes` para UTC → `America/Sao_Paulo`, UTC → UTC, formato `dd/MM/yyyy HH:mm`, `DateTimeKind.Unspecified` tratado como UTC e fallback; verificar com `dotnet test tests/NoteKeeper.TestesUnitarios --filter FullyQualifiedName~ConversorDataHoraTestes`.
- [x] 2.3 Injetar o conversor via `_ViewImports.cshtml` e substituir os `ToString("dd/MM/yyyy HH:mm")` diretos nas views de notas, detalhe e lixeira por `ConversorDataHora.Exibir(...)`; verificar com um teste de integração que use `FusoHorario=America/Sao_Paulo` e uma data UTC conhecida, conferindo `09:00` no detalhe e na lixeira.
- [x] 2.4 Atualizar `README.md` e `docs/tdd.md` com o fuso padrão, a configuração `FusoHorario` e a regra de exibição; verificar que a configuração documentada altera a data exibida sem mudança de código.

## 3. Acessibilidade, responsividade e ícones

- [x] 3.1 Atualizar `_Layout.cshtml` com link de salto para `#conteudo`, `<main id="conteudo" tabindex="-1">`, `aria-label="Navegação principal"`, `aria-current="page"` no item ativo e alertas com `role="alert"`/`role="status"`; verificar com testes de integração que o HTML renderizado contém esses atributos e apenas um item ativo.
- [x] 3.2 Ajustar os partials de formulário para `asp-validation-summary="All"` com `role="alert"`, `aria-describedby` nos campos e foco opcional no primeiro erro em `site.js`; verificar com teste de integração de formulário inválido que o resumo exibe os erros, os dados são preservados e o status é 200.
- [x] 3.3 Substituir as tabelas de `Views/Notas/Index.cshtml` e `Views/Lixeira/Index.cshtml` por cards estilo post-it em uma lista semântica com `grade-notas`/`nota-card`, mantendo título, badge de prioridade, categorias, data e ações; manter a tabela de categorias em contêiner rolável com `<caption>`; adicionar o CSS do grid (uma coluna no mobile) e grupos de ações com `flex-wrap`; verificar com testes de integração que notas e lixeira não renderizam `<table>` e que categorias continua em tabela.
- [x] 3.4 Criar `EstadoVazioViewModel` e `Views/Shared/_EstadoVazio.cshtml`, reutilizar o partial nas três listagens e manter os badges de prioridade com rótulo textual e classes distintas; verificar com os testes de estado vazio existentes e com asserts de classe/rótulo de prioridade.
- [x] 3.5 Vendorar Bootstrap Icons em `src/NoteKeeper.Web/wwwroot/lib/bootstrap-icons` (CSS, fontes `woff2`/`woff` e licença), adicionar o `<link>` no `_Layout.cshtml` com `asp-append-version` e confirmar que o CSS é servido localmente; verificar `GET /lib/bootstrap-icons/bootstrap-icons.min.css` com status 200 e ausência de URL de CDN no HTML.
- [x] 3.6 Aplicar ícones com `aria-hidden="true"` aos controles de ação, usando o padrão compacto (somente ícone visível com `title` + `aria-label`) em cards e tabelas e mantendo ícone + rótulo textual nas ações primárias; verificar com testes de integração as classes `bi bi-*`, `title`, `aria-label`, o texto preservado nas ações primárias e a ausência de CDN.
- [x] 3.7 Adicionar em `site.css` transições discretas de hover/foco para os controles com ícone, com `prefers-reduced-motion: reduce` desativando a animação e o foco visível preservado; verificar o comportamento por inspeção do CSS e manualmente no navegador.
- [x] 3.8 Atualizar `README.md` com os recursos de acessibilidade, os cards post-it de notas e lixeira, a tabela rolável de categorias, os ícones de ação, a versão/licença dos Bootstrap Icons e a meta básica (sem WCAG completa); verificar que a descrição corresponde ao comportamento observado nas telas.

## 4. Segurança e consistência dos formulários

- [x] 4.1 Adicionar `[BindNever]` à propriedade `Id` de `NotaFormularioViewModel` e `CategoriaFormularioViewModel` e criar testes de overposting que enviem campos extras e um `Id` divergente no corpo; verificar que apenas os campos previstos são aplicados e que a rota prevalece sobre o corpo.
- [x] 4.2 Adicionar um teste por reflexão que garanta `[ValidateAntiForgeryToken]` em toda action `[HttpPost]` e ampliar os testes de PRG, formulário inválido e preservação de dados; verificar com `dotnet test tests/NoteKeeper.TestesIntegracao --filter "FullyQualifiedName~Antiforgery|FullyQualifiedName~Formularios"`.
- [x] 4.3 Revisar `NotaRepositorio` e `CategoriaRepositorio` para confirmar `AsNoTracking` nas leituras, `Include` nas listagens, ausência de N+1 evidente e uso dos índices existentes; registrar o resultado na revisão e verificar com os testes de `NotaRepositorioTestes` e `CategoriaRepositorioTestes`.
- [x] 4.4 Atualizar `README.md` com a cobertura de segurança dos formulários e das consultas; verificar que os comandos de teste documentados executam a suíte correspondente.

## 5. Verificação integrada

- [x] 5.1 Executar `dotnet build NoteKeeper.slnx -c Release` e verificar que não há erros nem violações da regra de dependência entre camadas.
- [x] 5.2 Executar `dotnet test NoteKeeper.slnx` com Docker ativo e verificar que toda a suíte passa, incluindo as fases anteriores.
- [x] 5.3 Verificar manualmente 404 amigável, `/erro` genérico, datas no fuso configurado, navegação por teclado, link de salto, cards post-it de notas e lixeira no desktop e no mobile, tabela rolável de categorias, estados vazios, badges, ícones de ação carregando localmente, transições hover/foco, revelação das ações dos cards e recusa de overposting.
- [x] 5.4 Confirmar que nenhum controller acessa `DbContext`, que não há migração nova, que nenhum conteúdo do usuário usa `Html.Raw`, que todas as actions POST têm antiforgery, que os assets de ícones são locais e que os formulários continuam redirecionando após sucesso.
- [x] 5.5 Executar `openspec validate fase-5-qualidade-experiencia --strict` e verificar que a mudança está válida.

## 6. Melhorias de interação dos cards

- [x] 6.1 Converter as ações dos cards de notas/lixeira e da tabela de categorias para o padrão compacto somente com ícone visível, usando `title` e `aria-label` com o texto da ação e `aria-hidden="true"` no ícone; verificar com testes de integração os atributos e a ausência de rótulo visível nas ações compactas.
- [x] 6.2 Implementar em `site.css` e `site.js` a revelação das ações dos cards no hover (desktop), `:focus-within` (teclado) e toque/seleção (mobile), com fechamento ao tocar fora/Escape, espaço reservado para evitar deslocamento e respeito a `prefers-reduced-motion`; verificar os estilos e o comportamento manualmente no desktop e no mobile.
- [x] 6.3 Atualizar `README.md`, `docs/prd.md`, `docs/tdd.md` e os testes de experiência para o padrão compacto e a revelação sob demanda; verificar com `dotnet test` e com a inspeção do CSS/JS servidos.

## Workflow follow-up

- Arquivar a mudança após a revisão e a implementação serem aceitas.
- Verificar o resultado arquivado em `openspec/specs/tratamento-de-erros`, `openspec/specs/experiencia-do-usuario` e `openspec/specs/navegacao`.

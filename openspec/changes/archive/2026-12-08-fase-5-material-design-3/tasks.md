# Tasks

## 1. Assets e fundação visual

- [x] 1.1 Adicionar Roboto variável (subset latin, woff2) em `src/NoteKeeper.Web/wwwroot/lib/roboto/` com `OFL.txt` e declarar `@font-face` em `wwwroot/css/design-system.css`; verificar que o CSS referencia apenas caminhos locais e que o arquivo é servido por `/lib/roboto/`.
- [x] 1.2 Adicionar Material Symbols Outlined variável em `src/NoteKeeper.Web/wwwroot/lib/material-symbols/` com licença e classe `.material-symbols-outlined`; verificar que o CSS e a fonte são servidos localmente, sem URL de CDN.
- [x] 1.3 Criar `wwwroot/css/design-system.css` com tokens `--md-sys-*` e referências `--md-ref-*` para cor, tipografia, forma, elevação, camadas de estado e movimento, e referenciá-lo antes de `site.css` em `_Layout.cshtml`; verificar que os tokens aparecem no HTML e que `site.css` continua carregando depois.
- [x] 1.4 Criar `tests/NoteKeeper.TestesIntegracao/Web/SistemaVisualTestes.cs` cobrindo assets locais, tokens nos dois temas e ausência de CDN; executar o teste novo e confirmar que passa.

## 2. Esquema de cor e temas

- [x] 2.1 Implementar o esquema claro com os papéis MD3 do design, incluindo extensões de prioridade; verificar os valores computados dos tokens e rodar o script de contraste dos pares `on-*` antes de fechar a tarefa.
- [x] 2.2 Implementar o esquema escuro em `[data-bs-theme="dark"]` e o espelho em `@media (prefers-color-scheme: dark) :root:not([data-bs-theme])`; verificar que os dois caminhos definem o mesmo conjunto de nomes de token.
- [x] 2.3 Mapear os tokens para as variáveis do Bootstrap (`--bs-primary`, `--bs-body-bg`, `--bs-border-color`, links, foco e validação) e aplicar a base tipográfica Roboto; verificar visualmente que superfícies e textos usam os papéis MD3 sem paleta paralela.
- [x] 2.4 Atualizar `TemaClaroEscuroTestes` para assertar tokens MD3 nos dois esquemas, contraste e ausência de cores post-it isoladas; executar a suíte de tema e confirmar que passa.

## 3. Iconografia

- [x] 3.1 Substituir os ícones da barra superior, da navegação lateral e do controle de tema por Material Symbols, ajustando o JS para trocar `light_mode`/`dark_mode`; verificar que nenhum `bi-` permanece no layout e que a alternância atualiza o ícone.
- [x] 3.2 Substituir os ícones de notas, lixeira, categorias, filtros, formulários, estados vazios, erro e 404 pelo mapeamento do design; verificar que todas as views renderizam os novos símbolos.
- [x] 3.3 Remover o link de `bootstrap-icons` do layout e a pasta vendorizada `wwwroot/lib/bootstrap-icons`; verificar por busca global que não há referência restante e que a página carrega sem 404 de asset.
- [x] 3.4 Atualizar `ExperienciaUsuarioTestes` e `SistemaVisualTestes` para Material Symbols, `aria-hidden`, nomes acessíveis e assets locais; executar os testes e confirmar que passam.

## 4. Navegação e shell

- [x] 4.1 Aplicar top app bar e navigation drawer MD3 em `_Layout.cshtml`/`site.css`: altura, superfícies, indicador ativo `secondary-container`, state layers, largura 256dp e modal drawer 360dp; verificar em desktop e mobile que a estrutura e o foco continuam funcionando.
- [x] 4.2 Restilizar os banners de feedback, o link de salto, o footer e o fallback `<noscript>` com tokens MD3; verificar que sucesso/erro continuam anunciados e que o layout sem JS permanece visível e estático.
- [x] 4.3 Atualizar `NavegacaoLateralTestes` para os novos ganchos visuais e manter as asserções de offcanvas, `aria-expanded`, foco e `aria-current`; executar os testes de navegação e confirmar que passam.

## 5. Cards, chips e estados vazios

- [x] 5.1 Restilizar `.nota-card` e `.grade-notas` como filled cards MD3/Keep: raio 12dp, superfície tonal, sem faixa superior, elevação 0→1 no hover, chip de prioridade e ações em icon buttons; verificar notas e lixeira em desktop e mobile, sem rolagem horizontal.
- [x] 5.2 Ajustar a revelação das ações sob demanda e o estado selecionado para as camadas de estado MD3, preservando teclado, toque e `prefers-reduced-motion`; verificar hover, foco, toque e ausência de deslocamento.
- [x] 5.3 Restilizar `_EstadoVazio` com superfície, ícone, tipografia e botão MD3; verificar estados vazios de notas, categorias e lixeira.
- [x] 5.4 Atualizar `ExperienciaUsuarioTestes` para cards MD3, chips e estados vazios, mantendo as asserções de estrutura acessível e revelação de ações; executar os testes e confirmar que passam.

## 6. Tabelas, formulários e telas de erro

- [x] 6.1 Aplicar o estilo de data table MD3 à listagem de categorias, com header, divisores e hover; verificar em viewport pequena que a tabela permanece em contêiner rolável e a página não ganha rolagem horizontal.
- [x] 6.2 Restilizar campos, selects, checkboxes e validação como outlined text fields MD3, mantendo rótulos, erros por campo e foco visível; verificar formulários de nota e categoria nos dois temas.
- [x] 6.3 Restilizar detalhe, erro e 404 com superfícies, tipografia e botões MD3; verificar que as ações continuam acessíveis e que o conteúdo não quebra no mobile.
- [x] 6.4 Atualizar os testes de categorias, notas e experiência que dependem de classes visuais e executar a suíte de integração completa; confirmar que todos passam.

## 7. Verificação integrada e documentação

- [x] 7.1 Rodar a auditoria de contraste dos pares principais e registrar os valores obtidos no incremento 5.3 de `docs/tdd.md`; confirmar texto normal ≥ 4.5:1 e controles/foco ≥ 3:1 nos dois temas.
- [x] 7.2 Verificar no navegador em 1280×800, 768×1024 e 375×812, nos temas claro e escuro, incluindo foco por teclado, offcanvas, formulários, tabela, cards e fallback sem JS; corrigir qualquer regressão encontrada.
- [x] 7.3 Registrar o incremento 5.3 em `docs/tdd.md`, `docs/prd.md` e no status do `README.md`, com o nome da change e o resumo do sistema visual; verificar que o roadmap aponta para `fase-5-material-design-3`.
- [x] 7.4 Executar `dotnet build NoteKeeper.slnx -c Release`, `dotnet test NoteKeeper.slnx` e `openspec validate "fase-5-material-design-3" --strict`; confirmar zero avisos, zero erros e todos os testes passando.

## 8. Categorias na sidebar

- [x] 8.1 Estender `CategoriaOpcaoViewModel` com a quantidade de notas ativas e ordenar as categorias por quantidade decrescente e título no `NotasController`; verificar a ordem na listagem.
- [x] 8.2 Separar o link Categorias de Notas/Lixeira no layout e criar a seção `CategoriasLaterais` com `_CategoriasLaterais.cshtml`; verificar que a lista aparece somente em `/notas` e abaixo do link Categorias.
- [x] 8.3 Remover o select de categoria de `_FiltrosNotas.cshtml`, adicionar o campo oculto `categoriaId` e preservar a prioridade nos links; verificar filtros combinados.
- [x] 8.4 Estilizar a lista de categorias com contagem, estado ativo, hover, foco e truncamento de título; verificar no desktop e no offcanvas mobile.
- [x] 8.5 Atualizar e adicionar testes de navegação e de notas para ordem por contagem, clique na categoria, estado ativo, preservação de prioridade e ausência do select; executar a suíte e confirmar que passa.
- [x] 8.6 Atualizar `docs/tdd.md`, `docs/prd.md` e `README.md` com a nova navegação por categorias; verificar a documentação e `git diff --check`.

## 9. Prioridades na sidebar

- [x] 9.1 Remover o select de prioridade e o botão Filtrar de `_FiltrosNotas.cshtml`, mantendo a seção `id="filtros-notas"` dentro da sidebar; verificar que não há selects na listagem.
- [x] 9.2 Renderizar Alta, Média e Baixa como links com chips coloridos, além de "Todas", com `aria-current="true"` e check no item ativo; verificar o clique e a preservação da categoria.
- [x] 9.3 Estilizar as prioridades com as cores da paleta, hover, foco, check ativo, "Limpar filtros" e movimento reduzido; verificar nos temas claro e escuro.
- [x] 9.4 Atualizar os testes de navegação e de notas para prioridade por link, chips coloridos, filtros combinados e ausência de selects/botão Filtrar; executar a suíte e confirmar que passa.
- [x] 9.5 Atualizar `docs/tdd.md`, `docs/prd.md` e `README.md` com a filtragem por prioridade colorida; verificar a documentação e `git diff --check`.

## Workflow follow-up

- Revisar o resultado visual e funcional antes de sincronizar as specs.
- Sincronizar os deltas e arquivar a change somente após a aprovação do usuário.

# Design

## Context

Ver `proposal.md` — Why. As fases 2 a 4 entregaram o CRUD de categorias, notas e lixeira, com antiforgery, PRG, `ModelState` e `TempData`. O estado atual relevante para esta fase:

- `Program.cs` só registra `UseExceptionHandler("/erro")` fora de `Development`. Não há `UseStatusCodePages`, então `NotFound()` responde com corpo vazio.
- `InicioController.Erro` define status 500 e renderiza uma view genérica, mas não há página amigável de 404 nem registro estruturado próprio.
- As views exibem `DateTime` diretamente com `ToString("dd/MM/yyyy HH:mm")`; os valores vêm do domínio em UTC e não são convertidos para o fuso local.
- `_Layout.cshtml` já tem `lang="pt-BR"`, navegação com `aria-current` e alertas com `role="alert"`, mas não tem link de salto, `main` focável nem rótulo de navegação.
- O projeto usa Bootstrap 5 local, mas não possui Bootstrap Icons vendorado; não há dependência de CDN para os assets atuais.
- Os formulários usam `asp-validation-summary="ModelOnly"`, não exibem os erros de campo no resumo e não associam os campos aos erros por `aria-describedby`.
- As listagens de notas, lixeira e categorias usam `table-responsive`; em telas pequenas a tabela rola horizontalmente. A fase substitui as duas primeiras por cards estilo post-it e mantém categorias em tabela contida em contêiner rolável.
- `Id` dos ViewModels de formulário é vinculável pelo model binding, embora os controllers sempre sobrescrevam o valor com o da rota.
- As consultas de leitura já usam `AsNoTracking` e `Include`; a migração inicial já contém os índices previstos.

As convenções de camadas, rotas, mensagens, PRG, antiforgery, testes e acessibilidade básica estão em `docs/tdd.md` (seções 4, 6, 7, 8, 9, 10 e 12.9) e em `docs/prd.md` (seções 5, 7 e 8) e são normativas.

## Goals / Non-Goals

**Goals:**

- Centralizar 404 e erros inesperados na camada Web, sem repetir tratamento em cada controller.
- Preservar status HTTP corretos e impedir vazamento de detalhes internos.
- Registrar erros inesperados com contexto suficiente, sem dados sensíveis.
- Entregar acessibilidade básica e responsividade sem introduzir JavaScript obrigatório.
- Substituir as tabelas de notas e lixeira por cards estilo post-it em todas as larguras, preservando a leitura e as ações.
- Adicionar Bootstrap Icons local e aplicar ícones consistentes aos controles de ação, sempre com rótulo textual e sem CDN.
- Exibir todas as datas no fuso configurado, com um único ponto de conversão.
- Cobrir a fase com testes de integração e unitários que fixem os contratos observáveis.
- Manter domínio, esquema, migração e contratos de persistência intactos.

**Non-Goals:**

- Conformidade WCAG completa, auditoria formal de acessibilidade ou testes em navegadores reais.
- Alterar regras de negócio, rotas funcionais existentes ou mensagens já acordadas.
- Adicionar autenticação, paginação, busca, i18n ou novos fluxos.
- Introduzir framework de frontend, bundler ou dependência de CDN.
- Alterar o modelo de dados, os índices ou criar migração.

## Decisions

### 1. Página 404 centralizada por status code pages

Registrar `UseStatusCodePagesWithReExecute("/erro/{0}")` para respostas sem corpo com status 4xx/5xx. `InicioController` ganha uma sobrecarga `Erro(int statusCode)`:

- status 404 → view `Views/Inicio/NaoEncontrado.cshtml`, com mensagem amigável e links para `/notas`, `/categorias` e `/lixeira`;
- outros status → view `Views/Inicio/Erro.cshtml`, com mensagem genérica;
- a action preserva o `statusCode` recebido, e o `GET /erro` direto continua respondendo 500 com a view genérica.

- **Por que:** os controllers já retornam `NotFound()` em todos os pontos de recurso inexistente; centralizar na borda evita repetir views e mantém o status correto. Cobre notas, categorias e lixeira sem alterar cada action.
- **Alternativas descartadas:** retornar `View("NaoEncontrado")` em cada `NotFound()` (repetitivo e fácil de esquecer); redirecionar para `/erro` (perde o status 404); middleware manual por controller (mais código e risco de divergência).

### 2. Página de erro e logging estruturado

- Manter `UseExceptionHandler("/erro")` fora de `Development` e adicionar `UseDeveloperExceptionPage()` em `Development` para diagnóstico local.
- Adicionar `RegistradorExcecoesMiddleware` antes do exception handler: captura a exceção, registra com `ILogger` a mensagem estruturada `"Erro inesperado ao processar {Metodo} {Caminho}."` incluindo a exceção, e relança para que o handler renderize `/erro`.
- O middleware não lê nem registra corpo de requisição, conteúdo de notas, senhas ou connection strings.
- A página `/erro` não exibe exceção, stack trace, nomes de tabela ou caminho interno; oferece link para `/notas` e para a página inicial.

- **Por que:** separa registro (middleware) de resposta (exception handler), mantém a mensagem em português e permite testar o registro isoladamente. O `ExceptionHandlerMiddleware` também registra a exceção; a duplicação é aceitável no MVP e documentada como trade-off.
- **Alternativas descartadas:** registrar apenas no controller de erro (perde a exceção original); `IExceptionHandler` que escreve HTML manualmente (duplicaria o layout); não registrar e confiar só no log padrão em inglês (não atende à convenção de logs em português).

### 3. Erros esperados continuam no fluxo MVC

Não capturar `ExcecaoDominio`/`ExcecaoConflitoDominio` na borda de erro. Os controllers continuam convertendo essas exceções em `ModelState`, `TempData` ou redirecionamento para a view de confirmação. O status code pages só atua quando a resposta não tem corpo e o status é de erro.

- **Por que:** validação e conflito são fluxo normal, não erro inesperado. Isso preserva os contratos das fases 2 a 4 e evita que um formulário inválido caia na página 500.
- **Alternativas descartadas:** mapear toda exceção para `/erro` (quebraria feedback por campo); usar `ProblemDetails` (o TDD proíbe no MVP).

### 4. Conversor de data/hora na Web

Criar `IConversorDataHora`/`ConversorDataHora` em `NoteKeeper.Web` e registrar como singleton. A implementação recebe o `TimeZoneInfo` resolvido de `FusoHorario` em `appsettings.json` (padrão `America/Sao_Paulo`) e expõe:

```csharp
DateTime ParaLocal(DateTime utc);
string Exibir(DateTime utc);
```

`ParaLocal` trata `DateTimeKind.Unspecified` como UTC e usa `TimeZoneInfo.ConvertTimeFromUtc`; `Exibir` formata `dd/MM/yyyy HH:mm` com cultura `pt-BR`. Se o fuso configurado for inválido, registrar aviso e usar UTC, sem derrubar a aplicação. As views injetam o conversor via `_ViewImports.cshtml` e substituem os `ToString` diretos por `ConversorDataHora.Exibir(...)`.

- **Por que:** a conversão é responsabilidade de apresentação (TDD 6.9), fica em um único ponto e é configurável sem alterar código. Injetar na view evita duplicar conversão em três controllers e mantém os DTOs em UTC.
- **Alternativas descartadas:** `DateTime.ToLocalTime()` (depende do fuso do servidor, não configurável); converter nos controllers (duplicação em Notas e Lixeira); alterar DTOs para armazenar hora local (contraria persistência em UTC).

### 5. Acessibilidade no layout e nos formulários

- `_Layout.cshtml`: adicionar link `visually-hidden-focusable` para `#conteudo`, `<main id="conteudo" tabindex="-1">`, `aria-label="Navegação principal"` no `<nav>` e manter `aria-current="page"` no item ativo.
- Alertas de `TempData`: usar `role="alert"` para erro e `role="status"` para sucesso, com `aria-live` apropriado.
- Formulários: trocar o resumo para `asp-validation-summary="All"` dentro de um contêiner com `role="alert"`; adicionar `aria-describedby` nos campos apontando para o `span` de validação; manter os dados preservados.
- `site.js` pode focar o primeiro campo com erro após o carregamento, como melhoria progressiva; o fluxo principal continua funcionando sem JavaScript.
- Tabela de categorias: adicionar `<caption class="visually-hidden">` e manter o contêiner rolável; notas e lixeira migram para cards e recebem estrutura de lista e títulos por card.

- **Por que:** atende ao básico de acessibilidade sem reescrever as telas e sem depender de JavaScript complexo. Os testes podem verificar os atributos e a estrutura renderizada.
- **Alternativas descartadas:** componentes JavaScript de acessibilidade (fora do MVP); animações ou rotação exagerada nos cards (prejudicam a leitura); manter apenas `table-responsive` (não resolve a rolagem horizontal no mobile).

### 6. Cards estilo post-it para notas e lixeira

Substituir as tabelas de `Views/Notas/Index.cshtml` e `Views/Lixeira/Index.cshtml` por uma lista semântica de cards (`<ul class="grade-notas">` com `<li>` e um título por card), mantendo a tabela apenas em `Views/Categorias/Index.cshtml` dentro de um contêiner rolável.

Cada card de nota segue o visual de post-it:

- cabeçalho com título e badge de prioridade;
- corpo com categorias (ou "Sem categorias");
- rodapé com data de atualização (notas) ou de exclusão (lixeira) e ações;
- ações de notas: ver, editar e excluir; ações da lixeira: restaurar e excluir definitivamente, com formulário antiforgery no card; todas compactas, somente com ícone visível e reveladas sob demanda, conforme as decisões 7 e 8;
- fundo levemente matizado pela prioridade, sombra suave e borda; sem rotação que prejudique a leitura;
- classe `nota-card` e modificadores `nota-card--alta`, `nota-card--media` e `nota-card--baixa`, mantendo o badge textual para não depender só da cor.

O grid usa `display: grid`, `grid-template-columns: repeat(auto-fill, minmax(16rem, 1fr))` e espaçamento consistente; abaixo de `575.98px` os cards ocupam uma coluna. Os grupos de ações usam `d-flex flex-wrap gap-2` e alvos de toque confortáveis.

- **Por que:** o formato de post-it combina com o domínio de notas, melhora a leitura em qualquer largura e elimina a rolagem horizontal sem duplicar markup. A lista semântica mantém a navegação assistiva e os testes podem verificar a ausência de tabela nas duas telas.
- **Alternativas descartadas:** tabelas empilhadas no mobile (menos adequadas ao domínio e mais frágeis); tabela no desktop e cards apenas no mobile (duplicaria markup e conteúdo); cards com rotação exagerada (prejudicam acessibilidade e leitura).

### 7. Bootstrap Icons local e ícones de ação

Vendorar Bootstrap Icons em `src/NoteKeeper.Web/wwwroot/lib/bootstrap-icons/` com a versão fixada, contendo:

- `bootstrap-icons.min.css`;
- `fonts/bootstrap-icons.woff2` e `fonts/bootstrap-icons.woff`;
- `LICENSE` da biblioteca.

Adicionar `<link rel="stylesheet" href="~/lib/bootstrap-icons/bootstrap-icons.min.css" asp-append-version="true" />` ao `_Layout.cshtml`, depois do CSS do Bootstrap. Nenhum ícone é carregado por CDN.

Os controles compactos de item — ações dos cards de notas/lixeira e ações da tabela de categorias — exibem somente o ícone visivelmente. O texto da ação fica em `title` (tooltip) e em `aria-label` (nome acessível), pois `title` sozinho não é um nome confiável para tecnologias assistivas:

```html
<a class="btn btn-sm btn-outline-primary botao-icone"
   title="Editar" aria-label="Editar" ...>
    <i class="bi bi-pencil-square" aria-hidden="true"></i>
</a>
```

As ações primárias de formulários e chamadas para ação continuam com ícone e rótulo textual visível:

```html
<button class="btn btn-primary botao-icone" ...>
    <i class="bi bi-check2" aria-hidden="true"></i>
    <span>Salvar</span>
</button>
```

Mapeamento inicial:

| Ação | Ícone |
| --- | --- |
| Nova nota / nova categoria | `bi-plus-circle` |
| Ver detalhes | `bi-eye` |
| Editar | `bi-pencil-square` |
| Excluir nota/categoria | `bi-trash` |
| Restaurar | `bi-arrow-counterclockwise` |
| Excluir definitivamente | `bi-trash-fill` |
| Salvar | `bi-check2` |
| Cancelar | `bi-x-lg` |
| Voltar | `bi-arrow-left` |
| Filtrar | `bi-funnel` |
| Limpar filtros | `bi-x-circle` |

Regras:

- Controles compactos: apenas `<i>` visível, com `title`, `aria-label` e `aria-hidden="true"` no ícone.
- Ações primárias: ícone + rótulo textual, sem esconder o texto.
- O mesmo conceito usa o mesmo ícone em notas, lixeira, categorias, formulários e estados vazios.
- A transição de hover/foco anima apenas cor, opacidade e deslocamento do ícone, com `prefers-reduced-motion: reduce` desativando a animação; o foco visível do Bootstrap é preservado.
- A versão vendorada e a licença são registradas no README.

- **Por que:** ícones aceleram a leitura das ações e deixam a interface mais dinâmica. O padrão compacto reduz o ruído visual dos cards; o `aria-label` garante que o texto continue acessível mesmo sem rótulo visível. O vendor local mantém o funcionamento offline e evita nova dependência de CDN.
- **Alternativas descartadas:** Bootstrap Icons via CDN (quebra o requisito de funcionamento local); SVG inline repetido em cada view (duplicação e manutenção); ícone compacto sem `aria-label` (ambíguo para leitores de tela); confiar apenas em `title` (não é nome acessível confiável); Font Awesome (dependência adicional desnecessária).

### 8. Ações dos cards reveladas sob demanda

As ações dos cards de notas e lixeira ficam em um contêiner `nota-card__acoes` com `opacity: 0` e `pointer-events: none` por padrão. O espaço é reservado, então a revelação não desloca o layout e os controles permanecem no DOM, no fluxo de tabulação e acessíveis a leitores de tela.

Regras de revelação:

- `@media (hover: hover) and (pointer: fine)`: `.nota-card:hover .nota-card__acoes` revela as ações no desktop.
- `.nota-card:focus-within .nota-card__acoes`: revela quando o foco por teclado entra em qualquer ação, sem precisar tornar o card focável.
- `.nota-card--selecionado .nota-card__acoes`: revela no toque/seleção em dispositivos móveis.
- `site.js` alterna `nota-card--selecionado` ao tocar no corpo do card, remove a seleção de outros cards, fecha ao tocar fora e ao pressionar `Escape`.
- Como as ações usam `pointer-events: none` enquanto ocultas, o primeiro toque seleciona o card e o segundo aciona a ação desejada.
- A transição de opacidade respeita `prefers-reduced-motion: reduce`.

- **Por que:** reduz a poluição visual dos cards e mantém as ações disponíveis sob demanda. A combinação `:focus-within` + tabulação preserva o acesso por teclado, e a classe de seleção cobre o toque sem depender de hover, que não existe no mobile.
- **Alternativas descartadas:** `display: none` (remove do fluxo de tabulação e da árvore de acessibilidade); ações sempre visíveis (contraria o objetivo de cards mais limpos); revelar apenas no hover (inacessível no mobile e no teclado); tornar o card inteiro um botão (conflito com os links internos).

### 9. Padronização de estados vazios e badges

Criar `EstadoVazioViewModel` e o partial `Views/Shared/_EstadoVazio.cshtml` com título, mensagem e link de ação. Usar o partial nas listagens de notas, categorias e lixeira. Manter as classes `nota-prioridade-alta`, `nota-prioridade-media` e `nota-prioridade-baixa` e os rótulos em português; o texto do badge garante que a prioridade não dependa só da cor.

- **Por que:** reduz divergência entre telas e garante a mesma estrutura acessível em todos os estados vazios. As classes de prioridade já existem e são testadas; não há motivo para alterar cores.
- **Alternativas descartadas:** manter markup duplicado (já divergiu entre telas); usar apenas `alert` do Bootstrap (não oferece chamada para ação).

### 10. Proteção contra overposting

Adicionar `[BindNever]` à propriedade `Id` de `NotaFormularioViewModel` e `CategoriaFormularioViewModel`; os controllers já definem o identificador a partir da rota. Manter `[BindNever]` em `CategoriasDisponiveis`. Nenhum campo de proprietário ou exclusão é exposto nos ViewModels.

- **Por que:** impede que um `Id` do corpo sobrescreva a rota e documenta a intenção no modelo. Não altera o fluxo atual, pois os controllers já sobrescreviam o valor.
- **Alternativas descartadas:** confiar apenas na sobrescrita do controller (frágil a refatorações); usar entidades diretamente no model binding (overposting e acoplamento).

### 11. Verificação de consultas sem alteração de modelo

Revisar `NotaRepositorio` e `CategoriaRepositorio`: leituras de listagem usam `AsNoTracking`; consultas por id usam rastreamento apenas quando há atualização; `Include` cobre categorias; contagens usam agregação no banco. Confirmar os índices já criados em `CriacaoInicial` (`ExcluidaEm`, `Prioridade`, `TituloNormalizado`, `NotaCategoria.CategoriaId`). Não há alteração de esquema prevista.

- **Por que:** a fase pede verificação, não reescrita. O modelo já foi preparado nas fases 1 a 4; mudanças sem evidência de problema aumentariam o risco.
- **Alternativas descartadas:** adicionar `AsSplitQuery` ou novos índices sem medição (complexidade sem benefício comprovado).

### 12. Testes

- **Unitários:** `ConversorDataHoraTestes` (UTC → `America/Sao_Paulo`, UTC → UTC, formato e fallback) e `RegistradorExcecoesMiddlewareTestes` (registra método/caminho e relança).
- **Integração HTTP:** novo `InicioControllerTestes`/`ErrosTestes` para `/erro` com status 500, conteúdo genérico e ausência de stack trace; 404 amigável para nota, categoria e lixeira; `GET /erro/{statusCode}` para 404 e 500.
- **Acessibilidade e apresentação:** asserts de `lang`, link de salto, `main#conteudo`, `aria-label`, `aria-current`, `role="alert"`, `aria-describedby`, `<caption>` na tabela de categorias, classes de prioridade e partial de estado vazio.
- **Cards:** asserts de que `/notas` e `/lixeira` não renderizam `<table>`, exibem `grade-notas`/`nota-card`, mantêm título, badge, categorias, data e ações, e que `/categorias` continua em tabela.
- **Ícones:** asserts do link local de `bootstrap-icons`, das classes `bi bi-*` nos controles de ação, de `aria-hidden="true"` nos ícones, de `title` + `aria-label` nas ações compactas, do rótulo textual preservado nas ações primárias e da ausência de URL de CDN.
- **Revelação das ações:** asserts do contêiner `nota-card__acoes`, das regras `:hover`, `:focus-within` e `nota-card--selecionado` no CSS e do comportamento de seleção/fechamento no `site.js`; verificação manual no desktop e no mobile.
- **Datas:** teste de integração com `FusoHorario=America/Sao_Paulo` e data UTC conhecida, verificando `09:00` no detalhe e na lixeira.
- **Formulários:** testes de overposting (campos extras e `Id` no corpo ignorados), resumo de validação com `All`, preservação de dados e um teste por reflexão de que toda action `[HttpPost]` tem `[ValidateAntiForgeryToken]`.
- **Regressão:** manter os testes das fases 2 a 4; ajustar apenas asserts que dependam do corpo vazio de 404 ou do resumo `ModelOnly`.

- **Por que:** cobre os contratos observáveis da fase e evita regressão nas fases anteriores. A reflexão garante a auditoria de antiforgery sem depender de revisão manual.
- **Alternativas descartadas:** E2E com navegador (fora do MVP); testes apenas manuais de acessibilidade (não reproduzíveis no CI).

## Risks / Trade-offs

- **Status code pages também interceptam assets inexistentes** → o impacto é baixo no MVP; se necessário, restringir a reexecução a requisições que aceitam `text/html`. A verificação manual cobre o caso.
- **Duplicação de log de exceção** (middleware em português + log padrão do framework) → aceitável no MVP; a mensagem estruturada própria garante o idioma e o contexto, e o volume é baixo.
- **Fuso IANA pode não existir em algum ambiente** → fallback para UTC com aviso no log; o valor é configurável e testado com `UTC` e `America/Sao_Paulo`.
- **Cards post-it podem aumentar a altura vertical e a densidade visual** → usar grid adaptável e manter o volume baixo do MVP; a ausência de paginação continua fora de escopo.
- **Decoração de post-it pode prejudicar a leitura** → usar fundo suave, sombra e borda, sem rotação; o badge textual garante a prioridade e o contraste.
- **Fonte de ícones adiciona payload e pode causar flash de ícone ausente** → vendorar apenas `woff2`/`woff`, usar o `font-display` da biblioteca e manter os assets locais com versionamento por `asp-append-version`.
- **Ícone compacto pode ser ambíguo sem texto visível** → usar `title` como tooltip e `aria-label` como nome acessível; ações primárias mantêm texto visível.
- **Ações ocultas podem dificultar a descoberta ou o acesso** → manter os controles no DOM e no fluxo de tabulação, revelar por `:focus-within`, oferecer seleção por toque e fechar com `Escape` ou toque fora; verificar manualmente no desktop e no mobile.
- **Versão do Bootstrap Icons pode ficar desatualizada** → fixar a versão vendorada, manter a licença e registrar o processo de atualização no README e no TDD.
- **Resumo `All` pode duplicar mensagens de campo** → o resumo lista os erros e os campos exibem a mensagem junto; é o comportamento esperado pelo PRD ("acima do formulário e junto ao campo").
- **Mudanças visuais amplas** → limitar a CSS, atributos e partials; não alterar regras, rotas ou mensagens já acordadas. Os testes existentes de navegação e formulários servem de regressão.

## Migration Plan

1. Adicionar `FusoHorario` ao `appsettings.json`, criar `IConversorDataHora`/`ConversorDataHora` e registrar no `Program.cs`.
2. Configurar `UseStatusCodePagesWithReExecute("/erro/{0}")`, `UseDeveloperExceptionPage` em desenvolvimento e `RegistradorExcecoesMiddleware`.
3. Adicionar a sobrecarga `Erro(int statusCode)` em `InicioController` e as views `NaoEncontrado.cshtml` e `Erro.cshtml` revisada.
4. Atualizar `_Layout.cshtml`, partials de formulário, views de notas e lixeira (cards post-it), tabela de categorias, `site.css` e `site.js` para acessibilidade, responsividade, estados vazios e datas.
5. Vendorar Bootstrap Icons em `wwwroot/lib/bootstrap-icons`, adicionar o link no layout, aplicar o padrão compacto (`title` + `aria-label`) nas ações de cards e tabelas e implementar a revelação sob demanda no CSS/JS.
6. Adicionar `[BindNever]` aos `Id` dos ViewModels e revisar as actions POST.
7. Escrever os testes unitários e de integração e executar `dotnet build`/`dotnet test`.
8. Atualizar README, PRD e TDD para refletir rotas de erro, fuso horário configurável, critérios de acessibilidade e a versão/licença dos Bootstrap Icons.

Rollback: reverter as alterações de `Program.cs`, views, CSS, JS, ViewModels e configuração. Não há migração, alteração de dados ou contrato de persistência; as notas e datas continuam válidas em UTC.

## Open Questions

Nenhuma pendente. O fuso padrão (`America/Sao_Paulo`) e a meta de acessibilidade (básica, sem WCAG completa) seguem o PRD/TDD e ficam registrados como decisões; podem ser alterados por configuração ou em uma fase futura.

# Design

## Context

Ver `proposal.md` — Why. O estado atual que condiciona a abordagem:

- A aplicação é Razor Pages/MVC server-rendered com Bootstrap 5 local
  (`wwwroot/lib/bootstrap`), Bootstrap Icons local e jQuery/Bootstrap JS.
- `site.css` define uma paleta post-it própria (`--nota-card-*`) e componentes
  em classes como `.nota-card`, `.grade-notas`, `.menu-lateral__link`.
- O tema usa `data-bs-theme` no `<html>`, aplicado por um script inline antes do
  conteúdo, com fallback `prefers-color-scheme` no CSS e no `<noscript>`.
- A barra lateral usa `offcanvas-lg`; o JS próprio sincroniza `aria-expanded` e
  devolve o foco ao acionador.
- Não há gerenciador de pacotes nem pipeline de build front-end. Assets são
  versionados em `wwwroot/lib`.
- Testes de integração fazem asserções de markup e de CSS, incluindo
  `bootstrap-icons` e classes `bi-*`.

## Goals / Non-Goals

**Goals:**

- Aplicar o sistema visual MD3 em todas as telas sem trocar Bootstrap, Razor ou
  os fluxos existentes.
- Unificar cores, tipografia, formas, elevação, estados e movimento em tokens
  reutilizáveis, com temas claro e escuro coerentes.
- Deixar a interface visualmente próxima do Google Keep: superfícies tonais,
  cards arredondados, navegação em drawer e ações em botões de ícone.
- Servir Roboto e Material Symbols localmente, com licenças e sem CDN.
- Manter acessibilidade, responsividade, fallback sem JS e comportamento atual.

**Non-Goals:**

- Não introduzir Material Web Components, React, outro framework ou dependência
  de runtime.
- Não criar grade masonry, FAB, busca global, paleta de cores por nota ou
  qualquer nova funcionalidade.
- Não alterar rotas, controllers, ViewModels, domínio, banco, migrations ou
  contratos HTTP.
- Não reescrever o Bootstrap nem perseguir conformidade componente a componente
  do MD3 onde o custo superar o ganho visual.

## Decisions

### 1. Tokens MD3 sobre Bootstrap, sem trocar a base

Manter Bootstrap 5 e todo o JS existente. A camada MD3 é composta por CSS custom
properties (`--md-sys-*`) e overrides de componentes em CSS, mapeando os tokens
para as variáveis do Bootstrap (`--bs-primary`, `--bs-body-bg`,
`--bs-border-color`, `--bs-link-color`, etc.) onde os componentes nativos do
Bootstrap precisam herdar o tema.

**Por quê:** elimina o risco de reescrever formulários, offcanvas, validação e
comportamentos já testados; mantém a aplicação server-rendered e o bundle atual.

**Alternativas descartadas:** `@material/web` traria componentes MD3 reais, mas
exigiria JavaScript e convivência de dois sistemas de componentes; substituir
Bootstrap reescreveria layout, formulários e testes.

### 2. Arquivo de tokens separado

Criar `wwwroot/css/design-system.css` com `@font-face`, tokens de cor,
tipografia, forma, elevação, estado e movimento, carregado antes de `site.css`.
`site.css` permanece com layout e componentes.

**Por quê:** separa a fonte de verdade visual dos estilos de tela e evita que
`site.css` continue crescendo sem organização.

**Alternativa descartada:** manter tudo em `site.css`; menos arquivos, porém
dificulta a manutenção e a auditoria de tokens.

### 3. Esquema de cor Keep-inspired com papéis MD3

Adotar um seed âmbar/dourado inspirado no Google Keep e derivar os papéis MD3.
Valores iniciais (a validar com o script de contraste antes do merge):

| Papel | Claro | Escuro |
| --- | --- | --- |
| `primary` | `#7A5900` | `#F6BF26` |
| `on-primary` | `#FFFFFF` | `#3F2E00` |
| `primary-container` | `#FFDEA6` | `#5C4300` |
| `on-primary-container` | `#261A00` | `#FFDEA6` |
| `secondary` | `#6B5E3F` | `#D7C5A1` |
| `secondary-container` | `#F4E1BC` | `#52452B` |
| `on-secondary-container` | `#241A04` | `#F4E1BC` |
| `surface` | `#FFFBF2` | `#16130A` |
| `surface-container-low` | `#FFF9EC` | `#1F1B10` |
| `surface-container` | `#F9F2E4` | `#231F14` |
| `surface-container-high` | `#F3EDDF` | `#2E291D` |
| `on-surface` | `#1F1B10` | `#EBE2D0` |
| `on-surface-variant` | `#4F4530` | `#D3C5A9` |
| `outline` | `#817660` | `#9B8F78` |
| `outline-variant` | `#D3C5A9` | `#4F4530` |
| `error` | `#BA1A1A` | `#FFB4AB` |
| `error-container` | `#FFDAD6` | `#93000A` |
| `on-error-container` | `#410002` | `#FFDAD6` |

Prioridades usam extensões semânticas: Alta → `error-container`, Média →
`tertiary-container` (âmbar esverdeado), Baixa → `success-container` (verde
customizado). O rótulo textual do chip sempre acompanha a cor.

**Por quê:** o âmbar aproxima a marca do Keep e diferencia o NoteKeeper do azul
padrão do Bootstrap; os papéis MD3 garantem pares `on-*` com contraste.

**Alternativa descartada:** manter o azul Bootstrap como seed; menos mudança,
mas não entrega a identidade Keep solicitada.

### 4. Temas claro/escuro com blocos explícitos

Manter `data-bs-theme` e o script sem flash. Definir os tokens MD3 em `:root`
(claro) e `[data-bs-theme="dark"]` (escuro), repetindo o bloco escuro em
`@media (prefers-color-scheme: dark) { :root:not([data-bs-theme]) { ... } }`
para o fallback sem JavaScript. As variáveis do Bootstrap são sobrescritas nos
mesmos seletores.

**Por quê:** previsível, testável e compatível com o mecanismo atual e com o
Bootstrap 5.3. `light-dark()` reduziria a duplicação, mas misturaria o controle
por atributo com `color-scheme` e dificultaria a auditoria dos dois esquemas.

**Mitigação da duplicação:** os valores-fonte ficam em variáveis `--md-ref-*`
únicas; os blocos apenas apontam papéis para referências. Teste verifica que os
dois esquemas definem o mesmo conjunto de nomes.

### 5. Tipografia Roboto local

Vendorizar Roboto variável (subset latin, woff2) em
`wwwroot/lib/roboto/`, com `OFL.txt`, e declarar `@font-face` em
`design-system.css`. Aplicar a escala MD3:

| Uso | Token | Tamanho/linha | Peso |
| --- | --- | --- | --- |
| Título de página | `headline-small` | 24/32 | 400 |
| Marca / seção | `title-large` | 22/28 | 500 |
| Título de card | `title-medium` | 16/24 | 500 |
| Corpo principal | `body-large` | 16/24 | 400 |
| Texto secundário | `body-medium` | 14/20 | 400 |
| Botões e chips | `label-large` | 14/20 | 500 |
| Rótulos auxiliares | `label-medium` | 12/16 | 500 |

Fallback: `Roboto, "Segoe UI", system-ui, -apple-system, sans-serif`.

**Por quê:** Roboto é a tipografia de referência do MD3 e tem licença aberta.

**Alternativa descartada:** Google Sans, usada no Keep, não é redistribuível
livremente.

### 6. Material Symbols local e substituição dos Bootstrap Icons

Vendorizar Material Symbols Outlined variável em
`wwwroot/lib/material-symbols/`, com licença, e declarar a classe
`.material-symbols-outlined` com `font-variation-settings` e
`font-display: block`. Substituir todos os `<i class="bi bi-*">` por
`<span class="material-symbols-outlined" aria-hidden="true">nome</span>`.
Remover o link de `bootstrap-icons` e a pasta vendorizada.

Mapeamento:

| Uso | Bootstrap Icons | Material Symbols |
| --- | --- | --- |
| Notas | `bi-journal-text` | `description` |
| Categorias | `bi-tags` | `label` |
| Lixeira | `bi-trash` | `delete` |
| Excluir definitivamente | `bi-trash-fill` | `delete_forever` |
| Criar | `bi-plus-circle` | `add_circle` |
| Ver | `bi-eye` | `visibility` |
| Editar | `bi-pencil-square` | `edit` |
| Restaurar | `bi-arrow-counterclockwise` | `restore_from_trash` |
| Voltar | `bi-arrow-left` | `arrow_back` |
| Filtrar | `bi-funnel` | `filter_alt` |
| Limpar | `bi-x-circle` | `filter_alt_off` |
| Confirmar | `bi-check2` | `check` |
| Fechar | `bi-x-lg` | `close` |
| Menu | `bi-list` | `menu` |
| Tema escuro | `bi-moon-stars` | `dark_mode` |
| Tema claro | `bi-sun` | `light_mode` |
| Erro | `bi-exclamation-triangle` | `warning` |
| Busca / 404 | `bi-search` | `search` |
| Início | `bi-house` | `home` |

O JS de tema passa a trocar o texto do ícone (`light_mode`/`dark_mode`) em vez
de classes `bi-*`.

**Por quê:** unifica a iconografia com o MD3 e elimina uma dependência visual
fora do sistema.

**Riscos mitigados:** `font-display: block` evita flash de ligaduras; preload
reduz o atraso; o teste de todas as views garante que nenhum `bi-` permaneça.

### 7. Mapeamento de componentes

| Bootstrap / atual | MD3 aplicado |
| --- | --- |
| `.btn-primary` | Filled button: `primary`/`on-primary`, raio full, altura 40dp |
| `.btn-outline-primary/secondary` | Outlined/tonal button: `outline`, `secondary-container` |
| `.btn-sm.botao-icone` (só ícone) | Icon button circular 40dp, `on-surface-variant`, state layer |
| `.nota-card` | Filled card: `surface-container-low`, raio 12dp, sem borda, elevação 0 → 1 no hover |
| Faixa `::before` de prioridade | Removida; prioridade vira chip tonal + tinta sutil via `color-mix` |
| `.badge` | Chip: raio 8dp, `label-large`, container/on-container |
| `.form-control`, `.form-select` | Outlined text field: outline 1dp, raio 4dp, foco 2dp `primary`, erro 2dp `error` |
| `.form-check-input` | Checkbox MD3: 18dp, raio 2dp, `primary` |
| `.table` | Data table: header `label-large` em `on-surface-variant`, divisores `outline-variant`, hover `surface-container` |
| `.alert-*` | Banner MD3: container/on-container, raio 12dp, ícone e close icon button |
| `_EstadoVazio` | Superfície `surface-container-low`, raio 16dp, ícone 48dp, título `title-large` |
| Barra superior | Top app bar 64dp, `surface`, título `title-large` |
| `.app-menu-lateral` | Navigation drawer 256dp, `surface-container-low`, item ativo com indicador `secondary-container` arredondado |
| Offcanvas mobile | Modal drawer 360dp (máx. 85vw), cantos finais 16dp, scrim `on-surface` 32% |

**Por quê:** cobre os componentes reais do projeto sem criar uma biblioteca
paralela; mantém o HTML semântico e os ganchos de teste.

**Alternativa descartada:** criar partials/componentes Razor para cada elemento
MD3; adicionaria complexidade sem reutilização suficiente neste momento.

### 8. Movimento e estados

Tokens de duração (`short4` 200ms, `medium2` 300ms) e curva
`cubic-bezier(0.2, 0, 0, 1)`. Hover/foco usam state layer de 8–10% do
`on-surface`/`primary`; seleção usa container + indicador, não só cor. Com
`prefers-reduced-motion: reduce`, transições e transformações são removidas.

**Por quê:** atende ao MD3 e mantém a preferência de movimento já especificada.

### 9. Verificação

- Atualizar testes existentes que citam `bootstrap-icons`, `bi-*` e cores
  post-it.
- Criar `SistemaVisualTestes` para tokens, fontes locais, ausência de CDN,
  iconografia, mapeamento de componentes e `prefers-reduced-motion`.
- Rodar build Release, suíte completa e `openspec validate --strict`.
- Verificar no navegador em 1280×800, 768×1024 e 375×812, nos dois temas, com
  foco por teclado, offcanvas, formulários e fallback sem JS.
- Medir contraste dos pares principais e registrar em `docs/tdd.md`.

## Risks / Trade-offs

- **Peso dos assets de fonte** → subset latin em woff2, `preload` apenas do
  Roboto regular/medium e do Material Symbols, `font-display` adequado.
- **Conflito de especificidade com Bootstrap** → preferir variáveis CSS e
  seletores escopados; usar `!important` só onde o Bootstrap já exige (ex.:
  fundo do offcanvas).
- **Contraste do âmbar** → medir os pares `on-*` e ajustar os hexadecimais antes
  do merge; o rótulo textual nunca depende só da cor.
- **Ícones esquecidos** → busca global por `bi-` e teste de todas as views;
  remover a referência ao CSS de Bootstrap Icons só após a substituição.
- **Flash de ligadura dos ícones** → `font-display: block` + preload; ícones são
  decorativos e não bloqueiam a leitura.
- **Divergência entre tema escuro por atributo e por mídia** → valores-fonte
  únicos em `--md-ref-*` e teste que compara o conjunto de tokens dos dois
  caminhos.
- **`color-mix` em navegadores antigos** → declarar uma cor de fallback antes da
  declaração com `color-mix`; a tintura é apenas reforço visual.
- **Testes visuais frágeis** → assertar ganchos semânticos, tokens e ausência de
  CDN, não valores exatos de pixel.

## Migration Plan

1. Adicionar os assets locais de Roboto e Material Symbols com licenças e o
   arquivo `design-system.css`.
2. Definir os tokens e os dois esquemas; mapear as variáveis do Bootstrap.
3. Substituir a iconografia nas views e no JS de tema; remover a referência aos
   Bootstrap Icons.
4. Aplicar os componentes MD3 em `site.css` e no CSS do layout.
5. Atualizar testes e documentação; validar contraste e telas no navegador.
6. Rollback: reverter o commit de implementação restaura CSS, views e assets;
   não há migração de dados nem mudança de contrato.

## Open Questions

Nenhuma pendente. A única decisão visual subjetiva — manter a tinta de
prioridade nos cards em vez de cards neutros — foi resolvida a favor da tinta
sutil, porque preserva a distinção de prioridade já existente e se aproxima das
variantes coloridas do Keep sem criar uma paleta por nota.

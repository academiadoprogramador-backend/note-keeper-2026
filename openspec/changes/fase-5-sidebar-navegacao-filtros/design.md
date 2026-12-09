# Design

## Context

O casco atual está em `Views/Shared/_Layout.cshtml`: uma navbar Bootstrap com marca, links de Notas, Categorias e Lixeira, além do botão de tema. O conteúdo fica em um `.container` e o rodapé usa `position: absolute`. A listagem de notas renderiza um card de filtros acima da grade de cards; os dados dos filtros vêm de `NotaIndexViewModel` e a filtragem continua sendo um `GET /notas` com `categoriaId` e `prioridade`.

O projeto já usa Bootstrap 5.3.3 local, incluindo `bootstrap.bundle.min.js`, e o tema claro/escuro é aplicado por `data-bs-theme` com variáveis semânticas. A motivação e o escopo estão em `proposal.md`; o comportamento exigido está em `specs/navegacao/spec.md` e `specs/notas/spec.md`.

## Goals / Non-Goals

**Goals:**

- Concentrar a navegação de funcionalidades em uma barra lateral à esquerda, sem duplicar links na barra superior.
- Manter a barra lateral visível no desktop e acessível como offcanvas no mobile, usando os assets já vendorados.
- Levar os filtros de notas para a barra lateral somente em `GET /notas`, sem mover lógica de filtragem para o cliente.
- Preservar link de salto, mensagens de feedback, tema, contraste e operação por teclado.
- Manter navegação e filtros funcionais sem JavaScript, com o offcanvas como melhoria progressiva.

**Non-Goals:**

- Alterar controllers, serviços, domínio, banco, rotas ou parâmetros de filtro.
- Criar um sistema de layout configurável, temas adicionais ou componentes de navegação genéricos.
- Introduzir novas dependências, ícones ou JavaScript de terceiros.
- Redesenhar os cards de notas, a lixeira ou a tabela de categorias.

## Decisions

### 1. Barra lateral como única navegação de funcionalidades

A barra superior passa a conter apenas marca NoteKeeper, acionador do menu em telas pequenas e botão de tema. Os links de Notas, Categorias e Lixeira ficam na barra lateral, com ícones e estado ativo baseado no controller atual.

- **Por que:** evita dois conjuntos de links concorrentes, reduz a altura do topo e dá um ponto previsível de navegação em todas as telas.
- **Alternativas descartadas:** manter os links nos dois lugares (duplica landmarks e confunde a área ativa); remover também a barra superior (perderia marca, tema e acionador em mobile).

### 2. Casco com barra superior fixa no fluxo e barra lateral sticky

O `body` passa a ser uma coluna flex com altura mínima de viewport. A barra superior fica no topo; abaixo dela, um contêiner em grid posiciona a barra lateral e o conteúdo. No desktop, a barra lateral usa `position: sticky`, largura fixa de `16rem` e altura limitada ao restante da viewport. O rodapé deixa de ser `position: absolute` e passa ao fluxo normal dentro da coluna de conteúdo.

- **Por que:** elimina sobreposição do rodapé atual, mantém a navegação visível em páginas longas e deixa o conteúdo com largura previsível.
- **Alternativas descartadas:** sidebar `fixed` (exige compensação de margem e complica o rodapé); navbar superior com menu lateral apenas visual (não resolve o espaço vertical dos filtros).

### 3. Offcanvas responsivo com `offcanvas-lg`

A barra lateral usa as classes `offcanvas-lg offcanvas-start` do Bootstrap 5.3: acima de `lg` ela é renderizada inline; abaixo, vira offcanvas com backdrop, foco preso e fechamento por Escape. O acionador fica na barra superior, visível apenas abaixo de `lg`, com `data-bs-toggle="offcanvas"`, `data-bs-target="#menu-lateral"`, `aria-controls` e nome acessível. O offcanvas inclui cabeçalho e botão de fechar.

- **Por que:** reaproveita o componente oficial já vendorado, com comportamento de teclado e backdrop sem script próprio de abertura.
- **Alternativas descartadas:** drawer customizado em JavaScript (mais código e risco de regressão); sidebar empilhada no mobile (ocupa a primeira dobra e afasta o conteúdo).

### 4. Filtros injetados por seção Razor opcional

O layout reserva, dentro do corpo da barra lateral, um bloco que só é renderizado quando a view define a seção `FiltrosLaterais`:

```csharp
@if (IsSectionDefined("FiltrosLaterais"))
{
    <div class="menu-lateral__filtros">
        @await RenderSectionAsync("FiltrosLaterais", required: false)
    </div>
}
```

`Views/Notas/Index.cshtml` define essa seção com o partial `_FiltrosNotas.cshtml`, tipado por `NotaIndexViewModel`. As demais views de notas não definem a seção. O partial mantém o formulário `GET` para `Index`, os `select` de categoria e prioridade, o botão Filtrar e o link Limpar.

- **Por que:** o layout continua agnóstico, os filtros permanecem tipados e renderizados no servidor, e nenhum controller ou ViewModel precisa mudar. A seção garante que os filtros só existam na listagem.
- **Alternativas descartadas:** ViewComponent ou ViewData com nova consulta de categorias (duplicaria acesso a dados); renderizar o formulário no conteúdo e movê-lo por CSS/JS (quebraria a ordem de leitura e o funcionamento sem JS).

### 5. Semântica e acessibilidade do menu e dos filtros

A barra superior é um `<header>`; a barra lateral é um `<aside id="menu-lateral" aria-labelledby="titulo-menu-lateral">` contendo um `<nav aria-label="Navegação principal">` com lista de links. Cada link ativo recebe `aria-current="page"` e a classe visual `active`. O bloco de filtros tem título próprio e o formulário usa `aria-labelledby`, com `label` associado a cada `select`.

O acionador começa com `aria-expanded="false"`. Um pequeno trecho em `site.js` escuta `shown.bs.offcanvas` e `hidden.bs.offcanvas` para alternar `aria-expanded` e devolver o foco ao acionador ao fechar, já que o componente do Bootstrap não faz isso pelo gatilho. O cabeçalho do offcanvas tem título e botão de fechar com `aria-label="Fechar menu"`.

- **Por que:** preserva landmarks, nomes acessíveis e foco previsível, alinhado aos requisitos de navegação acessível e ao padrão já usado no tema.
- **Alternativas descartadas:** confiar apenas no Bootstrap para `aria-expanded` e foco (não é o comportamento do componente); usar `role="dialog"` fixo no desktop (incorreto fora do offcanvas).

### 6. Fallback sem JavaScript

O offcanvas depende de JavaScript para abrir. Para manter a navegação utilizável sem script, o layout inclui um bloco `<noscript>` que, abaixo de `lg`, repõe a barra lateral no fluxo normal (posição estática, visível, largura total, sem transformação), oculta o cabeçalho do offcanvas e esconde o acionador. Acima de `lg`, o comportamento normal já é inline.

- **Por que:** cumpre o funcionamento básico sem JavaScript sem duplicar a navegação nem criar um segundo menu só para esse cenário.
- **Alternativas descartadas:** esconder a navegação no mobile sem JS (inacessível); menu CSS-only com `:target` ou `<details>` (duplicaria o componente e os estados).

### 7. Tema e contraste por variáveis semânticas

A barra lateral e os filtros usam `--bs-body-bg`, `--bs-border-color`, `--bs-secondary-color`, `--bs-primary-bg-subtle` e `--bs-primary-text-emphasis` em vez de cores fixas. O item ativo combina fundo sutil, borda e texto de ênfase; o estado de foco continua usando o anel de foco global. O botão de tema permanece na barra superior e o script de inicialização no `<head>` não muda.

- **Por que:** herda automaticamente os dois temas e mantém a identidade visual sem um segundo conjunto de regras.
- **Alternativas descartadas:** paleta própria para a sidebar (quebra a consistência do tema); cores fixas (falham no tema escuro e no contraste).

### 8. Testes de integração sobre o HTML renderizado

Os testes verificam o HTML de `/notas`, `/categorias` e `/lixeira`: presença da barra lateral, links, `aria-current`, offcanvas e acionador; ausência de links de funcionalidade na barra superior; presença de `id="filtros-notas"` dentro de `#menu-lateral` em `/notas`; ausência do formulário em detalhe, criação, edição e exclusão; e o bloco `<noscript>`. Os testes de filtragem existentes continuam cobrindo seleção preservada, filtros combinados, inválidos e estado vazio.

- **Por que:** valida o contrato observável sem acoplar a testes de detalhes internos de CSS.
- **Alternativas descartadas:** testes unitários de Razor (frágil) ou apenas verificação manual (não protege contra regressões).

## Risks / Trade-offs

- **Seção Razor não renderizada em alguns cenários** → manter o partial tipado e testar `/notas` renderizado; se a seção faltar, a sidebar continua funcional sem filtros.
- **Offcanvas sem JavaScript deixa a navegação inacessível no mobile** → incluir o fallback `<noscript>` e testar a presença das regras.
- **`aria-expanded` e foco divergentes do estado visual** → atualizar no `shown`/`hidden` do offcanvas e testar por inspeção de teclado.
- **Sidebar sticky competindo com o rodapé atual absoluto** → remover o posicionamento absoluto do rodapé e testar páginas curtas e longas.
- **Filtros dentro do offcanvas exigirem abrir o menu no mobile** → aceito como decisão de produto; o formulário continua funcionando e a mensagem de filtro inválido permanece no conteúdo principal.
- **Contraste do item ativo no tema escuro** → usar variáveis de ênfase do Bootstrap e repetir a verificação de contraste nos dois temas.

## Migration Plan

- Alterar `_Layout.cshtml` e `_Layout.cshtml.css` para o novo casco, criar `_FiltrosNotas.cshtml` e ajustar `Views/Notas/Index.cshtml`.
- Ajustar `site.css` para grid, sidebar, estados ativos e fallback; acrescentar o controlador de estado do offcanvas em `site.js`.
- Adicionar os testes de navegação lateral e executar a suíte completa; validar manualmente desktop, mobile, teclado e os dois temas.
- Reverter é restaurar os arquivos de layout, view, CSS, JS e testes; não há migração de dados, deploy ou alteração de contrato.
- Ao concluir, registrar o incremento 5.2 no roadmap do TDD e do PRD e no README, e arquivar a change com os deltas de `navegacao` e `notas`.

## Open Questions

Nenhuma pendência que altere as specs, a abordagem ou o fatiamento das tasks.

# Design

## Context

O projeto usa Bootstrap **5.3.3** vendorado em `wwwroot/lib/bootstrap`, que já expõe o atributo `data-bs-theme` no elemento raiz e um conjunto de variáveis CSS (`--bs-body-bg`, `--bs-body-color`, `--bs-border-color`, `--bs-secondary-color`, entre outras). Componentes como navbar, tabelas, badges `text-bg-*`, botões e campos se adaptam quando o atributo muda.

Hoje, porém, o casco e os cards têm cores fixas que ignoram o tema: `_Layout.cshtml` usa `navbar-light bg-white`, `_Layout.cshtml.css` fixa `#0077cc`, `#1b6ec2` e `#e5e5e5`, e `site.css` fixa as superfícies dos cards post-it, a sombra de foco, o link de salto e o destaque de seleção. Sem tratar esses pontos, o tema escuro ficaria com texto e superfícies inconsistentes.

Não há autenticação nem persistência por usuário no servidor; qualquer preferência de aparência deve viver no navegador. A motivação e o escopo estão em `proposal.md`; o contrato observável está em `specs/tema-claro-escuro/spec.md`.

## Goals / Non-Goals

**Goals:**

- Alternar toda a interface entre claro e escuro com um único controle acessível.
- Manter a preferência entre visitas e respeitar a preferência do sistema na primeira visita.
- Aplicar o tema antes da pintura, sem flash de tema incorreto.
- Preservar marca, hierarquia, cards post-it e paleta de prioridades com contraste equivalente.
- Manter funcionamento e legibilidade sem JavaScript.

**Non-Goals:**

- Temas adicionais, personalização de cores ou "alto contraste" dedicado.
- Sincronização da preferência entre dispositivos, contas ou servidor.
- Reescrita do Bootstrap ou remoção das classes utilitárias.
- Auditoria WCAG completa de todas as telas.
- Alterar estrutura de páginas, fluxos ou conteúdo.

## Decisions

### 1. Tema controlado por `data-bs-theme` no elemento `<html>`

O tema efetivo será representado por `data-bs-theme="light"` ou `data-bs-theme="dark"` em `<html>`. Toda a base de componentes do Bootstrap passa a responder às variáveis de tema, e o CSS próprio usa as mesmas variáveis em vez de cores fixas.

- **Por que:** é o mecanismo nativo da versão já vendorada, sem dependência nova, sem folha de estilo paralela e sem duplicar componentes.
- **Alternativas descartadas:** folha `theme-dark.css` separada (duplicação e risco de divergência); apenas `@media (prefers-color-scheme)` (não permite alternância manual); sistema próprio de variáveis (reinventa o Bootstrap e aumenta a manutenção).

### 2. Inicialização síncrona no `<head>`, sem flash

Um script inline mínimo, no `<head>` antes dos estilos e do conteúdo, lê a preferência salva e define `data-bs-theme` imediatamente. A ordem de decisão é: preferência em `localStorage` → `prefers-color-scheme` do sistema → `light`. A leitura e a escrita em `localStorage` ficam em `try/catch` para tolerar modo privado ou armazenamento bloqueado.

Quando não existe preferência salva, o script acompanha mudanças do sistema via `matchMedia('(prefers-color-scheme: dark)')`; ao alternar manualmente, grava a escolha e deixa de seguir o sistema.

Para o funcionamento sem JavaScript, `site.css` inclui um bloco `@media (prefers-color-scheme: dark)` sob `:root:not([data-bs-theme])` com as variáveis escuras do Bootstrap e dos cards. Sem o atributo definido pelo script, a interface segue o sistema em vez de forçar o tema claro.

- **Por que:** um script adiado (`defer`) ou no fim do `<body>` permitiria exibir o tema claro antes de aplicar o escuro. O script inline elimina o flash e mantém a decisão no cliente.
- **Alternativas descartadas:** cookie + renderização no servidor (adiciona estado por requisição, caching e complexidade sem ganho para um app local); script externo com `defer` (flash); aplicar tema só no `DOMContentLoaded` (flash).

### 3. Controle no navbar como melhoria progressiva

O controle será um `<button type="button">` no navbar, fora do menu colapsável para permanecer alcançável no mobile, com ícone Bootstrap Icons (`bi-moon-stars` no claro, `bi-sun` no escuro), `aria-label` dinâmico ("Ativar tema escuro" / "Ativar tema claro") e `aria-pressed` indicando se o escuro está ativo. O botão é renderizado com `hidden` e só é revelado quando o script confirma que pode operar; assim, sem JavaScript não aparece um controle inoperante.

- **Por que:** mantém a alternância sempre acessível, comunica o estado a tecnologias assistivas e evita um botão morto no cenário sem script.
- **Alternativas descartadas:** checkbox estilizado (menos claro para leitor de tela); botão dentro do menu colapsável (escondido no mobile até abrir o menu); controle sempre visível sem JS (ação sem efeito).

### 4. Cores fixas convertidas para variáveis de tema

Os pontos com cor fixa serão migrados para variáveis do Bootstrap ou variáveis próprias definidas por tema:

| Local | Hoje | Depois |
| --- | --- | --- |
| `_Layout.cshtml` navbar | `navbar-light bg-white` | navbar sem `navbar-light`, com `bg-body` e borda por variável |
| `_Layout.cshtml.css` links/botões/bordas | `#0077cc`, `#1b6ec2`, `#e5e5e5` | `--bs-link-color`, `--bs-primary`, `--bs-border-color` |
| `site.css` foco e link de salto | `#fff`, `#258cfb` | `--bs-body-bg`, `--bs-focus-ring-color` |
| `site.css` seleção do card | `#258cfb` e `rgba(...)` | `--bs-primary` e `rgba(var(--bs-primary-rgb), ...)` |
| `site.css` cards post-it | `#fffdf6`, `#fff7f7`, etc. | variáveis `--nota-card-*` por tema |
| `_EstadoVazio.cshtml` | `bg-light` | `bg-body-secondary` ou superfície por variável |

As variáveis dos cards (`--nota-card-fundo`, `--nota-card-borda`, `--nota-card-sombra`, `--nota-card-texto-categorias`, `--nota-card-divisor`) serão declaradas em `:root` para o claro e sobrescritas em `[data-bs-theme="dark"]`.

- **Por que:** centraliza a paleta, evita novas ocorrências de cor fixa e deixa o tema escuro consistente entre componentes do Bootstrap e CSS próprio.
- **Alternativas descartadas:** sobrescrever cada classe com `!important` no escuro (frágil e difícil de manter); manter cores fixas e aceitar contraste irregular (contraria o requisito).

### 5. Identidade visual preservada no escuro

O tema escuro não será uma inversão crua: os cards post-it continuam com superfícies quentes ligeiramente distintas do fundo, borda sutil, sombra e faixa de prioridade. A paleta semântica de prioridades é mantida (vermelho para Alta, âmbar para Média, verde para Baixa), com texto e tons ajustados para contraste no fundo escuro. A marca, a hierarquia de títulos e a indicação da área ativa permanecem iguais.

- **Por que:** o requisito pede identidade visual e legibilidade, não apenas troca de fundo.
- **Alternativas descartadas:** inverter todas as cores automaticamente (aparência artificial e contraste imprevisível); remover a diferenciação por prioridade no escuro (perde informação visual).

### 6. Contraste e verificação

Texto normal deve atingir pelo menos 4,5:1 e textos grandes/indicadores de interface pelo menos 3:1 nos dois temas. Badges continuam com rótulo textual, para não depender só de cor. A verificação combina inspeção de CSS/HTML em testes de integração com conferência manual de contraste nos dois temas.

- **Por que:** testes automatizados de HTML não medem contraste renderizado; a combinação cobre regressões estruturais e validação visual.
- **Alternativas descartadas:** confiar só em teste automatizado (não detecta contraste real); confiar só em inspeção manual (não protege contra regressões futuras).

### 7. Sem mudanças de servidor, domínio ou persistência

A preferência fica apenas no `localStorage`. Nenhum cookie, campo de banco, migração ou endpoint é adicionado.

- **Por que:** o tema é uma preferência local de aparência e não um dado de negócio.
- **Alternativas descartadas:** persistir por conta no servidor (não há contas) ou em cookie (envia estado em toda requisição sem necessidade).

### 8. Testes

Testes de integração verificarão: presença do script de inicialização no `<head>`, do botão com nome/estado acessíveis e do ícone local, ausência de `navbar-light`/`bg-white` no casco, presença das variáveis de tema no CSS e das chaves de `localStorage` e do `matchMedia` no JavaScript. A verificação manual cobre contraste, cards, badges e foco nos dois temas.

## Risks / Trade-offs

- **Script inline conflita com uma futura CSP** → manter o script mínimo e, se uma CSP for introduzida, usar `nonce` ou hash; registrar a dependência.
- **`localStorage` indisponível ou bloqueado** → leitura/escrita em `try/catch`, com fallback para a preferência do sistema e para o claro.
- **Flash de tema se o script falhar** → script síncrono, sem dependências e posicionado antes do conteúdo; testar com preferência escura salva.
- **Cores fixas esquecidas em novas telas** → centralizar em variáveis e cobrir com teste que rejeite `bg-white`/`navbar-light` e cores fixas conhecidas; revisar novas views.
- **Contraste do tema escuro abaixo do mínimo** → usar variáveis do Bootstrap como base, ajustar tons semânticos e verificar manualmente com medidor de contraste.
- **Preferência do sistema mudando durante a sessão** → seguir `matchMedia` apenas enquanto não houver escolha manual salva; após a escolha, ela prevalece.
- **Botão de tema depender de JavaScript** → ocultar o botão sem script e manter a interface legível via `prefers-color-scheme`, aceitando que a alternância manual é melhoria progressiva.

## Migration Plan

- Publicar `_Layout.cshtml`, `site.css`, `site.js` e `_Layout.cshtml.css` atualizados; o versionamento por `asp-append-version` invalida o cache dos assets.
- Não há migração de dados nem alteração de configuração.
- Rollback: remover o controle e o script de tema e restaurar as cores fixas; a aplicação volta ao tema claro sem perda de dados.

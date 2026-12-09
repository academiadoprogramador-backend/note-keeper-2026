# Proposal

## Why

Hoje a navegação principal fica na barra superior e os filtros de notas ocupam um card acima da listagem. Isso divide a atenção entre navegar e filtrar, consome espaço vertical na tela de notas e deixa a lista de cards mais apertada. Uma barra lateral fixa concentra a navegação em um único lugar previsível e, na listagem de notas, aproveita esse mesmo espaço para os filtros, liberando a área principal para o conteúdo. O ajuste é um incremento de experiência da Fase 5 e não altera o ciclo de vida das notas.

## What Changes

- Adicionar uma **barra lateral à esquerda** no casco da aplicação, com os links de navegação para Notas (`/notas`), Categorias (`/categorias`) e Lixeira (`/lixeira`), cada um com ícone e indicação da área ativa.
- **Mover os links de funcionalidade da barra superior para a barra lateral**; a barra superior permanece com a marca NoteKeeper, o botão de tema e o acionador da barra lateral em telas pequenas.
- Manter o link de salto para o conteúdo principal como primeiro elemento focável e preservar as mensagens de sucesso e erro no conteúdo.
- Em telas pequenas, transformar a barra lateral em **offcanvas** acionado por botão acessível, sem ocupar a largura da página e sem rolagem horizontal.
- Na listagem `GET /notas`, exibir os filtros de categoria e prioridade **dentro da barra lateral**, em vez do card acima da listagem, preservando os parâmetros, a combinação de filtros, a mensagem de filtro inválido e o estado vazio atuais.
- Exibir os filtros **somente na listagem de notas**; detalhe, criação, edição e exclusão não mostram filtros na barra lateral.
- Manter o comportamento sem JavaScript para navegação e formulários: a barra lateral continua acessível e os filtros funcionam via `GET`; o offcanvas é uma melhoria progressiva do Bootstrap já vendorado.
- **Fora do escopo:** alterar domínio, banco, APIs, regras de filtro, ordenação, paginação, busca textual, autenticação, criação de novas rotas ou dependências externas.

## Capabilities

### New Capabilities

Nenhuma. O ajuste altera requisitos de navegação e da listagem de notas, sem introduzir uma capability independente.

### Modified Capabilities

- `navegacao`: a navegação principal passa a ser uma barra lateral à esquerda, com os links de funcionalidade movidos da barra superior, estado ativo e comportamento offcanvas em telas pequenas.
- `notas`: os controles de filtro da listagem passam a ser exibidos na barra lateral, somente em `GET /notas`, mantendo os parâmetros e o comportamento de filtragem.

## Impact

- **Web — layout:** `Views/Shared/_Layout.cshtml` ganha a estrutura de barra superior + barra lateral, o acionador do offcanvas e a seção opcional de filtros; `Views/Shared/_Layout.cshtml.css` e `wwwroot/css/site.css` recebem a estrutura e os ajustes de tema.
- **Web — notas:** `Views/Notas/Index.cshtml` deixa de renderizar o card de filtros e passa a definir o conteúdo da seção lateral; um partial de filtros pode ser extraído para reutilização e teste.
- **Web — JS:** sem script novo; o `bootstrap.bundle.min.js` já presente controla o offcanvas. O script de tema permanece inalterado.
- **Testes:** testes de integração para a barra lateral, estado ativo, acionador em telas pequenas, presença dos filtros na listagem e ausência nas demais telas; os testes existentes de filtros continuam válidos.
- **Documentação:** TDD, PRD e README registram o incremento 5.2 da Fase 5 e a nova navegação.
- **Sem alterações** de domínio, esquema, migração, contratos de persistência ou dependências.

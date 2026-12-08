# Proposal

## Why

O NoteKeeper já tem identidade visual clara e legível, mas oferece apenas uma aparência. Usuários que preferem ambientes escuros ou que configuram o sistema operacional para tema escuro não conseguem adaptar a interface, o que gera desconforto visual e inconsistência com o restante do ambiente. Habilitar a alternância claro/escuro fecha essa lacuna de experiência sem alterar os fluxos funcionais do produto.

## What Changes

- Adicionar um controle de alternância de tema (claro/escuro) no casco da aplicação, com ícone, nome acessível e indicação do estado atual.
- Aplicar o tema em toda a interface usando as variáveis de tema do Bootstrap 5.3 já vendorado, sem nova dependência e sem CDN.
- Persistir a escolha do usuário no navegador e reutilizá-la nas visitas seguintes.
- Na primeira visita sem preferência salva, adotar a preferência do sistema (`prefers-color-scheme`), com o tema claro como fallback.
- Aplicar o tema antes da renderização do conteúdo para evitar flash de tema incorreto.
- Garantir contraste de texto e de controles nos dois temas, incluindo cards, badges de prioridade, bordas, foco e estados de erro, sem depender apenas de cor.
- Preservar a identidade visual — paleta de prioridades, cartões post-it, marca e hierarquia — também no tema escuro, ajustando superfícies e cores com contraste equivalente.
- Manter o funcionamento básico sem JavaScript: sem script, a interface segue a preferência do sistema e permanece legível; a alternância manual é uma melhoria progressiva.
- **Fora do escopo:** temas adicionais ou personalizados, sincronização da preferência entre dispositivos ou contas, alteração de domínio, banco ou APIs, e conformidade WCAG completa.

## Capabilities

### New Capabilities

- `tema-claro-escuro`: alternância entre tema claro e escuro no casco da aplicação, preferência inicial e persistente, aplicação sem flash, contraste de texto e identidade visual preservada nos dois temas.

### Modified Capabilities

Nenhuma capability existente tem requisitos alterados; o comportamento novo é coeso em `tema-claro-escuro`.

## Impact

- **Web:** `_Layout.cshtml` (controle de tema e script de inicialização), `site.css` (variáveis e ajustes de tema), `site.js` (alternância e persistência) e views/partials com cores fixas convertidas para variáveis de tema.
- **Assets:** o Bootstrap 5.3.3 local já suporta `data-bs-theme`; nenhuma dependência, fonte ou CDN nova.
- **Preferências:** `localStorage` do navegador; nenhum dado sensível é armazenado e não há mudança de servidor.
- **Testes:** testes de integração para o controle de tema, atributos de acessibilidade, script de inicialização e ausência de cores fixas conflitantes; verificação manual de contraste nos dois temas.
- **Documentação:** README, PRD e TDD atualizados com o comportamento de tema.
- **Sem alterações** de domínio, esquema, migração ou contratos de persistência.

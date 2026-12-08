# Tasks

## 1. Inicialização e persistência do tema

- [ ] 1.1 Adicionar em `_Layout.cshtml` um script síncrono no `<head>`, antes dos estilos e do conteúdo, que resolve o tema (preferência salva → `prefers-color-scheme` → claro) e define `data-bs-theme` em `<html>`; verificar por teste de integração que o script aparece antes do conteúdo e que o atributo é definido.
- [ ] 1.2 Implementar leitura e escrita da preferência em `localStorage` com a chave `notekeeper-tema` dentro de `try/catch`, e acompanhar mudanças do sistema via `matchMedia` apenas quando não houver escolha salva; verificar com teste de integração do conteúdo do script e com execução manual em modo privado.
- [ ] 1.3 Cobrir a inicialização e a persistência com testes de integração (chave de armazenamento, fallback do sistema, ausência de exceção sem `localStorage`); verificar com `dotnet test`.
- [ ] 1.4 Documentar em `README.md` e `docs/prd.md` a preferência inicial/persistente e a aplicação sem flash; verificar que os trechos citam o comportamento e as rotas/telas afetadas.

## 2. Controle de alternância acessível

- [ ] 2.1 Adicionar o botão de tema ao navbar, fora do menu colapsável, renderizado com `hidden`, usando `bi-moon-stars`/`bi-sun`, `aria-label` e `aria-pressed`; verificar por teste de integração o markup, o ícone local e os atributos de acessibilidade.
- [ ] 2.2 Implementar em `site.js` a alternância do tema, a atualização do ícone, do rótulo e do `aria-pressed`, a gravação da preferência e a revelação do botão; verificar com teste de integração do script e manualmente nos dois temas.
- [ ] 2.3 Garantir que o controle seja alcançável e operável por teclado, com foco visível e nome/estado anunciados; verificar com o teste de acessibilidade e inspeção manual.
- [ ] 2.4 Documentar em `docs/tdd.md` o controle de tema, os atributos acessíveis e a melhoria progressiva sem JavaScript; verificar que a documentação corresponde ao markup implementado.

## 3. Variáveis de tema e remoção de cores fixas

- [ ] 3.1 Remover `navbar-light`/`bg-white` do casco e converter as cores fixas de `_Layout.cshtml.css` (links, botões, bordas) para variáveis do Bootstrap; verificar por teste de integração que as classes e cores fixas não aparecem no HTML/CSS servido.
- [ ] 3.2 Declarar em `site.css` as variáveis `--nota-card-*` no tema claro e sob `[data-bs-theme="dark"]`, convertendo superfícies dos cards, foco, link de salto, seleção e texto de categorias; verificar por teste de integração que as variáveis e o seletor de tema existem no CSS servido.
- [ ] 3.3 Ajustar `_EstadoVazio.cshtml` e views com utilitários de tema (`bg-body-secondary`, `text-muted`, badges) para não dependerem do tema claro; verificar por teste de integração a ausência de `bg-light` e a presença dos utilitários corretos.
- [ ] 3.4 Cobrir a remoção de cores fixas e as variáveis de tema com testes de integração e unitários aplicáveis; verificar com `dotnet test`.

## 4. Identidade visual e contraste

- [ ] 4.1 Ajustar superfícies, bordas, sombras e a paleta de prioridades do tema escuro para preservar a aparência post-it, a marca e a hierarquia; verificar manualmente as telas de notas, lixeira, categorias e formulários nos dois temas.
- [ ] 4.2 Verificar o contraste de texto, links, badges, foco e mensagens de erro nos dois temas (mínimo 4,5:1 para texto normal e 3:1 para textos grandes/controles) e registrar o resultado; verificar com medidor de contraste e inspeção visual.
- [ ] 4.3 Adicionar teste de integração que garanta rótulo textual nas prioridades e que os estados não dependem apenas de cor; verificar com `dotnet test`.
- [ ] 4.4 Atualizar `README.md`, `docs/prd.md` e `docs/tdd.md` com a identidade visual e os critérios de contraste dos dois temas; verificar que a documentação reflete os estilos implementados.

## 5. Verificação de integração

- [ ] 5.1 Executar `dotnet build NoteKeeper.slnx -c Release` e `dotnet test NoteKeeper.slnx`; verificar build sem avisos e toda a suíte passando.
- [ ] 5.2 Executar `openspec validate fase-6-tema-claro-escuro --strict` e verificar que a mudança permanece válida.
- [ ] 5.3 Confirmar que não há alteração de domínio, esquema, migração, endpoint ou cookie, que nenhuma dependência/CDN nova foi adicionada e que os assets de ícones continuam locais; verificar com `git diff` e inspeção do HTML/CSS/JS servidos.
- [ ] 5.4 Verificar manualmente a alternância, a persistência, a preferência do sistema, o comportamento sem JavaScript e a ausência de flash nos dois temas; registrar o resultado.

## Workflow follow-up

- Arquivar a mudança após a revisão e a aprovação do projeto.
- Verificar o resultado arquivado e a sincronização das specs.

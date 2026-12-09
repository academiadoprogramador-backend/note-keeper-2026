# Tasks

## 1. Casco e navegação lateral

- [x] 1.1 Reestruturar `Views/Shared/_Layout.cshtml` para barra superior com marca, acionador do menu e tema, e barra lateral com os links de Notas, Categorias e Lixeira; verificar que `/notas`, `/categorias` e `/lixeira` renderizam a barra lateral e que o botão `alternar-tema` continua presente.
- [x] 1.2 Marcar a barra lateral como `aside#menu-lateral` com `offcanvas-lg offcanvas-start`, cabeçalho, botão de fechar e `nav aria-label="Navegação principal"`; verificar no HTML que o acionador usa `data-bs-target="#menu-lateral"`, `aria-controls` e `aria-expanded="false"`.
- [x] 1.3 Manter `aria-current="page"` e a classe `active` no link do controller atual; verificar que apenas um dos três links recebe a indicação em cada área e que a barra superior não duplica os links de funcionalidade.
- [x] 1.4 Adicionar o fallback `<noscript>` que torna a barra lateral estática e visível abaixo de `lg`; verificar com JavaScript desabilitado que a navegação aparece e o acionador fica oculto.
- [x] 1.5 Ajustar `wwwroot/css/site.css` e `_Layout.cshtml.css` para o casco em coluna, sidebar sticky de `16rem`, conteúdo flexível, rodapé no fluxo normal, item ativo e foco visível; verificar em 320 px, 768 px e 1280 px que não há rolagem horizontal nem sobreposição do rodapé.
- [x] 1.6 Adicionar em `wwwroot/js/site.js` a sincronização de `aria-expanded` e o retorno de foco ao acionador nos eventos `shown.bs.offcanvas` e `hidden.bs.offcanvas`; verificar por teclado que o estado é anunciado e o foco volta ao botão ao fechar.
- [x] 1.7 Criar `tests/NoteKeeper.TestesIntegracao/Web/NavegacaoLateralTestes.cs` cobrindo barra lateral, links, estado ativo, ausência de links na barra superior, acionador, botão de fechar e fallback `<noscript>`; executar o filtro de testes de navegação e verificar que passam.

## 2. Filtros na barra lateral

- [x] 2.1 Criar `Views/Notas/_FiltrosNotas.cshtml` tipado por `NotaIndexViewModel`, com título "Filtros", formulário `GET` para `Index`, `id="filtros-notas"`, selects de categoria e prioridade com `label`, botão Filtrar e link Limpar; verificar que a seleção atual é preservada no HTML.
- [x] 2.2 Renderizar no layout a seção opcional `FiltrosLaterais` dentro do corpo da barra lateral e definir essa seção em `Views/Notas/Index.cshtml`; remover o card de filtros do conteúdo principal e manter a mensagem de filtro inválido e o estado vazio acima da listagem.
- [x] 2.3 Verificar que `/notas` contém `id="filtros-notas"` dentro de `#menu-lateral` e que o formulário não aparece em `/notas/{id}`, `/notas/nova`, `/notas/{id}/editar` e `/notas/{id}/excluir`.
- [x] 2.4 Adicionar aos testes de integração de notas as verificações de filtros na barra lateral, preservação de seleção, filtros combinados, limpar filtros e ausência fora da listagem; executar os testes existentes de filtros e verificar que continuam passando.

## 3. Acessibilidade, tema e responsividade

- [x] 3.1 Revisar rótulos, títulos e ordem de foco do menu e dos filtros; verificar por teclado que o percurso é link de salto, acionador, links da barra lateral, filtros e conteúdo, com foco sempre visível.
- [x] 3.2 Aplicar somente variáveis semânticas do Bootstrap na barra lateral, no item ativo e nos filtros; verificar contraste de texto e foco nos temas claro e escuro e registrar os valores medidos.
- [x] 3.3 Validar o offcanvas em viewport pequena: abrir, navegar, fechar pelo botão, por Escape e por backdrop, sem rolagem horizontal; verificar que o foco retorna ao acionador.
- [x] 3.4 Verificar que o menu e os filtros funcionam sem JavaScript e que o formulário de filtros envia `GET /notas` corretamente no fallback.

## 4. Documentação e rastreabilidade

- [x] 4.1 Atualizar `docs/tdd.md` §12 com o incremento 5.2 da Fase 5, sua seção de entregáveis e critérios de saída, e o registro da change; verificar que a sequência 0–5, 5.1, 5.2 e 6 permanece coerente e que a Fase 6 continua pendente.
- [x] 4.2 Atualizar `docs/prd.md` §10 com a mesma linha, status e resultado para o usuário do incremento 5.2; verificar que a tabela coincide com a do TDD.
- [x] 4.3 Atualizar o status do `README.md` para incluir o incremento de navegação lateral e filtros, mantendo a Fase 6 como pendente; verificar os links para o roadmap.

## 5. Verificação final

- [x] 5.1 Executar `dotnet test NoteKeeper.slnx` e verificar que toda a suíte passa.
- [x] 5.2 Executar `dotnet build NoteKeeper.slnx -c Release` e verificar zero avisos e zero erros.
- [x] 5.3 Executar `openspec validate fase-5-sidebar-navegacao-filtros --strict` e `git diff --check`; verificar que a change é válida e que não há problemas de whitespace.
- [x] 5.4 Conferir por inspeção e navegador que os filtros aparecem somente em `/notas`, que a navegação ativa corresponde à área e que desktop, mobile, teclado e os dois temas estão utilizáveis.
- [x] 5.5 Revisar os deltas de `navegacao` e `notas` contra o comportamento entregue e registrar qualquer divergência antes do archive.

## Workflow follow-up

- Arquivar a change após a revisão e sincronizar os deltas de `navegacao` e `notas`.
- Após o archive, atualizar o caminho da change arquivada no roadmap do TDD e do PRD, se o prefixo de data diferir do planejado.
- Verificar o resultado arquivado e a ausência de changes ativas.

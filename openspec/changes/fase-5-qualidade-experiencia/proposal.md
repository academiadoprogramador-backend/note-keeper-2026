# Proposal

## Why

As fases 2 a 4 entregaram os fluxos funcionais de categorias, notas e lixeira, mas ainda faltam os acabamentos que tornam o MVP confiável e utilizável: páginas amigáveis para 404 e erros inesperados, feedback consistente, acessibilidade básica, responsividade e apresentação de datas no fuso local. A Fase 5 fecha essas lacunas sem ampliar o escopo funcional do produto.

## What Changes

- Adicionar página 404 amigável e mapear recursos inexistentes para ela, preservando o status 404 e oferecendo navegação de volta.
- Garantir que `/erro` responda com status 500 e conteúdo genérico, sem stack trace ou detalhes internos, e registrar erros inesperados com logging estruturado.
- Revisar o tratamento de erros esperados para que entradas inválidas e conflitos continuem exibindo feedback amigável, com status 200 ou redirecionamento, sem erro 500.
- Reforçar acessibilidade e responsividade: link para pular a navegação, landmarks, foco visível, erros anunciados e ações utilizáveis no mobile.
- Substituir as tabelas de `/notas` e `/lixeira` por cards estilo post-it em todas as larguras, mantendo a tabela de categorias em contêiner rolável.
- Adicionar Bootstrap Icons localmente e aplicar ícones aos controles de ação. As ações compactas de cards e tabelas usam apenas o ícone visível, com `title` e `aria-label`; as ações primárias de formulários e chamadas para ação mantêm ícone e rótulo textual.
- Revelar as ações de cada card somente no hover (desktop), no foco por teclado ou no toque/seleção (mobile), sem deslocar o layout e sem remover o acesso por teclado ou tecnologia assistiva.
- Incluir transições discretas de hover/foco nos controles com ícone, respeitando `prefers-reduced-motion` e sem depender de CDN.
- Centralizar a exibição de datas no fuso horário configurado, substituindo a exibição direta dos valores UTC.
- Padronizar badges de prioridade e estados vazios entre notas, categorias e lixeira.
- Auditar e cobrir com testes antiforgery, Post/Redirect/Get, overposting e preservação de dados em formulários inválidos.
- Verificar as consultas de leitura (`AsNoTracking`, índices e ausência de N+1 evidente) e registrar o resultado, sem alterar o modelo.
- **Fora do escopo:** autenticação/multiusuário, paginação, busca textual, novos fluxos de negócio, alterações de modelo ou migração, API pública, i18n e conformidade WCAG completa.

## Capabilities

### New Capabilities

- `tratamento-de-erros`: páginas de recurso não encontrado e de erro inesperado, ausência de detalhes internos e feedback consistente para erros esperados.
- `experiencia-do-usuario`: acessibilidade básica, responsividade, cards estilo post-it para notas e lixeira, ações compactas com ícones locais e revelação sob demanda, apresentação de datas, badges e estados vazios, além de proteção dos formulários contra overposting.

### Modified Capabilities

- `navegacao`: o layout base passa a oferecer link para o conteúdo principal, navegação identificada e operável por teclado, e mensagens de feedback anunciadas por tecnologias assistivas.

## Impact

- **Web:** `Program.cs` (status code pages e tratamento de exceções), `InicioController` (404 e 500), views `Inicio/Erro.cshtml` e `Inicio/NaoEncontrado.cshtml`, `_Layout.cshtml`, partials de formulário, views de notas e lixeira convertidas para cards post-it, tabela de categorias mantida em contêiner rolável, assets locais em `wwwroot/lib/bootstrap-icons`, `site.css`, `site.js`, ViewModels (`[BindNever]`) e um conversor de data/hora local.
- **Configuração:** `appsettings.json` ganha o fuso horário padrão; nenhum segredo novo é introduzido.
- **Testes:** novos testes de integração para 404/500, acessibilidade, ícones e apresentação; testes unitários do conversor de data/hora e do registro de exceções; ampliação dos testes de antiforgery, overposting e formulários inválidos.
- **Documentação:** README, PRD e TDD ajustados para rotas de erro, fuso horário, critérios de acessibilidade, versão dos Bootstrap Icons e licença dos assets.
- **Sem alterações** de domínio, esquema, migração ou contratos de persistência.

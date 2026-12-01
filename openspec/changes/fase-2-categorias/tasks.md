# Tasks

## 1. Camada de Aplicação

- [ ] 1.1 Criar `IRelogio` em `NoteKeeper.Aplicacao/Comum` e `RelogioSistema` em `NoteKeeper.Infraestrutura`; verificar que a solução compila com os novos tipos.
- [ ] 1.2 Criar `CategoriaDto`, `ResultadoExclusaoCategoria` e `ICategoriaServico` em `NoteKeeper.Aplicacao/Categorias`; verificar que os contratos compilam e não referenciam EF Core ou ASP.NET Core.
- [ ] 1.3 Implementar `CategoriaServico` com listar, obter, criar, renomear e excluir, usando `ICategoriaRepositorio`, `IUnidadeDeTrabalho` e `IRelogio`; verificar que o projeto de Aplicação continua dependendo apenas do Domínio.
- [ ] 1.4 Escrever testes unitários de `CategoriaServico` com fakes de repositório/unidade de trabalho e relógio fixo, cobrindo normalização, criação, conflito de título, renomeação, categoria inexistente e exclusão bloqueada por notas; verificar com `dotnet test tests/NoteKeeper.TestesUnitarios --filter FullyQualifiedName~CategoriaServicoTestes`.

## 2. Camada Web

- [ ] 2.1 Registrar `ICategoriaServico` e `IRelogio` no `Program.cs`; verificar que a aplicação inicia e o health check `/saude` continua respondendo 200.
- [ ] 2.2 Criar `CategoriaListaViewModel` e `CategoriaFormularioViewModel` com Data Annotations em português e limites de 60 caracteres; verificar que os testes de integração de validação compilam e falham apenas pelo controller ausente.
- [ ] 2.3 Implementar `CategoriasController` com `Index`, `Criar` (GET/POST), `Editar` (GET/POST) e `Excluir` (POST), tratando `null` como 404, conflito como erro no `ModelState`, PRG e `[ValidateAntiForgeryToken]`; verificar com os testes de integração do grupo.
- [ ] 2.4 Criar as views `Views/Categorias/Index.cshtml`, `Criar.cshtml`, `Editar.cshtml` e o partial `_FormularioCategoria.cshtml`, com estado vazio, validação, confirmação de exclusão e textos em português; verificar acessando as três rotas manualmente.
- [ ] 2.5 Atualizar `_Layout.cshtml` com navegação responsiva (marca, toggler e item Categorias com estado ativo) e exibição das mensagens `TempData["Sucesso"]`/`TempData["Erro"]`; verificar a navegação em `/categorias` e em viewport pequena.
- [ ] 2.6 Adaptar `FabricaWebTestes` para receber uma connection string e substituir o `NoteKeeperDbContext`, e criar um helper para extrair o token antiforgery do HTML do formulário; verificar que os testes existentes de fumaça continuam passando.
- [ ] 2.7 Escrever testes de integração HTTP de categorias cobrindo listagem/estado vazio, criação válida, erros de validação, título duplicado, edição válida, 404, exclusão de categoria vazia, exclusão bloqueada por nota ativa e por nota na lixeira, PRG com mensagens e POST sem antiforgery; verificar com `dotnet test tests/NoteKeeper.TestesIntegracao --filter FullyQualifiedName~CategoriasControllerTestes`.
- [ ] 2.8 Atualizar o `README.md` com o status da Fase 2, as rotas de categorias e a cobertura de testes da fatia; verificar que os comandos e rotas documentados correspondem ao comportamento implementado.

## 3. Verificação da fatia

- [ ] 3.1 Executar `dotnet build NoteKeeper.slnx -c Release` e verificar que não há erros nem violações da regra de dependência entre camadas.
- [ ] 3.2 Executar `dotnet test NoteKeeper.slnx` com Docker ativo e verificar que toda a suíte passa, incluindo os testes da Fase 1.
- [ ] 3.3 Verificar manualmente o fluxo completo: criar categoria, tentar duplicar com caixa diferente, renomear, excluir categoria vazia e tentar excluir categoria com nota ativa e com nota na lixeira.
- [ ] 3.4 Confirmar que nenhum controller acessa `DbContext`, que todas as ações POST usam antiforgery e que nenhuma migração nova foi criada (o esquema da Fase 1 é suficiente).
- [ ] 3.5 Executar `openspec validate fase-2-categorias --strict` e verificar que a mudança está válida.

## Workflow follow-up

- Arquivar a mudança após a revisão e a implementação serem aceitas.
- Verificar o resultado arquivado em `openspec/specs/categorias` e `openspec/specs/navegacao`.

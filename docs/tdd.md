# NoteKeeper — Decisões Técnicas

- **Status:** vigente para o MVP
- **Versão:** 1.1
- **Data:** 24/11/2026
- **Documento relacionado:** [Planejamento de produto](prd.md)
- **Escopo:** arquitetura, stack, persistência, segurança, convenções de código,
  testes, roadmap de implementação e infraestrutura do MVP

---

## 1. Objetivo

Este documento centraliza as decisões técnicas do NoteKeeper. O
[planejamento de produto](prd.md) descreve visão, escopo,
modelo de domínio, regras de negócio, histórias de usuário e experiência.

Em caso de conflito:

- **Produto e comportamento esperado:** prevalece o planejamento de produto.
- **Implementação, arquitetura e padrões de código:** prevalece este documento.

Quando uma decisão afetar os dois documentos, ambos devem ser atualizados juntos.

---

## 2. Contexto e restrições

- Aplicação web de anotações pessoais, com notas, prioridades e categorias.
- MVP com um único usuário implícito e sem autenticação.
- Interface renderizada no servidor com ASP.NET Core MVC e Razor Views.
- Não haverá API pública, SPA ou frontend separado no MVP.
- Banco de dados SQL Server, com desenvolvimento local em container.
- Time e produto em português do Brasil; código e comentários também em português.
- Volume inicial baixo: sem paginação, busca textual ou processamento assíncrono.
- Fora do MVP: autenticação, multiusuário, compartilhamento, anexos, rich text,
  notificações e histórico de alterações.

---

## 3. Resumo das decisões

| ID    | Área              | Decisão                                                                 | Justificativa                                                                 |
| ----- | ----------------- | ----------------------------------------------------------------------- | ----------------------------------------------------------------------------- |
| TD-01 | Plataforma e UI   | ASP.NET Core MVC com Razor Views renderizadas no servidor               | Atende ao produto sem a complexidade de manter API e SPA separados.            |
| TD-02 | Arquitetura       | Clean Architecture com quatro projetos de produção e dois de teste      | Isola domínio e casos de uso, facilita testes e evolução futura.               |
| TD-03 | Persistência      | EF Core + SQL Server, com migrações code-first                          | Integração madura com .NET, transações e versionamento do esquema.             |
| TD-04 | Autenticação      | Sem autenticação no MVP; usuário único implícito                        | Reduz escopo e permite validar o domínio antes de investir em identidade.      |
| TD-05 | Prioridade        | Enum fixo `Baixa`, `Media`, `Alta`, persistido como string              | Legibilidade no banco; ordenação tratada explicitamente nas consultas.         |
| TD-06 | Lixeira           | Exclusão lógica por `ExcluidaEm`, com consultas explícitas               | Evita perda acidental sem filtros globais implícitos.                          |
| TD-07 | Categorias        | Título único case-insensitive e exclusão bloqueada com notas             | Evita duplicatas e preserva vínculos, inclusive de notas na lixeira.           |
| TD-08 | Listagem          | Filtros por categoria e prioridade via query string, sem paginação       | Atende ao requisito inicial com contrato simples e previsível.                 |
| TD-09 | Erros e UX        | `ModelState`, `TempData` e Post/Redirect/Get; sem `ProblemDetails`       | Feedback adequado a formulários MVC, sem estado no cliente.                    |
| TD-10 | Validação         | Data Annotations + regras de domínio; validação client-side complementar | O servidor é a fonte da verdade; o cliente melhora a experiência.              |
| TD-11 | Testes            | MSTest, testes unitários e integração com `WebApplicationFactory`         | Cobre regras críticas e fluxos HTTP/renderização sem testes manuais.           |
| TD-12 | Idioma e código   | Português do Brasil em interface, mensagens, código e comentários       | Alinha o projeto ao idioma do time e do produto.                               |
| TD-13 | Banco local       | SQL Server em container via Docker Compose                               | Paridade com o banco de produção e ambiente reproduzível.                      |
| TD-14 | Migrações e seed  | Migrações versionadas; seed apenas em desenvolvimento                    | Esquema reproduzível e dados de exemplo sem contaminar produção.               |
| TD-15 | Segurança         | Antiforgery, HTTPS e segredos fora do repositório                        | Proteção básica contra CSRF, interceptação e vazamento de credenciais.         |
| TD-16 | Concorrência      | Sem controle de concorrência otimista no MVP; última escrita prevalece   | Simplicidade inicial; risco documentado para evolução futura.                  |

---

## 4. Arquitetura

### 4.1 Estilo arquitetural

A aplicação segue **Clean Architecture** com **ASP.NET Core MVC** e **Razor Views**.
O navegador recebe HTML pronto; não existe contrato JSON público nem camada de
frontend separada.

**Por que não API + SPA no MVP:**

- Menos partes móveis, builds e deploys.
- Formulários HTML, validação e navegação já resolvem os fluxos do produto.
- O time evita duplicar modelos e regras entre API e cliente.
- Uma API pode ser extraída depois, se houver necessidade real.

**Por que Clean Architecture:**

- Regras de domínio independentes de EF Core e ASP.NET Core.
- Casos de uso testáveis sem banco ou servidor web.
- Infraestrutura substituível e caminho claro para adicionar autenticação e
  multiusuário no futuro.
- Controllers permanecem finos, sem regra de negócio.

### 4.2 Camadas e regra de dependência

| Camada         | Projeto                  | Responsabilidade                                                                 | Pode depender de              |
| -------------- | ------------------------ | -------------------------------------------------------------------------------- | ----------------------------- |
| Domínio        | `NoteKeeper.Dominio`     | Entidades, enum, invariantes e exceções de domínio                               | Nada                          |
| Aplicação      | `NoteKeeper.Aplicacao`   | Casos de uso, DTOs, validações, interfaces de repositório e unidade de trabalho  | Domínio                       |
| Infraestrutura | `NoteKeeper.Infraestrutura` | `DbContext`, mapeamentos, repositórios, migrações e seed                     | Aplicação e Domínio           |
| Web            | `NoteKeeper.Web`         | Controllers, ViewModels, Razor Views, layout, assets, DI e tratamento de erros    | Aplicação e Infraestrutura    |
| Testes         | `NoteKeeper.TestesUnitarios`, `NoteKeeper.TestesIntegracao` | Testes de domínio, aplicação e fluxos MVC                  | Todos                         |

Regras:

- As dependências apontam para dentro: Web → Infraestrutura → Aplicação → Domínio.
- O Domínio não referencia EF Core, ASP.NET Core nem bibliotecas de infraestrutura.
- Controllers não acessam `DbContext` nem executam consultas diretamente.
- A Aplicação define interfaces; a Infraestrutura fornece as implementações.
- A Web é a composition root: registra serviços, banco e configuração.

### 4.3 Estrutura da solução

Pastas e namespaces de código autoral em português. Pastas e arquivos exigidos ou
convencionados pelo framework permanecem em inglês (`Controllers`, `ViewModels`,
`Views`, `Shared`, `wwwroot`, `Program.cs`, `appsettings.json`), assim como termos
técnicos consagrados (`Enums`, `DTO`, `ViewModel`).

```text
note-keeper-2026/
├── docs/
│   ├── prd.md
│   └── tdd.md
├── src/
│   ├── NoteKeeper.Dominio/
│   │   ├── Entidades/
│   │   │   ├── Nota.cs
│   │   │   └── Categoria.cs
│   │   ├── Enums/
│   │   │   └── PrioridadeNota.cs
│   │   └── Excecoes/
│   ├── NoteKeeper.Aplicacao/
│   │   ├── Notas/
│   │   │   ├── CriarNota/
│   │   │   ├── AtualizarNota/
│   │   │   ├── ExcluirNota/
│   │   │   ├── RestaurarNota/
│   │   │   └── ListarNotas/
│   │   └── Categorias/
│   ├── NoteKeeper.Infraestrutura/
│   │   ├── Persistencia/
│   │   │   ├── NoteKeeperDbContext.cs
│   │   │   ├── Configuracoes/
│   │   │   └── Migracoes/
│   │   └── Repositorios/
│   └── NoteKeeper.Web/
│       ├── Controllers/
│       │   ├── NotasController.cs
│       │   ├── CategoriasController.cs
│       │   ├── LixeiraController.cs
│       │   └── InicioController.cs
│       ├── ViewModels/
│       ├── Views/
│       │   ├── Notas/
│       │   ├── Categorias/
│       │   ├── Lixeira/
│       │   └── Shared/
│       ├── wwwroot/
│       ├── appsettings.json
│       └── Program.cs
└── tests/
    ├── NoteKeeper.TestesUnitarios/
    └── NoteKeeper.TestesIntegracao/
```

### 4.4 Fluxo de uma requisição

```text
Navegador
  → NotasController (Web)
  → INotaServico (Aplicação)
  → INotaRepositorio / IUnidadeDeTrabalho (Aplicação)
  → NotaRepositorio + NoteKeeperDbContext (Infraestrutura)
  → SQL Server
  ← DTO
  ← NotaListaViewModel
  ← Razor View
  → HTML
```

Responsabilidades no fluxo:

- **Controller:** model binding, validação de entrada, chamada do caso de uso,
  mapeamento para ViewModel, decisão de redirect ou view.
- **Serviço de aplicação:** orquestra o caso de uso, aplica validações de aplicação,
  usa repositórios e define a fronteira transacional.
- **Domínio:** garante invariantes da entidade e transições de estado.
- **Repositório:** traduz consultas e persistência para EF Core.
- **View:** apenas apresenta dados e formulários; não contém regra de negócio.

### 4.5 Composition root

`Program.cs` é o ponto de composição da aplicação e deve:

- Registrar MVC com views.
- Registrar serviços da Aplicação e repositórios da Infraestrutura.
- Configurar o `DbContext` com a connection string.
- Configurar tratamento de erros, HTTPS e arquivos estáticos.
- Aplicar migrações automaticamente apenas em desenvolvimento.
- Executar seed somente em desenvolvimento.

---

## 5. Stack e infraestrutura

| Componente            | Decisão                                                       | Observação                                              |
| --------------------- | ------------------------------------------------------------- | ------------------------------------------------------- |
| Plataforma            | .NET 10 / ASP.NET Core                                        | Versão LTS disponível no ambiente.                      |
| Interface             | Razor Views + Bootstrap 5, Material Design 3, Roboto e Material Symbols locais | Sem dependência de CDN para o funcionamento básico.     |
| Persistência          | EF Core 10 + provider SQL Server                              | Migrações code-first.                                   |
| Banco local           | SQL Server em container via Docker Compose                    | Volume persistente e senha via variável de ambiente.    |
| Testes                | MSTest + `WebApplicationFactory` + Testcontainers             | Testes unitários e de integração.                       |
| Ferramenta de migração| `dotnet-ef` como ferramenta local                             | Versão fixada no manifesto do repositório.              |
| Configuração          | `appsettings`, variáveis de ambiente e User Secrets           | Segredos nunca versionados.                             |
| Logs                  | `ILogger` com logging estruturado                             | Sem APM externo no MVP.                                 |
| HTTPS                 | Redirecionamento e HSTS em produção                           | Certificado de desenvolvimento local.                   |

---

## 6. Persistência

### 6.1 Modelo físico

O modelo conceitual (entidades e relacionamentos) está na seção 4 do
[planejamento de produto](prd.md). Esta seção define o
mapeamento físico e as decisões de banco.

- Tabelas: `Notas`, `Categorias` e `NotaCategoria`.
- Chaves primárias `Guid` geradas na aplicação.
- `Notas.Prioridade` armazenada como string (`Baixa`, `Media`, `Alta`), com conversão
  explícita no mapeamento do EF Core.
- `Notas.Titulo` com máximo de 120 caracteres; `Notas.Descricao` com máximo de 2.000.
- `Categorias.Titulo` e `Categorias.TituloNormalizado` com máximo de 60 caracteres.
- `Notas.ExcluidaEm` anulável, em UTC; `null` indica nota ativa.
- `Categorias` não possui exclusão lógica no MVP: só pode ser excluída quando vazia.

### 6.2 Índices

- Índice único em `Categorias.TituloNormalizado`.
- Índice em `Notas.ExcluidaEm` para separar consultas de ativas e lixeira.
- Índice em `Notas.Prioridade` para filtros por prioridade.
- Índice em `NotaCategoria.CategoriaId`, já que a chave composta começa por `NotaId`.

### 6.3 Chaves estrangeiras

- `NotaCategoria.NotaId` → `Notas.Id` com `ON DELETE CASCADE` na exclusão física.
- `NotaCategoria.CategoriaId` → `Categorias.Id` com `ON DELETE RESTRICT`.
- A exclusão de categoria é validada na Aplicação e reforçada pelo banco, evitando
  corrida entre a verificação e o `DELETE`.

### 6.4 Exclusão lógica (lixeira)

- A exclusão de nota preenche `ExcluidaEm` com o instante UTC.
- A restauração limpa `ExcluidaEm` e atualiza `AtualizadaEm`.
- A exclusão definitiva remove a nota e as linhas de `NotaCategoria` por cascade.
- Apenas notas na lixeira podem ser excluídas definitivamente.
- **Não será usado filtro global de consulta (global query filter).** Os repositórios
  expõem métodos explícitos:
  - `ObterAtivasAsync`
  - `ObterNaLixeiraAsync`
  - `ObterPorIdAsync` com opção de incluir excluídas
- Essa escolha evita comportamento implícito e deixa claro, em cada consulta, qual
  conjunto de notas está sendo acessado.

### 6.5 Unicidade de categoria

- `TituloNormalizado` é calculado no domínio: `Trim`, colapso de espaços internos e
  conversão para maiúsculas invariantes.
- A Aplicação verifica duplicidade antes de salvar para oferecer mensagem amigável.
- O índice único no banco garante a regra mesmo em requisições concorrentes.
- Violações de unicidade são capturadas e convertidas em mensagem de conflito.
- No MVP, a unicidade ignora maiúsculas/minúsculas, mas não variações de acento.

### 6.6 Consultas e ordenação

- Consultas de leitura usam `AsNoTracking`.
- A listagem de notas ativas filtra por `ExcluidaEm == null`.
- O filtro por categoria usa junção com `NotaCategoria`.
- O filtro por prioridade usa o valor do enum; a entrada inválida é rejeitada.
- Como a prioridade é armazenada como string, a ordenação é explícita:
  `Alta` → `Media` → `Baixa`, com empate por `CriadaEm` decrescente.
- Não há paginação no MVP.

### 6.7 Transações e concorrência

- Cada caso de uso executa uma única unidade de trabalho e um `SaveChangesAsync`.
- Operações que alteram nota e vínculos são atômicas.
- Não há controle de concorrência otimista (`rowversion`) no MVP; a última escrita
  prevalece. O risco está registrado nas questões técnicas em aberto.

### 6.8 Migrações, seed e configuração

- Migrações code-first versionadas no repositório, com nomes em português.
- Em desenvolvimento, as migrações são aplicadas na inicialização.
- Em produção, a aplicação das migrações deve ocorrer no pipeline de deploy.
- Seed com categorias e notas de exemplo somente em desenvolvimento.
- Connection string lida de `ConnectionStrings:DefaultConnection`, sobrescrita por
  `ConnectionStrings__DefaultConnection` ou User Secrets.
- Nenhuma credencial real é versionada.

### 6.9 Datas e fuso horário

- Persistência em UTC.
- Conversão para o fuso local configurado na camada Web, antes de exibir, por
  meio de `IConversorDataHora` e do formato `dd/MM/yyyy HH:mm`.
- O fuso é lido de `FusoHorario` no `appsettings.json`, com padrão
  `America/Sao_Paulo`; um identificador inválido gera aviso no log e usa UTC.
- O MVP não oferece configuração de fuso por usuário.

---

## 7. Comportamento técnico das funcionalidades

### 7.1 Notas e prioridade

- A prioridade é um enum fixo com três valores.
- O valor é persistido como string e convertido no mapeamento.
- A ordenação não depende da ordem alfabética da string; é feita por expressão
  explícita que mapeia `Alta`, `Media` e `Baixa`.
- Título e prioridade são obrigatórios; a descrição é opcional.
- A nota pode ter zero ou mais categorias, sem repetição.

### 7.2 Categorias

- O título é normalizado no domínio antes de salvar e comparar.
- A duplicidade é tratada na Aplicação e no banco.
- A exclusão é bloqueada quando existir qualquer nota vinculada, ativa ou na lixeira.
- A contagem exibida na listagem segue a proposta de produto de contar apenas notas
  ativas. A decisão definitiva sobre incluir ou não a lixeira continua na questão 6
  do planejamento e pode ser revista sem alterar as demais regras.

### 7.3 Lixeira

```text
Ativa   --Excluir-->            Lixeira
Lixeira --Restaurar-->          Ativa
Lixeira --ExcluirDefinitivamente--> Removida
Ativa   --ExcluirDefinitivamente--> Recusado
```

- Notas na lixeira não podem ser editadas.
- A restauração preserva os vínculos com categorias.
- A exclusão definitiva é irreversível e exige confirmação em view própria.

### 7.4 Filtros e listagem

- `GET /notas` aceita `categoriaId` e `prioridade` na query string.
- Os filtros são combináveis.
- Valores inválidos são tratados com mensagem amigável, sem erro 500.
- A listagem padrão exclui notas na lixeira.
- O estado vazio oferece link para criação de nota.

### 7.5 Formulários e Post/Redirect/Get

- Todo POST bem-sucedido redireciona para uma rota GET.
- Mensagens de sucesso e erro usam `TempData`.
- Erros de validação usam `ModelState` e retornam a mesma view com status 200.
- Todo formulário inclui token antiforgery.
- ViewModels limitam os campos aceitos, evitando overposting.

### 7.6 Autenticação e multiusuário

- Não há autenticação no MVP.
- Não existe `ProprietarioId` nas tabelas.
- A ausência de isolamento por usuário é uma limitação consciente do MVP.
- A evolução para multiusuário exige adicionar proprietário às entidades, filtrar
  todas as consultas e migrar os dados existentes.

---

## 8. Tratamento de erros e segurança

### 8.1 Validação

- Data Annotations nos ViewModels para campos obrigatórios, tamanhos e formatos.
- Regras de domínio para invariantes que não dependem da interface.
- Validação client-side apenas como complemento; o servidor sempre revalida.
- Mensagens de validação em português, por campo e no resumo do formulário.

### 8.2 Erros esperados

| Situação                            | Tratamento                                                        |
| ----------------------------------- | ----------------------------------------------------------------- |
| Entrada inválida                    | `ModelState` + retorno da view com status 200 e dados preservados |
| Recurso inexistente ou nota na lixeira | Página 404 amigável                                            |
| Conflito de categoria               | Mensagem no formulário ou alerta na listagem                      |
| Categoria com notas ao excluir      | Mensagem explicativa com a quantidade de notas                    |
| Exclusão definitiva de nota ativa   | Recusa com mensagem de conflito                                   |
| Erro inesperado                     | Log + página `/erro` com status 500, sem stack trace              |

- Não há API pública, portanto não há contrato `ProblemDetails` no MVP.
- Exceções esperadas da Aplicação são convertidas em mensagens de interface.
- Recursos inexistentes são tratados por status code pages, que reexecutam
  `/erro/{statusCode}`; o 404 usa a página amigável e os demais erros usam a
  página genérica.
- Um middleware registra erros inesperados com método, caminho e exceção em
  português, sem corpo de requisição ou dados sensíveis.
- Exceções inesperadas não expõem detalhes internos ao usuário.

### 8.3 Segurança

- Antiforgery em todas as ações POST.
- Redirecionamento HTTPS e HSTS em produção.
- Nenhum segredo no repositório; uso de variáveis de ambiente ou User Secrets.
- ViewModels evitam mass assignment e overposting.
- Razor codifica a saída por padrão; conteúdo do usuário não usa `Html.Raw`.
- Logs não registram dados sensíveis nem corpos completos de requisição.
- Não há estado de formulário mantido em sessão; formulários inválidos são
  re-renderizados na mesma requisição.

### 8.4 Logs

- `ILogger` com mensagens estruturadas em português.
- Erros inesperados registram contexto suficiente para diagnóstico.
- Não registrar senhas, connection strings ou conteúdo integral de notas.

---

## 9. Testes

### 9.1 Estratégia

| Tipo                | Escopo                                                                 | Ferramentas                                      |
| ------------------- | ---------------------------------------------------------------------- | ------------------------------------------------ |
| Unitário de domínio | Invariantes de `Nota` e `Categoria`, normalização e transições          | MSTest                                            |
| Unitário de aplicação | Casos de uso com repositórios fake e relógio controlado               | MSTest                                            |
| Integração          | Rotas, formulários, validação, redirects, antiforgery e views          | MSTest + `WebApplicationFactory` + Testcontainers |
| Navegador/E2E       | Fora do MVP                                                            | —                                                |

- Testes de integração usam uma instância de SQL Server isolada via Testcontainers.
  O GitHub Actions em `ubuntu-latest` disponibiliza Docker para executar a suíte.
- Cada teste de integração prepara e limpa seu próprio estado.
- Não há meta numérica de cobertura no MVP; os fluxos críticos devem estar cobertos.

### 9.2 O que deve ser testado

- Criação, edição, exclusão lógica, restauração e exclusão definitiva de notas.
- Filtros por categoria e prioridade, incluindo combinação.
- Ordenação por prioridade e data de criação.
- Unicidade de categoria, incluindo diferença de maiúsculas/minúsculas.
- Bloqueio de exclusão de categoria com notas ativas e na lixeira.
- Validação de campos obrigatórios e limites de tamanho.
- Redirects após POST e mensagens de feedback.
- Páginas 404 amigáveis e página `/erro` genérica, sem detalhes internos.
- Registro estruturado de erros inesperados.
- Cards Material Design 3, ações compactas com ícones Material Symbols locais, revelação sob demanda,
  alternância de tema claro/escuro, acessibilidade básica e datas no fuso configurado.
- Overposting, antiforgery em todas as actions POST e preservação de formulários inválidos.

### 9.3 Convenções de teste

- Projetos `NoteKeeper.TestesUnitarios` e `NoteKeeper.TestesIntegracao`.
- Classes `NotaTestes`, `CriarNotaServicoTestes`, `NotasControllerTestes`.
- Métodos no padrão `Acao_Cenario_ResultadoEsperado`
  (`CriarNota_ComTituloVazio_DeveLancarExcecao`).
- Estrutura Organizar / Agir / Verificar, com comentários em português quando usados.
- Nomes de testes não recebem acentos, pois são identificadores.

---

## 10. Convenções de código e nomenclatura

Esta seção é normativa: todo código autoral deve segui-la. O objetivo é manter o
projeto legível para um time brasileiro, sem misturar idiomas nem criar nomes
inconsistentes.

### 10.1 Princípios gerais

- **Idioma:** nomes de tipos, membros, variáveis, parâmetros, namespaces, pastas,
  mensagens, testes, comentários e documentação em português do Brasil.
- **Exceções técnicas:** nomes exigidos ou consagrados pelo framework e pela
  plataforma permanecem em inglês, por exemplo `Controller`, `DbContext`,
  `ViewModel`, `Program`, `Index`, `Async`, `Id`, `Guid`, `HTTP`, `GET`, `POST`,
  `PRG` e `CSRF`.
- **Acentuação:** identificadores não recebem acentos nem cedilha (`Descricao`,
  `Media`, `ExcluidaEm`, `Configuracao`, `Migracoes`). Textos de interface,
  mensagens, comentários e documentação podem e devem usar acentuação correta.
- **Clareza:** nomes descritivos e específicos; evitar abreviações obscuras e
  sinônimos diferentes para o mesmo conceito.
- **Consistência:** o mesmo conceito recebe o mesmo nome no domínio, banco,
  controllers, views e mensagens.

**Exemplos:**

| Evitar                     | Preferir                   |
| -------------------------- | -------------------------- |
| `Note`, `Category`         | `Nota`, `Categoria`        |
| `DeletedAt`, `CreatedAt`   | `ExcluidaEm`, `CriadaEm`   |
| `High`, `Medium`, `Low`    | `Alta`, `Media`, `Baixa`   |
| `noteId`, `categoryId`     | `notaId`, `categoriaId`    |
| `GetNotes`, `CreateNote`   | `ListarNotas`, `CriarNota` |
| `TrashController`          | `LixeiraController`        |

### 10.2 Convenções de C# / .NET

As regras abaixo seguem as convenções oficiais do C#/.NET (`PascalCase`,
`camelCase`, prefixo `I` para interfaces e sufixo `Async` para métodos assíncronos),
aplicadas a nomes em português.

| Elemento                         | Convenção                         | Exemplo                          |
| -------------------------------- | --------------------------------- | -------------------------------- |
| Classes, records, enums          | `PascalCase`                      | `Nota`, `PrioridadeNota`         |
| Interfaces                       | `I` + `PascalCase`                | `INotaRepositorio`               |
| Métodos e propriedades           | `PascalCase`                      | `MoverParaLixeira`, `CriadaEm`   |
| Parâmetros e variáveis locais    | `camelCase`                       | `notaId`, `agoraUtc`             |
| Campos privados                  | `_camelCase`                      | `_notaRepositorio`               |
| Constantes                       | `PascalCase`                      | `TamanhoMaximoTitulo`            |
| Métodos assíncronos              | sufixo `Async`                    | `SalvarAlteracoesAsync`          |
| Namespaces                       | `PascalCase`, seguindo as pastas  | `NoteKeeper.Dominio.Entidades`   |
| Arquivos                         | nome do tipo principal            | `Nota.cs`, `NotaConfiguracao.cs` |

- Habilitar `Nullable` e usar `string?` para valores opcionais.
- Usar `sealed` por padrão em classes que não foram projetadas para herança.
- Preferir namespaces com escopo de arquivo e `using` ordenados (System primeiro).
- Usar `var` apenas quando o tipo for evidente pelo lado direito da atribuição.
- Entidades de domínio são classes com estado controlado; DTOs e ViewModels podem
  ser `record` ou classes imutáveis, conforme a necessidade de model binding.
- Não usar `this.` para acessar membros, exceto quando necessário para desambiguação.
- Um tipo público por arquivo, com o arquivo nomeado igual ao tipo.

**Exemplo ilustrativo (sem implementação):**

```csharp
namespace NoteKeeper.Dominio.Entidades;

/// <summary>
/// Representa uma anotação criada pelo usuário.
/// </summary>
public sealed class Nota
{
    // Construtor privado exigido pelo EF Core.
    private Nota()
    {
    }

    public Guid Id { get; private set; }
    public string Titulo { get; private set; } = string.Empty;
    public string? Descricao { get; private set; }
    public PrioridadeNota Prioridade { get; private set; }
    public DateTime CriadaEm { get; private set; }
    public DateTime AtualizadaEm { get; private set; }
    public DateTime? ExcluidaEm { get; private set; }

    // Indica se a nota está na lixeira.
    public bool EstaNaLixeira => ExcluidaEm.HasValue;
}
```

### 10.3 Banco de dados

- Tabelas e colunas em `PascalCase` e português: `Notas`, `Categorias`,
  `NotaCategoria`, `TituloNormalizado`, `ExcluidaEm`.
- Chaves estrangeiras no padrão `<Entidade>Id`: `NotaId`, `CategoriaId`.
- `DbSet`s plurais em português: `Notas`, `Categorias`.
- Configurações nomeadas `<Entidade>Configuracao`: `NotaConfiguracao`,
  `CategoriaConfiguracao`, `NotaCategoriaConfiguracao`.
- Migrações com nomes descritivos em português: `CriacaoInicial`,
  `AdicionarIndiceDePrioridade`.
- Scripts SQL e seeds com comentários em português.

### 10.4 Web / MVC / Views

- Controllers: `NotasController`, `CategoriasController`, `LixeiraController`,
  `InicioController`.
- Actions específicas em português: `Detalhes`, `Criar`, `Editar`, `Excluir`,
  `ExcluirConfirmado`, `Restaurar`, `ExcluirDefinitivamente`,
  `ExcluirDefinitivamenteConfirmado`.
- `Index` é mantido como action de listagem por convenção do ASP.NET Core MVC.
- Views com o nome da action (`Index.cshtml`, `Criar.cshtml`, `Editar.cshtml`,
  `Detalhes.cshtml`, `Excluir.cshtml`, `ExcluirDefinitivamente.cshtml`) e pastas
  com o nome do controller (`Views/Notas`, `Views/Categorias`, `Views/Lixeira`).
- ViewModels com sufixo técnico `ViewModel` e nome em português:
  `NotaFormularioViewModel`, `NotaListaViewModel`, `CategoriaFormularioViewModel`.
- Data Annotations com mensagens em português:
  `[Required(ErrorMessage = "Informe o título.")]`.
- Rotas em português, minúsculas e com hífens quando necessário
  (`/notas`, `/categorias`, `/lixeira`, `/excluir-definitivamente`).
- Classes CSS próprias em `kebab-case` e português (`.nota-prioridade-alta`);
  classes do Bootstrap permanecem em inglês.
- Nomes de campos gerados pelo model binding seguem o ViewModel (`Titulo`,
  `Descricao`, `Prioridade`, `CategoriasSelecionadas`).
- Formulários usam tag helpers, antiforgery e PRG.
- Notas ativas e lixeira usam cards do Material Design 3 inspirados no Google
  Keep; categorias permanecem em tabela contida em contêiner rolável.
- Na listagem de notas, categoria e prioridade são filtradas por links na
  sidebar, separados de Notas/Lixeira; as categorias são ordenadas por
  quantidade de notas ativas e as prioridades usam chips coloridos. Cada lista
  preserva o filtro da outra e "Limpar filtros" remove ambos.
- Ícones usam Material Symbols local e não há CDN. Ações compactas de cards e
  tabelas exibem apenas o ícone, com `title` e `aria-label`; ações primárias
  mantêm ícone e rótulo textual.
- As ações dos cards são reveladas no hover (desktop), `:focus-within` (teclado)
  e toque/seleção (mobile), sem deslocar o layout; `site.js` fecha a seleção ao
  tocar fora ou pressionar `Escape`.
- O tema é controlado por `data-bs-theme` no `<html>`, aplicado por um script
  síncrono no `<head>` que lê `localStorage` e, sem preferência salva, usa
  `prefers-color-scheme`. O controle no topo é revelado por `site.js` e mantém
  `aria-label`/`aria-pressed` sincronizados com o tema ativo.
- Os tokens `--md-sys-*` de cor, tipografia, forma, elevação, estado e movimento
  ficam em `design-system.css` e são mapeados para `--bs-*`. Os dois temas usam a
  mesma paleta fria (azul/teal), em variantes clara e escura, preservando a
  identidade Material 3 e a distinção das prioridades com contraste equivalente.
- Contrastes medidos (claro/escuro): texto do corpo 16,32:1/14,47:1; texto
  secundário 8,98:1/10,89:1; `on-primary` sobre `primary` 6,45:1/7,70:1;
  contornos 4,27:1/5,91:1; foco 6,15:1/10,86:1; chips de prioridade
  10,48–13,24:1/7,72–8,62:1. Todos acima do mínimo adotado (4,5:1 para texto e
  3:1 para foco/controles).
- O layout oferece link de salto, `main` focável, `aria-current`, mensagens de
  feedback anunciadas e erros de formulário associados por `aria-describedby`.
- Datas são exibidas por `IConversorDataHora`, nunca por `ToString` direto do UTC.

### 10.5 Testes

- Projetos: `NoteKeeper.TestesUnitarios` e `NoteKeeper.TestesIntegracao`.
- Classes de teste: `NotaTestes`, `CriarNotaServicoTestes`,
  `NotasControllerTestes`.
- Métodos no padrão `Acao_Cenario_ResultadoEsperado`, por exemplo:
  `CriarNota_ComTituloVazio_DeveLancarExcecao`.
- Estrutura Organizar / Agir / Verificar. Se forem usados comentários, escrevê-los
  em português (`// Organizar`, `// Agir`, `// Verificar`).
- Dados e nomes de cenários em português: `"Revisar proposta"`, `"Trabalho"`.
- Nomes de testes não recebem acentos, pois são identificadores.

### 10.6 Comentários e documentação

- Comentários explicam **por que** algo existe, decisões e armadilhas; não repetem
  o que o código já diz.
- APIs públicas de Domínio e Aplicação usam XML documentation (`/// <summary>`) em
  português.
- Comentários inline, `TODO` e `FIXME` em português:
  `// TODO: validar duplicidade antes de salvar.`
- Mensagens de log em português, com logging estruturado e sem dados sensíveis.
- Mensagens de validação, erros e textos de interface em português.
- README, documentação e mensagens de commit em português. Para commits, usar
  Conventional Commits com a descrição em português:
  `feat: adicionar filtro por prioridade`.
- Evitar comentários obsoletos; ao alterar o código, atualizar o comentário ou removê-lo.

---

## 11. Questões técnicas em aberto

| #  | Questão                                      | Impacto                                                                 | Opções / próximos passos                                      |
| -- | -------------------------------------------- | ----------------------------------------------------------------------- | ------------------------------------------------------------- |
| 1  | Banco dos testes de integração               | Isolamento e velocidade da suíte                                        | **Decidido na Fase 0:** Testcontainers com SQL Server          |
| 2  | Suporte a Testcontainers no CI               | Execução dos testes de integração no pipeline                           | **Decidido na Fase 0:** Docker disponível no `ubuntu-latest`   |
| 3  | Concorrência otimista                        | Duas edições simultâneas podem sobrescrever dados                       | Adicionar `rowversion` e tratar conflito em versão futura     |
| 4  | Unicidade de categoria e acentos             | "Musica" e "Música" podem coexistir hoje                                | Definir collation ou normalização sem acentos                 |
| 5  | Observabilidade                               | Diagnóstico em produção                                                 | Health checks, métricas e APM além do `ILogger`               |
| 6  | Pipeline de deploy e secrets                 | Publicação segura e reproduzível                                        | Definir CI/CD, ambientes e cofre de segredos                  |
| 7  | Matriz de navegadores suportados             | Compatibilidade de layout, CSS e JavaScript                             | Definir navegadores mínimos e testes de compatibilidade       |
| 8  | Atualização do Bootstrap local               | Segurança e manutenção dos assets                                       | Definir processo de atualização e versionamento               |

> Multiusuário, paginação e busca textual são questões de produto e estão na seção 9
> do [planejamento de produto](prd.md).

---

## 12. Roadmap de implementação

Este roadmap define a sequência única de implementação do MVP. Ele é a referência
de fases para os dois documentos: o
[roadmap de entrega](prd.md#10-roadmap-de-entrega) usa os mesmos
números e nomes, com foco no resultado para o usuário. As fases não têm prazo; cada
uma entrega uma fatia verificável e mantém build e testes verdes.

### 12.1 Princípios de sequenciamento

- Implementar em fatias verticais: domínio → aplicação → infraestrutura → Web → testes.
- Iniciar uma fase apenas quando os critérios de saída da anterior forem atendidos.
- Toda alteração de modelo gera uma migração incremental na mesma fase.
- Escrever os testes na fase que entrega o comportamento; não deixar para o final.
- Não incluir funcionalidades fora do MVP no caminho de implementação.
- Decisões de produto em aberto usam a proposta documentada e ficam sinalizadas para
  revisão, sem bloquear a fase.
- Questões técnicas que afetam a fase devem ser resolvidas ou explicitamente aceitas
  antes de avançar; a lista está na seção 11.
- Mudanças alinhadas a uma fase usam `fase-N-<tema>`; incrementos de uma fase
  concluída reutilizam o número dessa fase e mudanças fora da sequência usam nome
  descritivo. Números de fases futuras não são reutilizados por incrementos.

### 12.2 Visão geral das fases

| Fase | Nome                    | Foco                                                              | Depende de | Histórias          | Status    | Registro |
| ---- | ----------------------- | ----------------------------------------------------------------- | ---------- | ------------------ | --------- | -------- |
| 0    | Fundação                | Solução, projetos, tooling, SQL Server local e build/CI mínimo    | —          | —                  | Concluída | Implementada antes do fluxo OpenSpec |
| 1    | Domínio e persistência  | Entidades, invariantes, EF Core, migração, seed e repositórios    | 0          | —                  | Concluída | Implementada antes do fluxo OpenSpec |
| 2    | Categorias              | CRUD de categorias, unicidade e bloqueio de exclusão              | 1          | US-05              | Concluída | `2026-12-01-fase-2-categorias` |
| 3    | Notas                   | Criação, listagem, detalhe, edição, filtros e ordenação           | 2          | US-01, US-02, US-03 | Concluída | `2026-12-03-fase-3-notas` |
| 4    | Lixeira                 | Exclusão lógica, listagem, restauração e exclusão definitiva      | 3          | US-04              | Concluída | `2026-12-03-fase-4-lixeira` |
| 5    | Qualidade e experiência | Erros, segurança, acessibilidade e acabamento de interface        | 4          | —                  | Concluída | `2026-12-08-fase-5-qualidade-experiencia` |
| 5.1  | Tema claro/escuro (incremento) | Alternância de tema, contraste e identidade visual         | 5          | —                  | Concluída | `2026-12-08-fase-5-tema-claro-escuro` |
| 5.2  | Navegação lateral e filtros (incremento) | Barra lateral, offcanvas e filtros de notas contextuais | 5          | —                  | Concluída | `2026-12-08-fase-5-sidebar-navegacao-filtros` |
| 5.3  | Design Material 3 (incremento) | Tokens MD3, Roboto/Material Symbols locais e componentes MD3 | 5 | — | Concluída | `2026-12-08-fase-5-material-design-3` |
| 6    | Operação e entrega      | Suíte completa, CI, deploy, documentação e prontidão de entrega   | 5          | —                  | Pendente  | — |

### 12.3 Marcos e rastreabilidade

| Marco | Fase | Resultado                                                              | Status    |
| ----- | ---- | ---------------------------------------------------------------------- | --------- |
| M0    | 0    | Solução compilando e SQL Server local operacional                      | Concluído |
| M1    | 1    | Domínio e persistência testados, com migração inicial                  | Concluído |
| M2    | 2    | Categorias navegáveis e protegidas por regras                          | Concluído |
| M3    | 3    | Notas criadas, listadas, editadas e filtradas                          | Concluído |
| M4    | 4    | Lixeira completa, com restauração e exclusão definitiva                | Concluído |
| M5    | 5    | MVP funcional com erros, segurança, experiência e tema tratados        | Concluído |
| M6    | 6    | Critérios técnicos da seção 13 atendidos e entrega documentada         | Pendente  |

#### Histórico de changes arquivadas

| Change | Fase | Observação |
| ------ | ---- | ---------- |
| `2026-12-01-fase-2-categorias` | 2 | CRUD de categorias. |
| `2026-12-03-fase-3-notas` | 3 | Ciclo de vida de notas ativas, filtros e ordenação. |
| `2026-12-03-fase-4-lixeira` | 4 | Exclusão lógica, restauração e exclusão definitiva. |
| `2026-12-08-fase-5-qualidade-experiencia` | 5 | Erros, acessibilidade, cards, ícones e datas. |
| `2026-12-08-fase-5-tema-claro-escuro` | 5.1 | Incremento de tema da Fase 5. |
| `2026-12-08-fase-5-sidebar-navegacao-filtros` | 5.2 | Barra lateral de navegação, offcanvas e filtros contextuais de notas. |
| `2026-12-08-fase-5-material-design-3` | 5.3 | Design Material 3, paleta fria, categorias e prioridades na sidebar. |

### 12.4 Fase 0 — Fundação

**Objetivo:** criar o esqueleto da solução e o ambiente local reproduzível.

**Entregáveis:**

- Solução com os quatro projetos de produção e os dois projetos de teste da seção 4.3.
- Referências entre projetos respeitando a regra de dependência.
- `.editorconfig`, `.gitignore` e manifesto local com `dotnet-ef`.
- `docker compose` com SQL Server, volume persistente e senha via variável de ambiente.
- Connection string de desenvolvimento e configuração de HTTPS local.
- Pipeline mínimo de build e testes.
- README inicial com pré-requisitos e comandos de execução.
- Decisão registrada para o banco dos testes de integração (Testcontainers).

**Critérios de saída:**

- [ ] A solução compila sem erros.
- [ ] A aplicação inicia e responde em uma rota técnica inicial (health check ou página provisória).
- [ ] O container do SQL Server inicia e aceita conexão.
- [ ] `dotnet ef` executa a partir do manifesto local.
- [ ] O pipeline mínimo executa build e testes.
- [ ] Nenhuma funcionalidade de negócio foi implementada ainda.

### 12.5 Fase 1 — Domínio e persistência

**Objetivo:** implementar as regras de domínio e materializá-las em SQL Server.

**Entregáveis:**

- `Nota`, `Categoria`, `PrioridadeNota` e exceções de domínio.
- Normalização de título de categoria e validações de tamanho.
- Transições de estado da nota: mover para a lixeira e restaurar.
- Associação de categorias sem duplicidade.
- `NoteKeeperDbContext`, configurações de entidades e `DbSet`s.
- Índices, chaves estrangeiras e regras de cascade/restrict da seção 6.
- Interfaces de repositório e unidade de trabalho na Aplicação; implementações na
  Infraestrutura.
- Consultas explícitas para notas ativas e notas na lixeira.
- Migração `CriacaoInicial` e seed de desenvolvimento.
- Testes unitários de domínio e testes de integração de persistência.

**Critérios de saída:**

- [ ] Título, descrição e prioridade respeitam as regras da seção 4 do planejamento.
- [ ] Título de categoria é normalizado e comparado sem diferenciar maiúsculas/minúsculas.
- [ ] Nota aceita zero ou mais categorias, sem repetição.
- [ ] Transições de lixeira e restauração estão cobertas por testes.
- [ ] O projeto de Domínio não referencia EF Core, ASP.NET Core ou Infraestrutura.
- [ ] A migração aplica o esquema em um banco limpo.
- [ ] O índice único de `TituloNormalizado` existe e é exercitado.
- [ ] As FKs usam cascade para `NotaCategoria.NotaId` e restrict para `CategoriaId`.
- [ ] O seed cria categorias e notas de exemplo apenas em desenvolvimento.
- [ ] Consultas de leitura usam `AsNoTracking` e as de ativas/lixeira são explícitas.

### 12.6 Fase 2 — Categorias

**Objetivo:** entregar a primeira fatia vertical completa, com CRUD de categorias.

**Entregáveis:**

- Serviço de aplicação, DTOs e validações de categoria.
- `CategoriasController`, ViewModels e views `Index`, `Criar`, `Editar` e `Excluir`.
- Página de confirmação de exclusão, com bloqueio e quantidade de notas quando houver vínculos.
- Layout base e navegação de categorias.
- Unicidade case-insensitive na Aplicação e no banco.
- Bloqueio de exclusão com notas vinculadas.
- Mensagens de sucesso, erro e conflito.
- Testes unitários e de integração da fatia.

**Critérios de saída:**

- [ ] É possível criar, listar, renomear e excluir categoria vazia.
- [ ] Título duplicado exibe mensagem e não cria outra categoria.
- [ ] Categoria com notas não pode ser excluída.
- [ ] Categoria inexistente retorna 404.
- [ ] Formulários usam antiforgery e seguem Post/Redirect/Get.
- [ ] A navegação entre categorias funciona em desktop e mobile.
- [ ] Testes da fatia de categorias passam.

### 12.7 Fase 3 — Notas

**Objetivo:** completar o ciclo de vida das notas ativas e a consulta refinada.

**Entregáveis:**

- Serviços de aplicação para criar, listar, detalhar e editar notas.
- `NotasController`, ViewModels e views `Index`, `Criar`, `Detalhes` e `Editar`.
- Formulário com título, descrição, prioridade e checkboxes de categorias.
- Listagem apenas de notas ativas, com ordenação padrão.
- Filtros por `categoriaId` e `prioridade`, combináveis, com preservação na tela.
- Tratamento de parâmetros inválidos e estado vazio.
- Contagem de notas por categoria na listagem de categorias.
- Testes de criação, edição, filtros e ordenação.

**Critérios de saída:**

- [ ] É possível criar nota sem categoria e com várias categorias.
- [ ] Título, prioridade e categorias inválidas exibem erro e não salvam.
- [ ] A listagem mostra apenas notas ativas, na ordem padrão.
- [ ] O detalhe exibe título, descrição, prioridade, categorias e datas.
- [ ] `POST /notas/{id}/editar` atualiza a nota e `AtualizadaEm`.
- [ ] Nota inexistente ou na lixeira retorna 404 na edição.
- [ ] Filtros por categoria, por prioridade e combinados funcionam.
- [ ] A ordenação não depende da ordem alfabética da prioridade persistida.
- [ ] Filtros inválidos não geram erro 500.
- [ ] A contagem de notas segue a proposta de contar apenas ativas, sinalizada para
      a decisão de produto em aberto.
- [ ] Testes da fatia de notas passam.

### 12.8 Fase 4 — Lixeira

**Objetivo:** entregar exclusão segura com restauração e exclusão definitiva.

**Entregáveis:**

- Ação de mover nota ativa para a lixeira.
- `LixeiraController` e view de listagem com data de exclusão.
- Restauração de nota com preservação de categorias.
- Exclusão definitiva apenas para notas na lixeira.
- Confirmação nas ações destrutivas.
- Teste específico de que a exclusão de categoria considera notas na lixeira.
- Testes de todos os fluxos da lixeira.

**Critérios de saída:**

- [ ] Excluir nota ativa a remove da listagem padrão.
- [ ] A lixeira lista apenas notas com `ExcluidaEm` preenchido.
- [ ] Restaurar limpa `ExcluidaEm`, atualiza `AtualizadaEm` e preserva categorias.
- [ ] Excluir definitivamente remove a nota e seus vínculos.
- [ ] Excluir definitivamente uma nota ativa é recusado.
- [ ] Categoria com nota na lixeira continua bloqueada para exclusão.
- [ ] Testes da lixeira passam.

### 12.9 Fase 5 — Qualidade e experiência

**Objetivo:** tratar erros, segurança e acabamento antes da validação final.

**Entregáveis:**

- Página `/erro` com status 500, sem stack trace.
- Página 404 amigável e mapeamento de recurso inexistente.
- Tratamento consistente de erros esperados da Aplicação.
- Logging estruturado de erros inesperados.
- Auditoria de antiforgery, PRG e overposting em todos os formulários.
- Ajustes de responsividade, acessibilidade, datas, badges e estados vazios.
- Cards estilo post-it para notas e lixeira e ícones de ação com Bootstrap Icons local.
- Verificação de consultas: `AsNoTracking`, índices e ausência de N+1 evidente.
- Testes de erro, 404, antiforgery, overposting e acessibilidade.

**Critérios de saída:**

- [ ] Erros inesperados exibem página genérica e são registrados em log.
- [ ] Recursos inexistentes retornam 404 com navegação de volta.
- [ ] Todas as ações POST usam antiforgery e redirecionam após sucesso.
- [ ] Formulários inválidos preservam os dados e exibem erros por campo.
- [ ] O layout é utilizável em desktop e mobile.
- [ ] Notas e lixeira usam cards post-it, categorias permanece em tabela rolável, os ícones são locais e as ações compactas são reveladas sob demanda.
- [ ] A interface alterna entre tema claro e escuro, respeita a preferência inicial/salva e mantém contraste nos dois temas.
- [ ] Datas são exibidas no fuso configurado.
- [ ] Labels, foco e mensagens atendem ao básico de acessibilidade.
- [ ] Nenhum conteúdo do usuário é renderizado com `Html.Raw`.
- [ ] Testes de robustez passam.

#### Incremento 5.1 — Tema claro/escuro (concluído)

**Objetivo:** permitir alternar entre os temas claro e escuro, preservando a identidade visual e o contraste.

**Entregáveis:**

- Controle acessível no navbar, com preferência persistente e aderência ao sistema.
- Aplicação do tema antes do conteúdo, sem flash.
- Fallback sem JavaScript via `prefers-color-scheme`.
- Variáveis de tema e contraste nos cards, badges, foco e links.

**Critérios de saída (atendidos):**

- Alternância e persistência funcionam nos dois temas.
- Contraste atende ao mínimo adotado e a identidade post-it é preservada.
- A interface permanece legível sem JavaScript.

**Registro:** change arquivada `2026-12-08-fase-5-tema-claro-escuro` (incremento 5.1 da Fase 5).

#### Incremento 5.2 — Navegação lateral e filtros (concluído)

**Objetivo:** concentrar a navegação em uma barra lateral e levar os filtros de notas para ela, liberando a área principal da listagem.

**Entregáveis:**

- Barra lateral à esquerda com Notas, Categorias e Lixeira, ícones e área ativa.
- Barra superior com marca, acionador do menu e controle de tema, sem duplicar os links.
- Offcanvas em telas pequenas, com botão de fechar, `aria-expanded` sincronizado e retorno de foco.
- Fallback sem JavaScript que mantém a navegação visível e estática.
- Filtros de categoria e prioridade na barra lateral, somente em `GET /notas`.
- Testes de integração da navegação, do offcanvas, dos filtros contextuais e do fallback.

**Critérios de saída (atendidos):**

- A navegação ativa corresponde à área e funciona por teclado em desktop e mobile.
- Os filtros preservam seleção, combinação, limpeza e mensagem de filtro inválido.
- Filtros não aparecem em detalhe, criação, edição ou exclusão de nota.
- Contraste medido no item ativo: 10.28 no tema claro e 7.45 no escuro; texto do corpo: 14.63/10.23; foco: 4.27/5.51 (claro/escuro).

**Registro:** change arquivada `2026-12-08-fase-5-sidebar-navegacao-filtros`.

#### Incremento 5.3 — Design Material 3 (concluído)

**Objetivo:** alinhar toda a interface ao Material Design 3 e aproximar a
experiência visual do Google Keep, sem trocar Bootstrap, Razor ou os fluxos.

**Entregáveis:**

- Tokens MD3 de cor, tipografia, forma, elevação, camadas de estado e movimento
  em `design-system.css`, mapeados para as variáveis do Bootstrap.
- Esquemas claro e escuro completos, com papéis `primary`, `surface`, `outline`,
  `error`, `on-*` e extensões de prioridade; os dois temas usam a paleta fria
  azul/teal em variantes clara e escura.
- Roboto e Material Symbols servidos localmente, com licenças e sem CDN.
- Top app bar, navigation drawer, cards tonais, chips, data table, formulários
  outlined, banners e estados vazios no padrão MD3.
- Categorias e prioridades na sidebar separadas de Notas/Lixeira: categorias
  ordenadas por notas ativas, com contagem; prioridades em chips coloridos, com
  filtro por clique. Selects e botão Filtrar foram removidos.
- Remoção dos Bootstrap Icons e atualização do JS de tema para Material Symbols.
- Testes de integração do sistema visual, tokens, assets locais e iconografia.

**Critérios de saída (atendidos):**

- Todas as telas usam os tokens MD3 e não há paleta paralela por tela.
- Os temas claro e escuro definem o mesmo conjunto de papéis e mantêm a
  estrutura e a disposição.
- Navegação, offcanvas, filtros, foco por teclado e fallback sem JavaScript
  continuam funcionando.
- As categorias aparecem separadas de Notas/Lixeira, ordenadas por notas ativas,
  filtram a listagem por clique e preservam a prioridade selecionada; as
  prioridades usam chips coloridos, filtram por clique e preservam a categoria.
- Contraste medido (claro/escuro): texto do corpo 16,32:1/14,47:1; texto
  secundário 8,98:1/10,89:1; `on-primary` 6,45:1/7,70:1; contornos
  4,27:1/5,91:1; foco 6,15:1/10,86:1; chips 10,48–13,24:1/7,72–8,62:1.

**Registro:** change arquivada `2026-12-08-fase-5-material-design-3`.

### 12.10 Fase 6 — Operação e entrega

**Objetivo:** fechar a qualidade, automatizar a entrega e documentar a operação.

**Entregáveis:**

- Suíte completa de testes unitários e de integração.
- Banco isolado para testes de integração e execução no CI.
- Pipeline de build, testes, análise de vulnerabilidades e publicação.
- Documentação de migrações em produção e gestão de secrets.
- README completo com execução local, testes e deploy.
- Health check básico e revisão de logs.
- Revisão final das questões técnicas em aberto.
- Checklist da seção 13 completamente atendido.

**Critérios de saída:**

- [ ] Todos os critérios de conclusão técnica da seção 13 estão atendidos.
- [ ] O pipeline executa build, testes e análise de vulnerabilidades.
- [ ] Os testes de integração rodam em ambiente limpo e isolado.
- [ ] A aplicação sobe em uma máquina limpa seguindo o README.
- [ ] As migrações de produção estão documentadas e reproduzíveis.
- [ ] Nenhum segredo está versionado.
- [ ] As questões técnicas em aberto estão resolvidas ou explicitamente aceitas.
- [ ] O MVP está pronto para demonstração e entrega.

### 12.11 Definição de pronto por fase

Além dos critérios específicos, toda fase deve atender:

- [ ] Build sem erros.
- [ ] Testes novos e existentes passando.
- [ ] Migração criada e aplicável quando houver alteração de modelo.
- [ ] Fluxo verificado manualmente na interface quando houver tela.
- [ ] Nenhuma violação da regra de dependência entre camadas.
- [ ] Código, comentários, mensagens e testes conforme a seção 10.
- [ ] Documentação atualizada quando a decisão ou o comportamento mudar.
- [ ] Nenhuma funcionalidade fora do escopo do MVP adicionada antecipadamente.

### 12.12 Pontos de atenção no sequenciamento

- O bloqueio de exclusão de categoria depende de notas; na fase 2, testar com dados
  de seed ou repositórios fake e consolidar o fluxo completo na fase 3.
- A lixeira depende das notas ativas; não antecipar restauração antes da fase 4.
- A decisão sobre contagem de notas por categoria ainda está em aberto; usar a
  proposta de contar apenas ativas e registrar a pendência.
- A estratégia de banco dos testes de integração foi resolvida na fase 0:
  Testcontainers com SQL Server, executados no GitHub Actions.
- Concorrência otimista, acentos na unicidade, observabilidade e deploy permanecem
  em aberto; não bloquear o MVP, mas registrar a aceitação do risco.
- Não implementar autenticação, paginação, busca textual ou anexos durante as fases.

**Evoluções pós-MVP (não numeradas, sem prazo, sem compromisso de sequência):**

- Autenticação e multiusuário.
- Paginação e busca textual.
- Anexos.
- Retenção automática da lixeira.
- Ordenação configurável e contagem de notas incluindo a lixeira.
- Limites de texto e i18n.
- Observabilidade e evoluções de acessibilidade.

Esses itens são um backlog de produto, não fases do roadmap, e não alteram a
sequência 0–6 nem seus critérios de saída.

---

## 13. Critérios de conclusão técnica

O MVP é considerado tecnicamente concluído quando:

- [ ] A solução compila sem erros e com as referências de projeto corretas.
- [ ] O Domínio não referencia EF Core, ASP.NET Core ou Infraestrutura.
- [ ] Nenhum controller acessa `DbContext` diretamente.
- [ ] As migrações aplicam o esquema em um banco SQL Server limpo.
- [ ] O seed de desenvolvimento funciona sem intervenção manual.
- [ ] Testes unitários e de integração dos fluxos críticos passam.
- [ ] Todas as ações POST usam antiforgery e seguem Post/Redirect/Get.
- [ ] A validação server-side cobre campos obrigatórios e limites de tamanho.
- [ ] A lixeira, a restauração e a exclusão definitiva estão cobertas por testes.
- [ ] A unicidade de categoria é garantida na Aplicação e no banco.
- [ ] A categoria com notas não pode ser excluída, inclusive com notas na lixeira.
- [ ] Erros inesperados são registrados e não expõem stack trace ao usuário.
- [ ] Nenhuma credencial ou connection string real está versionada.
- [ ] A aplicação sobe localmente com Docker Compose e o README documenta o processo.
- [ ] O código, os comentários, as mensagens e os testes seguem a seção 10.

---

## 14. Glossário técnico

- **Razor View:** template server-side que gera HTML a partir de um ViewModel.
- **ViewModel:** modelo usado pela view para exibir e validar dados de formulário.
- **DTO:** objeto simples de transporte entre Aplicação e Web, sem comportamento de domínio.
- **PRG (Post/Redirect/Get):** redireciona após POST bem-sucedido para evitar reenvio.
- **ModelState:** coleção de validação do ASP.NET Core usada para exibir erros.
- **TempData:** armazenamento temporário de curta duração usado para mensagens.
- **Antiforgery:** token que protege formulários contra CSRF.
- **Exclusão lógica (soft delete):** marcação de exclusão via `ExcluidaEm`.
- **Exclusão física (hard delete):** remoção definitiva da linha no banco.
- **Unidade de trabalho:** fronteira que agrupa alterações e confirma com `SaveChangesAsync`.
- **AsNoTracking:** consulta de leitura sem rastreamento de alterações pelo EF Core.
- **Code-first:** esquema gerado a partir do modelo e das migrações do EF Core.
- **Seed:** carga inicial de dados de exemplo para desenvolvimento.
- **WebApplicationFactory:** infraestrutura do ASP.NET Core para testes de integração.
- **Testcontainers:** biblioteca que sobe dependências, como SQL Server, em containers nos testes.

---

## 15. Referências

- [Planejamento de produto](prd.md)
- [ASP.NET Core MVC — visão geral](https://learn.microsoft.com/aspnet/core/mvc/overview)
- [EF Core — documentação](https://learn.microsoft.com/ef/core/)
- [Convenções de código C#](https://learn.microsoft.com/dotnet/csharp/fundamentals/coding-style/coding-conventions)
- [Testes de integração no ASP.NET Core](https://learn.microsoft.com/aspnet/core/testing/integration-testing)

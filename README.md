# NoteKeeper

Aplicação web de anotações pessoais com título, descrição, prioridade e categorias.
O MVP é uma aplicação **ASP.NET Core MVC com Razor Views**, renderizada no servidor,
sem API pública e com um único usuário implícito.

> **Status:** Fases 0–5 concluídas, incluindo os incrementos 5.1 (tema
> claro/escuro), 5.2 (navegação lateral e filtros contextuais) e 5.3 (design
> Material 3). A Fase 6 (Operação e entrega) está pendente; veja o
> [roadmap de implementação](docs/tdd.md#12-roadmap-de-implementação) para a
> sequência, o status e a rastreabilidade das changes.
>
> O ciclo de vida das notas está completo, com páginas amigáveis de 404 e erro,
> barra lateral de navegação com offcanvas no mobile, filtros de notas por
> categoria e prioridade na barra lateral, cards do Material Design 3 para notas
> e lixeira, Roboto e Material Symbols locais, tema claro/escuro, datas no fuso
> configurado, acessibilidade básica e auditoria de formulários e consultas.

## Stack

- .NET 10 / ASP.NET Core MVC com Razor Views
- Bootstrap 5 local (sem dependência de CDN)
- Material Design 3 com tokens CSS, Roboto e Material Symbols locais
  (licenças em `src/NoteKeeper.Web/wwwroot/lib/roboto/OFL.txt` e
  `src/NoteKeeper.Web/wwwroot/lib/material-symbols/LICENSE.txt`)
- EF Core 10 + SQL Server
- SQL Server 2022 em container via Docker Compose
- MSTest + `WebApplicationFactory`; Testcontainers para testes de integração
- `dotnet-ef` fixado no manifesto local

## Estrutura

```text
note-keeper-2026/
├── docs/                                  # PRD e decisões técnicas
├── src/
│   ├── NoteKeeper.Dominio/                # Entidades, invariantes e exceções
│   ├── NoteKeeper.Aplicacao/              # Casos de uso, DTOs e contratos de persistência
│   ├── NoteKeeper.Infraestrutura/         # EF Core, repositórios, migrações, seed e relógio
│   └── NoteKeeper.Web/                    # Controllers, ViewModels, views e composition root
├── tests/
│   ├── NoteKeeper.TestesUnitarios/
│   └── NoteKeeper.TestesIntegracao/
├── dotnet-tools.json                      # Manifesto local (dotnet-ef)
├── compose.yaml                           # SQL Server local
├── Directory.Build.props                  # Propriedades compartilhadas
├── Directory.Packages.props               # Versões centrais de pacotes
├── global.json                            # SDK fixado
└── NoteKeeper.slnx
```

## Pré-requisitos

- .NET SDK 10.0.114 ou superior na mesma faixa (`global.json`)
- Docker com Docker Compose
- `openssl` (apenas para gerar a senha local do banco)

## Configuração local

### 1. Banco de dados

Copie o arquivo de exemplo e defina a senha do usuário `sa`:

```bash
cp .env.example .env
echo "Aa1!$(openssl rand -hex 20)"
```

Preencha `MSSQL_SA_PASSWORD` no `.env` com a senha gerada. A senha precisa ter no
mínimo 8 caracteres e combinar ao menos três destes conjuntos: maiúsculas,
minúsculas, dígitos e símbolos.

O arquivo `.env` não é versionado. O container expõe a porta `1433` em
`127.0.0.1`.

Suba o container e aguarde o healthcheck:

```bash
docker compose up -d --wait
docker compose ps
```

### 2. Connection string de desenvolvimento

A connection string fica em User Secrets, nunca no repositório. Carregue o `.env`
e registre o valor no projeto Web:

```bash
set -a
. ./.env
set +a

dotnet user-secrets set "ConnectionStrings:DefaultConnection" \
  "Server=localhost,1433;Database=NoteKeeper;User Id=sa;Password=${MSSQL_SA_PASSWORD};TrustServerCertificate=True" \
  --project src/NoteKeeper.Web
```

Alternativamente, defina a variável `ConnectionStrings__DefaultConnection` no
ambiente antes de executar a aplicação.

### 3. Ferramentas e HTTPS

```bash
dotnet tool restore
dotnet dev-certs https --trust
```

Em Linux, o `--trust` pode exigir configuração adicional do navegador; o perfil
HTTPS continua disponível mesmo sem confiança global no certificado.

## Execução

```bash
dotnet run --project src/NoteKeeper.Web
```

Em `Development`, a aplicação aplica as migrações pendentes e executa o seed de
exemplo na inicialização. O seed só cria dados quando o banco ainda não possui
notas nem categorias. Em outros ambientes, as migrações devem ser aplicadas pelo
pipeline de deploy e o seed não é executado.

Perfis do `launchSettings.json`:

- HTTP: `http://localhost:5231`
- HTTPS: `https://localhost:7269`

### Fuso horário

As datas são persistidas em UTC e exibidas no fuso configurado em
`FusoHorario` no `appsettings.json`. O padrão é `America/Sao_Paulo`; um
identificador inválido gera aviso no log e a aplicação usa UTC como fallback.

Rotas disponíveis:

- `GET /` — redireciona para `/notas`
- `GET /notas` — lista de notas ativas com filtros por categoria e prioridade
- `GET /notas/nova` — formulário de criação de nota
- `POST /notas/nova` — cria uma nota
- `GET /notas/{id}` — detalhe de uma nota ativa
- `GET /notas/{id}/editar` — formulário de edição de nota
- `POST /notas/{id}/editar` — atualiza uma nota ativa
- `GET /notas/{id}/excluir` — confirmação de envio da nota para a lixeira
- `POST /notas/{id}/excluir` — move uma nota ativa para a lixeira
- `GET /lixeira` — lista de notas na lixeira com data de exclusão
- `POST /lixeira/{id}/restaurar` — restaura uma nota da lixeira
- `GET /lixeira/{id}/excluir-definitivamente` — confirmação de exclusão definitiva
- `POST /lixeira/{id}/excluir-definitivamente` — exclui uma nota da lixeira em definitivo
- `GET /categorias` — lista de categorias com a contagem de notas ativas
- `GET /categorias/nova` — formulário de criação de categoria
- `POST /categorias/nova` — cria uma categoria
- `GET /categorias/{id}/editar` — formulário de edição de categoria
- `POST /categorias/{id}/editar` — renomeia uma categoria
- `GET /categorias/{id}/excluir` — confirmação de exclusão de categoria
- `POST /categorias/{id}/excluir` — exclui uma categoria sem notas vinculadas
- `GET /saude` — health check da aplicação
- `GET /erro` — página genérica de erro (status 500)
- `GET /erro/{statusCode}` — página amigável de 404 e demais erros HTTP

## Experiência e acessibilidade

- Notas ativas e lixeira usam cards do Material Design 3 inspirados no Google
  Keep em todas as larguras; a listagem de categorias permanece em tabela com
  contêiner rolável.
- O sistema visual usa tokens MD3 (`--md-sys-*`) para cores, tipografia, forma,
  elevação, estados e movimento; Roboto e Material Symbols são servidos
  localmente, sem CDN.
- Na listagem de notas, a sidebar separa Categorias de Notas/Lixeira, lista as
  categorias por quantidade de notas ativas e as prioridades em chips coloridos;
  clicar em qualquer filtro atualiza a listagem e "Limpar filtros" remove ambos.
- As ações compactas dos cards e da tabela de categorias usam apenas o ícone
  visível, com `title` e `aria-label` para tooltip e nome acessível; as ações
  primárias mantêm ícone e rótulo textual.
- As ações dos cards aparecem no hover (desktop), no foco por teclado e no
  toque/seleção (mobile), com fechamento ao tocar fora ou pressionar `Escape`.
- A interface alterna entre tema claro e escuro pelo controle no topo; a escolha
  fica salva no navegador e, na primeira visita, segue a preferência do sistema.
- O tema é aplicado no `<head>` antes do conteúdo, sem flash, e as cores usam os
  esquemas MD3 claro e escuro; ambos adotam uma paleta fria (azul/teal). Sem
  JavaScript, a página segue o tema do sistema.
- Cards, chips, foco e links mantêm contraste nos dois temas, preservando a
  identidade Material 3 e a paleta de prioridades.
- O layout oferece link para pular a navegação, `main` focável, navegação com
  `aria-current`, mensagens de feedback anunciadas e foco visível.
- Formulários exibem resumo de validação acima dos campos, erros associados por
  `aria-describedby` e preservam os dados informados.
- Recursos inexistentes exibem uma página 404 amigável; erros inesperados são
  registrados em log estruturado e exibem a página genérica `/erro`.

## Testes

```bash
dotnet test NoteKeeper.slnx
```

Os testes unitários cobrem as invariantes de `Nota` e `Categoria`, a normalização
de título, as transições de lixeira e os casos de uso de categorias, notas e
lixeira. Os testes de integração usam uma instância isolada de SQL Server via
Testcontainers, aplicam a migração em um banco novo e exercitam repositórios,
unidade de trabalho, mapeamento, índices, chaves estrangeiras, seed e as rotas HTTP
de notas, lixeira e categorias (listagem, detalhe, formulários, filtros, ordenação,
exclusão lógica, restauração, exclusão definitiva, confirmação de ações destrutivas,
validação, conflito, 404 amigável, página de erro 500, antiforgery, overposting,
cards Material 3, ícones Material Symbols locais, ações compactas, revelação sob
demanda, alternância de tema, sistema visual MD3, acessibilidade, conversão de
datas, navegação e contagens). O GitHub Actions disponibiliza Docker para a suíte.

É necessário ter Docker em execução para rodar os testes de integração.

## Qualidade de consultas e formulários

- As leituras de listagem usam `AsNoTracking` e `Include` para as categorias,
  mantendo os índices de `ExcluidaEm`, `Prioridade`, `TituloNormalizado` e
  `NotaCategoria.CategoriaId` já criados na migração inicial.
- Todas as actions POST usam `[ValidateAntiForgeryToken]`, e os formulários
  seguem Post/Redirect/Get.
- Os ViewModels usam `[BindNever]` no identificador de rota e aceitam apenas os
  campos previstos, evitando overposting.

## EF Core

O `dotnet-ef` está fixado no manifesto local (`dotnet-tools.json`):

```bash
dotnet tool restore
dotnet ef --version
```

A migração inicial `CriacaoInicial` cria as tabelas `Notas`, `Categorias` e
`NotaCategoria`, com os índices e as chaves estrangeiras definidos nas decisões
técnicas. Em `Development`, ela é aplicada automaticamente na inicialização.

Para gerar uma nova migração após alterar o modelo:

```bash
dotnet ef migrations add NomeDaMigracao \
  --project src/NoteKeeper.Infraestrutura \
  --startup-project src/NoteKeeper.Web \
  --output-dir Persistencia/Migracoes
```

Para aplicar migrações manualmente, defina a connection string no ambiente e
execute:

```bash
dotnet ef database update \
  --project src/NoteKeeper.Infraestrutura \
  --startup-project src/NoteKeeper.Web
```

O projeto de Infraestrutura possui uma `IDesignTimeDbContextFactory`, portanto as
ferramentas do EF Core não executam a inicialização da aplicação Web.

## CI/CD

O workflow `.github/workflows/ci-cd.yml` é o único pipeline do projeto e roda em:

- `push` para `main`;
- `pull_request` para `main`;
- `workflow_dispatch` (execução manual).

Os jobs executam na mesma ordem e com dependência explícita:

1. `build-e-testes` (`ubuntu-latest`): restaura as ferramentas locais, executa
   `dotnet restore`, build em `Release` e os testes, incluindo os de integração
   com Testcontainers (que exigem Docker Linux);
2. `publish` (`windows-latest`, depende de `build-e-testes`): publica a aplicação
   em `app/` e gera o bundle de migração autocontido em
   `efbundle/efbundle.exe`, enviando os artefatos `app` e `ef-migrations`;
3. `deploy` (`windows-latest`, depende de `publish`): executa apenas em `push`
   para `main` ou `workflow_dispatch`. Pull requests executam build e testes,
   mas não publicam.

O workflow usa `concurrency` por ref para não sobrepor execuções do mesmo
branch.

## Publicação em produção

O job `deploy` executa, nesta ordem:

1. baixa os artefatos `app` e `ef-migrations`;
2. autentica no Azure com OIDC (`azure/login@v2`);
3. aplica as migrações pendentes no banco de produção com o bundle
   (`efbundle.exe --connection ...`), usando o secret
   `AZURESQL_CONNECTIONSTRING`;
4. configura os AppSettings do App Service `webapp-notekeeper-backend`
   (`rg-notekeeper-backend`, slot `Production`):
   `ConnectionStrings__DefaultConnection`, `ASPNETCORE_ENVIRONMENT=Production`
   e `FusoHorario=America/Sao_Paulo`;
5. publica o pacote em `app/` com `azure/webapps-deploy@v3`.

A connection string vem apenas do secret `AZURESQL_CONNECTIONSTRING`; o valor
não é versionado nem impresso nos logs. O seed de desenvolvimento não roda em
produção.

Pré-requisitos da publicação:

- o firewall do SQL Server `sql-notekeeper-backend-prod` precisa aceitar os
  runners do GitHub;
- a identidade OIDC usada pelo `azure/login@v2` precisa de permissão para
  alterar os AppSettings do App Service;
- o login da connection string precisa de permissão de DDL
  (`db_ddladmin`/`db_owner`) no banco `db-notekeeper-backend-prod`.

Reexecução e rollback:

- reexecutar o workflow é seguro: o bundle aplica apenas migrações pendentes e
  os AppSettings são reescritos com os mesmos valores;
- o EF Core não executa `Down` automaticamente; as migrações devem ser
  compatíveis para trás (padrão expand/contract);
- para rollback, republique o commit anterior com o próprio pipeline ou reverta
  pelo Deployment Center. Reverter o esquema exige script manual e só é
  necessário quando a migração não for compatível para trás.

Com a unificação, os status checks passam a ser `CI/CD / Build e testes`,
`CI/CD / Publish` e `CI/CD / Migrar e publicar em produção`; ajuste a branch
protection se ela exigia o nome antigo `CI / ...`.

## Documentação

- [Planejamento de produto](docs/prd.md)
- [Decisões técnicas](docs/tdd.md)

O código, os comentários e as mensagens seguem as convenções da seção 10 das
decisões técnicas.

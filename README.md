# NoteKeeper

Aplicação web de anotações pessoais com título, descrição, prioridade e categorias.
O MVP é uma aplicação **ASP.NET Core MVC com Razor Views**, renderizada no servidor,
sem API pública e com um único usuário implícito.

> **Status:** Fase 0 (Fundação) concluída. Ainda não há funcionalidades de negócio;
> a página inicial é provisória e as próximas fases adicionam domínio, categorias,
> notas e lixeira.

## Stack

- .NET 10 / ASP.NET Core MVC com Razor Views
- Bootstrap 5 local (sem dependência de CDN)
- EF Core 10 + SQL Server (a partir da Fase 1)
- SQL Server 2022 em container via Docker Compose
- MSTest + `WebApplicationFactory`; Testcontainers para testes de integração
- `dotnet-ef` fixado no manifesto local

## Estrutura

```text
note-keeper-2026/
├── docs/                                  # PRD e decisões técnicas
├── src/
│   ├── NoteKeeper.Dominio/                # Entidades e invariantes (Fase 1)
│   ├── NoteKeeper.Aplicacao/              # Casos de uso e interfaces (Fase 1)
│   ├── NoteKeeper.Infraestrutura/         # EF Core, repositórios e migrações (Fase 1)
│   └── NoteKeeper.Web/                    # Controllers, views e composition root
├── tests/
│   ├── NoteKeeper.TestesUnitarios/
│   └── NoteKeeper.TestesIntegracao/
├── .config/dotnet-tools.json              # Manifesto local (dotnet-ef)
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

Perfis do `launchSettings.json`:

- HTTP: `http://localhost:5231`
- HTTPS: `https://localhost:7269`

Rotas técnicas da fundação:

- `GET /` — página inicial provisória
- `GET /saude` — health check da aplicação
- `GET /erro` — página genérica de erro (status 500)

## Testes

```bash
dotnet test NoteKeeper.slnx
```

Os testes de integração usam `WebApplicationFactory`. A partir da Fase 1, a
persistência será testada com uma instância isolada de SQL Server via
Testcontainers; o GitHub Actions disponibiliza Docker para a suíte.

## EF Core

O `dotnet-ef` está fixado no manifesto local (`.config/dotnet-tools.json`):

```bash
dotnet tool restore
dotnet ef --version
```

Migrações e seed serão adicionados na Fase 1.

## Integração contínua

O workflow `.github/workflows/ci.yml` executa, em push e pull request para `main`:

1. restauração das ferramentas locais;
2. `dotnet restore`;
3. build em `Release`;
4. testes.

## Documentação

- [Planejamento de produto](docs/prd.md)
- [Decisões técnicas](docs/tdd.md)

O código, os comentários e as mensagens seguem as convenções da seção 10 das
decisões técnicas.

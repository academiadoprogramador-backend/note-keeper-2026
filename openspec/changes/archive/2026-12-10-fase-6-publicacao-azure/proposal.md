# Proposal

## Why

A Fase 6 — Operação e entrega está pendente e o workflow de publicação gerado pela Azure (`.github/workflows/main_webapp-notekeeper-backend.yml`) apenas compila e envia o pacote para o App Service. Duas obrigações já definidas no TDD ficam manuais: as migrações de produção devem ser aplicadas pelo pipeline (§6.8) e a aplicação depende de `ConnectionStrings__DefaultConnection` para iniciar fora de `Development`. Hoje o deploy pode publicar código novo sobre um esquema antigo e o App Service fica sem a connection string configurada, resultando em erro de inicialização. O recurso já existe (resource group `rg-notekeeper-backend`, Web App `webapp-notekeeper-backend`, SQL Server `sql-notekeeper-backend-prod`, banco `db-notekeeper-backend-prod`) e o secret `AZURESQL_CONNECTIONSTRING` já está no repositório, então falta apenas automatizar a etapa no job de deploy. Além disso, CI e deploy vivem em arquivos separados (`ci.yml` e o workflow gerado pela Azure), o que duplica build e configuração e permite publicar um commit sem que os testes tenham rodado no mesmo run. Unificar os dois em `ci-cd.yml` e fazer o deploy depender do job de testes fecha essa janela.

## What Changes

- Renomear `.github/workflows/main_webapp-notekeeper-backend.yml` para `.github/workflows/ci-cd.yml` (com `git mv`, preservando histórico) e incorporar o conteúdo de `.github/workflows/ci.yml`, removendo esse arquivo: o projeto passa a ter um único pipeline de CI/CD.
- Definir os gatilhos do `ci-cd.yml` como `push` em `main`, `pull_request` para `main` e `workflow_dispatch`; pull requests executam build e testes e não publicam.
- Criar o job `build-e-testes` em `ubuntu-latest`, absorvendo a restauração de ferramentas, o restore, o build e os testes do `ci.yml` (incluindo Testcontainers, que exige Docker Linux).
- Criar o job `publish` em `windows-latest`, dependente de `build-e-testes`, que publica a aplicação e gera o bundle de migração autocontido (`win-x64`), enviando ambos como artefatos.
- Criar o job `deploy` em `windows-latest`, dependente de `publish` e restrito a `push` em `main` ou `workflow_dispatch`, que:
  1. baixa o bundle de migração em diretório isolado (fora do pacote publicado);
  2. aplica as migrações no banco de produção usando `AZURESQL_CONNECTIONSTRING`, **antes** de publicar o código;
  3. configura os AppSettings de produção do App Service (`ConnectionStrings__DefaultConnection`, `ASPNETCORE_ENVIRONMENT=Production` e `FusoHorario=America/Sao_Paulo`), também **antes** da publicação;
  4. publica a aplicação com `azure/webapps-deploy@v3` somente se as etapas anteriores tiverem sucesso.
- A ordem das etapas será testes → pacote → migração → AppSettings → publicação, de modo que uma falha de teste, migração ou configuração interrompa o job sem publicar código.
- A connection string continua vindo exclusivamente do secret `AZURESQL_CONNECTIONSTRING`, nunca do repositório, e o valor não deve ser ecoado nos logs.
- Adicionar `concurrency` por ref, com `cancel-in-progress: false`, para serializar execuções do mesmo branch.
- Documentar no README o pipeline único, a operação de publicação, os pré-requisitos (firewall do SQL Server, permissões da identidade OIDC e do login no banco) e o comportamento de reexecução/rollback.
- **Fora do escopo:** execução de análise de vulnerabilidades no pipeline (demais entregáveis da Fase 6), ambiente de aprovação (`environment`), reutilização de artefatos entre workflows ou gatilho `workflow_run`, seed em produção, alterações de esquema, provisionamento de infraestrutura, criação de slot de staging/staging swap, uso de managed identity para o banco, health check pós-deploy e marcação da Fase 6 como concluída (esta change cobre apenas a fatia de publicação/conexão com a Azure).

## Capabilities

### New Capabilities

- `publicacao`: define o comportamento esperado do pipeline de publicação: migrações aplicadas antes do deploy, configuração de produção definida antes do deploy e publicação condicionada ao sucesso dessas etapas.

### Modified Capabilities

Nenhuma. Nenhuma spec existente descreve publicação ou operação; o comportamento da aplicação em si não muda.

## Impact

- **Workflow:** `.github/workflows/ci-cd.yml` (renomeado do workflow gerado pela Azure e unificado com o CI) e remoção de `.github/workflows/ci.yml`.
- **Documentação:** `README.md` (pipeline único, publicação/migrações em produção e integração contínua).
- **Checks do GitHub:** o workflow passa a se chamar `CI/CD`, então os status checks viram `CI/CD / Build e testes`, `CI/CD / Publish` e `CI/CD / Migrar e publicar em produção`; se houver branch protection exigindo o check antigo `CI / ...`, ela precisa ser atualizada.
- **Infraestrutura Azure (pré-requisitos, sem alteração de código):** App Service `webapp-notekeeper-backend`, SQL Server `sql-notekeeper-backend-prod`/banco `db-notekeeper-backend-prod`, identidade OIDC do `azure/login@v2` e secret `AZURESQL_CONNECTIONSTRING`.
- **Código de aplicação, domínio e banco:** sem alterações; a aplicação continua aplicando migrações apenas em `Development` e sem seed fora dele.
- **Secrets:** nenhum novo secret; reutiliza `AZURESQL_CONNECTIONSTRING`.
- **Risco operacional:** a publicação passa a depender da conectividade do runner com o SQL Server e das permissões de DDL do login usado na connection string; ambos documentados como pré-requisitos.

# Design

## Context

Ver `proposal.md` — Why.

- Hoje o projeto tem dois pipelines: `.github/workflows/ci.yml` roda em `ubuntu-latest` com `global.json`, restaura ferramentas, compila e testa (os testes de integração usam Testcontainers com SQL Server em container Linux); `.github/workflows/main_webapp-notekeeper-backend.yml` foi gerado pela Azure, roda em `windows-latest`, compila, publica em `${{env.DOTNET_ROOT}}/myapp`, envia o artefato `.net-app` e, no job `deploy`, autentica com `azure/login@v2` (OIDC), baixa o artefato e chama `azure/webapps-deploy@v3` com `package: .` e `slot-name: Production`.
- Os dois workflows não se conhecem: um push em `main` dispara ambos em paralelo e o deploy pode publicar um commit enquanto os testes ainda rodam (ou falham).
- `dotnet-tools.json` fixa `dotnet-ef` 10.0.14 e `global.json` fixa o SDK 10.
- `FabricaContextoDesignTime` lê `ConnectionStrings__DefaultConnection` apenas em design time e, sem ela, usa um fallback local; por isso o bundle pode ser gerado sem acesso ao banco de produção.
- `Program.cs` lança exceção se `ConnectionStrings:DefaultConnection` estiver ausente fora de `Testing`, aplica migrações e seed somente em `Development` e expõe `/saude`.
- Recursos existentes: App Service `webapp-notekeeper-backend` (`rg-notekeeper-backend`, slot `Production`), SQL Server `sql-notekeeper-backend-prod` e banco `db-notekeeper-backend-prod`. O secret `AZURESQL_CONNECTIONSTRING` já existe no repositório.
- Pré-requisitos operacionais já resolvidos ou aceitos: o firewall do SQL Server já aceita os runners do GitHub (regra permanente, sem manipulação pelo workflow); a identidade OIDC de deploy deve ter permissão de escrita na configuração do App Service; o login da connection string precisa de permissão de DDL no banco.

## Goals / Non-Goals

**Goals:**

- Um único workflow, `ci-cd.yml`, com os jobs de testes, pacote e deploy na mesma execução.
- Deploy condicionado ao sucesso de build e testes (`needs`), sem depender de dois workflows sincronizados.
- Aplicar migrações e configuração de produção antes de publicar.
- Falhar cedo: nenhuma etapa posterior executa se teste, migração ou configuração falhar.
- Manter o diff do que a Azure gerou pequeno e legível.

**Non-Goals:**

- Análise de vulnerabilidades, ambiente de aprovação (`environment`), health check pós-deploy, slot de staging/swap, infraestrutura como código e managed identity para o banco.
- Reutilizar artefatos entre workflows, gatilho `workflow_run` ou workflow reutilizável (`workflow_call`).
- Alterar `Program.cs`, o modelo ou o esquema; a aplicação continua sem migrar e sem semear fora de `Development`.
- Marcar a Fase 6 como concluída; esta change cobre apenas a fatia de publicação/conexão com a Azure.

## Decisions

### 1. Workflow único `ci-cd.yml` com três jobs

Renomear o arquivo gerado pela Azure para `.github/workflows/ci-cd.yml` e incorporar nele os steps do antigo `ci.yml`, que é removido. O arquivo passa a ser o único pipeline do projeto, com `name: CI/CD`:

| Job | Runner | Responsabilidade | Depende de |
| --- | --- | --- | --- |
| `build-e-testes` | `ubuntu-latest` | restore, build e testes (Testcontainers) | — |
| `publish` | `windows-latest` | publish + bundle de migração + artefatos | `build-e-testes` |
| `deploy` | `windows-latest` | migração, AppSettings e publicação | `publish` (só `push` em `main`/`workflow_dispatch`) |

- Gatilhos: `push` em `main`, `pull_request` para `main` e `workflow_dispatch`.
- O job `deploy` usa `if: github.event_name != 'pull_request'`; PRs executam testes e geram o pacote, mas não publicam.
- `workflow_dispatch` percorre o pipeline completo: testes, pacote, migração e publicação.
- `concurrency: { group: pipeline-${{ github.ref }}, cancel-in-progress: false }` serializa execuções do mesmo ref.
- Manter `publish` em `windows-latest` preserva o formato atual do pacote e o bundle `win-x64`; os testes não podem rodar em Windows porque Testcontainers depende de Docker Linux, por isso o job separado em `ubuntu-latest`.
- Nomes de status check passam a ser `CI/CD / Build e testes`, `CI/CD / Publish` e `CI/CD / Migrar e publicar em produção`; branch protection que exija o nome antigo precisa ser ajustada.

**Alternativas consideradas:**

- *`ci-cd.yml` disparado por `workflow_run` com build próprio*: mantém dois arquivos, duplica o build e exige checkout do SHA do run anterior.
- *CI publicando artefatos e CD reutilizando via `workflow_run`*: publish deixa de ser exercitado em PRs e o download entre runs exige token adicional.
- *`ci.yml` como `workflow_call` chamado pelo CD*: elimina a duplicação de compilação, mas remove o CI de `main` como check independente e torna os nomes de check menos previsíveis.
- *Tudo em `ubuntu-latest` publicando com `-r win-x64`*: reduz para um runner, mas altera o alvo de publicação e introduz risco de incompatibilidade com o App Service; adiado.

### 2. Bundle de migração do EF Core gerado no job `publish`

O job `publish` executa `dotnet tool restore` e gera um bundle autocontido para `win-x64`:

```powershell
New-Item -ItemType Directory -Force efbundle | Out-Null
dotnet ef migrations bundle --self-contained --target-runtime win-x64 `
  --project src/NoteKeeper.Infraestrutura --startup-project src/NoteKeeper.Web `
  --output efbundle/efbundle.exe --force
```

O diretório `efbundle/` é enviado como artefato separado (`ef-migrations`) e o pacote como `app`. O bundle:

- carrega o modelo e as migrações do commit que está sendo publicado;
- é autocontido, portanto o job de deploy não precisa de SDK, checkout ou `dotnet-ef`;
- é idempotente: aplica apenas migrações ausentes de `__EFMigrationsHistory`;
- aceita a connection string em tempo de execução via `--connection`, sobrescrevendo a configuração embutida.

**Alternativas consideradas:**

- *Script SQL idempotente (`dotnet ef migrations script --idempotent`) executado com `sqlcmd`/`azure/sql-action`*: fácil de inspecionar, mas exige ferramenta SQL no runner, não valida o histórico do EF e tende a divergir do modelo.
- *`dotnet ef database update` no job de deploy*: exigiria checkout, setup do .NET e `dotnet tool restore` no deploy, aumentando o acoplamento e o tempo.

### 3. Execução do bundle antes do deploy, em diretório isolado

O job `deploy` baixa o artefato `ef-migrations` para `${{ runner.temp }}/ef-migrations` e executa:

```powershell
${{ runner.temp }}\ef-migrations\efbundle.exe --connection $env:AZURESQL_CONNECTIONSTRING --verbose
```

- Baixar o pacote para `app/` e definir `package: app` mantém a migração fora do diretório publicado.
- A connection string vem de `env: AZURESQL_CONNECTIONSTRING: ${{ secrets.AZURESQL_CONNECTIONSTRING }}`; o runner mascara o valor nos logs.
- `--verbose` mostra quais migrações foram aplicadas, sem imprimir a connection string.
- O bundle usa a `FabricaContextoDesignTime`, então não depende de `appsettings.json` ao lado do executável.

**Alternativas consideradas:** executar a migração depois do deploy (o código novo subiria contra esquema antigo) ou na inicialização da aplicação em produção (contraria o TDD §6.8 e acopla deploy a DDL).

### 4. AppSettings via `az webapp config appsettings set`

Após a migração e antes da publicação:

```powershell
az webapp config appsettings set `
  --resource-group rg-notekeeper-backend `
  --name webapp-notekeeper-backend `
  --slot Production `
  --settings "ConnectionStrings__DefaultConnection=$env:AZURESQL_CONNECTIONSTRING" `
             "ASPNETCORE_ENVIRONMENT=Production" `
             "FusoHorario=America/Sao_Paulo" `
  --output none
```

- `ConnectionStrings__DefaultConnection` é um AppSetting (variável de ambiente) porque o ASP.NET Core mapeia `__` para `:`; não depende do mapeamento de “connection strings” do portal nem do tipo `SQLCONNSTR_`.
- `ASPNETCORE_ENVIRONMENT=Production` deixa o ambiente explícito, garantindo o ramo de produção de `Program.cs` (sem migração/seed na inicialização, página de erro genérica, HSTS).
- `FusoHorario` também é explícito para não depender do default do `appsettings.json`.
- `--settings` é idempotente: reexecutar com os mesmos valores não muda nada. O comando redige valores sensíveis na saída e `--output none` evita vazamento adicional.
- Alterar AppSettings recicla o App Service; como a publicação ocorre em seguida, o restart não afeta a versão nova.

**Alternativas consideradas:** `azure/appservice-settings@v1` (mais uma action de terceiros para manter) e `az webapp config connection-string set` (exigiria escolher tipo e não corresponde ao nome de chave usado pelo `IConfiguration`).

### 5. Ordem testes → pacote → migração → AppSettings → publicação

O job `deploy` só inicia com `needs: publish`, que por sua vez tem `needs: build-e-testes`. Dentro do deploy, a ordem é migração, configuração e publicação. O step de publicação não usa `if: always()`, então o comportamento padrão do GitHub Actions já garante o bloqueio.

Consequência: entre a migração e a troca de código, a versão antiga roda contra o esquema novo. As migrações devem ser compatíveis para trás (padrão expand/contract); mudanças destrutivas exigem mais de um deploy.

### 6. Segredos

Nenhum novo secret. A connection string só existe no secret `AZURESQL_CONNECTIONSTRING`, é injetada por `env:` e nunca é ecoada, gravada em arquivo ou incluída nos artefatos. O AppSetting resultante fica armazenado no App Service (comportamento esperado), não no repositório.

## Risks / Trade-offs

- **Status checks renomeados (`CI / ...` → `CI/CD / ...`, usando os nomes de exibição dos jobs)** → atualizar a branch protection após o merge; durante a transição, o check antigo deixa de existir.
- **Compilação repetida** (testes em Ubuntu e publish em Windows) → aceitável pelo tamanho do projeto; evita o risco de publicar a partir de Linux para um App Service Windows. Migrar para um runner único é uma otimização futura.
- **Firewall do SQL Server aberto para os runners do GitHub** → manter a regra o mais restrita possível e revisar periodicamente. Se o acesso for restringido, o deploy falha na migração e nada é publicado.
- **Runner sem permissão de escrita no App Service** → o step `az webapp config appsettings set` falha com mensagem do Azure; o deploy é bloqueado antes da publicação. Validar a role da identidade OIDC na primeira execução.
- **Login SQL sem permissão de DDL** → o bundle falha antes de publicar; o log identifica a migração e o erro. Usar um login com `db_ddladmin`/`db_owner` no banco de produção.
- **Migração incompatível com a versão antiga** → adotar expand/contract; o intervalo entre migração e publicação é curto, mas existe.
- **Reexecução após falha parcial** → o bundle é idempotente e os AppSettings são reescritos com os mesmos valores; reexecutar o workflow é seguro.
- **AppSettings reciclam o App Service** → a reciclagem é seguida imediatamente pela publicação; aceitável para um único slot.
- **Windows runners e caminhos** → usar `$env:`/`${{ runner.temp }}` do PowerShell nos jobs em `windows-latest`.
- **PRs geram o pacote mas não publicam** → o custo é pequeno e valida o publish/bundle antes do merge.
- **Primeira execução pode falhar por configuração externa** (firewall, permissão, secret) → validar os pré-requisitos antes do merge; o workflow não publica nada em caso de falha.

## Migration Plan

1. Renomear o workflow para `ci-cd.yml` e incorporar o CI, removendo `ci.yml`, em uma branch.
2. Validar a sintaxe do YAML e revisar o diff do workflow gerado.
3. Abrir um PR: confirmar que `build-e-testes` e `publish` rodam e que `deploy` é ignorado.
4. Após o merge, acompanhar o run em `main`: testes → pacote → migração → AppSettings → deploy.
5. Confirmar nos logs que o bundle aplicou as migrações pendentes, que os AppSettings foram definidos e que o deploy ocorreu depois.
6. Verificar `/saude` e o carregamento de `/notas` na instância publicada e atualizar a branch protection para os novos nomes de check.
7. Rollback: republicar o commit anterior (novo run do pipeline) ou reverter pelo Deployment Center. O EF não executa `Down` automaticamente; reverter esquema exige script manual e só é necessário se a migração não for compatível para trás.

## Open Questions

- Adicionar `environment: production` com aprovação manual antes do deploy; não altera o comportamento descrito nesta spec.
- Incluir análise de vulnerabilidades (`dotnet list package --vulnerable`) no job `build-e-testes`; pertence ao restante da Fase 6.
- Substituir a autenticação SQL do login de migração pela managed identity do App Service (`webapp-notekeeper-id-bdb7`, conforme o resource group) em uma change futura; não altera o comportamento descrito nesta spec.

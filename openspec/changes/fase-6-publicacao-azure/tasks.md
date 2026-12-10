# Tasks

## 1. Renomear e unificar o pipeline

- [x] 1.1 Renomear `.github/workflows/main_webapp-notekeeper-backend.yml` para `.github/workflows/ci-cd.yml` com `git mv`; verificar com `git log --follow` que o histórico foi preservado e que o conteúdo não mudou nesse passo.
- [x] 1.2 Incorporar ao `ci-cd.yml` o job `build-e-testes` em `ubuntu-latest`, absorvendo os steps do `ci.yml` (checkout, `setup-dotnet` com `global.json`, `dotnet tool restore`, restore, build em `Release` e testes); verificar em um pull request que os testes rodam e que Testcontainers sobe o SQL Server.
- [x] 1.3 Remover `.github/workflows/ci.yml` com `git rm`; verificar por busca que não restam referências ao arquivo e que `.github/workflows/ci-cd.yml` é o único pipeline do projeto.
- [x] 1.4 Configurar `name: CI/CD`, os gatilhos `push` em `main`, `pull_request` para `main` e `workflow_dispatch`, além de `concurrency: { group: pipeline-${{ github.ref }}, cancel-in-progress: false }`; verificar que um PR não executa o job de deploy e que dois runs do mesmo ref ficam enfileirados.
- [x] 1.5 Garantir que o job `deploy` tenha `needs: publish`, `if: github.event_name != 'pull_request'` e `permissions` com `id-token: write` e `contents: read`; verificar no YAML que o deploy depende da cadeia `build-e-testes` → `publish` → `deploy`.

## 2. Gerar pacote e bundle no job `publish`

- [x] 2.1 Criar o job `publish` em `windows-latest` com `needs: build-e-testes`, `setup-dotnet` 10.x, `dotnet tool restore` e `dotnet publish src/NoteKeeper.Web/NoteKeeper.Web.csproj -c Release -o app`; verificar que `app/` contém o executável/DLL, `appsettings.json` e demais arquivos publicados.
- [x] 2.2 Adicionar o step que garante o diretório `efbundle/` e gera o bundle com `dotnet ef migrations bundle --self-contained --target-runtime win-x64 --project src/NoteKeeper.Infraestrutura --startup-project src/NoteKeeper.Web --output efbundle/efbundle.exe --force`; verificar que `efbundle/efbundle.exe` existe ao final do step.
- [ ] 2.3 Publicar `app/` como artefato `app` e `efbundle/` como artefato `ef-migrations`, ambos com `actions/upload-artifact@v4` e `if-no-files-found: error`; verificar no run que os dois artefatos aparecem separados e com o conteúdo esperado.

## 3. Migrar e configurar o App Service no job de deploy

- [x] 3.1 Baixar os artefatos `app` (para `app/`) e `ef-migrations` (para `${{ runner.temp }}/ef-migrations`) no job `deploy`; verificar no log que o bundle fica fora do diretório publicado e que `package: app` aponta para o pacote correto.
- [ ] 3.2 Manter o `azure/login@v2` antes dos steps do Azure e o step de migração executando `efbundle.exe --connection $env:AZURESQL_CONNECTIONSTRING --verbose`, com `AZURESQL_CONNECTIONSTRING: ${{ secrets.AZURESQL_CONNECTIONSTRING }}` em `env`; verificar em `workflow_dispatch` que o log mostra as migrações aplicadas (ou “No migrations were applied”) sem imprimir a connection string.
- [ ] 3.3 Adicionar o step `az webapp config appsettings set` com `--resource-group rg-notekeeper-backend`, `--name webapp-notekeeper-backend`, `--slot Production`, os três AppSettings (`ConnectionStrings__DefaultConnection`, `ASPNETCORE_ENVIRONMENT=Production`, `FusoHorario=America/Sao_Paulo`) e `--output none`; verificar no portal (ou `az webapp config appsettings list`) que as três chaves existem após o run.
- [x] 3.4 Garantir que o step `azure/webapps-deploy@v3` continua por último, com `package: app`, e sem `if: always()`; verificar no YAML que a ordem é download → login → migração → AppSettings → deploy.
- [ ] 3.5 Executar o workflow uma segunda vez sem novas migrações; verificar que o bundle não reaplica migrações, que os AppSettings permanecem iguais e que o deploy conclui com sucesso.

## 4. Validar falha e bloqueio da publicação

- [ ] 4.1 Introduzir temporariamente um teste com falha em uma branch e abrir um pull request; verificar que `build-e-testes` falha, que `publish` e `deploy` não executam e que nenhuma migração ou configuração é aplicada.
- [ ] 4.2 Simular falha de migração em um push para `main` (por exemplo, connection string inválida temporária); verificar que o job falha na etapa de migração, que o step de AppSettings e o deploy não executam e que a versão anterior continua no ar.
- [ ] 4.3 Reverter as simulações e executar o pipeline novamente; verificar que a publicação conclui e que `/saude` responde 200 na instância publicada.

## 5. Documentar o pipeline

- [x] 5.1 Adicionar ao `README.md` uma seção de CI/CD descrevendo o workflow único `.github/workflows/ci-cd.yml`, os jobs `build-e-testes` → `publish` → `deploy`, os gatilhos e a regra de que pull requests não publicam; verificar que os nomes citados coincidem com o YAML.
- [x] 5.2 Documentar no README a publicação em produção: a ordem migração → AppSettings → deploy, o artefato de bundle, o secret `AZURESQL_CONNECTIONSTRING` e os pré-requisitos (firewall do SQL Server, permissão da identidade OIDC e permissão de DDL do login); verificar que os nomes de recurso e comandos coincidem com o workflow.
- [x] 5.3 Documentar no README o comportamento de reexecução (idempotente), o rollback (republicar o commit anterior, sem `Down` automático, migrações compatíveis para trás) e a renomeação dos status checks (`CI / ...` → `CI/CD / Build e testes`, `CI/CD / Publish` e `CI/CD / Migrar e publicar em produção`) para ajuste da branch protection; verificar que o texto não sugere seed em produção.

## 6. Verificação final

- [x] 6.1 Executar `openspec validate fase-6-publicacao-azure --strict` e `git diff --check`; verificar que a change é válida e que não há problemas de whitespace.
- [x] 6.2 Validar a sintaxe do `ci-cd.yml` (por exemplo, carregar o YAML com um parser) e revisar o diff contra o arquivo gerado pela Azure; verificar que apenas os jobs e steps planejados foram adicionados e que `ci.yml` foi removido.
- [x] 6.3 Buscar no repositório pelo valor real da connection string e por `AZURESQL_CONNECTIONSTRING`; verificar que o valor não aparece versionado e que o secret é referenciado apenas via `secrets.*` nos jobs de deploy.
- [ ] 6.4 Executar o pipeline completo em `main` e verificar nos logs que os testes passaram, o pacote e o bundle foram gerados, as migrações foram aplicadas antes da publicação e os AppSettings estão definidos; confirmar `/saude` respondendo 200 e `/notas` carregando.
- [ ] 6.5 Conferir a branch protection no GitHub e atualizar os status checks exigidos para os novos nomes do workflow `ci-cd.yml`; verificar que o merge para `main` continua bloqueado sem o check de testes.

## Workflow follow-up

- Arquivar a change após a revisão, sincronizando a spec `publicacao` para `openspec/specs/publicacao/spec.md`.
- Manter a Fase 6 como pendente no PRD/TDD: esta change cobre apenas publicação/conexão com a Azure.

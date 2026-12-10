# publicacao Specification

## Purpose

Define como o pipeline único de CI/CD publica a aplicação na Azure, com build e testes aprovados, banco de produção migrado e configuração de produção aplicada antes de o novo código entrar no ar.

## Requirements

### Requirement: Migrações aplicadas antes da publicação

O pipeline SHALL aplicar as migrações pendentes do banco de produção antes de publicar o pacote da aplicação. A migração SHALL ser idempotente, aplicar somente as migrações ainda não registradas e SHALL NOT executar seed de desenvolvimento em produção.

#### Scenario: Migrações pendentes são aplicadas antes do deploy

- **GIVEN** que o repositório contém uma ou mais migrações ainda não aplicadas ao banco de produção
- **WHEN** o job de deploy é executado
- **THEN** as migrações pendentes são aplicadas e registradas no histórico do banco
- **AND** somente depois disso o pacote da aplicação é publicado

#### Scenario: Reexecução sem migrações pendentes não altera o esquema

- **GIVEN** que o banco de produção já está na última migração
- **WHEN** o job de deploy é executado novamente
- **THEN** nenhuma migração é reaplicada
- **AND** o deploy conclui com sucesso sem alterar o esquema existente

#### Scenario: Falha na migração interrompe a publicação

- **GIVEN** que a aplicação das migrações falha por conexão, permissão ou erro de SQL
- **WHEN** o job de deploy executa a etapa de migração
- **THEN** o job falha
- **AND** o pacote da aplicação não é publicado
- **AND** a versão anterior continua em execução

### Requirement: Configuração de produção definida antes da publicação

O pipeline SHALL garantir no App Service, antes de publicar o pacote, os AppSettings `ConnectionStrings__DefaultConnection` (a partir do secret do repositório), `ASPNETCORE_ENVIRONMENT=Production` e `FusoHorario=America/Sao_Paulo`. A configuração SHALL ser idempotente, mantendo os mesmos valores em reexecuções.

#### Scenario: Primeira publicação configura os AppSettings de produção

- **GIVEN** que o App Service de produção ainda não possui os AppSettings necessários
- **WHEN** o job de deploy é executado
- **THEN** a connection string, o ambiente `Production` e o fuso `America/Sao_Paulo` são definidos antes da publicação
- **AND** a aplicação publicada inicia com essa configuração

#### Scenario: Reexecução preserva os AppSettings configurados

- **GIVEN** que os AppSettings de produção já possuem os valores esperados
- **WHEN** o job de deploy é executado novamente
- **THEN** os valores permanecem os mesmos
- **AND** o deploy conclui com sucesso

#### Scenario: Falha ao configurar os AppSettings interrompe a publicação

- **GIVEN** que a identidade de deploy não tem permissão para alterar a configuração do App Service
- **WHEN** o job de deploy tenta definir os AppSettings
- **THEN** o job falha com a causa registrada
- **AND** o pacote da aplicação não é publicado

### Requirement: Publicação condicionada a build e testes

O pipeline único SHALL executar restauração, build e testes antes de gerar o pacote e publicar. A publicação SHALL NOT ocorrer quando os testes falharem, e pull requests SHALL NOT publicar em produção.

#### Scenario: Pull request executa testes sem publicar

- **GIVEN** que um pull request para `main` é aberto ou atualizado
- **WHEN** o pipeline é executado
- **THEN** o build e os testes são executados
- **AND** nenhuma migração, configuração de produção ou publicação é executada

#### Scenario: Teste com falha bloqueia a publicação

- **GIVEN** que ao menos um teste falha em um push para `main`
- **WHEN** o pipeline é executado
- **THEN** o job de testes falha
- **AND** o pacote não é gerado
- **AND** nenhuma migração, configuração ou publicação é executada

#### Scenario: Push em main com testes aprovados publica

- **GIVEN** que o build e os testes passam em um push para `main`
- **WHEN** o pipeline é executado
- **THEN** o pacote e o bundle de migração são gerados
- **AND** a publicação ocorre somente depois da migração e da configuração de produção

#### Scenario: Execução manual percorre o pipeline completo

- **GIVEN** que o pipeline é disparado manualmente
- **WHEN** os testes passam
- **THEN** o pacote é gerado e a publicação segue o mesmo fluxo de um push em `main`

### Requirement: Publicação somente após migração e configuração

A publicação do pacote SHALL ocorrer somente depois que a migração e a configuração de produção tiverem sucesso, na ordem migração, AppSettings e publicação. Uma falha em qualquer etapa anterior SHALL impedir a publicação.

#### Scenario: Ordem das etapas do deploy

- **WHEN** o job de deploy é executado
- **THEN** a migração é aplicada primeiro
- **AND** os AppSettings são definidos em seguida
- **AND** o pacote é publicado por último

#### Scenario: Publicação não ocorre após etapa malsucedida

- **GIVEN** que a migração ou a configuração de produção falhou
- **WHEN** o job de deploy chega ao final
- **THEN** a etapa de publicação não é executada

### Requirement: Credenciais de produção protegidas

O pipeline SHALL obter a connection string de produção somente do secret `AZURESQL_CONNECTIONSTRING` e SHALL NOT gravar seu valor em logs, artefatos publicados ou no repositório.

#### Scenario: Connection string não aparece nos logs

- **WHEN** a migração e a configuração do App Service são executadas
- **THEN** o valor da connection string não é impresso nos logs do workflow
- **AND** o pacote publicado não contém a connection string

#### Scenario: Secret ausente impede o deploy

- **GIVEN** que o secret `AZURESQL_CONNECTIONSTRING` não está disponível no repositório
- **WHEN** o job de deploy tenta migrar o banco de produção
- **THEN** a etapa de migração falha
- **AND** nenhum pacote é publicado

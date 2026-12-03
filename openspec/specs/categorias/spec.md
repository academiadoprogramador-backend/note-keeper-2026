# categorias Specification

## Purpose

Define o comportamento de gerenciamento de categorias do NoteKeeper: listar, criar, renomear e excluir categorias com títulos normalizados e únicos, bloqueando a exclusão de categorias que ainda possuem notas vinculadas.

## Requirements

### Requirement: Listagem de categorias

O sistema SHALL exibir em `GET /categorias` todas as categorias cadastradas, ordenadas pelo título, com as ações de editar e excluir e a quantidade de notas ativas vinculadas a cada categoria. A quantidade SHALL contar apenas notas com `ExcluidaEm` nulo. A ação de excluir SHALL abrir a página de confirmação da categoria. Quando não houver categorias, a tela SHALL apresentar um estado vazio com chamada para criar a primeira categoria.

#### Scenario: Listagem com categorias cadastradas

- **GIVEN** existem as categorias "Estudos", "Pessoal" e "Trabalho"
- **WHEN** o usuário acessa `GET /categorias`
- **THEN** a tela exibe as três categorias em ordem alfabética de título
- **AND** cada categoria apresenta as ações de editar e excluir e a quantidade de notas ativas vinculadas

#### Scenario: Listagem sem categorias

- **GIVEN** não existe nenhuma categoria cadastrada
- **WHEN** o usuário acessa `GET /categorias`
- **THEN** a tela exibe um estado vazio com um link para criar uma categoria

#### Scenario: Contagem considera apenas notas ativas

- **GIVEN** que "Trabalho" possui duas notas ativas e uma nota na lixeira
- **WHEN** o usuário acessa `GET /categorias`
- **THEN** a linha de "Trabalho" exibe a quantidade 2
- **AND** a nota na lixeira não é somada à contagem da listagem

#### Scenario: Categoria sem notas ativas

- **GIVEN** que uma categoria não possui notas ou possui apenas notas na lixeira
- **WHEN** o usuário acessa `GET /categorias`
- **THEN** a linha da categoria exibe a quantidade 0

### Requirement: Criação de categoria

O sistema SHALL permitir criar uma categoria por `GET /categorias/nova` e `POST /categorias/nova`. Uma criação válida SHALL persistir a categoria e redirecionar para `/categorias` com a mensagem "Categoria criada com sucesso.".

#### Scenario: Criação válida

- **GIVEN** que o título informado não pertence a outra categoria
- **WHEN** o usuário envia `POST /categorias/nova` com o título "Trabalho"
- **THEN** a categoria é criada com `CriadaEm` e `AtualizadaEm` preenchidos em UTC
- **AND** o usuário é redirecionado para `/categorias`
- **AND** a mensagem "Categoria criada com sucesso." é exibida

#### Scenario: Título ausente ou acima do limite

- **GIVEN** que o usuário está no formulário de criação
- **WHEN** ele envia um título vazio, apenas com espaços ou com mais de 60 caracteres
- **THEN** a categoria não é criada
- **AND** o formulário é reexibido com status 200, os dados preservados e a mensagem de erro junto ao campo de título

#### Scenario: Título duplicado sem diferenciar maiúsculas

- **GIVEN** que já existe a categoria "Trabalho"
- **WHEN** o usuário tenta criar uma categoria com o título "trabalho"
- **THEN** nenhuma nova categoria é criada
- **AND** o formulário é reexibido com a mensagem "Já existe uma categoria com este título."

### Requirement: Renomeação de categoria

O sistema SHALL permitir renomear uma categoria existente por `GET /categorias/{id}/editar` e `POST /categorias/{id}/editar`. A renomeação válida SHALL atualizar o título e `AtualizadaEm`, preservando `CriadaEm` e os vínculos com notas, e redirecionar para `/categorias` com a mensagem "Categoria atualizada com sucesso.".

#### Scenario: Renomeação válida

- **GIVEN** que existe uma categoria "Trabalho" vinculada a notas
- **WHEN** o usuário envia `POST /categorias/{id}/editar` com o título "Trabalho Remoto"
- **THEN** a categoria passa a se chamar "Trabalho Remoto"
- **AND** `AtualizadaEm` é atualizado e `CriadaEm` permanece inalterado
- **AND** os vínculos com as notas são preservados
- **AND** o usuário é redirecionado para `/categorias` com a mensagem "Categoria atualizada com sucesso."

#### Scenario: Renomeação para título de outra categoria

- **GIVEN** que existem as categorias "Trabalho" e "Estudos"
- **WHEN** o usuário tenta renomear "Estudos" para "trabalho"
- **THEN** a categoria não é alterada
- **AND** o formulário é reexibido com a mensagem "Já existe uma categoria com este título."

#### Scenario: Edição de categoria inexistente

- **WHEN** o usuário acessa `GET /categorias/{id}/editar` ou envia `POST /categorias/{id}/editar` com um identificador inexistente
- **THEN** o sistema responde com status 404

### Requirement: Exclusão de categoria

O sistema SHALL permitir excluir uma categoria somente quando ela não possuir nenhuma nota vinculada, ativa ou na lixeira. A exclusão SHALL usar uma página dedicada: `GET /categorias/{id}/excluir` SHALL exibir a confirmação com o título da categoria e a quantidade de notas vinculadas, e `POST /categorias/{id}/excluir` SHALL processar a exclusão.

#### Scenario: Confirmação de categoria sem notas

- **GIVEN** que existe uma categoria sem notas vinculadas
- **WHEN** o usuário acessa `GET /categorias/{id}/excluir`
- **THEN** a página exibe o título da categoria e as ações de confirmar e cancelar
- **AND** não exibe a mensagem de bloqueio por notas

#### Scenario: Confirmação de categoria com notas ativas ou na lixeira

- **GIVEN** que existe uma categoria com N notas vinculadas, incluindo notas na lixeira
- **WHEN** o usuário acessa `GET /categorias/{id}/excluir`
- **THEN** a página exibe a mensagem "Não é possível excluir: existem N nota(s) vinculada(s)."
- **AND** não oferece a ação de confirmar a exclusão

#### Scenario: Exclusão de categoria sem notas

- **GIVEN** que existe uma categoria sem notas vinculadas
- **WHEN** o usuário confirma `POST /categorias/{id}/excluir`
- **THEN** a categoria é removida
- **AND** o usuário é redirecionado para `/categorias` com a mensagem "Categoria excluída com sucesso."

#### Scenario: Exclusão bloqueada por notas ativas ou na lixeira

- **GIVEN** que existe uma categoria com N notas vinculadas, incluindo notas na lixeira
- **WHEN** o usuário envia `POST /categorias/{id}/excluir`
- **THEN** a categoria não é removida
- **AND** o usuário é redirecionado para a página de confirmação
- **AND** a página exibe a mensagem "Não é possível excluir: existem N nota(s) vinculada(s)."

#### Scenario: Exclusão de categoria inexistente

- **WHEN** o usuário acessa `GET /categorias/{id}/excluir` ou envia `POST /categorias/{id}/excluir` com um identificador inexistente
- **THEN** o sistema responde com status 404

### Requirement: Normalização e unicidade do título

O sistema SHALL normalizar o título da categoria removendo espaços nas extremidades e colapsando espaços internos antes de salvar e comparar. A comparação de unicidade SHALL ignorar diferenças entre maiúsculas e minúsculas e SHALL ser garantida também pelo banco de dados.

#### Scenario: Título com espaços redundantes

- **WHEN** o usuário cria uma categoria com o título "  Trabalho   Remoto  "
- **THEN** a categoria é salva com o título "Trabalho Remoto"

#### Scenario: Diferença apenas de caixa

- **GIVEN** que existe a categoria "Trabalho"
- **WHEN** o usuário tenta criar ou renomear outra categoria para "TRABALHO"
- **THEN** a operação é recusada como conflito de título

#### Scenario: Conflito detectado pelo banco

- **GIVEN** que a verificação prévia passou, mas o título foi gravado concorrentemente por outra requisição
- **WHEN** a persistência viola o índice único de título normalizado
- **THEN** o sistema converte a falha em mensagem de conflito amigável, sem erro 500

### Requirement: Post/Redirect/Get, antiforgery e feedback

Todos os formulários de categoria SHALL usar token antiforgery. Todo POST bem-sucedido SHALL redirecionar para uma rota GET. Formulários inválidos SHALL ser reexibidos com status 200, preservando os dados informados, e mensagens de sucesso ou erro SHALL ser exibidas em português do Brasil.

#### Scenario: POST sem token antiforgery

- **WHEN** uma requisição POST de criação, edição ou exclusão é enviada sem token antiforgery válido
- **THEN** o sistema rejeita a requisição e não altera os dados

#### Scenario: Formulário inválido preserva os dados

- **GIVEN** que o usuário preencheu o formulário com um título inválido
- **WHEN** o POST é processado
- **THEN** a mesma view é retornada com status 200
- **AND** o título digitado permanece preenchido
- **AND** a mensagem de validação é exibida junto ao campo

# Spec Delta

## MODIFIED Requirements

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

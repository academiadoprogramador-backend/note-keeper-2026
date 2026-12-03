# Spec Delta

## ADDED Requirements

### Requirement: Página inicial

O sistema SHALL redirecionar `GET /` para `/notas`, tornando a listagem de notas a página inicial da aplicação.

#### Scenario: Acesso à raiz da aplicação

- **WHEN** o usuário acessa `GET /`
- **THEN** o sistema redireciona para `/notas`

## MODIFIED Requirements

### Requirement: Navegação principal

O layout base SHALL exibir uma navegação principal com a marca NoteKeeper e itens de acesso a Notas (`/notas`) e Categorias (`/categorias`). Cada item SHALL indicar visualmente quando a sua área está ativa.

#### Scenario: Acesso a Notas pela navegação

- **GIVEN** que o usuário está em qualquer tela da aplicação
- **WHEN** ele aciona o item "Notas" na navegação principal
- **THEN** o sistema o leva para `/notas`

#### Scenario: Acesso a Categorias pela navegação

- **GIVEN** que o usuário está em qualquer tela da aplicação
- **WHEN** ele aciona o item "Categorias" na navegação principal
- **THEN** o sistema o leva para `/categorias`

#### Scenario: Indicação da área ativa de notas

- **GIVEN** que o usuário está em uma tela da área de notas
- **THEN** o item "Notas" da navegação é apresentado como ativo
- **AND** o item "Categorias" não é apresentado como ativo

#### Scenario: Indicação da área ativa

- **GIVEN** que o usuário está em uma tela da área de categorias
- **THEN** o item "Categorias" da navegação é apresentado como ativo
- **AND** o item "Notas" não é apresentado como ativo

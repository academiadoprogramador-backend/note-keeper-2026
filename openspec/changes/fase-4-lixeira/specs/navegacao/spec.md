# Spec Delta

## MODIFIED Requirements

### Requirement: Navegação principal

O layout base SHALL exibir uma navegação principal com a marca NoteKeeper e itens de acesso a Notas (`/notas`), Categorias (`/categorias`) e Lixeira (`/lixeira`). Cada item SHALL indicar visualmente quando a sua área está ativa.

#### Scenario: Acesso a Notas pela navegação

- **GIVEN** que o usuário está em qualquer tela da aplicação
- **WHEN** ele aciona o item "Notas" na navegação principal
- **THEN** o sistema o leva para `/notas`

#### Scenario: Acesso a Categorias pela navegação

- **GIVEN** que o usuário está em qualquer tela da aplicação
- **WHEN** ele aciona o item "Categorias" na navegação principal
- **THEN** o sistema o leva para `/categorias`

#### Scenario: Acesso à Lixeira pela navegação

- **GIVEN** que o usuário está em qualquer tela da aplicação
- **WHEN** ele aciona o item "Lixeira" na navegação principal
- **THEN** o sistema o leva para `/lixeira`

#### Scenario: Indicação da área ativa de notas

- **GIVEN** que o usuário está em uma tela da área de notas
- **THEN** o item "Notas" da navegação é apresentado como ativo
- **AND** os itens "Categorias" e "Lixeira" não são apresentados como ativos

#### Scenario: Indicação da área ativa

- **GIVEN** que o usuário está em uma tela da área de categorias
- **THEN** o item "Categorias" da navegação é apresentado como ativo
- **AND** os itens "Notas" e "Lixeira" não são apresentados como ativos

#### Scenario: Indicação da área ativa da lixeira

- **GIVEN** que o usuário está na tela da lixeira
- **THEN** o item "Lixeira" da navegação é apresentado como ativo
- **AND** os itens "Notas" e "Categorias" não são apresentados como ativos

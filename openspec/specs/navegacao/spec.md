# navegacao Specification

## Purpose

Define o casco visual compartilhado da aplicação e a navegação principal, garantindo acesso consistente às áreas de Notas, Categorias e Lixeira e uso em desktop e mobile.

## Requirements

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

### Requirement: Página inicial

O sistema SHALL redirecionar `GET /` para `/notas`, tornando a listagem de notas a página inicial da aplicação.

#### Scenario: Acesso à raiz da aplicação

- **WHEN** o usuário acessa `GET /`
- **THEN** o sistema redireciona para `/notas`

### Requirement: Layout responsivo

O layout base SHALL ser utilizável em desktop e mobile, usando os assets locais do Bootstrap 5 e sem depender de CDN para o funcionamento básico. Em telas pequenas, a navegação SHALL permanecer acessível.

#### Scenario: Navegação em tela pequena

- **GIVEN** que o usuário acessa a aplicação em uma viewport pequena
- **WHEN** ele abre o menu de navegação
- **THEN** os itens de navegação ficam acessíveis e a página pode ser utilizada sem rolagem horizontal

### Requirement: Exibição de mensagens de feedback

O layout base SHALL exibir as mensagens de sucesso e de erro enviadas pelas ações, em português do Brasil, de forma visível após o redirecionamento e sem depender de JavaScript.

#### Scenario: Mensagem de sucesso após redirecionamento

- **GIVEN** que uma ação de categoria foi concluída com sucesso
- **WHEN** o usuário chega à tela de destino após o redirecionamento
- **THEN** a mensagem de sucesso correspondente é exibida no layout
- **AND** a mensagem não reaparece em uma navegação posterior

# navegacao Specification

## Purpose

Define o casco visual compartilhado da aplicação e a navegação principal, garantindo acesso consistente às áreas de Notas, Categorias e Lixeira e uso em desktop e mobile.

## Requirements

### Requirement: Navegação principal

O layout base SHALL exibir uma barra superior com a marca NoteKeeper e uma barra lateral à esquerda com a navegação principal, contendo itens para Notas (`/notas`), Categorias (`/categorias`) e Lixeira (`/lixeira`). Cada item SHALL ter ícone e indicar visualmente quando a sua área está ativa. A barra superior SHALL manter a marca, o controle de tema e o acionador da barra lateral, sem repetir os links de funcionalidade.

#### Scenario: Acesso a Notas pela navegação

- **GIVEN** que o usuário está em qualquer tela da aplicação
- **WHEN** ele aciona o item "Notas" na barra lateral
- **THEN** o sistema o leva para `/notas`

#### Scenario: Acesso a Categorias pela navegação

- **GIVEN** que o usuário está em qualquer tela da aplicação
- **WHEN** ele aciona o item "Categorias" na barra lateral
- **THEN** o sistema o leva para `/categorias`

#### Scenario: Acesso à Lixeira pela navegação

- **GIVEN** que o usuário está em qualquer tela da aplicação
- **WHEN** ele aciona o item "Lixeira" na barra lateral
- **THEN** o sistema o leva para `/lixeira`

#### Scenario: Indicação da área ativa de notas

- **GIVEN** que o usuário está em uma tela da área de notas
- **THEN** o item "Notas" da barra lateral é apresentado como ativo
- **AND** os itens "Categorias" e "Lixeira" não são apresentados como ativos

#### Scenario: Indicação da área ativa

- **GIVEN** que o usuário está em uma tela da área de categorias
- **THEN** o item "Categorias" da barra lateral é apresentado como ativo
- **AND** os itens "Notas" e "Lixeira" não são apresentados como ativos

#### Scenario: Indicação da área ativa da lixeira

- **GIVEN** que o usuário está na tela da lixeira
- **THEN** o item "Lixeira" da barra lateral é apresentado como ativo
- **AND** os itens "Notas" e "Categorias" não são apresentados como ativos

#### Scenario: Links não são duplicados na barra superior

- **GIVEN** que o usuário está em qualquer tela da aplicação
- **WHEN** o layout é renderizado
- **THEN** os links de Notas, Categorias e Lixeira aparecem somente na barra lateral
- **AND** a barra superior mantém a marca, o controle de tema e o acionador da barra lateral

### Requirement: Página inicial

O sistema SHALL redirecionar `GET /` para `/notas`, tornando a listagem de notas a página inicial da aplicação.

#### Scenario: Acesso à raiz da aplicação

- **WHEN** o usuário acessa `GET /`
- **THEN** o sistema redireciona para `/notas`

### Requirement: Layout responsivo

O layout base SHALL ser utilizável em desktop e mobile, usando os assets locais do Bootstrap 5 e sem depender de CDN para o funcionamento básico. Em telas grandes, a barra lateral SHALL permanecer visível ao lado do conteúdo. Em telas pequenas, ela SHALL funcionar como offcanvas acionado por botão acessível, permanecer operável por teclado e não provocar rolagem horizontal.

#### Scenario: Barra lateral visível no desktop

- **GIVEN** que o usuário acessa a aplicação em uma viewport de desktop
- **WHEN** a página é renderizada
- **THEN** a barra lateral permanece visível à esquerda do conteúdo
- **AND** o conteúdo principal ocupa o espaço restante sem sobreposição

#### Scenario: Navegação em tela pequena

- **GIVEN** que o usuário acessa a aplicação em uma viewport pequena
- **WHEN** ele aciona o botão que abre a barra lateral
- **THEN** a barra lateral é exibida como offcanvas sobre o conteúdo
- **AND** os itens de navegação ficam acessíveis e a página pode ser utilizada sem rolagem horizontal

#### Scenario: Fechamento do offcanvas

- **GIVEN** que a barra lateral está aberta como offcanvas em uma viewport pequena
- **WHEN** o usuário aciona o botão de fechar, pressiona Escape ou seleciona um item de navegação
- **THEN** o offcanvas é fechado
- **AND** o foco retorna ao acionador da barra lateral

#### Scenario: Navegação por teclado em tela pequena

- **GIVEN** que o usuário navega apenas com o teclado em uma viewport pequena
- **WHEN** ele aciona o botão de abertura da barra lateral
- **THEN** o offcanvas abre por teclado
- **AND** o foco permanece visível nos itens alcançáveis

### Requirement: Exibição de mensagens de feedback

O layout base SHALL exibir as mensagens de sucesso e de erro enviadas pelas ações, em português do Brasil, de forma visível após o redirecionamento e sem depender de JavaScript. As mensagens SHALL ser anunciadas por tecnologias assistivas e SHALL NOT reaparecer em uma navegação posterior.

#### Scenario: Mensagem de sucesso após redirecionamento

- **GIVEN** que uma ação de categoria foi concluída com sucesso
- **WHEN** o usuário chega à tela de destino após o redirecionamento
- **THEN** a mensagem de sucesso correspondente é exibida no layout
- **AND** a mensagem não reaparece em uma navegação posterior

#### Scenario: Mensagem de erro é anunciada

- **GIVEN** que uma ação foi recusada com uma mensagem de erro
- **WHEN** o usuário chega à tela de destino após o redirecionamento
- **THEN** a mensagem de erro é exibida no layout
- **AND** a mensagem é identificada como alerta para tecnologias assistivas

### Requirement: Link para o conteúdo principal

O layout base SHALL oferecer um link de salto para o conteúdo principal, visível ao receber foco, que permita ao usuário de teclado ignorar a navegação repetitiva e ir diretamente ao conteúdo da página.

#### Scenario: Link de salto visível ao focar

- **GIVEN** que o usuário navega por teclado a partir do início da página
- **WHEN** o link de salto recebe foco
- **THEN** o link fica visível
- **AND** ao ser acionado, o foco ou a rolagem é levado ao conteúdo principal

### Requirement: Navegação acessível

A navegação principal SHALL ser identificada como landmark de navegação com rótulo acessível e SHALL indicar a área ativa com `aria-current="page"`. O acionador da barra lateral em telas pequenas SHALL ter nome acessível e informar se o menu está expandido ou recolhido. O offcanvas SHALL conter um botão de fechar com nome acessível.

#### Scenario: Área ativa é identificada semanticamente

- **GIVEN** que o usuário está em uma tela de notas, categorias ou lixeira
- **WHEN** a navegação é renderizada
- **THEN** o item da área atual possui `aria-current="page"`
- **AND** os demais itens não possuem essa indicação

#### Scenario: Botão de expansão informa o estado

- **GIVEN** que a barra lateral está em uma viewport pequena
- **WHEN** o acionador é renderizado e acionado
- **THEN** ele possui nome acessível em português
- **AND** informa o estado expandido ou recolhido

#### Scenario: Botão de fechar do offcanvas

- **GIVEN** que a barra lateral está aberta como offcanvas
- **WHEN** o conteúdo do offcanvas é renderizado
- **THEN** o botão de fechar possui nome acessível em português

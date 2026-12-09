# navegacao Specification

## Purpose

Define o casco visual compartilhado da aplicação e a navegação principal, garantindo acesso consistente às áreas de Notas, Categorias e Lixeira e uso em desktop e mobile.

## Requirements

### Requirement: Navegação principal

O layout base SHALL exibir uma barra superior no padrão top app bar do Material
Design 3 com a marca NoteKeeper e uma barra lateral no padrão navigation drawer,
contendo Notas (`/notas`), Categorias (`/categorias`) e Lixeira (`/lixeira`).
Cada item SHALL ter ícone Material Symbols e indicador visual de área ativa. A
barra superior SHALL manter a marca, o controle de tema e o acionador da barra
lateral, sem repetir os links de funcionalidade.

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
- **THEN** o item "Notas" da barra lateral é apresentado com o indicador ativo do Material 3
- **AND** os itens "Categorias" e "Lixeira" não são apresentados como ativos

#### Scenario: Indicação da área ativa

- **GIVEN** que o usuário está em uma tela da área de categorias
- **THEN** o item "Categorias" da barra lateral é apresentado com o indicador ativo do Material 3
- **AND** os itens "Notas" e "Lixeira" não são apresentados como ativos

#### Scenario: Indicação da área ativa da lixeira

- **GIVEN** que o usuário está na tela da lixeira
- **THEN** o item "Lixeira" da barra lateral é apresentado com o indicador ativo do Material 3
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

O layout base SHALL ser utilizável em desktop e mobile, usando assets locais de
Bootstrap 5, Roboto e Material Symbols, sem CDN. Em telas grandes, a barra
lateral SHALL permanecer visível ao lado do conteúdo. Em telas pequenas, ela
SHALL funcionar como modal drawer acionado por botão acessível, permanecer
operável por teclado e não provocar rolagem horizontal.

#### Scenario: Barra lateral visível no desktop

- **GIVEN** que o usuário acessa a aplicação em uma viewport de desktop
- **WHEN** a página é renderizada
- **THEN** a barra lateral permanece visível à esquerda do conteúdo
- **AND** o conteúdo principal ocupa o espaço restante sem sobreposição

#### Scenario: Navegação em tela pequena

- **GIVEN** que o usuário acessa a aplicação em uma viewport pequena
- **WHEN** ele aciona o botão que abre a barra lateral
- **THEN** a barra lateral é exibida como modal drawer sobre o conteúdo
- **AND** os itens de navegação ficam acessíveis e a página pode ser utilizada sem rolagem horizontal

#### Scenario: Fechamento do offcanvas

- **GIVEN** que a barra lateral está aberta como modal drawer em uma viewport pequena
- **WHEN** o usuário aciona o botão de fechar, pressiona Escape ou seleciona um item de navegação
- **THEN** o drawer é fechado
- **AND** o foco retorna ao acionador da barra lateral

#### Scenario: Navegação por teclado em tela pequena

- **GIVEN** que o usuário navega apenas com o teclado em uma viewport pequena
- **WHEN** ele aciona o botão de abertura da barra lateral
- **THEN** o drawer abre por teclado
- **AND** o foco permanece visível nos itens alcançáveis

### Requirement: Exibição de mensagens de feedback

O layout base SHALL exibir as mensagens de sucesso e de erro enviadas pelas
ações, em português do Brasil, como banners do Material Design 3, de forma
visível após o redirecionamento e sem depender de JavaScript. As mensagens SHALL
ser anunciadas por tecnologias assistivas e SHALL NOT reaparecer em uma
navegação posterior.

#### Scenario: Mensagem de sucesso após redirecionamento

- **GIVEN** que uma ação de categoria foi concluída com sucesso
- **WHEN** o usuário chega à tela de destino após o redirecionamento
- **THEN** a mensagem de sucesso correspondente é exibida no layout como banner Material 3
- **AND** a mensagem não reaparece em uma navegação posterior

#### Scenario: Mensagem de erro é anunciada

- **GIVEN** que uma ação foi recusada com uma mensagem de erro
- **WHEN** o usuário chega à tela de destino após o redirecionamento
- **THEN** a mensagem de erro é exibida no layout como banner Material 3
- **AND** a mensagem é identificada como alerta para tecnologias assistivas

### Requirement: Link para o conteúdo principal

O layout base SHALL oferecer um link de salto para o conteúdo principal, visível ao receber foco, que permita ao usuário de teclado ignorar a navegação repetitiva e ir diretamente ao conteúdo da página.

#### Scenario: Link de salto visível ao focar

- **GIVEN** que o usuário navega por teclado a partir do início da página
- **WHEN** o link de salto recebe foco
- **THEN** o link fica visível
- **AND** ao ser acionado, o foco ou a rolagem é levado ao conteúdo principal

### Requirement: Navegação acessível

A navegação principal SHALL ser identificada como landmark de navegação com
rótulo acessível e SHALL indicar a área ativa com `aria-current="page"`. O
indicador visual ativo SHALL NOT depender apenas de cor. O acionador da barra
lateral em telas pequenas SHALL ter nome acessível e informar se o menu está
expandido ou recolhido, e o drawer SHALL conter botão de fechar com nome
acessível.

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

- **GIVEN** que a barra lateral está aberta como modal drawer
- **WHEN** o conteúdo do drawer é renderizado
- **THEN** o botão de fechar possui nome acessível em português
- **AND** o foco permanece visível ao percorrer seus controles

### Requirement: Categorias na barra lateral

A barra lateral SHALL separar o link Categorias dos itens Notas e Lixeira e, na
listagem de notas, SHALL listar abaixo dele as categorias ordenadas por
quantidade de notas ativas, com título e contagem. Cada categoria SHALL filtrar
as notas ao ser acionada, SHALL indicar a categoria ativa e SHALL oferecer uma
opção para remover o filtro de categoria.

#### Scenario: Categorias separadas de Notas e Lixeira

- **GIVEN** que o usuário acessa qualquer tela da aplicação
- **WHEN** a barra lateral é renderizada
- **THEN** o link Categorias aparece em um grupo separado de Notas e Lixeira
- **AND** continua levando para `/categorias`

#### Scenario: Categorias ordenadas por notas ativas

- **GIVEN** que existem categorias com quantidades diferentes de notas ativas
- **WHEN** o usuário acessa `/notas`
- **THEN** as categorias são listadas da maior para a menor quantidade de notas ativas
- **AND** empates são ordenados pelo título
- **AND** cada item exibe a quantidade de notas ativas

#### Scenario: Clique na categoria filtra as notas

- **GIVEN** que existem notas ativas vinculadas a mais de uma categoria
- **WHEN** o usuário aciona uma categoria na barra lateral
- **THEN** a listagem exibe apenas as notas daquela categoria
- **AND** a categoria acionada fica indicada como ativa

#### Scenario: Categoria ativa é acessível

- **GIVEN** que uma categoria está selecionada
- **WHEN** a barra lateral é renderizada
- **THEN** o link da categoria possui `aria-current="true"`
- **AND** o nome acessível inclui o título e a quantidade de notas ativas

#### Scenario: Remover o filtro de categoria

- **GIVEN** que uma categoria está selecionada na listagem de notas
- **WHEN** o usuário aciona "Todas as categorias"
- **THEN** o filtro de categoria é removido
- **AND** o filtro de prioridade, se existir, é preservado

#### Scenario: Lista de categorias restrita à listagem

- **GIVEN** que o usuário acessa uma tela fora da listagem de notas
- **WHEN** a barra lateral é renderizada
- **THEN** o link Categorias continua disponível
- **AND** a lista de categorias para filtro não é exibida

### Requirement: Prioridades na barra lateral

A barra lateral SHALL listar as prioridades Alta, Média e Baixa como links com
destaque de cor, além da opção "Todas as prioridades". Cada link SHALL filtrar
as notas ao ser acionado, SHALL preservar a categoria selecionada e SHALL indicar
a prioridade ativa visualmente e por `aria-current="true"`.

#### Scenario: Prioridades destacadas por cor

- **GIVEN** que o usuário acessa `/notas`
- **WHEN** a lista de prioridades é renderizada
- **THEN** Alta, Média e Baixa exibem chips com cores distintas
- **AND** a informação não depende apenas da cor, pois o rótulo textual acompanha o chip

#### Scenario: Clique na prioridade filtra as notas

- **GIVEN** que existem notas ativas de prioridades diferentes
- **WHEN** o usuário aciona uma prioridade na barra lateral
- **THEN** a listagem exibe apenas as notas daquela prioridade
- **AND** a prioridade acionada fica indicada como ativa

#### Scenario: Prioridade ativa é acessível

- **GIVEN** que uma prioridade está selecionada
- **WHEN** a barra lateral é renderizada
- **THEN** o link da prioridade possui `aria-current="true"`
- **AND** o nome acessível corresponde ao rótulo da prioridade

#### Scenario: Prioridade preserva a categoria

- **GIVEN** que uma categoria está selecionada
- **WHEN** o usuário aciona uma prioridade
- **THEN** o filtro de categoria é preservado
- **AND** a listagem combina categoria e prioridade

#### Scenario: Remover o filtro de prioridade

- **GIVEN** que uma prioridade está selecionada
- **WHEN** o usuário aciona "Todas as prioridades"
- **THEN** o filtro de prioridade é removido
- **AND** o filtro de categoria, se existir, é preservado

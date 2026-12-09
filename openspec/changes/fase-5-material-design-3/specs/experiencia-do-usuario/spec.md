# Spec Delta

## RENAMED Requirements

- FROM: `### Requirement: Cards estilo post-it para notas e lixeira`
- TO: `### Requirement: Cards de notas e lixeira no padrão Material 3`

## MODIFIED Requirements

### Requirement: Cards de notas e lixeira no padrão Material 3

As listagens de notas ativas e da lixeira SHALL ser apresentadas como cards do
Material Design 3 inspirados no Google Keep, em grade responsiva, sem tabela.
Cada card SHALL exibir título, chip de prioridade, categorias, data de
atualização ou exclusão e ações, com superfície tonal, cantos arredondados e
elevação discreta, usando estrutura de lista acessível.

#### Scenario: Listagem de notas em cards

- **GIVEN** que existem notas ativas
- **WHEN** o usuário acessa `/notas`
- **THEN** as notas são exibidas em cards do Material Design 3 em uma grade
- **AND** cada card apresenta título, prioridade, categorias, data de atualização e as ações de ver, editar e excluir
- **AND** a página não renderiza uma tabela de notas nem exige rolagem horizontal

#### Scenario: Lixeira em cards

- **GIVEN** que existem notas na lixeira
- **WHEN** o usuário acessa `/lixeira`
- **THEN** as notas são exibidas em cards do Material Design 3
- **AND** cada card apresenta título, prioridade, categorias, data de exclusão e as ações de restaurar e excluir definitivamente
- **AND** a página não renderiza uma tabela de notas

#### Scenario: Cards em uma coluna no mobile

- **GIVEN** que o usuário acessa `/notas` ou `/lixeira` em uma viewport pequena
- **WHEN** os cards são renderizados
- **THEN** eles são organizados em uma única coluna
- **AND** as ações permanecem visíveis e acionáveis
- **AND** a página não exige rolagem horizontal

#### Scenario: Estrutura acessível dos cards

- **GIVEN** que uma listagem de notas ou da lixeira é renderizada
- **WHEN** o usuário navega por teclado ou tecnologia assistiva
- **THEN** a coleção usa estrutura de lista
- **AND** cada card possui título identificável
- **AND** as ações de cada card são alcançáveis

#### Scenario: Categorias não usam o padrão post-it

- **GIVEN** que existem categorias cadastradas
- **WHEN** o usuário acessa `/categorias`
- **THEN** a listagem permanece em tabela com título, quantidade de notas e ações
- **AND** não é apresentada como cards de notas

### Requirement: Ícones nos botões de ação

Os controles de ação compactos de cards e tabelas SHALL exibir apenas o ícone
visivelmente, com o texto da ação em `title` e nome acessível equivalente em
`aria-label`. As ações primárias de formulários e chamadas para ação SHALL
manter ícone e rótulo textual. Os ícones SHALL usar Material Symbols local e ser
decorativos (`aria-hidden="true"`), sem CDN.

#### Scenario: Ações de notas exibem apenas o ícone com nome acessível

- **GIVEN** que existem notas ativas
- **WHEN** o usuário acessa `/notas`
- **THEN** as ações de ver, editar e excluir de cada card exibem somente o ícone de Material Symbols
- **AND** cada ação possui `title` e `aria-label` com o texto correspondente
- **AND** os ícones possuem `aria-hidden="true"`

#### Scenario: Ações da lixeira e de categorias usam o mesmo padrão compacto

- **GIVEN** que existem notas na lixeira e categorias cadastradas
- **WHEN** o usuário acessa `/lixeira` e `/categorias`
- **THEN** restaurar, excluir definitivamente, editar e excluir exibem somente o ícone visível
- **AND** cada controle mantém `title` e `aria-label` com o nome da ação
- **AND** o mesmo conceito usa o mesmo ícone nas duas telas

#### Scenario: Formulários e chamadas para ação mantêm ícone e rótulo

- **GIVEN** que o usuário acessa formulários ou estados vazios
- **WHEN** a página é renderizada
- **THEN** as ações de criar, salvar, cancelar, voltar, filtrar e limpar exibem ícone e rótulo textual
- **AND** os ícones não são a única indicação da ação

#### Scenario: Assets de ícones são locais

- **GIVEN** que uma página da aplicação é renderizada
- **WHEN** o HTML e os assets são carregados
- **THEN** a página referencia o CSS local de `material-symbols`
- **AND** o arquivo de fonte é servido pela própria aplicação
- **AND** nenhuma URL de CDN é usada para os ícones

#### Scenario: Interação visual respeita preferências de movimento

- **GIVEN** que o usuário interage com um controle que possui ícone
- **WHEN** ele passa o mouse ou foca o controle
- **THEN** há uma transição visual discreta do Material Design 3 e o foco permanece claramente visível
- **AND** com `prefers-reduced-motion` ativo, a animação é reduzida ou removida

### Requirement: Badges de prioridade e estados vazios

A prioridade SHALL ser exibida como chip do Material Design 3 com rótulo em
português e cor tonal distinta para Baixa, Média e Alta, compreensível sem
depender apenas da cor. Telas sem dados SHALL exibir um estado vazio no padrão
Material 3, com ícone, explicação e chamada para a ação principal, de forma
consistente entre notas, categorias e lixeira.

#### Scenario: Prioridades exibidas com rótulo e cor distinta

- **GIVEN** que existem notas com prioridades Baixa, Média e Alta
- **WHEN** a listagem é renderizada
- **THEN** cada nota exibe o rótulo da prioridade em português em um chip Material 3
- **AND** as três prioridades usam classes visuais tonais distintas
- **AND** a informação não depende apenas da cor

#### Scenario: Estado vazio de notas

- **GIVEN** que não existe nota ativa
- **WHEN** o usuário acessa `/notas`
- **THEN** a tela exibe um estado vazio Material 3 com explicação e uma chamada para criar a primeira nota

#### Scenario: Estado vazio de categorias e lixeira

- **GIVEN** que não existe categoria cadastrada ou nota na lixeira
- **WHEN** o usuário acessa `/categorias` ou `/lixeira`
- **THEN** a tela exibe um estado vazio Material 3 coerente com a área
- **AND** oferece uma chamada para a ação principal correspondente

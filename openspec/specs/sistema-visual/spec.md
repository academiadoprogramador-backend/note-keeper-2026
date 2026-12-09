# sistema-visual Specification

## Purpose

Define o sistema visual Material Design 3 do NoteKeeper, unificando tokens,
tipografia, ícones, formas, elevação, estados e movimento em todas as telas.

## Requirements

### Requirement: Tokens do Material Design 3

A aplicação SHALL definir um conjunto único de tokens CSS do Material Design 3
para papéis de cor, tipografia, forma, elevação, camadas de estado e movimento,
e SHALL usá-los como fonte de verdade do estilo visual em todas as telas. As
telas SHALL NOT definir cores, raios ou sombras próprios fora dos tokens.

#### Scenario: Tokens disponíveis em todas as telas

- **GIVEN** que o usuário acessa qualquer tela da aplicação
- **WHEN** a página é renderizada
- **THEN** os tokens do Material Design 3 estão disponíveis no elemento raiz
- **AND** os componentes visuais consomem esses tokens

#### Scenario: Tokens consistentes entre componentes

- **GIVEN** que botões, cards, campos, chips, tabelas e navegação são exibidos
- **WHEN** o estilo é aplicado
- **THEN** todos usam o mesmo conjunto de tokens de cor, forma e elevação
- **AND** não há variações visuais divergentes para o mesmo tipo de elemento

#### Scenario: Sem valores visuais isolados

- **GIVEN** que uma tela da aplicação é inspecionada
- **WHEN** as cores, os raios e as sombras são verificados
- **THEN** os valores derivam dos tokens do sistema visual
- **AND** não há paleta paralela específica de uma tela

### Requirement: Tipografia Roboto local

A aplicação SHALL usar a família Roboto, servida localmente, com a escala
tipográfica do Material Design 3 — display, headline, title, body e label —
aplicada a títulos, textos, rótulos e ações. A fonte SHALL NOT depender de CDN
e SHALL manter uma pilha de fallback legível.

#### Scenario: Roboto servida pela aplicação

- **GIVEN** que uma página da aplicação é carregada
- **WHEN** os assets de fonte são solicitados
- **THEN** os arquivos de Roboto são servidos pela própria aplicação
- **AND** nenhuma URL de CDN é usada para a tipografia

#### Scenario: Escala tipográfica aplicada

- **GIVEN** que uma tela exibe título de página, títulos de seção, corpo e rótulos
- **WHEN** a página é renderizada
- **THEN** cada nível usa o papel tipográfico correspondente do Material Design 3
- **AND** a hierarquia visual permanece clara sem depender apenas do tamanho

#### Scenario: Fonte indisponível mantém legibilidade

- **GIVEN** que o arquivo de Roboto não pôde ser carregado
- **WHEN** a página é exibida
- **THEN** a pilha de fallback é usada
- **AND** o texto permanece legível e sem quebra de layout

### Requirement: Iconografia Material Symbols local

A interface SHALL usar Material Symbols, servidos localmente, para ícones de
navegação, ações e estados. Os ícones decorativos SHALL ter `aria-hidden="true"`
e as ações compactas SHALL manter nome acessível em `aria-label` e `title`. A
aplicação SHALL NOT depender de CDN para ícones.

#### Scenario: Ícones são servidos localmente

- **GIVEN** que uma página da aplicação é carregada
- **WHEN** o HTML e os assets são inspecionados
- **THEN** a página referencia o CSS local de Material Symbols
- **AND** o arquivo de fonte é servido pela própria aplicação
- **AND** nenhuma URL de CDN é usada para os ícones

#### Scenario: Ícones decorativos preservam o nome acessível

- **GIVEN** que uma ação compacta exibe apenas o ícone
- **WHEN** o controle é renderizado
- **THEN** o ícone possui `aria-hidden="true"`
- **AND** o controle mantém `title` e `aria-label` com o nome da ação

#### Scenario: O mesmo conceito usa o mesmo ícone

- **GIVEN** que a mesma ação aparece em telas diferentes
- **WHEN** os controles são renderizados
- **THEN** eles usam o mesmo símbolo Material
- **AND** o significado da ação permanece reconhecível

### Requirement: Formas e elevação

Os componentes SHALL usar a escala de forma do Material Design 3 — de
extra-small a extra-large e full — e níveis de elevação com sombras tonais
discretas. Cards, botões, campos, tabelas e navegação SHALL compartilhar raios
coerentes, e a hierarquia SHALL ser perceptível sem depender apenas de sombra.

#### Scenario: Cantos arredondados consistentes

- **GIVEN** que cards, botões, campos e superfícies são exibidos
- **WHEN** o estilo é aplicado
- **THEN** cada tipo de componente usa o raio previsto na escala do Material Design 3
- **AND** componentes do mesmo tipo têm o mesmo raio em todas as telas

#### Scenario: Elevação sutil e hierárquica

- **GIVEN** que cards de notas e superfícies de conteúdo são exibidos em repouso
- **WHEN** o usuário interage ou posiciona o ponteiro sobre um card
- **THEN** a elevação aumenta de forma discreta
- **AND** não há sombras fortes ou deslocamentos bruscos

#### Scenario: Hierarquia não depende apenas de sombra

- **GIVEN** que superfícies com níveis diferentes são exibidas
- **WHEN** o usuário compara áreas de conteúdo e navegação
- **THEN** tons de superfície, bordas e espaçamento também diferenciam os níveis
- **AND** a hierarquia permanece clara em telas de baixo contraste

### Requirement: Camadas de estado e foco

Elementos interativos SHALL exibir camadas de estado do Material Design 3 para
hover, foco, pressionado e selecionado, sem deslocar o layout. O foco por
teclado SHALL permanecer claramente visível, e o estado selecionado SHALL ser
distinguível sem depender apenas de cor.

#### Scenario: Hover e foco com camada de estado

- **GIVEN** que o usuário posiciona o ponteiro ou navega por teclado
- **WHEN** um botão, link, item de navegação ou card recebe hover ou foco
- **THEN** uma camada de estado sutil é exibida
- **AND** o foco por teclado permanece claramente indicado

#### Scenario: Estado pressionado e selecionado

- **GIVEN** que o usuário pressiona ou seleciona um controle
- **WHEN** o estado é aplicado
- **THEN** o controle comunica visualmente a mudança de estado
- **AND** a seleção não depende apenas da cor

#### Scenario: Camadas de estado não deslocam o layout

- **GIVEN** que um elemento interativo está em repouso
- **WHEN** hover, foco ou seleção é aplicado
- **THEN** o conteúdo ao redor permanece na mesma posição
- **AND** o tamanho do controle não muda

### Requirement: Movimento e preferência por movimento reduzido

As transições SHALL usar durações e curvas do Material Design 3, com animações
curtas e discretas. Com `prefers-reduced-motion: reduce`, as transições e
transformações SHALL ser removidas ou reduzidas, preservando o feedback de
estado.

#### Scenario: Transições seguem o movimento Material 3

- **GIVEN** que o usuário interage com um controle animado
- **WHEN** o estado muda
- **THEN** a transição usa as durações e curvas do sistema visual
- **AND** a animação é curta e não bloqueia a interação

#### Scenario: Movimento reduzido é respeitado

- **GIVEN** que o sistema operacional indica preferência por movimento reduzido
- **WHEN** o usuário interage com cards, botões ou navegação
- **THEN** transições e transformações são removidas ou reduzidas
- **AND** o feedback de hover, foco e seleção continua perceptível

### Requirement: Componentes base no padrão Material 3

Botões, campos, seleções, chips, cards, tabelas, alertas e estados vazios SHALL
seguir as variantes do Material Design 3 — filled, tonal, outlined, text e icon
— mantendo a semântica HTML, os rótulos e os nomes acessíveis existentes.

#### Scenario: Ações primárias, secundárias e de ícone

- **GIVEN** que uma tela exibe ações primárias, secundárias e compactas
- **WHEN** os controles são renderizados
- **THEN** a ação primária usa o estilo filled
- **AND** as ações secundárias usam outlined, tonal ou text
- **AND** as ações compactas usam botão de ícone com nome acessível

#### Scenario: Campos e seleções no padrão Material 3

- **GIVEN** que um formulário de nota ou categoria é exibido
- **WHEN** os campos são renderizados
- **THEN** os campos de texto e as seleções usam o estilo Material 3
- **AND** cada campo mantém rótulo associado, estado de erro e foco visível

#### Scenario: Tabelas e listas no padrão Material 3

- **GIVEN** que categorias e notas são exibidas
- **WHEN** as listagens são renderizadas
- **THEN** a tabela de categorias usa o estilo de data table do Material 3
- **AND** as notas permanecem em cards acessíveis, sem tabela

#### Scenario: Alertas e estados vazios no padrão Material 3

- **GIVEN** que uma mensagem de feedback ou um estado vazio é exibido
- **WHEN** o componente é renderizado
- **THEN** ele usa as superfícies e cores de estado do Material 3
- **AND** mantém o papel semântico e a mensagem em português

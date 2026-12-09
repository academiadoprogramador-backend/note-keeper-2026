# tema-claro-escuro Specification

## Purpose

Define a alternância entre os temas claro e escuro do NoteKeeper, preservando a identidade visual, o contraste e a legibilidade em todas as telas.

## Requirements

### Requirement: Alternância de tema

O sistema SHALL oferecer um controle no casco da aplicação para alternar entre os temas claro e escuro. O controle SHALL ter nome acessível em português e SHALL informar o tema atual e a ação disponível.

#### Scenario: Alternar do tema claro para o escuro

- **GIVEN** que a aplicação está no tema claro
- **WHEN** o usuário aciona o controle de tema
- **THEN** toda a interface passa a usar o tema escuro
- **AND** o controle indica que o tema escuro está ativo

#### Scenario: Alternar do tema escuro para o claro

- **GIVEN** que a aplicação está no tema escuro
- **WHEN** o usuário aciona o controle de tema
- **THEN** toda a interface volta ao tema claro
- **AND** o controle indica que o tema claro está ativo

#### Scenario: Controle com nome e estado acessíveis

- **GIVEN** que o usuário navega por teclado ou tecnologia assistiva
- **WHEN** o foco chega ao controle de tema
- **THEN** o controle possui nome acessível em português
- **AND** o estado ou a ação do controle é comunicado ao usuário

### Requirement: Preferência inicial e persistente

O sistema SHALL lembrar o tema escolhido e reutilizá-lo nas visitas seguintes. Na primeira visita sem preferência salva, o sistema SHALL adotar a preferência do sistema operacional e, na ausência dela, usar o tema claro.

#### Scenario: Preferência salva é reutilizada

- **GIVEN** que o usuário escolheu o tema escuro
- **WHEN** ele recarrega a página ou retorna em uma nova visita
- **THEN** a aplicação inicia no tema escuro
- **AND** o controle reflete o tema ativo

#### Scenario: Primeira visita segue a preferência do sistema

- **GIVEN** que não há preferência salva
- **AND** o sistema operacional está configurado para tema escuro
- **WHEN** o usuário acessa a aplicação pela primeira vez
- **THEN** a aplicação inicia no tema escuro

#### Scenario: Ausência de preferência usa o tema claro

- **GIVEN** que não há preferência salva
- **AND** o sistema operacional não indica preferência ou indica tema claro
- **WHEN** o usuário acessa a aplicação
- **THEN** a aplicação inicia no tema claro

### Requirement: Aplicação sem flash de tema

O tema efetivo SHALL ser aplicado antes da renderização do conteúdo, para que a página não exiba brevemente o tema incorreto ao carregar.

#### Scenario: Página abre diretamente no tema salvo

- **GIVEN** que o usuário escolheu o tema escuro
- **WHEN** a página é carregada
- **THEN** o tema escuro já está aplicado antes da exibição do conteúdo
- **AND** não há flash visível do tema claro ou escuro incorreto

### Requirement: Contraste de texto e controles

Nos dois temas, o texto, os links, as bordas, os estados de foco e as mensagens
de erro SHALL manter contraste suficiente para leitura e operação, seguindo os
pares de cor do Material Design 3. A informação SHALL NOT depender apenas de
cor.

#### Scenario: Texto legível no tema escuro

- **GIVEN** que a aplicação está no tema escuro
- **WHEN** as telas de notas, categorias e lixeira são exibidas
- **THEN** o texto principal e o secundário permanecem legíveis
- **AND** o contraste atende ao mínimo de leitura para texto normal

#### Scenario: Controles e foco visíveis no tema escuro

- **GIVEN** que a aplicação está no tema escuro
- **WHEN** o usuário navega por teclado ou interage com botões, campos e links
- **THEN** bordas e indicadores de foco permanecem visíveis
- **AND** os estados de erro continuam identificáveis sem depender apenas da cor

#### Scenario: Badges de prioridade mantêm contraste e rótulo

- **GIVEN** que existem notas com prioridades Baixa, Média e Alta
- **WHEN** os cards são exibidos em qualquer tema
- **THEN** cada chip mantém rótulo textual e contraste legível
- **AND** as prioridades continuam distinguíveis sem depender apenas da cor

### Requirement: Identidade visual preservada

O tema escuro SHALL preservar a identidade visual do NoteKeeper no padrão
Material Design 3 inspirado no Google Keep — marca, hierarquia, cards tonais e
paleta de prioridades — adaptando superfícies, contornos e elevação com
contraste equivalente ao tema claro.

#### Scenario: Cards post-it mantêm a identidade no tema escuro

- **GIVEN** que a aplicação está no tema escuro
- **WHEN** as listagens de notas e lixeira são exibidas
- **THEN** os cards mantêm a aparência de notas do Material 3 e a hierarquia visual
- **AND** superfícies, contornos e elevação permanecem legíveis e distintas do fundo

#### Scenario: Marca e navegação permanecem consistentes

- **GIVEN** que a aplicação está em qualquer tema
- **WHEN** a navegação principal é exibida
- **THEN** a marca NoteKeeper e o indicador da área ativa permanecem reconhecíveis
- **AND** a troca de tema não altera a estrutura ou a disposição dos elementos

### Requirement: Funcionamento sem JavaScript

Sem JavaScript, a aplicação SHALL permanecer legível e seguir a preferência de tema do sistema operacional. A alternância manual SHALL ser uma melhoria progressiva.

#### Scenario: Página segue o sistema sem JavaScript

- **GIVEN** que o JavaScript está desabilitado
- **WHEN** o usuário acessa a aplicação
- **THEN** a interface usa o tema indicado pela preferência do sistema
- **AND** o conteúdo permanece legível e utilizável

#### Scenario: Alternância indisponível sem JavaScript

- **GIVEN** que o JavaScript está desabilitado
- **WHEN** o usuário visualiza o casco da aplicação
- **THEN** a ausência da alternância manual não impede o uso das telas
- **AND** o tema do sistema continua aplicado

### Requirement: Esquemas de cor Material 3

A aplicação SHALL definir esquemas de cor claro e escuro completos do Material
Design 3, com papéis como primary, on-primary, primary-container, secondary,
surface, surface-variant, on-surface, outline e error. Os componentes SHALL usar
pares de cor coerentes e as superfícies SHALL seguir os níveis tonais previstos
no esquema ativo.

#### Scenario: Esquema claro completo

- **GIVEN** que a aplicação está no tema claro
- **WHEN** os tokens de cor são inspecionados
- **THEN** os papéis de cor do esquema claro estão definidos
- **AND** os componentes usam esses papéis em vez de cores avulsas

#### Scenario: Esquema escuro completo

- **GIVEN** que a aplicação está no tema escuro
- **WHEN** os tokens de cor são inspecionados
- **THEN** os papéis de cor do esquema escuro estão definidos
- **AND** os componentes usam esses papéis em vez de cores avulsas

#### Scenario: Pares de cor coerentes

- **GIVEN** que um componente usa uma cor de contêiner ou de destaque
- **WHEN** texto e ícones são exibidos sobre ela
- **THEN** eles usam o papel `on-*` correspondente
- **AND** o contraste permanece legível no tema ativo

#### Scenario: Superfícies tonais distinguem áreas

- **GIVEN** que navegação, conteúdo e cards são exibidos juntos
- **WHEN** o tema ativo é aplicado
- **THEN** os níveis de superfície distinguem as áreas
- **AND** a hierarquia permanece perceptível sem bordas fortes

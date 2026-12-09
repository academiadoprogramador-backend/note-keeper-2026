# Spec Delta

## ADDED Requirements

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

## MODIFIED Requirements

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

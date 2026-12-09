# experiencia-do-usuario Specification

## Purpose

Define a qualidade transversal da interface do NoteKeeper: acessibilidade básica, responsividade, cards estilo post-it para notas e lixeira, ícones de ação com Bootstrap Icons local, apresentação consistente de datas, prioridades e estados vazios, e formulários seguros e previsíveis.

## Requirements

### Requirement: Acessibilidade dos formulários

Os formulários SHALL associar cada campo ao seu rótulo, identificar visualmente os campos com erro e anunciar as mensagens de validação. O resumo de validação SHALL listar os erros acima do formulário, os campos inválidos SHALL preservar os dados informados e a navegação SHALL funcionar por teclado com foco visível.

#### Scenario: Campos associados aos rótulos

- **GIVEN** que um formulário de nota ou categoria é exibido
- **WHEN** a página é renderizada
- **THEN** cada campo possui um rótulo associado por `for` e `id`
- **AND** os erros de validação são identificáveis junto ao campo correspondente

#### Scenario: Erros de validação são anunciados e preservam dados

- **GIVEN** que o usuário enviou um formulário com um título inválido e uma descrição válida
- **WHEN** o formulário é reexibido com status 200
- **THEN** o resumo de validação exibe as mensagens de erro acima do formulário
- **AND** as mensagens são anunciadas por tecnologias assistivas
- **AND** o título e a descrição informados permanecem preenchidos

#### Scenario: Navegação por teclado com foco visível

- **GIVEN** que o usuário navega apenas com o teclado
- **WHEN** ele percorre os campos, botões e links da tela
- **THEN** todos os controles são alcançáveis na ordem lógica
- **AND** o elemento com foco apresenta indicação visual clara

### Requirement: Responsividade das telas

As telas SHALL ser utilizáveis em desktop e mobile sem rolagem horizontal da página. A navegação principal SHALL continuar disponível e a listagem de categorias SHALL permanecer em tabela contida em contêiner rolável, sem provocar rolagem horizontal da página.

#### Scenario: Listagem de categorias utilizável em tela pequena

- **GIVEN** que o usuário acessa `/categorias` em uma viewport pequena
- **WHEN** a página é renderizada
- **THEN** a tabela de categorias permanece contida em um contêiner rolável
- **AND** a página não exige rolagem horizontal
- **AND** as ações de editar e excluir podem ser acionadas

#### Scenario: Navegação disponível em tela pequena

- **GIVEN** que o usuário acessa a aplicação em uma viewport pequena
- **WHEN** ele abre o menu de navegação
- **THEN** os itens de Notas, Categorias e Lixeira ficam acessíveis
- **AND** o botão de expansão possui nome acessível e informa o estado expandido ou recolhido

#### Scenario: Layout desktop preservado

- **GIVEN** que o usuário acessa a aplicação em uma viewport de desktop
- **WHEN** as telas de notas, categorias e lixeira são renderizadas
- **THEN** o conteúdo e as ações permanecem organizados e legíveis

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

### Requirement: Ações dos cards reveladas sob demanda

As ações de cada card de nota ou lixeira SHALL permanecer ocultas visualmente até o hover do card em dispositivos com mouse, o foco por teclado ou o toque/seleção em dispositivos de toque. A revelação SHALL preservar o acesso por teclado e tecnologias assistivas e SHALL NOT deslocar o layout.

#### Scenario: Hover revela as ações no desktop

- **GIVEN** que o usuário usa um dispositivo com mouse
- **WHEN** ele posiciona o ponteiro sobre um card
- **THEN** as ações do card ficam visíveis
- **AND** ao sair do card elas voltam a ficar ocultas

#### Scenario: Teclado revela as ações

- **GIVEN** que o usuário navega apenas com o teclado
- **WHEN** o foco chega a uma ação do card
- **THEN** as ações do card ficam visíveis
- **AND** o foco permanece claramente indicado

#### Scenario: Toque ou seleção revela as ações no mobile

- **GIVEN** que o usuário acessa a listagem em um dispositivo de toque
- **WHEN** ele toca ou seleciona um card
- **THEN** as ações daquele card ficam visíveis
- **AND** ao tocar em outro card ou fora da lista as ações anteriores são ocultadas

#### Scenario: Revelação não desloca o layout

- **GIVEN** que as ações de um card estão ocultas
- **WHEN** elas são reveladas
- **THEN** o espaço reservado para as ações é preservado
- **AND** o conteúdo ao redor não se desloca

### Requirement: Apresentação de datas no fuso local

Datas persistidas em UTC SHALL ser convertidas para o fuso horário configurado antes de serem exibidas em todas as telas. O formato SHALL ser consistente (`dd/MM/yyyy HH:mm`) e o fuso padrão SHALL ser configurável sem alteração de código.

#### Scenario: Data UTC convertida para o fuso configurado

- **GIVEN** que o fuso configurado é `America/Sao_Paulo`
- **AND** que uma nota foi atualizada em `2026-01-10T12:00:00Z`
- **WHEN** o usuário acessa o detalhe da nota
- **THEN** a data de atualização é exibida como `10/01/2026 09:00`

#### Scenario: Fuso configurável sem alterar código

- **GIVEN** que o fuso configurado é `UTC`
- **AND** que uma nota foi atualizada em `2026-01-10T12:00:00Z`
- **WHEN** o usuário acessa o detalhe da nota
- **THEN** a data de atualização é exibida como `10/01/2026 12:00`

#### Scenario: Listagem e lixeira usam a mesma conversão

- **GIVEN** que existem notas ativas e notas na lixeira
- **WHEN** o usuário acessa `/notas` e `/lixeira`
- **THEN** as datas de atualização e de exclusão são exibidas no mesmo fuso configurado
- **AND** o formato é o mesmo nas duas telas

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

### Requirement: Formulários seguros e previsíveis

Todas as ações POST SHALL exigir token antiforgery e SHALL redirecionar para uma rota GET após sucesso. Os formulários SHALL aceitar apenas os campos previstos no ViewModel; campos extras ou identificadores enviados no corpo SHALL ser ignorados. Entradas inválidas SHALL ser reexibidas com status 200 e dados preservados.

#### Scenario: POST sem token antiforgery é rejeitado

- **WHEN** uma requisição POST é enviada sem token antiforgery válido
- **THEN** o sistema rejeita a requisição
- **AND** os dados não são alterados

#### Scenario: Campos extras não alteram o estado

- **GIVEN** que o usuário envia um formulário de nota com campos não previstos, como `ExcluidaEm` ou um identificador de proprietário
- **WHEN** o sistema processa a requisição
- **THEN** apenas título, descrição, prioridade e categorias previstas são considerados
- **AND** os campos extras são ignorados

#### Scenario: Identificador do corpo não sobrescreve a rota

- **GIVEN** que o usuário envia `POST /notas/{id}/editar` com outro identificador no corpo do formulário
- **WHEN** o sistema processa a requisição
- **THEN** a nota atualizada é a identificada pela rota
- **AND** o identificador do corpo é ignorado

#### Scenario: Sucesso redireciona e evita reenvio

- **GIVEN** que um formulário válido foi enviado com sucesso
- **WHEN** o sistema conclui a operação
- **THEN** a resposta redireciona para uma rota GET
- **AND** a mensagem de sucesso é exibida após o redirecionamento

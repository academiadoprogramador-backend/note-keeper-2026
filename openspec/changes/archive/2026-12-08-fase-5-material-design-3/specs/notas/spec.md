# Spec Delta

## MODIFIED Requirements

### Requirement: Filtros combináveis de notas

O sistema SHALL aceitar `categoriaId` e `prioridade` em `GET /notas` e SHALL
aplicá-los de forma combinável. Categoria e prioridade SHALL ser escolhidas por
links na barra lateral, com a prioridade destacada por cor, e os valores SHALL
ser preservados. SHALL NOT haver selects nem botão Filtrar; SHALL haver uma ação
para limpar os filtros. Filtro inválido SHALL ser ignorado com mensagem
amigável, sem erro 500.

#### Scenario: Filtro por categoria

- **GIVEN** que existem notas ativas vinculadas às categorias "Trabalho" e "Pessoal"
- **WHEN** o usuário aciona o link "Trabalho" na barra lateral
- **THEN** a tela lista apenas as notas ativas vinculadas a "Trabalho"
- **AND** o link da categoria permanece indicado como ativo na barra lateral

#### Scenario: Filtro por prioridade

- **GIVEN** que existem notas ativas de prioridade Alta e Baixa
- **WHEN** o usuário aciona o link "Alta" na barra lateral
- **THEN** a tela lista apenas as notas ativas de prioridade Alta
- **AND** o link de prioridade permanece destacado com a cor da prioridade

#### Scenario: Filtros combinados

- **GIVEN** que existem notas ativas vinculadas à categoria "Trabalho" com prioridades Alta e Baixa
- **WHEN** o usuário aciona a categoria "Trabalho" com a prioridade Alta selecionada
- **THEN** a tela lista apenas as notas de prioridade Alta vinculadas a "Trabalho"
- **AND** a categoria e a prioridade permanecem indicadas na barra lateral

#### Scenario: Controles de filtro ficam na barra lateral

- **GIVEN** que o usuário acessa `GET /notas`
- **WHEN** a página é renderizada
- **THEN** a lista de categorias, a lista de prioridades e a ação de limpar são exibidas dentro da barra lateral
- **AND** a listagem de notas não é precedida por um card de filtros no conteúdo principal
- **AND** não há selects nem botão Filtrar

#### Scenario: Filtros não aparecem fora da listagem

- **GIVEN** que o usuário acessa o detalhe, a criação, a edição ou a exclusão de uma nota
- **WHEN** a página é renderizada
- **THEN** a barra lateral não exibe a lista de categorias, a lista de prioridades nem a ação de limpar

#### Scenario: Filtro inválido não gera erro 500

- **WHEN** o usuário acessa `GET /notas` com `categoriaId` malformado, `categoriaId` inexistente ou `prioridade` fora dos valores aceitos
- **THEN** o sistema responde com status 200
- **AND** exibe a mensagem "Categoria ou prioridade inválida. Os filtros inválidos foram ignorados."
- **AND** ignora somente os filtros inválidos e mantém a listagem dos filtros válidos

#### Scenario: Nenhum resultado para os filtros

- **GIVEN** que existe pelo menos uma nota ativa, mas nenhuma atende aos filtros informados
- **WHEN** o usuário consulta `GET /notas` com os filtros
- **THEN** a tela exibe um estado vazio com link para criar uma nota
- **AND** os filtros permanecem preservados na barra lateral

#### Scenario: Limpar filtros

- **GIVEN** que o usuário aplicou filtros na listagem de notas
- **WHEN** ele aciona "Limpar filtros" na barra lateral
- **THEN** o sistema o leva para `GET /notas` sem filtros
- **AND** a listagem volta a exibir todas as notas ativas

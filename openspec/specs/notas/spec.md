# notas Specification

## Purpose

Define o ciclo de vida das notas do NoteKeeper: criar, listar, consultar, editar, mover para a lixeira, restaurar e excluir definitivamente, com prioridade e categorias, aplicando validações, ordenação padrão e filtros combináveis.

## Requirements

### Requirement: Criação de nota

O sistema SHALL permitir criar uma nota por `GET /notas/nova` e `POST /notas/nova`, com título, descrição opcional, prioridade e zero ou mais categorias. Uma criação válida SHALL persistir a nota e redirecionar para `/notas` com a mensagem "Nota criada com sucesso.".

#### Scenario: Criação válida sem categoria

- **GIVEN** que o usuário está no formulário de criação
- **WHEN** ele envia `POST /notas/nova` com título "Revisar proposta", prioridade "Alta" e nenhuma categoria
- **THEN** a nota é criada com `CriadaEm` e `AtualizadaEm` iguais e em UTC
- **AND** o usuário é redirecionado para `/notas`
- **AND** a mensagem "Nota criada com sucesso." é exibida

#### Scenario: Criação válida com várias categorias

- **GIVEN** que existem as categorias "Trabalho" e "Estudos"
- **WHEN** o usuário envia `POST /notas/nova` com os dois identificadores selecionados
- **THEN** a nota é criada vinculada às duas categorias
- **AND** o usuário é redirecionado para `/notas` com a mensagem de sucesso

#### Scenario: Título inválido

- **GIVEN** que o usuário está no formulário de criação
- **WHEN** ele envia um título vazio, apenas com espaços ou com mais de 120 caracteres
- **THEN** a nota não é criada
- **AND** o formulário é reexibido com status 200, os dados preservados e a mensagem de erro junto ao campo de título

#### Scenario: Prioridade ausente ou inválida

- **GIVEN** que o usuário está no formulário de criação
- **WHEN** ele envia o formulário sem prioridade ou com um valor fora de "Baixa", "Media" e "Alta"
- **THEN** a nota não é criada
- **AND** o formulário é reexibido com status 200, os dados preservados e a mensagem de erro junto ao campo de prioridade

#### Scenario: Categoria inexistente na criação

- **GIVEN** que o usuário está no formulário de criação
- **WHEN** ele envia um identificador de categoria que não existe
- **THEN** a nota não é criada
- **AND** o formulário é reexibido com status 200, os dados preservados e uma mensagem informando que a categoria é inválida

### Requirement: Listagem de notas ativas e ordenação padrão

O sistema SHALL exibir em `GET /notas` somente notas com `ExcluidaEm` nulo, ordenadas por prioridade decrescente (`Alta`, depois `Media`, depois `Baixa`) e, em empate, por `CriadaEm` decrescente. A ordenação SHALL usar a prioridade do domínio, não a ordem alfabética do valor persistido. Cada item SHALL apresentar título, prioridade, categorias, data de atualização e ações de ver e editar.

#### Scenario: Listagem mostra apenas notas ativas na ordem padrão

- **GIVEN** que existem notas ativas de prioridades diferentes e uma nota na lixeira
- **WHEN** o usuário acessa `GET /notas`
- **THEN** a tela lista apenas as notas ativas
- **AND** as notas de prioridade Alta aparecem antes das de Media, que aparecem antes das de Baixa
- **AND** dentro da mesma prioridade, a nota criada mais recentemente aparece primeiro
- **AND** a nota na lixeira não é exibida

#### Scenario: Listagem sem nenhuma nota ativa

- **GIVEN** que não existe nenhuma nota ativa
- **WHEN** o usuário acessa `GET /notas`
- **THEN** a tela exibe um estado vazio com um link para criar uma nota

### Requirement: Filtros combináveis de notas

O sistema SHALL aceitar os parâmetros `categoriaId` e `prioridade` em `GET /notas` e SHALL aplicá-los de forma combinável. A tela SHALL preservar os valores selecionados após a consulta. Um valor inválido de filtro SHALL ser ignorado, exibir uma mensagem amigável e manter a listagem funcional com os filtros válidos restantes, sem erro 500.

#### Scenario: Filtro por categoria

- **GIVEN** que existem notas ativas vinculadas às categorias "Trabalho" e "Pessoal"
- **WHEN** o usuário acessa `GET /notas?categoriaId={idDeTrabalho}`
- **THEN** a tela lista apenas as notas ativas vinculadas a "Trabalho"
- **AND** o filtro de categoria permanece selecionado

#### Scenario: Filtro por prioridade

- **GIVEN** que existem notas ativas de prioridade Alta e Baixa
- **WHEN** o usuário acessa `GET /notas?prioridade=Alta`
- **THEN** a tela lista apenas as notas ativas de prioridade Alta
- **AND** o filtro de prioridade permanece selecionado

#### Scenario: Filtros combinados

- **GIVEN** que existem notas ativas vinculadas à categoria "Trabalho" com prioridades Alta e Baixa
- **WHEN** o usuário acessa `GET /notas?categoriaId={idDeTrabalho}&prioridade=Alta`
- **THEN** a tela lista apenas as notas de prioridade Alta vinculadas a "Trabalho"
- **AND** os dois filtros permanecem selecionados

#### Scenario: Filtro inválido não gera erro 500

- **WHEN** o usuário acessa `GET /notas` com `categoriaId` malformado, `categoriaId` inexistente ou `prioridade` fora dos valores aceitos
- **THEN** o sistema responde com status 200
- **AND** exibe a mensagem "Categoria ou prioridade inválida. Os filtros inválidos foram ignorados."
- **AND** ignora somente os filtros inválidos e mantém a listagem dos filtros válidos

#### Scenario: Nenhum resultado para os filtros

- **GIVEN** que existe pelo menos uma nota ativa, mas nenhuma atende aos filtros informados
- **WHEN** o usuário consulta `GET /notas` com os filtros
- **THEN** a tela exibe um estado vazio com link para criar uma nota
- **AND** os filtros permanecem preservados

### Requirement: Detalhe de nota

O sistema SHALL exibir em `GET /notas/{id}` os dados de uma nota ativa: título, descrição, prioridade, categorias, data de criação e data de atualização. Nota inexistente ou na lixeira SHALL responder com status 404.

#### Scenario: Detalhe de nota ativa

- **GIVEN** que existe uma nota ativa com descrição, prioridade e categorias
- **WHEN** o usuário acessa `GET /notas/{id}`
- **THEN** a tela exibe título, descrição, prioridade, categoria(s), `CriadaEm` e `AtualizadaEm`
- **AND** oferece as ações de editar e voltar para a lista

#### Scenario: Detalhe de nota sem categorias

- **GIVEN** que existe uma nota ativa sem categorias
- **WHEN** o usuário acessa `GET /notas/{id}`
- **THEN** a tela indica que a nota não possui categorias

#### Scenario: Nota inexistente ou na lixeira

- **WHEN** o usuário acessa `GET /notas/{id}` com um identificador inexistente ou de uma nota na lixeira
- **THEN** o sistema responde com status 404

### Requirement: Edição de nota

O sistema SHALL permitir editar uma nota ativa por `GET /notas/{id}/editar` e `POST /notas/{id}/editar`. A edição SHALL atualizar título, descrição, prioridade e vínculos com categorias, atualizar `AtualizadaEm`, preservar `CriadaEm` e redirecionar para `/notas/{id}` com a mensagem "Nota atualizada com sucesso.". Nota inexistente ou na lixeira SHALL responder com status 404.

#### Scenario: Edição válida

- **GIVEN** que existe uma nota ativa criada anteriormente
- **WHEN** o usuário envia `POST /notas/{id}/editar` com novos título, descrição, prioridade e categorias
- **THEN** os dados da nota e seus vínculos são atualizados
- **AND** `AtualizadaEm` é atualizado e `CriadaEm` permanece inalterado
- **AND** o usuário é redirecionado para `/notas/{id}` com a mensagem "Nota atualizada com sucesso."

#### Scenario: Formulário de edição preenchido

- **GIVEN** que existe uma nota ativa
- **WHEN** o usuário acessa `GET /notas/{id}/editar`
- **THEN** o formulário apresenta título, descrição, prioridade e categorias atualmente vinculadas

#### Scenario: Categoria inexistente na edição

- **GIVEN** que o usuário está editando uma nota ativa
- **WHEN** ele envia um identificador de categoria que não existe
- **THEN** a nota não é alterada
- **AND** o formulário é reexibido com status 200, os dados preservados e uma mensagem informando que a categoria é inválida

#### Scenario: Edição de nota inexistente ou na lixeira

- **WHEN** o usuário acessa `GET /notas/{id}/editar` ou envia `POST /notas/{id}/editar` com um identificador inexistente ou de uma nota na lixeira
- **THEN** o sistema responde com status 404

### Requirement: Validação, antiforgery e Post/Redirect/Get em notas

Todos os formulários de nota SHALL usar token antiforgery. Todo POST bem-sucedido SHALL redirecionar para uma rota GET. Formulários inválidos SHALL ser reexibidos com status 200, preservando os dados informados, e mensagens de sucesso ou erro SHALL ser exibidas em português do Brasil.

#### Scenario: POST sem token antiforgery

- **WHEN** uma requisição POST de criação ou edição de nota é enviada sem token antiforgery válido
- **THEN** o sistema rejeita a requisição e não altera os dados

#### Scenario: Formulário inválido preserva os dados

- **GIVEN** que o usuário preencheu o formulário de nota com um título inválido e uma descrição válida
- **WHEN** o POST é processado
- **THEN** a mesma view é retornada com status 200
- **AND** o título digitado e a descrição permanecem preenchidos
- **AND** as mensagens de validação são exibidas junto aos campos

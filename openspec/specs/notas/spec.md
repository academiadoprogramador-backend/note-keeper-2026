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

### Requirement: Exclusão de nota ativa

O sistema SHALL mover uma nota ativa para a lixeira somente após confirmação em view própria. `GET /notas/{id}/excluir` SHALL exibir o título da nota e as ações de confirmar e cancelar. `POST /notas/{id}/excluir` SHALL preencher `ExcluidaEm` e `AtualizadaEm` em UTC, remover a nota de `/notas` e redirecionar com a mensagem "Nota movida para a lixeira.". Nota inexistente ou na lixeira SHALL responder 404.

#### Scenario: Confirmação de envio para a lixeira

- **GIVEN** que existe uma nota ativa
- **WHEN** o usuário acessa `GET /notas/{id}/excluir`
- **THEN** a tela exibe o título da nota e as ações de confirmar e cancelar
- **AND** a confirmação ocorre em uma view própria, sem diálogo do navegador

#### Scenario: Exclusão de nota ativa

- **GIVEN** que existe uma nota ativa vinculada a uma categoria
- **WHEN** o usuário envia `POST /notas/{id}/excluir`
- **THEN** a nota passa a ter `ExcluidaEm` e `AtualizadaEm` preenchidos em UTC
- **AND** os vínculos com categorias são preservados
- **AND** a nota deixa de aparecer em `GET /notas`
- **AND** o usuário é redirecionado para `/notas` com a mensagem "Nota movida para a lixeira."

#### Scenario: Exclusão de nota inexistente ou já na lixeira

- **WHEN** o usuário acessa `GET /notas/{id}/excluir` ou envia `POST /notas/{id}/excluir` com um identificador inexistente ou de uma nota que já está na lixeira
- **THEN** o sistema responde com status 404
- **AND** nenhuma nota é alterada

### Requirement: Listagem da lixeira

O sistema SHALL exibir em `GET /lixeira` somente notas com `ExcluidaEm` preenchido, ordenadas pela data de exclusão decrescente. Cada item SHALL apresentar título, prioridade, categorias e data de exclusão, com as ações de restaurar e excluir definitivamente. Quando não houver notas na lixeira, a tela SHALL apresentar um estado vazio.

#### Scenario: Lixeira com notas excluídas

- **GIVEN** que existem notas ativas e notas com `ExcluidaEm` preenchido
- **WHEN** o usuário acessa `GET /lixeira`
- **THEN** a tela lista apenas as notas com `ExcluidaEm` preenchido
- **AND** a nota excluída mais recentemente aparece primeiro
- **AND** cada item exibe título, prioridade, categorias e data de exclusão
- **AND** oferece as ações de restaurar e excluir definitivamente

#### Scenario: Lixeira vazia

- **GIVEN** que não existe nenhuma nota com `ExcluidaEm` preenchido
- **WHEN** o usuário acessa `GET /lixeira`
- **THEN** a tela exibe um estado vazio explicando que não há notas na lixeira

### Requirement: Restauração de nota

O sistema SHALL restaurar uma nota da lixeira por `POST /lixeira/{id}/restaurar`, limpando `ExcluidaEm`, atualizando `AtualizadaEm` em UTC e preservando `CriadaEm` e os vínculos com categorias. A nota restaurada SHALL voltar a aparecer em `/notas`. A operação bem-sucedida SHALL redirecionar para `/lixeira` com a mensagem "Nota restaurada com sucesso.".

#### Scenario: Restauração de nota na lixeira

- **GIVEN** que existe uma nota na lixeira vinculada a categorias
- **WHEN** o usuário envia `POST /lixeira/{id}/restaurar`
- **THEN** `ExcluidaEm` passa a ser nulo e `AtualizadaEm` é atualizado em UTC
- **AND** `CriadaEm` e os vínculos com categorias são preservados
- **AND** a nota volta a aparecer em `GET /notas`
- **AND** o usuário é redirecionado para `/lixeira` com a mensagem "Nota restaurada com sucesso."

#### Scenario: Restauração de nota inexistente ou ativa

- **WHEN** o usuário envia `POST /lixeira/{id}/restaurar` com um identificador inexistente ou de uma nota ativa
- **THEN** o sistema não altera a nota
- **AND** responde com status 404 quando a nota não existe
- **AND** redireciona para `/lixeira` com a mensagem "A nota não está na lixeira." quando a nota está ativa

### Requirement: Exclusão definitiva de nota

O sistema SHALL excluir definitivamente uma nota somente após confirmação em view própria. `GET /lixeira/{id}/excluir-definitivamente` SHALL exibir título, data de exclusão e ações de confirmar e cancelar; nota ativa ou inexistente SHALL responder 404. `POST /lixeira/{id}/excluir-definitivamente` SHALL remover a nota e seus vínculos somente quando ela estiver na lixeira.

#### Scenario: Confirmação de exclusão definitiva

- **GIVEN** que existe uma nota na lixeira
- **WHEN** o usuário acessa `GET /lixeira/{id}/excluir-definitivamente`
- **THEN** a tela exibe o título, a data de exclusão e as ações de confirmar e cancelar
- **AND** informa que a ação não pode ser desfeita
- **AND** a confirmação ocorre em uma view própria, sem diálogo do navegador

#### Scenario: Exclusão definitiva de nota na lixeira

- **GIVEN** que existe uma nota na lixeira vinculada a categorias
- **WHEN** o usuário envia `POST /lixeira/{id}/excluir-definitivamente`
- **THEN** a nota e suas linhas de vínculo com categorias são removidas
- **AND** a nota não aparece mais em `/lixeira` nem em `/notas`
- **AND** o usuário é redirecionado para `/lixeira` com a mensagem "Nota excluída definitivamente."

#### Scenario: Exclusão definitiva de nota ativa é recusada

- **GIVEN** que existe uma nota ativa
- **WHEN** o usuário acessa `GET /lixeira/{id}/excluir-definitivamente` ou envia `POST /lixeira/{id}/excluir-definitivamente`
- **THEN** a nota não é removida
- **AND** o acesso GET responde com status 404
- **AND** o POST redireciona para `/notas` com a mensagem "Apenas notas na lixeira podem ser excluídas definitivamente."

#### Scenario: Exclusão definitiva de nota inexistente

- **WHEN** o usuário acessa `GET /lixeira/{id}/excluir-definitivamente` ou envia `POST /lixeira/{id}/excluir-definitivamente` com um identificador inexistente
- **THEN** o sistema responde com status 404

### Requirement: Confirmação das ações destrutivas

A interface SHALL exigir confirmação em view própria antes de mover uma nota para a lixeira e antes de excluir definitivamente uma nota. Cancelar SHALL retornar à tela anterior sem alterar a nota. A restauração SHALL ser executada sem confirmação.

#### Scenario: Confirmação em view própria para mover para a lixeira

- **GIVEN** que o usuário aciona a ação de excluir uma nota ativa
- **WHEN** a view de confirmação é exibida e o usuário confirma
- **THEN** a nota é movida para a lixeira

#### Scenario: Cancelamento da exclusão definitiva

- **GIVEN** que o usuário está na view de confirmação de exclusão definitiva
- **WHEN** o usuário cancela a operação
- **THEN** ele retorna para `/lixeira`
- **AND** a nota permanece na lixeira e nenhuma requisição de exclusão é enviada

#### Scenario: Restauração sem confirmação

- **GIVEN** que existe uma nota na lixeira
- **WHEN** o usuário envia `POST /lixeira/{id}/restaurar`
- **THEN** a nota é restaurada diretamente, sem view de confirmação

### Requirement: Antiforgery, Post/Redirect/Get e feedback da lixeira

Todas as ações POST de exclusão, restauração e exclusão definitiva SHALL usar token antiforgery. Toda operação bem-sucedida SHALL redirecionar para uma rota GET, e as mensagens de sucesso ou erro SHALL ser exibidas em português do Brasil.

#### Scenario: POST sem token antiforgery

- **WHEN** uma requisição POST de exclusão, restauração ou exclusão definitiva é enviada sem token antiforgery válido
- **THEN** o sistema rejeita a requisição e não altera os dados

#### Scenario: Redirecionamento após operação bem-sucedida

- **GIVEN** que uma operação da lixeira foi concluída com sucesso
- **WHEN** o sistema responde à requisição POST
- **THEN** a resposta redireciona para uma rota GET
- **AND** a mensagem correspondente é exibida após o redirecionamento

# Spec Delta

## ADDED Requirements

### Requirement: Exclusão de nota ativa

O sistema SHALL mover uma nota ativa para a lixeira por `POST /notas/{id}/excluir`, preenchendo `ExcluidaEm` e `AtualizadaEm` com o instante UTC. A nota SHALL deixar de aparecer em `/notas`. Nota inexistente ou já na lixeira SHALL responder com status 404. A operação bem-sucedida SHALL redirecionar para `/notas` com a mensagem "Nota movida para a lixeira.".

#### Scenario: Exclusão de nota ativa

- **GIVEN** que existe uma nota ativa vinculada a uma categoria
- **WHEN** o usuário envia `POST /notas/{id}/excluir`
- **THEN** a nota passa a ter `ExcluidaEm` e `AtualizadaEm` preenchidos em UTC
- **AND** os vínculos com categorias são preservados
- **AND** a nota deixa de aparecer em `GET /notas`
- **AND** o usuário é redirecionado para `/notas` com a mensagem "Nota movida para a lixeira."

#### Scenario: Exclusão de nota inexistente ou já na lixeira

- **WHEN** o usuário envia `POST /notas/{id}/excluir` com um identificador inexistente ou de uma nota que já está na lixeira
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

O sistema SHALL excluir definitivamente uma nota por `POST /lixeira/{id}/excluir-definitivamente` somente quando ela estiver na lixeira, removendo a nota e seus vínculos com categorias de forma irreversível. Nota inexistente SHALL responder com status 404. Nota ativa SHALL ser recusada e permanecer inalterada.

#### Scenario: Exclusão definitiva de nota na lixeira

- **GIVEN** que existe uma nota na lixeira vinculada a categorias
- **WHEN** o usuário envia `POST /lixeira/{id}/excluir-definitivamente`
- **THEN** a nota e suas linhas de vínculo com categorias são removidas
- **AND** a nota não aparece mais em `/lixeira` nem em `/notas`
- **AND** o usuário é redirecionado para `/lixeira` com a mensagem "Nota excluída definitivamente."

#### Scenario: Exclusão definitiva de nota ativa é recusada

- **GIVEN** que existe uma nota ativa
- **WHEN** o usuário envia `POST /lixeira/{id}/excluir-definitivamente`
- **THEN** a nota não é removida
- **AND** o usuário é redirecionado para `/notas` com a mensagem "Apenas notas na lixeira podem ser excluídas definitivamente."

#### Scenario: Exclusão definitiva de nota inexistente

- **WHEN** o usuário envia `POST /lixeira/{id}/excluir-definitivamente` com um identificador inexistente
- **THEN** o sistema responde com status 404

### Requirement: Confirmação das ações destrutivas

A interface SHALL solicitar confirmação antes de mover uma nota para a lixeira e antes de excluir definitivamente uma nota. Cancelar a confirmação SHALL manter a nota inalterada. A restauração SHALL ser executada sem confirmação.

#### Scenario: Confirmação antes de mover para a lixeira

- **GIVEN** que o usuário aciona a ação de excluir uma nota ativa
- **WHEN** a interface solicita confirmação e o usuário confirma
- **THEN** a nota é movida para a lixeira

#### Scenario: Cancelamento da exclusão definitiva

- **GIVEN** que o usuário aciona a ação de excluir definitivamente uma nota na lixeira
- **WHEN** a interface solicita confirmação e o usuário cancela
- **THEN** a nota permanece na lixeira e nenhuma requisição de exclusão é enviada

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

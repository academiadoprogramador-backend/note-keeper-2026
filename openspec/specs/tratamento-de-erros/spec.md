# tratamento-de-erros Specification

## Purpose

Define como o NoteKeeper responde a recursos inexistentes e erros inesperados, preservando status HTTP corretos, mensagens amigáveis e ausência de detalhes internos.

## Requirements

### Requirement: Página de recurso não encontrado

O sistema SHALL responder a recursos inexistentes com status 404 e uma página amigável que informe que o conteúdo não foi encontrado e ofereça links para voltar. A página SHALL NOT expor stack trace, nomes de tabelas, exceções ou detalhes internos. O comportamento SHALL valer para notas, categorias e lixeira.

#### Scenario: Nota inexistente ou na lixeira em rota de nota ativa

- **GIVEN** que o usuário acessa uma rota de nota ativa com um identificador inexistente ou de uma nota na lixeira
- **WHEN** o sistema não encontra o recurso
- **THEN** a resposta tem status 404
- **AND** a página exibe uma mensagem amigável informando que a nota não foi encontrada
- **AND** oferece links para voltar à lista de notas ou à lixeira

#### Scenario: Categoria inexistente

- **GIVEN** que o usuário acessa uma rota de categoria com um identificador inexistente
- **WHEN** o sistema não encontra o recurso
- **THEN** a resposta tem status 404
- **AND** a página exibe uma mensagem amigável informando que a categoria não foi encontrada
- **AND** oferece link para voltar à lista de categorias

#### Scenario: Página de 404 sem detalhes internos

- **GIVEN** que um recurso inexistente foi solicitado
- **WHEN** a página de 404 é renderizada
- **THEN** o conteúdo não contém stack trace, nomes de tabelas, mensagens de exceção ou caminhos internos
- **AND** a navegação principal continua disponível

### Requirement: Página de erro inesperado

O sistema SHALL responder a erros inesperados com status 500 e a página `/erro` genérica, sem stack trace ou detalhes internos, com link para voltar. A página SHALL informar que a operação não pôde ser concluída e orientar o usuário a tentar novamente.

#### Scenario: Acesso à página de erro

- **WHEN** o usuário acessa `GET /erro`
- **THEN** a resposta tem status 500
- **AND** a página exibe a mensagem genérica de erro
- **AND** oferece link para voltar ao início

#### Scenario: Exceção não tratada durante uma requisição

- **GIVEN** que uma requisição provoca uma exceção não tratada
- **WHEN** o sistema responde ao usuário
- **THEN** a resposta tem status 500
- **AND** o conteúdo é a página genérica de erro
- **AND** nenhum stack trace ou detalhe interno é exibido

#### Scenario: Erro esperado não é tratado como inesperado

- **GIVEN** que uma entrada inválida ou um conflito esperado ocorre
- **WHEN** o sistema responde
- **THEN** a resposta não é a página de erro inesperado
- **AND** o usuário recebe feedback específico do problema

### Requirement: Tratamento consistente de erros esperados

O sistema SHALL manter entradas inválidas e conflitos esperados dentro do fluxo normal da interface. Formulários inválidos SHALL retornar status 200 com os dados preservados e erros por campo; conflitos e operações recusadas SHALL exibir mensagem amigável e SHALL NOT retornar 500 nem a página de erro inesperado.

#### Scenario: Formulário inválido preserva os dados

- **GIVEN** que o usuário enviou um formulário com um campo obrigatório inválido
- **WHEN** o sistema valida a entrada
- **THEN** a mesma view é retornada com status 200
- **AND** os dados válidos informados permanecem preenchidos
- **AND** as mensagens de validação são exibidas junto aos campos

#### Scenario: Conflito de categoria exibe mensagem específica

- **GIVEN** que já existe uma categoria com o mesmo título normalizado
- **WHEN** o usuário tenta criar ou renomear uma categoria
- **THEN** a operação é recusada
- **AND** a mensagem "Já existe uma categoria com este título." é exibida
- **AND** a resposta não é a página de erro inesperado

#### Scenario: Operação de lixeira recusada exibe mensagem amigável

- **GIVEN** que o usuário tenta excluir definitivamente uma nota ativa
- **WHEN** o sistema recusa a operação
- **THEN** a nota não é removida
- **AND** o usuário recebe a mensagem de conflito definida para o fluxo
- **AND** a resposta não tem status 500

### Requirement: Registro de erros inesperados

Erros inesperados SHALL ser registrados em log estruturado com contexto suficiente para diagnóstico, incluindo método e caminho da requisição, sem registrar conteúdo integral de notas, senhas, connection strings ou outros dados sensíveis. O usuário SHALL receber apenas a página genérica.

#### Scenario: Exceção inesperada é registrada com contexto

- **GIVEN** que uma requisição provoca uma exceção não tratada
- **WHEN** o sistema trata o erro
- **THEN** um registro de erro é emitido com a exceção, o método HTTP e o caminho solicitado
- **AND** o registro não contém o conteúdo integral de notas nem credenciais

#### Scenario: Erro esperado não gera registro de erro inesperado

- **GIVEN** que um formulário inválido ou um conflito esperado ocorre
- **WHEN** o sistema responde com feedback de validação ou conflito
- **THEN** nenhum registro de erro inesperado é emitido para esse caso

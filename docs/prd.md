# NoteKeeper — Planejamento de Produto

- **Status:** rascunho para revisão
- **Versão:** 0.5
- **Data:** 24/11/2026
- **Escopo deste documento:** produto, domínio e experiência do MVP
- **Documento relacionado:** [Decisões técnicas](tdd.md)

> Arquitetura, stack, persistência, segurança, convenções de código e testes estão
> centralizados em [tdd.md](tdd.md). Este documento
> cobre o comportamento do produto e as decisões que afetam o usuário.

---

## 1. Visão

NoteKeeper é uma aplicação web para criar e organizar anotações pessoais. Cada nota
tem título, descrição e prioridade, e pode ser associada a zero ou mais categorias.
As categorias servem tanto para organização quanto para filtrar a lista de notas.

O MVP é uma aplicação **ASP.NET Core MVC com Razor Views**, renderizada no servidor,
sem API pública e sem frontend separado. Não haverá autenticação: existe um único
usuário implícito. O objetivo é validar o modelo de domínio e os fluxos principais
antes de investir em multiusuário e recursos avançados.

### Problema

Listas de tarefas e blocos de notas genéricos não ajudam a separar o que é urgente do
que é apenas um lembrete. O NoteKeeper combina prioridade explícita com categorias
simples, permitindo responder rapidamente: "o que é mais importante agora?" e
"o que tenho anotado sobre determinado assunto?".

### Proposta de valor

- Registro rápido de notas com prioridade clara (Baixa, Média, Alta).
- Organização livre por categorias, sem obrigatoriedade.
- Filtro direto por categoria e prioridade na própria tela de listagem.
- Exclusão com lixeira e restauração, reduzindo perda acidental.
- Interface simples, navegável e responsiva, sem dependência de JavaScript complexo.

### Métricas de sucesso do MVP

- Criar, editar, filtrar, excluir e restaurar notas pela interface, sem erros de domínio.
- Categorias com títulos únicos e consistentes.
- Cobertura de testes nos fluxos críticos de notas e categorias.
- Navegação completa sem chamadas a uma API externa.
- Formulários com validação e mensagens de feedback claras.
- Interface e mensagens em português do Brasil.

---

## 2. Personas e cenários

### Persona principal

**Usuário individual** que mantém anotações pessoais e profissionais e quer
priorizar o que precisa de atenção.

### Cenários de uso

1. Criar uma nota "Revisar proposta do cliente" com prioridade Alta e categoria
   "Trabalho".
2. Consultar apenas as notas de "Trabalho" para preparar uma reunião.
3. Filtrar notas de prioridade Alta para decidir o que fazer primeiro.
4. Excluir uma nota antiga, perceber o engano e restaurá-la da lixeira.
5. Renomear uma categoria sem perder os vínculos com as notas.

---

## 3. Escopo

### 3.1 Dentro do MVP

- CRUD de notas por telas Razor (criar, listar, consultar, editar e excluir).
- CRUD de categorias por telas Razor.
- Associação de zero ou mais categorias por nota, via checkboxes.
- Filtro de notas por uma categoria (`categoriaId`).
- Filtro de notas por prioridade (`prioridade`).
- Lixeira: exclusão lógica, listagem, restauração e exclusão definitiva.
- Validação de entrada e mensagens de feedback claras.
- Confirmação para ações destrutivas.
- Migrações de banco e dados de exemplo para desenvolvimento.
- Qualidade assegurada por testes nos fluxos críticos.
- Interface e mensagens em português do Brasil.

### 3.2 Fora do MVP

- Autenticação, autorização e multiusuário.
- API pública em JSON; a aplicação é server-rendered.
- SPA ou frontend separado.
- Compartilhamento de notas ou categorias.
- Busca textual, paginação e ordenação configurável pelo usuário.
- Editor rich text ou Markdown.
- Anexos, lembretes, notificações e histórico de alterações.
- Aplicativo mobile.
- Auditoria, i18n e conformidade WCAG completa.

### 3.3 Premissas

- Um único usuário implícito; nenhuma coluna de proprietário será criada agora.
- A interface é renderizada no servidor com Razor Views e Bootstrap 5.
- Não haverá API pública; a comunicação ocorre por formulários HTML e navegação.
- O fluxo básico funciona sem JavaScript; scripts apenas melhoram confirmações e validação.
- Datas são exibidas no fuso local configurado.
- O idioma da interface e das mensagens é português do Brasil.
- Decisões de arquitetura, banco, segurança e convenções estão no documento técnico.

---

## 4. Modelo de domínio

### 4.1 Entidades

#### Nota

| Campo          | Tipo                     | Regras                                              |
| -------------- | ------------------------ | --------------------------------------------------- |
| `Id`           | `Guid`                   | Gerado no cadastro; chave primária                   |
| `Titulo`       | `string`                 | Obrigatório, 1–120 caracteres após `Trim`            |
| `Descricao`    | `string?`                | Opcional, até 2.000 caracteres                      |
| `Prioridade`   | `PrioridadeNota`         | Obrigatório; Baixa, Média ou Alta                    |
| `CriadaEm`     | `DateTime` (UTC)         | Definido na criação, imutável                       |
| `AtualizadaEm` | `DateTime` (UTC)         | Atualizado em qualquer alteração ou restauração      |
| `ExcluidaEm`   | `DateTime?` (UTC)        | `null` = ativa; preenchido = na lixeira              |
| `Categorias`   | `ICollection<Categoria>` | Zero ou mais categorias                             |

#### Categoria

| Campo               | Tipo                 | Regras                                                |
| ------------------- | -------------------- | ----------------------------------------------------- |
| `Id`                | `Guid`               | Gerado no cadastro; chave primária                     |
| `Titulo`            | `string`             | Obrigatório, 1–60 caracteres após `Trim`               |
| `TituloNormalizado` | `string`             | `Titulo` em maiúsculas, usado para unicidade           |
| `CriadaEm`          | `DateTime` (UTC)     | Definido na criação                                    |
| `AtualizadaEm`      | `DateTime` (UTC)     | Atualizado ao renomear                                 |
| `Notas`             | `ICollection<Nota>`  | Notas vinculadas, incluindo as que estão na lixeira    |

#### NotaCategoria (tabela de junção)

| Campo         | Tipo   | Regras                                     |
| ------------- | ------ | ------------------------------------------ |
| `NotaId`      | `Guid` | FK para `Notas`, `ON DELETE CASCADE`       |
| `CategoriaId` | `Guid` | FK para `Categorias`, `ON DELETE RESTRICT` |

Chave primária composta: `(NotaId, CategoriaId)`.

### 4.2 Enum de prioridade

```csharp
/// <summary>
/// Níveis de prioridade disponíveis para uma nota.
/// </summary>
public enum PrioridadeNota
{
    /// <summary>Prioridade baixa.</summary>
    Baixa = 1,

    /// <summary>Prioridade média.</summary>
    Media = 2,

    /// <summary>Prioridade alta.</summary>
    Alta = 3
}
```

- Rótulos exibidos na interface: `Baixa` → "Baixa", `Media` → "Média", `Alta` → "Alta".
- Ordenação padrão: `Alta` → `Media` → `Baixa`; empate pela data de criação mais recente.
- No filtro por query string, os valores técnicos são `Baixa`, `Media` e `Alta`.

### 4.3 Diagrama de relacionamento

```text
Nota 1 ──── * NotaCategoria * ──── 1 Categoria
```

Uma nota pode ter zero categorias. Uma categoria pode estar em várias notas.

---

## 5. Regras de negócio

### Notas

1. Título e prioridade são obrigatórios; descrição é opcional.
2. Ao criar ou editar, todas as categorias selecionadas devem existir; caso contrário,
   o formulário exibe erro e a nota não é salva.
3. Uma nota pode ter zero categorias, mas não pode repetir a mesma categoria.
4. Notas na lixeira não aparecem na listagem padrão, não podem ser editadas e não
   podem receber novas categorias. Elas podem ser restauradas ou excluídas
   definitivamente.
5. Excluir uma nota ativa move para a lixeira (`ExcluidaEm` preenchido).
6. Restaurar limpa `ExcluidaEm` e atualiza `AtualizadaEm`; os vínculos com categorias
   são preservados.
7. Excluir definitivamente remove a nota e seus vínculos. A operação só é permitida
   para notas que já estão na lixeira.
8. A lixeira não expira automaticamente no MVP; a exclusão definitiva é manual.

### Categorias

1. O título é obrigatório, único e comparado sem diferenciar maiúsculas/minúsculas.
2. O título é normalizado (`Trim` + espaços internos colapsados) antes de salvar e
   comparar.
3. Renomear para um título já usado por outra categoria exibe erro de conflito no
   formulário e não altera a categoria.
4. Excluir uma categoria com qualquer nota vinculada — inclusive notas na lixeira —
   é recusado com uma mensagem explicativa.
5. Para excluir a categoria, o usuário deve remover o vínculo de todas as notas ou
   excluir definitivamente as notas da lixeira.
6. A restrição inclui notas na lixeira porque a restauração precisa manter os
   vínculos íntegros.

### Validação e feedback

- Campos obrigatórios e limites de tamanho são validados antes de salvar.
- Formulários inválidos retornam com os dados preenchidos e erros junto aos campos.
- Operações concluídas exibem mensagem de sucesso.
- Ações destrutivas exigem confirmação em view própria.
- Recursos inexistentes exibem uma página amigável.
- Erros inesperados exibem uma página genérica, sem detalhes internos.

---

## 6. Histórias de usuário e critérios de aceite

### US-01 — Criar nota

**Como** usuário, **quero** criar uma nota com título, descrição e prioridade,
**para** registrar algo que preciso lembrar.

- [ ] `GET /notas/nova` exibe o formulário com título, descrição, prioridade e categorias.
- [ ] Título vazio ou acima de 120 caracteres exibe erro e não salva.
- [ ] Prioridade ausente ou inválida exibe erro e não salva.
- [ ] Categoria inexistente exibe erro e não salva.
- [ ] `POST /notas/nova` com dados válidos cria a nota, redireciona para `/notas` e
      mostra "Nota criada com sucesso.".
- [ ] É possível criar uma nota sem nenhuma categoria.
- [ ] É possível criar uma nota com várias categorias.

### US-02 — Listar e filtrar notas

**Como** usuário, **quero** listar minhas notas e filtrá-las por categoria ou
prioridade, **para** focar no que importa.

- [ ] `GET /notas` exibe apenas notas ativas.
- [ ] `GET /notas?categoriaId={id}` exibe notas daquela categoria.
- [ ] `GET /notas?prioridade=Alta` exibe apenas notas de prioridade Alta.
- [ ] Os dois filtros podem ser combinados na mesma consulta.
- [ ] O formulário de filtro mantém os valores selecionados após a consulta.
- [ ] Ordenação padrão: prioridade decrescente e, em empate, `CriadaEm` decrescente.
- [ ] Quando não há resultados, a tela exibe um estado vazio com link para criar nota.
- [ ] Categoria ou prioridade inválida exibe mensagem amigável.

### US-03 — Editar nota

**Como** usuário, **quero** editar uma nota, **para** corrigir ou atualizar seu
conteúdo e suas categorias.

- [ ] `GET /notas/{id}/editar` exibe o formulário preenchido.
- [ ] `POST /notas/{id}/editar` atualiza título, descrição, prioridade e categorias.
- [ ] Nota inexistente ou na lixeira exibe 404.
- [ ] Categorias inexistentes exibem erro e não alteram a nota.
- [ ] `AtualizadaEm` é atualizado; `CriadaEm` permanece inalterado.
- [ ] Após salvar, o usuário é redirecionado para `/notas/{id}` com mensagem de sucesso.

### US-04 — Excluir e restaurar nota

**Como** usuário, **quero** mover notas para a lixeira e restaurá-las, **para**
recuperar exclusões acidentais.

- [ ] `GET /notas/{id}/excluir` exibe a confirmação em view própria antes de mover para a lixeira.
- [ ] `POST /notas/{id}/excluir` move a nota ativa para a lixeira e redireciona para `/notas`.
- [ ] A nota deixa de aparecer em `GET /notas`.
- [ ] `GET /lixeira` lista apenas notas na lixeira, com data de exclusão.
- [ ] `POST /lixeira/{id}/restaurar` restaura a nota e retorna para `/lixeira`.
- [ ] Restaurar uma nota que não está na lixeira exibe 404.
- [ ] `GET /lixeira/{id}/excluir-definitivamente` exibe a confirmação em view própria.
- [ ] `POST /lixeira/{id}/excluir-definitivamente` remove a nota e seus vínculos.
- [ ] Excluir definitivamente uma nota ativa é recusado e exibe mensagem de conflito.
- [ ] As duas ações destrutivas pedem confirmação em view própria, sem diálogo do navegador.

### US-05 — Gerenciar categorias

**Como** usuário, **quero** criar, listar, renomear e excluir categorias, **para**
organizar minhas notas.

- [ ] `GET /categorias` lista categorias com a contagem de notas.
- [ ] `GET /categorias/nova` exibe o formulário de criação.
- [ ] `POST /categorias/nova` com título válido cria a categoria e redireciona para a lista.
- [ ] Título duplicado (case-insensitive) exibe erro e não cria a categoria.
- [ ] `GET /categorias/{id}/editar` exibe o formulário preenchido.
- [ ] `POST /categorias/{id}/editar` renomeia e atualiza `AtualizadaEm`.
- [ ] `GET /categorias/{id}/excluir` exibe a confirmação com o título e bloqueia
      quando houver notas vinculadas.
- [ ] `POST /categorias/{id}/excluir` sem notas vinculadas remove a categoria.
- [ ] `POST /categorias/{id}/excluir` com notas vinculadas é recusado e exibe
      mensagem informando quantas notas impedem a exclusão.

---

## 7. Rotas e telas da aplicação (MVC)

Rotas amigáveis em português. A nomenclatura de controllers, actions, models e
views segue as convenções definidas no [documento de decisões técnicas](tdd.md).
Todas as rotas com `{id}` usam restrição `guid`.

### 7.1 Mapa de rotas

| Método | Rota                                    | Controller / Action                | Resultado                                      |
| ------ | --------------------------------------- | ---------------------------------- | ---------------------------------------------- |
| `GET`  | `/`                                     | `Inicio / Index`                   | Redireciona para `/notas`                      |
| `GET`  | `/notas`                                | `Notas / Index`                    | Lista de notas ativas com filtros              |
| `GET`  | `/notas/nova`                           | `Notas / Criar` (GET)              | Formulário de criação                          |
| `POST` | `/notas/nova`                           | `Notas / Criar` (POST)             | Cria nota e redireciona para `/notas`          |
| `GET`  | `/notas/{id}`                           | `Notas / Detalhes`                 | Detalhe da nota ativa                          |
| `GET`  | `/notas/{id}/editar`                    | `Notas / Editar` (GET)             | Formulário de edição                           |
| `POST` | `/notas/{id}/editar`                    | `Notas / Editar` (POST)            | Atualiza nota e redireciona para o detalhe     |
| `GET`  | `/notas/{id}/excluir`                   | `Notas / Excluir` (GET)            | Confirmação de envio para a lixeira            |
| `POST` | `/notas/{id}/excluir`                   | `Notas / ExcluirConfirmado`        | Move para a lixeira                            |
| `GET`  | `/lixeira`                              | `Lixeira / Index`                  | Lista de notas na lixeira                      |
| `POST` | `/lixeira/{id}/restaurar`               | `Lixeira / Restaurar`              | Restaura nota                                  |
| `GET`  | `/lixeira/{id}/excluir-definitivamente` | `Lixeira / ExcluirDefinitivamente` (GET) | Confirmação de exclusão definitiva       |
| `POST` | `/lixeira/{id}/excluir-definitivamente` | `Lixeira / ExcluirDefinitivamenteConfirmado` | Remove nota em definitivo          |
| `GET`  | `/categorias`                           | `Categorias / Index`               | Lista de categorias com contagem de notas      |
| `GET`  | `/categorias/nova`                      | `Categorias / Criar` (GET)         | Formulário de criação                          |
| `POST` | `/categorias/nova`                      | `Categorias / Criar` (POST)        | Cria categoria e redireciona                   |
| `GET`  | `/categorias/{id}/editar`               | `Categorias / Editar` (GET)        | Formulário de edição                           |
| `POST` | `/categorias/{id}/editar`               | `Categorias / Editar` (POST)       | Renomeia categoria e redireciona               |
| `GET`  | `/categorias/{id}/excluir`              | `Categorias / Excluir` (GET)       | Confirmação de exclusão de categoria           |
| `POST` | `/categorias/{id}/excluir`              | `Categorias / Excluir` (POST)      | Exclui categoria vazia                         |
| `GET`  | `/erro`                                 | `Inicio / Erro`                    | Página de erro genérica                        |

### 7.2 Filtros de `GET /notas`

| Parâmetro     | Tipo        | Obrigatório | Observação                                   |
| ------------- | ----------- | ----------- | -------------------------------------------- |
| `categoriaId` | `Guid`      | Não         | Filtra por uma única categoria               |
| `prioridade`  | Enumeração  | Não         | Valores técnicos: `Baixa`, `Media` ou `Alta` |

Sem paginação no MVP: a tela lista todas as notas que atendem ao filtro. A
categoria e a prioridade são escolhidas por links na barra lateral; não há
selects nem botão Filtrar, e "Limpar filtros" remove ambos.

### 7.3 Campos dos formulários

**Nota**

| Campo      | Controle           | Obrigatório | Regras                                  |
| ---------- | ------------------ | ----------- | --------------------------------------- |
| Título     | `input[type=text]` | Sim         | 1–120 caracteres                        |
| Descrição  | `textarea`         | Não         | Até 2.000 caracteres                    |
| Prioridade | `select`           | Sim         | Baixa, Média ou Alta                    |
| Categorias | Checkboxes         | Não         | Zero ou mais categorias existentes      |

**Categoria**

| Campo  | Controle           | Obrigatório | Regras                                  |
| ------ | ------------------ | ----------- | --------------------------------------- |
| Título | `input[type=text]` | Sim         | 1–60 caracteres, único case-insensitive |

### 7.4 Mensagens de feedback

| Situação                       | Mensagem                                                   |
| ------------------------------ | ---------------------------------------------------------- |
| Nota criada                    | "Nota criada com sucesso."                                 |
| Nota atualizada                | "Nota atualizada com sucesso."                             |
| Nota movida para a lixeira     | "Nota movida para a lixeira."                              |
| Nota restaurada                | "Nota restaurada com sucesso."                             |
| Nota excluída definitivamente  | "Nota excluída definitivamente."                           |
| Categoria criada               | "Categoria criada com sucesso."                            |
| Categoria atualizada           | "Categoria atualizada com sucesso."                        |
| Categoria excluída             | "Categoria excluída com sucesso."                          |
| Categoria com notas            | "Não é possível excluir: existem N nota(s) vinculada(s)."  |
| Categoria duplicada            | "Já existe uma categoria com este título."                 |
| Formulário inválido            | Erros por campo, acima do formulário e junto ao campo       |
| Recurso inexistente            | Página 404 com link para voltar                            |

### 7.5 Comportamento das telas

- **Listagem de notas:** filtros na barra lateral, com categorias por clique e
  prioridades em chips coloridos, e cards com título, prioridade, categorias,
  data de atualização e ações (ver, editar, excluir). Botão "Nova nota".
- **Formulário de nota:** categorias em checkboxes, prioridade em select, botões
  "Salvar" e "Cancelar".
- **Detalhe da nota:** título, descrição, prioridade, categorias e datas; ações de
  editar e excluir.
- **Confirmação de exclusão de nota:** view própria com título, categorias e ações
  de confirmar e cancelar; a exclusão definitiva também informa a data de exclusão
  e que a ação não pode ser desfeita.
- **Lixeira:** lista com data de exclusão, ação "Restaurar" e link para a view de
  confirmação da exclusão definitiva.
- **Categorias:** lista com título, quantidade de notas e ações; formulários simples
  de criação e edição; confirmação de exclusão em página própria, com bloqueio e
  quantidade de notas quando houver vínculos.
- **Navegação principal:** Notas, Categorias e Lixeira em barra lateral, com top
  app bar e navigation drawer no padrão Material Design 3. A listagem de notas
  exibe abaixo de Categorias a lista de categorias por quantidade de notas e a
  lista de prioridades com chips coloridos.
- **Sistema visual:** tokens MD3 de cor, tipografia, forma, elevação, estado e
  movimento; Roboto e Material Symbols servidos localmente, sem CDN.
- **Listagens de notas e lixeira:** cards do Material Design 3 inspirados no
  Google Keep em todas as larguras, com título, prioridade, categorias, data e
  ações; a listagem de categorias permanece em tabela contida em contêiner rolável.
- **Ícones de ação:** Material Symbols local, com o mesmo ícone para o mesmo
  conceito e sem CDN. Ações compactas de cards e tabelas mostram apenas o ícone,
  com `title` e `aria-label`; ações primárias mantêm ícone e texto.
- **Ações dos cards:** ocultas até o hover (desktop), foco por teclado ou
  toque/seleção (mobile), sem deslocar o layout e com fechamento ao tocar fora ou
  pressionar `Escape`.
- **Tema claro/escuro:** controle no topo com ícone e nome acessível; a escolha
  fica salva no navegador, a primeira visita segue a preferência do sistema e o
  tema é aplicado antes do conteúdo, sem flash.
- **Contraste e identidade:** texto, links, bordas, foco e chips mantêm contraste
  nos dois temas, preservando os cards do Material Design 3 e a paleta de
  prioridades.
- **Responsividade:** layout utilizável em desktop e mobile, com cards em grade no
  desktop e uma coluna no mobile, sem rolagem horizontal da página.
- **Prioridade:** badges com cores distintas (Alta, Média e Baixa).
- **Datas:** exibidas no fuso horário configurado, no formato `dd/MM/yyyy HH:mm`.
- **Acessibilidade básica:** link para pular a navegação, foco visível, erros
  associados aos campos e mensagens de feedback anunciadas.
- **Estado vazio:** texto explicativo e chamada para a ação principal.

---

## 8. Decisões de produto

| # | Decisão                                                        | Justificativa                                                              | Implementação |
| - | -------------------------------------------------------------- | -------------------------------------------------------------------------- | ------------- |
| 1 | Prioridade fixa em três níveis: Baixa, Média e Alta             | Simples de entender, ordenar e exibir; cobre o caso de uso.                | TD-05         |
| 2 | Filtro por uma categoria por vez                                | Atende ao requisito inicial com contrato previsível.                       | TD-08         |
| 3 | Lixeira com restauração e exclusão definitiva manual            | Reduz perda acidental sem aumentar o escopo com expiração automática.      | TD-06         |
| 4 | Sem paginação no MVP                                            | O volume inicial é baixo; a paginação pode ser adicionada depois.          | TD-08         |
| 5 | Título de categoria único, sem diferenciar maiúsculas/minúsculas | Evita categorias visualmente duplicadas e filtros ambíguos.                | TD-07         |
| 6 | Bloquear exclusão de categoria com notas vinculadas             | Preserva vínculos e evita perda silenciosa de organização.                 | TD-07         |
| 7 | Sem autenticação ou multiusuário no MVP                         | Permite validar o domínio antes de investir em identidade e isolamento.    | TD-04         |
| 8 | Interface e mensagens em português do Brasil                    | Alinha o produto ao público e ao time.                                     | TD-12         |
| 9 | Notas e lixeira em cards Material 3, com ícones de ação locais | Melhora a leitura, a responsividade e o reconhecimento das ações.          | TD-01         |
| 10 | Datas exibidas no fuso horário configurado                     | Mantém a experiência consistente com o fuso local do usuário.              | TD-01, TD-09  |

> Os identificadores `TD-xx` referenciam as decisões correspondentes em
> [tdd.md](tdd.md).

---

## 9. Questões de produto em aberto

| # | Questão                          | Opções / impacto                                                              | Responsável |
| - | -------------------------------- | ----------------------------------------------------------------------------- | ----------- |
| 1 | Política de retenção da lixeira  | Manual no MVP; avaliar expurgo automático após 30/60/90 dias                  | Produto     |
| 2 | Paginação e busca textual        | Adicionar `pagina`/`tamanhoPagina` e `busca` em uma segunda fase              | Produto     |
| 3 | Migração para multiusuário       | Adicionar proprietário e isolamento por usuário em todas as consultas         | Produto     |
| 4 | Limites de texto                 | Validar se 120/2.000/60 caracteres são adequados à experiência real           | Produto     |
| 5 | Ordenação configurável           | Oferecer escolha de ordenação na tela em vez de ordem fixa                    | Produto     |
| 6 | Contagem de notas por categoria  | Implementação atual conta apenas notas ativas (proposta); decidir se inclui a lixeira | Produto     |
| 7 | Datas e fuso horário             | Confirmar fuso padrão e se o usuário poderá alterá-lo                         | Produto     |
| 8 | Acessibilidade e i18n            | Definir metas de acessibilidade e se haverá outros idiomas                    | Produto     |

> Questões técnicas em aberto estão na seção 11 de
> [tdd.md](tdd.md).

---

## 10. Roadmap de entrega

Sequência única de entrega, com as mesmas fases do
[roadmap de implementação](tdd.md#12-roadmap-de-implementação) técnico.
Aqui o foco é o resultado percebido pelo usuário; entregáveis, dependências e
critérios de saída detalhados estão no documento técnico.

| Fase | Nome                    | Resultado para o usuário                                         | Marco | Status    | Registro |
| ---- | ----------------------- | ---------------------------------------------------------------- | ----- | --------- | -------- |
| 0    | Fundação                | Ambiente e solução prontos para desenvolver, sem telas de negócio | M0    | Concluída | Implementada antes do fluxo OpenSpec |
| 1    | Domínio e persistência  | Regras de notas, categorias e lixeira garantidas e persistidas    | M1    | Concluída | Implementada antes do fluxo OpenSpec |
| 2    | Categorias              | Criar, listar, renomear e excluir categorias com segurança        | M2    | Concluída | `2026-12-01-fase-2-categorias` |
| 3    | Notas                   | Criar, consultar, editar e filtrar notas                          | M3    | Concluída | `2026-12-03-fase-3-notas` |
| 4    | Lixeira                 | Excluir, restaurar e excluir definitivamente notas                | M4    | Concluída | `2026-12-03-fase-4-lixeira` |
| 5    | Qualidade e experiência | Interface validada, erros tratados e uso em desktop e mobile      | M5    | Concluída | `2026-12-08-fase-5-qualidade-experiencia` |
| 5.1  | Tema claro/escuro (incremento) | Alternar tema preservando identidade visual e contraste    | M5    | Concluída | `2026-12-08-fase-5-tema-claro-escuro` |
| 5.2  | Navegação lateral e filtros (incremento) | Navegar pela barra lateral e filtrar notas no mesmo lugar | M5    | Concluída | `2026-12-08-fase-5-sidebar-navegacao-filtros` |
| 5.3  | Design Material 3 (incremento) | Alinhar a interface ao MD3 e aproximar a experiência do Google Keep | M5 | Concluída | `fase-5-material-design-3` (arquivo pendente) |
| 6    | Operação e entrega      | MVP testado, documentado e pronto para demonstração               | M6    | Pendente  | — |

> O tema claro/escuro, a navegação lateral e o design Material 3 são os
> incrementos 5.1, 5.2 e 5.3 da Fase 5; a Fase 6 (Operação e entrega) permanece
> pendente. O roadmap detalhado, com entregáveis e critérios de saída, está na
> seção 12 do documento técnico.
>
> As histórias de usuário US-01 a US-05 são entregues nas fases 2, 3 e 4, conforme a
> rastreabilidade da seção 12.3 do documento técnico.
>
> **Evoluções pós-MVP:** autenticação/multiusuário, paginação, busca textual,
> anexos, retenção automática e demais itens em aberto formam um backlog não
> numerado, sem prazo e sem compromisso de sequência; não são fases.

---

## 11. Critérios de aceite do MVP

O MVP é considerado concluído quando:

- [ ] Todas as rotas e telas da seção 7 estão implementadas e navegáveis.
- [ ] As regras da seção 5 estão cobertas por testes automatizados.
- [ ] É possível criar uma nota sem categoria e uma nota com várias categorias.
- [ ] É possível filtrar notas por categoria e por prioridade, inclusive combinando.
- [ ] Notas excluídas vão para a lixeira, podem ser restauradas e excluídas em definitivo.
- [ ] Categorias duplicadas são rejeitadas e categorias com notas não podem ser excluídas.
- [ ] Formulários exibem validação e preservam os dados quando há erro.
- [ ] O layout é utilizável em desktop e mobile.
- [ ] Os critérios técnicos de conclusão da seção 13 de
      [tdd.md](tdd.md) foram atendidos.

---

## 12. Glossário

- **Nota ativa:** nota com `ExcluidaEm = null`.
- **Lixeira:** conjunto de notas com `ExcluidaEm` preenchido.
- **TituloNormalizado:** versão do título da categoria usada para comparação case-insensitive.
- **Categoria vazia:** categoria sem nenhuma nota vinculada, ativa ou na lixeira.
- **Exclusão física:** remoção definitiva da linha no banco.
- **Exclusão lógica:** remoção via `ExcluidaEm`, usada ao mover para a lixeira.
- **Prioridade:** nível de importância da nota (Baixa, Média ou Alta).

---

## 13. Documentos relacionados

- [Decisões técnicas](tdd.md): arquitetura, stack, persistência,
  segurança, convenções de código, testes e infraestrutura.
- Este documento e o técnico devem ser atualizados em conjunto quando uma decisão
  afetar produto e implementação.

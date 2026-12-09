# Proposal

## Why

A interface atual usa a identidade visual padrão do Bootstrap, com cards estilo
post-it e uma paleta própria que divergem do padrão visual do Google Keep. O
incremento 5.3 da Fase 5 alinha o NoteKeeper ao Material Design 3 (MD3) para
entregar uma aparência mais próxima do Keep, sem alterar funcionalidades nem
introduzir um novo framework de componentes.

## What Changes

- Adotar os tokens do Material Design 3 sobre o Bootstrap 5 existente: papéis de
  cor, escala tipográfica, formas, elevação, camadas de estado e movimento.
- Aplicar o novo sistema visual em todas as telas: casco, navegação lateral,
  notas, categorias, lixeira, filtros, formulários, detalhes, estados vazios,
  mensagens de feedback, erro e página não encontrada.
- Restilizar os cards de notas e lixeira no padrão MD3/Keep: superfícies tonais
  com cantos arredondados, elevação sutil no hover e ações em botões de ícone,
  mantendo a grade responsiva atual.
- Trocar a iconografia para Material Symbols e a tipografia para Roboto, ambas
  servidas localmente pela aplicação, sem CDN.
- Manter os temas claro e escuro com esquemas de cor MD3 completos e contraste
  AA, preservando a alternância, a persistência e a aplicação sem flash.
- Manter os comportamentos existentes: navegação, offcanvas, filtros, foco
  visível, acessibilidade, fallback sem JavaScript e preferência por movimento
  reduzido.
- **Fora de escopo:** grade masonry, botão flutuante (FAB), barra de busca,
  paleta de cores por nota e qualquer nova funcionalidade de domínio. Nenhuma
  alteração em rotas, controllers, ViewModels, domínio, banco ou APIs.

## Capabilities

### New Capabilities

- `sistema-visual`: tokens do Material Design 3, tipografia Roboto, Material
  Symbols locais, formas, elevação, camadas de estado e movimento aplicados aos
  componentes da interface.

### Modified Capabilities

- `experiencia-do-usuario`: cards de notas e lixeira, badges de prioridade,
  ícones de ação e estados vazios passam a seguir o sistema visual MD3, mantendo
  acessibilidade, responsividade e revelação de ações sob demanda.
- `navegacao`: barra superior e navegação lateral adotam os padrões visuais MD3
  de top app bar, navigation drawer, indicador de item ativo e camadas de
  estado, sem alterar estrutura, responsividade ou acessibilidade.
- `tema-claro-escuro`: os temas claro e escuro passam a usar os esquemas de cor
  do MD3 por papéis, preservando contraste, identidade e funcionamento sem
  JavaScript.

## Impact

- `src/NoteKeeper.Web/Views/**` (ícones e classes visuais das telas e do layout).
- `src/NoteKeeper.Web/wwwroot/css/site.css` e
  `src/NoteKeeper.Web/Views/Shared/_Layout.cshtml.css` (tokens e componentes).
- `src/NoteKeeper.Web/wwwroot/lib/` (novos assets locais de Roboto e Material
  Symbols; remoção do uso de Bootstrap Icons).
- `tests/NoteKeeper.TestesIntegracao/Web/**` (asserções de markup, ícones,
  assets e tokens).
- `docs/tdd.md`, `docs/prd.md` e `README.md` (registro do incremento 5.3).
- Sem novas dependências de runtime, migrações ou mudanças de contrato.

using Microsoft.AspNetCore.Mvc;
using NoteKeeper.Aplicacao.Categorias;
using NoteKeeper.Aplicacao.Notas;
using NoteKeeper.Dominio.Enums;
using NoteKeeper.Dominio.Excecoes;
using NoteKeeper.Web.ViewModels;

namespace NoteKeeper.Web.Controllers;

/// <summary>
/// Controller responsável pelo gerenciamento de notas ativas.
/// </summary>
[Route("notas")]
public sealed class NotasController : Controller
{
    /// <summary>Mensagem exibida quando algum filtro informado é inválido.</summary>
    public const string MensagemFiltroInvalido =
        "Categoria ou prioridade inválida. Os filtros inválidos foram ignorados.";

    private const string MensagemPrioridadeInvalida =
        "Selecione uma prioridade válida.";

    private readonly INotaServico _notaServico;
    private readonly ICategoriaServico _categoriaServico;

    /// <summary>
    /// Cria o controller de notas.
    /// </summary>
    public NotasController(
        INotaServico notaServico,
        ICategoriaServico categoriaServico)
    {
        _notaServico = notaServico;
        _categoriaServico = categoriaServico;
    }

    /// <summary>
    /// Lista as notas ativas, aplicando os filtros informados.
    /// </summary>
    [HttpGet("")]
    public async Task<IActionResult> Index(
        string? categoriaId,
        string? prioridade,
        CancellationToken cancellationToken)
    {
        var filtroInvalido = false;
        Guid? categoriaSelecionada = null;
        PrioridadeNota? prioridadeSelecionada = null;

        if (!string.IsNullOrWhiteSpace(categoriaId))
        {
            if (Guid.TryParse(categoriaId, out var id))
            {
                var categoria = await _categoriaServico.ObterAsync(
                    id,
                    cancellationToken);

                if (categoria is null)
                {
                    filtroInvalido = true;
                }
                else
                {
                    categoriaSelecionada = id;
                }
            }
            else
            {
                filtroInvalido = true;
            }
        }

        if (!string.IsNullOrWhiteSpace(prioridade))
        {
            if (TentarConverterPrioridade(prioridade, out var valor))
            {
                prioridadeSelecionada = valor;
            }
            else
            {
                filtroInvalido = true;
            }
        }

        var notas = await _notaServico.ListarAsync(
            categoriaSelecionada,
            prioridadeSelecionada,
            cancellationToken);

        var categorias = await _categoriaServico.ListarAsync(cancellationToken);

        var modelo = new NotaIndexViewModel
        {
            Notas = notas.Select(MapearLista).ToArray(),
            Categorias = categorias
                .OrderByDescending(categoria => categoria.QuantidadeNotasAtivas)
                .ThenBy(
                    categoria => categoria.Titulo,
                    StringComparer.CurrentCultureIgnoreCase)
                .Select(categoria => new CategoriaOpcaoViewModel(
                    categoria.Id,
                    categoria.Titulo,
                    categoria.QuantidadeNotasAtivas))
                .ToArray(),
            CategoriaId = categoriaSelecionada,
            Prioridade = prioridadeSelecionada,
            MensagemFiltroInvalido = filtroInvalido
                ? MensagemFiltroInvalido
                : null
        };

        return View(modelo);
    }

    /// <summary>
    /// Exibe o formulário de criação de nota.
    /// </summary>
    [HttpGet("nova")]
    public async Task<IActionResult> Criar(CancellationToken cancellationToken)
    {
        var modelo = new NotaFormularioViewModel();
        await PreencherCategoriasAsync(modelo, cancellationToken);

        return View(modelo);
    }

    /// <summary>
    /// Cria uma nota.
    /// </summary>
    [HttpPost("nova")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Criar(
        NotaFormularioViewModel modelo,
        CancellationToken cancellationToken)
    {
        await PreencherCategoriasAsync(modelo, cancellationToken);

        if (!ModelState.IsValid)
        {
            return View(modelo);
        }

        if (!TentarConverterPrioridade(modelo.Prioridade, out var prioridade))
        {
            ModelState.AddModelError(
                nameof(NotaFormularioViewModel.Prioridade),
                MensagemPrioridadeInvalida);

            return View(modelo);
        }

        try
        {
            await _notaServico.CriarAsync(
                modelo.Titulo,
                modelo.Descricao,
                prioridade,
                modelo.CategoriasSelecionadas,
                cancellationToken);
        }
        catch (ExcecaoDominio excecao)
        {
            AdicionarErroDeDominio(excecao, modelo);

            return View(modelo);
        }

        TempData["Sucesso"] = "Nota criada com sucesso.";

        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Exibe o detalhe de uma nota ativa.
    /// </summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Detalhes(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var nota = await _notaServico.ObterAsync(id, cancellationToken);

        if (nota is null)
        {
            return NotFound();
        }

        return View(MapearDetalhes(nota));
    }

    /// <summary>
    /// Exibe o formulário de edição de uma nota ativa.
    /// </summary>
    [HttpGet("{id:guid}/editar")]
    public async Task<IActionResult> Editar(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var nota = await _notaServico.ObterAsync(id, cancellationToken);

        if (nota is null)
        {
            return NotFound();
        }

        var modelo = new NotaFormularioViewModel
        {
            Id = nota.Id,
            Titulo = nota.Titulo,
            Descricao = nota.Descricao,
            Prioridade = nota.Prioridade.ToString(),
            CategoriasSelecionadas = nota.Categorias
                .Select(categoria => categoria.Id)
                .ToList()
        };

        await PreencherCategoriasAsync(modelo, cancellationToken);

        return View(modelo);
    }

    /// <summary>
    /// Atualiza uma nota ativa.
    /// </summary>
    [HttpPost("{id:guid}/editar")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(
        [FromRoute] Guid id,
        NotaFormularioViewModel modelo,
        CancellationToken cancellationToken)
    {
        modelo.Id = id;
        await PreencherCategoriasAsync(modelo, cancellationToken);

        if (!ModelState.IsValid)
        {
            return View(modelo);
        }

        if (!TentarConverterPrioridade(modelo.Prioridade, out var prioridade))
        {
            ModelState.AddModelError(
                nameof(NotaFormularioViewModel.Prioridade),
                MensagemPrioridadeInvalida);

            return View(modelo);
        }

        try
        {
            var nota = await _notaServico.EditarAsync(
                id,
                modelo.Titulo,
                modelo.Descricao,
                prioridade,
                modelo.CategoriasSelecionadas,
                cancellationToken);

            if (nota is null)
            {
                return NotFound();
            }
        }
        catch (ExcecaoDominio excecao)
        {
            AdicionarErroDeDominio(excecao, modelo);

            return View(modelo);
        }

        TempData["Sucesso"] = "Nota atualizada com sucesso.";

        return RedirectToAction(nameof(Detalhes), new { id });
    }

    /// <summary>
    /// Exibe a confirmação para mover uma nota ativa para a lixeira.
    /// </summary>
    [HttpGet("{id:guid}/excluir")]
    public async Task<IActionResult> Excluir(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var nota = await _notaServico.ObterAsync(id, cancellationToken);

        if (nota is null)
        {
            return NotFound();
        }

        return View(new NotaExclusaoViewModel
        {
            Id = nota.Id,
            Titulo = nota.Titulo,
            Categorias = nota.Categorias
                .Select(categoria => categoria.Titulo)
                .ToArray()
        });
    }

    /// <summary>
    /// Move uma nota ativa para a lixeira.
    /// </summary>
    [HttpPost("{id:guid}/excluir")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ExcluirConfirmado(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var resultado = await _notaServico.MoverParaLixeiraAsync(
            id,
            cancellationToken);

        if (resultado.Status == StatusOperacaoNota.NaoEncontrada)
        {
            return NotFound();
        }

        TempData["Sucesso"] = "Nota movida para a lixeira.";

        return RedirectToAction(nameof(Index));
    }

    private async Task PreencherCategoriasAsync(
        NotaFormularioViewModel modelo,
        CancellationToken cancellationToken)
    {
        var categorias = await _categoriaServico.ListarAsync(cancellationToken);

        modelo.CategoriasDisponiveis = categorias
            .Select(categoria => new CategoriaOpcaoViewModel(
                categoria.Id,
                categoria.Titulo,
                categoria.QuantidadeNotasAtivas))
            .ToArray();
    }

    private static bool TentarConverterPrioridade(
        string? valor,
        out PrioridadeNota prioridade)
    {
        if (!string.IsNullOrWhiteSpace(valor))
        {
            var valorNormalizado = valor.Trim();

            foreach (var candidato in Enum.GetValues<PrioridadeNota>())
            {
                if (string.Equals(
                        candidato.ToString(),
                        valorNormalizado,
                        StringComparison.OrdinalIgnoreCase))
                {
                    prioridade = candidato;

                    return true;
                }
            }
        }

        prioridade = default;

        return false;
    }

    private void AdicionarErroDeDominio(
        ExcecaoDominio excecao,
        NotaFormularioViewModel modelo)
    {
        var campo = excecao.Message is
            NotaServico.MensagemCategoriaInvalida
            or NotaServico.MensagemCategoriaRepetida
            ? nameof(modelo.CategoriasSelecionadas)
            : string.Empty;

        // Erros de título, descrição e prioridade já são cobertos pelo
        // ViewModel; exceções de domínio restantes são exibidas no resumo.
        ModelState.AddModelError(campo, excecao.Message);
    }

    private static NotaListaViewModel MapearLista(NotaDto nota)
    {
        return new NotaListaViewModel
        {
            Id = nota.Id,
            Titulo = nota.Titulo,
            Prioridade = nota.Prioridade,
            Categorias = nota.Categorias
                .Select(categoria => categoria.Titulo)
                .ToArray(),
            AtualizadaEm = nota.AtualizadaEm
        };
    }

    private static NotaDetalhesViewModel MapearDetalhes(NotaDto nota)
    {
        return new NotaDetalhesViewModel
        {
            Id = nota.Id,
            Titulo = nota.Titulo,
            Descricao = nota.Descricao,
            Prioridade = nota.Prioridade,
            Categorias = nota.Categorias
                .Select(categoria => categoria.Titulo)
                .ToArray(),
            CriadaEm = nota.CriadaEm,
            AtualizadaEm = nota.AtualizadaEm
        };
    }
}

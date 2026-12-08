using System.Globalization;
using Microsoft.Extensions.Logging;

namespace NoteKeeper.Web.Infraestrutura;

/// <summary>
/// Converte datas persistidas em UTC para o fuso horário de exibição.
/// </summary>
public interface IConversorDataHora
{
    /// <summary>
    /// Converte uma data UTC para o fuso horário configurado.
    /// </summary>
    DateTime ParaLocal(DateTime utc);

    /// <summary>
    /// Formata uma data UTC no padrão de exibição da aplicação.
    /// </summary>
    string Exibir(DateTime utc);
}

/// <summary>
/// Implementa a conversão de datas para o fuso horário configurado.
/// </summary>
public sealed class ConversorDataHora : IConversorDataHora
{
    /// <summary>Fuso horário padrão da aplicação.</summary>
    public const string FusoHorarioPadrao = "America/Sao_Paulo";

    /// <summary>Formato usado na exibição de datas.</summary>
    public const string FormatoDataHora = "dd/MM/yyyy HH:mm";

    private static readonly CultureInfo Cultura = CultureInfo.GetCultureInfo("pt-BR");

    private readonly TimeZoneInfo _fusoHorario;

    /// <summary>
    /// Cria o conversor com o fuso horário informado.
    /// </summary>
    public ConversorDataHora(TimeZoneInfo fusoHorario)
    {
        _fusoHorario = fusoHorario;
    }

    /// <summary>
    /// Cria o conversor a partir do identificador de fuso configurado.
    /// Um identificador inválido resulta em UTC, com aviso no log.
    /// </summary>
    public static ConversorDataHora Criar(string? fusoHorario, ILogger logger)
    {
        var identificador = string.IsNullOrWhiteSpace(fusoHorario)
            ? FusoHorarioPadrao
            : fusoHorario.Trim();

        try
        {
            return new ConversorDataHora(
                TimeZoneInfo.FindSystemTimeZoneById(identificador));
        }
        catch (TimeZoneNotFoundException)
        {
            logger.LogWarning(
                "O fuso horário '{FusoHorario}' não foi encontrado. Usando UTC.",
                identificador);
        }
        catch (InvalidTimeZoneException)
        {
            logger.LogWarning(
                "O fuso horário '{FusoHorario}' é inválido. Usando UTC.",
                identificador);
        }

        return new ConversorDataHora(TimeZoneInfo.Utc);
    }

    /// <inheritdoc />
    public DateTime ParaLocal(DateTime utc)
    {
        var valorUtc = utc.Kind switch
        {
            DateTimeKind.Utc => utc,
            DateTimeKind.Local => utc.ToUniversalTime(),
            _ => DateTime.SpecifyKind(utc, DateTimeKind.Utc)
        };

        return TimeZoneInfo.ConvertTimeFromUtc(valorUtc, _fusoHorario);
    }

    /// <inheritdoc />
    public string Exibir(DateTime utc)
    {
        return ParaLocal(utc).ToString(FormatoDataHora, Cultura);
    }
}

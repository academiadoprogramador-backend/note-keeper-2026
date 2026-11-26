using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace NoteKeeper.Infraestrutura.Persistencia.Conversores;

/// <summary>
/// Garante que datas sejam persistidas e materializadas em UTC.
/// </summary>
public sealed class ConversorDataHoraUtc : ValueConverter<DateTime, DateTime>
{
    /// <summary>
    /// Cria o conversor de datas UTC.
    /// </summary>
    public ConversorDataHoraUtc()
        : base(
            valor => valor.Kind == DateTimeKind.Local
                ? valor.ToUniversalTime()
                : DateTime.SpecifyKind(valor, DateTimeKind.Utc),
            valor => DateTime.SpecifyKind(valor, DateTimeKind.Utc))
    {
    }
}

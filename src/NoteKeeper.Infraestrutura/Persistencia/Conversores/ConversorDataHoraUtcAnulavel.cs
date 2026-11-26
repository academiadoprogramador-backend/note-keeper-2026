using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace NoteKeeper.Infraestrutura.Persistencia.Conversores;

/// <summary>
/// Variante do conversor de datas UTC para valores anuláveis.
/// </summary>
public sealed class ConversorDataHoraUtcAnulavel : ValueConverter<DateTime?, DateTime?>
{
    /// <summary>
    /// Cria o conversor de datas UTC anuláveis.
    /// </summary>
    public ConversorDataHoraUtcAnulavel()
        : base(
            valor => valor.HasValue
                ? valor.Value.Kind == DateTimeKind.Local
                    ? valor.Value.ToUniversalTime()
                    : DateTime.SpecifyKind(valor.Value, DateTimeKind.Utc)
                : valor,
            valor => valor.HasValue
                ? DateTime.SpecifyKind(valor.Value, DateTimeKind.Utc)
                : valor)
    {
    }
}

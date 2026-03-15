using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Backend.Common.Infrastructure.Converters
{
    /// <summary>
    /// Конвертер значений типов дат.
    /// </summary>
    /// <param name="kind">Тип дат.</param>
    /// <param name="mappingHints">Подсказки маппинга.</param>
    public class DateTimeKindValueConverter(DateTimeKind kind, ConverterMappingHints? mappingHints = null)
        : ValueConverter<DateTime, DateTime>(
            v => v.ToUniversalTime(),
            v => DateTime.SpecifyKind(v, kind),
            mappingHints)
    {
    }

    /// <summary>
    /// Конвертер значений nullable DateTime с указанием Kind.
    /// </summary>
    public class NullableDateTimeKindValueConverter(DateTimeKind kind, ConverterMappingHints? mappingHints = null)
        : ValueConverter<DateTime?, DateTime?>(
            v => v.HasValue ? v.Value.ToUniversalTime() : null,
            v => v.HasValue ? DateTime.SpecifyKind(v.Value, kind) : null,
            mappingHints)
    {
    }
}

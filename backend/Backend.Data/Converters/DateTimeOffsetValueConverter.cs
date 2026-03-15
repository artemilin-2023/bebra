using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Backend.Common.Infrastructure.Converters
{
    /// <summary>
    /// Конвертер DateTimeOffset для PostgreSQL (timestamptz). Сохранение и чтение в UTC.
    /// </summary>
    public sealed class DateTimeOffsetUtcConverter : ValueConverter<DateTimeOffset, DateTimeOffset>
    {
        /// <summary>
        /// Экземпляр конвертера (singleton для минимизации аллокаций).
        /// </summary>
        public static readonly DateTimeOffsetUtcConverter Instance = new();

        private DateTimeOffsetUtcConverter()
            : base(
                v => v.ToUniversalTime(),
                v => v.ToUniversalTime())
        {
        }
    }

    /// <summary>
    /// Конвертер nullable DateTimeOffset для PostgreSQL (timestamptz).
    /// </summary>
    public sealed class NullableDateTimeOffsetUtcConverter : ValueConverter<DateTimeOffset?, DateTimeOffset?>
    {
        /// <summary>
        /// Экземпляр конвертера (singleton).
        /// </summary>
        public static readonly NullableDateTimeOffsetUtcConverter Instance = new();

        private NullableDateTimeOffsetUtcConverter()
            : base(
                v => v.HasValue ? v.Value.ToUniversalTime() : null,
                v => v.HasValue ? v.Value.ToUniversalTime() : null)
        {
        }
    }
}

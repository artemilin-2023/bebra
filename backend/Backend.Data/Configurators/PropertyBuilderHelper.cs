using System.Runtime.CompilerServices;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Backend.Common.Infrastructure.Configurators
{
    /// <summary>
    /// Вспомогательные методы для настройки свойств сущностей (PostgreSQL-типы, индексы).
    /// </summary>
    public static class PropertyBuilderHelper
    {
        #region DateTimeOffset (предпочтительно)

        /// <summary>
        /// Помечает свойство DateTimeOffset как timestamptz с default now().
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static PropertyBuilder<DateTimeOffset> IsTimestampTz(this PropertyBuilder<DateTimeOffset> builder)
            => builder.HasColumnType("timestamptz").HasDefaultValueSql("now()");

        /// <summary>
        /// Помечает свойство DateTimeOffset как timestamptz без default.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static PropertyBuilder<DateTimeOffset> IsTimestampTzWithoutDefault(this PropertyBuilder<DateTimeOffset> builder)
            => builder.HasColumnType("timestamptz");

        /// <summary>
        /// Помечает nullable DateTimeOffset как timestamptz.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static PropertyBuilder<DateTimeOffset?> IsTimestampTz(this PropertyBuilder<DateTimeOffset?> builder)
            => builder.HasColumnType("timestamptz");

        #endregion

        #region DateTime (legacy)

        /// <summary>
        /// [Legacy] Помечает DateTime как timestamp с default now(). Предпочтительно использовать DateTimeOffset + IsTimestampTz().
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static PropertyBuilder<DateTime> IsTimestamp(this PropertyBuilder<DateTime> builder)
            => builder.HasColumnType("timestamp").HasDefaultValueSql("now()");

        /// <summary>
        /// [Legacy] Помечает DateTime как timestamp без default.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static PropertyBuilder<DateTime> IsTimestampWithoutDefault(this PropertyBuilder<DateTime> builder)
            => builder.HasColumnType("timestamp");

        /// <summary>
        /// [Legacy] Помечает nullable DateTime как timestamp.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static PropertyBuilder<DateTime?> IsTimestampWithoutDefault(this PropertyBuilder<DateTime?> builder)
            => builder.HasColumnType("timestamp");

        #endregion

        #region Строки

        /// <summary>
        /// Помечает свойство как jsonb (предпочтительно для JSON).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static PropertyBuilder<string?> IsJsonB(this PropertyBuilder<string?> builder)
            => builder.HasColumnType("jsonb");

        /// <summary>
        /// Помечает свойство как jsonb (non-nullable).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static PropertyBuilder<string> IsJsonBNonNullable(this PropertyBuilder<string> builder)
            => builder.HasColumnType("jsonb");

        /// <summary>
        /// [Legacy] Помечает свойство как json. Предпочтительно IsJsonB().
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static PropertyBuilder<string?> IsJson(this PropertyBuilder<string?> builder)
            => builder.HasColumnType("json");

        /// <summary>
        /// [Legacy] Помечает свойство как json.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static PropertyBuilder<string> IsJsonNonNullable(this PropertyBuilder<string> builder)
            => builder.HasColumnType("json");

        /// <summary>
        /// Помечает свойство как text (неограниченная длина).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static PropertyBuilder<string?> IsText(this PropertyBuilder<string?> builder)
            => builder.HasColumnType("text");

        /// <summary>
        /// Помечает свойство как text.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static PropertyBuilder<string> IsTextNonNullable(this PropertyBuilder<string> builder)
            => builder.HasColumnType("text");

        #endregion

        #region Числа

        /// <summary>
        /// Помечает свойство как decimal(18,2) — типично для денег.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static PropertyBuilder<decimal?> IsDecimal(this PropertyBuilder<decimal?> builder)
            => builder.HasColumnType("decimal(18,2)");

        /// <summary>
        /// Помечает свойство как decimal(18,2).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static PropertyBuilder<decimal> IsDecimal(this PropertyBuilder<decimal> builder)
            => builder.HasColumnType("decimal(18,2)");

        /// <summary>
        /// Помечает свойство как decimal с заданной точностью.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static PropertyBuilder<decimal> IsDecimal(this PropertyBuilder<decimal> builder, int precision, int scale)
            => builder.HasPrecision(precision, scale);

        /// <summary>
        /// Помечает свойство как numeric(28,18) — для сумм с высокой точностью.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static PropertyBuilder<decimal> IsCryptoAmount(this PropertyBuilder<decimal> builder)
            => builder.HasPrecision(28, 18);

        /// <summary>
        /// Помечает свойство как bigint.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static PropertyBuilder<long> IsBigInt(this PropertyBuilder<long> builder)
            => builder.HasColumnType("bigint").IsRequired();

        /// <summary>
        /// Помечает nullable свойство как bigint.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static PropertyBuilder<long?> IsBigInt(this PropertyBuilder<long?> builder)
            => builder.HasColumnType("bigint");

        /// <summary>
        /// Помечает свойство как integer.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static PropertyBuilder<int?> IsInteger(this PropertyBuilder<int?> builder)
            => builder.HasColumnType("integer");

        /// <summary>
        /// Помечает свойство как integer (required).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static PropertyBuilder<int> IsInteger(this PropertyBuilder<int> builder)
            => builder.HasColumnType("integer").IsRequired();

        /// <summary>
        /// Помечает свойство как smallint.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static PropertyBuilder<short> IsSmallInt(this PropertyBuilder<short> builder)
            => builder.HasColumnType("smallint").IsRequired();

        /// <summary>
        /// Помечает nullable свойство как smallint.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static PropertyBuilder<short?> IsSmallInt(this PropertyBuilder<short?> builder)
            => builder.HasColumnType("smallint");

        /// <summary>
        /// Помечает свойство byte как smallint.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static PropertyBuilder<byte?> IsSmallInt(this PropertyBuilder<byte?> builder)
            => builder.HasColumnType("smallint");

        /// <summary>
        /// Помечает свойство byte как smallint.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static PropertyBuilder<byte> IsSmallInt(this PropertyBuilder<byte> builder)
            => builder.HasColumnType("smallint");

        #endregion

        #region UUID и Boolean

        /// <summary>
        /// Помечает свойство как uuid.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static PropertyBuilder<Guid?> IsUuid(this PropertyBuilder<Guid?> builder)
            => builder.HasColumnType("uuid");

        /// <summary>
        /// Помечает свойство как uuid (required).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static PropertyBuilder<Guid> IsUuid(this PropertyBuilder<Guid> builder)
            => builder.HasColumnType("uuid").IsRequired();

        /// <summary>
        /// Синоним для IsUuid (nullable).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static PropertyBuilder<Guid?> IsGuid(this PropertyBuilder<Guid?> builder)
            => builder.IsUuid();

        /// <summary>
        /// Синоним для IsUuid (required).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static PropertyBuilder<Guid> IsGuid(this PropertyBuilder<Guid> builder)
            => builder.IsUuid();

        /// <summary>
        /// Помечает свойство как boolean (required).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static PropertyBuilder<bool> IsBoolean(this PropertyBuilder<bool> builder)
            => builder.HasColumnType("boolean").IsRequired();

        /// <summary>
        /// Помечает nullable свойство как boolean.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static PropertyBuilder<bool?> IsBoolean(this PropertyBuilder<bool?> builder)
            => builder.HasColumnType("boolean");

        #endregion

        #region Enum

        /// <summary>
        /// Помечает свойство enum как PostgreSQL enum. Требует HasEnumType в ModelBuilder.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static PropertyBuilder<TEnum> IsEnum<TEnum>(this PropertyBuilder<TEnum> builder)
            where TEnum : struct, Enum
            => builder.HasColumnType(GetEnumTypeName<TEnum>());

        /// <summary>
        /// Помечает nullable enum как PostgreSQL enum.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static PropertyBuilder<TEnum?> IsEnum<TEnum>(this PropertyBuilder<TEnum?> builder)
            where TEnum : struct, Enum
            => builder.HasColumnType(GetEnumTypeName<TEnum>());

        /// <summary>
        /// Помечает enum как text (конвертация в строку).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static PropertyBuilder<TEnum> IsTextEnum<TEnum>(this PropertyBuilder<TEnum> builder)
            where TEnum : struct, Enum
            => builder.HasColumnType("text").HasConversion<string>();

        /// <summary>
        /// Помечает nullable enum как text.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static PropertyBuilder<TEnum?> IsTextEnum<TEnum>(this PropertyBuilder<TEnum?> builder)
            where TEnum : struct, Enum
            => builder.HasColumnType("text").HasConversion<string>();

        private static class EnumTypeNameCache<TEnum>
            where TEnum : struct, Enum
        {
            public static readonly string Name = typeof(TEnum).Name.ToLowerInvariant();
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static string GetEnumTypeName<TEnum>()
            where TEnum : struct, Enum
            => EnumTypeNameCache<TEnum>.Name;

        #endregion

        #region Индексы

        /// <summary>
        /// Создаёт индекс по свойству.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static EntityTypeBuilder<T> CreateIndex<T>(
            this EntityTypeBuilder<T> builder,
            string propertyName,
            string indexName)
            where T : class
        {
            builder.HasIndex(propertyName).HasDatabaseName(indexName);
            return builder;
        }

        /// <summary>
        /// Создаёт уникальный индекс по свойству.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static EntityTypeBuilder<T> CreateUniqueIndex<T>(
            this EntityTypeBuilder<T> builder,
            string propertyName,
            string indexName)
            where T : class
        {
            builder.HasIndex(propertyName).IsUnique().HasDatabaseName(indexName);
            return builder;
        }

        /// <summary>
        /// Создаёт составной индекс.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static EntityTypeBuilder<T> CreateCompositeIndex<T>(
            this EntityTypeBuilder<T> builder,
            string indexName,
            params string[] propertyNames)
            where T : class
        {
            builder.HasIndex(propertyNames).HasDatabaseName(indexName);
            return builder;
        }

        /// <summary>
        /// Создаёт уникальный составной индекс.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static EntityTypeBuilder<T> CreateUniqueCompositeIndex<T>(
            this EntityTypeBuilder<T> builder,
            string indexName,
            params string[] propertyNames)
            where T : class
        {
            builder.HasIndex(propertyNames).IsUnique().HasDatabaseName(indexName);
            return builder;
        }

        #endregion
    }

    /// <summary>
    /// Константы длины строк для свойств.
    /// </summary>
    public static class PropertyLength
    {
        /// <summary>Короткое значение (2).</summary>
        public const int Tiny = 2;

        /// <summary>Код (3).</summary>
        public const int Code = 3;

        /// <summary>Краткое (20).</summary>
        public const int Short = 20;

        /// <summary>Имя (40).</summary>
        public const int Name = 40;

        /// <summary>Заголовок (60).</summary>
        public const int Title = 60;

        /// <summary>Адрес (100).</summary>
        public const int Address = 100;

        /// <summary>Хеш (66, например 0x + 64 hex).</summary>
        public const int Hash = 66;

        /// <summary>Описание (200).</summary>
        public const int Description = 200;

        /// <summary>Длинный текст (400).</summary>
        public const int LongText = 400;

        /// <summary>Контент (2000).</summary>
        public const int Content = 2000;

        /// <summary>Максимальная длина (8000).</summary>
        public const int Max = 8000;
    }
}

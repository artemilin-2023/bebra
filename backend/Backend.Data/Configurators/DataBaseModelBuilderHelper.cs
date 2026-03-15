using System.Runtime.CompilerServices;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Npgsql.NameTranslation;

namespace Backend.Common.Infrastructure.Configurators
{
    /// <summary>
    /// Вспомогательные методы для регистрации PostgreSQL enum-типов в модели.
    /// </summary>
    public static class DataBaseModelBuilderHelper
    {
        private static readonly INpgsqlNameTranslator NameTranslator = new NpgsqlNullNameTranslator();

        /// <summary>
        /// Регистрирует PostgreSQL enum-тип в модели. Вызывать в OnModelCreating.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ModelBuilder HasEnumType<TEnum>(this ModelBuilder modelBuilder)
            where TEnum : struct, Enum
        {
            return modelBuilder.HasPostgresEnum<TEnum>(
                name: EnumNameCache<TEnum>.LowerName,
                nameTranslator: NameTranslator);
        }

        /// <summary>
        /// Регистрирует PostgreSQL enum-тип с заданным именем.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ModelBuilder HasEnumType<TEnum>(this ModelBuilder modelBuilder, string name)
            where TEnum : struct, Enum
        {
            return modelBuilder.HasPostgresEnum<TEnum>(name: name, nameTranslator: NameTranslator);
        }

        /// <summary>
        /// Регистрирует enum-тип в NpgsqlDataSource. Вызывать из ConfigureDataSource конфигуратора.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static NpgsqlDataSourceBuilder MapEnumType<TEnum>(this NpgsqlDataSourceBuilder builder)
            where TEnum : struct, Enum
        {
            builder.MapEnum<TEnum>(EnumNameCache<TEnum>.LowerName, nameTranslator: NameTranslator);
            return builder;
        }

        /// <summary>
        /// Регистрирует enum-тип с заданным именем в NpgsqlDataSource.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static NpgsqlDataSourceBuilder MapEnumType<TEnum>(this NpgsqlDataSourceBuilder builder, string name)
            where TEnum : struct, Enum
        {
            builder.MapEnum<TEnum>(name, nameTranslator: NameTranslator);
            return builder;
        }

        private static class EnumNameCache<TEnum>
            where TEnum : struct, Enum
        {
            public static readonly string LowerName = typeof(TEnum).Name.ToLowerInvariant();
        }
    }
}

using System.Collections.Concurrent;
using System.Reflection;
using Backend.Common.Infrastructure.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Backend.Common.Infrastructure.Extensions
{
    /// <summary>
    /// Расширения для сборщика модели. Кэширование рефлексии и singleton-конвертеры.
    /// </summary>
    public static class ModelBuilderExtension
    {
        private static readonly ConcurrentDictionary<Type, PropertyInfo[]> PropertyCache = new();

        /// <summary>
        /// Устанавливает конвертеры DateTimeOffset -> UTC для всех свойств модели.
        /// </summary>
        public static ModelBuilder SetDateTimeOffsetToUtc(this ModelBuilder modelBuilder)
        {
            ApplyConverterToType(modelBuilder, typeof(DateTimeOffset), DateTimeOffsetUtcConverter.Instance);
            ApplyConverterToType(modelBuilder, typeof(DateTimeOffset?), NullableDateTimeOffsetUtcConverter.Instance);
            return modelBuilder;
        }

        /// <summary>
        /// Устанавливает тип дат по умолчанию для DateTime/DateTime?.
        /// </summary>
        public static ModelBuilder SetDefaultDateTimeKind(this ModelBuilder modelBuilder, DateTimeKind kind)
        {
            modelBuilder.UseValueConverterForType(typeof(DateTime), new DateTimeKindValueConverter(kind));
            modelBuilder.UseValueConverterForType(typeof(DateTime?), new NullableDateTimeKindValueConverter(kind));
            return modelBuilder;
        }

        private static void ApplyConverterToType(ModelBuilder modelBuilder, Type targetType, ValueConverter converter)
        {
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                var clrType = entityType.ClrType;
                var properties = GetPropertiesOfType(clrType, targetType);

                for (var i = 0; i < properties.Length; i++)
                {
                    modelBuilder.Entity(entityType.Name)
                        .Property(properties[i].Name)
                        .HasConversion(converter);
                }
            }
        }

        private static ModelBuilder UseValueConverterForType(this ModelBuilder modelBuilder, Type type, ValueConverter converter)
        {
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                var properties = GetPropertiesOfType(entityType.ClrType, type);
                for (var i = 0; i < properties.Length; i++)
                {
                    modelBuilder.Entity(entityType.Name)
                        .Property(properties[i].Name)
                        .HasConversion(converter);
                }
            }

            return modelBuilder;
        }

        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        private static PropertyInfo[] GetPropertiesOfType(Type entityType, Type propertyType)
        {
            if (!PropertyCache.TryGetValue(entityType, out var allProperties))
            {
                allProperties = entityType.GetProperties(BindingFlags.Public | BindingFlags.Instance);
                PropertyCache.TryAdd(entityType, allProperties);
            }

            var count = 0;
            for (var i = 0; i < allProperties.Length; i++)
            {
                if (allProperties[i].PropertyType == propertyType)
                {
                    count++;
                }
            }

            if (count == 0)
            {
                return [];
            }

            var result = new PropertyInfo[count];
            var index = 0;
            for (var i = 0; i < allProperties.Length; i++)
            {
                if (allProperties[i].PropertyType == propertyType)
                {
                    result[index++] = allProperties[i];
                }
            }

            return result;
        }
    }
}

using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace FitnessTracker.Storage;

internal static class StoredJson
{
    public static JsonSerializerOptions Options { get; } = Create();

    public static JsonSerializerOptions Strict { get; } = new(Create())
    {
        RespectNullableAnnotations = true,
        RespectRequiredConstructorParameters = true,
        TypeInfoResolver = new DefaultJsonTypeInfoResolver { Modifiers = { RequireMandatoryProperties } },
    };

    private static JsonSerializerOptions Create() => new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() },
    };

    private static void RequireMandatoryProperties(JsonTypeInfo type)
    {
        foreach (var property in type.Properties)
        {
            if (property.Set is not null && !property.IsSetNullable)
            {
                property.IsRequired = true;
            }
        }
    }
}

using System.Text.Json;
using System.Text.Json.Serialization;

namespace VacatureOverview.Api.Contracts;

/// <summary>Trims every incoming JSON string, so validation (e.g. max length) sees the value that is stored.</summary>
internal sealed class TrimmingStringConverter : JsonConverter<string>
{
    public override string? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        reader.GetString()?.Trim();

    public override void Write(Utf8JsonWriter writer, string value, JsonSerializerOptions options) =>
        writer.WriteStringValue(value);
}

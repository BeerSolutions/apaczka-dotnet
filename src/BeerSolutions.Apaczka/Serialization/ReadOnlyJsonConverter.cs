using System.Text.Json;
using System.Text.Json.Serialization;

namespace BeerSolutions.Apaczka.Serialization;

internal abstract class ReadOnlyJsonConverter<T> : JsonConverter<T>
{
    public sealed override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options) =>
        throw new NotSupportedException();
}

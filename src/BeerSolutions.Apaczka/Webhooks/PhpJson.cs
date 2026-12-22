using System.Globalization;
using System.Text;
using System.Text.Json;

namespace BeerSolutions.Apaczka.Webhooks;

/// <summary>
/// Reproduces PHP <c>json_encode</c> with <c>JSON_UNESCAPED_UNICODE | JSON_UNESCAPED_SLASHES |
/// JSON_UNESCAPED_LINE_TERMINATORS</c>, which the webhook signature is computed over. No <c>JavaScriptEncoder</c>
/// leaves all of these characters unescaped. Webhooks contain neither fractions nor numeric keys, so PHP's
/// normalization of those is not reproduced.
/// </summary>
internal static class PhpJson
{
    public static string Encode(JsonElement element)
    {
        var builder = new StringBuilder();
        Append(builder, element);
        return builder.ToString();
    }

    private static void Append(StringBuilder builder, JsonElement element)
    {
        switch (element.ValueKind)
        {
            case JsonValueKind.Object:
                AppendObject(builder, element);
                break;
            case JsonValueKind.Array:
                AppendArray(builder, element);
                break;
            case JsonValueKind.String:
                AppendString(builder, element.GetString()!);
                break;
            default:
                builder.Append(element.GetRawText());
                break;
        }
    }

    private static void AppendObject(StringBuilder builder, JsonElement element)
    {
        // PHP decodes an empty object to an empty array and encodes it back as one.
        if (element.GetPropertyCount() == 0)
        {
            builder.Append("[]");
            return;
        }

        var separator = '{';
        foreach (var property in element.EnumerateObject())
        {
            builder.Append(separator);
            AppendString(builder, property.Name);
            builder.Append(':');
            Append(builder, property.Value);
            separator = ',';
        }

        builder.Append('}');
    }

    private static void AppendArray(StringBuilder builder, JsonElement element)
    {
        builder.Append('[');
        var isFirst = true;
        foreach (var item in element.EnumerateArray())
        {
            if (!isFirst)
            {
                builder.Append(',');
            }

            Append(builder, item);
            isFirst = false;
        }

        builder.Append(']');
    }

    private static void AppendString(StringBuilder builder, string value)
    {
        builder.Append('"');
        foreach (var character in value)
        {
            _ = character switch
            {
                '"' => builder.Append("\\\""),
                '\\' => builder.Append("\\\\"),
                '\b' => builder.Append("\\b"),
                '\f' => builder.Append("\\f"),
                '\n' => builder.Append("\\n"),
                '\r' => builder.Append("\\r"),
                '\t' => builder.Append("\\t"),
                < ' ' => builder.Append(CultureInfo.InvariantCulture, $"\\u{(int)character:x4}"),
                _ => builder.Append(character),
            };
        }

        builder.Append('"');
    }
}

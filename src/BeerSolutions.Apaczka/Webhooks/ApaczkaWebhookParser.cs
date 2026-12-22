using System.Diagnostics.CodeAnalysis;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using BeerSolutions.Apaczka.Serialization;

namespace BeerSolutions.Apaczka.Webhooks;

/// <summary>
/// Verifies and parses push-tracking webhooks. The signature carries no timestamp, so a captured body stays valid:
/// process notifications idempotently.
/// </summary>
public sealed class ApaczkaWebhookParser
{
    private static readonly JsonDocumentOptions DocumentOptions = new() { AllowDuplicateProperties = false };

    private readonly string _appId;
    private readonly string _appSecret;

    public ApaczkaWebhookParser(string appId, string appSecret)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(appId);
        ArgumentException.ThrowIfNullOrWhiteSpace(appSecret);
        _appId = appId;
        _appSecret = appSecret;
    }

    /// <param name="body">Raw request body.</param>
    /// <exception cref="ApaczkaWebhookException">The body is malformed or its signature does not match.</exception>
    public TrackingNotification Parse(string body)
    {
        ArgumentNullException.ThrowIfNull(body);
        return ParseCore(body, out var error) ?? throw new ApaczkaWebhookException(error);
    }

    /// <param name="body">Raw request body.</param>
    /// <param name="notification">Null when the body is malformed or its signature does not match.</param>
    public bool TryParse(string body, [NotNullWhen(true)] out TrackingNotification? notification)
    {
        ArgumentNullException.ThrowIfNull(body);
        notification = ParseCore(body, out _);
        return notification is not null;
    }

    private TrackingNotification? ParseCore(string body, out string error)
    {
        try
        {
            using var document = JsonDocument.Parse(body, DocumentOptions);
            if (!TryGetParts(document.RootElement, out var signature, out var response))
            {
                error = "The webhook body has no signature or response.";
                return null;
            }

            if (!IsAuthentic(signature, response))
            {
                error = "The webhook signature does not match.";
                return null;
            }

            return ReadNotification(response, out error);
        }
        catch (Exception exception) when (exception is JsonException or InvalidOperationException or ArgumentException)
        {
            // Unpaired surrogates cause ArgumentException when raw and InvalidOperationException when escaped.
            error = "The webhook body is malformed.";
            return null;
        }
    }

    private static TrackingNotification? ReadNotification(JsonElement response, out string error)
    {
        error = "The webhook signature matches, but the response has an unexpected shape.";
        try
        {
            return response.Deserialize<TrackingNotification>(ApaczkaJson.Webhook);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private static bool TryGetParts(JsonElement root, out string signature, out JsonElement response)
    {
        signature = "";
        response = default;
        if (root.ValueKind != JsonValueKind.Object ||
            !root.TryGetProperty("signature", out var signatureElement) ||
            signatureElement.ValueKind != JsonValueKind.String ||
            !root.TryGetProperty("response", out response) ||
            response.ValueKind != JsonValueKind.Object)
        {
            return false;
        }

        signature = signatureElement.GetString()!;
        return true;
    }

    private bool IsAuthentic(string signature, JsonElement response)
    {
        var expected = ApaczkaSignature.ForWebhook(_appId, _appSecret, PhpJson.Encode(response));
        return CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(expected),
            Encoding.UTF8.GetBytes(signature));
    }
}

using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace BeerSolutions.Apaczka;

internal static class ApaczkaSignature
{
    public static string ForRequest(string appId, string appSecret, string route, string request, long expires) =>
        Compute(string.Create(CultureInfo.InvariantCulture, $"{appId}:{route}:{request}:{expires}"), appSecret);

    public static string ForWebhook(string appId, string appSecret, string canonicalResponse) =>
        Compute($"{appId}::{canonicalResponse}:", appSecret);

    private static string Compute(string message, string appSecret) =>
        Convert.ToHexStringLower(
            HMACSHA256.HashData(Encoding.UTF8.GetBytes(appSecret), Encoding.UTF8.GetBytes(message)));
}

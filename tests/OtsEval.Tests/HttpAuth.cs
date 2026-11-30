using System.Net;
using System.Text.RegularExpressions;

namespace OtsEval.Tests;

internal static class HttpAuth
{
    private static readonly Regex Token = new(
        "name=\"__RequestVerificationToken\"[^>]*value=\"([^\"]+)\"|value=\"([^\"]+)\"[^>]*name=\"__RequestVerificationToken\"",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    public static async Task<string> AntiforgeryAsync(HttpClient client, string path)
    {
        var html = await client.GetStringAsync(path);
        return TokenFromHtml(html, path);
    }

    public static string TokenFromHtml(string html, string source = "html")
    {
        var m = Token.Match(html);
        if (!m.Success)
            throw new InvalidOperationException($"No se encontró token antifalsificación en {source}.");
        return m.Groups[1].Success ? m.Groups[1].Value : m.Groups[2].Value;
    }

    public static async Task LoginAsync(HttpClient client, string email, string password = "IceOts#2026")
    {
        var token = await AntiforgeryAsync(client, "/Account/Login");
        var response = await client.PostAsync("/Account/Login", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["email"] = email,
            ["password"] = password,
            ["__RequestVerificationToken"] = token
        }));
        var location = response.Headers.Location?.ToString() ?? string.Empty;
        if (response.StatusCode is HttpStatusCode.Redirect or HttpStatusCode.Found
            && (location.Contains("/Account/Mfa", StringComparison.OrdinalIgnoreCase)
                || location.Contains("/Account/Login", StringComparison.OrdinalIgnoreCase)
                || location.Contains("/Account/EnableMfa", StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException($"Login no completó la sesión: {location}");
        if (response.StatusCode is not HttpStatusCode.Redirect and not HttpStatusCode.Found and not HttpStatusCode.OK)
            throw new InvalidOperationException($"Login falló: {(int)response.StatusCode}");
    }

    public static bool IsDenied(HttpResponseMessage response) =>
        response.StatusCode is HttpStatusCode.Forbidden
        || (response.StatusCode is HttpStatusCode.Redirect or HttpStatusCode.Found
            && (response.Headers.Location?.ToString().Contains("Denied", StringComparison.OrdinalIgnoreCase) ?? false));
}

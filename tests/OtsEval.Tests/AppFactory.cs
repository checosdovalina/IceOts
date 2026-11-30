using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

namespace OtsEval.Tests;

public sealed class AppFactory : WebApplicationFactory<Program>
{
    public string DbPath { get; }

    public AppFactory(string? dbPath = null)
    {
        DbPath = dbPath ?? Path.Combine(Path.GetTempPath(), $"otseval-test-{Guid.NewGuid():N}.db");
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.UseSetting("ConnectionStrings:Sqlite", $"Data Source={DbPath}");
        builder.UseSetting("Database:Provider", "Sqlite");
        builder.UseSetting("Security:RequireMfaForAdministrators", "false");
        builder.ConfigureAppConfiguration((_, cfg) =>
        {
            cfg.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:Sqlite"] = $"Data Source={DbPath}",
                ["Database:Provider"] = "Sqlite",
                ["Security:RequireMfaForAdministrators"] = "false"
            });
        });
    }

    public HttpClient CreateCookieClient() =>
        CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false,
            HandleCookies = true
        });
}

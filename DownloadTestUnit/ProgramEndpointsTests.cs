using Download.Domain.Entities;
using Download.Infrastructure.Context;
using DownloadApi.Api.Controllers;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using System.Net;

namespace DownloadTestUnit;

public class ProgramEndpointsTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly WebApplicationFactory<AccountController> _factory;
    private readonly HttpClient _client;

    public ProgramEndpointsTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var envPath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", ".env"));
        var env = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        if (File.Exists(envPath))
        {
            foreach (var line in File.ReadAllLines(envPath))
            {
                var trimmed = line.Trim();
                if (string.IsNullOrEmpty(trimmed) || trimmed.StartsWith('#')) continue;
                var idx = trimmed.IndexOf('=');
                if (idx <= 0) continue;
                env[trimmed[..idx].Trim()] = trimmed[(idx + 1)..].Trim();
            }
        }

        var jwtKey = env.GetValueOrDefault("JWT_KEY", "You12Pass34.");
        if (jwtKey.Length < 32) jwtKey = jwtKey.PadRight(32, '0');

        _factory = new WebApplicationFactory<AccountController>()
            .WithWebHostBuilder(builder =>
            {
                builder.UseEnvironment("Testing");
                builder.ConfigureAppConfiguration((_, config) =>
                {
                    config.AddInMemoryCollection(new Dictionary<string, string?>
                    {
                        ["Jwt:Key"] = jwtKey,
                        ["Jwt:Issuer"] = env.GetValueOrDefault("JWT_ISSUER", "FreeTrained"),
                        ["Jwt:Audience"] = env.GetValueOrDefault("JWT_AUDIENCE", "Download"),
                        ["Jwt:ExpiryMinutes"] = env.GetValueOrDefault("JWT_EXPIRY_MINUTES", "300"),
                        ["ConnectionStrings:RedisConnection"] = $"{env.GetValueOrDefault("REDIS_HOST", "localhost")}:{env.GetValueOrDefault("REDIS_PORT", "6379")}"
                    });
                });

                builder.ConfigureServices(services =>
                {
                    services.RemoveAll(typeof(DbContextOptions<DownloadsDBContext>));
                    services.RemoveAll(typeof(IDbContextOptionsConfiguration<DownloadsDBContext>));
                    services.RemoveAll(typeof(DownloadsDBContext));

                    services.AddDbContext<DownloadsDBContext>(options =>
                        options.UseSqlite(_connection)
                               .ReplaceService<IMigrator, EnsureCreatedMigrator>());
                });
            });

        _client = _factory.CreateClient();

        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DownloadsDBContext>();

        var plataforma = new PlataformModels();
        db.Entry(plataforma).Property("PlatformName").CurrentValue = "Super Nintendo";
        db.Entry(plataforma).Property("Slug").CurrentValue = "snes";
        db.Entry(plataforma).Property("CreatedAt").CurrentValue = new DateTime(2026, 1, 10, 12, 0, 0, DateTimeKind.Utc);
        db.PlataformModels.Add(plataforma);
        db.SaveChanges();

        var game = new GameModel();
        db.Entry(game).Property("GameName").CurrentValue = "Super Mario World";
        db.Entry(game).Property("Slug").CurrentValue = "super-mario-world";
        db.Entry(game).Property("PlataformSlug").CurrentValue = "snes";
        db.Entry(game).Property("PlataformId").CurrentValue = plataforma.Id;
        db.Entry(game).Property("CreatedAt").CurrentValue = new DateTime(2026, 1, 15, 10, 30, 0, DateTimeKind.Utc);
        db.GameModels.Add(game);

        var emulator = new EmulatorsModel();
        db.Entry(emulator).Property("EmulatorName").CurrentValue = "Snes9x";
        db.Entry(emulator).Property("Slug").CurrentValue = "snes9x";
        db.Entry(emulator).Property("PlataformModelsId").CurrentValue = plataforma.Id;
        db.Entry(emulator).Property("CreatedAt").CurrentValue = new DateTime(2026, 1, 12, 0, 0, 0, DateTimeKind.Utc);
        db.Emulators.Add(emulator);

        var post = new PostModel();
        db.Entry(post).Property("Title").CurrentValue = "Top Jogos SNES";
        db.Entry(post).Property("Slug").CurrentValue = "top-jogos-snes";
        db.Entry(post).Property("CreatedAt").CurrentValue = new DateTime(2026, 2, 1, 0, 0, 0, DateTimeKind.Utc);
        db.PostModels.Add(post);

        db.SaveChanges();
    }

    public void Dispose()
    {
        _client.Dispose();
        _factory.Dispose();
        _connection.Dispose();
    }

    [Fact]
    public async Task SitemapPorPlataforma_ComJogos_RetornaXml()
    {
        var response = await _client.GetAsync("/sitemap-snes-1.xml");
        var body = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/xml", response.Content.Headers.ContentType?.MediaType);
        Assert.Contains("https://www.yoursite.com/roms/snes/super-mario-world", body);
    }

    [Fact]
    public async Task SitemapPorPlataforma_SemJogos_RetornaNotFound()
    {
        var response = await _client.GetAsync("/sitemap-inexistente-1.xml");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task SitemapIndex_RetornaXmlComPlataformas()
    {
        var response = await _client.GetAsync("/sitemap.xml");
        var body = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/xml", response.Content.Headers.ContentType?.MediaType);
        Assert.Contains("<sitemapindex", body);
        Assert.Contains("https://api.yoursite.com/sitemap-snes-1.xml", body);
    }

    [Fact]
    public async Task SitemapIndexV2_RetornaXmlComPlataformas()
    {
        var response = await _client.GetAsync("/sitemap-v2.xml");
        var body = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/xml", response.Content.Headers.ContentType?.MediaType);
        Assert.Contains("<sitemapindex", body);
        Assert.Contains("https://api.yoursite.com/sitemap-snes-1.xml", body);
    }

    [Fact]
    public async Task SitemapEmulators_RetornaXmlComEmuladores()
    {
        var response = await _client.GetAsync("/sitemap-emulators.xml");
        var body = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/xml", response.Content.Headers.ContentType?.MediaType);
        Assert.Contains("https://api.yoursite.com/emulators/snes9x", body);
    }

    [Fact]
    public async Task SitemapPrincipais_RetornaXmlComUrlsPrincipais()
    {
        var response = await _client.GetAsync("/sitemap-principais.xml");
        var body = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/xml", response.Content.Headers.ContentType?.MediaType);
        Assert.Contains("https://www.yoursite.com/games", body);
        Assert.Contains("https://www.yoursite.com/emulators", body);
        Assert.Contains("https://www.yoursite.com/post", body);
        Assert.Contains("https://www.yoursite.com/games/snes/1", body);
    }

    [Fact]
    public async Task SitemapPost_RetornaXmlComPosts()
    {
        var response = await _client.GetAsync("/sitemap-post.xml");
        var body = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/xml", response.Content.Headers.ContentType?.MediaType);
        Assert.Contains("https://api.yoursite.com/post/top-jogos-snes", body);
    }

    [Fact]
    public async Task SitemapDotnetPorPlataforma_ComJogos_RetornaXml()
    {
        var response = await _client.GetAsync("/sitemapdotnet-snes-1.xml");
        var body = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/xml", response.Content.Headers.ContentType?.MediaType);
        Assert.Contains("https://www.yoursite.net/roms/snes/super-mario-world", body);
    }

    [Fact]
    public async Task SitemapDotnetPorPlataforma_SemJogos_RetornaNotFound()
    {
        var response = await _client.GetAsync("/sitemapdotnet-inexistente-1.xml");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task SitemapDotnetIndex_RetornaXmlComPlataformas()
    {
        var response = await _client.GetAsync("/sitemapdotnet.xml");
        var body = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/xml", response.Content.Headers.ContentType?.MediaType);
        Assert.Contains("<sitemapindex", body);
        Assert.Contains("https://api.yoursite.net/sitemapdotnet-snes-1.xml", body);
    }

    [Fact]
    public async Task SitemapPrincipaisDotnet_RetornaXmlComUrlsPrincipais()
    {
        var response = await _client.GetAsync("/sitemap-principaisdotnet.xml");
        var body = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/xml", response.Content.Headers.ContentType?.MediaType);
        Assert.Contains("https://www.yoursite.net/games", body);
        Assert.Contains("https://www.yoursite.net/emulators", body);
        Assert.Contains("https://www.yoursite.net/post", body);
        Assert.Contains("https://www.yoursite.net/games/snes/1", body);
    }

    [Fact]
    public async Task Sitemap_HeadRequest_RetornaOk()
    {
        var request = new HttpRequestMessage(HttpMethod.Head, "/sitemap.xml");
        var response = await _client.SendAsync(request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    private sealed class EnsureCreatedMigrator(IRelationalDatabaseCreator creator) : IMigrator
    {
        public void Migrate(string? targetMigration = null) => creator.EnsureCreated();

        public Task MigrateAsync(string? targetMigration = null, CancellationToken cancellationToken = default)
            => creator.EnsureCreatedAsync(cancellationToken);

        public string GenerateScript(string? fromMigration = null, string? toMigration = null, MigrationsSqlGenerationOptions options = MigrationsSqlGenerationOptions.Default)
            => string.Empty;

        public bool HasPendingModelChanges() => false;
    }
}

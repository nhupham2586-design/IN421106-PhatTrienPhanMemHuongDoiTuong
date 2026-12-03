using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace ShopOnline.Ch06.Tests;

/// <summary>
/// Integration test that chay that API (WebApplicationFactory) voi SQLite file tam.
/// Khong can PostgreSQL, khong can Docker.
/// </summary>
public sealed class ShopOnlineFactory : WebApplicationFactory<Program>
{
    private readonly string _dbPath =
        Path.Combine(Path.GetTempPath(), $"ch06-it-{Guid.NewGuid():N}.db");

    public ShopOnlineFactory()
    {
        if (File.Exists(_dbPath)) File.Delete(_dbPath);

        // Program.cs doc connection string RAT TRUOC khi Build(), nen phai dat
        // bien moi truong truoc khi WebApplicationFactory tao host.
        Environment.SetEnvironmentVariable(
            "ConnectionStrings__DefaultConnection", $"Data Source={_dbPath}");
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing)
        {
            Environment.SetEnvironmentVariable("ConnectionStrings__DefaultConnection", null);
            if (File.Exists(_dbPath))
            {
                try { File.Delete(_dbPath); } catch (IOException) { }
            }
        }
    }
}

public class ApiIntegrationTests : IClassFixture<ShopOnlineFactory>
{
    private readonly ShopOnlineFactory _factory;

    public ApiIntegrationTests(ShopOnlineFactory factory) => _factory = factory;

    private async Task<HttpClient> AuthorizedClientAsync()
    {
        var client = _factory.CreateClient();
        var response = await client.PostAsJsonAsync("/api/auth/login",
            new { email = "member@shop.local", password = "Member@12345" });
        response.EnsureSuccessStatusCode();

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        var token = body.GetProperty("accessToken").GetString()!;
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);
        return client;
    }

    [Fact]
    public async Task Healthz_Returns200()
    {
        var response = await _factory.CreateClient().GetAsync("/healthz");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetProducts_WithoutToken_Returns401()
    {
        var response = await _factory.CreateClient().GetAsync("/api/products");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Login_WithWrongPassword_Returns401()
    {
        var response = await _factory.CreateClient().PostAsJsonAsync("/api/auth/login",
            new { email = "member@shop.local", password = "sai" });
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task PostProduct_WithValidBody_Returns201AndLocation()
    {
        var client = await AuthorizedClientAsync();
        var response = await client.PostAsJsonAsync("/api/products", new
        {
            name = "Hoa integration test",
            description = "mo ta",
            price = 12345m,
            stock = 7
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);
        Assert.Contains("Hoa integration test", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task GetProductById_WhenMissing_Returns404()
    {
        var client = await AuthorizedClientAsync();
        var response = await client.GetAsync($"/api/products/{Guid.NewGuid()}");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}

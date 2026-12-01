using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using PetAdoption.Demo;
using Xunit;

namespace PetAdoption.Demo.Tests;

public sealed class AdoptionRequestTests : IDisposable
{
    private const string ListingPage = "/listings/1";
    private readonly string databasePath =
        Path.Combine(Path.GetTempPath(), $"pet-adoption-{Guid.NewGuid():N}.db");

    [Fact(DisplayName = "DEMO-01 — Geçerli talep SQLite'a kaydedilir ve onay gösterilir")]
    public async Task ValidRequestIsStoredAndConfirmed()
    {
        await using var app = await StartDemoAsync();
        using var client = app.GetTestClient();
        const string message = "Misket için uygun bir yaşam alanım var.";
        using var response = await SubmitAsync(client, $"  {message}  ");

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal(ListingPage, response.Headers.Location?.OriginalString);

        await using var connection = await OpenDatabaseAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT id, listing_id, message FROM adoption_requests;";
        await using var row = await command.ExecuteReaderAsync();
        Assert.True(await row.ReadAsync());
        var requestId = row.GetInt64(0);
        Assert.Equal(1, row.GetInt32(1));
        Assert.Equal(message, row.GetString(2));
        Assert.False(await row.ReadAsync());

        using var confirmation = new HttpRequestMessage(HttpMethod.Get, response.Headers.Location);
        confirmation.Headers.Add("Cookie", CookiesFrom(response));
        using var confirmationResponse = await client.SendAsync(confirmation);
        var html = WebUtility.HtmlDecode(await confirmationResponse.Content.ReadAsStringAsync());
        Assert.Equal(HttpStatusCode.OK, confirmationResponse.StatusCode);
        Assert.Contains("Talep alındı.", html);
        Assert.Contains($"<strong>#{requestId}</strong>", html);
    }

    [Theory(DisplayName = "DEMO-02 — Geçersiz talep SQLite'a yazılmaz")]
    [InlineData(0)]
    [InlineData(9)]
    [InlineData(501)]
    public async Task InvalidRequestIsDisplayedWithoutSaving(int length)
    {
        await using var app = await StartDemoAsync();
        using var client = app.GetTestClient();
        var message = length == 0 ? "          " : new string('a', length);
        using var response = await SubmitAsync(client, message);

        var html = WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync());
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Mesaj 10 ile 500 karakter arasında olmalıdır.", html);
        Assert.DoesNotContain("request-confirmation", html);

        await using var connection = await OpenDatabaseAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM adoption_requests;";
        Assert.Equal(0L, Assert.IsType<long>(await command.ExecuteScalarAsync()));
    }

    private async Task<WebApplication> StartDemoAsync()
    {
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions
        {
            ApplicationName = typeof(DemoApplication).Assembly.GetName().Name
        });
        builder.WebHost.UseTestServer();
        builder.Logging.ClearProviders();
        builder.Services.AddDataProtection().UseEphemeralDataProtectionProvider();
        builder.Configuration["AdoptionRequests:DatabasePath"] = databasePath;
        var app = await DemoApplication.BuildAsync(builder);
        await app.StartAsync();
        return app;
    }

    private async Task<SqliteConnection> OpenDatabaseAsync()
    {
        var connection = new SqliteConnection(new SqliteConnectionStringBuilder
        {
            DataSource = databasePath,
            Pooling = false
        }.ToString());
        await connection.OpenAsync();
        return connection;
    }

    private static async Task<HttpResponseMessage> SubmitAsync(HttpClient client, string message)
    {
        using var page = await client.GetAsync(ListingPage);
        page.EnsureSuccessStatusCode();
        var html = await page.Content.ReadAsStringAsync();
        var token = Regex.Match(html, """name="__RequestVerificationToken"[^>]*value="([^"]+)""");
        Assert.True(token.Success);
        using var request = new HttpRequestMessage(HttpMethod.Post, ListingPage)
        {
            Content = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["Message"] = message,
                ["__RequestVerificationToken"] = WebUtility.HtmlDecode(token.Groups[1].Value)
            })
        };
        request.Headers.Add("Cookie", CookiesFrom(page));
        return await client.SendAsync(request);
    }

    private static string CookiesFrom(HttpResponseMessage response) =>
        string.Join("; ", response.Headers.GetValues("Set-Cookie").Select(cookie => cookie.Split(';', 2)[0]));

    public void Dispose() => File.Delete(databasePath);
}

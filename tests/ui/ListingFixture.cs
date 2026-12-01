using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text.Json;

namespace PetAdoption.UiTests;

internal sealed record ListingFixture(int Id, string Name, string Email, string Password)
{
    public static async Task<ListingFixture> CreateAsync(Uri baseUri)
    {
        var runId = Guid.NewGuid().ToString("N");
        var email = $"qa-{runId}@example.test";
        var password = $"Demo-{runId}";
        var phone = $"000{RandomNumberGenerator.GetInt32(10_000_000):D7}";
        var name = $"QA Misket {runId[..8]}";
        using var api = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false })
        {
            BaseAddress = baseUri,
            Timeout = TimeSpan.FromSeconds(30)
        };

        using var registration = await api.PostAsJsonAsync("/api/auth/register", new
        {
            Name = "Pet Adoption Test",
            Email = email,
            Phone = phone,
            Password = password,
            ConfirmPassword = password
        });
        registration.EnsureSuccessStatusCode();

        using var login = await api.PostAsJsonAsync("/api/auth/login", new { Email = email, Password = password });
        login.EnsureSuccessStatusCode();
        using var loginJson = JsonDocument.Parse(await login.Content.ReadAsStringAsync());
        var token = loginJson.RootElement.GetProperty("data").GetProperty("token").GetString();

        using var form = new MultipartFormDataContent
        {
            { new StringContent(name), "Name" },
            { new StringContent("Kedi"), "Type" },
            { new StringContent("2"), "Age" },
            { new StringContent("Ankara"), "City" },
            { new StringContent("Sentetik sağlık bilgisi"), "Health" },
            { new StringContent("Selenium testi için örnek ilan"), "Description" }
        };
        // One-pixel synthetic PNG used only to satisfy the listing photo requirement.
        var photo = new ByteArrayContent(Convert.FromBase64String(
            "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mP8/x8AAwMCAO+jte8AAAAASUVORK5CYII="));
        photo.Headers.ContentType = new MediaTypeHeaderValue("image/png");
        form.Add(photo, "images", "test-photo.png");

        using var request = new HttpRequestMessage(HttpMethod.Post, "/api/listings") { Content = form };
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        using var creation = await api.SendAsync(request);
        creation.EnsureSuccessStatusCode();
        using var creationJson = JsonDocument.Parse(await creation.Content.ReadAsStringAsync());
        var id = creationJson.RootElement.GetProperty("data").GetProperty("id").GetInt32();
        return new ListingFixture(id, name, email, password);
    }
}

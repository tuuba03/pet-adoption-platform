namespace PetAdoption.Demo;

public static class DemoApplication
{
    public static async Task<WebApplication> BuildAsync(WebApplicationBuilder builder)
    {
        builder.Services.AddRazorPages();

        var configuredPath = builder.Configuration["AdoptionRequests:DatabasePath"]
            ?? Path.Combine("App_Data", "adoption-requests.db");
        var databasePath = Path.GetFullPath(configuredPath, builder.Environment.ContentRootPath);
        var store = new AdoptionRequestStore(databasePath);
        await store.InitializeAsync();
        builder.Services.AddSingleton(store);

        var app = builder.Build();
        app.UseStaticFiles();
        app.MapRazorPages();

        app.MapGet("/api/listings", (string? species) =>
            DemoListings.All.Where(listing =>
                string.IsNullOrWhiteSpace(species) ||
                listing.Species.Equals(species.Trim(), StringComparison.OrdinalIgnoreCase)));

        app.MapGet("/api/listings/{id:int}", (int id) =>
        {
            var listing = DemoListings.Find(id);
            return listing is null
                ? Results.NotFound(new { message = "İlan bulunamadı." })
                : Results.Ok(listing);
        });

        app.MapPost("/soap/listings", ListingSoap.GetListingAsync);

        return app;
    }
}

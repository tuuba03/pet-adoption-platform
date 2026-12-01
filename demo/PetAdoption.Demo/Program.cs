var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

PetListing[] listings =
[
    new(1, "Misket", "cat", "İstanbul", "Oyuncu bir kedi. Kapalı yaşam alanına uygun."),
    new(2, "Tarçın", "dog", "İzmir", "Düzenli yürüyüşlere alışkın bir köpek."),
    new(3, "Bulut", "cat", "Ankara", "Sakin bir ev ortamı arayan yetişkin bir kedi.")
];

app.MapGet("/api/listings", (string? species) =>
    listings.Where(listing =>
        string.IsNullOrWhiteSpace(species) ||
        listing.Species.Equals(species.Trim(), StringComparison.OrdinalIgnoreCase)));

app.MapGet("/api/listings/{id:int}", (int id) =>
{
    var listing = Array.Find(listings, item => item.Id == id);
    return listing is null
        ? Results.NotFound(new { message = "İlan bulunamadı." })
        : Results.Ok(listing);
});

app.MapPost("/soap/listings", (HttpRequest request) => ListingSoap.GetListingAsync(request, listings));

app.Run();

record PetListing(int Id, string Name, string Species, string City, string Description);

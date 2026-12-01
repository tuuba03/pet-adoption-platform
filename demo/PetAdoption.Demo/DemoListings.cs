using System.Text.Json.Serialization;

namespace PetAdoption.Demo;

public sealed record PetListing(int Id, string Name, string Species, string City, string Description)
{
    [JsonIgnore]
    public string SpeciesLabel => Species == "cat" ? "Kedi" : "Köpek";
}

internal static class DemoListings
{
    internal static IReadOnlyList<PetListing> All { get; } = Array.AsReadOnly<PetListing>(
    [
        new(1, "Misket", "cat", "İstanbul", "Oyuncu bir kedi. Kapalı yaşam alanına uygun."),
        new(2, "Tarçın", "dog", "İzmir", "Düzenli yürüyüşlere alışkın bir köpek."),
        new(3, "Bulut", "cat", "Ankara", "Sakin bir ev ortamı arayan yetişkin bir kedi.")
    ]);

    internal static PetListing? Find(int id) => All.FirstOrDefault(listing => listing.Id == id);
}

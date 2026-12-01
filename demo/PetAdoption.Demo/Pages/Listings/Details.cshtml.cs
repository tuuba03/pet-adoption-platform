using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace PetAdoption.Demo.Pages.Listings;

public sealed class DetailsModel(AdoptionRequestStore store) : PageModel
{
    public const int MinMessageLength = 10;
    public const int MaxMessageLength = 500;

    public PetListing Listing { get; private set; } = null!;

    [BindProperty]
    public string? Message { get; set; }

    [TempData]
    public string? RequestId { get; set; }

    public IActionResult OnGet(int id)
    {
        var listing = DemoListings.Find(id);
        if (listing is null)
        {
            return NotFound();
        }

        Listing = listing;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id, CancellationToken cancellationToken)
    {
        var listing = DemoListings.Find(id);
        if (listing is null)
        {
            return NotFound();
        }

        Listing = listing;
        var message = Message?.Trim() ?? string.Empty;
        if (message.Length is < MinMessageLength or > MaxMessageLength)
        {
            ModelState.AddModelError(nameof(Message), "Mesaj 10 ile 500 karakter arasında olmalıdır.");
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        var requestId = await store.SaveAsync(id, message, cancellationToken);
        RequestId = requestId.ToString(CultureInfo.InvariantCulture);
        return RedirectToPage(new { id });
    }
}

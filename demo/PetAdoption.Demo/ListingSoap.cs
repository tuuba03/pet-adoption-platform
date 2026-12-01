using System.Xml;
using System.Xml.Linq;

internal static class ListingSoap
{
    private static readonly XNamespace EnvelopeNamespace = "http://schemas.xmlsoap.org/soap/envelope/";
    private static readonly XNamespace ListingNamespace = "urn:pet-adoption:demo:listings";

    public static async Task<IResult> GetListingAsync(HttpRequest request, PetListing[] listings)
    {
        var settings = new XmlReaderSettings
        {
            Async = true,
            DtdProcessing = DtdProcessing.Prohibit,
            XmlResolver = null,
            MaxCharactersInDocument = 4096
        };

        XElement? operation;
        try
        {
            using var reader = XmlReader.Create(request.Body, settings);
            var document = await XDocument.LoadAsync(reader, LoadOptions.None, request.HttpContext.RequestAborted);
            operation = document.Element(EnvelopeNamespace + "Envelope")?
                .Element(EnvelopeNamespace + "Body")?.Element(ListingNamespace + "GetListing");
        }
        catch (XmlException)
        {
            return Fault("Geçersiz SOAP isteği.");
        }

        if (!int.TryParse(operation?.Element(ListingNamespace + "Id")?.Value, out var id))
        {
            return Fault("Geçerli bir ilan kimliği gerekli.");
        }

        var listing = Array.Find(listings, item => item.Id == id);
        return listing is null
            ? Fault("İlan bulunamadı.")
            : Reply(new XElement(ListingNamespace + "GetListingResponse",
                new XElement(ListingNamespace + "Id", listing.Id),
                new XElement(ListingNamespace + "Name", listing.Name)), StatusCodes.Status200OK);
    }

    private static IResult Fault(string message) =>
        Reply(new XElement(EnvelopeNamespace + "Fault",
            new XElement("faultcode", "soap:Client"),
            new XElement("faultstring", message)), StatusCodes.Status500InternalServerError);

    private static IResult Reply(XElement payload, int statusCode)
    {
        var envelope = new XElement(EnvelopeNamespace + "Envelope",
            new XAttribute(XNamespace.Xmlns + "soap", EnvelopeNamespace),
            new XAttribute(XNamespace.Xmlns + "pet", ListingNamespace),
            new XElement(EnvelopeNamespace + "Body", payload));

        return Results.Content(envelope.ToString(SaveOptions.DisableFormatting), "text/xml; charset=utf-8",
            statusCode: statusCode);
    }
}

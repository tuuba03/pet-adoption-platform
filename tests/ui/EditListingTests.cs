using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Chromium;
using OpenQA.Selenium.Support.UI;
using Xunit;
using Xunit.Abstractions;

namespace PetAdoption.UiTests;

public sealed class EditListingTests(ITestOutputHelper output)
{
    [Fact(DisplayName = "UI-01 — Kaydedilen ilan adı liste yenilendikten sonra görünür")]
    public async Task OwnerCanRenameListing()
    {
        var baseUri = LocalAppAddress();
        var listing = await ListingFixture.CreateAsync(baseUri);
        var updatedName = listing.Name + " - guncellendi";
        var managePath = "/Listings/MyListings";
        var editPath = $"/Listings/Edit/{listing.Id}";
        var listingHeading = By.XPath($"//a[@href='{editPath}']/ancestor::div[.//h3][1]//h3");

        var options = new ChromeOptions { PageLoadStrategy = PageLoadStrategy.Eager };
        options.AddArguments("--headless=new", "--window-size=1280,900");
        using var driver = new ChromeDriver(options);
        var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(15));

        try
        {
            SignIn(driver, wait, baseUri, listing);

            driver.Navigate().GoToUrl(new Uri(baseUri, managePath));
            Assert.Equal(listing.Name, Visible(wait, listingHeading).Text);
            Visible(wait, By.CssSelector($"a[href='{editPath}']")).Click();

            var nameField = Visible(wait, By.Id("Name"));
            Assert.Equal(listing.Name, nameField.GetDomProperty("value"));
            nameField.Clear();
            nameField.SendKeys(updatedName);
            Visible(wait, By.CssSelector("form[enctype='multipart/form-data'] button[type='submit']")).Click();

            wait.Until(browser => new Uri(browser.Url).AbsolutePath == managePath);
            Assert.Equal(updatedName, Visible(wait, listingHeading).Text);
            driver.Navigate().Refresh();
            Assert.Equal(updatedName, Visible(wait, listingHeading).Text);
        }
        catch
        {
            var screenshot = Path.Combine(AppContext.BaseDirectory, $"UI-01-{listing.Id}.png");
            try
            {
                driver.GetScreenshot().SaveAsFile(screenshot);
                output.WriteLine($"Failure screenshot: {screenshot}");
            }
            catch (Exception error) when (error is WebDriverException or IOException or UnauthorizedAccessException)
            {
                output.WriteLine($"Failure screenshot unavailable: {error.Message}");
            }

            throw;
        }
    }

    [Theory(DisplayName = "MOB-01 — Mobil ölçülerde ilan listesinden detay ekranına geçilir")]
    [InlineData(360, 800)]
    [InlineData(390, 844)]
    public async Task MobileListingOpensDetails(int width, int height)
    {
        var baseUri = LocalAppAddress();
        var listing = await ListingFixture.CreateAsync(baseUri);
        var options = new ChromeOptions { PageLoadStrategy = PageLoadStrategy.Eager };
        options.AddArgument("--headless=new");
        options.EnableMobileEmulation(new ChromiumMobileEmulationDeviceSettings
        {
            UserAgent = "Mozilla/5.0 (Linux; Android 10; K) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/158.0.0.0 Mobile Safari/537.36",
            Width = width,
            Height = height,
            PixelRatio = 2,
            EnableTouchEvents = true
        });
        using var driver = new ChromeDriver(options);
        var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(15));
        var detailsPath = $"/Listings/Details/{listing.Id}";

        SignIn(driver, wait, baseUri, listing);
        driver.Navigate().GoToUrl(new Uri(baseUri, "/Home/Dashboard"));
        Assert.Equal("Sahiplendirme İlanları", Visible(wait, By.CssSelector("h1")).Text);
        AssertMobileWidth(driver, width);
        Visible(wait, By.CssSelector($"a[href='{detailsPath}']")).Click();

        wait.Until(browser => new Uri(browser.Url).AbsolutePath == detailsPath);
        Assert.Equal(listing.Name, Visible(wait, By.CssSelector("h1")).Text);
        AssertMobileWidth(driver, width);
    }

    private static void AssertMobileWidth(ChromeDriver driver, int width)
    {
        var layoutWidth = Assert.IsType<long>(driver.ExecuteScript("return document.documentElement.clientWidth;"));
        Assert.Equal(width, layoutWidth);
    }

    private static Uri LocalAppAddress()
    {
        var address = Environment.GetEnvironmentVariable("PET_ADOPTION_UI_URL");
        if (!Uri.TryCreate(address, UriKind.Absolute, out var baseUri) ||
            !baseUri.IsLoopback || baseUri.Scheme is not ("http" or "https"))
        {
            throw new InvalidOperationException(
                "Set PET_ADOPTION_UI_URL to the local MVC app backed by a disposable test database.");
        }

        return baseUri;
    }

    private static void SignIn(ChromeDriver driver, WebDriverWait wait, Uri baseUri, ListingFixture listing)
    {
        driver.Navigate().GoToUrl(new Uri(baseUri, "/AuthMvc/Login"));
        Visible(wait, By.Id("Email")).SendKeys(listing.Email);
        Visible(wait, By.Id("Password")).SendKeys(listing.Password);
        Visible(wait, By.CssSelector("form button[type='submit']")).Click();
        wait.Until(browser => new Uri(browser.Url).AbsolutePath is "/" or "/Home" or "/Home/Index" or "/Home/Dashboard");
    }

    private static IWebElement Visible(WebDriverWait wait, By locator) =>
        wait.Until(browser => browser.FindElements(locator).FirstOrDefault(element => element.Displayed))!;
}

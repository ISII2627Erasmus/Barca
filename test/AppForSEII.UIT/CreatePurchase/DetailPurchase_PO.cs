using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using System.Globalization;

namespace AppForSEII.UIT.PurchaseItems;

public class DetailPurchase_PO : PageObject
{
    private readonly By _nameSurnameBy = By.Id("NameSurname");
    private readonly By _purchaseDateBy = By.Id("PurchaseDate");
    private readonly By _descriptionBy = By.Id("PurchaseDescription");
    private readonly By _wrappedBy = By.Id("Wrapped");
    private readonly By _totalPriceBy = By.Id("TotalPriceSummary");
    private readonly By _purchaseItemsBy = By.Id("PurchasedItems");

    private IWebElement FindNameSurname() => _driver.FindElement(_nameSurnameBy);
    private IWebElement FindPurchaseDate() => _driver.FindElement(_purchaseDateBy);
    private IWebElement FindDescription() => _driver.FindElement(_descriptionBy);
    private IWebElement FindWrapped() => _driver.FindElement(_wrappedBy);
    private IWebElement FindTotalPrice() => _driver.FindElement(_totalPriceBy);

    public DetailPurchase_PO(IWebDriver driver, ITestOutputHelper output) : base(driver, output)
    {
    }

    public void WaitForPage() => WaitForBeingVisible(_purchaseItemsBy);

    public bool CheckPurchaseSummary(string description, bool wrapped, string total)
    {
        WaitForBeingVisible(_totalPriceBy);
        bool result = !string.IsNullOrWhiteSpace(FindNameSurname().Text);
<<<<<<< HEAD
=======
        var actualDate = DateTime.Parse(FindPurchaseDate().Text, CultureInfo.InvariantCulture);

>>>>>>> 460a4fb28f39fd46e37194d3cb82d308709226ce
        var actualDate = DateTime.ParseExact(
            FindPurchaseDate().Text,
            "dd/MM/yyyy HH:mm:ss",
            CultureInfo.InvariantCulture);
<<<<<<< HEAD
=======

>>>>>>> 460a4fb28f39fd46e37194d3cb82d308709226ce
        result = result && Math.Abs((actualDate - DateTime.UtcNow).TotalMinutes) < 1;
        result = result && FindDescription().Text == (string.IsNullOrWhiteSpace(description) ? "-" : description);
        result = result && FindWrapped().Text == (wrapped ? "Yes" : "No");
        result = result && FindTotalPrice().Text.Contains(total);
        return result;
    }

    public bool CheckPurchasedItems(List<string[]> expectedRows) =>
        CheckBodyTable(expectedRows, _purchaseItemsBy);

    public bool HasPurchaseId() => GetPurchaseId().HasValue;

    public int? GetPurchaseId()
    {
        var value = new Uri(_driver.Url).Query.TrimStart('?')
            .Split('&').FirstOrDefault(part => part.StartsWith("PurchaseId=", StringComparison.OrdinalIgnoreCase))?
            .Split('=').Last();
        return int.TryParse(value, out var id) ? id : null;
    }
}

using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using System.Globalization;

namespace AppForSEII.UIT.PurchaseItems;

public class DetailPurchase_PO : PageObject
{
    private readonly By _totalPriceBy = By.Id("TotalPriceSummary");
    private readonly By _purchaseItemsBy = By.Id("PurchasedItems");

    public DetailPurchase_PO(IWebDriver driver, ITestOutputHelper output) : base(driver, output)
    {
    }

    public void WaitForPage() => WaitForBeingVisible(_purchaseItemsBy);

    public bool CheckPurchaseSummary(string customerName, string description, bool wrapped, string total)
    {
        WaitForBeingVisible(_totalPriceBy);
        bool result = _driver.FindElement(By.Id("NameSurname")).Text == customerName;
        var actualDate = DateTime.ParseExact(
            _driver.FindElement(By.Id("PurchaseDate")).Text,
            "dd/MM/yyyy HH:mm:ss",
            CultureInfo.InvariantCulture);
        result = result && Math.Abs((actualDate - DateTime.UtcNow).TotalMinutes) < 1;
        result = result && _driver.FindElement(By.Id("PurchaseDescription")).Text
            == (string.IsNullOrWhiteSpace(description) ? "-" : description);
        result = result && _driver.FindElement(By.Id("Wrapped")).Text == (wrapped ? "Yes" : "No");
        result = result && _driver.FindElement(_totalPriceBy).Text.Contains(total);
        return result;
    }

    public bool CheckPurchasedItems(List<string[]> expectedRows)
    {
        return CheckBodyTable(expectedRows, _purchaseItemsBy);
    }
}

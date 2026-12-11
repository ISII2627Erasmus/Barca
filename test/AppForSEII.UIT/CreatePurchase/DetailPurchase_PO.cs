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

    public bool CheckPurchaseSummary(string customerName, string description, bool wrapped, string total, List<string[]> purchaseItems)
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
        return result && CheckBodyTable(purchaseItems, _purchaseItemsBy);
    }

    // Exam practice only: the specified flows already check all receipt rows in CheckPurchaseSummary.
    // Uncomment to check whether a removed item is absent from the final receipt.
    // public bool IsItemOnReceipt(string itemName)
    // {
    //     WaitForBeingVisible(_purchaseItemsBy);
    //     var names = _driver.FindElement(_purchaseItemsBy).FindElements(By.CssSelector("tbody tr > td:first-child"));
    //     return names.Any(cell => cell.Text.Trim() == itemName);
    // }
}

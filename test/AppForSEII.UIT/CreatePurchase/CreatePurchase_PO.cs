using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System.Globalization;

namespace AppForSEII.UIT.PurchaseItems;

public class CreatePurchase_PO : PageObject
{
    private readonly By _streetBy = By.Id("street");
    private readonly By _submitBy = By.Id("createPurchase");
    private readonly By _validationErrorBy = By.Id("ValidationError");
    private readonly By _dialogBy = By.Id("DialogOKSaveDelete");

    private IWebElement FindStreet() => _driver.FindElement(_streetBy);
    private IWebElement FindCity() => _driver.FindElement(By.Id("city"));
    private IWebElement FindProvince() => _driver.FindElement(By.Id("province"));
    private IWebElement FindCreditCard() => _driver.FindElement(By.Id("creditCardNumber"));
    private IWebElement FindCcv() => _driver.FindElement(By.Id("ccv"));
    private IWebElement FindExpirationDate() => _driver.FindElement(By.Id("expirationDate"));
    private IWebElement FindDescription() => _driver.FindElement(By.Id("purchaseDescription"));
    private IWebElement FindWrapped() => _driver.FindElement(By.Id("wrapped"));

    public CreatePurchase_PO(IWebDriver driver, ITestOutputHelper output) : base(driver, output)
    {
    }

    public void FillInPurchaseInfo(
        string street,
        string city,
        string province,
        string creditCardNumber,
        string ccv,
        string expirationDate,
        string description,
        bool wrapped)
    {
        WaitForBeingVisible(_streetBy);
        FillText(FindStreet(), street);
        FillText(FindCity(), city);
        FillText(FindProvince(), province);
        FillText(FindCreditCard(), creditCardNumber);
        FillText(FindCcv(), ccv);
        FillText(FindExpirationDate(), expirationDate);
        FillText(FindDescription(), description);

        if (FindWrapped().Selected != wrapped)
            PurchaseButton.Click(_driver, FindWrapped());
    }

    public void Fillstreet(string street)
    {
        WaitForBeingVisible(_streetBy);
        FillText(FindStreet(), street);
    }


    public void Fillcity(string city)
    {
        WaitForBeingVisible(_streetBy);
        FillText(FindCity(), city);
    }

    
    public void FillcreditCardNumber(string creditCardNumber)
    {
        WaitForBeingVisible(_streetBy);
        FillText(FindCreditCard(), creditCardNumber);
    }

    public void FillCcv(string ccv)
    {
        WaitForBeingVisible(_streetBy);
        FillText(FindCcv(), ccv);
    }

    public void FillexpirationDate(string expirationDate)
    {
        WaitForBeingVisible(_streetBy);
        FillText(FindExpirationDate(), expirationDate);
    }
    
    public void Filldescription(string description)
    {
        WaitForBeingVisible(_streetBy);
        FillText(FindDescription(), description);
    }

    public void FillWrapped(bool wrapped)
    {
        if (FindWrapped().Selected != wrapped)
            PurchaseButton.Click(_driver, FindWrapped());
    }


    public void SetFieldValue(string field, string value)
    {
        if (field == "quantity")
        {
            var item = _driver.FindElement(By.ClassName("purchase-item"));
            FillText(item.FindElement(By.TagName("input")), value);
            return;
        }

        if (field == "expirationDate" && value == "future")
            value = FutureExpirationDate();
        else if (field == "expirationDate" && value == "future-long")
            value = FutureExpirationDate("MM/yyyy");

        FillText(_driver.FindElement(By.Id(field)), value);
    }

// In checkout page setting quantity of an item
    public void SetQuantity(string itemName, int quantity)
    {
        WaitForBeingVisible(_streetBy);
        var itemCard = FindItemCard(itemName);
        FillText(itemCard.FindElement(By.TagName("input")),
            quantity.ToString(CultureInfo.InvariantCulture));
    }

    public (string Message, bool ItemMatches) GetStockErrorSummary(
        string itemName, string recommendedAge, string gender,
        string size, string brand, string sport, string price)
    {
        string message = GetErrorMessage();
        return (message, CheckFormItemDetails(itemName, recommendedAge, gender, size, brand, sport, price));
    }

    private bool CheckFormItemDetails(string itemName, string recommendedAge, string gender,
        string size, string brand, string sport, string price)
    {
        string details = FindItemCard(itemName).Text;
        return details.Contains($"Recommended age: {recommendedAge}")
            && details.Contains($"Gender: {gender}")
            && details.Contains($"Size: {size}")
            && details.Contains($"Brand: {brand}")
            && details.Contains($"Sport: {sport}")
            && details.Contains($"Unit price: {price}");
    }

    public bool CheckCheckoutSummary(string itemName, string recommendedAge, string gender,
        string size, string brand, string sport, string price, string total)
    {
        return CheckModalBodyText(total, _dialogBy)
            && CheckFormItemDetails(itemName, recommendedAge, gender, size, brand, sport, price)
            && _driver.FindElement(By.Id("purchaseTotal")).Text == $"Total: {total}";
    }

    public void SubmitPurchase()
    {
        WaitForBeingClickable(_submitBy);
        PurchaseButton.Click(_driver, _driver.FindElement(_submitBy));
    }

    public void ConfirmPurchase()
    {
        var confirm = By.Id("Button_DialogOK");
        WaitForBeingClickable(confirm);
        PurchaseButton.Click(_driver, _driver.FindElement(confirm));
    }

    // Exam practice only: uncomment when a scenario returns from checkout to change the selection.
    // public void PressModifyItems()
    // {
    //     var modifyButton = By.Id("backToPurchaseItems");
    //     WaitForBeingClickable(modifyButton);
    //     _driver.FindElement(modifyButton).Click();
    // }

    public string GetErrorMessage()
    {
        WaitForBeingVisible(_validationErrorBy);
        return _driver.FindElement(_validationErrorBy).Text;
    }

    private static void FillText(IWebElement field, string value)
    {
        field.Clear();
        if (!string.IsNullOrEmpty(value))
            field.SendKeys(value);
        field.SendKeys(Keys.Tab);
    }

    private IWebElement FindItemCard(string itemName) => _driver.FindElements(By.ClassName("purchase-item"))
        .First(card => card.FindElement(By.TagName("h6")).Text.Trim() == itemName);

    public static string FutureExpirationDate(string format = "MM/yy") =>
        DateTime.Today.AddYears(2).ToString(format, CultureInfo.InvariantCulture);
}

internal static class PurchaseButton
{
    public static void Click(IWebDriver driver, IWebElement button)
    {
        var js = (IJavaScriptExecutor)driver;
        js.ExecuteScript("arguments[0].scrollIntoView({block: 'center', inline: 'center', behavior: 'instant'});", button);
        try
        {
            button.Click();
        }
        catch (ElementClickInterceptedException)
        {
            // A sticky header can still overlap the target on a short viewport.
            js.ExecuteScript("arguments[0].click();", button);
        }
    }
}

using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System.Globalization;

namespace AppForSEII.UIT.PurchaseItems;

public class CreatePurchase_PO : PageObject
{
    private readonly By _streetBy = By.Id("street");
    private readonly By _cityBy = By.Id("city");
    private readonly By _provinceBy = By.Id("province");
    private readonly By _creditCardBy = By.Id("creditCardNumber");
    private readonly By _ccvBy = By.Id("ccv");
    private readonly By _expirationDateBy = By.Id("expirationDate");
    private readonly By _descriptionBy = By.Id("purchaseDescription");
    private readonly By _wrappedBy = By.Id("wrapped");
    private readonly By _submitBy = By.Id("createPurchase");
    private readonly By _validationErrorBy = By.Id("ValidationError");
    private readonly By _purchaseErrorBy = By.Id("purchaseErrors");
    private readonly By _dialogBy = By.Id("DialogOKSaveDelete");

    private IWebElement FindStreet() => _driver.FindElement(_streetBy);
    private IWebElement FindCity() => _driver.FindElement(_cityBy);
    private IWebElement FindProvince() => _driver.FindElement(_provinceBy);
    private IWebElement FindCreditCard() => _driver.FindElement(_creditCardBy);
    private IWebElement FindCcv() => _driver.FindElement(_ccvBy);
    private IWebElement FindExpirationDate() => _driver.FindElement(_expirationDateBy);
    private IWebElement FindDescription() => _driver.FindElement(_descriptionBy);
    private IWebElement FindWrapped() => _driver.FindElement(_wrappedBy);

    public CreatePurchase_PO(IWebDriver driver, ITestOutputHelper output) : base(driver, output)
    {
    }

    public void WaitForPage() => WaitForBeingVisible(_streetBy);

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
            FindWrapped().Click();
    }

    public void SetFieldValue(string field, string value)
    {
        if (field == "quantity")
        {
            FillInQuantity(value);
            return;
        }

        var fieldBy = field switch
        {
            "street" => _streetBy,
            "city" => _cityBy,
            "province" => _provinceBy,
            "creditCardNumber" => _creditCardBy,
            "ccv" => _ccvBy,
            "expirationDate" => _expirationDateBy,
            _ => throw new ArgumentException($"Unknown purchase field: {field}", nameof(field))
        };

        if (field == "expirationDate" && value == "future")
            value = FutureExpirationDate();
        else if (field == "expirationDate" && value == "future-long")
            value = FutureExpirationDate("MM/yyyy");

        FillText(_driver.FindElement(fieldBy), value);
    }

    public void SetQuantity(string itemName, int quantity)
    {
        var itemCard = FindItemCard(itemName);
        var quantityInput = itemCard.FindElement(By.CssSelector("input[type='number']"));
        quantityInput.Clear();
        quantityInput.SendKeys(quantity.ToString(CultureInfo.InvariantCulture));
        quantityInput.SendKeys(Keys.Tab);
    }

    public bool CheckFormItemDetails(
        string itemName, string recommendedAge, string gender,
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

    public bool CheckFormTotal(string total)
    {
        var totalBy = By.Id("purchaseTotal");
        return new WebDriverWait(_driver, TimeSpan.FromSeconds(10)).Until(
            _ => _driver.FindElement(totalBy).Text.Contains(total));
    }

    public void SubmitPurchase()
    {
        WaitForBeingClickable(_submitBy);
        _driver.FindElement(_submitBy).Click();
    }

    public string ReturnValidationError()
    {
        var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
        wait.Until(_ => !string.IsNullOrWhiteSpace(ReadValidationError()));
        return ReadValidationError();
    }

    public bool IsConfirmationDialogDisplayed() =>
        _driver.FindElements(_dialogBy).Any(element => element.Displayed);

    public void WaitForConfirmationDialog() => WaitForBeingVisible(_dialogBy);

    public bool ConfirmationMessageContains(string expectedText) =>
        CheckModalBodyText(expectedText, _dialogBy);

    public void ConfirmPurchase()
    {
        WaitForBeingClickable(By.Id("Button_DialogOK"));
        _driver.FindElement(By.Id("Button_DialogOK")).Click();
    }

    public void CancelConfirmation()
    {
        WaitForBeingClickable(By.Id("Button_DialogCancel"));
        _driver.FindElement(By.Id("Button_DialogCancel")).Click();
    }

    public void PressModifyItems()
    {
        WaitForBeingClickable(By.Id("backToPurchaseItems"));
        _driver.FindElement(By.Id("backToPurchaseItems")).Click();
    }

    private void FillInQuantity(string quantity)
    {
        WaitForBeingVisible(By.CssSelector(".card input[type='number']"));
        var input = _driver.FindElement(By.CssSelector(".card input[type='number']"));
        input.Clear();
        input.SendKeys(quantity);
        input.SendKeys(Keys.Tab);
    }

    private static void FillText(IWebElement field, string value)
    {
        field.Clear();
        if (!string.IsNullOrEmpty(value))
            field.SendKeys(value);
        field.SendKeys(Keys.Tab);
    }

    private string ReadValidationError()
    {
        var errors = _driver.FindElements(_validationErrorBy)
            .Concat(_driver.FindElements(_purchaseErrorBy))
            .Concat(_driver.FindElements(By.CssSelector(".validation-message, .text-danger")));
        return string.Join(" ", errors.Where(error => error.Displayed)
            .Select(error => error.Text).Where(text => !string.IsNullOrWhiteSpace(text)));
    }

    private IWebElement FindItemCard(string itemName) => _driver.FindElements(By.CssSelector(".card"))
        .First(card => card.FindElement(By.TagName("h6")).Text.Trim() == itemName);

    public static string FutureExpirationDate(string format = "MM/yy") =>
        DateTime.Today.AddYears(2).ToString(format, CultureInfo.InvariantCulture);
}

using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;


namespace AppForSEII.UIT.PurchaseItems;

public class ListItemsForPurchase_PO : PageObject
{
    private readonly By _genderBy = By.Id("GenderFilter");
    private readonly By _sportBy = By.Id("SportFilter");
    private readonly By _searchBy = By.Id("SearchAvailableItems");
    private readonly By _clearFiltersBy = By.Id("ClearItemFilters");
    private readonly By _cartBy = By.Id("PurchaseCart");
    private readonly By _saveBy = By.Id("SavePurchaseSelection");
    private readonly By _itemsTableBy = By.Id("TableOfItems");
    private readonly By _cartTableBy = By.Id("SelectedItems");
    private readonly By _clearCartBy = By.Id("ClearPurchaseCart");
    private readonly By _emptyCartBy = By.Id("EmptyPurchaseCart");
    private readonly By _noMatchesBy = By.Id("NoItemsMatchFilters");
    private readonly By _noAvailableBy = By.Id("NoAvailablePurchaseItems");
    private readonly By _loadingBy = By.CssSelector("[role='status']");
    private readonly By _itemsErrorBy = By.CssSelector(".purchase-items-page .alert-danger");

    private IWebElement FindGender() => _driver.FindElement(_genderBy);
    private IWebElement FindSport() => _driver.FindElement(_sportBy);
    private IWebElement FindCart() => _driver.FindElement(_cartBy);
    private IWebElement FindSave() => _driver.FindElement(_saveBy);

    public ListItemsForPurchase_PO(IWebDriver driver, ITestOutputHelper output) : base(driver, output)
    {
    }

    public void WaitForItemsToLoad()
    {
        new WebDriverWait(_driver, TimeSpan.FromSeconds(30)).Until(driver =>
            driver.FindElements(_itemsTableBy).Any(element => element.Displayed)
            || driver.FindElements(_noAvailableBy).Any(element => element.Displayed)
            || driver.FindElements(_noMatchesBy).Any(element => element.Displayed)
            || driver.FindElements(_itemsErrorBy).Any(element => element.Displayed));
    }

    public void SearchItems(string gender, string sport)
    {
        WaitForBeingVisible(_genderBy);
        SelectFilter(FindGender(), gender);
        SelectFilter(FindSport(), sport);
        WaitForBeingClickable(_searchBy);
        _driver.FindElement(_searchBy).Click();
        WaitForLoadingToFinish();
    }

    public void ClearFilters()
    {
        WaitForBeingClickable(_clearFiltersBy);
        _driver.FindElement(_clearFiltersBy).Click();
        WaitForLoadingToFinish();
    }

    public void SelectItems(List<string> itemNames)
    {
        foreach (var itemName in itemNames)
            FindItemRow(_itemsTableBy, itemName)
                .FindElement(By.CssSelector("button[id^='itemToPurchase_']")).Click();
    }

    public void ShowPurchaseCart()
    {
        WaitForBeingClickable(_cartBy);
        FindCart().Click();
    }

    public void ModifyPurchaseCart(string itemName)
    {
        ShowPurchaseCart();
        FindItemRow(_cartTableBy, itemName)
            .FindElement(By.CssSelector("button[id^='ItemSelected_']")).Click();
    }

    public void ClearPurchaseCart()
    {
        ShowPurchaseCart();
        WaitForBeingClickable(_clearCartBy);
        _driver.FindElement(_clearCartBy).Click();
    }

    public void SaveSelection()
    {
        WaitForBeingClickable(_saveBy);
        FindSave().Click();
        new WebDriverWait(_driver, TimeSpan.FromSeconds(30)).Until(
            driver => new Uri(driver.Url).AbsolutePath.TrimEnd('/') == "/purchases/createpurchase");
    }

    public bool CheckListOfItems(List<string[]> expectedItems) =>
        CheckBodyTable(expectedItems, _itemsTableBy);

    public bool CheckPurchaseCartItems(List<string[]> expectedItems) =>
        CheckBodyTable(expectedItems, _cartTableBy);

    public bool CheckPurchaseCartPrice(string expectedPrice) =>
        FindCart().Text.Contains(expectedPrice);

    public bool CheckSaveSelectionDisabled()
    {
        WaitForBeingVisible(_saveBy);
        return !FindSave().Enabled;
    }

    public bool CheckSaveSelectionEnabled()
    {
        WaitForBeingVisible(_saveBy);
        return FindSave().Enabled;
    }

    public bool CheckItemAddDisabled(string itemName) =>
        !FindItemRow(_itemsTableBy, itemName)
            .FindElement(By.CssSelector("button[id^='itemToPurchase_']")).Enabled;

    public bool CheckEmptyPurchaseCart()
    {
        WaitForBeingVisible(_emptyCartBy);
        return _driver.FindElement(_emptyCartBy).Displayed;
    }

    public bool CheckNoMatchingItemsMessage()
    {
        WaitForBeingVisible(_noMatchesBy);
        return _driver.FindElement(_noMatchesBy).Displayed;
    }

    public bool CheckNoAvailableItemsMessage()
    {
        WaitForBeingVisible(_noAvailableBy);
        return _driver.FindElement(_noAvailableBy).Displayed;
    }

    private static void SelectFilter(IWebElement filter, string selectedText)
    {
        var select = new SelectElement(filter);
        if (string.IsNullOrWhiteSpace(selectedText))
            select.SelectByValue(string.Empty);
        else
            select.SelectByText(selectedText);
    }

    private IWebElement FindItemRow(By tableBy, string itemName) =>
        _driver.FindElement(tableBy).FindElements(By.CssSelector("tbody tr"))
            .First(row => row.FindElement(By.TagName("td")).Text.Trim()
                .Equals(itemName, StringComparison.OrdinalIgnoreCase));

    private void WaitForLoadingToFinish() =>
        new WebDriverWait(_driver, TimeSpan.FromSeconds(30)).Until(
            driver => !driver.FindElements(_loadingBy).Any(element => element.Displayed));

namespace AppForSEII.UIT.PurchaseItems
{
    public class ListItemsForPurchase_PO : PageObject
    {
        private By _genderBy = By.Id("GenderFilter");
        private By _sportBy = By.Id("SportFilter");
        private By _searchBy = By.Id("SearchAvailableItems");
        private By _clearFiltersBy = By.Id("ClearItemFilters");
        private By _cartBy = By.Id("PurchaseCart");
        private By _saveBy = By.Id("SavePurchaseSelection");
        private By _itemsTableBy = By.Id("TableOfItems");
        private By _cartTableBy = By.Id("SelectedItems");
        private By _clearCartBy = By.Id("ClearPurchaseCart");
        private By _emptyCartBy = By.Id("EmptyPurchaseCart");
        private By _noMatchesBy = By.Id("NoItemsMatchFilters");
        private By _noAvailableBy = By.Id("NoAvailablePurchaseItems");

        private IWebElement FindCart() => _driver.FindElement(_cartBy);
        private IWebElement FindSave() => _driver.FindElement(_saveBy);

        public ListItemsForPurchase_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        public void WaitForItemsToLoad()
        {
            // Wait for the API request to finish and the results to be shown.
            System.Threading.Thread.Sleep(2000);
        }

        public void SearchItems(string gender, string sport)
        {
            WaitForBeingVisible(_genderBy);

            SelectElement selectGender = new SelectElement(_driver.FindElement(_genderBy));
            if (string.IsNullOrEmpty(gender))
                selectGender.SelectByValue("");
            else
                selectGender.SelectByText(gender);

            SelectElement selectSport = new SelectElement(_driver.FindElement(_sportBy));
            if (string.IsNullOrEmpty(sport))
                selectSport.SelectByValue("");
            else
                selectSport.SelectByText(sport);

            WaitForBeingClickable(_searchBy);
            _driver.FindElement(_searchBy).Click();
            WaitForItemsToLoad();
        }

        public void ClearFilters()
        {
            WaitForBeingClickable(_clearFiltersBy);
            _driver.FindElement(_clearFiltersBy).Click();
            WaitForItemsToLoad();
        }

        public void SelectItems(List<string> itemNames)
        {
            foreach (string itemName in itemNames)
            {
                IWebElement button = FindItemRow(_itemsTableBy, itemName)
                    .FindElement(By.CssSelector("button[id^='itemToPurchase_']"));
                button.Click();
            }
        }

        public void ShowPurchaseCart()
        {
            WaitForBeingClickable(_cartBy);
            FindCart().Click();
        }

        public void ModifyPurchaseCart(string itemName)
        {
            ShowPurchaseCart();
            FindItemRow(_cartTableBy, itemName)
                .FindElement(By.CssSelector("button[id^='ItemSelected_']")).Click();
        }

        public void ClearPurchaseCart()
        {
            ShowPurchaseCart();
            WaitForBeingClickable(_clearCartBy);
            _driver.FindElement(_clearCartBy).Click();
        }

        public void SaveSelection()
        {
            WaitForBeingClickable(_saveBy);
            FindSave().Click();
        }

        public bool CheckListOfItems(List<string[]> expectedItems) =>
            CheckBodyTable(expectedItems, _itemsTableBy);

        public bool CheckPurchaseCartItems(List<string[]> expectedItems) =>
            CheckBodyTable(expectedItems, _cartTableBy);

        public bool CheckPurchaseCartPrice(string expectedPrice) =>
            FindCart().Text.Contains(expectedPrice);

        public bool CheckSaveSelectionDisabled() => !FindSave().Enabled;

        public bool CheckSaveSelectionEnabled() => FindSave().Enabled;

        public bool CheckItemAddDisabled(string itemName) =>
            !FindItemRow(_itemsTableBy, itemName)
                .FindElement(By.CssSelector("button[id^='itemToPurchase_']")).Enabled;

        public bool CheckEmptyPurchaseCart()
        {
            WaitForBeingVisible(_emptyCartBy);
            return _driver.FindElement(_emptyCartBy).Displayed;
        }

        public bool CheckNoMatchingItemsMessage()
        {
            WaitForBeingVisible(_noMatchesBy);
            return _driver.FindElement(_noMatchesBy).Displayed;
        }

        public bool CheckNoAvailableItemsMessage()
        {
            WaitForBeingVisible(_noAvailableBy);
            return _driver.FindElement(_noAvailableBy).Displayed;
        }

        private IWebElement FindItemRow(By tableBy, string itemName) =>
            _driver.FindElement(tableBy).FindElements(By.CssSelector("tbody tr"))
                .First(row => row.FindElement(By.TagName("td")).Text.Trim() == itemName);
    }
}

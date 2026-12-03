using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.PurchaseItems;

public class ListItemsForPurchase_PO : PageObject
{
    private readonly By _genderFilterBy = By.Id("GenderFilter");
    private readonly By _sportFilterBy = By.Id("SportFilter");
    private readonly By _searchItemsBy = By.Id("SearchAvailableItems");
    private readonly By _purchaseCartBy = By.Id("PurchaseCart");
    private readonly By _saveSelectionBy = By.Id("SavePurchaseSelection");
    private readonly By _tableOfItemsBy = By.Id("TableOfItems");
    private readonly By _selectedItemsBy = By.Id("SelectedItems");
    private readonly By _clearCartBy = By.Id("ClearPurchaseCart");
    private readonly By _emptyCartBy = By.Id("EmptyPurchaseCart");
    private readonly By _noItemsMatchFiltersBy = By.Id("NoItemsMatchFilters");
    private readonly By _noAvailableItemsBy = By.Id("NoAvailablePurchaseItems");
    private readonly By _loadingStatusBy = By.CssSelector("[role='status']");
    private readonly By _errorMessageBy = By.CssSelector(".purchase-items-page .alert-danger");

    private IWebElement _genderFilter() => _driver.FindElement(_genderFilterBy);
    private IWebElement _sportFilter() => _driver.FindElement(_sportFilterBy);
    private IWebElement _searchItemsButton() => _driver.FindElement(_searchItemsBy);
    private IWebElement _purchaseCartButton() => _driver.FindElement(_purchaseCartBy);
    private IWebElement _saveSelectionButton() => _driver.FindElement(_saveSelectionBy);
    private IWebElement _clearCartButton() => _driver.FindElement(_clearCartBy);

    public ListItemsForPurchase_PO(IWebDriver driver, ITestOutputHelper output)
        : base(driver, output)
    {
    }

    public void WaitForItemsToLoad()
    {
        WaitForSearchResults(string.Empty, string.Empty);
    }

    public void SearchItems(string genderSelected, string sportSelected)
    {
        WaitForBeingVisible(_genderFilterBy);

        SelectFilter(_genderFilter(), genderSelected);
        SelectFilter(_sportFilter(), sportSelected);

        WaitForBeingClickable(_searchItemsBy);
        _searchItemsButton().Click();
        WaitForSearchResults(genderSelected, sportSelected);
    }

    public void SelectItems(List<string> itemNames)
    {
        foreach (var itemName in itemNames)
        {
            IWebElement itemRow = FindItemRow(_tableOfItemsBy, itemName);
            IWebElement addButton = itemRow.FindElement(By.CssSelector("button[id^='itemToPurchase_']"));
            string addButtonId = addButton.GetAttribute("id")
                ?? throw new NoSuchElementException($"The add button for '{itemName}' has no id.");
            WaitForBeingClickable(By.Id(addButtonId));
            addButton.Click();
        }
    }

    public void ShowPurchaseCart()
    {
        WaitForBeingClickable(_purchaseCartBy);
        _purchaseCartButton().Click();
    }

    public void ModifyPurchaseCart(string itemName)
    {
        ShowPurchaseCart();

        IWebElement itemRow = FindItemRow(_selectedItemsBy, itemName);
        IWebElement removeButton = itemRow.FindElement(By.CssSelector("button[id^='ItemSelected_']"));
        string removeButtonId = removeButton.GetAttribute("id")
            ?? throw new NoSuchElementException($"The remove button for '{itemName}' has no id.");
        WaitForBeingClickable(By.Id(removeButtonId));
        removeButton.Click();
    }

    public void ClearPurchaseCart()
    {
        ShowPurchaseCart();
        WaitForBeingClickable(_clearCartBy);
        _clearCartButton().Click();
    }

    public void SaveSelection()
    {
        WaitForBeingClickable(_saveSelectionBy);
        _saveSelectionButton().Click();

        var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
        wait.Until(_ => new Uri(_driver.Url).AbsolutePath.TrimEnd('/') == "/purchases/createpurchase");
    }

    public bool CheckListOfItems(List<string[]> expectedItems)
    {
        return CheckBodyTable(expectedItems, _tableOfItemsBy);
    }

    public bool CheckPurchaseCartItems(List<string[]> expectedItems)
    {
        return CheckBodyTable(expectedItems, _selectedItemsBy);
    }

    public bool CheckPurchaseCartPrice(string expectedPrice)
    {
        var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
        return wait.Until(_ => _purchaseCartButton().Text.Contains(expectedPrice, StringComparison.Ordinal));
    }

    public bool CheckSaveSelectionDisabled()
    {
        WaitForBeingVisible(_saveSelectionBy);
        return !_saveSelectionButton().Enabled;
    }

    public bool CheckItemAddDisabled(string itemName)
    {
        IWebElement itemRow = FindItemRow(_tableOfItemsBy, itemName);
        return !itemRow.FindElement(By.CssSelector("button[id^='itemToPurchase_']")).Enabled;
    }

    public bool CheckEmptyPurchaseCart()
    {
        WaitForBeingVisible(_emptyCartBy);
        return _driver.FindElement(_emptyCartBy).Displayed;
    }

    public bool CheckNoItemsMessage()
    {
        var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
        return wait.Until(_ =>
            _driver.FindElements(_noItemsMatchFiltersBy).Any(element => element.Displayed)
            || _driver.FindElements(_noAvailableItemsBy).Any(element => element.Displayed));
    }

    public string GetItemsErrorMessage()
    {
        WaitForBeingVisible(_errorMessageBy);
        return _driver.FindElement(_errorMessageBy).Text;
    }

    private void SelectFilter(IWebElement selectElement, string selectedText)
    {
        var select = new SelectElement(selectElement);
        if (string.IsNullOrWhiteSpace(selectedText))
        {
            select.SelectByValue(string.Empty);
        }
        else
        {
            select.SelectByText(selectedText);
        }
    }

    private IWebElement FindItemRow(By tableBy, string itemName)
    {
        WaitForBeingVisible(tableBy);
        return _driver.FindElements(tableBy)
            .SelectMany(table => table.FindElements(By.CssSelector("tbody tr")))
            .FirstOrDefault(row => string.Equals(
                row.FindElement(By.CssSelector("td:first-child")).Text.Trim(),
                itemName,
                StringComparison.OrdinalIgnoreCase))
            ?? throw new NoSuchElementException($"Item '{itemName}' was not found in the table.");
    }

    private void WaitForSearchResults(string genderSelected, string sportSelected)
    {
        var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
        wait.Until(_ =>
        {
            if (_driver.FindElements(_loadingStatusBy).Any(element => element.Displayed))
                return false;

            if (_driver.FindElements(_tableOfItemsBy).FirstOrDefault(element => element.Displayed) is { } table)
            {
                return table.FindElements(By.CssSelector("tbody tr")).All(row =>
                {
                    var cells = row.FindElements(By.TagName("td"));
                    return cells.Count >= 6
                        && (string.IsNullOrWhiteSpace(genderSelected)
                            || string.Equals(cells[2].Text.Trim(), genderSelected, StringComparison.OrdinalIgnoreCase))
                        && (string.IsNullOrWhiteSpace(sportSelected)
                            || string.Equals(cells[5].Text.Trim(), sportSelected, StringComparison.OrdinalIgnoreCase));
                });
            }

            if (!string.IsNullOrWhiteSpace(genderSelected) || !string.IsNullOrWhiteSpace(sportSelected))
                return _driver.FindElements(_noItemsMatchFiltersBy).Any(element => element.Displayed);

            return _driver.FindElements(_noAvailableItemsBy).Any(element => element.Displayed)
                || _driver.FindElements(_errorMessageBy).Any(element => element.Displayed);
        });
    }
}

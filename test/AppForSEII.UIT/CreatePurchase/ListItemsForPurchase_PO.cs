using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace AppForSEII.UIT.PurchaseItems
{
    public class ListItemsForPurchase_PO : PageObject
    {
        private By _genderBy = By.Id("GenderFilter");
        private By _sportBy = By.Id("SportFilter");
        private By _searchBy = By.Id("SearchAvailableItems");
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

        public void OpenFromMenu(string customerEmail)
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
            wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));
            wait.Until(driver => driver.FindElement(By.LinkText(customerEmail)).Displayed);
            var address = wait.Until(driver => driver.FindElement(By.Id("CreatePurchase")).GetDomProperty("href"));
            _driver.Navigate().GoToUrl(address);
            WaitForItemList();
        }

        public void WaitForItemList()
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
            wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));
            wait.Until(driver => driver.FindElement(_searchBy).Enabled);
        }

        private void RefreshResults(By button)
        {
            var heading = By.Id("results-heading");
            var previous = _driver.FindElement(heading);
            // Click the search button to refresh the results
            PurchaseButton.Click(_driver, _driver.FindElement(button));
            // Wait for 30 second until the heading element no longer equals the one that was before clicking the search button, indicating that the results have been refreshed 
            new WebDriverWait(_driver, TimeSpan.FromSeconds(30))
                .Until(driver => !previous.Equals(driver.FindElement(heading)));
        }

        public void SearchItems(string gender, string sport)
        {
            SelectElement selectGender = new SelectElement(_driver.FindElement(_genderBy));
            selectGender.SelectByText(string.IsNullOrEmpty(gender) ? "All genders" : gender);

            SelectElement selectSport = new SelectElement(_driver.FindElement(_sportBy));
            selectSport.SelectByText(string.IsNullOrEmpty(sport) ? "All sports" : sport);

            RefreshResults(_searchBy);
        }

        public void SelectItems(List<string> itemNames)
        {
            WaitForBeingVisible(_itemsTableBy);
            foreach (string itemName in itemNames)
            {
                IWebElement button = FindItemRow(_itemsTableBy, itemName)
                    .FindElement(By.TagName("button"));
                PurchaseButton.Click(_driver, button);
            }
        }

        public void ShowPurchaseCart()
        {
            WaitForBeingClickable(_cartBy);
            PurchaseButton.Click(_driver, FindCart());
        }
       
        // Currently commented in order to achieve 100% coverage of flows in use case
        // public void ModifyPurchaseCart(string itemName) // clicks the Remove button of the item in the cart, removes the passed item from the cart
        // {
        //     ShowPurchaseCart();
        //     FindItemRow(_cartTableBy, itemName)
        //         .FindElement(By.TagName("button")).Click();
        // }

        // public void ClearPurchaseCart()
        // {
        //     ShowPurchaseCart();
        //     WaitForBeingClickable(_clearCartBy);
        //     _driver.FindElement(_clearCartBy).Click();
        // }


        // public bool CheckNoMatchingItemsMessage()
        // {
        //     WaitForBeingVisible(_noMatchesBy);
        //     return _driver.FindElement(_noMatchesBy).Displayed;
        // }

        // public bool CheckPurchaseCart(List<string[]> expectedItems, string expectedPrice) => CheckBodyTable(expectedItems, _cartTableBy) && FindCart().Text.Contains(expectedPrice);

        // public bool CheckSaveSelectionEnabled() => FindSave().Enabled;

        // public bool CheckItemAddDisabled(string itemName) => !FindItemRow(_itemsTableBy, itemName).FindElement(By.TagName("button")).Enabled;

        public void SaveSelection()
        {
            WaitForBeingClickable(_saveBy);
            PurchaseButton.Click(_driver, FindSave());
        }

        public bool CheckListOfItems(List<string[]> expectedItems) =>
            CheckBodyTable(expectedItems, _itemsTableBy);

        private bool CheckSaveSelectionDisabled() => !FindSave().Enabled;

        public bool CheckEmptyPurchaseCart()
        {
            WaitForBeingVisible(_emptyCartBy);
            return _driver.FindElement(_emptyCartBy).Displayed && CheckSaveSelectionDisabled();
        }

        public (string Message, bool SaveDisabled) GetNoAvailableItemsSummary()
        {
            WaitForBeingVisible(_noAvailableBy);
            return (_driver.FindElement(_noAvailableBy).Text, CheckSaveSelectionDisabled());
        }

        private IWebElement FindItemRow(By tableBy, string itemName) =>
            _driver.FindElement(tableBy).FindElement(By.TagName("tbody")).FindElements(By.TagName("tr"))
                .First(row => row.FindElement(By.TagName("td")).Text.Trim() == itemName);
    }
}

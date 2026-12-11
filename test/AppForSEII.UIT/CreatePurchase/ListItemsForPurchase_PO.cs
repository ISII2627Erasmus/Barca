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
        private By _emptyCartBy = By.Id("EmptyPurchaseCart");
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
            _driver.FindElement(button).Click();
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
                button.Click();
            }
        }

        public void ShowPurchaseCart()
        {
            WaitForBeingClickable(_cartBy);
            FindCart().Click();
        }

        public void SaveSelection()
        {
            WaitForBeingClickable(_saveBy);
            FindSave().Click();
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

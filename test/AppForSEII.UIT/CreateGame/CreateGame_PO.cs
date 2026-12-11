using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Xunit.Abstractions;

namespace AppForSEII.UIT.CreateGame
{
    public class CreateGame_PO : PageObject
    {
        private By _gameNameBy = By.Id("GameName");
        private By _gameDateBy = By.Id("GameDate");
        private By _gamePlaceBy = By.Id("GamePlace");
        private By _gameDescriptionBy = By.Id("GameDescription");
        private By _confirmGameBy = By.Id("ConfirmGame");
        private By _modifyTeamsBy = By.Id("ModifyTeams");
        private By _viewGameDetailsBy = By.Id("ViewGameDetails");

        private By _successMessageBy =
            By.CssSelector(".alert-success");

        private By _errorMessageBy =
            By.CssSelector(".alert-danger");

        public CreateGame_PO(
            IWebDriver driver,
            ITestOutputHelper output)
            : base(driver, output)
        {
        }

        private void FillField(By locator, string value)
        {
            WaitForBeingVisible(locator);

            var element = _driver.FindElement(locator);
            element.Clear();

            if (!string.IsNullOrEmpty(value))
                element.SendKeys(value);

            element.SendKeys(Keys.Tab);
        }

        public void FillGameInformation(
            string name,
            DateTime date,
            string place,
            string description)
        {
            FillField(_gameNameBy, name);
            SetGameDate(date);
            FillField(_gamePlaceBy, place);
            FillField(_gameDescriptionBy, description);
        }

        public void FillGameInformationWithDefaultDate(
            string name,
            string place,
            string description)
        {
            FillField(_gameNameBy, name);
            FillField(_gamePlaceBy, place);
            FillField(_gameDescriptionBy, description);
        }

        public void SetGameDate(DateTime date)
        {
            WaitForBeingVisible(_gameDateBy);

            var element = _driver.FindElement(_gameDateBy);

            string value = date.ToString(
                "yyyy-MM-ddTHH:mm",
                System.Globalization.CultureInfo.InvariantCulture);

            var js = (IJavaScriptExecutor)_driver;

            js.ExecuteScript(
                @"arguments[0].value = arguments[1];
          arguments[0].dispatchEvent(
              new Event('input', { bubbles: true }));
          arguments[0].dispatchEvent(
              new Event('change', { bubbles: true }));",
                element, value);

            _output.WriteLine($"Expected date: {value}");
            _output.WriteLine($"Actual date: {element.GetDomProperty("value")}");
        }

        public void FillInvitationMessage(
            int teamId, string message)
        {
            FillField(
                By.Id($"InvitationMessage-{teamId}"),
                message);
        }

        public void ConfirmGame()
        {
            WaitForBeingClickable(_confirmGameBy);
            _driver.FindElement(_confirmGameBy).Click();
        }

        public void ModifyTeams()
        {
            var wait = new OpenQA.Selenium.Support.UI.WebDriverWait(
                _driver, TimeSpan.FromSeconds(30));

            wait.IgnoreExceptionTypes(
                typeof(StaleElementReferenceException),
                typeof(ElementClickInterceptedException),
                typeof(NoSuchElementException));

            wait.Until(driver =>
            {
                var button = driver.FindElement(_modifyTeamsBy);

                if (!button.Displayed || !button.Enabled)
                    return false;

                button.Click();
                return true;
            });
        }

        public void ViewGameDetails()
        {
            WaitForBeingClickable(_viewGameDetailsBy);
            _driver.FindElement(_viewGameDetailsBy).Click();
        }

        public bool CheckGameCreatedSuccessfully()
        {
            var wait = new WebDriverWait(
                _driver, TimeSpan.FromSeconds(30));

            return wait.Until(driver =>
                driver.FindElements(_successMessageBy)
                    .Any(element => element.Displayed &&
                        element.Text.Contains(
                            "Game created successfully!")));
        }

        public bool CheckErrorMessage(string expectedError)
        {
            var wait = new WebDriverWait(
                _driver, TimeSpan.FromSeconds(30));

            return wait.Until(driver =>
                driver.FindElements(_errorMessageBy)
                    .Any(element => element.Displayed &&
                        element.Text.Contains(expectedError)));
        }

        public string GetErrorMessage()
        {
            var wait = new WebDriverWait(
                _driver, TimeSpan.FromSeconds(30));

            var element = wait.Until(driver =>
                driver.FindElements(
                    By.CssSelector(".alert-danger li"))
                .FirstOrDefault(e => e.Displayed));

            return element.Text.Trim();
        }

        public bool CheckGameDetail(
            string label, string expectedValue)
        {
            var locator = By.XPath(
                $"//dt[normalize-space(.)='{label}']" +
                "/following-sibling::dd[1]");

            WaitForBeingVisible(locator);

            return _driver.FindElement(locator)
                .Text.Trim() == expectedValue;
        }

        public bool CheckInvitedTeams(
            List<string[]> expectedTeams)
        {
            By tableBy = By.CssSelector(
                ".table-responsive table");

            WaitForBeingVisible(tableBy);

            return CheckBodyTable(expectedTeams, tableBy);
        }
    }
}
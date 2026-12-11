using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Xunit.Abstractions;

namespace AppForSEII.UIT.CreateGame
{
    public class CreateGame_PO : PageObject
    {
        private readonly By _gameNameBy = By.Id("GameName");
        private readonly By _gameDateBy = By.Id("GameDate");
        private readonly By _gamePlaceBy = By.Id("GamePlace");
        private readonly By _gameDescriptionBy = By.Id("GameDescription");
        private readonly By _confirmGameBy = By.Id("ConfirmGame");
        private readonly By _modifyTeamsBy = By.Id("ModifyTeams");
        private readonly By _viewGameDetailsBy = By.Id("ViewGameDetails");

        private readonly By _successMessageBy =
            By.CssSelector(".alert-success");

        private readonly By _errorMessageBy =
            By.CssSelector(".alert-danger");

        public CreateGame_PO(
            IWebDriver driver,
            ITestOutputHelper output)
            : base(driver, output)
        {
        }

        private WebDriverWait CreateWait()
        {
            var wait = new WebDriverWait(
                _driver, TimeSpan.FromSeconds(30));

            wait.IgnoreExceptionTypes(
                typeof(NoSuchElementException),
                typeof(StaleElementReferenceException),
                typeof(ElementClickInterceptedException),
                typeof(ElementNotInteractableException));

            return wait;
        }

        private void ClickWhenReady(By locator)
        {
            CreateWait().Until(driver =>
            {
                var element = driver.FindElement(locator);

                if (!element.Displayed || !element.Enabled)
                    return false;

                element.Click();

                return true;
            });
        }

        private void FillField(By locator, string value)
        {
            CreateWait().Until(driver =>
            {
                var element = driver.FindElement(locator);

                if (!element.Displayed || !element.Enabled)
                    return false;

                element.Clear();

                if (!string.IsNullOrEmpty(value))
                    element.SendKeys(value);

                element.SendKeys(Keys.Tab);

                return true;
            });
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
            string value = date.ToString(
                "yyyy-MM-ddTHH:mm",
                CultureInfo.InvariantCulture);

            CreateWait().Until(driver =>
            {
                var element = driver.FindElement(_gameDateBy);

                if (!element.Displayed || !element.Enabled)
                    return false;

                var js = (IJavaScriptExecutor)driver;

                js.ExecuteScript(
                    @"arguments[0].value = arguments[1];
                      arguments[0].dispatchEvent(
                          new Event('input', { bubbles: true }));
                      arguments[0].dispatchEvent(
                          new Event('change', { bubbles: true }));",
                    element, value);

                return true;
            });

            CreateWait().Until(driver =>
                driver.FindElement(_gameDateBy)
                    .GetDomProperty("value") == value);

            _output.WriteLine($"Game date: {value}");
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
            ClickWhenReady(_confirmGameBy);
        }

        public void ModifyTeams()
        {
            ClickWhenReady(_modifyTeamsBy);

            CreateWait().Until(driver =>
                driver.Url.Contains(
                    "/games/listteamsforgame",
                    StringComparison.OrdinalIgnoreCase));
        }

        public void ViewGameDetails()
        {
            ClickWhenReady(_viewGameDetailsBy);
        }

        public bool CheckGameCreatedSuccessfully()
        {
            return CreateWait().Until(driver =>
                driver.FindElements(_successMessageBy)
                    .Any(element =>
                        element.Displayed &&
                        element.Text.Contains(
                            "Game created successfully!")));
        }

        public bool CheckErrorMessage(string expectedError)
        {
            return CreateWait().Until(driver =>
                driver.FindElements(_errorMessageBy)
                    .Any(element =>
                        element.Displayed &&
                        element.Text.Contains(expectedError)));
        }

        public string GetErrorMessage()
        {
            return CreateWait().Until(driver =>
            {
                var element = driver.FindElements(
                    By.CssSelector(".alert-danger li"))
                    .FirstOrDefault(e =>
                        e.Displayed &&
                        !string.IsNullOrWhiteSpace(e.Text));

                return element?.Text.Trim();
            });
        }

        public bool CheckGameDetail(
    string label, string expectedValue)
        {
            var locator = By.XPath(
                $"//dt[normalize-space(.)='{label}']" +
                "/following-sibling::dd[1]");

            string actualValue = CreateWait().Until(driver =>
            {
                var element = driver.FindElement(locator);

                return element.Displayed &&
                    !string.IsNullOrWhiteSpace(element.Text)
                    ? element.Text.Trim()
                    : null;
            });

            _output.WriteLine($"Field: {label}");
            _output.WriteLine($"Expected: {expectedValue}");
            _output.WriteLine($"Actual: {actualValue}");

            if (label == "Date and Time")
            {
                string[] formats =
                {
            "d/M/yyyy H:mm",
            "d-M-yyyy H:mm",
            "d.M.yyyy H:mm",
            "d/M/yyyy H:mm:ss",
            "d-M-yyyy H:mm:ss",
            "d.M.yyyy H:mm:ss",
            "yyyy-MM-dd H:mm"
        };

                bool expectedParsed = DateTime.TryParseExact(
                    expectedValue,
                    formats,
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime expectedDate);

                bool actualParsed = DateTime.TryParseExact(
                    actualValue,
                    formats,
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime actualDate);

                return expectedParsed &&
                       actualParsed &&
                       expectedDate == actualDate;
            }

            return actualValue == expectedValue;
        }

        private static string Normalize(string value)
        {
            return string.Join(" ",
                value.Split(
                    (char[]?)null,
                    StringSplitOptions.RemoveEmptyEntries));
        }

        public bool CheckInvitedTeams(
            List<string[]> expectedTeams)
        {
            By tableBy = By.CssSelector(
                ".table-responsive table");

            return CreateWait().Until(driver =>
            {
                var table = driver.FindElement(tableBy);

                if (!table.Displayed)
                    return false;

                var actualRows = table
                    .FindElements(By.CssSelector("tbody tr"))
                    .Select(row => Normalize(row.Text))
                    .ToList();

                if (actualRows.Count != expectedTeams.Count)
                    return false;

                foreach (var expected in expectedTeams)
                {
                    string expectedText = Normalize(
                        string.Join(" ", expected));

                    int index = actualRows.FindIndex(row =>
                        row == expectedText ||
                        row.StartsWith(
                            expectedText + " ",
                            StringComparison.Ordinal));

                    if (index < 0)
                        return false;

                    actualRows.RemoveAt(index);
                }

                return actualRows.Count == 0;
            });
        }
    }
}
using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Xunit.Abstractions;

namespace AppForSEII.UIT.CreateGame
{
    public class ListTeamsForGame_PO : PageObject
    {
        private By _captainNameBy = By.Id("CaptainName");
        private By _sportNameBy = By.Id("SportName");
        private By _searchTeamsBy = By.Id("SearchTeams");
        private By _tableOfTeamsBy = By.Id("TableOfTeams");
        private By _selectedTeamsBy = By.Id("SelectedTeams");
        private By _confirmTeamsBy = By.Id("ConfirmTeams");

        public ListTeamsForGame_PO(
            IWebDriver driver,
            ITestOutputHelper output)
            : base(driver, output)
        {
        }

        public bool CheckDefaultSport(string expectedSport)
        {
            var wait = new WebDriverWait(
                _driver, TimeSpan.FromSeconds(30));

            wait.IgnoreExceptionTypes(
                typeof(NoSuchElementException),
                typeof(StaleElementReferenceException));
            _output.WriteLine("Current URL: " + _driver.Url);
            _output.WriteLine("Page title: " + _driver.Title);

            return wait.Until(driver =>
            {
                var sport = new SelectElement(
                    driver.FindElement(_sportNameBy));

                return sport.SelectedOption.Text.Trim()
                    == expectedSport;
            });
        }

        public void SearchTeams(string captainName, string sportName)
        {
            var wait = new WebDriverWait(
                _driver, TimeSpan.FromSeconds(30));

            wait.IgnoreExceptionTypes(
                typeof(NoSuchElementException),
                typeof(StaleElementReferenceException));

            _output.WriteLine("Current URL: " + _driver.Url);
            _output.WriteLine("Page title: " + _driver.Title);

            wait.Until(driver =>
            {
                var captain = driver.FindElement(_captainNameBy);

                if (!captain.Displayed || !captain.Enabled)
                    return false;

                captain.Clear();
                captain.SendKeys(captainName);

                return true;
            });

            wait.Until(driver =>
            {
                var sport = new SelectElement(
                    driver.FindElement(_sportNameBy));

                if (!sport.Options.Any(option =>
                    option.Text.Trim() == sportName))
                {
                    return false;
                }

                sport.SelectByText(sportName);
                return true;
            });

            wait.Until(driver =>
            {
                var button = driver.FindElement(_searchTeamsBy);

                if (!button.Displayed || !button.Enabled)
                    return false;

                button.Click();
                return true;
            });
        }

        public void SelectTeam(int teamId)
        {
            By selectButton = By.Id($"SelectTeam_{teamId}");

            WaitForBeingClickable(selectButton);
            _driver.FindElement(selectButton).Click();
        }

        public void RemoveTeam(int teamId)
        {
            By removeButton = By.Id($"RemoveTeam_{teamId}");

            WaitForBeingClickable(removeButton);
            _driver.FindElement(removeButton).Click();
        }

        public void RemoveSelectedTeam(int teamId)
        {
            By removeButton = By.Id($"RemoveSelectedTeam_{teamId}");

            WaitForBeingClickable(removeButton);
            _driver.FindElement(removeButton).Click();
        }

        public void ConfirmTeams()
        {
            WaitForBeingClickable(_confirmTeamsBy);
            _driver.FindElement(_confirmTeamsBy).Click();
        }

        public bool CheckListOfTeams(List<string[]> expectedTeams)
        {
            var wait = new WebDriverWait(
                _driver, TimeSpan.FromSeconds(30));

            wait.IgnoreExceptionTypes(
                typeof(NoSuchElementException),
                typeof(StaleElementReferenceException));

            wait.Until(driver =>
                driver.FindElements(
                    By.CssSelector("#TableOfTeams tbody tr"))
                    .Count == expectedTeams.Count);

            return CheckBodyTable(expectedTeams, _tableOfTeamsBy);
        }

        public bool CheckSelectedTeam(string teamName)
        {
            WaitForBeingVisible(_selectedTeamsBy);

            return _driver.FindElement(_selectedTeamsBy)
                .FindElements(By.TagName("li"))
                .Any(team => team.Text.StartsWith(teamName + " ("));
        }

        public bool CheckNumberOfSelectedTeams(int expectedNumber)
        {
            var wait = new WebDriverWait(
                _driver, TimeSpan.FromSeconds(10));

            return wait.Until(driver =>
                driver.FindElements(
                    By.CssSelector("#SelectedTeams li"))
                    .Count == expectedNumber);
        }

        public bool CheckConfirmButtonIsDisplayed()
        {
            return _driver.FindElements(_confirmTeamsBy)
                .Any(element => element.Displayed);
        }

        public bool CheckNoTeamsFound()
        {
            var wait = new WebDriverWait(
                _driver, TimeSpan.FromSeconds(30));

            return wait.Until(driver =>
                driver.FindElements(By.CssSelector(".alert-warning"))
                    .Any(element => element.Displayed &&
                        element.Text.Contains("No available teams found.")));
        }
    }
}
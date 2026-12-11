using System;
using System.Collections.Generic;
using System.Linq;
using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Xunit.Abstractions;

namespace AppForSEII.UIT.CreateGame
{
    public class ListTeamsForGame_PO : PageObject
    {
        private readonly By _captainNameBy = By.Id("CaptainName");
        private readonly By _sportNameBy = By.Id("SportName");
        private readonly By _searchTeamsBy = By.Id("SearchTeams");
        private readonly By _tableOfTeamsBy = By.Id("TableOfTeams");
        private readonly By _selectedTeamsBy = By.Id("SelectedTeams");
        private readonly By _confirmTeamsBy = By.Id("ConfirmTeams");

        public ListTeamsForGame_PO(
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

        public bool CheckDefaultSport(string expectedSport)
        {
            return CreateWait().Until(driver =>
            {
                var sport = new SelectElement(
                    driver.FindElement(_sportNameBy));

                return sport.SelectedOption.Text.Trim()
                    == expectedSport;
            });
        }

        public void SearchTeams(string captainName, string sportName)
        {
            CreateWait().Until(driver =>
            {
                var captain = driver.FindElement(_captainNameBy);

                if (!captain.Displayed || !captain.Enabled)
                    return false;

                captain.Clear();

                if (!string.IsNullOrEmpty(captainName))
                    captain.SendKeys(captainName);

                return true;
            });

            CreateWait().Until(driver =>
            {
                var sport = new SelectElement(
                    driver.FindElement(_sportNameBy));

                if (!sport.Options.Any(option =>
                    option.Text.Trim() == sportName))
                    return false;

                sport.SelectByText(sportName);

                return true;
            });

            ClickWhenReady(_searchTeamsBy);
        }

        public int GetTeamIdByName(string teamName)
        {
            string buttonId = CreateWait().Until(driver =>
            {
                var rows = driver.FindElements(
                    By.CssSelector("#TableOfTeams tbody tr"));

                foreach (var row in rows)
                {
                    bool matches = row.FindElements(By.TagName("td"))
                        .Any(cell => cell.Text.Trim() == teamName);

                    if (!matches)
                        continue;

                    var button = row.FindElements(
                        By.CssSelector("[id^='SelectTeam_']"))
                        .FirstOrDefault();

                    if (button != null)
                        return button.GetDomAttribute("id");
                }

                return null;
            });

            int teamId = int.Parse(
                buttonId.Substring("SelectTeam_".Length));

            _output.WriteLine(
                $"Team {teamName}: ID {teamId}");

            return teamId;
        }

        public void SelectTeam(int teamId)
        {
            ClickWhenReady(By.Id($"SelectTeam_{teamId}"));
        }

        public void RemoveTeam(int teamId)
        {
            ClickWhenReady(By.Id($"RemoveTeam_{teamId}"));
        }

        public void RemoveSelectedTeam(int teamId)
        {
            ClickWhenReady(By.Id($"RemoveSelectedTeam_{teamId}"));
        }

        public void ConfirmTeams()
        {
            ClickWhenReady(_confirmTeamsBy);

            CreateWait().Until(driver =>
                driver.Url.Contains(
                    "/games/creategame",
                    StringComparison.OrdinalIgnoreCase));
        }

        private static string Normalize(string value)
        {
            return string.Join(" ",
                value.Split(
                    (char[]?)null,
                    StringSplitOptions.RemoveEmptyEntries));
        }

        public bool CheckListOfTeams(List<string[]> expectedTeams)
        {
            return CreateWait().Until(driver =>
            {
                var table = driver.FindElement(_tableOfTeamsBy);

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

        public bool CheckSelectedTeam(string teamName)
        {
            return CreateWait().Until(driver =>
                driver.FindElement(_selectedTeamsBy)
                    .FindElements(By.TagName("li"))
                    .Any(team => team.Text.Trim()
                        .StartsWith(teamName + " (")));
        }

        public bool CheckNumberOfSelectedTeams(int expectedNumber)
        {
            return CreateWait().Until(driver =>
                driver.FindElements(
                    By.CssSelector("#SelectedTeams li"))
                    .Count == expectedNumber);
        }

        public bool CheckConfirmButtonIsDisplayed()
        {
            return CreateWait().Until(driver =>
                driver.FindElements(_confirmTeamsBy)
                    .Any(element =>
                        element.Displayed && element.Enabled));
        }

        public bool CheckNoTeamsFound()
        {
            return CreateWait().Until(driver =>
                driver.FindElements(By.CssSelector(".alert-warning"))
                    .Any(element =>
                        element.Displayed &&
                        element.Text.Contains(
                            "No available teams found.")));
        }
    }
}
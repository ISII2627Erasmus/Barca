using AppForSEII.UIT.Shared;
using OpenQA.Selenium.Support.UI;

namespace AppForSEII.UIT.RefereeGroups
{
    public class SelectRefereesForRefereeGroup_PO : PageObject
    {
        private readonly By _menuBy = By.Id("AddRefereeGroupToGame");
        private readonly By _sportBy = By.Id("sportName");
        private readonly By _yearsBy = By.Id("minYearsRefereeing");
        private readonly By _searchBy = By.Id("searchReferees");
        private readonly By _gamesBy = By.Id("TableOfGames");
        private readonly By _refereesBy = By.Id("TableOfReferees");
        private readonly By _noGamesBy = By.Id("refereeSearchError");
        private readonly By _noRefereesBy = By.Id("noAvailableReferees");
        private readonly By _nextBy = By.Id("nextReferees");

        public SelectRefereesForRefereeGroup_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output) { }

        public void OpenFromMenu()
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
            wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));
            wait.Until(d =>
            {
                d.FindElement(_menuBy).Click();
                return d.Url.Contains("refereegroups/listrefereesforrefereegroup");
            });
        }

        public void Search(string sport, string minimumYears)
        {
            WaitForBeingVisible(_sportBy);
            new WebDriverWait(_driver, TimeSpan.FromSeconds(30)).Until(d =>
                new SelectElement(d.FindElement(_sportBy)).Options.Any(option =>
                    option.Text == (string.IsNullOrEmpty(sport) ? "All sports" : sport)));
            new SelectElement(_driver.FindElement(_sportBy)).SelectByText(
                string.IsNullOrEmpty(sport) ? "All sports" : sport);
            var years = _driver.FindElement(_yearsBy);
            years.Clear();
            years.SendKeys(minimumYears);
            WaitForBeingClickable(_searchBy);
            _driver.FindElement(_searchBy).Click();
            new WebDriverWait(_driver, TimeSpan.FromSeconds(30)).Until(d =>
            {
                try
                {
                    return d.FindElement(_searchBy).Enabled;
                }
                catch (StaleElementReferenceException)
                {
                    return false;
                }
            });
            new WebDriverWait(_driver, TimeSpan.FromSeconds(30)).Until(d =>
            {
                try
                {
                    var games = d.FindElements(_gamesBy);
                    var gameText = games.Count > 0 ? games[0].Text : string.Empty;
                    return d.FindElements(_noGamesBy).Count > 0 ||
                        !string.IsNullOrEmpty(gameText) && (string.IsNullOrEmpty(sport) ||
                            gameText.Contains(sport));
                }
                catch (StaleElementReferenceException)
                {
                    return false;
                }
            });
        }

        public string RefereeResultsText() =>
            _driver.FindElement(_refereesBy).Text;

        public string RefereeCardText(string refereeId)
        {
            var refereeBy = By.Id($"referee_{refereeId}");
            WaitForBeingVisible(refereeBy);
            return _driver.FindElement(refereeBy).Text;
        }

        public IReadOnlyList<string> GameCards() =>
            _driver.FindElements(By.Id("TableOfGames"))
                .SelectMany(table => table.FindElements(By.XPath("./div")))
                .Select(card => card.Text)
                .ToList();

        public IReadOnlyList<string> RefereeCards() =>
            _driver.FindElements(By.Id("TableOfReferees"))
                .SelectMany(table => table.FindElements(By.XPath("./div")))
                .Select(card => card.Text)
                .ToList();

        public string NoGamesMessage()
        {
            WaitForBeingVisible(_noGamesBy);
            return _driver.FindElement(_noGamesBy).Text;
        }

        public string NoRefereesMessage()
        {
            WaitForBeingVisible(_noRefereesBy);
            return _driver.FindElement(_noRefereesBy).Text;
        }

        public void SelectGame(string gameName)
        {
            var gameTestId = new string(gameName.Where(char.IsLetterOrDigit).ToArray());
            var selectGameBy = By.Id($"selectGame_{gameTestId}");
            WaitForBeingClickable(selectGameBy);
            _driver.FindElement(selectGameBy).Click();
        }

        public void AddReferee(string refereeId)
        {
            var addButtonBy = By.Id($"refereeToGroup_{refereeId}");
            var addButton = _driver.FindElement(addButtonBy);
            ((IJavaScriptExecutor)_driver).ExecuteScript(
                "arguments[0].scrollIntoView({ block: 'center' });", addButton);
            WaitForBeingClickable(addButtonBy);
            _driver.FindElement(addButtonBy).Click();
            WaitForBeingVisible(By.Id($"refereeAdded_{refereeId}"));
        }

        public bool NextIsEnabled() => _driver.FindElement(_nextBy).Enabled;

        public void WaitForGameCard(string gameName)
        {
            var gameTestId = new string(gameName.Where(char.IsLetterOrDigit).ToArray());
            WaitForBeingVisible(By.Id($"selectGame_{gameTestId}"));
        }

        public bool RefereeIsSelected(string refereeId) =>
            _driver.FindElements(By.Id($"removeReferee_{refereeId}")).Count == 1;

        public string SelectedRefereeName(string refereeId) =>
            _driver.FindElement(By.Id($"removeReferee_{refereeId}")).GetAttribute("aria-label")!;

        public void RemoveReferee(string refereeId)
        {
            var removeButtonBy = By.Id($"removeReferee_{refereeId}");
            WaitForBeingClickable(removeButtonBy);
            _driver.FindElement(removeButtonBy).Click();
        }

        public void Next()
        {
            WaitForBeingClickable(_nextBy);
            _driver.FindElement(_nextBy).Click();
            new WebDriverWait(_driver, TimeSpan.FromSeconds(30))
                .Until(d => d.Url.Contains("refereegroups/createrefereegroup"));
        }
    }
}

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
        private readonly By _gamesBy = By.CssSelector("#TableOfGames .card");
        private readonly By _refereesBy = By.CssSelector("#TableOfReferees .card");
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
            _driver.FindElement(_searchBy).Click();
            new WebDriverWait(_driver, TimeSpan.FromSeconds(30)).Until(d =>
            {
                try
                {
                    var cards = d.FindElements(_gamesBy).Select(card => card.Text).ToList();
                    return d.FindElements(_noGamesBy).Count > 0 ||
                        cards.Count > 0 && (string.IsNullOrEmpty(sport) ||
                            cards.All(card => card.Contains(sport)));
                }
                catch (StaleElementReferenceException)
                {
                    return false;
                }
            });
        }

        public IReadOnlyList<string> GameCards() =>
            _driver.FindElements(_gamesBy).Select(card => card.Text).ToList();

        public IReadOnlyList<string> RefereeCards() =>
            _driver.FindElements(_refereesBy).Select(card => card.Text).ToList();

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
            var card = _driver.FindElements(_gamesBy)
                .First(item => item.Text.Contains(gameName));
            card.FindElement(By.CssSelector("button[id^='selectGame_']")).Click();
        }

        public void AddReferee(string fullName)
        {
            var card = _driver.FindElements(_refereesBy)
                .First(item => item.Text.Contains(fullName));
            var addButton = card.FindElement(By.CssSelector("button[id^='refereeToGroup_']"));
            var refereeId = addButton.GetAttribute("id")!.Replace("refereeToGroup_", "");
            addButton.Click();
            WaitForBeingVisible(By.Id($"refereeAdded_{refereeId}"));
        }

        public bool NextIsEnabled() => _driver.FindElement(_nextBy).Enabled;

        public IReadOnlyList<string> SelectedRefereeNames() =>
            _driver.FindElements(By.CssSelector("button[id^='removeReferee_']"))
                .Select(button => button.GetAttribute("aria-label")!.Replace("Remove ", ""))
                .ToList();

        public void RemoveReferee(string fullName)
        {
            _driver.FindElement(By.CssSelector("button[aria-label='Remove " + fullName + "']")).Click();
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

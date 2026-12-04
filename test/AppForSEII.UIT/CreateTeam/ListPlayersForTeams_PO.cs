namespace AppForSEII.UIT.CreateTeam
{
    public class ListPlayersForTeams_PO : PageObject
    {
        private By _createTeamMenuBy = By.Id("CreateTeam");
        private By _sportAllBy = By.Id("sport_All");
        private By _sportFootballBy = By.Id("sport_Football");
        private By _sportBasketballBy = By.Id("sport_Basketball");
        private By _sportFutsalBy = By.Id("sport_Futsal");
        private By _skillBy = By.Id("skill");
        private By _minAgeBy = By.Id("minAge");
        private By _maxAgeBy = By.Id("maxAge");
        private By _searchPlayersBy = By.Id("searchPlayers");
        private By _playerCardsBy = By.ClassName("playerCard");
        private By _noPlayersBy = By.Id("noPlayers");
        private By _confirmTeamBy = By.Id("confirmTeam");

        private IWebElement _skill() => _driver.FindElement(_skillBy);
        private IWebElement _minAge() => _driver.FindElement(_minAgeBy);
        private IWebElement _maxAge() => _driver.FindElement(_maxAgeBy);
        private IWebElement _searchPlayersButton() => _driver.FindElement(_searchPlayersBy);
        private IWebElement _confirmTeamButton() => _driver.FindElement(_confirmTeamBy);

        public ListPlayersForTeams_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
            
        }

        public void OpenFromMenu()
        {
            // after the login Blazor re-renders the menu, so the link can become stale:
            // we retry the click until the page is opened
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
            wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));
            wait.Until(d =>
            {
                d.FindElement(_createTeamMenuBy).Click();
                return d.Url.Contains("teams/listplayersforteams");
            });
        }


        public void SelectSport(string sport)
        {
            By sportBy;
            switch (sport)
            {
                case "Football": sportBy = _sportFootballBy; break;
                case "Basketball": sportBy = _sportBasketballBy; break;
                case "Futsal": sportBy = _sportFutsalBy; break;
                default: sportBy = _sportAllBy; break;   // "" or "All"
            }
            WaitForBeingClickable(sportBy);
            _driver.FindElement(sportBy).Click();
        }

        public void FilterPlayers(string sport, string skill, string minAge, string maxAge)
        {
            SelectSport(sport);

            WaitForBeingVisible(_skillBy);
            _skill().SendKeys(skill);
            _minAge().SendKeys(minAge);
            _maxAge().SendKeys(maxAge);

            WaitForBeingClickable(_searchPlayersBy);
            _searchPlayersButton().Click();
            //we wait for 2 seconds (2000 milliseconds) till the table is reloaded as we have to wait for the API service to be called
            System.Threading.Thread.Sleep(2000);
        }

        public void SelectPlayers(List<string> userIds)
        {
            foreach (var userId in userIds)
            {
                WaitForBeingClickable(By.Id($"playerToInvite_{userId}"));
                _driver.FindElement(By.Id($"playerToInvite_{userId}")).Click();
            }
        }

        public void ConfirmTeam()
        {
            WaitForBeingClickable(_confirmTeamBy);
            _confirmTeamButton().Click();
        }

        // each expected player is a row with the data in the order it is shown in the card:
        // name and surname, age
        public bool CheckListOfPlayers(List<string[]> expectedPlayers)
        {
            WaitForBeingVisible(_playerCardsBy);
            var cards = _driver.FindElements(_playerCardsBy).Select(c => c.Text).ToList();

            if (cards.Count != expectedPlayers.Count)
            {
                _output.WriteLine($"Error: \n Expected number of players:{expectedPlayers.Count} \n Actual number of players:{cards.Count}");
                return false;
            }

            bool result = true;
            foreach (var player in expectedPlayers)
            {
                // first line of the card: name and surname, second line: Age xx
                bool shown = cards.Any(card =>
                {
                    var lines = card.Split('\n').Select(l => l.Trim()).ToList();
                    return lines[0] == player[0] && lines[1] == $"Age {player[1]}";
                });
                if (!shown)
                {
                    _output.WriteLine($"Error: \n \t expected player not shown: {player[0]}, age {player[1]}");
                    result = false;
                }
            }
            return result;
        }

        public bool CheckMessageErrorNoPlayers(string expectedError)
        {
            WaitForBeingVisible(_noPlayersBy);
            return _driver.FindElement(_noPlayersBy).Text.Contains(expectedError);
        }
    }
}
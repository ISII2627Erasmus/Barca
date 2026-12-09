namespace AppForSEII.UIT.CreateTeam
{
    public class DetailTeams_PO : PageObject
    {
        private By _teamNameBy = By.Id("TeamName");
        private By _sportNameBy = By.Id("SportName");
        private By _ageRangeBy = By.Id("AgeRange");
        private By _captainBy = By.Id("Captain");
        private By _invitationsTableBy = By.Id("InvitationsTable");
        private By _errorTeamBy = By.Id("errorTeam");

        private IWebElement _teamName() => _driver.FindElement(_teamNameBy);
        private IWebElement _sportName() => _driver.FindElement(_sportNameBy);
        private IWebElement _ageRange() => _driver.FindElement(_ageRangeBy);
        private IWebElement _captain() => _driver.FindElement(_captainBy);

        public DetailTeams_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {

        }

        public void OpenTeamDetail(string teamId)
        {
            // the login has to be finished before opening the page
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
            wait.Until(d => !d.Url.Contains("Account/Login"));
            var baseUri = new Uri(_driver.Url);
            _driver.Navigate().GoToUrl(new Uri(baseUri, $"teams/detailteam?TeamId={teamId}"));
            //we wait for 2 seconds (2000 milliseconds) till Blazor renders the page again with the data of the API
            System.Threading.Thread.Sleep(2000);
        }

        public bool CheckTeamName(string expectedTeamName)
        {
            WaitForBeingVisible(_teamNameBy);
            return _teamName().Text == expectedTeamName;
        }

        public bool CheckSportName(string expectedSportName)
        {
            WaitForBeingVisible(_sportNameBy);
            return _sportName().Text == expectedSportName;
        }

        public bool CheckAgeRange(string expectedAgeRange)
        {
            WaitForBeingVisible(_ageRangeBy);
            return _ageRange().Text == expectedAgeRange;
        }

        public bool CheckCaptain(string expectedCaptain)
        {
            WaitForBeingVisible(_captainBy);
            return _captain().Text == expectedCaptain;
        }

        // each expected invitation is a row with the data in the order it is shown in the table:
        // name and surname, age, invitation message
        public bool CheckListOfInvitations(List<string[]> expectedInvitations)
        {
            return CheckBodyTable(expectedInvitations, _invitationsTableBy);
        }

        public bool CheckMessageErrorTeam(string expectedError)
        {
            WaitForBeingVisible(_errorTeamBy);
            return _driver.FindElement(_errorTeamBy).Text.Contains(expectedError);
        }
    }
}
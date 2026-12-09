namespace AppForSEII.UIT.CreateTeam
{
    public class CreateTeam_PO : PageObject
    {
        private By _teamNameBy = By.Id("teamName");
        private By _sportNameBy = By.Id("sportName");
        private By _maxMembersBy = By.Id("maxMembers");
        private By _minAgeBy = By.Id("minAge");
        private By _maxAgeBy = By.Id("maxAge");
        private By _descriptionBy = By.Id("description");
        private By _createTeamBy = By.Id("createTeam");
        private By _validationErrorBy = By.Id("ValidationError");
        private By _errorsCreatingTeamBy = By.Id("errorsCreatingTeam");

        private IWebElement _teamName() => _driver.FindElement(_teamNameBy);
        private IWebElement _sportName() => _driver.FindElement(_sportNameBy);
        private IWebElement _maxMembers() => _driver.FindElement(_maxMembersBy);
        private IWebElement _minAge() => _driver.FindElement(_minAgeBy);
        private IWebElement _maxAge() => _driver.FindElement(_maxAgeBy);
        private IWebElement _description() => _driver.FindElement(_descriptionBy);
        private IWebElement _createTeamButton() => _driver.FindElement(_createTeamBy);

        public CreateTeam_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {

        }

        // the data is filled in the order it is shown in the form
        public void FillInTeamInfo(string name, string sport, string maxMembers, string minAge, string maxAge, string description)
        {
            WaitForBeingVisible(_teamNameBy);
            _teamName().SendKeys(name);

            if (sport != "")
            {
                // the sports are loaded from the API, so we wait till the option is in the list
                var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
                wait.Until(d => new SelectElement(_sportName()).Options.Any(o => o.Text == sport));
                new SelectElement(_sportName()).SelectByText(sport);
            }

            _maxMembers().Clear();
            _maxMembers().SendKeys(maxMembers);
            _minAge().Clear();
            _minAge().SendKeys(minAge);
            _maxAge().Clear();
            _maxAge().SendKeys(maxAge);
            _description().SendKeys(description);
        }

        public void FillInInvitationMessages(List<string> userIds, string message)
        {
            foreach (var userId in userIds)
            {
                WaitForBeingVisible(By.Id($"message_{userId}"));
                _driver.FindElement(By.Id($"message_{userId}")).SendKeys(message);
            }
        }

        public void PressCreateTeam()
        {
            WaitForBeingClickable(_createTeamBy);
            // the button is at the bottom of the page and sometimes another element is over it,
            // so we scroll to it and click it with javascript
            var js = (IJavaScriptExecutor)_driver;
            js.ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", _createTeamButton());
            js.ExecuteScript("arguments[0].click();", _createTeamButton());
        }

        // errors shown by the form before calling the API
        public bool CheckValidationError(string expectedError)
        {
            WaitForBeingVisible(_validationErrorBy);
            return _driver.FindElement(_validationErrorBy).Text.Contains(expectedError);
        }

        // errors returned by the API after confirming the dialog
        public bool CheckErrorsCreatingTeam(string expectedError)
        {
            WaitForBeingVisible(_errorsCreatingTeamBy);
            return _driver.FindElement(_errorsCreatingTeamBy).Text.Contains(expectedError);
        }
    }
}
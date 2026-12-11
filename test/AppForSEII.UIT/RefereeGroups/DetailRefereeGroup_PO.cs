using AppForSEII.UIT.Shared;
using OpenQA.Selenium.Support.UI;

namespace AppForSEII.UIT.RefereeGroups
{
    public class DetailRefereeGroup_PO : PageObject
    {
        private readonly By _groupNameBy = By.Id("RefereeGroupName");
        private readonly By _gameNameBy = By.Id("GameName");
        private readonly By _sportNameBy = By.Id("SportName");
        private readonly By _gamePlaceBy = By.Id("GamePlace");
        private readonly By _assignmentsBy = By.Id("RefereeAssignments");

        public DetailRefereeGroup_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output) { }

        public void OpenRefereeGroup(string id)
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
            wait.Until(d => !d.Url.Contains("Account/Login"));
            var baseUri = new Uri(_driver.Url);
            _driver.Navigate().GoToUrl(
                new Uri(baseUri, $"refereegroups/detailrefereegroup?RefereeGroupID={id}"));
        }

        public bool CheckRefereeGroup(string name, string game, string sport, string place)
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
            wait.Until(d => d.Url.Contains("refereegroups/detailrefereegroup"));
            wait.Until(d =>
            {
                try
                {
                    return d.FindElement(_groupNameBy).Displayed;
                }
                catch (NoSuchElementException)
                {
                    return false;
                }
                catch (StaleElementReferenceException)
                {
                    return false;
                }
            });
            return _driver.FindElement(_groupNameBy).Text == name &&
                _driver.FindElement(_gameNameBy).Text == game &&
                _driver.FindElement(_sportNameBy).Text == sport &&
                _driver.FindElement(_gamePlaceBy).Text == place;
        }

        public bool CheckAssignments(List<string[]> expectedAssignments)
        {
            return CheckBodyTable(expectedAssignments, _assignmentsBy);
        }
    }
}

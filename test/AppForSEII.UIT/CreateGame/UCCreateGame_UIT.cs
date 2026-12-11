
using AppForSEII.UIT.Shared;
using Xunit.Abstractions;

namespace AppForSEII.UIT.CreateGame
{
    public class UCCreateGame_UIT : UC_UIT
    {
        public UCCreateGame_UIT(ITestOutputHelper output)
            : base(output)
        {
        }


        private void LoginAndWait(string email, string password)
        {
            Perform_login(email, password);

            var wait = new OpenQA.Selenium.Support.UI.WebDriverWait(
                _driver, TimeSpan.FromSeconds(30));

            wait.Until(driver =>
                !driver.Url.Contains(
                    "/Account/Login",
                    StringComparison.OrdinalIgnoreCase));

            _output.WriteLine("URL after login: " + _driver.Url);
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CheckTeamSelectionInteractions()
        {
            LoginAndWait("ana@alu.uclm.es", "OtherPass12$");



            _driver.Navigate().GoToUrl(
                _URI + "games/listteamsforgame");

            var page = new ListTeamsForGame_PO(
                _driver, _output);

            page.SearchTeams("", "Basketball");

            page.SelectTeam(2);

            Assert.True(page.CheckNumberOfSelectedTeams(1));
            Assert.True(page.CheckSelectedTeam("Eagles"));

            page.RemoveTeam(2);

            Assert.True(page.CheckNumberOfSelectedTeams(0));

            page.SelectTeam(2);

            Assert.True(page.CheckNumberOfSelectedTeams(1));
            Assert.True(page.CheckConfirmButtonIsDisplayed());

            page.ConfirmTeams();

            var wait = new OpenQA.Selenium.Support.UI.WebDriverWait(
                _driver, TimeSpan.FromSeconds(10));

            Assert.True(wait.Until(driver =>
                driver.Url.Contains("/games/creategame")));
        }


        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CheckSearchTeamsByCaptainAndSport()
        {
            LoginAndWait("ana@alu.uclm.es", "OtherPass12$");

            _driver.Navigate().GoToUrl(
                _URI + "games/listteamsforgame");

            var page = new ListTeamsForGame_PO(
                _driver, _output);

            page.SearchTeams("Ana", "Basketball");

            var expectedTeams = new List<string[]>
    {
        new string[]
        {
            "Eagles",
            "Ana Horvat",
            "2",
            "20",
            "30",
            "Basketball"
        }
    };

            Assert.True(page.CheckListOfTeams(expectedTeams));



        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CheckSearchWithNoMatchingTeams()
        {
            LoginAndWait("ana@alu.uclm.es", "OtherPass12$");

            _driver.Navigate().GoToUrl(
                _URI + "games/listteamsforgame");

            var page = new ListTeamsForGame_PO(
                _driver, _output);

            page.SearchTeams("NonExistingCaptain", "Basketball");

            Assert.True(page.CheckNoTeamsFound());
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CheckMultipleTeamSelection()
        {
            LoginAndWait("ana@alu.uclm.es", "OtherPass12$");

            _driver.Navigate().GoToUrl(
                _URI + "games/listteamsforgame");

            var page = new ListTeamsForGame_PO(
                _driver, _output);

            page.SearchTeams("", "Basketball");

            page.SelectTeam(5);
            page.SelectTeam(2);

            Assert.True(page.CheckNumberOfSelectedTeams(2));
            Assert.True(page.CheckSelectedTeam("Bulls"));
            Assert.True(page.CheckSelectedTeam("Eagles"));

            page.RemoveSelectedTeam(5);

            Assert.True(page.CheckNumberOfSelectedTeams(1));
            Assert.True(page.CheckSelectedTeam("Eagles"));
            Assert.True(page.CheckConfirmButtonIsDisplayed());

            page.ConfirmTeams();

            var wait = new OpenQA.Selenium.Support.UI.WebDriverWait(
                _driver, TimeSpan.FromSeconds(10));

            Assert.True(wait.Until(driver =>
                driver.Url.Contains("/games/creategame")));
        }


        private CreateGame_PO OpenCreateGamePage()
        {
            LoginAndWait("ana@alu.uclm.es", "OtherPass12$");

            _driver.Navigate().GoToUrl(
                _URI + "games/listteamsforgame");

            var wait = new OpenQA.Selenium.Support.UI.WebDriverWait(
                _driver, TimeSpan.FromSeconds(30));

            wait.IgnoreExceptionTypes(
typeof(OpenQA.Selenium.NoSuchElementException),
typeof(OpenQA.Selenium.StaleElementReferenceException));

            wait.Until(driver =>
                driver.Url.Contains("/games/listteamsforgame"));

            wait.Until(driver =>
                driver.FindElements(
                    OpenQA.Selenium.By.Id("CaptainName"))
                    .Any(element => element.Displayed));

            var teamsPage = new ListTeamsForGame_PO(
                _driver, _output);

            teamsPage.SearchTeams("", "Basketball");

            teamsPage.SelectTeam(2);
            teamsPage.SelectTeam(5);

            Assert.True(
                teamsPage.CheckNumberOfSelectedTeams(2));

            teamsPage.ConfirmTeams();

            wait.Until(driver =>
                driver.Url.Contains("/games/creategame"));

            return new CreateGame_PO(_driver, _output);
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CheckCreateGameSuccessfully()
        {
            var page = OpenCreateGamePage();

            string gameName = "Basketball Game " +
                Guid.NewGuid().ToString("N").Substring(0, 8);

            DateTime gameDate = DateTime.Now.AddDays(1);

            string place = "University Sports Hall";
            string description = "Friendly basketball game";

            page.FillGameInformation(
                gameName,
                gameDate,
                place,
                description);

            page.FillInvitationMessage(
                2, "You are invited to our basketball game.");

            page.FillInvitationMessage(
                5, "Please join our friendly basketball game.");

            page.ConfirmGame();

            Assert.True(page.CheckGameCreatedSuccessfully());

            Assert.True(page.CheckGameDetail(
                "Game Name", gameName));

            Assert.True(page.CheckGameDetail(
                "Sport", "Basketball"));

            Assert.True(page.CheckGameDetail(
                "Date and Time",
                gameDate.ToString("dd/MM/yyyy HH:mm")));

            Assert.True(page.CheckGameDetail(
                "Place", place));

            Assert.True(page.CheckGameDetail(
                "Description", description));

            var expectedTeams = new List<string[]>
{
    new string[]
    {
        "Eagles",
        "Ana Horvat",
        "2",
        "20",
        "30",
        "Basketball",
        "You are invited to our basketball game."
    },
    new string[]
    {
        "Bulls",
        "Peter Jackson",
        "2",
        "20",
        "35",
        "Basketball",
        "Please join our friendly basketball game."
    }
};

            Assert.True(page.CheckInvitedTeams(expectedTeams));
        }


        [Theory]
        [Trait("LevelTesting", "Funcional Testing")]
        [InlineData("", 7, "University Sports Hall",
            "You are invited to our game.",
            "Game name is required.")]
        [InlineData("Basketball Game", -1, "University Sports Hall",
            "You are invited to our game.",
            "Game date must be in the future.")]
        [InlineData("Basketball Game", 7, "Hall",
            "You are invited to our game.",
            "Game place must contain at least 6 characters.")]
        [InlineData("Basketball Game", 7, "University Sports Hall",
            "Join us",
            "Invitation message for Eagles must contain at least 11 characters.")]
        [InlineData("Basketball Game", 7, "University Sports Hall",
            "",
            "Invitation message for Eagles must contain at least 11 characters.")]
        public void CheckInvalidGameInformation(
            string name,
            int days,
            string place,
            string message,
            string expectedError)
        {
            var page = OpenCreateGamePage();

            page.FillGameInformation(
                name,
                DateTime.Now.AddDays(days),
                place,
                "Friendly basketball game");

            page.FillInvitationMessage(2, message);

            page.FillInvitationMessage(
                5, "Please join our friendly basketball game.");

            page.ConfirmGame();

            Assert.Equal(expectedError, page.GetErrorMessage());
        }


        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CheckDuplicateGameName()
        {
            var page = OpenCreateGamePage();

            string gameName = "Duplicate Game " +
                Guid.NewGuid().ToString("N").Substring(0, 8);

            DateTime date = DateTime.Now.AddDays(7);

            page.FillGameInformation(
                gameName, date,
                "University Sports Hall",
                "Friendly game");

            page.FillInvitationMessage(2,
                "You are invited to our game.");

            page.FillInvitationMessage(5,
                "Please join our friendly game.");

            page.ConfirmGame();

            Assert.True(page.CheckGameCreatedSuccessfully());

            _driver.Navigate().GoToUrl(
                _URI + "games/listteamsforgame");

            var teamsPage = new ListTeamsForGame_PO(
                _driver, _output);

            teamsPage.SearchTeams("", "Basketball");
            teamsPage.SelectTeam(2);
            teamsPage.SelectTeam(5);
            teamsPage.ConfirmTeams();

            page.FillGameInformation(
                gameName, date,
                "University Sports Hall",
                "Duplicate game");

            page.FillInvitationMessage(2,
                "You are invited to our game.");

            page.FillInvitationMessage(5,
                "Please join our friendly game.");

            page.ConfirmGame();

            Assert.Equal(
    "A game with this name already exists. Please choose another name.",
    page.GetErrorMessage());
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CheckInsufficientTeams()
        {
            LoginAndWait("ana@alu.uclm.es", "OtherPass12$");

            _driver.Navigate().GoToUrl(
                _URI + "games/listteamsforgame");

            var teamsPage = new ListTeamsForGame_PO(
                _driver, _output);

            teamsPage.SearchTeams("", "Basketball");
            teamsPage.SelectTeam(2);
            teamsPage.ConfirmTeams();

            var page = new CreateGame_PO(_driver, _output);

            page.FillGameInformationWithDefaultDate(
    "Insufficient Teams " +
    Guid.NewGuid().ToString("N").Substring(0, 8),
    "University Sports Hall",
    "Friendly game");

            page.FillInvitationMessage(2,
                "You are invited to our game.");

            page.ConfirmGame();

            Assert.True(page.CheckErrorMessage(
                "Please check the game information or select additional teams using Modify Teams."));

            page.ModifyTeams();

            var wait = new OpenQA.Selenium.Support.UI.WebDriverWait(
                _driver, TimeSpan.FromSeconds(30));

            Assert.True(wait.Until(driver =>
                driver.Url.Contains("/games/listteamsforgame")));
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CheckGameWithoutDescription()
        {
            var page = OpenCreateGamePage();

            string gameName = "Optional Description " +
                Guid.NewGuid().ToString("N").Substring(0, 8);

            page.FillGameInformation(
                gameName,
                DateTime.Now.AddDays(7),
                "University Sports Hall",
                "");

            page.FillInvitationMessage(2,
                "You are invited to our game.");

            page.FillInvitationMessage(5,
                "Please join our friendly game.");

            page.ConfirmGame();

            Assert.True(page.CheckGameCreatedSuccessfully());

            Assert.True(page.CheckGameDetail(
                "Game Name", gameName));

            Assert.True(page.CheckGameDetail(
                "Description", "No description"));
        }


        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CheckSearchTeamsBySport()
        {
            LoginAndWait("ana@alu.uclm.es", "OtherPass12$");

            _driver.Navigate().GoToUrl(
                _URI + "games/listteamsforgame");

            var page = new ListTeamsForGame_PO(
                _driver, _output);

            page.SearchTeams("", "Basketball");

            var expectedTeams = new List<string[]>
{
    new string[]
    {
        "Bulls", "Peter Jackson",
        "2", "20", "35", "Basketball"
    },
    new string[]
    {
        "Eagles", "Ana Horvat",
        "2", "20", "30", "Basketball"
    },
    new string[]
    {
        "Tigers", "Peter Jackson",
        "2", "18", "35", "Basketball"
    }
};

            Assert.True(page.CheckListOfTeams(expectedTeams));
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CheckSearchTeamsByCaptain()
        {
            LoginAndWait("ana@alu.uclm.es", "OtherPass12$");

            _driver.Navigate().GoToUrl(
                _URI + "games/listteamsforgame");

            var page = new ListTeamsForGame_PO(
                _driver, _output);

            Assert.True(page.CheckDefaultSport("Basketball"));
            page.SearchTeams("Ana", "All sports");

            var expectedTeams = new List<string[]>
    {
        new string[]
        {
            "Eagles", "Ana Horvat",
            "2", "20", "30", "Basketball"
        }
    };

            Assert.True(page.CheckListOfTeams(expectedTeams));
        }


        [Fact(Skip = "First execute dbo.Teams.UITest.sql and after testing execute dbo.Teams.UITestCleanup.sql")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CheckNoAvailableTeams()
        {
            LoginAndWait("ana@alu.uclm.es", "OtherPass12$");

            _driver.Navigate().GoToUrl(
                _URI + "games/listteamsforgame");

            var page = new ListTeamsForGame_PO(
                _driver, _output);

            Assert.True(page.CheckNoTeamsFound());
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]

        public void CheckUserWithoutPermission()
        {
            LoginAndWait("mia@alu.uclm.es", "OtherPass12$");

            _driver.Navigate().GoToUrl(
                _URI + "games/listteamsforgame");

            var teamsPage = new ListTeamsForGame_PO(
                _driver, _output);

            teamsPage.SearchTeams("", "Basketball");
            teamsPage.SelectTeam(2);
            teamsPage.SelectTeam(5);
            teamsPage.ConfirmTeams();

            var page = new CreateGame_PO(_driver, _output);

            page.FillGameInformationWithDefaultDate(
                "Permission Test " +
                Guid.NewGuid().ToString("N").Substring(0, 8),
                "University Sports Hall",
                "Permission validation test");

            page.FillInvitationMessage(2,
                "You are invited to our game.");

            page.FillInvitationMessage(5,
                "Please join our friendly game.");

            page.ConfirmGame();

            Assert.Equal(
    "You do not have permission to create this game. You must be the captain of at least one selected team.",
    page.GetErrorMessage());

        }
    }

}
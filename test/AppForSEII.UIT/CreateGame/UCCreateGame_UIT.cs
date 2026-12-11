using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Xunit;
using Xunit.Abstractions;

namespace AppForSEII.UIT.CreateGame
{
    public class UCCreateGame_UIT : UC_UIT
    {
        private const string AnaEmail = "ana@alu.uclm.es";
        private const string MiaEmail = "mia@alu.uclm.es";
        private const string Password = "OtherPass12$";

        private const string Eagles = "Eagles";
        private const string Bulls = "Bulls";
        private const string Basketball = "Basketball";

        private int _eaglesId;
        private int _bullsId;

        public UCCreateGame_UIT(ITestOutputHelper output)
            : base(output)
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

        private void LoginAndWait(
            string email, string password)
        {
            _driver.Navigate().GoToUrl(
                _URI + "Account/Login");

            CreateWait().Until(driver =>
            {
                var element = driver.FindElement(
                    By.Name("Input.Email"));

                if (!element.Displayed || !element.Enabled)
                    return false;

                element.Clear();
                element.SendKeys(email);

                return true;
            });

            CreateWait().Until(driver =>
            {
                var element = driver.FindElement(
                    By.Name("Input.Password"));

                if (!element.Displayed || !element.Enabled)
                    return false;

                element.Clear();
                element.SendKeys(password);

                return true;
            });

            CreateWait().Until(driver =>
            {
                var button = driver.FindElement(
                    By.XPath(
                        "//input[@name='Input.Password']" +
                        "/ancestor::form[1]//button[@type='submit']"));

                if (!button.Displayed || !button.Enabled)
                    return false;

                button.Click();

                return true;
            });

            CreateWait().Until(driver =>
                !driver.Url.Contains(
                    "/Account/Login",
                    StringComparison.OrdinalIgnoreCase));

            _output.WriteLine(
                "URL after login: " + _driver.Url);
        }

        private ListTeamsForGame_PO OpenTeamsPage()
        {
            _driver.Navigate().GoToUrl(
                _URI + "games/listteamsforgame");

            CreateWait().Until(driver =>
                driver.Url.Contains(
                    "/games/listteamsforgame",
                    StringComparison.OrdinalIgnoreCase));

            CreateWait().Until(driver =>
                driver.FindElements(By.Id("CaptainName"))
                    .Any(element =>
                        element.Displayed && element.Enabled));

            return new ListTeamsForGame_PO(
                _driver, _output);
        }

        private ListTeamsForGame_PO OpenTeamsPageAs(
            string email = AnaEmail)
        {
            LoginAndWait(email, Password);

            return OpenTeamsPage();
        }

        private void SelectBasketballTeams(
            ListTeamsForGame_PO page)
        {
            page.SearchTeams("", Basketball);

            _eaglesId = page.GetTeamIdByName(Eagles);
            _bullsId = page.GetTeamIdByName(Bulls);

            Assert.NotEqual(_eaglesId, _bullsId);

            page.SelectTeam(_eaglesId);

            Assert.True(
                page.CheckNumberOfSelectedTeams(1));

            Assert.True(
                page.CheckSelectedTeam(Eagles));

            page.SelectTeam(_bullsId);

            Assert.True(
                page.CheckNumberOfSelectedTeams(2));

            Assert.True(
                page.CheckSelectedTeam(Bulls));

            page.ConfirmTeams();
        }

        private CreateGame_PO OpenCreateGamePage(
            string email = AnaEmail)
        {
            var teamsPage = OpenTeamsPageAs(email);

            SelectBasketballTeams(teamsPage);

            return new CreateGame_PO(
                _driver, _output);
        }

        private static string UniqueName(string prefix)
        {
            return prefix + " " +
                Guid.NewGuid().ToString("N").Substring(0, 8);
        }

        private static DateTime FutureDate(int days = 7)
        {
            return DateTime.Today.AddDays(days).AddHours(16);
        }

        private static List<string[]> ExpectedEagles()
        {
            return new List<string[]>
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
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CheckTeamSelectionInteractions()
        {
            var page = OpenTeamsPageAs();

            page.SearchTeams("", Basketball);

            int eaglesId = page.GetTeamIdByName(Eagles);

            page.SelectTeam(eaglesId);

            Assert.True(
                page.CheckNumberOfSelectedTeams(1));

            Assert.True(
                page.CheckSelectedTeam(Eagles));

            page.RemoveTeam(eaglesId);

            Assert.True(
                page.CheckNumberOfSelectedTeams(0));

            page.SelectTeam(eaglesId);

            Assert.True(
                page.CheckNumberOfSelectedTeams(1));

            Assert.True(
                page.CheckConfirmButtonIsDisplayed());

            page.ConfirmTeams();

            Assert.True(_driver.Url.Contains(
                "/games/creategame",
                StringComparison.OrdinalIgnoreCase));
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CheckSearchTeamsByCaptainAndSport()
        {
            var page = OpenTeamsPageAs();

            page.SearchTeams("Ana", Basketball);

            Assert.True(
                page.CheckListOfTeams(ExpectedEagles()));
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CheckSearchWithNoMatchingTeams()
        {
            var page = OpenTeamsPageAs();

            page.SearchTeams(
                "NonExistingCaptain", Basketball);

            Assert.True(page.CheckNoTeamsFound());
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CheckMultipleTeamSelection()
        {
            var page = OpenTeamsPageAs();

            page.SearchTeams("", Basketball);

            int bullsId = page.GetTeamIdByName(Bulls);
            int eaglesId = page.GetTeamIdByName(Eagles);

            page.SelectTeam(bullsId);

            Assert.True(
                page.CheckNumberOfSelectedTeams(1));

            page.SelectTeam(eaglesId);

            Assert.True(
                page.CheckNumberOfSelectedTeams(2));

            Assert.True(
                page.CheckSelectedTeam(Bulls));

            Assert.True(
                page.CheckSelectedTeam(Eagles));

            page.RemoveSelectedTeam(bullsId);

            Assert.True(
                page.CheckNumberOfSelectedTeams(1));

            Assert.True(
                page.CheckSelectedTeam(Eagles));

            Assert.True(
                page.CheckConfirmButtonIsDisplayed());

            page.ConfirmTeams();

            Assert.True(_driver.Url.Contains(
                "/games/creategame",
                StringComparison.OrdinalIgnoreCase));
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CheckCreateGameSuccessfully()
        {
            var page = OpenCreateGamePage();

            string gameName = UniqueName("Basketball Game");

            DateTime gameDate = FutureDate();

            string place = "University Sports Hall";
            string description = "Friendly basketball game";

            page.FillGameInformation(
                gameName,
                gameDate,
                place,
                description);

            page.FillInvitationMessage(
                _eaglesId,
                "You are invited to our basketball game.");

            page.FillInvitationMessage(
                _bullsId,
                "Please join our friendly basketball game.");

            page.ConfirmGame();

            Assert.True(
                page.CheckGameCreatedSuccessfully());

            Assert.True(page.CheckGameDetail(
                "Game Name", gameName));

            Assert.True(page.CheckGameDetail(
                "Sport", Basketball));

            Assert.True(page.CheckGameDetail(
                "Date and Time",
                gameDate.ToString(
                    "dd/MM/yyyy HH:mm",
                    CultureInfo.InvariantCulture)));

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

            Assert.True(
                page.CheckInvitedTeams(expectedTeams));
        }

        [Theory]
        [Trait("LevelTesting", "Funcional Testing")]

        [InlineData(
            "",
            7,
            "University Sports Hall",
            "You are invited to our game.",
            "Game name is required.")]

        [InlineData(
            "Basketball Game",
            -1,
            "University Sports Hall",
            "You are invited to our game.",
            "Game date must be in the future.")]

        [InlineData(
            "Basketball Game",
            7,
            "Hall",
            "You are invited to our game.",
            "Game place must contain at least 6 characters.")]

        [InlineData(
            "Basketball Game",
            7,
            "University Sports Hall",
            "Join us",
            "Invitation message for Eagles must contain at least 11 characters.")]

        [InlineData(
            "Basketball Game",
            7,
            "University Sports Hall",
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

            string gameName = string.IsNullOrEmpty(name)
                ? ""
                : UniqueName(name);

            page.FillGameInformation(
                gameName,
                FutureDate(days),
                place,
                "Friendly basketball game");

            page.FillInvitationMessage(
                _eaglesId, message);

            page.FillInvitationMessage(
                _bullsId,
                "Please join our friendly basketball game.");

            page.ConfirmGame();

            Assert.Equal(
                expectedError,
                page.GetErrorMessage());
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CheckDuplicateGameName()
        {
            var page = OpenCreateGamePage();

            string gameName = UniqueName("Duplicate Game");

            DateTime date = FutureDate();

            page.FillGameInformation(
                gameName,
                date,
                "University Sports Hall",
                "Friendly game");

            page.FillInvitationMessage(
                _eaglesId,
                "You are invited to our game.");

            page.FillInvitationMessage(
                _bullsId,
                "Please join our friendly game.");

            page.ConfirmGame();

            Assert.True(
                page.CheckGameCreatedSuccessfully());

            var teamsPage = OpenTeamsPage();

            SelectBasketballTeams(teamsPage);

            page = new CreateGame_PO(
                _driver, _output);

            page.FillGameInformation(
                gameName,
                date,
                "University Sports Hall",
                "Duplicate game");

            page.FillInvitationMessage(
                _eaglesId,
                "You are invited to our game.");

            page.FillInvitationMessage(
                _bullsId,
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
            var teamsPage = OpenTeamsPageAs();

            teamsPage.SearchTeams("", Basketball);

            int eaglesId =
                teamsPage.GetTeamIdByName(Eagles);

            teamsPage.SelectTeam(eaglesId);

            Assert.True(
                teamsPage.CheckNumberOfSelectedTeams(1));

            teamsPage.ConfirmTeams();

            var page = new CreateGame_PO(
                _driver, _output);

            page.FillGameInformation(
                UniqueName("Insufficient Teams"),
                FutureDate(),
                "University Sports Hall",
                "Friendly game");

            page.FillInvitationMessage(
                eaglesId,
                "You are invited to our game.");

            page.ConfirmGame();

            Assert.True(page.CheckErrorMessage(
                "Please check the game information or select additional teams using Modify Teams."));

            page.ModifyTeams();

            Assert.True(_driver.Url.Contains(
                "/games/listteamsforgame",
                StringComparison.OrdinalIgnoreCase));
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CheckGameWithoutDescription()
        {
            var page = OpenCreateGamePage();

            string gameName =
                UniqueName("Optional Description");

            page.FillGameInformation(
                gameName,
                FutureDate(),
                "University Sports Hall",
                "");

            page.FillInvitationMessage(
                _eaglesId,
                "You are invited to our game.");

            page.FillInvitationMessage(
                _bullsId,
                "Please join our friendly game.");

            page.ConfirmGame();

            Assert.True(
                page.CheckGameCreatedSuccessfully());

            Assert.True(page.CheckGameDetail(
                "Game Name", gameName));

            Assert.True(page.CheckGameDetail(
                "Description", "No description"));
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CheckSearchTeamsBySport()
        {
            var page = OpenTeamsPageAs();

            page.SearchTeams("", Basketball);

            var expectedTeams = new List<string[]>
            {
                new string[]
                {
                    "Bulls",
                    "Peter Jackson",
                    "2",
                    "20",
                    "35",
                    "Basketball"
                },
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

            Assert.True(
                page.CheckListOfTeams(expectedTeams));
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CheckSearchTeamsByCaptain()
        {
            var page = OpenTeamsPageAs();

            Assert.True(
                page.CheckDefaultSport(Basketball));

            page.SearchTeams("Ana", "All sports");

            Assert.True(
                page.CheckListOfTeams(ExpectedEagles()));
        }

        [Fact(Skip =
            "First execute dbo.Teams.UITest.sql and after testing execute dbo.Teams.UITestCleanup.sql")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CheckNoAvailableTeams()
        {
            var page = OpenTeamsPageAs();

            Assert.True(page.CheckNoTeamsFound());
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CheckUserWithoutPermission()
        {
            var page = OpenCreateGamePage(MiaEmail);

            page.FillGameInformation(
                UniqueName("Permission Test"),
                FutureDate(),
                "University Sports Hall",
                "Permission validation test");

            page.FillInvitationMessage(
                _eaglesId,
                "You are invited to our game.");

            page.FillInvitationMessage(
                _bullsId,
                "Please join our friendly game.");

            page.ConfirmGame();

            Assert.Equal(
                "You do not have permission to create this game. You must be the captain of at least one selected team.",
                page.GetErrorMessage());
        }
    }
}
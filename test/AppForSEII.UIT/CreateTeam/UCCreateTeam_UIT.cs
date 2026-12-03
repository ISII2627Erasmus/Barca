using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.CreateTeam
{
    public class UCCreateTeam_UIT : UC_UIT
    {
        private const string sportFutsal = "Futsal";
        private const string sportBasketball = "Basketball";
        private const string sportFootball = "Football";

        private const string player1 = "Ana Horvat";      // 24, Futsal 3, Basketball 5, Football 4
        private const string player2 = "Peter Jackson";   // 25, Futsal 5, Basketball 4, Football 3
        private const string player3 = "Mia Kovač";       // 22, Futsal 2, Basketball 4
        private const string player4 = "Ivan Marić";      // 27, Futsal 5, Basketball 3, Football 2
        private const string player5 = "Luka Novak";      // 26, Futsal 4, Basketball 2
        private const string player6 = "Petra Peric";     // 36, Futsal 4, Basketball 3

        private const string minSkill = "4";
        private const string topSkill = "5";
        private const string minAge = "25";
        private const string maxAge = "30";
        private ListPlayersForTeams_PO listPlayersForTeams_PO;

        public UCCreateTeam_UIT(ITestOutputHelper output) : base(output)
        {
            Initial_step_opening_the_web_page();
            listPlayersForTeams_PO = new ListPlayersForTeams_PO(_driver, _output);
        }

        private void Precondition_perform_login()
        {
            Perform_login("petra@alu.uclm.es", "Password1234%");
        }

        private void InitialStepsForCreateTeam()
        {
            Precondition_perform_login();

            // after the login Blazor re-renders the menu, so the link can become stale:
            // we retry the click until it works
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
            wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));
            wait.Until(d =>
            {
                d.FindElement(By.Id("CreateTeam")).Click();
                return d.Url.Contains("teams/listplayersforteams");
            });
        }

        public static IEnumerable<object[]> TestCasesFilterPlayers()
        {
            var allData = new List<object[]>
            {
                // sport, skill, minAge, maxAge, expected players
                new object[] { sportFutsal, "", "", "",
                    new List<string> { player1, player2, player3, player4, player5, player6 } },
                new object[] { sportBasketball, minSkill, "", "",
                    new List<string> { player1, player2, player3 } },
                new object[] { sportFutsal, minSkill, "", maxAge,
                    new List<string> { player2, player4, player5 } },
                new object[] { sportBasketball, "", minAge, maxAge,
                    new List<string> { player2, player4, player5 } },
                new object[] { sportFootball, "", "", "",
                    new List<string> { player1, player2, player4 } },
            };
            return allData;
        }

        [Theory]
        [MemberData(nameof(TestCasesFilterPlayers))]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_AF1_FilterPlayers(string sport, string skill, string minAgeFilter, string maxAgeFilter, List<string> expectedPlayers)
        {
            //Arrange
            InitialStepsForCreateTeam();

            //Act
            listPlayersForTeams_PO.FilterPlayers(sport, skill, minAgeFilter, maxAgeFilter);

            //Assert
            Assert.True(listPlayersForTeams_PO.CheckListOfPlayers(expectedPlayers));
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_AF2_NoPlayersAvailable()
        {
            //Arrange
            InitialStepsForCreateTeam();

            //Act
            listPlayersForTeams_PO.FilterPlayers(sportFootball, topSkill, "", "");

            //Assert
            Assert.True(listPlayersForTeams_PO.CheckMessageErrorNoPlayers("There are no players available."));
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_AF3_ConfirmTeamNotAvailable()
        {
            //Arrange
            InitialStepsForCreateTeam();

            //Act
            listPlayersForTeams_PO.FilterPlayers(sportFutsal, "", "", "");

            //Assert
            Assert.True(listPlayersForTeams_PO.CheckConfirmTeamDisabled());
        }
    }
}
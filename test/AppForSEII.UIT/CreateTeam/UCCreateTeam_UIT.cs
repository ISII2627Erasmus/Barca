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

        private const string topSkill = "5";
        private const string player1Age = "24";
        private const string player2Age = "25";
        private const string player3Age = "22";
        private const string player4Age = "27";

        private const string captain = "Petra Peric (36)";
        private const string existingTeamId = "1";
        private const string existingTeamName = "Lions";
        private const string existingTeamAgeRange = "18 - 40";
        private const string nonExistingTeamId = "999";

        private ListPlayersForTeams_PO listPlayers;
        private DetailTeams_PO detailTeam;

        public UCCreateTeam_UIT(ITestOutputHelper output) : base(output)
        {
            Initial_step_opening_the_web_page();
            listPlayers = new ListPlayersForTeams_PO(_driver, _output);
            detailTeam = new DetailTeams_PO(_driver, _output);
        }

        private void Precondition_perform_login()
        {
            Perform_login("petra@alu.uclm.es", "Password1234%");
        }

        private void InitialStepsForCreateTeam_UIT()
        {
            Precondition_perform_login();
            listPlayers.OpenFromMenu();
        }
        
        [Theory]
        [InlineData(sportFootball, "", "", player1Age, player1, player1Age)]
        [InlineData(sportBasketball, "", player2Age, player2Age, player2, player2Age)]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_3_4_AF2_filtering_by_SportNameandAge(string filterSport, string filterSkill, string filterMinAge, string filterMaxAge,
            string playerName, string playerAge)
        {
            //Arrange
            InitialStepsForCreateTeam_UIT();
            var expectedPlayers = new List<string[]> { new string[] { playerName, playerAge }, };
            //Act
            listPlayers.FilterPlayers(filterSport, filterSkill, filterMinAge, filterMaxAge);

            //Assert
            Assert.True(listPlayers.CheckListOfPlayers(expectedPlayers));
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_16_AF1_NoPlayersAvailable()
        {
            //Arrange
            InitialStepsForCreateTeam_UIT();

            //Act
            listPlayers.FilterPlayers(sportFootball, topSkill, "", "");

            //Assert
            Assert.True(listPlayers.CheckMessageErrorNoPlayers("There are no players available."));
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_17_DetailOfTeam()
        {
            //Arrange
            var expectedInvitations = new List<string[]> {
                new string[] { player2, player2Age, "Join the Lions, we play every Saturday!" },
                new string[] { player4, player4Age, "We need a good player like you" },
            };
            Precondition_perform_login();

            //Act
            detailTeam.OpenTeamDetail(existingTeamId);

            //Assert
            Assert.True(detailTeam.CheckCaptain(captain));
            Assert.True(detailTeam.CheckTeamName(existingTeamName));
            Assert.True(detailTeam.CheckSportName(sportFutsal));
            Assert.True(detailTeam.CheckAgeRange(existingTeamAgeRange));
            Assert.True(detailTeam.CheckListOfInvitations(expectedInvitations));
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_18_TeamDoesNotExist()
        {
            //Arrange
            Precondition_perform_login();

            //Act
            detailTeam.OpenTeamDetail(nonExistingTeamId);

            //Assert
            Assert.True(detailTeam.CheckMessageErrorTeam($"Error! There is no team with id={nonExistingTeamId}"));
        }
    }
}
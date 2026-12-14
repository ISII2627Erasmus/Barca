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
        private const string player5Age = "26";

        private const string player1Id = "3";
        private const string player2Id = "2";
        private const string player4Id = "6";
        private const string player5Id = "4";

        private const string captain = "Petra Peric (36)";
        private const string existingTeamId = "1";
        private const string existingTeamName = "Lions";
        private const string existingTeamAgeRange = "18 - 40";
        private const string nonExistingTeamId = "999";

        private const string teamName = "Rockets";
        private const string teamMaxMembers = "5";
        private const string teamMinAge = "18";
        private const string teamMaxAge = "30";
        private const string teamDescription = "Sunday games";
        private const string invitationMessage = "Join us!";

        private ListPlayersForTeams_PO listPlayers;
        private CreateTeam_PO createTeam;
        private DetailTeams_PO detailTeam;

        public UCCreateTeam_UIT(ITestOutputHelper output) : base(output)
        {
            Initial_step_opening_the_web_page();
            listPlayers = new ListPlayersForTeams_PO(_driver, _output);
            createTeam = new CreateTeam_PO(_driver, _output);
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

        // steps 1-4 for the error test cases: Peter Jackson and Ana Horvat are invited
        private void SelectPlayersAndConfirm(string sport)
        {
            InitialStepsForCreateTeam_UIT();
            listPlayers.FilterPlayers(sport, "", "", "");
            listPlayers.SelectPlayers(new List<string> { player2Id, player1Id });
            listPlayers.ConfirmTeam();
        }

        [Theory]
        [InlineData(teamDescription)]
        [InlineData("")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_1_2_BasicFlow(string description)
        {
            //Arrange
            string newTeamName = "UIT" + DateTime.Now.ToString("HHmmss");
            var invitedPlayers = new List<string> { player2Id, player1Id, player5Id, player4Id };
            var expectedInvitations = new List<string[]> {
                new string[] { player2, player2Age, invitationMessage },
                new string[] { player1, player1Age, invitationMessage },
                new string[] { player5, player5Age, invitationMessage },
                new string[] { player4, player4Age, invitationMessage },
            };
            InitialStepsForCreateTeam_UIT();

            //Act
            listPlayers.FilterPlayers(sportFutsal, "", "", "");
            listPlayers.SelectPlayers(invitedPlayers);
            listPlayers.ConfirmTeam();
            createTeam.FillInTeamInfo(newTeamName, sportFutsal, teamMaxMembers, teamMinAge, teamMaxAge, description);
            createTeam.FillInInvitationMessages(invitedPlayers, invitationMessage);
            createTeam.PressCreateTeam();
            createTeam.PressOkModalDialog();

            //Assert
            Assert.True(detailTeam.CheckCaptain(captain));
            Assert.True(detailTeam.CheckTeamName(newTeamName));
            Assert.True(detailTeam.CheckSportName(sportFutsal));
            Assert.True(detailTeam.CheckAgeRange($"{teamMinAge} - {teamMaxAge}"));
            Assert.True(detailTeam.CheckListOfInvitations(expectedInvitations));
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

        public static IEnumerable<object[]> TestCasesFor_UC1_5_11_AF3_errorinteamdata()
        {
            var allTests = new List<object[]>
            {
                //teamName, sport, maxMembers, minAge, maxAge, expectedError
                new object[] { "", sportFutsal, teamMaxMembers, teamMinAge, teamMaxAge, "The Name field is required." },
                new object[] { "Abc", sportFutsal, teamMaxMembers, teamMinAge, teamMaxAge, "The field Name must be a string with a minimum length of 4 and a maximum length of 9." },
                new object[] { "Lionsclubs", sportFutsal, teamMaxMembers, teamMinAge, teamMaxAge, "The field Name must be a string with a minimum length of 4 and a maximum length of 9." },
                new object[] { teamName, sportFutsal, "", teamMinAge, teamMaxAge, "The MaxMembers field must be a number." },
                new object[] { teamName, sportFutsal, teamMaxMembers, "", "", "The MinAge field must be a number." },
                new object[] { teamName, sportFutsal, teamMaxMembers, "2", teamMaxAge, "The field MinAge must be between 3 and 2147483647." },
                new object[] { teamName, "", teamMaxMembers, teamMinAge, teamMaxAge, "The SportName field is required." },
            };
            return allTests;
        }

        [Theory]
        [MemberData(nameof(TestCasesFor_UC1_5_11_AF3_errorinteamdata))]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_5_11_AF3_errorinteamdata(string name, string sport, string maxMembers, string minAge, string maxAge, string expectedError)
        {
            //Arrange
            SelectPlayersAndConfirm(sportFutsal);

            //Act
            createTeam.FillInTeamInfo(name, sport, maxMembers, minAge, maxAge, teamDescription);
            createTeam.FillInInvitationMessages(new List<string> { player2Id, player1Id }, invitationMessage);
            createTeam.PressCreateTeam();

            //Assert
            Assert.True(createTeam.CheckValidationError(expectedError));
        }

        public static IEnumerable<object[]> TestCasesFor_UC1_12_13_AF3_errorininvitationmessage()
        {
            var allTests = new List<object[]>
            {
                //invitationMessage, expectedError
                new object[] { "", "The field InvitationMessage must be a string with a minimum length of 3 and a maximum length of 255." },
                new object[] { "Hi", "The field InvitationMessage must be a string with a minimum length of 3 and a maximum length of 255." },
            };
            return allTests;
        }

        [Theory]
        [MemberData(nameof(TestCasesFor_UC1_12_13_AF3_errorininvitationmessage))]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_12_13_AF3_errorininvitationmessage(string message, string expectedError)
        {
            //Arrange
            SelectPlayersAndConfirm(sportFutsal);

            //Act
            createTeam.FillInTeamInfo(teamName, sportFutsal, teamMaxMembers, teamMinAge, teamMaxAge, teamDescription);
            createTeam.FillInInvitationMessages(new List<string> { player2Id, player1Id }, message);
            createTeam.PressCreateTeam();
            createTeam.PressOkModalDialog();

            //Assert
            Assert.True(createTeam.CheckErrorsCreatingTeam(expectedError));
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_14_AF4_NotEnoughPlayers()
        {
            //Arrange
            SelectPlayersAndConfirm(sportBasketball);

            //Act
            createTeam.FillInTeamInfo(teamName, sportBasketball, teamMaxMembers, teamMinAge, "35", "");
            createTeam.FillInInvitationMessages(new List<string> { player2Id, player1Id }, invitationMessage);
            createTeam.PressCreateTeam();
            createTeam.PressOkModalDialog();

            //Assert
            Assert.True(createTeam.CheckErrorsCreatingTeam("Error! Basketball needs at least 5 players, please select additional teammates"));
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_15_AF5_TeamNameAlreadyExists()
        {
            //Arrange
            SelectPlayersAndConfirm(sportFutsal);

            //Act
            createTeam.FillInTeamInfo(existingTeamName, sportFutsal, teamMaxMembers, teamMinAge, teamMaxAge, teamDescription);
            createTeam.FillInInvitationMessages(new List<string> { player2Id, player1Id }, invitationMessage);
            createTeam.PressCreateTeam();
            createTeam.PressOkModalDialog();

            //Assert
            Assert.True(createTeam.CheckErrorsCreatingTeam($"A team with the name '{existingTeamName}' already exists."));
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

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_AF2_AF3_CreateTeam_Sprint3()
        {
            //Arrange
            InitialStepsForCreateTeam_UIT();

            //Act
            listPlayers.FilterPlayers(sportFutsal, "", "", "");
            listPlayers.SelectPlayers(new List<string> { player1Id, player2Id, player4Id, player5Id});
            listPlayers.ConfirmTeam();
            createTeam.FillInTeamInfo("", sportFutsal, teamMaxMembers, teamMinAge, teamMaxAge, teamDescription);
            createTeam.FillInInvitationMessages(new List<string> { player1Id, player2Id, player4Id, player5Id }, invitationMessage);
            createTeam.PressCreateTeam();

            //Assert
            Assert.True(createTeam.CheckValidationError("The Name field is required."));
        }
    }
}
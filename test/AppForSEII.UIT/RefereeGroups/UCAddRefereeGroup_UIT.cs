using AppForSEII.UIT.Shared;
using OpenQA.Selenium.Support.UI;

namespace AppForSEII.UIT.RefereeGroups
{
    public class UCAddRefereeGroup_UIT : UC_UIT
    {
        private readonly SelectRefereesForRefereeGroup_PO _select;
        private readonly DetailRefereeGroup_PO _detailRefereeGroup;
        private readonly CreateRefereeGroup_PO _createRefereeGroup;

        public UCAddRefereeGroup_UIT(ITestOutputHelper output) : base(output)
        {
            Initial_step_opening_the_web_page();
            _select = new SelectRefereesForRefereeGroup_PO(_driver, _output);
            _detailRefereeGroup = new DetailRefereeGroup_PO(_driver, _output);
            _createRefereeGroup = new CreateRefereeGroup_PO(_driver, _output);
        }

        private void Login(string email, string password)
        {
            Perform_login(email, password);
            new WebDriverWait(_driver, TimeSpan.FromSeconds(30))
                .Until(d => !d.Url.Contains("Account/Login"));
        }

        private void LoginAsPetraAndOpenSelect()
        {
            Login("petra@alu.uclm.es", "Password1234%");
            _select.OpenFromMenu();
        }

        private void SelectGameAndReferees(string sport, string game, params string[] referees)
        {
            LoginAsPetraAndOpenSelect();
            _select.Search(sport, "");
            _select.SelectGame(game);
            foreach (var referee in referees)
                _select.AddReferee(referee);
            _select.Next();
        }

        private void FillValidRefereeGroup(string name, string firstRefereeId, string secondRefereeId = "")
        {
            _createRefereeGroup.FillInRefereeGroupInfo(name, "UIT test group", "Standard rules");
            _createRefereeGroup.FillInRefereeAssignment(firstRefereeId, "Main referee", "Leads the game");
            if (secondRefereeId != "")
                _createRefereeGroup.FillInRefereeAssignment(secondRefereeId, "Assistant referee", "Supports the main referee");
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_AddRefereeGroup_AF1_NoEligibleGames()
        {
            Login("peter@alu.uclm.es", "OtherPass12$");
            _select.OpenFromMenu();
            Assert.Equal(
                "There are no eligible future games for the selected sport.",
                _select.NoGamesMessage());
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_AddRefereeGroup_AF3_FilterBySportAndMinimumYears()
        {
            LoginAsPetraAndOpenSelect();
            _select.Search("Football", "5");
            var referees = _select.RefereeCards();
            Assert.Equal(2, referees.Count);
            Assert.Contains(referees, item => item.Contains("Alex Rivera") && item.Contains("5 years refereeing"));
            Assert.Contains(referees, item => item.Contains("Daniel Costa") && item.Contains("12 years refereeing"));
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_AddRefereeGroup_AF2_NoRefereesMatchTheFilter()
        {
            LoginAsPetraAndOpenSelect();
            _select.Search("Basketball", "16");
            Assert.Equal(
                "There are no referees available for this game.",
                _select.NoRefereesMessage());
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_AddRefereeGroup_BasicFlow_SelectAndRemoveReferees()
        {
            LoginAsPetraAndOpenSelect();
            _select.Search("Basketball", "");
            _select.SelectGame("Basketball Tournament");
            _select.AddReferee("Jordan Lee");
            _select.AddReferee("Mina Patel");

            Assert.Equal(new[] { "Jordan Lee", "Mina Patel" }, _select.SelectedRefereeNames());
            Assert.True(_select.NextIsEnabled());

            _select.RemoveReferee("Mina Patel");
            Assert.Equal(new[] { "Jordan Lee" }, _select.SelectedRefereeNames());
            Assert.False(_select.NextIsEnabled());
        }

        [Fact(Skip = "First run dbo.RefereeGroups.UITTest.sql to prepare the test referee group, then enable this test.")]
        // [Fact]/
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_AddRefereeGroup_BasicFlow_DetailsShowTheGroup()
        {
            Login("petra@alu.uclm.es", "Password1234%");
            _detailRefereeGroup.OpenRefereeGroup("900");

            Assert.True(_detailRefereeGroup.CheckRefereeGroup(
                "UIT Test", "Futsal League Match", "Futsal", "Albacete Sports Hall"));
            Assert.True(_detailRefereeGroup.CheckAssignments(new List<string[]>
            {
                new[] { "Aitana", "Ruiz", "3", "4 / 5", "Referee", "Main official", "Pending" },
                new[] { "Lucas", "Martin", "1", "2 / 5", "Referee", "Main official", "Pending" }
            }));
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_AddRefereeGroup_BasicFlow_CreateRefereeGroup()
        {
            //Arrange
            string groupName = "UIT" + DateTime.Now.ToString("HHmmss");
            SelectGameAndReferees("Football", "UIT Create Group Test Game", "Alex Rivera");

            //Act
            _createRefereeGroup.FillInRefereeGroupInfo(groupName, "", "");
            _createRefereeGroup.FillInRefereeAssignment("seed-referee-1", "Main referee", "Leads the game");
            _createRefereeGroup.PressCreateRefereeGroup();
            _createRefereeGroup.PressOkModalDialog();

            //Assert
            Assert.True(_detailRefereeGroup.CheckRefereeGroup(
                groupName, "UIT Create Group Test Game", "Football", "UIT Test Stadium"));
            Assert.True(_detailRefereeGroup.CheckAssignments(new List<string[]>
            {
                new[] { "Alex", "Rivera", "5", "4 / 5", "Main referee", "Leads the game", "Pending" }
            }));
        }


        public static IEnumerable<object[]> TestCasesFor_AF4_InvalidRefereeGroupData()
        {
            return new List<object[]>
            {
                new object[] { "", "Main referee", "Leads the game", "The Name field is required.", true },
                new object[] { "AB", "Main referee", "Leads the game", "minimum length of 3 and a maximum length of 10", true },
                new object[] { "12345678901", "Main referee", "Leads the game", "minimum length of 3 and a maximum length of 10", true },
                new object[] { "UIT Group", "", "Leads the game", "Enter a role from 3 to 20 characters for Jordan Lee.", false },
                new object[] { "UIT Group", "AB", "Leads the game", "Enter a role from 3 to 20 characters for Jordan Lee.", false },
                new object[] { "UIT Group", new string('R', 21), "Leads the game", "Enter a role from 3 to 20 characters for Jordan Lee.", false },
                new object[] { "UIT Group", "Main referee", "", "Enter a role description from 3 to 255 characters for Jordan Lee.", false },
                new object[] { "UIT Group", "Main referee", "Hi", "Enter a role description from 3 to 255 characters for Jordan Lee.", false },
                new object[] { "UIT Group", "Main referee", new string('D', 256), "Enter a role description from 3 to 255 characters for Jordan Lee.", false }
            };
        }

        [Theory]
        [MemberData(nameof(TestCasesFor_AF4_InvalidRefereeGroupData))]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_AddRefereeGroup_AF4_InvalidRequiredData(
            string name, string role, string roleDescription, string expectedError, bool validationSummary)
        {
            //Arrange
            SelectGameAndReferees("Basketball", "Basketball Tournament", "Jordan Lee", "Mina Patel");
            _createRefereeGroup.FillInRefereeGroupInfo(name, "UIT test group", "Standard rules");
            _createRefereeGroup.FillInRefereeAssignment("seed-referee-5", role, roleDescription);
            _createRefereeGroup.FillInRefereeAssignment("seed-referee-6", "Assistant referee", "Supports the main referee");

            //Act
            _createRefereeGroup.PressCreateRefereeGroup();

            //Assert
            if (validationSummary)
                Assert.True(_createRefereeGroup.CheckValidationError(expectedError));
            else
                Assert.True(_createRefereeGroup.CheckErrorsCreatingRefereeGroup(expectedError));
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_AddRefereeGroup_AF5_NotEnoughRefereesSelected()
        {
            //Arrange
            LoginAsPetraAndOpenSelect();
            _select.Search("Basketball", "");
            _select.SelectGame("Basketball Tournament");
            _select.AddReferee("Jordan Lee");

            Assert.False(_select.NextIsEnabled());

            //Act
            _select.AddReferee("Mina Patel");

            //Assert
            Assert.True(_select.NextIsEnabled());
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_AddRefereeGroup_AF6_RefereeGroupNameAlreadyExists()
        {
            //Arrange
            SelectGameAndReferees("Basketball", "Basketball Tournament", "Jordan Lee", "Mina Patel");

            //Act
            FillValidRefereeGroup("UIT Test", "seed-referee-5", "seed-referee-6");
            _createRefereeGroup.PressCreateRefereeGroup();
            _createRefereeGroup.PressOkModalDialog();

            //Assert
            Assert.True(_createRefereeGroup.CheckErrorsCreatingRefereeGroup(
                "A referee group with the name 'UIT Test' already exists."));
        }

    }
}

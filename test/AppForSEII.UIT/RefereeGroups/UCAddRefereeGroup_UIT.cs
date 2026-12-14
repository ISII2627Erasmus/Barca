using AppForSEII.UIT.Shared;
using OpenQA.Selenium.Support.UI;

namespace AppForSEII.UIT.RefereeGroups
{
    public class UCAddRefereeGroup_UIT : UC_UIT
    {
        private const string RoleTooLong = "RRRRRRRRRR" + "RRRRRRRRRR" + "R";
        private const string RoleDescriptionTooLong =
            "DDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDD" +
            "DDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDD" +
            "DDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDD" +
            "DDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDD";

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
            _driver.Navigate().GoToUrl(_URI + "Account/Login");
            _driver.FindElement(By.Id("Input.Email")).SendKeys(email);
            var passwordInput = _driver.FindElement(By.Id("Input.Password"));
            passwordInput.SendKeys(password);
            passwordInput.SendKeys(Keys.Enter);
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
        public void UC_AddRefereeGroup_TC_SEL_02_AF1_NoEligibleGames()
        {
            Login("peter@alu.uclm.es", "OtherPass12$");
            _select.OpenFromMenu();
            Assert.Equal(
                "There are no eligible future games for the selected sport.",
                _select.NoGamesMessage());
            Assert.False(_select.HasGameCards());
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_AddRefereeGroup_TC_SEL_04_AF3_FilterBySportAndMinimumYears()
        {
            LoginAsPetraAndOpenSelect();
            _select.Search("Football", "5");
            var alex = _select.RefereeCardText("seed-referee-1");
            var daniel = _select.RefereeCardText("seed-referee-4");
            var referees = _select.RefereeResultsText();
            Assert.Contains("Alex Rivera", alex);
            Assert.Contains("5 years refereeing", alex);
            Assert.Contains("Daniel Costa", daniel);
            Assert.Contains("12 years refereeing", daniel);
            Assert.DoesNotContain("Sam Lopez", referees);
            Assert.DoesNotContain("Maya Johnson", referees);
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_AddRefereeGroup_TC_SEL_03_AF2_NoRefereesMatchTheFilter()
        {
            LoginAsPetraAndOpenSelect();
            _select.Search("Basketball", "16");
            Assert.Equal(
                "There are no referees available for this game.",
                _select.NoRefereesMessage());
            Assert.False(_select.HasRefereeCards());
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_AddRefereeGroup_TC_SEL_01_BasicSelectAndRemove()
        {
            LoginAsPetraAndOpenSelect();
            _select.Search("Basketball", "");
            _select.SelectGame("Basketball Tournament");
            _select.AddReferee("seed-referee-5");
            _select.AddReferee("seed-referee-6");

            Assert.Equal("Remove Jordan Lee", _select.SelectedRefereeName("seed-referee-5"));
            Assert.Equal("Remove Mina Patel", _select.SelectedRefereeName("seed-referee-6"));
            Assert.True(_select.NextIsEnabled());

            _select.RemoveReferee("seed-referee-6");
            Assert.Equal("Remove Jordan Lee", _select.SelectedRefereeName("seed-referee-5"));
            Assert.False(_select.RefereeIsSelected("seed-referee-6"));
            Assert.True(_select.NextIsEnabled());
        }

        //Fact(Skip = "Run dbo.RefereeGroups.UITTest.sql before this test, then enable it.")]
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_AddRefereeGroup_TC_DTL_01_DetailsShowTheGroup()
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

        //[Fact(Skip = "Run dbo.RefereeGroups.UITTest.sql before this test, then enable it.")]
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_AddRefereeGroup_TC_CREATE_01_BasicFlow_CreateRefereeGroup()
        {
            //Arrange
            string groupName = "UIT" + DateTime.Now.ToString("HHmmss");
            SelectGameAndReferees("Football", "UIT Create Group Test Game", "seed-referee-1");

            //Act
            _createRefereeGroup.FillInRefereeGroupInfo(groupName, "UIT test group", "Standard rules");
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


        [Theory]
        [InlineData("TC_CREATE_02", "", "Main referee", "Leads the game", "The Name field is required.", true)]
        [InlineData("TC_CREATE_03", "AB", "Main referee", "Leads the game", "The field Name must be a string with a minimum length of 3 and a maximum length of 10.", true)]
        [InlineData("TC_CREATE_04", "12345678901", "Main referee", "Leads the game", "The field Name must be a string with a minimum length of 3 and a maximum length of 10.", true)]
        [InlineData("TC_CREATE_05", "UIT Group", "", "Leads the game", "Enter a role from 3 to 20 characters for Jordan Lee.", false)]
        [InlineData("TC_CREATE_06", "UIT Group", "AB", "Leads the game", "Enter a role from 3 to 20 characters for Jordan Lee.", false)]
        [InlineData("TC_CREATE_07", "UIT Group", RoleTooLong, "Leads the game", "Enter a role from 3 to 20 characters for Jordan Lee.", false)]
        [InlineData("TC_CREATE_08", "UIT Group", "Main referee", "", "Enter a role description from 3 to 255 characters for Jordan Lee.", false)]
        [InlineData("TC_CREATE_09", "UIT Group", "Main referee", "Hi", "Enter a role description from 3 to 255 characters for Jordan Lee.", false)]
        [InlineData("TC_CREATE_10", "UIT Group", "Main referee", RoleDescriptionTooLong, "Enter a role description from 3 to 255 characters for Jordan Lee.", false)]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_AddRefereeGroup_TC_CREATE_02_to_10_AF4_InvalidRequiredData(
            string testCaseId, string name, string role, string roleDescription, string expectedError, bool validationSummary)
        {
            _output.WriteLine(testCaseId);
            //Arrange
            SelectGameAndReferees("Basketball", "Basketball Tournament", "seed-referee-5", "seed-referee-6");
            _createRefereeGroup.FillInRefereeGroupInfo(name, "UIT test group", "Standard rules");
            _createRefereeGroup.FillInRefereeAssignment("seed-referee-5", role, roleDescription);
            _createRefereeGroup.FillInRefereeAssignment("seed-referee-6", "Assistant referee", "Supports the main referee");

            //Act
            _createRefereeGroup.PressCreateRefereeGroup();

            //Assert
            if (validationSummary)
                Assert.Equal(expectedError, _createRefereeGroup.ValidationErrorMessage());
            else
                Assert.Equal(expectedError, _createRefereeGroup.CreationErrorMessage());
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_AddRefereeGroup_TC_CREATE_11_AF5_NotEnoughRefereesSelected()
        {
            //Arrange
            SelectGameAndReferees("Basketball", "Basketball Tournament", "seed-referee-5");
            var groupName = "UIT" + DateTime.Now.ToString("HHmmss");
            FillValidRefereeGroup(groupName, "seed-referee-5");

            //Act
            _createRefereeGroup.PressCreateRefereeGroup();
            _createRefereeGroup.PressOkModalDialog();

            //Assert
            Assert.Equal("This sport requires at least 2 referees.",
                _createRefereeGroup.CreationErrorMessage());

            _createRefereeGroup.PressModifyReferees();
            _select.WaitForGameCard("Basketball Tournament");
            Assert.True(_select.RefereeIsSelected("seed-referee-5"));
            Assert.True(_select.NextIsEnabled());
        }

        //[Fact(Skip = "Run dbo.RefereeGroups.UITTest.sql before this test, then enable it.")]
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_AddRefereeGroup_TC_CREATE_12_AF6_RefereeGroupNameAlreadyExists()
        {
            //Arrange
            SelectGameAndReferees("Basketball", "Basketball Tournament", "seed-referee-5", "seed-referee-6");

            //Act
            FillValidRefereeGroup("UIT Test", "seed-referee-5", "seed-referee-6");
            _createRefereeGroup.PressCreateRefereeGroup();
            _createRefereeGroup.PressOkModalDialog();

            //Assert
            Assert.Equal("A referee group with the name 'UIT Test' already exists.",
                _createRefereeGroup.CreationErrorMessage());
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_AddRefereeGroup_TC_EXAM_1_BF_AF2_AF4_RefereeGroupNam()
        {
            //Arrange
            LoginAsPetraAndOpenSelect();
            
            
            //Act
            _select.Search("", "10");
            _select.SelectGame("UIT Create Group Test Game");
            _select.AddReferee("seed-referee-4");
            _select.Next();
            _createRefereeGroup.FillInRefereeGroupInfo("", "UIT test group", "Standard rules");
            _createRefereeGroup.FillInRefereeAssignment("seed-referee-4", "Main referee", "Leads the game");
            _createRefereeGroup.PressCreateRefereeGroup();

            //Assert
            Assert.Equal("The Name field is required.",
                _createRefereeGroup.ValidationErrorMessage());
        }

    }
}

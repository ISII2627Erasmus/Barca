using AppForSEII.UIT.Shared;
using OpenQA.Selenium.Support.UI;

namespace AppForSEII.UIT.RefereeGroups
{
    public class UCAddRefereeGroup_UIT : UC_UIT
    {
        private readonly SelectRefereesForRefereeGroup_PO _select;

        public UCAddRefereeGroup_UIT(ITestOutputHelper output) : base(output)
        {
            Initial_step_opening_the_web_page();
            _select = new SelectRefereesForRefereeGroup_PO(_driver, _output);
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

    }
}

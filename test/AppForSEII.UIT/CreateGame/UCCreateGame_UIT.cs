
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

        [Fact]
        public void CheckTeamSelectionInteractions()
        {
            Perform_login("ana@alu.uclm.es", "OtherPass12$");

           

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
public void CheckSearchTeamsByCaptainAndSport()
{
    Perform_login("ana@alu.uclm.es", "OtherPass12$");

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
public void CheckSearchWithNoMatchingTeams()
{
    Perform_login("ana@alu.uclm.es", "OtherPass12$");

    _driver.Navigate().GoToUrl(
        _URI + "games/listteamsforgame");

    var page = new ListTeamsForGame_PO(
        _driver, _output);

    page.SearchTeams("NonExistingCaptain", "Basketball");

    Assert.True(page.CheckNoTeamsFound());
}

[Fact]
public void CheckMultipleTeamSelection()
{
    Perform_login("ana@alu.uclm.es", "OtherPass12$");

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
    }

    
}

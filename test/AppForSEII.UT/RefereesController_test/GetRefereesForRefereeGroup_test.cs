using AppForSEII.API.Controllers;
using AppForSEII.API.DTOs.RefereeDTOs;

namespace AppForSEII.UT.RefereesController_test;

public class GetRefereesForRefereeGroup_test : AppForSEII4SqliteUT
{
    private readonly Sport _football;
    private readonly Sport _basketball;
    private readonly Game _gameOne;
    private readonly Game _gameTwo;
    private readonly Game _basketballGame;
    private readonly Referee _alex;
    private readonly Referee _morgan;
    private readonly Referee _sam;

    private const string ResponsibleId = "responsible-user";

    public GetRefereesForRefereeGroup_test()
    {
        _football = new Sport(
            "Test Football", 11, 2, 2, "Test football", "Test rules");

        _basketball = new Sport(
            "Test Basketball", 5, 2, 2, "Test basketball", "Test rules");

        _context.Sports.AddRange(_football, _basketball);
        _context.SaveChanges();

        var responsible = new ApplicationUser(
            ResponsibleId,
            "Alex",
            "Manager",
            "manager@test.es",
            new DateOnly(1990, 1, 1),
            36,
            Gender.Other);

        _context.ApplicationUsers.Add(responsible);
        _context.SaveChanges();

        _gameOne = new Game
        {
            Name = "Test Football Game One",
            Date = DateTime.Today.AddDays(10),
            Place = "Central Stadium",
            SportId = _football.Id,
            Sport = _football,
            ResponsibleId = responsible.Id,
            Responsible = responsible
        };

        _gameTwo = new Game
        {
            Name = "Test Football Game Two",
            Date = DateTime.Today.AddDays(20),
            Place = "Central Stadium",
            SportId = _football.Id,
            Sport = _football,
            ResponsibleId = responsible.Id,
            Responsible = responsible
        };

        _basketballGame = new Game
        {
            Name = "Test Basketball Game",
            Date = DateTime.Today.AddDays(25),
            Place = "Sports Hall",
            SportId = _basketball.Id,
            Sport = _basketball,
            ResponsibleId = responsible.Id,
            Responsible = responsible
        };

        var gameWithGroup = new Game
        {
            Name = "Test Football Game With Group",
            Date = DateTime.Today.AddDays(30),
            Place = "Central Stadium",
            SportId = _football.Id,
            Sport = _football,
            ResponsibleId = responsible.Id,
            Responsible = responsible
        };

        var pastGame = new Game
        {
            Name = "Test Past Football Game",
            Date = DateTime.Today.AddDays(-10),
            Place = "Central Stadium",
            SportId = _football.Id,
            Sport = _football,
            ResponsibleId = responsible.Id,
            Responsible = responsible
        };

        _context.Games.AddRange(_gameOne, _gameTwo, _basketballGame, gameWithGroup, pastGame);
        _context.SaveChanges();

        _alex = new Referee(
            "ref-alex", "Alex", "Referee", "alex.referee@test.es",
            _football.Id, 4, 3)
        {
            BirthDate = new DateOnly(1995, 1, 1),
            Age = 31,
            Gender = Gender.Other,
            Sport = _football
        };

        _morgan = new Referee(
            "ref-morgan", "Morgan", "Referee", "morgan.referee@test.es",
            _football.Id, 3, 1)
        {
            BirthDate = new DateOnly(1995, 1, 1),
            Age = 31,
            Gender = Gender.Other,
            Sport = _football
        };

        _sam = new Referee(
            "ref-sam", "Sam", "Referee", "sam.referee@test.es",
            _football.Id, 5, 6)
        {
            BirthDate = new DateOnly(1995, 1, 1),
            Age = 31,
            Gender = Gender.Other,
            Sport = _football
        };

        var busyReferee = new Referee(
            "ref-busy", "Jamie", "Busy", "jamie.busy@test.es",
            _football.Id, 2, 4)
        {
            BirthDate = new DateOnly(1995, 1, 1),
            Age = 31,
            Gender = Gender.Other,
            Sport = _football
        };

        var basketballReferee = new Referee(
            "ref-basketball", "Casey", "Basketball", "casey.basketball@test.es",
            _basketball.Id, 4, 5)
        {
            BirthDate = new DateOnly(1995, 1, 1),
            Age = 31,
            Gender = Gender.Other,
            Sport = _basketball
        };

        var refereeWithoutExperience = new Referee(
            "ref-no-experience", "Taylor", "Referee", "taylor.referee@test.es",
            _football.Id, 3, 0)
        {
            BirthDate = new DateOnly(1995, 1, 1),
            Age = 31,
            Gender = Gender.Other,
            Sport = _football
        };

        _context.Referees.AddRange(
            _alex, _morgan, _sam, busyReferee, basketballReferee,
            refereeWithoutExperience);
        _context.SaveChanges();

        var refereeGroup = new RefereeGroup(
            gameWithGroup,
            "BusyGroup",
            "Test group description",
            "Test group rules");

        _context.RefereeGroups.Add(refereeGroup);
        _context.SaveChanges();

        _context.RefereeAssignments.Add(new RefereeAssignedTo(
            refereeGroup.Id,
            busyReferee.Id,
            "Main referee",
            "Leads the referee group"));
        _context.SaveChanges();
    }

    private RefereesController CreateController()
    {
        return new RefereesController(
            _context,
            new Mock<ILogger<RefereesController>>().Object);
    }

    [Fact]
    [Trait("LevelTesting", "Unit Testing")]
    [Trait("Database", "WithoutFixture")]
    public async Task GetRefereesForRefereeGroup_MinimumYearsIsBelowOne_BadRequest()
    {
        // Arrange
        var controller = CreateController();

        // Act
        var result = await controller.GetRefereesForRefereeGroup(
            ResponsibleId,
            minYearsRefereeing: 0);

        // Assert
        var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
        var problemDetails = Assert.IsType<ValidationProblemDetails>(badRequest.Value);
        Assert.Equal("Years refereeing must be at least 1.",
            problemDetails.Errors.First().Value[0]);
    }

    [Fact]
    [Trait("LevelTesting", "Unit Testing")]
    [Trait("Database", "WithoutFixture")]
    public async Task GetRefereesForRefereeGroup_SportNameDoesNotExist_NotFound()
    {
        // Arrange
        var controller = CreateController();

        // Act
        var result = await controller.GetRefereesForRefereeGroup(
            ResponsibleId,
            sportName: "Unknown Sport");

        // Assert
        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    [Trait("LevelTesting", "Unit Testing")]
    [Trait("Database", "WithoutFixture")]
    public async Task GetRefereesForRefereeGroup_NoFilters_ReturnsAllEligibleGamesAndAvailableReferees()
    {
        // Arrange
        var controller = CreateController();

        var expected = new List<RefereesForRefereeGroupDTO>
        {
            new(
                _basketballGame.Id,
                _basketballGame.Name,
                _basketballGame.Date,
                _basketballGame.Place,
                _basketball.Name,
                _basketball.NumberOfReferees,
                new List<RefereeForRefereeGroupDTO>
                {
                    new("ref-basketball", "Casey", "Basketball", 4, 5)
                }),
            new(
                _gameTwo.Id,
                _gameTwo.Name,
                _gameTwo.Date,
                _gameTwo.Place,
                _football.Name,
                _football.NumberOfReferees,
                new List<RefereeForRefereeGroupDTO>
                {
                    new(_alex.Id, _alex.Name, _alex.Surname, _alex.Rating, _alex.YearsRefereeing),
                    new(_morgan.Id, _morgan.Name, _morgan.Surname, _morgan.Rating, _morgan.YearsRefereeing),
                    new(_sam.Id, _sam.Name, _sam.Surname, _sam.Rating, _sam.YearsRefereeing)
                }),
            new(
                _gameOne.Id,
                _gameOne.Name,
                _gameOne.Date,
                _gameOne.Place,
                _football.Name,
                _football.NumberOfReferees,
                new List<RefereeForRefereeGroupDTO>
                {
                    new(_alex.Id, _alex.Name, _alex.Surname, _alex.Rating, _alex.YearsRefereeing),
                    new(_morgan.Id, _morgan.Name, _morgan.Surname, _morgan.Rating, _morgan.YearsRefereeing),
                    new(_sam.Id, _sam.Name, _sam.Surname, _sam.Rating, _sam.YearsRefereeing)
                })
        };

        // Act
        var result = await controller.GetRefereesForRefereeGroup(ResponsibleId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var actual = Assert.IsType<List<RefereesForRefereeGroupDTO>>(okResult.Value);
        Assert.Equal(expected, actual);
    }

    [Fact]
    [Trait("LevelTesting", "Unit Testing")]
    [Trait("Database", "WithoutFixture")]
    public async Task GetRefereesForRefereeGroup_BasketballFilter_ReturnsBasketballGameAndReferee()
    {
        // Arrange
        var controller = CreateController();
        var expected = new List<RefereesForRefereeGroupDTO>
        {
            new(
                _basketballGame.Id,
                _basketballGame.Name,
                _basketballGame.Date,
                _basketballGame.Place,
                _basketball.Name,
                _basketball.NumberOfReferees,
                new List<RefereeForRefereeGroupDTO>
                {
                    new("ref-basketball", "Casey", "Basketball", 4, 5)
                })
        };

        // Act
        var result = await controller.GetRefereesForRefereeGroup(
            ResponsibleId,
            sportName: _basketball.Name);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var actual = Assert.IsType<List<RefereesForRefereeGroupDTO>>(okResult.Value);
        Assert.Equal(expected, actual);
    }

    [Fact]
    [Trait("LevelTesting", "Unit Testing")]
    [Trait("Database", "WithoutFixture")]
    public async Task GetRefereesForRefereeGroup_SportAndMinimumYearsProvided_ReturnsMatchingReferees()
    {
        // Arrange
        var controller = CreateController();

        var expected = new List<RefereesForRefereeGroupDTO>
        {
            new(
            _gameTwo.Id,
            _gameTwo.Name,
            _gameTwo.Date,
            _gameTwo.Place,
            _football.Name,
            _football.NumberOfReferees,
            new List<RefereeForRefereeGroupDTO>
            {
                new(_sam.Id, _sam.Name, _sam.Surname, _sam.Rating, _sam.YearsRefereeing)
            }),
            new(
                _gameOne.Id,
                _gameOne.Name,
                _gameOne.Date,
                _gameOne.Place,
                _football.Name,
                _football.NumberOfReferees,
                new List<RefereeForRefereeGroupDTO>
                {
                    new(_sam.Id, _sam.Name, _sam.Surname, _sam.Rating, _sam.YearsRefereeing)
                })
        };

        // Act
        var result = await controller.GetRefereesForRefereeGroup(
            ResponsibleId,
            _football.Name,
            minYearsRefereeing: 4);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var actual = Assert.IsType<List<RefereesForRefereeGroupDTO>>(okResult.Value);
        Assert.Equal(expected, actual);
    }

    [Fact]
    [Trait("LevelTesting", "Unit Testing")]
    [Trait("Database", "WithoutFixture")]
    public async Task GetRefereesForRefereeGroup_MinimumYearsIsOne_ReturnsAllAvailableReferees()
    {
        // Arrange
        var controller = CreateController();

        var expected = new List<RefereesForRefereeGroupDTO>
        {
            new(
                _basketballGame.Id,
                _basketballGame.Name,
                _basketballGame.Date,
                _basketballGame.Place,
                _basketball.Name,
                _basketball.NumberOfReferees,
                new List<RefereeForRefereeGroupDTO>
                {
                    new("ref-basketball", "Casey", "Basketball", 4, 5)
                }),
            new(
            _gameTwo.Id,
            _gameTwo.Name,
            _gameTwo.Date,
            _gameTwo.Place,
            _football.Name,
            _football.NumberOfReferees,
            new List<RefereeForRefereeGroupDTO>
            {
                new(_alex.Id, _alex.Name, _alex.Surname, _alex.Rating, _alex.YearsRefereeing),
                new(_morgan.Id, _morgan.Name, _morgan.Surname, _morgan.Rating, _morgan.YearsRefereeing),
                new(_sam.Id, _sam.Name, _sam.Surname, _sam.Rating, _sam.YearsRefereeing)
            }),
            new(
                _gameOne.Id,
                _gameOne.Name,
                _gameOne.Date,
                _gameOne.Place,
                _football.Name,
                _football.NumberOfReferees,
                new List<RefereeForRefereeGroupDTO>
                {
                    new(_alex.Id, _alex.Name, _alex.Surname, _alex.Rating, _alex.YearsRefereeing),
                    new(_morgan.Id, _morgan.Name, _morgan.Surname, _morgan.Rating, _morgan.YearsRefereeing),
                    new(_sam.Id, _sam.Name, _sam.Surname, _sam.Rating, _sam.YearsRefereeing)
                })
        };

        // Act
        var result = await controller.GetRefereesForRefereeGroup(
            ResponsibleId,
            minYearsRefereeing: 1);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var actual = Assert.IsType<List<RefereesForRefereeGroupDTO>>(okResult.Value);
        Assert.Equal(expected, actual);
    }

    [Fact]
    [Trait("LevelTesting", "Unit Testing")]
    [Trait("Database", "WithoutFixture")]
    public async Task GetRefereesForRefereeGroup_NoRefereesMeetMinimumYears_ReturnsGamesWithoutReferees()
    {
        // Arrange
        var controller = CreateController();
        var expected = new List<RefereesForRefereeGroupDTO>
        {
            new(
                _gameTwo.Id,
                _gameTwo.Name,
                _gameTwo.Date,
                _gameTwo.Place,
                _football.Name,
                _football.NumberOfReferees,
                new List<RefereeForRefereeGroupDTO>()),
            new(
                _gameOne.Id,
                _gameOne.Name,
                _gameOne.Date,
                _gameOne.Place,
                _football.Name,
                _football.NumberOfReferees,
                new List<RefereeForRefereeGroupDTO>())
        };

        // Act
        var result = await controller.GetRefereesForRefereeGroup(
            ResponsibleId,
            _football.Name,
            minYearsRefereeing: 7);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var actual = Assert.IsType<List<RefereesForRefereeGroupDTO>>(okResult.Value);
        Assert.Equal(expected, actual);
    }
}

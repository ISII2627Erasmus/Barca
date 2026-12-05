using System.Diagnostics;

namespace AppForSEII.MAUI.Services;

public enum TeamSide
{
    Home,
    Away
}

// One entry per tap, so Undo always removes the last action.
public record ScoreAction(TeamSide Side, int Points, TimeSpan MatchTime);

// The score lives only on this device; nothing is sent to the API.
public class RefereeMatchState
{
    private readonly Stopwatch _clock = new();
    private TimeSpan _clockOffset = TimeSpan.Zero;

    public int GameId { get; private set; }
    public string HomeName { get; private set; } = "Home";
    public string AwayName { get; private set; } = "Away";
    public int HomeScore { get; private set; }
    public int AwayScore { get; private set; }
    public bool IsFinished { get; private set; }
    public List<ScoreAction> History { get; } = new();

    public bool IsRunning => _clock.IsRunning;
    public bool HasStarted => IsRunning || Elapsed > TimeSpan.Zero || History.Count > 0;
    public TimeSpan Elapsed => _clockOffset + _clock.Elapsed;

    // Starts a new match, or keeps the current one if the referee comes back to the same game.
    public void Load(int gameId, string homeName, string awayName)
    {
        if (GameId == gameId && !IsFinished)
            return;

        GameId = gameId;
        HomeName = homeName;
        AwayName = awayName;
        HomeScore = 0;
        AwayScore = 0;
        IsFinished = false;
        History.Clear();
        _clock.Reset();
        _clockOffset = TimeSpan.Zero;
    }

    public void AddPoint(TeamSide side, int points = 1)
    {
        if (IsFinished)
            return;

        if (side == TeamSide.Home) HomeScore += points;
        else AwayScore += points;

        History.Add(new ScoreAction(side, points, Elapsed));
    }

    public ScoreAction? Undo()
    {
        if (IsFinished || History.Count == 0)
            return null;

        var last = History[^1];
        History.RemoveAt(History.Count - 1);

        if (last.Side == TeamSide.Home) HomeScore -= last.Points;
        else AwayScore -= last.Points;

        return last;
    }

    public void ToggleClock()
    {
        if (IsFinished)
            return;

        if (_clock.IsRunning) _clock.Stop();
        else _clock.Start();
    }

    public void End()
    {
        _clock.Stop();
        IsFinished = true;
    }

    public string NameOf(TeamSide side) => side == TeamSide.Home ? HomeName : AwayName;
}
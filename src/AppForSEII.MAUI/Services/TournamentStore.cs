using AppForSEII.MAUI.Models;

namespace AppForSEII.MAUI.Services;

// POST api/Games needs a signed-in user, so hosted tournaments and referee assignments are kept in the app.
public class TournamentStore
{
    public List<HostedTournament> Tournaments { get; } = new();

    // Key = game id, value = assigned referee group.
    public Dictionary<int, RefereeGroupInfo> AssignedReferees { get; } = new();

    public HostedTournament Publish(HostedTournament tournament)
    {
        tournament.Id = Tournaments.Count + 1;
        Tournaments.Add(tournament);
        return tournament;
    }
}

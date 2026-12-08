using AppForSEII.MAUI.Models;
using System.Text.Json;
using Microsoft.Maui.Storage;

namespace AppForSEII.MAUI.Services;

// POST api/Games needs a signed-in user, so hosted tournaments and referee assignments are kept in the app.
public class TournamentStore
{
    public List<HostedTournament> Tournaments { get; } = new();
    private static string CachePath =>
    Path.Combine(FileSystem.AppDataDirectory,
        "tournaments_cache.json");

    public TournamentStore()
    {
        LoadCache();
    }

    // Key = game id, value = assigned referee group.
    public Dictionary<int, RefereeGroupInfo> AssignedReferees { get; } = new();
    private void LoadCache()
    {
        try
        {
            if (!File.Exists(CachePath))
                return;

            var json = File.ReadAllText(CachePath);

            var saved = JsonSerializer
                .Deserialize<List<HostedTournament>>(json);

            if (saved != null)
                Tournaments.AddRange(saved);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(
                $"[Tournament Cache] {ex.Message}");
        }
    }
private void SaveCache()
{
    try
    {
        var json = JsonSerializer.Serialize(Tournaments);
        File.WriteAllText(CachePath, json);
    }
    catch (Exception ex)
    {
        System.Diagnostics.Debug.WriteLine(
            $"[Tournament Cache] {ex.Message}");
    }
}

public HostedTournament Publish(HostedTournament tournament)
{
    tournament.Id = Tournaments.Count + 1;
    Tournaments.Add(tournament);
    SaveCache();
    return tournament;
}
}

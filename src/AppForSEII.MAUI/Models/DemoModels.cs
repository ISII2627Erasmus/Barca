namespace AppForSEII.MAUI.Models;

// Data that only exists in the app (the API has no endpoint for it), taken from the Figma prototype.
public record RefereeGroupInfo(int Id, string Name, string SportName, int NumberOfReferees, string Experience, string NextAvailable);

public record DiscoverTeamInfo(int Id, string Name, string SportName, string Level, string Schedule);

public class HostedTournament
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string SportName { get; set; } = "Basketball";
    public DateTime Date { get; set; } = DateTime.Today.AddDays(7);
    public TimeOnly StartTime { get; set; } = new(10, 0);
    public string Location { get; set; } = string.Empty;
    public List<TeamForGameDTO> Teams { get; set; } = new();
    public RefereeGroupInfo? RefereeGroup { get; set; }
    public List<string> RefereeRoles { get; set; } = new();

    public DateTime StartsAt => Date.Date + StartTime.ToTimeSpan();
}

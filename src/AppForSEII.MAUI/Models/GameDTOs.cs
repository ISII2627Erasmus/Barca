namespace AppForSEII.MAUI.Models;

public class InvitedTeamDTO
{
    public int TeamId { get; set; }
    public string TeamName { get; set; } = string.Empty;
    public string CaptainName { get; set; } = string.Empty;
    public string CaptainSurname { get; set; } = string.Empty;
    public int NumberOfMembers { get; set; }
    public int MinAge { get; set; }
    public int MaxAge { get; set; }
    public string SportName { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}

public class GetGameDTO
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public string Place { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string SportName { get; set; } = string.Empty;
    public List<InvitedTeamDTO> InvitedTeams { get; set; } = new();
}

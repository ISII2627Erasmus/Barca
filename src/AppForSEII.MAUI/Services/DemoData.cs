using AppForSEII.MAUI.Models;

namespace AppForSEII.MAUI.Services;

public static class DemoData
{
    public static readonly List<RefereeGroupInfo> RefereeGroups = new()
    {
        new(1, "Castilla Officials", "Basketball", 3, "10+ years", "This weekend"),
        new(2, "Fair Play Crew", "Football", 5, "7 years", "This weekend"),
        new(3, "Court Masters", "Futsal", 3, "5 years", "Next week")
    };

    public static readonly List<DiscoverTeamInfo> DiscoverTeams = new()
    {
        new(1, "Albacete Comets", "Basketball", "Intermediate", "Tuesdays & Saturdays"),
        new(2, "Castilla North", "Basketball", "Advanced", "Weekend league"),
        new(3, "La Mancha Five", "Futsal", "Intermediate", "Thursday evenings")
    };

    public static readonly string[] RefereeRoles = { "Main Referee", "Line Referee", "Assistant Referee" };

    public static readonly string[] Sports = { "Basketball", "Football", "Futsal" };
}

using AppForSEII.MAUI.Models;

namespace AppForSEII.MAUI.Services;

// HCI challenge C4 "Closing the Gulfs": keeps the state of one published tournament
// (invitations + referee) so the organizer can see what happens next.
// The API has no invitation endpoints, so everything is local demo data held in memory.

public enum InvitationStatus { Pending, Accepted, Declined }

public enum TournamentReadiness { WaitingForResponses, ActionNeeded, ReadyToStart }

public class TrackedTeam
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string CaptainName { get; init; } = string.Empty;
    public InvitationStatus Status { get; set; } = InvitationStatus.Pending;
    public DateTime? LastReminder { get; set; }
}

public record TrackerEvent(DateTime Time, string Text);

public class TournamentTrackerState
{
    public string Name => "Albacete Autumn Cup";
    public string SportName => "Basketball";
    public string Location => "University Sports Center";
    public DateTime StartsAt { get; private set; }

    // Number of team slots in the tournament.
    public int Slots => 4;

    public List<TrackedTeam> Teams { get; } = new();

    // Teams the organizer can invite when someone declines.
    public List<TrackedTeam> AvailableTeams { get; } = new();

    public RefereeGroupInfo RefereeGroup { get; } =
        DemoData.RefereeGroups.First(g => g.Name == "Castilla Officials");

    public bool RefereeAssigned { get; private set; }

    // Newest first, shown as "Recent activity".
    public List<TrackerEvent> Activity { get; } = new();

    // Pages subscribe to redraw when the state changes.
    public event Action? Changed;

    private int nextId;

    public TournamentTrackerState() => Reset();

    // ----- What the page shows (gulf of evaluation) -----

    public int AcceptedCount => Teams.Count(t => t.Status == InvitationStatus.Accepted);
    public int PendingCount => Teams.Count(t => t.Status == InvitationStatus.Pending);
    public IEnumerable<TrackedTeam> DeclinedTeams => Teams.Where(t => t.Status == InvitationStatus.Declined);
    public bool AllAccepted => AcceptedCount == Slots;

    public TournamentReadiness Readiness
    {
        get
        {
            if (AllAccepted && RefereeAssigned) return TournamentReadiness.ReadyToStart;
            if (DeclinedTeams.Any() || (AllAccepted && !RefereeAssigned)) return TournamentReadiness.ActionNeeded;
            return TournamentReadiness.WaitingForResponses;
        }
    }

    // One sentence that tells the organizer what to do next (gulf of execution).
    public string NextStep
    {
        get
        {
            var declined = DeclinedTeams.FirstOrDefault();
            if (declined != null)
                return $"{declined.Name} declined. Invite another team to fill the free slot.";
            if (AllAccepted && !RefereeAssigned)
                return "All teams accepted. Assign a referee group to finish the set-up.";
            if (Readiness == TournamentReadiness.ReadyToStart)
                return "All teams accepted and a referee group is assigned. You can start the tournament.";
            return PendingCount == 1
                ? "1 team has not answered yet. You can send a reminder."
                : $"{PendingCount} teams have not answered yet. You can send them a reminder.";
        }
    }

    // ----- Organizer actions (gulf of execution) -----

    public string Remind(TrackedTeam team)
    {
        team.LastReminder = DateTime.Now;
        return Log($"Reminder sent to {team.Name}.");
    }

    // Replaces a declined team with a new pending invitation.
    public string InviteInstead(TrackedTeam declined, TrackedTeam newTeam)
    {
        var index = Teams.IndexOf(declined);
        if (index < 0 || !AvailableTeams.Remove(newTeam)) return string.Empty;

        newTeam.Status = InvitationStatus.Pending;
        Teams[index] = newTeam;
        return Log($"{newTeam.Name} invited instead of {declined.Name}.");
    }

    public string AssignReferee()
    {
        RefereeAssigned = true;
        return Log($"{RefereeGroup.Name} assigned as referee group.");
    }

    // ----- Demo only: simulate the answer of an invited team -----

    public string Respond(TrackedTeam team, bool accept)
    {
        team.Status = accept ? InvitationStatus.Accepted : InvitationStatus.Declined;
        return Log($"{team.Name} {(accept ? "accepted" : "declined")} the invitation.");
    }

    // Accepts the oldest pending invitation.
    public string SimulateNextResponse()
    {
        var team = Teams.FirstOrDefault(t => t.Status == InvitationStatus.Pending);
        return team == null ? "No pending invitations left." : Respond(team, accept: true);
    }

    public void Reset()
    {
        nextId = 0;
        var nextSaturday = DateTime.Today.AddDays(((int)DayOfWeek.Saturday - (int)DateTime.Today.DayOfWeek + 7) % 7 + 7);
        StartsAt = nextSaturday.AddHours(10);
        RefereeAssigned = false;
        Activity.Clear();

        Teams.Clear();
        Teams.Add(NewTeam("Albacete Comets", "Laura Martínez", InvitationStatus.Accepted));
        Teams.Add(NewTeam("Castilla North", "Diego Romero", InvitationStatus.Pending));
        Teams.Add(NewTeam("Hellín Hawks", "Sara Gil", InvitationStatus.Pending));
        Teams.Add(NewTeam("Villarrobledo Bulls", "Pablo Ortega", InvitationStatus.Declined));

        AvailableTeams.Clear();
        AvailableTeams.Add(NewTeam("La Roda Rockets", "Marta López", InvitationStatus.Pending));
        AvailableTeams.Add(NewTeam("Almansa Lynx", "Javier Ruiz", InvitationStatus.Pending));

        Activity.Add(new TrackerEvent(DateTime.Now, "Villarrobledo Bulls declined the invitation."));
        Activity.Add(new TrackerEvent(DateTime.Now.AddMinutes(-20), "Albacete Comets accepted the invitation."));
        Activity.Add(new TrackerEvent(DateTime.Now.AddMinutes(-45), "Tournament published and 4 teams invited."));
        Changed?.Invoke();
    }

    private TrackedTeam NewTeam(string name, string captain, InvitationStatus status) =>
        new() { Id = ++nextId, Name = name, CaptainName = captain, Status = status };

    private string Log(string text)
    {
        Activity.Insert(0, new TrackerEvent(DateTime.Now, text));
        Changed?.Invoke();
        return text;
    }
}

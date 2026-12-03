using AppForSEII.Web.API;

namespace AppForSEII.Web
{
    public class RefereeGroupStateContainer
    {
        public RefereeGroupDTO RefereeGroup { get; private set; } = new RefereeGroupDTO()
        {
            Name = string.Empty,
            RefereeAssignments = new List<RefereeAssignedToDTO>()
        };

        public bool IsSelected(RefereeForRefereeGroupDTO referee) =>
            RefereeGroup.RefereeAssignments.Any(assignment => assignment.RefereeId == referee.Id);

        public void AddRefereeToGroup(RefereeForRefereeGroupDTO referee)
        {
            if (!IsSelected(referee))
            {
                RefereeGroup.RefereeAssignments.Add(new RefereeAssignedToDTO()
                {
                    RefereeId = referee.Id,
                    RefereeName = referee.Name,
                    RefereeSurname = referee.Surname,
                    Rating = referee.Rating,
                    YearsRefereeing = referee.YearsRefereeing,
                    Role = string.Empty,
                    RoleDescription = string.Empty,
                    AcceptedAssignment = false
                });
            }
        }

        public void RemoveRefereeFromGroup(RefereeAssignedToDTO assignment)
        {
            RefereeGroup.RefereeAssignments.Remove(assignment);
        }

        public void ClearRefereeAssignments()
        {
            RefereeGroup.RefereeAssignments.Clear();
        }

        public void RefereeGroupProcessed()
        {
            RefereeGroup = new RefereeGroupDTO()
            {
                Name = string.Empty,
                RefereeAssignments = new List<RefereeAssignedToDTO>()
            };
        }
    }
}

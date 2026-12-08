DECLARE @GameId int = (
    SELECT Id FROM dbo.Games WHERE Name = 'Futsal League Match'
);
DECLARE @AitanaId nvarchar(450) = (
    SELECT Id FROM dbo.AspNetUsers WHERE Email = 'referee8@alu.uclm.es'
);
DECLARE @LucasId nvarchar(450) = (
    SELECT Id FROM dbo.AspNetUsers WHERE Email = 'referee9@alu.uclm.es'
);

IF @GameId IS NULL OR @AitanaId IS NULL OR @LucasId IS NULL
    THROW 50001, 'Required seeded Futsal game or referees were not found.', 1;

IF EXISTS (SELECT 1 FROM dbo.RefereeGroups WHERE GameId = @GameId AND Id <> 900)
    THROW 50003, 'The seeded Futsal game already has a referee group.', 1;

IF EXISTS (SELECT 1 FROM dbo.RefereeGroups WHERE Id = 900 AND Name <> 'UIT Test')
    THROW 50002, 'Referee group ID 900 is already used by another group.', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.RefereeGroups WHERE Id = 900)
BEGIN
    SET IDENTITY_INSERT dbo.RefereeGroups ON;
    INSERT INTO dbo.RefereeGroups (Id, Name, Description, Rules, GameId)
    VALUES (900, 'UIT Test', 'UI test referee group', 'Standard rules', @GameId);
    SET IDENTITY_INSERT dbo.RefereeGroups OFF;
END;

IF NOT EXISTS (SELECT 1 FROM dbo.RefereeAssignments WHERE RefereeGroupId = 900 AND RefereeId = @AitanaId)
    INSERT INTO dbo.RefereeAssignments (RefereeGroupId, RefereeId, AcceptedAssignment, Role, RoleDescription)
    VALUES (900, @AitanaId, 0, 'Referee', 'Main official');

IF NOT EXISTS (SELECT 1 FROM dbo.RefereeAssignments WHERE RefereeGroupId = 900 AND RefereeId = @LucasId)
    INSERT INTO dbo.RefereeAssignments (RefereeGroupId, RefereeId, AcceptedAssignment, Role, RoleDescription)
    VALUES (900, @LucasId, 0, 'Referee', 'Main official');

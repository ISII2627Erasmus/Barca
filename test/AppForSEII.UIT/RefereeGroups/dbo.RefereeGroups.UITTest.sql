DECLARE @GameId int = (
    SELECT Id FROM dbo.Games WHERE Name = 'Futsal League Match'
);
DECLARE @AitanaId nvarchar(450) = (
    SELECT Id FROM dbo.AspNetUsers WHERE Email = 'referee8@alu.uclm.es'
);
DECLARE @LucasId nvarchar(450) = (
    SELECT Id FROM dbo.AspNetUsers WHERE Email = 'referee9@alu.uclm.es'
);
DECLARE @PetraId nvarchar(450) = (
    SELECT Id FROM dbo.AspNetUsers WHERE Email = 'petra@alu.uclm.es'
);
DECLARE @FootballId int = (
    SELECT Id FROM dbo.Sports WHERE Name = 'Football'
);

IF @GameId IS NULL OR @AitanaId IS NULL OR @LucasId IS NULL
    THROW 50001, 'Required seeded Futsal game or referees were not found.', 1;

IF @PetraId IS NULL OR @FootballId IS NULL
    THROW 50004, 'Required seeded game owner or Football sport was not found.', 1;

IF EXISTS (SELECT 1 FROM dbo.RefereeGroups WHERE GameId = @GameId AND Id <> 900)
    THROW 50003, 'The seeded Futsal game already has a referee group.', 1;

IF EXISTS (SELECT 1 FROM dbo.RefereeGroups WHERE Id = 900 AND Name <> 'UIT Test')
    THROW 50002, 'Referee group ID 900 is already used by another group.', 1;

-- Remove a leftover UIT Test group created by an earlier test run with a generated ID.
DELETE a
FROM dbo.RefereeAssignments AS a
INNER JOIN dbo.RefereeGroups AS rg ON rg.Id = a.RefereeGroupId
WHERE rg.Name = 'UIT Test' AND rg.Id <> 900;

DELETE FROM dbo.RefereeGroups
WHERE Name = 'UIT Test' AND Id <> 900;

DECLARE @CreateGameId int = (
    SELECT Id FROM dbo.Games WHERE Name = 'UIT Create Group Test Game'
);

IF @CreateGameId IS NOT NULL
BEGIN
    DELETE a
    FROM dbo.RefereeAssignments AS a
    INNER JOIN dbo.RefereeGroups AS rg ON rg.Id = a.RefereeGroupId
    WHERE rg.GameId = @CreateGameId;

    DELETE FROM dbo.RefereeGroups WHERE GameId = @CreateGameId;

    UPDATE dbo.Games
    SET Date = DATEADD(day, 30, GETDATE()),
        Place = 'UIT Test Stadium',
        SportId = @FootballId,
        ResponsibleId = @PetraId
    WHERE Id = @CreateGameId;
END
ELSE
BEGIN
    INSERT INTO dbo.Games (Name, Date, Place, Description, SportId, ResponsibleId)
    VALUES (
        'UIT Create Group Test Game',
        DATEADD(day, 30, GETDATE()),
        'UIT Test Stadium',
        'Game used by referee group UI tests.',
        @FootballId,
        @PetraId
    );
END;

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

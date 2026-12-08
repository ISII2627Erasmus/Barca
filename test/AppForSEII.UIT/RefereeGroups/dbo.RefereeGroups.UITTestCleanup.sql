DELETE a
FROM dbo.RefereeAssignments AS a
INNER JOIN dbo.RefereeGroups AS rg ON rg.Id = a.RefereeGroupId
INNER JOIN dbo.Games AS g ON g.Id = rg.GameId
WHERE g.Name = 'UIT Create Group Test Game';

DELETE rg
FROM dbo.RefereeGroups AS rg
INNER JOIN dbo.Games AS g ON g.Id = rg.GameId
WHERE g.Name = 'UIT Create Group Test Game';

DELETE FROM dbo.RefereeAssignments
WHERE RefereeGroupId = 900;

DELETE FROM dbo.RefereeGroups
WHERE Id = 900 AND Name = 'UIT Test';

DELETE FROM dbo.Games
WHERE Name = 'UIT Create Group Test Game';

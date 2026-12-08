DELETE FROM dbo.RefereeAssignments
WHERE RefereeGroupId = 900;

DELETE FROM dbo.RefereeGroups
WHERE Id = 900 AND Name = 'UIT Test';

IF DB_NAME() <> 'AppForSEII_Web-26-27'
    OR @@SERVERNAME <> 'asus\SQLEXPRESS'
    THROW 50004, 'Unexpected database or server.', 1;
    SET XACT_ABORT ON;

BEGIN TRANSACTION;

IF OBJECT_ID('dbo.UITest_TeamsBackup', 'U') IS NULL
    OR OBJECT_ID('dbo.UITest_TeamInvitationsBackup', 'U') IS NULL
    OR OBJECT_ID('dbo.UITest_GameInvitationsBackup', 'U') IS NULL
    THROW 50002, 'UIT backup was not found.', 1;

IF EXISTS (SELECT 1 FROM dbo.Teams)
    THROW 50003, 'Teams table is not empty.', 1;

SET IDENTITY_INSERT dbo.Teams ON;

INSERT INTO dbo.Teams
    (Id, CaptainId, Description, MaxAge, MaxMembers,
     MinAge, Name, SportId)
SELECT Id, CaptainId, Description, MaxAge, MaxMembers,
       MinAge, Name, SportId
FROM dbo.UITest_TeamsBackup;

SET IDENTITY_INSERT dbo.Teams OFF;

INSERT INTO dbo.TeamInvitations
    (UserId, TeamId, InvitationAccepted, InvitationMessage)
SELECT UserId, TeamId, InvitationAccepted, InvitationMessage
FROM dbo.UITest_TeamInvitationsBackup;

INSERT INTO dbo.GameInvitations
    (TeamId, GameId, AcceptedGame, Message)
SELECT TeamId, GameId, AcceptedGame, Message
FROM dbo.UITest_GameInvitationsBackup;

DROP TABLE dbo.UITest_GameInvitationsBackup;
DROP TABLE dbo.UITest_TeamInvitationsBackup;
DROP TABLE dbo.UITest_TeamsBackup;

COMMIT TRANSACTION;
-- Replace the server name with your local SQL Server instance.
IF DB_NAME() <> 'AppForSEII_Web-26-27'
    OR @@SERVERNAME <> 'asus\SQLEXPRESS'
    THROW 50004, 'Unexpected database or server.', 1;
    SET XACT_ABORT ON;

BEGIN TRANSACTION;

IF OBJECT_ID('dbo.UITest_TeamsBackup', 'U') IS NOT NULL
    OR OBJECT_ID('dbo.UITest_TeamInvitationsBackup', 'U') IS NOT NULL
    OR OBJECT_ID('dbo.UITest_GameInvitationsBackup', 'U') IS NOT NULL
    THROW 50001, 'UIT backup already exists.', 1;

SELECT * INTO dbo.UITest_TeamsBackup
FROM dbo.Teams;

SELECT * INTO dbo.UITest_TeamInvitationsBackup
FROM dbo.TeamInvitations;

SELECT * INTO dbo.UITest_GameInvitationsBackup
FROM dbo.GameInvitations;

DELETE FROM dbo.GameInvitations;
DELETE FROM dbo.TeamInvitations;
DELETE FROM dbo.Teams;

COMMIT TRANSACTION;
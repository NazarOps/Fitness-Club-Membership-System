USE FitnessClubDatabase;
GO

CREATE OR ALTER VIEW dbo.v_UsersWithAccountAndRole
AS
SELECT
    u.UserID,
    u.FirstName,
    u.LastName,
    a.Email,
    r.Name AS Role
FROM dbo.[User] u
JOIN dbo.Account a ON a.UserID = u.UserID
JOIN dbo.Role r ON r.RoleID = a.RoleID;
GO

SELECT * FROM dbo.v_UsersWithAccountAndRole;

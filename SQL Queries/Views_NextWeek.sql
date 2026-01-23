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

CREATE OR ALTER VIEW dbo.v_UpcomingClassSchedule
AS
SELECT
    cs.ScheduleID,
    c.Name        AS ClassName,
    c.Description,
    c.Capacity,
    cs.StartTime,
    cs.EndTime
FROM dbo.ClassSchedule cs
JOIN dbo.Class c ON c.ClassID = cs.ClassID
WHERE cs.StartTime >= GETDATE();
GO


SELECT * FROM dbo.v_UsersWithAccountAndRole ORDER BY UserID;
SELECT * FROM dbo.v_UpcomingClassSchedule ORDER BY StartTime;
GO


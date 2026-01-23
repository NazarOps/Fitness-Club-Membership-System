USE FitnessClubDatabase;
GO  

-- shows all users with account, email and role
SELECT
    u.UserID,
    u.FirstName,
    u.LastName,
    a.Email,
    r.Name AS Role
FROM dbo.[User] u
JOIN dbo.Account a ON a.UserID = u.UserID
JOIN dbo.Role r ON r.RoleID = a.RoleID
ORDER BY u.UserID;

-- shows all users and their classes
SELECT
    u.UserID,
    u.FirstName,
    u.LastName,
    c.Name        AS ClassName,
    cs.StartTime,
    cs.EndTime
FROM dbo.[User] u
JOIN dbo.ClassEnrollment ce
    ON ce.UserID = u.UserID
JOIN dbo.ClassSchedule cs
    ON cs.ScheduleID = ce.ScheduleID
JOIN dbo.Class c
    ON c.ClassID = cs.ClassID
ORDER BY
    u.UserID,
    cs.StartTime;

SELECT
  u.UserID, u.FirstName, u.LastName,
  mt.Name AS MembershipType,
  m.StartDate, m.EndDate, m.IsActive
FROM dbo.[User] u
LEFT JOIN dbo.Membership m ON m.UserID = u.UserID AND m.IsActive = 1
LEFT JOIN dbo.MembershipType mt ON mt.MembershipTypeID = m.MembershipTypeID
ORDER BY u.UserID;

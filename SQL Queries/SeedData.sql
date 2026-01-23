--INSERT INTO Role (Name) VALUES ('Customer');
--INSERT INTO Role (Name) VALUES ('Staff');
--INSERT INTO Role (Name) VALUES ('Trainer');

--USE FitnessClubDatabase;

--INSERT INTO dbo.MembershipType (Name, AccessLevel)
--VALUES ('Basic', 'Gym'),
--       ('Premium', 'Gym + Classes'),
--       ('VIP', 'All Access');

USE FitnessClubDatabase;
GO

--SELECT UserID, FirstName, LastName
--FROM dbo.[User]
--ORDER BY UserID;



--INSERT INTO dbo.[User] (FirstName, LastName)
--VALUES
--('Jane','Doe'),
--('Alex','Smith'),
--('Emma','Brown'),
--('Liam','Johnson'),
--('Olivia','Davis');

--INSERT INTO dbo.Account (Email, PasswordHash, UserID, RoleID) VALUES
--('john@demo.se', 'HASH', 1, 1),
--('jane@demo.se', 'HASH', 2, 2),
--('alex@demo.se', 'HASH', 3, 3),
--('emma@demo.se', 'HASH', 4, 1),
--('liam@demo.se', 'HASH', 5, 1),
--('olivia@demo.se', 'HASH', 6, 3);

--INSERT INTO dbo.ClassSchedule (ClassID, StartTime, EndTime)
--VALUES
--(1, DATEADD(day, 1, DATEADD(hour, 18, CAST(GETDATE() AS datetime))),
--    DATEADD(day, 1, DATEADD(hour, 19, CAST(GETDATE() AS datetime)))),
--(2, DATEADD(day, 2, DATEADD(hour, 17, CAST(GETDATE() AS datetime))),
--    DATEADD(day, 2, DATEADD(hour, 18, CAST(GETDATE() AS datetime)))),
--(3, DATEADD(day, 3, DATEADD(hour, 16, CAST(GETDATE() AS datetime))),
--    DATEADD(day, 3, DATEADD(hour, 17, CAST(GETDATE() AS datetime))));

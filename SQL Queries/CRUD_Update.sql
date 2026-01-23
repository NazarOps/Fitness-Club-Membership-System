USE FitnessClubDatabase;
GO

/* ========= CRUD UPDATE – Exempel ========= */

/* 1) Uppdatera användarens namn */
UPDATE dbo.[User]
SET FirstName = 'Johnny',
    LastName  = 'Doe'
WHERE UserID = 1;
GO

/* 2) Uppdatera email på ett konto (måste vara unikt) */
UPDATE dbo.Account
SET Email = 'johnny@demo.se'
WHERE AccountID = 1;
GO

/* 3) Byta roll på ett konto (t.ex. Customer -> Staff) */
-- Byt till RoleID = 2 (förutsätter att 2 finns i Role-tabellen)
UPDATE dbo.Account
SET RoleID = 2
WHERE AccountID = 1;
GO

/* 4) Förläng aktivt medlemskap +30 dagar */
UPDATE dbo.Membership
SET EndDate = DATEADD(day, 30, EndDate)
WHERE UserID = 1 AND IsActive = 1;
GO

/* 5) Uppgradera medlemskap: inaktivera gammalt + skapa nytt (transaktion) */
BEGIN TRAN;

-- Inaktivera nuvarande
UPDATE dbo.Membership
SET IsActive = 0
WHERE UserID = 1 AND IsActive = 1;

-- Skapa nytt aktivt medlemskap (ex: MembershipTypeID = 2)
INSERT INTO dbo.Membership (UserID, MembershipTypeID, IsActive, StartDate, EndDate)
VALUES (1, 2, 1, CAST(GETDATE() AS date), DATEADD(month, 1, CAST(GETDATE() AS date)));

COMMIT;
GO

/* 6) Uppdatera utrustningsmängd (t.ex. om ni köper in fler) */
UPDATE dbo.Equipment
SET Amount = Amount + 2
WHERE EquipmentID = 1;
GO

/* 7) Ändra tid på ett schemalagt pass */
UPDATE dbo.ClassSchedule
SET StartTime = '2026-01-12T20:00:00',
    EndTime   = '2026-01-12T20:30:00'
WHERE ScheduleID = 1;
GO

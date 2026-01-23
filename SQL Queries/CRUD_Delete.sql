USE FitnessClubDatabase;
GO

/* ska raderas i denna ordning */

DELETE FROM dbo.UserRole;
DELETE FROM dbo.ClassEnrollment;
DELETE FROM dbo.ClassSchedule;
DELETE FROM dbo.Class;
DELETE FROM dbo.CheckIn;
DELETE FROM dbo.Payment;
DELETE FROM dbo.Membership;
DELETE FROM dbo.Account;
DELETE FROM dbo.[User];
DELETE FROM dbo.Role;
DELETE FROM dbo.MembershipType;
DELETE FROM dbo.Equipment;
GO

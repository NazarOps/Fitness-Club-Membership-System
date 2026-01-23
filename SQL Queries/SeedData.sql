/* ===== ROLES ===== */
INSERT INTO dbo.Role (Name)
VALUES ('Customer'), ('Staff'), ('Trainer');
GO

/* ===== MEMBERSHIP TYPES ===== */
INSERT INTO dbo.MembershipType (Name, AccessLevel)
VALUES ('Basic','Gym'),
       ('Premium','Gym + Classes'),
       ('VIP','All Access');
GO

/* ===== USERS (30) ===== */
INSERT INTO dbo.[User] (FirstName, LastName)
VALUES
('John','Doe'),
('Jane','Doe'),
('Alex','Smith'),
('Emma','Brown'),
('Liam','Johnson'),
('Olivia','Davis'),
('Noah','Miller'),
('Ava','Wilson'),
('Ethan','Moore'),
('Mia','Taylor'),
('Lucas','Andersson'),
('Maja','Nilsson'),
('William','Larsson'),
('Ella','Karlsson'),
('Hugo','Eriksson'),
('Alva','Johansson'),
('Arvid','Lindberg'),
('Vera','Persson'),
('Oscar','Svensson'),
('Elsa','Gustafsson'),
('Theo','Berg'),
('Saga','Holm'),
('Nils','Sandberg'),
('Agnes','Wallin'),
('Leo','Ström'),
('Freja','Norén'),
('Anton','Hedlund'),
('Ingrid','Lund'),
('Felix','Björk'),
('Tilda','Ek');
GO

/* ===== ACCOUNTS (30) 1 per UserID ===== */
/* OBS: kräver att Users ovan skapades och att UserID blir 1..30 */
INSERT INTO dbo.Account (Email, PasswordHash, UserID, RoleID)
VALUES
('john@demo.se',   'HASH', 1, 1),
('jane@demo.se',   'HASH', 2, 2),
('alex@demo.se',   'HASH', 3, 3),
('emma@demo.se',   'HASH', 4, 1),
('liam@demo.se',   'HASH', 5, 1),
('olivia@demo.se', 'HASH', 6, 3),
('noah@demo.se',   'HASH', 7, 1),
('ava@demo.se',    'HASH', 8, 1),
('ethan@demo.se',  'HASH', 9, 2),
('mia@demo.se',    'HASH', 10,1),
('lucas@demo.se',  'HASH', 11,1),
('maja@demo.se',   'HASH', 12,1),
('william@demo.se','HASH', 13,2),
('ella@demo.se',   'HASH', 14,1),
('hugo@demo.se',   'HASH', 15,1),
('alva@demo.se',   'HASH', 16,3),
('arvid@demo.se',  'HASH', 17,1),
('vera@demo.se',   'HASH', 18,1),
('oscar@demo.se',  'HASH', 19,1),
('elsa@demo.se',   'HASH', 20,1),
('theo@demo.se',   'HASH', 21,2),
('saga@demo.se',   'HASH', 22,1),
('nils@demo.se',   'HASH', 23,1),
('agnes@demo.se',  'HASH', 24,3),
('leo@demo.se',    'HASH', 25,1),
('freja@demo.se',  'HASH', 26,1),
('anton@demo.se',  'HASH', 27,1),
('ingrid@demo.se', 'HASH', 28,2),
('felix@demo.se',  'HASH', 29,1),
('tilda@demo.se',  'HASH', 30,1);
GO

/* ===== MEMBERSHIPS (30) ===== */
/* 1=Basic, 2=Premium, 3=VIP */
INSERT INTO dbo.Membership (UserID, MembershipTypeID, IsActive, StartDate, EndDate)
SELECT u.UserID,
       CASE WHEN u.UserID % 10 = 0 THEN 3
            WHEN u.UserID % 3 = 0 THEN 2
            ELSE 1 END,
       1,
       CAST(GETDATE() AS date),
       DATEADD(month, 1, CAST(GETDATE() AS date))
FROM dbo.[User] u;
GO

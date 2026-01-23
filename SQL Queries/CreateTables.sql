USE FitnessClubDatabase;
GO



--CREATE TABLE dbo.[User] (
--    UserID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_User PRIMARY KEY,
--    FirstName VARCHAR(30) NOT NULL,
--    LastName  VARCHAR(30) NOT NULL
--);
--GO


--CREATE TABLE dbo.Role (
--    RoleID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Role PRIMARY KEY,
--    Name VARCHAR(30) NOT NULL CONSTRAINT UQ_Role_Name UNIQUE
--);
--GO


--CREATE TABLE dbo.Account (
--    AccountID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Account PRIMARY KEY,
--    Email VARCHAR(60) NOT NULL,
--    PasswordHash VARCHAR(255) NOT NULL,
--    CreatedAt DATETIME NOT NULL CONSTRAINT DF_Account_CreatedAt DEFAULT (GETDATE()),
--    UserID INT NOT NULL,
--    RoleID INT NOT NULL,

--    CONSTRAINT UQ_Account_Email UNIQUE (Email),
--    CONSTRAINT UQ_Account_User UNIQUE (UserID),

--    CONSTRAINT FK_Account_User FOREIGN KEY (UserID) REFERENCES dbo.[User](UserID),
--    CONSTRAINT FK_Account_Role FOREIGN KEY (RoleID) REFERENCES dbo.Role(RoleID)
--);
--GO


--CREATE TABLE dbo.UserRole (
--    UserID INT NOT NULL,
--    RoleID INT NOT NULL,

--    CONSTRAINT PK_UserRole PRIMARY KEY (UserID, RoleID),
--    CONSTRAINT FK_UserRole_User FOREIGN KEY (UserID) REFERENCES dbo.[User](UserID),
--    CONSTRAINT FK_UserRole_Role FOREIGN KEY (RoleID) REFERENCES dbo.Role(RoleID)
--);
--GO


--CREATE TABLE dbo.MembershipType (
--    MembershipTypeID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_MembershipType PRIMARY KEY,
--    Name VARCHAR(30) NOT NULL,
--    AccessLevel VARCHAR(30) NOT NULL,

--    CONSTRAINT UQ_MembershipType_Name UNIQUE (Name)
--);
--GO


--CREATE TABLE dbo.Membership (
--    MembershipID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Membership PRIMARY KEY,
--    UserID INT NOT NULL,
--    MembershipTypeID INT NOT NULL,
--    IsActive BIT NOT NULL CONSTRAINT DF_Membership_IsActive DEFAULT (1),
--    StartDate DATE NOT NULL,
--    EndDate DATE NOT NULL,

--    CONSTRAINT FK_Membership_User FOREIGN KEY (UserID) REFERENCES dbo.[User](UserID),
--    CONSTRAINT FK_Membership_Type FOREIGN KEY (MembershipTypeID) REFERENCES dbo.MembershipType(MembershipTypeID),
--    CONSTRAINT CK_Membership_Dates CHECK (EndDate > StartDate)
--);
--GO


--CREATE TABLE dbo.Payment (
--    TransactionID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Payment PRIMARY KEY,
--    MembershipID INT NOT NULL,
--    TransactionDate DATE NOT NULL CONSTRAINT DF_Payment_TransactionDate DEFAULT (CAST(GETDATE() AS DATE)),
--    Amount INT NOT NULL,

--    CONSTRAINT FK_Payment_Membership FOREIGN KEY (MembershipID) REFERENCES dbo.Membership(MembershipID),
--    CONSTRAINT CK_Payment_Amount CHECK (Amount > 0)
--);
--GO


--CREATE TABLE dbo.Equipment (
--    EquipmentID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Equipment PRIMARY KEY,
--    Amount INT NOT NULL,
--    Brand VARCHAR(60) NOT NULL,

--    CONSTRAINT CK_Equipment_Amount CHECK (Amount >= 0)
--);
--GO


--CREATE TABLE dbo.CheckIn (
--    CheckInID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_CheckIn PRIMARY KEY,
--    UserID INT NOT NULL,
--    CheckInTime DATETIME NOT NULL CONSTRAINT DF_CheckIn_Time DEFAULT (GETDATE()),

--    CONSTRAINT FK_CheckIn_User FOREIGN KEY (UserID) REFERENCES dbo.[User](UserID)
--);
--GO


--CREATE TABLE dbo.Class (
--    ClassID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Class PRIMARY KEY,
--    Name VARCHAR(30) NOT NULL,
--    Description VARCHAR(60) NULL,
--    Capacity INT NOT NULL,

--    CONSTRAINT CK_Class_Capacity CHECK (Capacity > 0),
--    CONSTRAINT UQ_Class_Name UNIQUE (Name)
--);
--GO


--CREATE TABLE dbo.ClassSchedule (
--    ScheduleID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_ClassSchedule PRIMARY KEY,
--    ClassID INT NOT NULL,
--    StartTime DATETIME NOT NULL,
--    EndTime DATETIME NOT NULL,

--    CONSTRAINT FK_ClassSchedule_Class FOREIGN KEY (ClassID) REFERENCES dbo.Class(ClassID),
--    CONSTRAINT CK_ClassSchedule_Time CHECK (EndTime > StartTime)
--);
--GO


--CREATE TABLE dbo.ClassEnrollment (
--    ScheduleID INT NOT NULL,
--    UserID INT NOT NULL,
--    StartTime DATETIME NOT NULL,
--    EndTime DATETIME NOT NULL,

--    CONSTRAINT PK_ClassEnrollment PRIMARY KEY (ScheduleID, UserID),
--    CONSTRAINT FK_ClassEnrollment_Schedule FOREIGN KEY (ScheduleID) REFERENCES dbo.ClassSchedule(ScheduleID),
--    CONSTRAINT FK_ClassEnrollment_User FOREIGN KEY (UserID) REFERENCES dbo.[User](UserID),
--    CONSTRAINT CK_ClassEnrollment_Time CHECK (EndTime > StartTime)
--);
--GO

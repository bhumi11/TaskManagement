/* =====================================================================
   01_CreateDatabase.sql
   Creates TaskManagementDb with Users, Projects and TaskItems,
   their keys, constraints, indexes and some seed data.

   Run:  sqlcmd -S localhost -E -C -i src\TaskManagement.Api\Database\01_CreateDatabase.sql
   Safe to re-run: tables are dropped and recreated (seed data is reset).
   ===================================================================== */

-- 1. Create the database (only if it does not exist yet)
IF DB_ID('TaskManagementDb') IS NULL
    CREATE DATABASE TaskManagementDb;
GO

USE TaskManagementDb;
GO

-- 2. Drop tables if they exist, children first (because of the foreign keys)
DROP TABLE IF EXISTS dbo.TaskItems;
DROP TABLE IF EXISTS dbo.Projects;
DROP TABLE IF EXISTS dbo.Users;
GO

/* ---------------------------------------------------------------------
   3. Users
   - Id: primary key, IDENTITY = SQL Server generates 1, 2, 3...
   - Email: UNIQUE, so two users cannot share an email
   - Role: CHECK constraint allows only 'Admin' or 'User'
   - CreatedAt: DEFAULT fills it in automatically (UTC time)
   --------------------------------------------------------------------- */
CREATE TABLE dbo.Users
(
    Id           INT            IDENTITY(1,1) NOT NULL,
    FullName     NVARCHAR(100)  NOT NULL,
    Email        NVARCHAR(256)  NOT NULL,
    PasswordHash NVARCHAR(256)  NOT NULL,
    Role         NVARCHAR(20)   NOT NULL CONSTRAINT DF_Users_Role      DEFAULT ('User'),
    CreatedAt    DATETIME2      NOT NULL CONSTRAINT DF_Users_CreatedAt DEFAULT (SYSUTCDATETIME()),

    CONSTRAINT PK_Users       PRIMARY KEY (Id),
    CONSTRAINT UQ_Users_Email UNIQUE (Email),
    CONSTRAINT CK_Users_Role  CHECK (Role IN ('Admin', 'User'))
);
GO

/* ---------------------------------------------------------------------
   4. Projects
   - One User owns many Projects  ->  OwnerId is a foreign key to Users
   - Description is NULL-able (optional)
   --------------------------------------------------------------------- */
CREATE TABLE dbo.Projects
(
    Id          INT            IDENTITY(1,1) NOT NULL,
    Name        NVARCHAR(150)  NOT NULL,
    Description NVARCHAR(1000) NULL,
    OwnerId     INT            NOT NULL,
    CreatedAt   DATETIME2      NOT NULL CONSTRAINT DF_Projects_CreatedAt DEFAULT (SYSUTCDATETIME()),

    CONSTRAINT PK_Projects        PRIMARY KEY (Id),
    CONSTRAINT FK_Projects_Owner  FOREIGN KEY (OwnerId) REFERENCES dbo.Users (Id)
);
GO

/* ---------------------------------------------------------------------
   5. TaskItems  (not "Tasks": avoids a C# class named Task)
   - One Project has many Tasks  ->  ProjectId FK, ON DELETE CASCADE
     (deleting a project deletes its tasks)
   - One User can be assigned many Tasks -> AssignedToUserId FK, NULL allowed
   - Status / Priority limited to known values with CHECK constraints
   --------------------------------------------------------------------- */
CREATE TABLE dbo.TaskItems
(
    Id               INT            IDENTITY(1,1) NOT NULL,
    Title            NVARCHAR(200)  NOT NULL,
    Description      NVARCHAR(2000) NULL,
    Status           NVARCHAR(20)   NOT NULL CONSTRAINT DF_TaskItems_Status    DEFAULT ('Todo'),
    Priority         NVARCHAR(20)   NOT NULL CONSTRAINT DF_TaskItems_Priority  DEFAULT ('Medium'),
    DueDate          DATETIME2      NULL,
    ProjectId        INT            NOT NULL,
    AssignedToUserId INT            NULL,
    CreatedAt        DATETIME2      NOT NULL CONSTRAINT DF_TaskItems_CreatedAt DEFAULT (SYSUTCDATETIME()),

    CONSTRAINT PK_TaskItems              PRIMARY KEY (Id),
    CONSTRAINT FK_TaskItems_Project      FOREIGN KEY (ProjectId)        REFERENCES dbo.Projects (Id) ON DELETE CASCADE,
    CONSTRAINT FK_TaskItems_AssignedUser FOREIGN KEY (AssignedToUserId) REFERENCES dbo.Users (Id),
    CONSTRAINT CK_TaskItems_Status       CHECK (Status   IN ('Todo', 'InProgress', 'Done')),
    CONSTRAINT CK_TaskItems_Priority     CHECK (Priority IN ('Low', 'Medium', 'High'))
);
GO

-- 6. Indexes on foreign key columns (speed up joins and lookups)
CREATE INDEX IX_Projects_OwnerId           ON dbo.Projects  (OwnerId);
CREATE INDEX IX_TaskItems_ProjectId        ON dbo.TaskItems (ProjectId);
CREATE INDEX IX_TaskItems_AssignedToUserId ON dbo.TaskItems (AssignedToUserId);
GO

/* ---------------------------------------------------------------------
   7. Seed data
   Projects need an owner (OwnerId is NOT NULL), so one seed user is added.
   Its PasswordHash is a placeholder: this user CANNOT log in.
   Real users are created through the API in Step 12 (hashed passwords).
   --------------------------------------------------------------------- */
INSERT INTO dbo.Users (FullName, Email, PasswordHash, Role)
VALUES ('Seed Admin', 'seed.admin@example.com', 'SEED-PLACEHOLDER-NOT-A-REAL-HASH', 'Admin');

DECLARE @SeedUserId INT = SCOPE_IDENTITY();

INSERT INTO dbo.Projects (Name, Description, OwnerId)
VALUES ('Website Redesign', 'Refresh the company website',   @SeedUserId),
       ('Mobile App',       'First version of the mobile app', @SeedUserId),
       ('Internal Tools',   NULL,                              @SeedUserId);

INSERT INTO dbo.TaskItems (Title, Description, Status, Priority, DueDate, ProjectId, AssignedToUserId)
VALUES ('Create wireframes',     'Home and about pages',      'Done',       'High',   '2027-01-10', 1, @SeedUserId),
       ('Build landing page',    NULL,                        'InProgress', 'High',   '2027-01-20', 1, @SeedUserId),
       ('Write content',         'Copy for all pages',        'Todo',       'Medium', NULL,         1, NULL),
       ('Set up project',        'Create solution and repo',  'Done',       'Medium', '2027-01-05', 2, @SeedUserId),
       ('Login screen',          NULL,                        'Todo',       'High',   '2027-02-01', 2, NULL),
       ('List internal tools',   NULL,                        'Todo',       'Low',    NULL,         3, NULL);
GO

PRINT 'TaskManagementDb created and seeded.';
GO

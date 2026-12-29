-- Notes saved under the AI habit.
USE habitpaldb;
GO

IF OBJECT_ID(N'dbo.AiHabitNotes', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.AiHabitNotes
    (
        Id          INT IDENTITY(1,1) NOT NULL,
        Title       NVARCHAR(200)     NOT NULL,
        Description NVARCHAR(MAX)     NOT NULL,
        CreatedAt   DATETIME2(3)      NOT NULL
            CONSTRAINT DF_AiHabitNotes_CreatedAt DEFAULT SYSUTCDATETIME(),

        CONSTRAINT PK_AiHabitNotes PRIMARY KEY CLUSTERED (Id)
    );
END;
GO

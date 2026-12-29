-- Notes saved under the Spiritual habit.
USE habitpaldb;
GO

IF OBJECT_ID(N'dbo.SpiritualNotes', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.SpiritualNotes
    (
        Id          INT IDENTITY(1,1) NOT NULL,
        Category    NVARCHAR(50)      NOT NULL,
        Title       NVARCHAR(200)     NOT NULL,
        Description NVARCHAR(MAX)     NOT NULL,
        CreatedAt   DATETIME2(3)      NOT NULL
            CONSTRAINT DF_SpiritualNotes_CreatedAt DEFAULT SYSUTCDATETIME(),

        CONSTRAINT PK_SpiritualNotes PRIMARY KEY CLUSTERED (Id)
    );
END;
GO

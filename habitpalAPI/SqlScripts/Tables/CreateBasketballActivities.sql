-- Activities logged under the Basketball habit.
USE habitpaldb;
GO

IF OBJECT_ID(N'dbo.BasketballActivities', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.BasketballActivities
    (
        Id           INT IDENTITY(1,1) NOT NULL,
        ActivityType NVARCHAR(50)      NOT NULL,
        Description  NVARCHAR(200)     NOT NULL,
        ActivityDate DATE              NOT NULL,
        CreatedAt    DATETIME2(3)      NOT NULL
            CONSTRAINT DF_BasketballActivities_CreatedAt DEFAULT SYSUTCDATETIME(),

        CONSTRAINT PK_BasketballActivities PRIMARY KEY CLUSTERED (Id)
    );
END;
GO

-- Activities logged under the Modeling habit.
USE habitpaldb;
GO

IF OBJECT_ID(N'dbo.ModelingActivities', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ModelingActivities
    (
        Id           INT IDENTITY(1,1) NOT NULL,
        ActivityType NVARCHAR(50)      NOT NULL,
        Description  NVARCHAR(200)     NOT NULL,
        ActivityDate DATE              NOT NULL,
        CreatedAt    DATETIME2(3)      NOT NULL
            CONSTRAINT DF_ModelingActivities_CreatedAt DEFAULT SYSUTCDATETIME(),

        CONSTRAINT PK_ModelingActivities PRIMARY KEY CLUSTERED (Id)
    );
END;
GO

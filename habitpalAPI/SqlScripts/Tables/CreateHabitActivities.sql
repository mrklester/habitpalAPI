-- Activities for habits that don't have their own table, such as Egg Poultry, Motor, Games and Music.
-- Safe to run more than once.
-- Select the right database before running: habitpaldb on your computer, or the online one.

IF OBJECT_ID(N'dbo.HabitActivities', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.HabitActivities
    (
        Id           INT IDENTITY(1,1) NOT NULL,
        -- The habit's slug in the app, such as 'egg-poultry' or 'motor'.
        HabitSlug    NVARCHAR(50)      NOT NULL,
        ActivityType NVARCHAR(50)      NOT NULL,
        Description  NVARCHAR(200)     NOT NULL,
        ActivityDate DATE              NOT NULL,
        -- How much it helped, from 1 to 5. 0 means not rated yet.
        Impact       TINYINT           NOT NULL
            CONSTRAINT DF_HabitActivities_Impact DEFAULT 0
            CONSTRAINT CK_HabitActivities_Impact CHECK (Impact <= 5),
        CreatedAt    DATETIME2(3)      NOT NULL
            CONSTRAINT DF_HabitActivities_CreatedAt DEFAULT SYSUTCDATETIME(),

        CONSTRAINT PK_HabitActivities PRIMARY KEY CLUSTERED (Id),
        INDEX IX_HabitActivities_HabitSlug NONCLUSTERED (HabitSlug)
    );
END;
GO

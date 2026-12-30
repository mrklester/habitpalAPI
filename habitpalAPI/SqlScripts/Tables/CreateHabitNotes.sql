-- Notes for habits that don't have their own table, such as Elder and Programming.
-- Safe to run more than once.
-- Select the right database before running: habitpaldb on your computer, or the online one.

IF OBJECT_ID(N'dbo.HabitNotes', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.HabitNotes
    (
        Id          INT IDENTITY(1,1) NOT NULL,
        -- The habit's slug in the app, such as 'elder' or 'programming'.
        HabitSlug   NVARCHAR(50)      NOT NULL,
        -- NULL for habits without note categories.
        Category    NVARCHAR(50)      NULL,
        Title       NVARCHAR(200)     NOT NULL,
        Description NVARCHAR(MAX)     NOT NULL,
        -- How much it helped, from 1 to 5. 0 means not rated yet.
        Impact      TINYINT           NOT NULL
            CONSTRAINT DF_HabitNotes_Impact DEFAULT 0
            CONSTRAINT CK_HabitNotes_Impact CHECK (Impact <= 5),
        CreatedAt   DATETIME2(3)      NOT NULL
            CONSTRAINT DF_HabitNotes_CreatedAt DEFAULT SYSUTCDATETIME(),

        CONSTRAINT PK_HabitNotes PRIMARY KEY CLUSTERED (Id),
        INDEX IX_HabitNotes_HabitSlug NONCLUSTERED (HabitSlug)
    );
END;
GO

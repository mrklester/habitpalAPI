-- The goal of each habit. A habit has one goal at a time, or no row when it isn't set yet.
-- Safe to run more than once.
-- Select the right database before running: habitpaldb on your computer, or the online one.

IF OBJECT_ID(N'dbo.HabitGoals', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.HabitGoals
    (
        -- The habit's slug in the app, such as 'elder' or 'basketball'.
        HabitSlug NVARCHAR(50)  NOT NULL,
        Goal      NVARCHAR(200) NOT NULL,

        CONSTRAINT PK_HabitGoals PRIMARY KEY CLUSTERED (HabitSlug)
    );
END;
GO

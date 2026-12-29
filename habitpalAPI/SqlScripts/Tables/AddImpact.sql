-- Adds Impact to every note and activity: how much it helped, from 1 to 5. 0 means not rated yet.
-- Existing rows get 0. Safe to run more than once.
-- Select the right database before running: habitpaldb on your computer, or the online one.

IF COL_LENGTH(N'dbo.AiHabitNotes', N'Impact') IS NULL
    ALTER TABLE dbo.AiHabitNotes ADD Impact TINYINT NOT NULL
        CONSTRAINT DF_AiHabitNotes_Impact DEFAULT 0
        CONSTRAINT CK_AiHabitNotes_Impact CHECK (Impact <= 5);
GO

IF COL_LENGTH(N'dbo.SpiritualNotes', N'Impact') IS NULL
    ALTER TABLE dbo.SpiritualNotes ADD Impact TINYINT NOT NULL
        CONSTRAINT DF_SpiritualNotes_Impact DEFAULT 0
        CONSTRAINT CK_SpiritualNotes_Impact CHECK (Impact <= 5);
GO

IF COL_LENGTH(N'dbo.BookNotes', N'Impact') IS NULL
    ALTER TABLE dbo.BookNotes ADD Impact TINYINT NOT NULL
        CONSTRAINT DF_BookNotes_Impact DEFAULT 0
        CONSTRAINT CK_BookNotes_Impact CHECK (Impact <= 5);
GO

IF COL_LENGTH(N'dbo.ModelingActivities', N'Impact') IS NULL
    ALTER TABLE dbo.ModelingActivities ADD Impact TINYINT NOT NULL
        CONSTRAINT DF_ModelingActivities_Impact DEFAULT 0
        CONSTRAINT CK_ModelingActivities_Impact CHECK (Impact <= 5);
GO

IF COL_LENGTH(N'dbo.BasketballActivities', N'Impact') IS NULL
    ALTER TABLE dbo.BasketballActivities ADD Impact TINYINT NOT NULL
        CONSTRAINT DF_BasketballActivities_Impact DEFAULT 0
        CONSTRAINT CK_BasketballActivities_Impact CHECK (Impact <= 5);
GO

-- Books in the Reading habit, and the notes saved for each book.
USE habitpaldb;
GO

IF OBJECT_ID(N'dbo.Books', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Books
    (
        Id        INT IDENTITY(1,1) NOT NULL,
        Title     NVARCHAR(200)     NOT NULL,
        Author    NVARCHAR(100)     NOT NULL,
        LastPage  INT               NOT NULL,
        CreatedAt DATETIME2(3)      NOT NULL
            CONSTRAINT DF_Books_CreatedAt DEFAULT SYSUTCDATETIME(),

        CONSTRAINT PK_Books PRIMARY KEY CLUSTERED (Id)
    );
END;
GO

IF OBJECT_ID(N'dbo.BookNotes', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.BookNotes
    (
        Id          INT IDENTITY(1,1) NOT NULL,
        BookId      INT               NOT NULL,
        Title       NVARCHAR(200)     NOT NULL,
        Description NVARCHAR(MAX)     NOT NULL,
        CreatedAt   DATETIME2(3)      NOT NULL
            CONSTRAINT DF_BookNotes_CreatedAt DEFAULT SYSUTCDATETIME(),

        CONSTRAINT PK_BookNotes PRIMARY KEY CLUSTERED (Id),
        CONSTRAINT FK_BookNotes_Books FOREIGN KEY (BookId) REFERENCES dbo.Books (Id),
        INDEX IX_BookNotes_BookId NONCLUSTERED (BookId)
    );
END;
GO

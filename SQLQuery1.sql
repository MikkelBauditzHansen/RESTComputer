use Computer;
CREATE TABLE [dbo].[Computer] (
    [ID] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [Model] NVARCHAR(255) NULL,
    [Price] INT NOT NULL
);
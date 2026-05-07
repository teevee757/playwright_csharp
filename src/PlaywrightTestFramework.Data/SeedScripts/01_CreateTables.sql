-- 01_CreateTables.sql - Create test database tables

-- Create Users table
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Users]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Users] (
        [Id] NVARCHAR(450) NOT NULL PRIMARY KEY,
        [Username] NVARCHAR(100) NOT NULL UNIQUE,
        [Email] NVARCHAR(255) NOT NULL UNIQUE,
        [Password] NVARCHAR(255) NOT NULL,
        [FirstName] NVARCHAR(100) NOT NULL,
        [LastName] NVARCHAR(100) NOT NULL,
        [PhoneNumber] NVARCHAR(20) NULL,
        [DateOfBirth] DATETIME2 NULL,
        [Role] NVARCHAR(50) NOT NULL DEFAULT 'User',
        [IsActive] BIT NOT NULL DEFAULT 1,
        [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE()
    );
    
    CREATE INDEX IX_Users_Role ON [dbo].[Users]([Role]);
    CREATE INDEX IX_Users_IsActive ON [dbo].[Users]([IsActive]);
END
GO

-- Create Products table
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Products]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Products] (
        [Id] NVARCHAR(450) NOT NULL PRIMARY KEY,
        [Name] NVARCHAR(200) NOT NULL,
        [Description] NVARCHAR(1000) NULL,
        [Sku] NVARCHAR(50) NOT NULL UNIQUE,
        [Price] DECIMAL(18, 2) NOT NULL,
        [Category] NVARCHAR(100) NOT NULL,
        [StockQuantity] INT NOT NULL DEFAULT 0,
        [IsActive] BIT NOT NULL DEFAULT 1,
        [ImageUrl] NVARCHAR(500) NULL,
        [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE()
    );
    
    CREATE INDEX IX_Products_Category ON [dbo].[Products]([Category]);
    CREATE INDEX IX_Products_IsActive ON [dbo].[Products]([IsActive]);
    CREATE INDEX IX_Products_Price ON [dbo].[Products]([Price]);
END
GO

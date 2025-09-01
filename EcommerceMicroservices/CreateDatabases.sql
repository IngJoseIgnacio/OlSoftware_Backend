-- Create UserService Database
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'UserServiceDB')
CREATE DATABASE UserServiceDB;
GO

-- Create ProductService Database
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'ProductServiceDB')
CREATE DATABASE ProductServiceDB;
GO

USE UserServiceDB;
GO

-- Create Users Table
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Users' AND xtype='U')
CREATE TABLE Users (
    Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    Username NVARCHAR(50) NOT NULL UNIQUE,
    Email NVARCHAR(100) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(255) NOT NULL,
    Role NVARCHAR(20) NOT NULL DEFAULT 'User',
    FirstName NVARCHAR(50) NOT NULL,
    LastName NVARCHAR(50) NOT NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    UpdatedAt DATETIME2 NULL
);
GO

-- Create Indexes for Users Table
CREATE UNIQUE INDEX IX_Users_Username ON Users(Username) WHERE IsActive = 1;
CREATE UNIQUE INDEX IX_Users_Email ON Users(Email) WHERE IsActive = 1;
GO

USE ProductServiceDB;
GO

-- Create Products Table
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Products' AND xtype='U')
CREATE TABLE Products (
    Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    Name NVARCHAR(100) NOT NULL,
    Description NVARCHAR(500) NULL,
    Price DECIMAL(18,2) NOT NULL CHECK (Price >= 0),
    Category NVARCHAR(50) NOT NULL,
    Stock INT NOT NULL DEFAULT 0 CHECK (Stock >= 0),
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    UpdatedAt DATETIME2 NULL
);
GO

-- Create Indexes for Products Table
CREATE INDEX IX_Products_Name ON Products(Name) WHERE IsActive = 1;
CREATE INDEX IX_Products_Category ON Products(Category) WHERE IsActive = 1;
CREATE INDEX IX_Products_IsActive ON Products(IsActive);
GO

-- Insert Sample Data
USE UserServiceDB;
GO

-- Insert Admin User (password: Admin123!)
INSERT INTO Users (Username, Email, PasswordHash, Role, FirstName, LastName)
VALUES ('admin', 'admin@ecommerce.com', '$2a$11$rLcL5.8mQ7K3V2dQ2VZJZeXZ6XZ6XZ6XZ6XZ6XZ6XZ6XZ6XZ6XZ6', 'Admin', 'System', 'Administrator');

-- Insert Regular User (password: User123!)
INSERT INTO Users (Username, Email, PasswordHash, Role, FirstName, LastName)
VALUES ('user1', 'user1@ecommerce.com', '$2a$11$rLcL5.8mQ7K3V2dQ2VZJZeXZ6XZ6XZ6XZ6XZ6XZ6XZ6XZ6XZ6XZ6', 'User', 'John', 'Doe');
GO

USE ProductServiceDB;
GO

-- Insert Sample Products
INSERT INTO Products (Name, Description, Price, Category, Stock)
VALUES 
('Laptop Gaming', 'High-performance gaming laptop with RTX graphics', 1299.99, 'Electronics', 15),
('Wireless Headphones', 'Noise-cancelling wireless headphones', 199.99, 'Electronics', 30),
('Smartphone', 'Latest smartphone with AMOLED display', 899.99, 'Electronics', 25),
('Coffee Maker', 'Automatic coffee maker with timer', 89.99, 'Home Appliances', 40),
('Running Shoes', 'Comfortable running shoes for athletes', 79.99, 'Sports', 50);
GO

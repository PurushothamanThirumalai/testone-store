CREATE DATABASE TestoneDb;
GO
USE TestoneDb;
GO

CREATE TABLE Users (
    Id INT IDENTITY PRIMARY KEY,
    FullName NVARCHAR(120) NOT NULL,
    Email NVARCHAR(256) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(500) NOT NULL,
    CreatedAtUtc DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
);

CREATE TABLE Products (
    Id INT IDENTITY PRIMARY KEY,
    Name NVARCHAR(180) NOT NULL,
    Brand NVARCHAR(120) NOT NULL,
    Description NVARCHAR(1200) NULL,
    Price DECIMAL(10,2) NOT NULL CHECK (Price >= 0),
    ImageUrl NVARCHAR(1000) NULL,
    StockQuantity INT NOT NULL DEFAULT 0 CHECK (StockQuantity >= 0),
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAtUtc DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
);

CREATE TABLE Orders (
    Id INT IDENTITY PRIMARY KEY,
    UserId INT NOT NULL REFERENCES Users(Id),
    TotalAmount DECIMAL(10,2) NOT NULL,
    Status NVARCHAR(40) NOT NULL DEFAULT 'Pending',
    PaymentReference NVARCHAR(160) NULL,
    CreatedAtUtc DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
);

CREATE TABLE OrderItems (
    Id INT IDENTITY PRIMARY KEY,
    OrderId INT NOT NULL REFERENCES Orders(Id),
    ProductId INT NOT NULL REFERENCES Products(Id),
    ProductName NVARCHAR(180) NOT NULL,
    UnitPrice DECIMAL(10,2) NOT NULL,
    Quantity INT NOT NULL CHECK (Quantity > 0)
);

INSERT INTO Products (Name, Brand, Description, Price, ImageUrl, StockQuantity)
VALUES
('Whey Protein Concentrate 1 kg', 'Testone', 'Everyday whey protein. Confirm flavour and nutrition details before publishing.', 2499.00, 'https://placehold.co/600x600?text=Testone+Whey+1kg', 25),
('Whey Protein Isolate 1 kg', 'Testone', 'Lean protein option. Confirm ingredients and nutrition details before publishing.', 3299.00, 'https://placehold.co/600x600?text=Testone+Isolate', 15),
('Whey Protein 2 kg', 'Testone', 'Value-size whey protein pack. Confirm flavour and nutrition details before publishing.', 4499.00, 'https://placehold.co/600x600?text=Testone+Whey+2kg', 10);

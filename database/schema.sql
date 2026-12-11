CREATE TABLE dbo.Products
(
    Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Products PRIMARY KEY,
    Name nvarchar(200) NOT NULL,
    Description nvarchar(2000) NULL,
    Price decimal(18,2) NOT NULL,
    CONSTRAINT CK_Products_Price_Positive CHECK (Price > 0)
);
GO

CREATE TABLE dbo.SalesOrders
(
    Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_SalesOrders PRIMARY KEY,
    CustomerName nvarchar(200) NOT NULL,
    CreatedUtc datetime2(0) NOT NULL CONSTRAINT DF_SalesOrders_CreatedUtc DEFAULT SYSUTCDATETIME()
);
GO

CREATE TABLE dbo.SalesOrderItems
(
    Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_SalesOrderItems PRIMARY KEY,
    OrderId int NOT NULL,
    ProductId int NOT NULL,
    Quantity int NOT NULL,
    UnitPrice decimal(18,2) NOT NULL,
    CONSTRAINT FK_SalesOrderItems_SalesOrders
        FOREIGN KEY (OrderId) REFERENCES dbo.SalesOrders(Id),
    CONSTRAINT FK_SalesOrderItems_Products
        FOREIGN KEY (ProductId) REFERENCES dbo.Products(Id),
    CONSTRAINT CK_SalesOrderItems_Quantity_Positive CHECK (Quantity > 0),
    CONSTRAINT CK_SalesOrderItems_UnitPrice_Nonnegative CHECK (UnitPrice >= 0)
);
GO

CREATE INDEX IX_SalesOrderItems_OrderId ON dbo.SalesOrderItems(OrderId);
GO

INSERT INTO dbo.Products (Name, Description, Price)
VALUES
    (N'Example notebook', N'Sample catalog item', 4.99),
    (N'Example pen', N'Sample catalog item', 1.49);
GO

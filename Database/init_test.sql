IF DB_ID(N'PickupPointDB_Test') IS NULL
    CREATE DATABASE PickupPointDB_Test;
GO
USE PickupPointDB_Test;
GO


DROP TABLE IF EXISTS dbo.OrderItems;
DROP TABLE IF EXISTS dbo.Orders;
DROP TABLE IF EXISTS dbo.Products;
DROP TABLE IF EXISTS dbo.Customers;
DROP TABLE IF EXISTS dbo.Employees;
DROP TABLE IF EXISTS dbo.PickupPoints;
GO

CREATE TABLE dbo.PickupPoints (
    PickupPointId INT IDENTITY(1,1) NOT NULL,
    Code          NVARCHAR(20)  NOT NULL,
    City          NVARCHAR(100) NOT NULL,
    Address       NVARCHAR(200) NOT NULL,
    WorkingHours  NVARCHAR(100) NOT NULL,
    Phone         NVARCHAR(20)  NOT NULL,
    CONSTRAINT PK_PickupPoints PRIMARY KEY (PickupPointId),
    CONSTRAINT UQ_PickupPoints_Code UNIQUE (Code)
);

CREATE TABLE dbo.Employees (
    EmployeeId    INT IDENTITY(1,1) NOT NULL,
    FullName      NVARCHAR(150) NOT NULL,
    Position      NVARCHAR(100) NOT NULL,
    Phone         NVARCHAR(20)  NOT NULL,
    PickupPointId INT NOT NULL,
    CONSTRAINT PK_Employees PRIMARY KEY (EmployeeId),
    CONSTRAINT FK_Employees_PickupPoints FOREIGN KEY (PickupPointId) REFERENCES dbo.PickupPoints (PickupPointId)
);

CREATE TABLE dbo.Customers (
    CustomerId INT IDENTITY(1,1) NOT NULL,
    FullName   NVARCHAR(150) NOT NULL,
    Phone      NVARCHAR(20)  NOT NULL,
    Email      NVARCHAR(150) NOT NULL,
    CONSTRAINT PK_Customers PRIMARY KEY (CustomerId),
    CONSTRAINT UQ_Customers_Email UNIQUE (Email)
);

CREATE TABLE dbo.Products (
    ProductId INT IDENTITY(1,1) NOT NULL,
    Name      NVARCHAR(200) NOT NULL,
    Article   NVARCHAR(50)  NOT NULL,
    Price     DECIMAL(10,2) NOT NULL,
    CONSTRAINT PK_Products PRIMARY KEY (ProductId),
    CONSTRAINT UQ_Products_Article UNIQUE (Article),
    CONSTRAINT CK_Products_Price CHECK (Price > 0)
);

CREATE TABLE dbo.Orders (
    OrderId            INT IDENTITY(1,1) NOT NULL,
    OrderNumber        NVARCHAR(30) NOT NULL,
    CustomerId         INT NOT NULL,
    PickupPointId      INT NOT NULL,
    CreatedAt          DATETIME2 NOT NULL,
    Status             NVARCHAR(20) NOT NULL,
    ArrivedAt          DATETIME2 NULL,
    IssuedAt           DATETIME2 NULL,
    IssuedByEmployeeId INT NULL,
    CONSTRAINT PK_Orders PRIMARY KEY (OrderId),
    CONSTRAINT UQ_Orders_OrderNumber UNIQUE (OrderNumber),
    CONSTRAINT FK_Orders_Customers FOREIGN KEY (CustomerId) REFERENCES dbo.Customers (CustomerId),
    CONSTRAINT FK_Orders_PickupPoints FOREIGN KEY (PickupPointId) REFERENCES dbo.PickupPoints (PickupPointId),
    CONSTRAINT FK_Orders_Employees FOREIGN KEY (IssuedByEmployeeId) REFERENCES dbo.Employees (EmployeeId),
    CONSTRAINT CK_Orders_Status CHECK (Status IN (N'Новый', N'В пути', N'В ПВЗ', N'Выдан', N'Возврат')),
    CONSTRAINT CK_Orders_Arrived CHECK (ArrivedAt IS NULL OR ArrivedAt >= CreatedAt),
    CONSTRAINT CK_Orders_Issued CHECK (IssuedAt IS NULL OR IssuedAt >= CreatedAt),
    CONSTRAINT CK_Orders_IssuedStatus CHECK (Status <> N'Выдан' OR (IssuedAt IS NOT NULL AND IssuedByEmployeeId IS NOT NULL))
);

CREATE TABLE dbo.OrderItems (
    OrderItemId INT IDENTITY(1,1) NOT NULL,
    OrderId     INT NOT NULL,
    ProductId   INT NOT NULL,
    Quantity    INT NOT NULL,
    UnitPrice   DECIMAL(10,2) NOT NULL,
    CONSTRAINT PK_OrderItems PRIMARY KEY (OrderItemId),
    CONSTRAINT UQ_OrderItems_Order_Product UNIQUE (OrderId, ProductId),
    CONSTRAINT FK_OrderItems_Orders FOREIGN KEY (OrderId) REFERENCES dbo.Orders (OrderId) ON DELETE CASCADE,
    CONSTRAINT FK_OrderItems_Products FOREIGN KEY (ProductId) REFERENCES dbo.Products (ProductId),
    CONSTRAINT CK_OrderItems_Quantity CHECK (Quantity > 0),
    CONSTRAINT CK_OrderItems_UnitPrice CHECK (UnitPrice > 0)
);
GO

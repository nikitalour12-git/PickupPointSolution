IF DB_ID(N'PickupPointDB') IS NULL
    CREATE DATABASE PickupPointDB;
GO
USE PickupPointDB;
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

INSERT INTO dbo.PickupPoints (Code, City, Address, WorkingHours, Phone) VALUES
    (N'PVZ-001', N'Москва', N'ул. Тверская, д. 12', N'Ежедневно 09:00–21:00', N'+74950000001'),
    (N'PVZ-002', N'Санкт-Петербург', N'Невский пр., д. 45', N'Ежедневно 10:00–22:00', N'+78120000002'),
    (N'PVZ-003', N'Казань', N'ул. Баумана, д. 20', N'Пн–Сб 09:00–20:00', N'+78430000003');

INSERT INTO dbo.Employees (FullName, Position, Phone, PickupPointId) VALUES
    (N'Смирнова Анна Викторовна', N'Менеджер ПВЗ', N'+79160000001', 1),
    (N'Козлов Дмитрий Андреевич', N'Оператор', N'+79160000002', 1),
    (N'Новикова Елена Сергеевна', N'Менеджер ПВЗ', N'+79210000003', 2),
    (N'Морозов Артём Игоревич', N'Оператор', N'+79210000004', 2),
    (N'Волкова Мария Павловна', N'Менеджер ПВЗ', N'+79270000005', 3),
    (N'Лебедев Кирилл Олегович', N'Оператор', N'+79270000006', 3);

INSERT INTO dbo.Customers (FullName, Phone, Email) VALUES
    (N'Иванов Иван Иванович', N'+79990001101', N'ivanov@mail.test'),
    (N'Петрова Ольга Николаевна', N'+79990001102', N'petrova@mail.test'),
    (N'Сидоров Алексей Петрович', N'+79990001103', N'sidorov@mail.test'),
    (N'Кузнецова Татьяна Юрьевна', N'+79990001104', N'kuznetsova@mail.test'),
    (N'Попов Сергей Владимирович', N'+79990001105', N'popov@mail.test'),
    (N'Соколова Наталья Александровна', N'+79990001106', N'sokolova@mail.test'),
    (N'Михайлов Денис Романович', N'+79990001107', N'mikhailov@mail.test'),
    (N'Фёдорова Ирина Дмитриевна', N'+79990001108', N'fedorova@mail.test'),
    (N'Егоров Павел Сергеевич', N'+79990001109', N'egorov@mail.test'),
    (N'Захарова Светлана Игоревна', N'+79990001110', N'zakharova@mail.test');

INSERT INTO dbo.Products (Name, Article, Price) VALUES
    (N'Беспроводные наушники', N'ART-1001', 2490.00),
    (N'Умная колонка', N'ART-1002', 4990.00),
    (N'Зарядное устройство 20 Вт', N'ART-1003', 890.00),
    (N'Кабель USB-C 1 м', N'ART-1004', 350.00),
    (N'Чехол для смартфона', N'ART-1005', 590.00),
    (N'Powerbank 10000 мАч', N'ART-1006', 1790.00),
    (N'Электрический чайник', N'ART-1007', 2190.00),
    (N'Настольная лампа', N'ART-1008', 1290.00),
    (N'Фитнес-браслет', N'ART-1009', 3290.00),
    (N'Беспроводная мышь', N'ART-1010', 990.00),
    (N'Клавиатура механическая', N'ART-1011', 3990.00),
    (N'Рюкзак городской', N'ART-1012', 2790.00),
    (N'Термос 500 мл', N'ART-1013', 1190.00),
    (N'Кроссовки беговые', N'ART-1014', 4590.00),
    (N'Набор постельного белья', N'ART-1015', 2390.00);

INSERT INTO dbo.Orders (OrderNumber, CustomerId, PickupPointId, CreatedAt, Status, ArrivedAt, IssuedAt, IssuedByEmployeeId) VALUES
    (N'ORD-2026-0001', 1, 1, '2026-11-01T10:00:00', N'Новый', NULL, NULL, NULL),
    (N'ORD-2026-0002', 2, 2, '2026-11-02T11:00:00', N'Новый', NULL, NULL, NULL),
    (N'ORD-2026-0003', 3, 3, '2026-11-03T12:00:00', N'Новый', NULL, NULL, NULL),
    (N'ORD-2026-0004', 4, 1, '2026-11-04T13:00:00', N'В пути', NULL, NULL, NULL),
    (N'ORD-2026-0005', 5, 2, '2026-11-05T14:00:00', N'В пути', NULL, NULL, NULL),
    (N'ORD-2026-0006', 6, 3, '2026-11-06T10:00:00', N'В пути', NULL, NULL, NULL),
    (N'ORD-2026-0007', 7, 1, '2026-11-07T11:00:00', N'В пути', NULL, NULL, NULL),
    (N'ORD-2026-0008', 8, 2, '2026-11-08T12:00:00', N'В ПВЗ', '2026-11-11T12:00:00', NULL, NULL),
    (N'ORD-2026-0009', 9, 3, '2026-11-09T13:00:00', N'В ПВЗ', '2026-11-12T13:00:00', NULL, NULL),
    (N'ORD-2026-0010', 10, 1, '2026-11-10T14:00:00', N'В ПВЗ', '2026-11-13T14:00:00', NULL, NULL),
    (N'ORD-2026-0011', 1, 2, '2026-11-11T10:00:00', N'В ПВЗ', '2026-11-14T10:00:00', NULL, NULL),
    (N'ORD-2026-0012', 2, 3, '2026-11-12T11:00:00', N'В ПВЗ', '2026-11-15T11:00:00', NULL, NULL),
    (N'ORD-2026-0013', 3, 1, '2026-11-13T12:00:00', N'Выдан', '2026-11-16T12:00:00', '2026-11-18T12:00:00', 1),
    (N'ORD-2026-0014', 4, 2, '2026-11-14T13:00:00', N'Выдан', '2026-11-17T13:00:00', '2026-11-19T13:00:00', 4),
    (N'ORD-2026-0015', 5, 3, '2026-11-15T14:00:00', N'Выдан', '2026-11-18T14:00:00', '2026-11-20T14:00:00', 5),
    (N'ORD-2026-0016', 6, 1, '2026-11-16T10:00:00', N'Выдан', '2026-11-19T10:00:00', '2026-11-21T10:00:00', 2),
    (N'ORD-2026-0017', 7, 2, '2026-11-17T11:00:00', N'Выдан', '2026-11-20T11:00:00', '2026-11-22T11:00:00', 3),
    (N'ORD-2026-0018', 8, 3, '2026-11-18T12:00:00', N'Выдан', '2026-11-21T12:00:00', '2026-11-23T12:00:00', 6),
    (N'ORD-2026-0019', 9, 1, '2026-11-19T13:00:00', N'Возврат', '2026-11-22T13:00:00', NULL, NULL),
    (N'ORD-2026-0020', 10, 2, '2026-11-20T14:00:00', N'Возврат', '2026-11-23T14:00:00', NULL, NULL);

INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity, UnitPrice) VALUES
    (1, 1, 2, 2490.00),
    (1, 2, 3, 4990.00),
    (2, 3, 2, 890.00),
    (2, 4, 3, 350.00),
    (3, 5, 2, 590.00),
    (3, 6, 3, 1790.00),
    (4, 7, 2, 2190.00),
    (4, 8, 3, 1290.00),
    (5, 9, 2, 3290.00),
    (5, 10, 3, 990.00),
    (6, 11, 2, 3990.00),
    (6, 12, 3, 2790.00),
    (7, 13, 2, 1190.00),
    (7, 14, 3, 4590.00),
    (8, 15, 2, 2390.00),
    (8, 1, 3, 2490.00),
    (9, 2, 2, 4990.00),
    (9, 3, 3, 890.00),
    (10, 4, 2, 350.00),
    (10, 5, 3, 590.00),
    (11, 6, 2, 1790.00),
    (11, 7, 3, 2190.00),
    (12, 8, 2, 1290.00),
    (12, 9, 3, 3290.00),
    (13, 10, 2, 990.00),
    (13, 11, 3, 3990.00),
    (14, 12, 2, 2790.00),
    (14, 13, 3, 1190.00),
    (15, 14, 2, 4590.00),
    (15, 15, 3, 2390.00),
    (16, 1, 2, 2490.00),
    (16, 2, 3, 4990.00),
    (17, 3, 2, 890.00),
    (17, 4, 3, 350.00),
    (18, 5, 2, 590.00),
    (18, 6, 3, 1790.00),
    (19, 7, 2, 2190.00),
    (19, 8, 3, 1290.00),
    (20, 9, 2, 3290.00),
    (20, 10, 3, 990.00);
GO

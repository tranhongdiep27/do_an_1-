CREATE DATABASE CarPredictionDB

CREATE TABLE Users (
    UserID INT PRIMARY KEY IDENTITY(1,1),
    Username NVARCHAR(50),
    Password NVARCHAR(100),
    Role NVARCHAR(20)
)

CREATE TABLE Customers (
    CustomerID INT PRIMARY KEY IDENTITY(1,1),
    FullName NVARCHAR(100),
    Phone NVARCHAR(20),
    Age INT,
    Salary FLOAT,
    NetWorth FLOAT
)

CREATE TABLE PredictionHistory (
    PredictionID INT PRIMARY KEY IDENTITY(1,1),
    CustomerID INT,
    PredictedAmount FLOAT,
    PredictDate DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (CustomerID) REFERENCES Customers(CustomerID)
)

INSERT INTO Users (Username, Password, Role)
VALUES
('admin', '123', 'Admin'),
('sales1', '123', 'Sales Staff')

INSERT INTO Customers (FullName, Phone, Age, Salary, NetWorth)
VALUES
('Nguyen Van A', '0901111111', 28, 50000, 250000),
('Tran Thi B', '0902222222', 35, 75000, 400000),
('Le Van C', '0903333333', 42, 90000, 600000),
('Pham Thi D', '0904444444', 30, 65000, 320000),
('Hoang Van E', '0905555555', 50, 120000, 800000)

INSERT INTO PredictionHistory (CustomerID, PredictedAmount)
VALUES
(1, 28000),
(2, 45000),
(3, 62000),
(1, 30000),
(4, 52000)

SELECT 
    p.PredictionID,
    c.FullName,
    c.Phone,
    p.PredictedAmount,
    p.PredictDate
FROM PredictionHistory p
JOIN Customers c
ON p.CustomerID = c.CustomerID
ORDER BY p.PredictDate DESC


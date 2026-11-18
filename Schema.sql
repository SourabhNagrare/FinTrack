
CREATE DATABASE FinTrackDB;
GO

-- Ab hum is database ka use karenge
USE FinTrackDB;
GO

CREATE TABLE Transactions (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Amount INT NOT NULL,
    Category VARCHAR(50) NOT NULL,
    Date DATETIME DEFAULT GETDATE()
);
GO


INSERT INTO Transactions (Amount, Category) VALUES 
(500, 'Food'),
(1200, 'Shopping'),
(300, 'Food'),
(2000, 'Travel'),
(150, 'Food');
GO


-- 4.1 Saare transactions dekho
SELECT * FROM Transactions;
GO

-- 4.2 Sirf Food category wale
SELECT * FROM Transactions WHERE Category = 'Food';
GO

-- 4.3 Total kharcha
SELECT SUM(Amount) AS TotalSpent FROM Transactions;
GO

-- 4.4 Category-wise total
SELECT Category, SUM(Amount) AS Total 
FROM Transactions 
GROUP BY Category;
GO
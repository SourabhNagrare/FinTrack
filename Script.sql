-- 1. Agar purana database hai toh delete karo (Safe cleanup)
USE master;
GO
IF EXISTS (SELECT * FROM sys.databases WHERE name = 'FinTrackDB')
BEGIN
    ALTER DATABASE FinTrackDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE FinTrackDB;
END
GO

-- 2. Naya Database banao
CREATE DATABASE FinTrackDB;
GO

-- 3. Us database ko use karo
USE FinTrackDB;
GO

-- 4. Table banao
CREATE TABLE Transactions (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Amount INT NOT NULL,
    Category VARCHAR(50) NOT NULL,
    Date DATETIME DEFAULT GETDATE()
);
GO

-- 5. Data Insert karo
INSERT INTO Transactions (Amount, Category) VALUES 
(500, 'Food'),
(1200, 'Shopping'),
(300, 'Food'),
(2000, 'Travel'),
(150, 'Food');
GO

-- 5. Looking all transactions
SELECT * FROM Transactions;
GO

-- 6. Only food category (WHERE)
SELECT * FROM Transactions WHERE Category = 'Food';
GO

-- 7. Finding Total (SUM)
SELECT SUM(Amount) AS TotalSpent FROM Transactions;
GO

-- 8. Category-wise total (GROUP BY)
SELECT Category, SUM(Amount) AS Total 
FROM Transactions 
GROUP BY Category;
GO




------------------------------------------------
------------------------------------------------
-- Practive queries -- 
SELECT * from Transactions;

SELECT * from Transactions WHERE Amount > 500;

SELECT * FROM Transactions WHERE Category LIKE 'F%';

SELECT *  FROM Transactions ORDER BY Amount DESC;

SELECT SUM(Amount) AS TotalExpenses FROM Transactions;

--we are selecting the Category from transactions and showing it alongside a new column named CategoryTotals which is the sum of the total amount of the elements from the respective Category--

SELECT Category, SUM(Amount) as CategoryTotals
FROM Transactions
GROUP BY Category
ORDER BY CategoryTotals DESC;
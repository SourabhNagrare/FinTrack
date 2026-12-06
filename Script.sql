-- ==========================================
-- FINTRACK DATABASE SCHEMA
-- ==========================================


-- 1. Sample Data Insert karo
INSERT INTO Transactions (Amount, Category) VALUES 
(500, 'Food'),
(1200, 'Shopping'),
(300, 'Food'),
(2000, 'Travel'),
(150, 'Food');
GO


-- ==========================================
-- PRACTICE QUERIES (For Reference)
-- ==========================================

-- 2. Saare transactions dekho
SELECT * FROM Transactions;
GO

-- 3. Sirf 'Food' category wale (WHERE)
SELECT * FROM Transactions WHERE Category = 'Food';
GO

-- 4. Total kharcha (SUM)
SELECT SUM(Amount) AS TotalSpent FROM Transactions;
GO

-- 5. Category-wise total (GROUP BY)
SELECT Category, SUM(Amount) AS Total 
FROM Transactions 
GROUP BY Category;
GO

-- 6. Amount 500 se zyada (WHERE + GREATER THAN)
SELECT * FROM Transactions WHERE Amount > 500;
GO

-- 7. Category 'F' se shuru hone wali (LIKE)
SELECT * FROM Transactions WHERE Category LIKE 'F%';
GO

-- 8. Amount ke hisaab se sort (ORDER BY)
SELECT * FROM Transactions ORDER BY Amount DESC;
GO

-- 9. Category aur Total, Total ke hisaab se sort
SELECT Category, SUM(Amount) AS CategoryTotals
FROM Transactions
GROUP BY Category
ORDER BY CategoryTotals DESC;
GO
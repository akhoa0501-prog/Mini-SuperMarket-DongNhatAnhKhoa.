-- Chạy trong SSMS sau khi dotnet run --project MiniSupermarket.API -- --seed
USE MiniSupermarketDb;
GO
SELECT N'Users' AS TableName, COUNT(*) AS Total FROM dbo.Users
UNION ALL SELECT N'Categories', COUNT(*) FROM dbo.Categories
UNION ALL SELECT N'Products', COUNT(*) FROM dbo.Products
UNION ALL SELECT N'Customers', COUNT(*) FROM dbo.Customers
UNION ALL SELECT N'Orders', COUNT(*) FROM dbo.Orders
UNION ALL SELECT N'OrderDetails', COUNT(*) FROM dbo.OrderDetails;
GO
-- Kết quả mong đợi: 0 dòng sai lệch.
SELECT o.OrderCode, o.TotalItems, o.FinalAmount
FROM dbo.Orders o LEFT JOIN dbo.OrderDetails d ON d.OrderId = o.OrderId
GROUP BY o.OrderId, o.OrderCode, o.TotalItems, o.FinalAmount
HAVING o.TotalItems <> COALESCE(SUM(d.Quantity), 0)
    OR o.FinalAmount <> COALESCE(SUM(d.LineTotal), 0);
GO
SELECT p.ProductName, c.CategoryName, p.CostPrice, p.SellingPrice, p.StockQuantity, p.Unit
FROM dbo.Products p INNER JOIN dbo.Categories c ON p.CategoryId = c.CategoryId
ORDER BY p.ProductId;
GO

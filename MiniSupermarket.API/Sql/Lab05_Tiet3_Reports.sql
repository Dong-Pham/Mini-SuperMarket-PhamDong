-- Họ tên sinh viên: Phạm Đông
-- Mã sinh viên: 2124110247
-- Tiết 3. Chạy trên cơ sở dữ liệu được cấu hình trong DefaultConnection.
USE [PhamDongMiniSupermarketDb];
GO

CREATE OR ALTER PROCEDURE dbo.sp_GetRevenueByCashier
AS
BEGIN
    SET NOCOUNT ON;

    SELECT CashierUsername,
           COUNT(OrderId) AS TotalOrders,
           SUM(FinalAmount) AS TotalRevenue,
           SUM(RewardPoints) AS TotalPointsAwarded
    FROM dbo.Orders
    GROUP BY CashierUsername
    ORDER BY TotalRevenue DESC, CashierUsername ASC;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_GetRevenueByDateRange
    @FromDate DATETIME,
    @ToDate DATETIME
AS
BEGIN
    SET NOCOUNT ON;

    SELECT CashierUsername,
           COUNT(OrderId) AS TotalOrders,
           SUM(FinalAmount) AS TotalRevenue,
           SUM(RewardPoints) AS TotalPointsAwarded
    FROM dbo.Orders
    WHERE CreatedDate >= @FromDate AND CreatedDate <= @ToDate
    GROUP BY CashierUsername
    ORDER BY TotalRevenue DESC, CashierUsername ASC;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_GetTop5SellingProducts
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP (5) p.ProductId, p.ProductName, SUM(d.Quantity) AS TotalSold
    FROM dbo.OrderDetails AS d
    INNER JOIN dbo.Products AS p ON p.ProductId = d.ProductId
    GROUP BY p.ProductId, p.ProductName
    ORDER BY TotalSold DESC, p.ProductId ASC;
END;
GO

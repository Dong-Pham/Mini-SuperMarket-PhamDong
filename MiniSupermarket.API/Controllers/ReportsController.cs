/*
 * Họ tên sinh viên: Phạm Đông
 * Mã sinh viên: 2124110247
 * Ngày tạo: 26/12/2026
 * Mô tả: Báo cáo bán hàng bằng ADO.NET và Stored Procedure.
 */
using System.Data;
using System.Data.SqlTypes;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Data.SqlClient;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReportsController(IConfiguration configuration, ILogger<ReportsController> logger) : ControllerBase
{
    private readonly string _connectionString = configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("Thiếu cấu hình DefaultConnection.");

    [HttpGet("revenue-by-cashier")]
    public Task<IActionResult> GetRevenueByCashier(CancellationToken cancellationToken)
    {
        return ReadRevenueAsync("dbo.sp_GetRevenueByCashier", cancellationToken);
    }

    [HttpGet("revenue-by-date-range")]
    public async Task<IActionResult> GetRevenueByDateRange(
        [FromQuery, BindRequired] DateTime fromDate,
        [FromQuery, BindRequired] DateTime toDate,
        CancellationToken cancellationToken)
    {
        if (fromDate > toDate || fromDate < SqlDateTime.MinValue.Value || toDate > SqlDateTime.MaxValue.Value)
        {
            return BadRequest(new
            {
                success = false,
                message = "Khoảng thời gian phải hợp lệ với SQL DATETIME và fromDate không được sau toDate."
            });
        }

        return await ReadRevenueAsync("dbo.sp_GetRevenueByDateRange", cancellationToken,
            new SqlParameter("@FromDate", SqlDbType.DateTime) { Value = fromDate },
            new SqlParameter("@ToDate", SqlDbType.DateTime) { Value = toDate });
    }

    private async Task<IActionResult> ReadRevenueAsync(
        string procedure, CancellationToken cancellationToken, params SqlParameter[] parameters)
    {
        var reportList = new List<CashierRevenueDto>();
        try
        {
            await using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(procedure, connection);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.AddRange(parameters);

            await connection.OpenAsync(cancellationToken);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                reportList.Add(new CashierRevenueDto
                {
                    CashierUsername = reader["CashierUsername"].ToString() ?? string.Empty,
                    TotalOrders = Convert.ToInt32(reader["TotalOrders"]),
                    TotalRevenue = reader["TotalRevenue"] is DBNull ? 0m : Convert.ToDecimal(reader["TotalRevenue"]),
                    TotalPointsAwarded = reader["TotalPointsAwarded"] is DBNull ? 0 : Convert.ToInt32(reader["TotalPointsAwarded"])
                });
            }
        }
        catch (SqlException ex)
        {
            return SqlError(ex);
        }

        return Ok(new
        {
            success = true,
            generatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
            totalCashiers = reportList.Count,
            grandTotalRevenue = reportList.Sum(item => item.TotalRevenue),
            data = reportList
        });
    }

    [HttpGet("top5-selling-products")]
    public async Task<IActionResult> GetTop5SellingProducts(CancellationToken cancellationToken)
    {
        try
        {
            await using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("dbo.sp_GetTop5SellingProducts", connection);
            command.CommandType = CommandType.StoredProcedure;

            await connection.OpenAsync(cancellationToken);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            var products = new List<object>();
            while (await reader.ReadAsync(cancellationToken))
            {
                products.Add(new
                {
                    productId = reader.GetInt32(0),
                    productName = reader.GetString(1),
                    totalSold = reader.IsDBNull(2) ? 0 : reader.GetInt32(2)
                });
            }

            return Ok(new { success = true, data = products });
        }
        catch (SqlException ex)
        {
            return SqlError(ex);
        }
    }

    private ObjectResult SqlError(SqlException ex)
    {
        logger.LogError(ex, "Lỗi thực thi thủ tục báo cáo trên SQL Server.");
        return StatusCode(StatusCodes.Status500InternalServerError, new
        {
            success = false,
            message = "Lỗi thực thi Stored Procedure trên SQL Server."
        });
    }
}

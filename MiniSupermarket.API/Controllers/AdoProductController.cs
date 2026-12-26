/*
 * Họ tên sinh viên: Phạm Đông
 * Mã sinh viên: 2124110247
 * Ngày tạo: 26/12/2026
 * Mô tả: Tra cứu mã vạch bằng ADO.NET và thực hành mô hình ngắt kết nối với DataTable.
 */
using System.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Data.SqlClient;

namespace MiniSupermarket.API.Controllers;

public class ProductLookupDto
{
    public int ProductId { get; set; }
    public string Barcode { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
}

[ApiController]
[Route("api/ado-products")]
public class AdoProductController(IConfiguration configuration, ILogger<AdoProductController> logger) : ControllerBase
{
    private readonly string _connectionString = configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("Thiếu cấu hình DefaultConnection.");

    // Bảng Products lưu giá bán trong cột SellingPrice. API trả về trường price.
    private const string ProductQuery = """
        SELECT ProductId, Barcode, ProductName, SellingPrice AS Price, StockQuantity
        FROM Products
        """;

    [HttpGet("barcode/{barcode}")]
    [ProducesResponseType(typeof(ProductLookupDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetProductByBarcode(string barcode, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(barcode))
        {
            return BadRequest(new { message = "Mã vạch không được để trống!" });
        }

        barcode = barcode.Trim();
        if (barcode.Length > 50)
        {
            return BadRequest(new { message = "Mã vạch tối đa 50 ký tự." });
        }

        try
        {
            // Kiểu varchar(50) khớp với cột Barcode có chỉ mục duy nhất.
            await using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(ProductQuery + " WHERE Barcode = @Barcode", connection);
            command.Parameters.Add("@Barcode", SqlDbType.VarChar, 50).Value = barcode;

            await connection.OpenAsync(cancellationToken);
            await using var reader = await command.ExecuteReaderAsync(CommandBehavior.SingleRow, cancellationToken);
            if (await reader.ReadAsync(cancellationToken))
            {
                return Ok(ReadProduct(reader));
            }

            return NotFound(new { message = $"Không tìm thấy sản phẩm có mã vạch: {barcode}" });
        }
        catch (SqlException ex)
        {
            return SqlError(ex);
        }
    }

    [HttpGet("disconnected-cache")]
    public IActionResult GetProductsDisconnected()
    {
        try
        {
            using var productTable = LoadTable("CachedProducts", ProductQuery + " ORDER BY ProductId ASC");
            var resultList = new List<ProductLookupDto>(productTable.Rows.Count);
            foreach (DataRow row in productTable.Rows)
            {
                resultList.Add(new ProductLookupDto
                {
                    ProductId = row.Field<int>("ProductId"),
                    Barcode = row.Field<string>("Barcode") ?? string.Empty,
                    ProductName = row.Field<string>("ProductName") ?? string.Empty,
                    Price = row.Field<decimal>("Price"),
                    StockQuantity = row.Field<int>("StockQuantity")
                });
            }

            return Ok(new
            {
                totalLoaded = resultList.Count,
                cachedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                data = resultList
            });
        }
        catch (SqlException ex)
        {
            return SqlError(ex);
        }
    }

    // Bài 2.1. Lấy cả sản phẩm có tồn kho bằng ngưỡng minStock.
    [HttpGet("filter-stock")]
    public async Task<IActionResult> FilterStock([FromQuery, BindRequired] int minStock, CancellationToken cancellationToken)
    {
        if (minStock < 0)
        {
            return BadRequest(new { message = "Ngưỡng tồn kho phải từ 0 trở lên." });
        }

        try
        {
            await using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(
                ProductQuery + " WHERE StockQuantity <= @MinStock ORDER BY ProductId ASC", connection);
            command.Parameters.Add("@MinStock", SqlDbType.Int).Value = minStock;

            await connection.OpenAsync(cancellationToken);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            var products = new List<ProductLookupDto>();
            while (await reader.ReadAsync(cancellationToken))
            {
                products.Add(ReadProduct(reader));
            }

            return Ok(products);
        }
        catch (SqlException ex)
        {
            return SqlError(ex);
        }
    }

    // Bài 2.2. Duyệt DataTable sau khi ngắt kết nối và in kết quả ra màn hình.
    [HttpGet("category-counts")]
    public IActionResult GetCategoryCounts()
    {
        const string query = """
            SELECT CategoryId, COUNT(*) AS Total
            FROM Products
            GROUP BY CategoryId
            ORDER BY CategoryId ASC
            """;

        try
        {
            using var table = LoadTable("CategoryCounts", query);
            var counts = new List<object>(table.Rows.Count);
            foreach (DataRow row in table.Rows)
            {
                int categoryId = row.Field<int>("CategoryId");
                int total = row.Field<int>("Total");
                Console.WriteLine($"Danh mục {categoryId}: {total} sản phẩm");
                counts.Add(new { categoryId, total });
            }

            return Ok(counts);
        }
        catch (SqlException ex)
        {
            return SqlError(ex);
        }
    }

    private static ProductLookupDto ReadProduct(SqlDataReader reader) => new()
    {
        ProductId = reader.GetInt32(0),
        Barcode = reader.GetString(1),
        ProductName = reader.GetString(2),
        Price = reader.GetDecimal(3),
        StockQuantity = reader.GetInt32(4)
    };

    private DataTable LoadTable(string tableName, string query)
    {
        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(query, connection);
        using var adapter = new SqlDataAdapter(command);
        var table = new DataTable(tableName);

        // Kết nối ban đầu đóng nên Fill tự mở, nạp dữ liệu vào RAM rồi đóng lại.
        adapter.Fill(table);
        return table;
    }

    private ObjectResult SqlError(SqlException ex)
    {
        logger.LogError(ex, "Lỗi truy vấn sản phẩm bằng ADO.NET.");
        return StatusCode(StatusCodes.Status500InternalServerError, new { message = "Lỗi truy vấn SQL." });
    }
}

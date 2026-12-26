using Microsoft.Data.SqlClient;

namespace Lab05_Tiet1_AdoNet.Exercises;

public static class Bai1_DemSanPham_Scalar
{
    public static void Run(string connString)
    {
        Console.WriteLine("=== BÀI 1: ĐẾM TỔNG SỐ MẶT HÀNG (ExecuteScalar) ===");

        try
        {
            // using giải phóng kết nối kể cả khi câu lệnh SQL gặp lỗi.
            using var connection = new SqlConnection(connString);
            using var command = new SqlCommand("SELECT COUNT(*) FROM Products", connection);
            connection.Open();
            Console.WriteLine("-> Đã kết nối SQL Server.");

            // ExecuteScalar trả về ô đầu tiên của dòng đầu tiên dưới dạng object.
            object? result = command.ExecuteScalar();
            int totalCount = result is null or DBNull ? 0 : Convert.ToInt32(result);
            Console.WriteLine($"-> Tổng số mặt hàng trong kho: {totalCount} sản phẩm.");
        }
        catch (SqlException ex)
        {
            Console.WriteLine($"[LỖI SQL]: Kiểm tra tên Server/DB/bảng Products. Chi tiết: {ex.Message}");
        }
    }
}

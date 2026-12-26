/*
 * Họ tên sinh viên: Phạm Đông
 * Mã sinh viên: 2124110247
 * Mô tả: Kiểm chứng cơ chế Rollback của SqlTransaction khi trừ tồn kho (Tiết 4).
 */
using System.Data;
using Microsoft.Data.SqlClient;

namespace Lab05_Tiet1_AdoNet.Exercises;

public static class Bai4_ThucHanhTransaction
{
    public static void Run(string connString)
    {
        Console.WriteLine("=== BÀI 4: THỬ NGHIỆM ĐIỀU KHIỂN SQLTRANSACTION ===");
        try
        {
            using var connection = new SqlConnection(connString);
            connection.Open();
            RunSimulation(connection, simulateShortage: true);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[LỖI]: {ex.Message}");
        }
    }

    private static void RunSimulation(SqlConnection connection, bool simulateShortage)
    {
        const int productId = 1;
        const int quantity = 5;
        const string updateSql = """
            UPDATE dbo.Products
            SET StockQuantity = StockQuantity - @Qty
            WHERE ProductId = @Id AND StockQuantity >= @Qty
            """;

        using SqlTransaction transaction = connection.BeginTransaction();
        Console.WriteLine("-> Bắt đầu phiên giao dịch...");
        int initialStock = 0;
        bool simulatedShortage = false;
        try
        {
            // Giữ khóa cập nhật từ lúc đọc số lượng ban đầu đến khi kết thúc giao dịch.
            initialStock = ReadStock(connection, productId, transaction);
            Console.WriteLine($"-> Tồn kho SP 1 trước giao dịch: {initialStock}.");

            using var command = new SqlCommand(updateSql, connection, transaction);
            command.Parameters.Add("@Id", SqlDbType.Int).Value = productId;
            command.Parameters.Add("@Qty", SqlDbType.Int).Value = quantity;
            int affected = command.ExecuteNonQuery();
            if (affected != 1)
            {
                throw new InvalidOperationException("SP 1 không đủ tồn kho để trừ 5 đơn vị.");
            }

            int updatedStock = ReadStock(connection, productId, transaction);
            Console.WriteLine($"-> Bước 1: Đã trừ {quantity} đơn vị SP 1 ({affected} dòng). Tồn kho tạm thời: {updatedStock}.");

            if (simulateShortage)
            {
                Console.WriteLine("-> Bước 2: Giả lập mặt hàng thứ hai hết kho...");
                simulatedShortage = true;
                throw new InvalidOperationException("Mặt hàng thứ hai đã hết tồn kho thực tế!");
            }

            transaction.Commit();
            Console.WriteLine("-> GIAO DỊCH COMMIT THÀNH CÔNG!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[PHÁT SINH LỖI] {ex.Message}");
            try
            {
                transaction.Rollback();
                Console.WriteLine("-> Đã thực hiện transaction.Rollback().");
            }
            catch (Exception rollbackEx)
            {
                Console.WriteLine($"[LỖI ROLLBACK]: {rollbackEx.Message}");
                return;
            }

            if (!simulatedShortage)
            {
                return;
            }

            int restoredStock = ReadStock(connection, productId);
            Console.WriteLine($"-> Tồn kho SP 1 sau Rollback: {restoredStock}.");
            if (restoredStock != initialStock)
            {
                Console.WriteLine("-> Cảnh báo: Tồn kho sau Rollback khác số lượng ban đầu.");
                return;
            }

            Console.WriteLine("-> Kiểm chứng thành công: tồn kho SP 1 đã trở về số lượng ban đầu.");
        }
    }

    private static int ReadStock(SqlConnection connection, int productId, SqlTransaction? transaction = null)
    {
        string query = transaction == null
            ? "SELECT StockQuantity FROM dbo.Products WHERE ProductId = @Id"
            : "SELECT StockQuantity FROM dbo.Products WITH (UPDLOCK) WHERE ProductId = @Id";
        using var command = new SqlCommand(query, connection, transaction);
        command.Parameters.Add("@Id", SqlDbType.Int).Value = productId;
        return command.ExecuteScalar() is int stock
            ? stock
            : throw new InvalidOperationException($"Không tìm thấy sản phẩm ID={productId}.");
    }
}

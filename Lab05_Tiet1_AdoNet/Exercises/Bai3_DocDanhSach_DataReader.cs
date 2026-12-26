using Microsoft.Data.SqlClient;

namespace Lab05_Tiet1_AdoNet.Exercises;

public static class Bai3_DocDanhSach_DataReader
{
    public static void Run(string connString)
    {
        Console.WriteLine("=== BÀI 3: DUYỆT DANH SÁCH SẢN PHẨM (SqlDataReader) ===");

        try
        {
            const string query = """
                SELECT ProductId, Barcode, ProductName, SellingPrice, StockQuantity
                FROM Products
                ORDER BY ProductId ASC
                """;
            using var connection = new SqlConnection(connString);
            using var command = new SqlCommand(query, connection);
            connection.Open();

            // Giữ kết nối mở cho đến khi đọc xong và giải phóng reader.
            using SqlDataReader reader = command.ExecuteReader();
            string header = $"{"MÃ SP",-6} | {"MÃ VẠCH",-14} | {"TÊN SẢN PHẨM",-35} | {"ĐƠN GIÁ",12} | {"TỒN",6}";
            string separator = new string('-', header.Length);
            Console.WriteLine(separator);
            Console.WriteLine(header);
            Console.WriteLine(separator);

            int count = 0;
            while (reader.Read())
            {
                int id = reader.GetInt32(0);
                string barcode = reader.IsDBNull(1) ? "" : reader.GetString(1);
                string name = reader.IsDBNull(2) ? "" : reader.GetString(2);
                decimal price = reader.IsDBNull(3) ? 0m : reader.GetDecimal(3);
                int stock = reader.IsDBNull(4) ? 0 : reader.GetInt32(4);

                Console.WriteLine($"{id,-6} | {barcode,-14} | {name,-35} | {price,12:N0} | {stock,6}");
                count++;
            }

            Console.WriteLine(separator);
            Console.WriteLine($"-> Đã đọc thành công {count} mặt hàng.");
        }
        catch (SqlException ex)
        {
            Console.WriteLine($"[LỖI SQL]: {ex.Message}");
        }
    }
}

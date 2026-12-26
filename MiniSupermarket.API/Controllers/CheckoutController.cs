/*
 * Họ tên sinh viên: Phạm Đông
 * Mã sinh viên: 2124110247
 * Ngày tạo: 26/12/2026
 * Mô tả: API thanh toán và hủy hóa đơn POS đa bảng bọc trong SqlTransaction (ACID).
 */
using System.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CheckoutController(IConfiguration configuration, ILogger<CheckoutController> logger) : ControllerBase
{
    private readonly string _connectionString = configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("Thiếu cấu hình DefaultConnection.");

    // =========================================================================
    // POST: api/checkout
    // Chức năng: Thanh toán hóa đơn, trừ tồn kho và tích điểm trong 1 Transaction
    // =========================================================================
    [HttpPost]
    public IActionResult ProcessCheckout([FromBody] CheckoutRequestDto request)
    {
        // 1. Kiểm tra tính hợp lệ của giỏ hàng và đầu vào
        if (request.Items == null || request.Items.Count == 0)
        {
            return BadRequest(new { message = "Giỏ hàng rỗng, không thể tiến hành thanh toán!" });
        }

        if (string.IsNullOrWhiteSpace(request.CashierUsername))
        {
            return BadRequest(new { message = "Thiếu thông tin tài khoản thu ngân lập hóa đơn!" });
        }

        string cashierUsername = request.CashierUsername.Trim();
        if (cashierUsername.Length > 50)
        {
            return BadRequest(new { message = "Tên tài khoản thu ngân tối đa 50 ký tự." });
        }

        if (request.Items.Any(i => i.ProductId <= 0 || i.Quantity <= 0 || i.UnitPrice < 0))
        {
            return BadRequest(new { message = "Dữ liệu sản phẩm trong giỏ hàng không hợp lệ (ProductId > 0, Quantity > 0, UnitPrice >= 0)." });
        }

        using var connection = new SqlConnection(_connectionString);
        connection.Open();

        // 2. KHỞI TẠO TRANSACTION (Bắt đầu phiên giao dịch khép kín bảo vệ ACID)
        using SqlTransaction transaction = connection.BeginTransaction();

        try
        {
            // Tính toán tổng tiền, tổng số lượng và điểm thưởng tích lũy
            decimal finalAmount = request.Items.Sum(i => i.Quantity * i.UnitPrice);
            int totalItems = request.Items.Sum(i => i.Quantity);

            // Quy tắc tích điểm siêu thị: Cứ mỗi 10.000đ mua hàng được tặng 1 điểm thưởng
            int rewardPoints = (int)(finalAmount / 10000m);

            // Sinh mã hóa đơn theo cấu trúc: HD-YYYYMMDD-XXXX (4 ký tự ngẫu nhiên)
            string orderCode = $"HD-{DateTime.Now:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..4].ToUpper()}";

            // =====================================================================
            // BƯỚC 1: TẠO HÓA ĐƠN TỔNG THỂ TRONG BẢNG Orders
            // =====================================================================
            // Sử dụng OUTPUT INSERTED.OrderId để lấy về giá trị khóa chính vừa tự động tăng
            const string insertOrderSql = """
                INSERT INTO Orders (OrderCode, CreatedDate, CashierUsername, CustomerId, TotalItems, FinalAmount, RewardPoints)
                OUTPUT INSERTED.OrderId
                VALUES (@OrderCode, GETDATE(), @CashierUsername, @CustomerId, @TotalItems, @FinalAmount, @RewardPoints)
                """;

            int orderId;
            using (var cmdOrder = new SqlCommand(insertOrderSql, connection, transaction))
            {
                cmdOrder.Parameters.Add("@OrderCode", SqlDbType.VarChar, 50).Value = orderCode;
                cmdOrder.Parameters.Add("@CashierUsername", SqlDbType.NVarChar, 50).Value = cashierUsername;
                cmdOrder.Parameters.Add("@CustomerId", SqlDbType.Int).Value = request.CustomerId;
                cmdOrder.Parameters.Add("@TotalItems", SqlDbType.Int).Value = totalItems;
                cmdOrder.Parameters.Add(CreateDecimalParam("@FinalAmount", finalAmount));
                cmdOrder.Parameters.Add("@RewardPoints", SqlDbType.Int).Value = rewardPoints;

                // ExecuteScalar() trả về giá trị OrderId vừa được hệ thống sinh ra
                orderId = Convert.ToInt32(cmdOrder.ExecuteScalar());
            }

            // =====================================================================
            // BƯỚC 2 & 3: XỬ LÝ TỪNG MÓN HÀNG (KIỂM TRA, LƯU CHI TIẾT VÀ TRỪ TỒN KHO)
            // =====================================================================
            foreach (var item in request.Items)
            {
                // 3.1. Kiểm tra số lượng tồn kho thực tế trước khi trừ (UPDLOCK tránh xung đột đồng thời)
                const string checkStockSql = "SELECT StockQuantity, ProductName FROM Products WITH (UPDLOCK) WHERE ProductId = @ProductId";
                int currentStock;
                string productName;

                using (var cmdCheck = new SqlCommand(checkStockSql, connection, transaction))
                {
                    cmdCheck.Parameters.Add("@ProductId", SqlDbType.Int).Value = item.ProductId;

                    using var reader = cmdCheck.ExecuteReader();
                    if (!reader.Read())
                    {
                        throw new InvalidOperationException($"Không tìm thấy sản phẩm có ID: {item.ProductId}");
                    }
                    currentStock = Convert.ToInt32(reader["StockQuantity"]);
                    productName = reader["ProductName"].ToString() ?? string.Empty;
                }

                // 3.2. ĐIỂM KIỂM SOÁT LOGIC: Nếu số lượng mua vượt quá tồn kho -> Kích hoạt Exception
                if (currentStock < item.Quantity)
                {
                    throw new InvalidOperationException(
                        $"Sản phẩm '{productName}' (ID: {item.ProductId}) không đủ tồn kho! " +
                        $"(Tồn kho thực tế: {currentStock}, Số lượng yêu cầu mua: {item.Quantity})");
                }

                // 3.3. Thêm dòng chi tiết vào bảng OrderDetails
                const string insertDetailSql = """
                    INSERT INTO OrderDetails (OrderId, ProductId, Quantity, UnitPrice, LineTotal)
                    VALUES (@OrderId, @ProductId, @Quantity, @UnitPrice, @LineTotal)
                    """;

                using (var cmdDetail = new SqlCommand(insertDetailSql, connection, transaction))
                {
                    cmdDetail.Parameters.Add("@OrderId", SqlDbType.Int).Value = orderId;
                    cmdDetail.Parameters.Add("@ProductId", SqlDbType.Int).Value = item.ProductId;
                    cmdDetail.Parameters.Add("@Quantity", SqlDbType.Int).Value = item.Quantity;
                    cmdDetail.Parameters.Add(CreateDecimalParam("@UnitPrice", item.UnitPrice));
                    cmdDetail.Parameters.Add(CreateDecimalParam("@LineTotal", item.Quantity * item.UnitPrice));
                    cmdDetail.ExecuteNonQuery();
                }

                // 3.4. Khấu trừ số lượng tồn kho trong bảng Products
                const string updateStockSql = """
                    UPDATE Products
                    SET StockQuantity = StockQuantity - @Qty
                    WHERE ProductId = @ProductId AND StockQuantity >= @Qty
                    """;

                using (var cmdStock = new SqlCommand(updateStockSql, connection, transaction))
                {
                    cmdStock.Parameters.Add("@Qty", SqlDbType.Int).Value = item.Quantity;
                    cmdStock.Parameters.Add("@ProductId", SqlDbType.Int).Value = item.ProductId;
                    if (cmdStock.ExecuteNonQuery() != 1)
                    {
                        throw new InvalidOperationException(
                            $"Không thể trừ tồn kho cho sản phẩm '{productName}' (ID: {item.ProductId}).");
                    }
                }
            }

            // =====================================================================
            // BƯỚC 4: CỘNG ĐIỂM TÍCH LŨY CHO KHÁCH HÀNG TRONG BẢNG Customers
            // =====================================================================
            if (rewardPoints > 0)
            {
                const string updatePointsSql = """
                    UPDATE Customers
                    SET RewardPoints = RewardPoints + @Points
                    WHERE CustomerId = @CustomerId
                    """;

                using var cmdCustomer = new SqlCommand(updatePointsSql, connection, transaction);
                cmdCustomer.Parameters.Add("@Points", SqlDbType.Int).Value = rewardPoints;
                cmdCustomer.Parameters.Add("@CustomerId", SqlDbType.Int).Value = request.CustomerId;
                if (cmdCustomer.ExecuteNonQuery() != 1)
                {
                    throw new InvalidOperationException($"Không tìm thấy khách hàng có ID: {request.CustomerId}");
                }
            }

            // =====================================================================
            // BƯỚC 5: XÁC NHẬN LƯU VĨNH VIỄN TOÀN BỘ THAO TÁC (COMMIT)
            // =====================================================================
            transaction.Commit();

            // Trả về kết quả thành công với mã 200 OK
            return Ok(new
            {
                success = true,
                message = "Thanh toán hóa đơn POS thành công!",
                orderId,
                orderCode,
                totalItems,
                finalAmount,
                rewardPointsAdded = rewardPoints
            });
        }
        catch (Exception ex)
        {
            // =====================================================================
            // BƯỚC 6: HOÀN TÁC TOÀN BỘ DỮ LIỆU SẠCH SẼ KHI CÓ BẤT KỲ LỖI NÀO (ROLLBACK)
            // =====================================================================
            logger.LogWarning(ex, "Giao dịch thanh toán POS thất bại, đang thực hiện Rollback.");
            try
            {
                transaction.Rollback();
            }
            catch (Exception rollbackEx)
            {
                logger.LogError(rollbackEx, "Lỗi nghiêm trọng khi thực thi Rollback giao dịch thanh toán POS.");
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    success = false,
                    message = "Lỗi nghiêm trọng khi thực thi Rollback: " + rollbackEx.Message
                });
            }

            // Trả về thông báo lỗi thân thiện và mã 400 BadRequest
            return BadRequest(new
            {
                success = false,
                message = "Giao dịch thanh toán bị hủy và đã được Rollback an toàn!",
                errorDetail = ex.Message
            });
        }
    }

    // =========================================================================
    // DELETE: api/checkout/cancel/{orderId}
    // Chức năng: Hủy đơn hàng bán lẻ và hoàn trả tồn kho, điểm thưởng (ACID)
    // =========================================================================
    [HttpDelete("cancel/{orderId:int}")]
    public IActionResult CancelOrder(int orderId)
    {
        if (orderId <= 0)
        {
            return BadRequest(new { success = false, message = "Mã hóa đơn không hợp lệ!" });
        }

        using var connection = new SqlConnection(_connectionString);
        connection.Open();
        using SqlTransaction transaction = connection.BeginTransaction();

        try
        {
            // 1. Kiểm tra hóa đơn và lấy thông tin khách hàng, điểm thưởng
            const string getOrderSql = "SELECT CustomerId, RewardPoints FROM Orders WITH (UPDLOCK) WHERE OrderId = @OrderId";
            int? customerId;
            int pointsToDeduct;

            using (var cmdGet = new SqlCommand(getOrderSql, connection, transaction))
            {
                cmdGet.Parameters.Add("@OrderId", SqlDbType.Int).Value = orderId;
                using var reader = cmdGet.ExecuteReader();
                if (!reader.Read())
                {
                    throw new InvalidOperationException($"Không tìm thấy hóa đơn ID = {orderId} để hủy!");
                }
                customerId = reader["CustomerId"] is DBNull ? null : Convert.ToInt32(reader["CustomerId"]);
                pointsToDeduct = Convert.ToInt32(reader["RewardPoints"]);
            }

            // 2. Lấy danh sách sản phẩm đã mua để hoàn trả kho
            var itemsToRestore = new List<(int ProductId, int Quantity)>();
            const string getDetailsSql = "SELECT ProductId, Quantity FROM OrderDetails WHERE OrderId = @OrderId";

            using (var cmdDetails = new SqlCommand(getDetailsSql, connection, transaction))
            {
                cmdDetails.Parameters.Add("@OrderId", SqlDbType.Int).Value = orderId;
                using var reader = cmdDetails.ExecuteReader();
                while (reader.Read())
                {
                    itemsToRestore.Add((
                        Convert.ToInt32(reader["ProductId"]),
                        Convert.ToInt32(reader["Quantity"])
                    ));
                }
            }

            // 3. Hoàn trả tồn kho trong bảng Products
            foreach (var item in itemsToRestore)
            {
                const string restoreStockSql = """
                    UPDATE Products
                    SET StockQuantity = StockQuantity + @Qty
                    WHERE ProductId = @ProductId
                    """;

                using var cmdRestore = new SqlCommand(restoreStockSql, connection, transaction);
                cmdRestore.Parameters.Add("@Qty", SqlDbType.Int).Value = item.Quantity;
                cmdRestore.Parameters.Add("@ProductId", SqlDbType.Int).Value = item.ProductId;
                cmdRestore.ExecuteNonQuery();
            }

            // 4. Khấu trừ điểm thưởng đã tích của khách hàng
            if (customerId.HasValue && pointsToDeduct > 0)
            {
                const string deductPointsSql = """
                    UPDATE Customers
                    SET RewardPoints = CASE
                        WHEN RewardPoints >= @Pts THEN RewardPoints - @Pts
                        ELSE 0
                    END
                    WHERE CustomerId = @CustomerId
                    """;

                using var cmdDeduct = new SqlCommand(deductPointsSql, connection, transaction);
                cmdDeduct.Parameters.Add("@Pts", SqlDbType.Int).Value = pointsToDeduct;
                cmdDeduct.Parameters.Add("@CustomerId", SqlDbType.Int).Value = customerId.Value;
                cmdDeduct.ExecuteNonQuery();
            }

            // 5. Xóa chi tiết hóa đơn trước (tránh vi phạm ràng buộc khóa ngoại)
            const string deleteDetailsSql = "DELETE FROM OrderDetails WHERE OrderId = @OrderId";
            using (var cmdDelDetails = new SqlCommand(deleteDetailsSql, connection, transaction))
            {
                cmdDelDetails.Parameters.Add("@OrderId", SqlDbType.Int).Value = orderId;
                cmdDelDetails.ExecuteNonQuery();
            }

            // 6. Xóa hóa đơn tổng trong bảng Orders
            const string deleteOrderSql = "DELETE FROM Orders WHERE OrderId = @OrderId";
            using (var cmdDelOrder = new SqlCommand(deleteOrderSql, connection, transaction))
            {
                cmdDelOrder.Parameters.Add("@OrderId", SqlDbType.Int).Value = orderId;
                cmdDelOrder.ExecuteNonQuery();
            }

            // 7. Xác nhận lưu vĩnh viễn (Commit)
            transaction.Commit();

            return Ok(new
            {
                success = true,
                message = $"Đã hủy thành công hóa đơn #{orderId} và hoàn trả toàn bộ tồn kho vào CSDL!"
            });
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Hủy hóa đơn #{OrderId} thất bại, đang thực hiện Rollback.", orderId);
            try
            {
                transaction.Rollback();
            }
            catch (Exception rollbackEx)
            {
                logger.LogError(rollbackEx, "Lỗi nghiêm trọng khi thực thi Rollback hủy hóa đơn #{OrderId}.", orderId);
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    success = false,
                    message = "Lỗi nghiêm trọng khi thực thi Rollback: " + rollbackEx.Message
                });
            }

            return BadRequest(new
            {
                success = false,
                message = "Hủy hóa đơn thất bại, giao dịch đã được Rollback!",
                errorDetail = ex.Message
            });
        }
    }

    private static SqlParameter CreateDecimalParam(string name, decimal value) =>
        new(name, SqlDbType.Decimal)
        {
            Precision = 18,
            Scale = 2,
            Value = value
        };
}

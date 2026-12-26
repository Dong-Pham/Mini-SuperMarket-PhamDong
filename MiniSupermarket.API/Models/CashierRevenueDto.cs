/*
 * Họ tên sinh viên: Phạm Đông
 * Mã sinh viên: 2124110247
 * Mô tả: Kết quả tổng hợp doanh thu theo tài khoản thu ngân.
 */
namespace MiniSupermarket.API.Models;

public class CashierRevenueDto
{
    public string CashierUsername { get; set; } = string.Empty;
    public int TotalOrders { get; set; }
    public decimal TotalRevenue { get; set; }
    public int TotalPointsAwarded { get; set; }
}

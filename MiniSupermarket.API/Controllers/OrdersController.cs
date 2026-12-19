using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,Cashier")]
    public class OrdersController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        public OrdersController(SupermarketDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetOrders([FromQuery] DateOnly? date, CancellationToken cancellationToken)
        {
            var start = date?.ToDateTime(TimeOnly.MinValue) ?? DateTime.Today;
            var end = start.Date == DateTime.MaxValue.Date ? DateTime.MaxValue : start.AddDays(1);
            var orders = await _context.Orders
                .AsNoTracking()
                .Where(order => order.CreatedDate >= start && order.CreatedDate < end)
                .OrderByDescending(order => order.CreatedDate)
                .ThenByDescending(order => order.OrderId)
                .Select(order => new
                {
                    order.OrderCode,
                    order.CreatedDate,
                    order.CashierUsername,
                    order.TotalItems,
                    order.FinalAmount
                })
                .ToListAsync(cancellationToken);

            return Ok(orders);
        }

        [HttpPost("checkout")]
        public async Task<IActionResult> Checkout([FromBody] CheckoutRequest request)
        {
            if (request.Items == null || request.Items.Count == 0)
                return BadRequest(new { message = "Giỏ hàng đang trống!" });
            if (request.Items.Any(item => item.Quantity <= 0))
                return BadRequest(new { message = "Số lượng sản phẩm phải lớn hơn 0." });

            var customerPhone = request.CustomerPhone.Trim();
            await using var transaction = await _context.Database.BeginTransactionAsync(
                System.Data.IsolationLevel.Serializable);
            try
            {
                var customer = customerPhone.Length == 0
                    ? null
                    : await _context.Customers.SingleOrDefaultAsync(item => item.PhoneNumber == customerPhone);
                if (customerPhone.Length > 0 && customer == null)
                    return BadRequest(new { message = "Không tìm thấy khách hàng theo số điện thoại." });

                decimal total = 0;
                int totalItems = 0;
                var details = new List<OrderDetail>();

                foreach (var item in request.Items)
                {
                    var product = await _context.Products.FindAsync(item.ProductId);
                    if (product == null)
                        return NotFound(new { message = $"Không tìm thấy sản phẩm ID {item.ProductId}" });
                    if (product.StockQuantity < item.Quantity)
                        return BadRequest(new { message = $"Sản phẩm {product.ProductName} không đủ tồn kho!" });

                    decimal lineTotal = product.SellingPrice * item.Quantity;
                    total += lineTotal;
                    totalItems += item.Quantity;
                    product.StockQuantity -= item.Quantity;
                    details.Add(new OrderDetail
                    {
                        ProductId = product.ProductId,
                        Quantity = item.Quantity,
                        UnitPrice = product.SellingPrice,
                        LineTotal = lineTotal
                    });
                }

                if (request.CashReceived < total)
                    return BadRequest(new { message = "Tiền khách đưa không đủ để thanh toán." });

                int rewardPoints = customer == null ? 0 : (int)(total / 10000);
                var order = new Order
                {
                    OrderCode = $"HD{DateTime.Now:yyyyMMdd}-{Guid.NewGuid():N}",
                    CreatedDate = DateTime.Now,
                    CashierUsername = User.Identity!.Name!,
                    CustomerId = customer?.CustomerId,
                    TotalItems = totalItems,
                    FinalAmount = total,
                    RewardPoints = rewardPoints
                };

                _context.Orders.Add(order);
                await _context.SaveChangesAsync();
                foreach (var detail in details)
                {
                    detail.OrderId = order.OrderId;
                }
                _context.OrderDetails.AddRange(details);
                if (customer != null)
                    customer.RewardPoints += rewardPoints;
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(new { order.OrderId, order.OrderCode, order.FinalAmount });
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        [HttpGet("quick-report")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> QuickReport([FromQuery] DateTime date)
        {
            var start = date.Date;
            var end = start.AddDays(1);

            var orders = await _context.Orders
                .AsNoTracking()
                .Where(order => order.CreatedDate >= start && order.CreatedDate < end)
                .ToListAsync();

            var bestSeller = await _context.OrderDetails
                .AsNoTracking()
                .Where(detail => detail.Order!.CreatedDate >= start && detail.Order.CreatedDate < end)
                .GroupBy(detail => detail.Product!.ProductName)
                .Select(group => new
                {
                    ProductName = group.Key,
                    Quantity = group.Sum(detail => detail.Quantity)
                })
                .OrderByDescending(item => item.Quantity)
                .FirstOrDefaultAsync();

            return Ok(new
            {
                TotalOrders = orders.Count,
                TotalRevenue = orders.Sum(order => order.FinalAmount),
                BestSeller = bestSeller?.ProductName ?? "Chưa có dữ liệu"
            });
        }
    }

    public class CheckoutRequest
    {
        public decimal CashReceived { get; set; }
        public string CustomerPhone { get; set; } = string.Empty;
        public List<CheckoutItem> Items { get; set; } = new();
    }

    public class CheckoutItem
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,Cashier,Warehouse")]
    public class ProductsController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        public ProductsController(SupermarketDbContext context)
        {
            _context = context;
        }

        [HttpGet("with-category")]
        public async Task<IActionResult> GetWithCategory()
        {
            var products = await _context.Products
                .AsNoTracking()
                .Include(product => product.Category)
                .OrderBy(product => product.ProductName)
                .Select(product => new
                {
                    product.ProductId,
                    product.Barcode,
                    product.ProductName,
                    product.CostPrice,
                    product.SellingPrice,
                    product.StockQuantity,
                    product.Unit,
                    product.CategoryId,
                    CategoryName = product.Category!.CategoryName,
                    IsLowStock = product.StockQuantity <= 20
                })
                .ToListAsync();

            return Ok(products);
        }
    }
}

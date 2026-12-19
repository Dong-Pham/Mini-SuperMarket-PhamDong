using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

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

        [HttpGet]
        public async Task<IActionResult> GetAll()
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
                    Price = product.SellingPrice,
                    product.StockQuantity,
                    product.CategoryId,
                    CategoryName = product.Category!.CategoryName
                })
                .ToListAsync();
            return Ok(products);
        }

        [HttpGet("barcode/{barcode}")]
        public async Task<IActionResult> GetByBarcode(string barcode)
        {
            var product = await _context.Products
                .AsNoTracking()
                .SingleOrDefaultAsync(item => item.Barcode == barcode);
            if (product == null) return NotFound();

            return Ok(new
            {
                product.ProductId,
                product.Barcode,
                product.ProductName,
                Price = product.SellingPrice,
                product.StockQuantity
            });
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Create([FromBody] ProductRequest request)
        {
            if (await _context.Products.AnyAsync(product => product.Barcode == request.Barcode))
                return Conflict(new { message = "Mã vạch đã tồn tại!" });

            var product = new Product
            {
                Barcode = request.Barcode,
                ProductName = request.ProductName,
                SellingPrice = request.Price,
                CostPrice = request.CostPrice,
                StockQuantity = request.StockQuantity,
                Unit = "Cái",
                CategoryId = request.CategoryId
            };
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return Ok(new { product.ProductId });
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Update(int id, [FromBody] ProductRequest request)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();
            if (await _context.Products.AnyAsync(item => item.ProductId != id && item.Barcode == request.Barcode))
                return Conflict(new { message = "Mã vạch đã tồn tại!" });

            product.Barcode = request.Barcode;
            product.ProductName = request.ProductName;
            product.SellingPrice = request.Price;
            product.CostPrice = request.CostPrice;
            product.StockQuantity = request.StockQuantity;
            product.CategoryId = request.CategoryId;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();
            if (await _context.OrderDetails.AnyAsync(detail => detail.ProductId == id))
                return Conflict(new { message = "Không thể xóa sản phẩm đã phát sinh hóa đơn!" });
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }

    public class ProductRequest
    {
        public int ProductId { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public decimal CostPrice { get; set; }
        public int StockQuantity { get; set; }
        public int CategoryId { get; set; }
    }
}

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class LimitProductAndOrderDetailSeeds : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 27);

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 1,
                columns: new[] { "LineTotal", "ProductId", "Quantity", "UnitPrice" },
                values: new object[] { 25000m, 1, 2, 12500m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 2,
                columns: new[] { "LineTotal", "OrderId", "ProductId", "UnitPrice" },
                values: new object[] { 135000m, 2, 2, 135000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 3,
                columns: new[] { "LineTotal", "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[] { 45000m, 3, 3, 3, 15000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 4,
                columns: new[] { "LineTotal", "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[] { 108000m, 4, 4, 2, 54000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 5,
                columns: new[] { "LineTotal", "OrderId", "Quantity" },
                values: new object[] { 40000m, 5, 4 });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 6,
                columns: new[] { "LineTotal", "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[] { 30000m, 6, 6, 5, 6000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 7,
                columns: new[] { "LineTotal", "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[] { 33000m, 7, 7, 3, 11000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 8,
                columns: new[] { "LineTotal", "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[] { 29000m, 8, 8, 2, 14500m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 9,
                columns: new[] { "LineTotal", "OrderId", "ProductId", "UnitPrice" },
                values: new object[] { 34500m, 9, 9, 34500m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 10,
                columns: new[] { "LineTotal", "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[] { 78000m, 10, 10, 2, 39000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 11,
                columns: new[] { "LineTotal", "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[] { 56000m, 11, 11, 2, 28000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 12,
                columns: new[] { "LineTotal", "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[] { 26000m, 12, 12, 1, 26000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 13,
                columns: new[] { "LineTotal", "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[] { 45000m, 13, 13, 10, 4500m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 14,
                columns: new[] { "LineTotal", "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[] { 34000m, 14, 14, 4, 8500m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 15,
                columns: new[] { "LineTotal", "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[] { 42000m, 15, 15, 3, 14000m });

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 20);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 1,
                columns: new[] { "FinalAmount", "RewardPoints", "TotalItems" },
                values: new object[] { 25000m, 2, 2 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 2,
                columns: new[] { "FinalAmount", "RewardPoints", "TotalItems" },
                values: new object[] { 135000m, 13, 1 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 3,
                column: "TotalItems",
                value: 3);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 4,
                columns: new[] { "FinalAmount", "RewardPoints", "TotalItems" },
                values: new object[] { 108000m, 10, 2 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 5,
                columns: new[] { "FinalAmount", "RewardPoints", "TotalItems" },
                values: new object[] { 40000m, 4, 4 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 6,
                columns: new[] { "FinalAmount", "RewardPoints", "TotalItems" },
                values: new object[] { 30000m, 3, 5 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 7,
                columns: new[] { "FinalAmount", "TotalItems" },
                values: new object[] { 33000m, 3 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 8,
                columns: new[] { "FinalAmount", "RewardPoints" },
                values: new object[] { 29000m, 2 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 9,
                columns: new[] { "FinalAmount", "RewardPoints", "TotalItems" },
                values: new object[] { 34500m, 3, 1 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 10,
                columns: new[] { "FinalAmount", "RewardPoints", "TotalItems" },
                values: new object[] { 78000m, 7, 2 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 11,
                columns: new[] { "FinalAmount", "RewardPoints", "TotalItems" },
                values: new object[] { 56000m, 5, 2 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 12,
                columns: new[] { "FinalAmount", "RewardPoints", "TotalItems" },
                values: new object[] { 26000m, 2, 1 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 13,
                columns: new[] { "FinalAmount", "RewardPoints", "TotalItems" },
                values: new object[] { 45000m, 4, 10 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 14,
                columns: new[] { "FinalAmount", "RewardPoints", "TotalItems" },
                values: new object[] { 34000m, 3, 4 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 15,
                columns: new[] { "FinalAmount", "RewardPoints", "TotalItems" },
                values: new object[] { 42000m, 4, 3 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "Barcode", "CategoryId", "CostPrice", "ProductName", "SellingPrice", "StockQuantity", "Unit" },
                values: new object[,]
                {
                    { 16, "893456789016", 5, 108000m, "Dầu ăn can 2L", 125000m, 45, "Can" },
                    { 17, "893456789017", 5, 24000m, "Nước mắm chai 900ml", 30000m, 90, "Chai" },
                    { 18, "893456789018", 5, 29000m, "Hạt nêm gói 400g", 36000m, 75, "Gói" },
                    { 19, "893456789019", 6, 14000m, "Cá nục sốt cà hộp 155g", 19000m, 130, "Hộp" },
                    { 20, "893456789020", 7, 22000m, "Nước rửa chén chai 750ml", 29000m, 18, "Chai" }
                });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 1,
                columns: new[] { "LineTotal", "ProductId", "Quantity", "UnitPrice" },
                values: new object[] { 10000m, 5, 1, 10000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 2,
                columns: new[] { "LineTotal", "OrderId", "ProductId", "UnitPrice" },
                values: new object[] { 12500m, 1, 1, 12500m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 3,
                columns: new[] { "LineTotal", "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[] { 34500m, 1, 9, 1, 34500m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 4,
                columns: new[] { "LineTotal", "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[] { 135000m, 2, 2, 1, 135000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 5,
                columns: new[] { "LineTotal", "OrderId", "Quantity" },
                values: new object[] { 10000m, 2, 1 });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 6,
                columns: new[] { "LineTotal", "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[] { 45000m, 3, 13, 10, 4500m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 7,
                columns: new[] { "LineTotal", "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[] { 138000m, 4, 9, 4, 34500m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 8,
                columns: new[] { "LineTotal", "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[] { 34500m, 5, 9, 1, 34500m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 9,
                columns: new[] { "LineTotal", "OrderId", "ProductId", "UnitPrice" },
                values: new object[] { 39000m, 5, 10, 39000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 10,
                columns: new[] { "LineTotal", "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[] { 54000m, 6, 4, 1, 54000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 11,
                columns: new[] { "LineTotal", "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[] { 10000m, 6, 5, 1, 10000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 12,
                columns: new[] { "LineTotal", "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[] { 30000m, 7, 6, 5, 6000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 13,
                columns: new[] { "LineTotal", "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[] { 125000m, 8, 16, 1, 125000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 14,
                columns: new[] { "LineTotal", "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[] { 30000m, 8, 17, 1, 30000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 15,
                columns: new[] { "LineTotal", "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[] { 30000m, 9, 3, 2, 15000m });

            migrationBuilder.InsertData(
                table: "OrderDetails",
                columns: new[] { "OrderDetailId", "LineTotal", "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[,]
                {
                    { 16, 11000m, 9, 7, 1, 11000m },
                    { 17, 14500m, 9, 8, 1, 14500m },
                    { 18, 108000m, 10, 4, 2, 54000m },
                    { 20, 36000m, 11, 13, 8, 4500m },
                    { 21, 52000m, 12, 12, 2, 26000m },
                    { 23, 39000m, 13, 10, 1, 39000m },
                    { 24, 56000m, 13, 11, 2, 28000m },
                    { 27, 8500m, 15, 14, 1, 8500m }
                });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 1,
                columns: new[] { "FinalAmount", "RewardPoints", "TotalItems" },
                values: new object[] { 57000m, 5, 3 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 2,
                columns: new[] { "FinalAmount", "RewardPoints", "TotalItems" },
                values: new object[] { 145000m, 14, 2 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 3,
                column: "TotalItems",
                value: 10);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 4,
                columns: new[] { "FinalAmount", "RewardPoints", "TotalItems" },
                values: new object[] { 138000m, 13, 4 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 5,
                columns: new[] { "FinalAmount", "RewardPoints", "TotalItems" },
                values: new object[] { 73500m, 7, 2 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 6,
                columns: new[] { "FinalAmount", "RewardPoints", "TotalItems" },
                values: new object[] { 64000m, 6, 2 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 7,
                columns: new[] { "FinalAmount", "TotalItems" },
                values: new object[] { 30000m, 5 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 8,
                columns: new[] { "FinalAmount", "RewardPoints" },
                values: new object[] { 155000m, 15 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 9,
                columns: new[] { "FinalAmount", "RewardPoints", "TotalItems" },
                values: new object[] { 55500m, 5, 4 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 10,
                columns: new[] { "FinalAmount", "RewardPoints", "TotalItems" },
                values: new object[] { 180000m, 18, 4 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 11,
                columns: new[] { "FinalAmount", "RewardPoints", "TotalItems" },
                values: new object[] { 36000m, 3, 8 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 12,
                columns: new[] { "FinalAmount", "RewardPoints", "TotalItems" },
                values: new object[] { 90000m, 9, 4 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 13,
                columns: new[] { "FinalAmount", "RewardPoints", "TotalItems" },
                values: new object[] { 95000m, 9, 3 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 14,
                columns: new[] { "FinalAmount", "RewardPoints", "TotalItems" },
                values: new object[] { 125000m, 12, 1 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 15,
                columns: new[] { "FinalAmount", "RewardPoints", "TotalItems" },
                values: new object[] { 37500m, 3, 2 });

            migrationBuilder.InsertData(
                table: "OrderDetails",
                columns: new[] { "OrderDetailId", "LineTotal", "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[,]
                {
                    { 19, 72000m, 10, 18, 2, 36000m },
                    { 22, 38000m, 12, 19, 2, 19000m },
                    { 25, 125000m, 14, 16, 1, 125000m },
                    { 26, 29000m, 15, 20, 1, 29000m }
                });
        }
    }
}

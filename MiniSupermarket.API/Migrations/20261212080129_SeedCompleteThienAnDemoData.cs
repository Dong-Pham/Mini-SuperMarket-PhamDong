using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class SeedCompleteThienAnDemoData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 1,
                column: "Description",
                value: "Snack khoai tây, bánh quy bơ, kẹo trái cây");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 2,
                column: "Description",
                value: "Nước ngọt lon, nước khoáng thiên nhiên, trà đóng chai");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 3,
                column: "Description",
                value: "Sữa tươi, sữa đặc, sữa chua, phô mai");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 4,
                column: "Description",
                value: "Mì ăn liền, hủ tiếu, phở khô, cháo gói");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 5,
                column: "Description",
                value: "Nước mắm, hạt nêm, dầu ăn, muối i-ốt");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 6,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Đồ hộp & Chế biến sẵn", "Cá hộp, thịt hộp, pate, xúc xích ăn liền" });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "CategoryName", "Description" },
                values: new object[,]
                {
                    { 7, "Hóa phẩm tẩy rửa", "Nước giặt xả, nước lau sàn, nước rửa chén" },
                    { 8, "Chăm sóc cá nhân", "Dầu gội, sữa tắm, kem đánh răng, xà phòng" },
                    { 9, "Đồ gia dụng tiện ích", "Màng bọc thực phẩm, túi rác, khăn giấy, pin" },
                    { 10, "Rau củ tươi sạch", "Rau xanh và củ quả tươi dùng hằng ngày" },
                    { 11, "Thịt tươi & Thủy sản", "Thịt, gia cầm và thủy sản bảo quản lạnh" },
                    { 12, "Thực phẩm đông lạnh", "Bánh bao, há cảo, cá viên và thực phẩm đông lạnh" },
                    { 13, "Cà phê & Ngũ cốc", "Cà phê hòa tan, yến mạch và ngũ cốc dinh dưỡng" },
                    { 14, "Văn phòng phẩm mini", "Bút, vở và vật dụng văn phòng cơ bản" },
                    { 15, "Vật tư đóng gói POS", "Bao bì, giấy in hóa đơn và tem nhãn" }
                });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 1,
                columns: new[] { "Address", "CustomerName", "PhoneNumber" },
                values: new object[] { "123 Lê Lợi, Quận 1, TP.HCM", "Trần Văn Hoàng", "0903123456" });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 2,
                columns: new[] { "Address", "CustomerName", "PhoneNumber" },
                values: new object[] { "45 Điện Biên Phủ, Quận Bình Thạnh, TP.HCM", "Nguyễn Thị Kim Loan", "0918234567" });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 3,
                columns: new[] { "Address", "CustomerName", "PhoneNumber", "RewardPoints" },
                values: new object[] { "88 Nam Kỳ Khởi Nghĩa, Quận 3, TP.HCM", "Lê Minh Trí", "0977345678", 45 });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[,]
                {
                    { 4, "102 Quang Trung, Quận Gò Vấp, TP.HCM", "Phạm Hồng Nhung", "Bạch Kim", "0988456789", 520 },
                    { 5, "15 Phan Xích Long, Quận Phú Nhuận, TP.HCM", "Võ Thành Nam", "Chuẩn", "0909567890", 80 },
                    { 6, "234 Hoàng Văn Thụ, Quận Tân Bình, TP.HCM", "Đỗ Thị Mỹ Duyên", "Bạc", "0933678901", 210 },
                    { 7, "312 Ba Tháng Hai, Quận 10, TP.HCM", "Hoàng Quốc Bảo", "Chuẩn", "0944789012", 15 },
                    { 8, "56 Nguyễn Thị Thập, Quận 7, TP.HCM", "Bùi Lan Hương", "Vàng", "0966890123", 410 },
                    { 9, "79 Kinh Dương Vương, Quận Bình Tân, TP.HCM", "Đặng Tuấn Kiệt", "Chuẩn", "0922901234", 95 },
                    { 10, "18 Hoàng Diệu, Quận 4, TP.HCM", "Ngô Thanh Vân", "Bạch Kim", "0971012345", 650 },
                    { 11, "405 Lê Văn Khương, Quận 12, TP.HCM", "Trương Đình Trọng", "Chuẩn", "0982123456", 30 },
                    { 12, "123 Long Thuận, TP. Thủ Đức", "Lý Mỹ Lệ", "Bạc", "0904234567", 180 },
                    { 13, "67 Lũy Bán Bích, Quận Tân Phú, TP.HCM", "Vũ Đức Thịnh", "Bạc", "0915345678", 290 },
                    { 14, "142 Phạm Thế Hiển, Quận 8, TP.HCM", "Phan Bích Thủy", "Vàng", "0936456789", 480 }
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "Address", "CustomerName", "MembershipRank", "PhoneNumber" },
                values: new object[] { 15, "89 An Dương Vương, Quận 5, TP.HCM", "Dương Gia Huy", "Chuẩn", "0977567890" });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "OrderId", "CashierUsername", "CreatedDate", "CustomerId", "FinalAmount", "OrderCode", "RewardPoints", "TotalItems" },
                values: new object[,]
                {
                    { 1, "cashier01", new DateTime(2026, 10, 1, 8, 30, 0, 0, DateTimeKind.Unspecified), 1, 57000m, "HD20261001-001", 5, 3 },
                    { 2, "cashier01", new DateTime(2026, 10, 1, 9, 15, 0, 0, DateTimeKind.Unspecified), 2, 145000m, "HD20261001-002", 14, 2 },
                    { 3, "cashier02", new DateTime(2026, 10, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), 3, 45000m, "HD20261001-003", 4, 10 }
                });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 1,
                columns: new[] { "Barcode", "CategoryId", "CostPrice", "ProductName", "SellingPrice", "StockQuantity" },
                values: new object[] { "893456789001", 1, 9000m, "Snack khoai tây gói 60g", 12500m, 150 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 2,
                columns: new[] { "Barcode", "CategoryId", "CostPrice", "ProductName", "SellingPrice", "StockQuantity", "Unit" },
                values: new object[] { "893456789002", 1, 100000m, "Bánh quy bơ hộp thiếc 454g", 135000m, 40, "Hộp" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 3,
                columns: new[] { "Barcode", "CategoryId", "CostPrice", "ProductName", "SellingPrice", "StockQuantity", "Unit" },
                values: new object[] { "893456789003", 1, 10000m, "Kẹo dẻo hương trái cây 90g", 15000m, 120, "Gói" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 4,
                columns: new[] { "Barcode", "CostPrice", "ProductName", "SellingPrice", "StockQuantity", "Unit" },
                values: new object[] { "893456789004", 38000m, "Bánh chocopie hộp 12 cái", 54000m, 60, "Hộp" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 5,
                columns: new[] { "Barcode", "CategoryId", "CostPrice", "ProductName", "SellingPrice", "StockQuantity", "Unit" },
                values: new object[] { "893456789005", 2, 7000m, "Nước ngọt cola lon 320ml", 10000m, 320, "Lon" });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "Barcode", "CategoryId", "CostPrice", "ProductName", "SellingPrice", "StockQuantity", "Unit" },
                values: new object[,]
                {
                    { 6, "893456789006", 2, 3500m, "Nước khoáng chai 500ml", 6000m, 200, "Chai" },
                    { 7, "893456789007", 2, 7500m, "Trà xanh chai 455ml", 11000m, 180, "Chai" },
                    { 8, "893456789008", 2, 10000m, "Nước tăng lực lon 250ml", 14500m, 150, "Lon" },
                    { 9, "893456789009", 3, 27000m, "Sữa tươi tiệt trùng hộp 1L", 34500m, 85, "Hộp" },
                    { 10, "893456789010", 3, 30000m, "Phô mai hộp 8 miếng", 39000m, 60, "Hộp" },
                    { 11, "893456789011", 3, 20000m, "Sữa chua ăn lốc 4 hộp", 28000m, 95, "Lốc" },
                    { 12, "893456789012", 3, 18500m, "Sữa đặc có đường lon 380g", 26000m, 110, "Lon" },
                    { 13, "893456789013", 4, 3000m, "Mì tôm chua cay gói 75g", 4500m, 500, "Gói" },
                    { 14, "893456789014", 4, 6000m, "Phở bò gói 68g", 8500m, 140, "Gói" },
                    { 15, "893456789015", 4, 10000m, "Mì trộn tương đen gói 115g", 14000m, 80, "Gói" },
                    { 16, "893456789016", 5, 108000m, "Dầu ăn can 2L", 125000m, 45, "Can" },
                    { 17, "893456789017", 5, 24000m, "Nước mắm chai 900ml", 30000m, 90, "Chai" },
                    { 18, "893456789018", 5, 29000m, "Hạt nêm gói 400g", 36000m, 75, "Gói" },
                    { 19, "893456789019", 6, 14000m, "Cá nục sốt cà hộp 155g", 19000m, 130, "Hộp" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "FullName", "IsActive", "PasswordHash", "Role", "Username" },
                values: new object[,]
                {
                    { 1, "Nguyễn Quản Trị", true, "AQAAAAIAAYagAAAAECTujOuzrG1wDC3bKS3ilx64P1Y/ACXbXYCMrVAO3css1/MDhDqdFEIXv4uui/BSDw==", "Admin", "admin" },
                    { 2, "Trần Cửa Hàng Trưởng", true, "AQAAAAIAAYagAAAAEJOBpqMchEURL9/uaxtCZN34CGBAhQ9PPQUk7ratEJi1wP/qC7sAbP40i9VMAjyWBg==", "Admin", "manager01" },
                    { 3, "Lê Thu Ngân 1", true, "AQAAAAIAAYagAAAAELJ1sR1bJkPtxf1Eo2AsqwUcFBr0SHtXW9O5HLaaOOf9P/PJBRsM/aEkkhtNenlYSg==", "Cashier", "cashier" },
                    { 4, "Phạm Thu Ngân 2", true, "AQAAAAIAAYagAAAAEFmO/BuPoNXz4f7gIVSqp6UINIxwQktMGnULm6o8R+9XNXi0QiBP2yp7ji31B9ilQw==", "Cashier", "cashier01" },
                    { 5, "Hoàng Thu Ngân 3", true, "AQAAAAIAAYagAAAAEB6eHzbwiAyvs87Cz80TW2AT4qSHdhWO62CXcU29ANAuDuQdtL/39oHk7yuvGfZf2g==", "Cashier", "cashier02" },
                    { 6, "Vũ Thu Ngân 4", true, "AQAAAAIAAYagAAAAEHmYFb0m9TZ1KekfMzo5vU9wHVj96isEiapsCWHiusdjqFYJUqxgLbRNK57LZD1n5Q==", "Cashier", "cashier03" },
                    { 7, "Đỗ Thu Ngân 5", true, "AQAAAAIAAYagAAAAEEXMCBhYzkAhwiEGE3y1eizL4n377r2f+HrrdvnaECmPQwYM9isUULFalmXyYkUEiQ==", "Cashier", "cashier04" },
                    { 8, "Ngô Thu Ngân 6", true, "AQAAAAIAAYagAAAAEJsRZPRoL/gKgPbf6S6NIVGwNMU4Ro71YQmvBLQjk9l9/CYrhXWZeAzO4B1F40gN6g==", "Cashier", "cashier05" },
                    { 9, "Bùi Thu Ngân 7", true, "AQAAAAIAAYagAAAAENyTvmX2XO2ry/Djj276iNm8TJi7XXNKnB53pckmW4xYk+nQAYycsb9JgKtqG7EXEA==", "Cashier", "cashier06" },
                    { 10, "Đặng Thủ Kho 1", true, "AQAAAAIAAYagAAAAENK9fVistVNB1upg+jVWg0N2+H3Fjotg4mHK8phV68RBRTfrnpZMwDTOTFCrYgcI/A==", "Warehouse", "warehouse01" },
                    { 11, "Trương Thủ Kho 2", true, "AQAAAAIAAYagAAAAECrMfKw9oUlDH1u3D/4+Fa3rXC6/miQe2kIlnb1wu9l1QxgXcRrrXGjGib03wygJiA==", "Warehouse", "warehouse02" },
                    { 12, "Lý Kiểm Kê", true, "AQAAAAIAAYagAAAAEIGA7NZNYgjRbYgH6rYHga6//IIAp3r8t1V2+doWd8iVBtm1vqWnvNCZFHsZSfB3gA==", "Warehouse", "warehouse03" },
                    { 13, "Mai Thu Ngân 8", true, "AQAAAAIAAYagAAAAEC1gt94AHogyg0sECixYTUImsx4NKNBi7RaHep2bDM3RvDNDEAhq5h4ubP3haCrftg==", "Cashier", "cashier07" },
                    { 14, "Dương Thu Ngân 9", true, "AQAAAAIAAYagAAAAEBbI6lZRDyBQBDXOScic+8dSHLvuT9DcjT6PIHMFPDOY6e31C3E3NDZbnsm903liFg==", "Cashier", "cashier08" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "FullName", "PasswordHash", "Role", "Username" },
                values: new object[] { 15, "Hồ Nhân Viên Tạm Khóa", "AQAAAAIAAYagAAAAEB0Ztv9JMgpwx5+QypM3T1dIDn4ll4rzmMpKPz2qJ+xHdhlsHWw6taicTLm1zkU5Bg==", "Cashier", "staff_lock" });

            migrationBuilder.InsertData(
                table: "OrderDetails",
                columns: new[] { "OrderDetailId", "LineTotal", "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[,]
                {
                    { 1, 10000m, 1, 5, 1, 10000m },
                    { 2, 12500m, 1, 1, 1, 12500m },
                    { 3, 34500m, 1, 9, 1, 34500m },
                    { 4, 135000m, 2, 2, 1, 135000m },
                    { 5, 10000m, 2, 5, 1, 10000m },
                    { 6, 45000m, 3, 13, 10, 4500m }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "OrderId", "CashierUsername", "CreatedDate", "CustomerId", "FinalAmount", "OrderCode", "RewardPoints", "TotalItems" },
                values: new object[,]
                {
                    { 4, "cashier02", new DateTime(2026, 10, 2, 8, 45, 0, 0, DateTimeKind.Unspecified), 4, 138000m, "HD20261002-001", 13, 4 },
                    { 5, "cashier03", new DateTime(2026, 10, 2, 11, 20, 0, 0, DateTimeKind.Unspecified), 5, 73500m, "HD20261002-002", 7, 2 },
                    { 6, "cashier03", new DateTime(2026, 10, 3, 14, 10, 0, 0, DateTimeKind.Unspecified), 6, 64000m, "HD20261003-001", 6, 2 },
                    { 7, "cashier04", new DateTime(2026, 10, 3, 16, 40, 0, 0, DateTimeKind.Unspecified), 7, 30000m, "HD20261003-002", 3, 5 },
                    { 8, "cashier04", new DateTime(2026, 10, 4, 9, 5, 0, 0, DateTimeKind.Unspecified), 8, 155000m, "HD20261004-001", 15, 2 },
                    { 9, "cashier05", new DateTime(2026, 10, 4, 13, 30, 0, 0, DateTimeKind.Unspecified), 9, 55500m, "HD20261004-002", 5, 4 },
                    { 10, "cashier05", new DateTime(2026, 10, 5, 10, 50, 0, 0, DateTimeKind.Unspecified), 10, 180000m, "HD20261005-001", 18, 4 },
                    { 11, "cashier06", new DateTime(2026, 10, 5, 17, 15, 0, 0, DateTimeKind.Unspecified), 11, 36000m, "HD20261005-002", 3, 8 },
                    { 12, "cashier06", new DateTime(2026, 10, 6, 8, 20, 0, 0, DateTimeKind.Unspecified), 12, 90000m, "HD20261006-001", 9, 4 },
                    { 13, "cashier07", new DateTime(2026, 10, 6, 15, 0, 0, 0, DateTimeKind.Unspecified), 13, 95000m, "HD20261006-002", 9, 3 },
                    { 14, "cashier07", new DateTime(2026, 10, 7, 12, 10, 0, 0, DateTimeKind.Unspecified), 14, 125000m, "HD20261007-001", 12, 1 },
                    { 15, "cashier", new DateTime(2026, 10, 7, 18, 45, 0, 0, DateTimeKind.Unspecified), 15, 37500m, "HD20261007-002", 3, 2 }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "Barcode", "CategoryId", "CostPrice", "ProductName", "SellingPrice", "StockQuantity", "Unit" },
                values: new object[] { 20, "893456789020", 7, 22000m, "Nước rửa chén chai 750ml", 29000m, 80, "Chai" });

            migrationBuilder.InsertData(
                table: "OrderDetails",
                columns: new[] { "OrderDetailId", "LineTotal", "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[,]
                {
                    { 7, 138000m, 4, 9, 4, 34500m },
                    { 8, 34500m, 5, 9, 1, 34500m },
                    { 9, 39000m, 5, 10, 1, 39000m },
                    { 10, 54000m, 6, 4, 1, 54000m },
                    { 11, 10000m, 6, 5, 1, 10000m },
                    { 12, 30000m, 7, 6, 5, 6000m },
                    { 13, 125000m, 8, 16, 1, 125000m },
                    { 14, 30000m, 8, 17, 1, 30000m },
                    { 15, 30000m, 9, 3, 2, 15000m },
                    { 16, 11000m, 9, 7, 1, 11000m },
                    { 17, 14500m, 9, 8, 1, 14500m },
                    { 18, 108000m, 10, 4, 2, 54000m },
                    { 19, 72000m, 10, 18, 2, 36000m },
                    { 20, 36000m, 11, 13, 8, 4500m },
                    { 21, 52000m, 12, 12, 2, 26000m },
                    { 22, 38000m, 12, 19, 2, 19000m },
                    { 23, 39000m, 13, 10, 1, 39000m },
                    { 24, 56000m, 13, 11, 2, 28000m },
                    { 25, 125000m, 14, 16, 1, 125000m },
                    { 26, 29000m, 15, 20, 1, 29000m },
                    { 27, 8500m, 15, 14, 1, 8500m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 15);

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

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 17);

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

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 15);

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 1,
                column: "Description",
                value: "Snack, bánh quy, kẹo dẻo");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 2,
                column: "Description",
                value: "Nước ngọt, nước khoáng, trà");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 3,
                column: "Description",
                value: "Sữa tươi, sữa chua, phô mai");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 4,
                column: "Description",
                value: "Mì ăn liền, phở khô, cháo gói");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 5,
                column: "Description",
                value: "Nước mắm, hạt nêm, dầu thực vật");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 6,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Hóa phẩm & Đồ dùng gia đình", "Nước giặt, nước rửa chén, vật dụng thiết yếu" });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 1,
                columns: new[] { "Address", "CustomerName", "PhoneNumber" },
                values: new object[] { null, "Nguyễn Thị Thanh", "0901234567" });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 2,
                columns: new[] { "Address", "CustomerName", "PhoneNumber" },
                values: new object[] { null, "Trần Văn Minh", "0912345678" });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 3,
                columns: new[] { "Address", "CustomerName", "PhoneNumber", "RewardPoints" },
                values: new object[] { null, "Lê Thị Hương", "0987654321", 20 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 1,
                columns: new[] { "Barcode", "CategoryId", "CostPrice", "ProductName", "SellingPrice", "StockQuantity" },
                values: new object[] { "TA0000000001", 4, 3500m, "Mì gói tôm chua cay 75g", 4500m, 120 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 2,
                columns: new[] { "Barcode", "CategoryId", "CostPrice", "ProductName", "SellingPrice", "StockQuantity", "Unit" },
                values: new object[] { "TA0000000002", 2, 4000m, "Nước suối 500ml", 6000m, 80, "Chai" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 3,
                columns: new[] { "Barcode", "CategoryId", "CostPrice", "ProductName", "SellingPrice", "StockQuantity", "Unit" },
                values: new object[] { "TA0000000003", 3, 6500m, "Sữa tươi tiệt trùng 180ml", 8000m, 45, "Hộp" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 4,
                columns: new[] { "Barcode", "CostPrice", "ProductName", "SellingPrice", "StockQuantity", "Unit" },
                values: new object[] { "TA0000000004", 18000m, "Bánh quy bơ 200g", 22000m, 35, "Gói" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 5,
                columns: new[] { "Barcode", "CategoryId", "CostPrice", "ProductName", "SellingPrice", "StockQuantity", "Unit" },
                values: new object[] { "TA0000000005", 6, 22000m, "Nước rửa chén 750ml", 28000m, 24, "Chai" });
        }
    }
}

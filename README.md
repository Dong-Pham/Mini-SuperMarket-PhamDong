# 🛒 HỆ THỐNG QUẢN LÝ BÁN LẺ & THEO DÕI TỒN KHO THỜI GIAN THỰC

## Cửa hàng Bách hóa Tổng hợp Thiên Ân

> **Môn học:** Lập trình Ứng dụng .NET Core (Mã môn: 229162)  
> **Bài thực hành:** RESTful Web API, SQL Server, Entity Framework Core Code-First, JWT/RBAC, Validation & WinForms Client

---

## 🏗️ 1. Mô hình Kiến trúc Hệ thống (Client - Server)

Dự án được tổ chức theo mô hình phân tầng chuẩn mực gồm 2 project độc lập trong cùng một Solution:

- **`MiniSupermarket.API` (Backend):** Dự án ASP.NET Core Web API (.NET 8.0), sử dụng Entity Framework Core Code-First và SQL Server để lưu trữ dữ liệu; xác thực JWT, phân quyền `Admin`/`Cashier`, kiểm tra dữ liệu bằng Data Annotations và cung cấp RESTful API.
- **`MiniSupermarket.WinForms` (Frontend Client):** Ứng dụng Windows Forms (.NET 8.0) đóng vai trò giao diện quản lý tại quầy, tích hợp màn hình đăng nhập (`FormLogin`), lưu trữ phiên làm việc (`SessionManager`), đính kèm `Bearer Token` trong mọi yêu cầu `HttpClient`, và phân quyền trực tiếp trên giao diện.

---

## 🛠️ 2. Công nghệ & Công cụ Sử dụng

- **Ngôn ngữ lập trình:** C# (.NET 8.0)
- **Backend:** ASP.NET Core Web API, Entity Framework Core 8, SQL Server, `Microsoft.AspNetCore.Authentication.JwtBearer`, Data Annotations, LINQ
- **Frontend:** Windows Forms App (.NET 8.0), `HttpClient`, `System.Net.Http.Json`, `SessionManager`
- **Kiểm thử API:** Swagger UI (`Swashbuckle.AspNetCore`) có tích hợp nút **Authorize (Bearer JWT)**
- **Môi trường phát triển:** Visual Studio 2022 / 2026

---

## 🗃️ 3. Cơ sở dữ liệu Thiên Ân

Database mặc định: `PhamDongMiniSupermarketDb`. EF Core migrations tạo sáu bảng:

- `Users`: tài khoản nhân viên, mật khẩu đã băm, vai trò và trạng thái.
- `Categories`: danh mục hàng hóa.
- `Products`: mã vạch, giá vốn, giá bán, đơn vị tính và tồn kho.
- `Customers`: thông tin khách hàng thành viên và điểm thưởng.
- `Orders`: hóa đơn bán hàng, khách hàng, thu ngân và tổng tiền.
- `OrderDetails`: sản phẩm, số lượng và giá tại thời điểm bán.

Các ràng buộc chính gồm mã vạch/số điện thoại/tên đăng nhập/mã hóa đơn duy nhất, khóa ngoại giữa các bảng, giá và tồn kho không âm, số lượng dòng hóa đơn lớn hơn 0. Seed data có 15 bản ghi cho mỗi bảng: 15 nhân viên, 15 danh mục, 15 sản phẩm, 15 khách hàng, 15 hóa đơn và 15 dòng chi tiết hóa đơn. Mật khẩu tài khoản demo được lưu bằng hash; mật khẩu kiểm thử là `123456`.

Để áp dụng migration, bảo đảm SQL Server Express đang chạy và chuỗi kết nối trong `MiniSupermarket.API/appsettings.json` trỏ đúng instance, sau đó chạy tại thư mục `MiniSupermarket.API`:

```powershell
dotnet ef database update
```

---

## 🔐 4. Các chức năng Bảo mật & Phân quyền

- **Xác thực JWT (`AuthController`):** Endpoint `POST /api/auth/login` kiểm tra tài khoản đang hoạt động trong bảng `Users`, xác minh mật khẩu đã băm, rồi cấp JWT ký bằng `HS256` (thời hạn 2 giờ).
  - Tài khoản mẫu Quản trị viên: `admin` / `123456` (Role: `Admin`)
  - Tài khoản mẫu Thu ngân: `cashier` / `123456` (Role: `Cashier`)
- **Bảo vệ API & Phân quyền (`[Authorize]`):**
  - `CategoriesController`: Yêu cầu JWT để thao tác dữ liệu danh mục SQL Server.
  - `CustomersController`: Đọc/ghi khách hàng vào SQL Server; cho phép `Admin` và `Cashier` xem, tìm kiếm, thêm mới; cập nhật và xóa chỉ dành cho `Admin`.
  - `ProductsController`: `GET /api/products/with-category` trả về sản phẩm cùng tên danh mục và cờ cảnh báo tồn kho thấp (tồn kho ≤ 20).
- **Validation dữ liệu (`Data Annotations`):** Ràng buộc `[Required]`, `[StringLength]`, `[RegularExpression]` (SĐT 10 số bắt đầu bằng `0`), `[Range]` (điểm tích lũy không âm) trên `Customer.cs` để API tự động trả về `400 BadRequest` khi dữ liệu không hợp lệ.
- **WinForms Client (`FormLogin` & `SessionManager`):**
  - Khởi chạy ứng dụng tại `FormLogin`, lưu `JwtToken` và `CurrentRole` vào `SessionManager`.
  - Đính kèm `Authorization: Bearer <token>` qua `GetAuthenticatedClient()` trên `FormCategoryManagement` và `FormCustomerManagement`.
  - Tự động khóa nút **Xóa** trên `FormCustomerManagement` khi đăng nhập bằng tài khoản `Cashier`.

---

## 📂 5. Cấu trúc Solution & Các phân hệ đã hoàn thành

```text
Mini-SuperMarket-PhamDong/
│
├── MiniSupermarket.API/                # Dự án Backend Web API
│   ├── Models/
│   │   ├── Category.cs                 # Thực thể Nhóm hàng hóa
│   │   ├── Product.cs                  # Thực thể sản phẩm & tồn kho
│   │   ├── Customer.cs                 # Thực thể Khách hàng thân thiết
│   │   ├── User.cs                     # Tài khoản nhân viên
│   │   ├── Order.cs                    # Hóa đơn
│   │   └── OrderDetail.cs              # Chi tiết hóa đơn
│   ├── Data/
│   │   └── SupermarketDbContext.cs     # EF Core DbContext, quan hệ & dữ liệu demo
│   ├── Migrations/                     # Lịch sử thay đổi schema Code-First
│   ├── Controllers/
│   │   ├── AuthController.cs           # API Đăng nhập & cấp phát JWT Token
│   │   ├── CategoriesController.cs     # API CRUD & Tìm kiếm Nhóm hàng (bảo vệ JWT)
│   │   ├── CustomersController.cs      # API CRUD, Tìm kiếm & Phân quyền Admin/Cashier
│   │   └── ProductsController.cs       # API sản phẩm kèm danh mục & cảnh báo tồn thấp
│   └── Program.cs                      # Cấu hình JWT Authentication, Authorization & Swagger UI
│
├── MiniSupermarket.WinForms/           # Dự án Frontend Windows Forms
│   ├── SessionManager.cs               # Lưu trữ JWT Token, CurrentRole & ApiClientService
│   ├── FormLogin.cs                    # Giao diện Đăng nhập hệ thống
│   ├── FormMain.cs                     # Giao diện điều hướng chính
│   ├── FormCategoryManagement.cs       # Giao diện Quản lý Nhóm hàng (gắn Bearer Token)
│   ├── FormCustomerManagement.cs       # Giao diện Quản lý Khách hàng (gắn Bearer Token & phân quyền UI)
│   └── Program.cs                      # Điểm khởi chạy ứng dụng (FormLogin)
│
└── README.md                           # Tài liệu mô tả dự án
```

---

## 🚀 6. Hướng dẫn Chạy và Kiểm thử Dự án

### Cách chạy đồng thời cả 2 Project trên Visual Studio
1. Mở tệp `Mini-SuperMarket-PhamDong.sln` bằng Visual Studio.
2. Nhấp chuột phải vào tên Solution (trên cùng) -> chọn **Properties**.
3. Chọn mục **Startup Project** -> tích chọn **Multiple startup projects**.
4. Thiết lập cột **Action** cho cả 2 project thành **Start**:
   - `MiniSupermarket.API` -> **Start**
   - `MiniSupermarket.WinForms` -> **Start**
5. Nhấn **Apply** -> **OK**, sau đó nhấn **F5** để khởi chạy đồng thời Web API (Swagger UI) và giao diện WinForms.

> **Lưu ý:** Cổng HTTPS mặc định của `MiniSupermarket.API` trong `launchSettings.json` là `https://localhost:7138/api/`, đã được cấu hình đồng bộ tại `SessionManager.cs`, `FormLogin.cs`, `FormCategoryManagement.cs` và `FormCustomerManagement.cs`.

---

## 👨‍💻 7. Tác giả

- **Họ tên sinh viên:** Phạm Đông
- **Mã sinh viên:** 2124110247
- **Lớp học phần:** CCQ2411G

---

# Buổi 4 - WinForms Shell, điều hướng động và RBAC

## Kiến trúc FormMainShell

- `FormMainShell` sử dụng bố cục Sidebar bên trái, Header phía trên và `panelMainContent` ở vùng trung tâm.
- Các form nghiệp vụ được nhúng theo mô hình Single-Form:
  - `TopLevel = false`
  - `FormBorderStyle = None`
  - `Dock = Fill`
- Khi chuyển form, form con hiện tại được đóng và giải phóng trước khi form mới được thêm vào vùng chứa.
- Màn hình đăng nhập và thanh bên dùng tên Bách hóa Tổng hợp Thiên Ân. Nút menu đang chọn có nền xanh lá, còn tiêu đề Header hiển thị tên màn hình đang mở.

## Form con động

- `FormPOS`: quét mã vạch, giỏ hàng, tính tiền thừa và thanh toán.
- `FormProductManagement`: xem, tìm, thêm, sửa, xóa sản phẩm và tồn kho.
- `FormCategoryManagement`: quản lý danh mục nhóm hàng.
- `FormCustomerManagement`: quản lý khách hàng thành viên.
- `FormUserManagement`: tạo tài khoản, đặt lại mật khẩu và khóa/mở tài khoản.
- `FormQuickReport`: xem tổng hóa đơn, doanh thu và mặt hàng bán chạy theo ngày.

## Phân quyền 3 vai trò

| Vai trò | Form khởi chạy mặc định | Form được phép mở |
|---|---|---|
| Admin | FormCategoryManagement | POS, Danh mục, Sản phẩm, Khách hàng, Báo cáo, Tài khoản |
| Cashier | FormPOS | POS, Khách hàng |
| Warehouse | FormProductManagement | Danh mục, Sản phẩm |

Ngoài việc ẩn nút trên Sidebar, `FormMainShell` kiểm tra lại `SessionManager.CurrentRole` trong sự kiện điều hướng và chặn thao tác tài chính/quản trị bằng logic cấp Action. Backend cũng bảo vệ các endpoint bằng JWT và `[Authorize(Roles = ...)]`.

Để kiểm thử theo đề, đăng nhập bằng `admin01`, `cashier01` và `ware01` với mật khẩu demo `123456`. API đăng nhập ánh xạ `admin01` sang `admin` và `ware01` sang `warehouse01` trong dữ liệu mẫu hiện có.

Trong POS, nhập số điện thoại rồi nhấn Enter để xem tên và hạng thành viên. Để trống số điện thoại khi bán cho khách vãng lai. Sau khi nhập đủ tiền khách đưa, nhấn F9 hoặc bấm **Thanh toán**. Chạy `dotnet ef database update` trong project API để áp dụng migration `AllowGuestOrders` trước khi thử bán cho khách vãng lai.

---

# Buổi 5 - ADO.NET, Stored Procedure, SqlTransaction & API Checkout POS

## 1. Ứng dụng Console thực hành (`Lab05_Tiet1_AdoNet`)

Project Console .NET 8.0 sử dụng `Microsoft.Data.SqlClient` với menu chạy 4 bài thực hành trong `Lab05_Tiet1_AdoNet/Program.cs`:

- `Exercises/Bai1_DemSanPham_Scalar.cs`: Đếm tổng số mặt hàng trong bảng `Products` bằng `ExecuteScalar()`.
- `Exercises/Bai2_CapNhatTonKho_NonQuery.cs`: Cập nhật tồn kho an toàn bằng `ExecuteNonQuery()` kết hợp `SqlParameter` (`SqlDbType.Int`).
- `Exercises/Bai3_DocDanhSach_DataReader.cs`: Đọc và hiển thị danh sách sản phẩm bằng `SqlDataReader`.
- `Exercises/Bai4_ThucHanhTransaction.cs`: Chuyển bài thực hành Tiết 4 vào thư mục `Exercises` (đã gỡ project rời `ThucHanhTransaction_Tiet4` khỏi solution) để kiểm chứng `SqlTransaction` và `Rollback()` khi trừ tồn kho SP 1 với `WITH (UPDLOCK)` rồi giả lập lỗi (`150 → 145 → Rollback → 150`).

## 2. Tra cứu mã vạch & mô hình ngắt kết nối (`AdoProductController.cs`)

Route: `api/ado-products`

- `GET /api/ado-products/barcode/{barcode}`: Tra cứu nhanh sản phẩm theo mã vạch bằng `SqlDataReader` (`CommandBehavior.SingleRow`, `SqlDbType.VarChar(50)`).
- `GET /api/ado-products/disconnected-cache`: Nạp dữ liệu sản phẩm vào `DataTable` bằng `SqlDataAdapter.Fill()` (mô hình ngắt kết nối).
- `GET /api/ado-products/filter-stock?minStock={n}`: Lọc các sản phẩm có `StockQuantity <= minStock`.
- `GET /api/ado-products/category-counts`: Thống kê số lượng sản phẩm theo từng danh mục bằng `DataTable`.

## 3. Báo cáo bằng Stored Procedure (`ReportsController.cs`)

Script SQL: `MiniSupermarket.API/Sql/Lab05_Tiet3_Reports.sql`  
DTO: `MiniSupermarket.API/Models/CashierRevenueDto.cs`  
Route: `api/Reports`

- `GET /api/Reports/revenue-by-cashier` → thực thi `dbo.sp_GetRevenueByCashier`.
- `GET /api/Reports/revenue-by-date-range?fromDate=...&toDate=...` → thực thi `dbo.sp_GetRevenueByDateRange`.
- `GET /api/Reports/top5-selling-products` → thực thi `dbo.sp_GetTop5SellingProducts`.

## 4. API Thanh toán & Hủy hóa đơn POS bọc trong `SqlTransaction` (`CheckoutController.cs`)

DTO: `MiniSupermarket.API/Models/CheckoutDtos.cs` (`CartItemCheckoutDto`, `CheckoutRequestDto`)  
Route: `api/Checkout`

- `POST /api/Checkout`: Thực hiện trọn vẹn luồng thanh toán trong một `SqlTransaction`:
  1. Tạo hóa đơn trong `Orders` và lấy mã khóa chính tự tăng bằng `OUTPUT INSERTED.OrderId` kết hợp `ExecuteScalar()`.
  2. Kiểm tra tồn kho thực tế bằng `SELECT ... WITH (UPDLOCK)` và lưu chi tiết vào `OrderDetails`.
  3. Trừ tồn kho trong `Products` (kèm điều kiện `StockQuantity >= @Qty`).
  4. Cộng điểm thưởng trong `Customers` (`10.000đ = 1 điểm`).
  5. Gọi `Commit()` khi toàn bộ bước thành công; gọi `Rollback()` an toàn khi phát sinh lỗi và trả về `400 BadRequest` (hoặc `500` nếu lỗi khi `Rollback`).
- `DELETE /api/Checkout/cancel/{orderId}` (bài tập mở rộng): Kiểm tra hóa đơn (hỗ trợ `CustomerId` nullable), hoàn trả tồn kho `Products`, khấu trừ điểm thưởng `Customers`, xóa `OrderDetails` trước rồi xóa `Orders` trong `SqlTransaction`.

Tất cả câu lệnh ADO.NET đều dùng khối `using`, `SqlParameter` khai báo rõ `SqlDbType` để chống SQL Injection và kiểm tra hợp lệ dữ liệu đầu vào (`Quantity > 0`, `UnitPrice >= 0`, `ProductId > 0`, `CashierUsername` tối đa 50 ký tự).

## 5. Kết quả kiểm thử & đối soát SQL Server (`.\SQLEXPRESS`, `PhamDongMiniSupermarketDb`)

- **Build:**
  - `dotnet build MiniSupermarket.API\MiniSupermarket.API.csproj --no-restore` → `0 Warning(s), 0 Error(s)`.
  - `dotnet build Lab05_Tiet1_AdoNet\Lab05_Tiet1_AdoNet.csproj --no-restore` → `0 Warning(s), 0 Error(s)`.
- **Bài 4 (`Lab05_Tiet1_AdoNet`):** Tồn kho SP 1 trước giao dịch `150` → trừ tạm thời `145` → giả lập lỗi → `Rollback()` → khôi phục đúng `150`.
- **Kịch bản 1 (`POST /api/Checkout` hợp lệ):** Trả về `200 OK` (`orderId: 16`, `totalItems: 5`, `finalAmount: 55000`, `rewardPointsAdded: 5`); DB cập nhật `OrderDetails` 2 dòng, `SP 1: 150 → 148`, `SP 5: 320 → 317`, điểm `KH 1: 120 → 125`.
- **Kịch bản 2 (`POST /api/Checkout` vượt tồn kho, SP 2 mua 999 > 40):** Trả về `400 BadRequest` và tự động `Rollback`; không sinh hóa đơn rác (`TOP 1 OrderId` vẫn là `16`), `SP 1` giữ nguyên `148`, điểm `KH 1` giữ nguyên `125`.
- **Kịch bản 3 (`DELETE /api/Checkout/cancel/16`):** Trả về `200 OK`; hoàn trả `SP 1 → 150`, `SP 2 → 40`, `SP 5 → 320`, `KH 1 → 120`, xóa sạch `OrderDetails` và `Orders` của hóa đơn `16` (đã reseed `dbo.Orders` về `15` để sẵn sàng kiểm thử tiếp trên Swagger UI).
- **Kịch bản 4 (`DELETE /api/Checkout/cancel/99999`):** Trả về `400 BadRequest` với thông báo không tìm thấy hóa đơn.

## 6. Ghi chú chạy lại

- Chạy script `MiniSupermarket.API/Sql/Lab05_Tiet3_Reports.sql` trên SQL Server nếu database mới chưa có các Stored Procedure báo cáo.
- Mở `MiniSupermarket.API` để kiểm thử các endpoint ADO.NET, Reports và Checkout trên Swagger UI.
- Chạy `Lab05_Tiet1_AdoNet` để thực hành lần lượt 4 bài Console (1–4).

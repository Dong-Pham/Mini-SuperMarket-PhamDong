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

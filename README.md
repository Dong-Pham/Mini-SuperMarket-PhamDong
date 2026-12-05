# 🛒 HỆ THỐNG QUẢN LÝ SIÊU THỊ MINI (MINISUPERMARKET SYSTEM)

> **Môn học:** Lập trình Ứng dụng .NET Core (Mã môn: 229162)  
> **Bài thực hành:** Buổi 1 & Buổi 2 – Xây dựng RESTful Web API (In-Memory), Bảo mật JWT, Phân quyền theo Vai trò (RBAC), Validation & Kết nối WinForms Client

---

## 🏗️ 1. Mô hình Kiến trúc Hệ thống (Client - Server)

Dự án được tổ chức theo mô hình phân tầng chuẩn mực gồm 2 project độc lập trong cùng một Solution:

- **`MiniSupermarket.API` (Backend):** Dự án ASP.NET Core Web API (.NET 8.0) chịu trách nhiệm quản lý dữ liệu, xác thực JWT (Stateless), phân quyền theo vai trò (`Admin`, `Cashier`), kiểm tra hợp lệ dữ liệu bằng Data Annotations và cung cấp các RESTful API chuẩn hóa (GET, POST, PUT, DELETE, Search).
- **`MiniSupermarket.WinForms` (Frontend Client):** Ứng dụng Windows Forms (.NET 8.0) đóng vai trò giao diện quản lý tại quầy, tích hợp màn hình đăng nhập (`FormLogin`), lưu trữ phiên làm việc (`SessionManager`), đính kèm `Bearer Token` trong mọi yêu cầu `HttpClient`, và phân quyền trực tiếp trên giao diện.

---

## 🛠️ 2. Công nghệ & Công cụ Sử dụng

- **Ngôn ngữ lập trình:** C# (.NET 8.0)
- **Backend:** ASP.NET Core Web API, `Microsoft.AspNetCore.Authentication.JwtBearer`, Data Annotations, Controllers, In-Memory Data, LINQ
- **Frontend:** Windows Forms App (.NET 8.0), `HttpClient`, `System.Net.Http.Json`, `SessionManager`
- **Kiểm thử API:** Swagger UI (`Swashbuckle.AspNetCore`) có tích hợp nút **Authorize (Bearer JWT)**
- **Môi trường phát triển:** Visual Studio 2022 / 2026

---

## 🔐 3. Các chức năng Bảo mật & Phân quyền (Buổi 2)

- **Xác thực JWT (`AuthController`):** Cung cấp endpoint `POST /api/auth/login` sinh JWT Token ký bằng thuật toán `HS256` (thời hạn 2 giờ) kèm Claims (`Name`, `Role`).
  - Tài khoản mẫu Quản trị viên: `admin` / `123456` (Role: `Admin`)
  - Tài khoản mẫu Thu ngân: `cashier` / `123456` (Role: `Cashier`)
- **Bảo vệ API & Phân quyền (`[Authorize]`):**
  - `CategoriesController`: Yêu cầu xác thực JWT để thao tác dữ liệu danh mục.
  - `CustomersController`: Cho phép cả `Admin` và `Cashier` Xem, Tìm kiếm, Thêm mới, Cập nhật (`[Authorize(Roles = "Admin,Cashier")]`); riêng chức năng Xóa chỉ dành cho `Admin` (`[Authorize(Roles = "Admin")]`).
- **Validation dữ liệu (`Data Annotations`):** Ràng buộc `[Required]`, `[StringLength]`, `[RegularExpression]` (SĐT 10 số bắt đầu bằng `0`), `[Range]` (điểm tích lũy không âm) trên `Customer.cs` để API tự động trả về `400 BadRequest` khi dữ liệu không hợp lệ.
- **WinForms Client (`FormLogin` & `SessionManager`):**
  - Khởi chạy ứng dụng tại `FormLogin`, lưu `JwtToken` và `CurrentRole` vào `SessionManager`.
  - Đính kèm `Authorization: Bearer <token>` qua `GetAuthenticatedClient()` trên `FormCategoryManagement` và `FormCustomerManagement`.
  - Tự động khóa nút **Xóa** trên `FormCustomerManagement` khi đăng nhập bằng tài khoản `Cashier`.

---

## 📂 4. Cấu trúc Solution & Các phân hệ đã hoàn thành

```text
Mini-SuperMarket-PhamDong/
│
├── MiniSupermarket.API/                # Dự án Backend Web API
│   ├── Models/
│   │   ├── Category.cs                 # Thực thể Nhóm hàng hóa
│   │   └── Customer.cs                 # Thực thể Khách hàng thân thiết (kèm Data Annotations)
│   ├── Controllers/
│   │   ├── AuthController.cs           # API Đăng nhập & cấp phát JWT Token
│   │   ├── CategoriesController.cs     # API CRUD & Tìm kiếm Nhóm hàng (bảo vệ JWT)
│   │   └── CustomersController.cs      # API CRUD, Tìm kiếm & Phân quyền Admin/Cashier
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

## 🚀 5. Hướng dẫn Chạy và Kiểm thử Dự án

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

## 👨‍💻 6. Tác giả

- **Họ tên sinh viên:** Phạm Đông
- **Mã sinh viên:** 2124110247
- **Lớp học phần:** CCQ2411G

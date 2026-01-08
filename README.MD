\# 🏥 Morgue Manager



<div align="center">



!\[.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=for-the-badge\&logo=dotnet\&logoColor=white)

!\[MAUI](https://img.shields.io/badge/MAUI-Blazor\_Hybrid-512BD4?style=for-the-badge\&logo=dotnet\&logoColor=white)

!\[License](https://img.shields.io/badge/License-MIT-green?style=for-the-badge)

!\[Platform](https://img.shields.io/badge/Platform-Windows-0078D6?style=for-the-badge\&logo=windows\&logoColor=white)



\*\*Hệ thống Quản lý Nhà xác hiện đại - Giải pháp số hóa toàn diện cho các cơ sở y tế\*\*



\[Tính năng](#-tính-năng-chính) • \[Cài đặt](#-cài-đặt) • \[Hướng dẫn sử dụng](#-hướng-dẫn-sử-dụng) • \[Kiến trúc](#-kiến-trúc-hệ-thống) • \[Đóng góp](#-đóng-góp)



</div>



---



\## 📋 Giới thiệu



\*\*Morgue Manager\*\* là ứng dụng quản lý nhà xác chuyên nghiệp được xây dựng trên nền tảng .NET 8 với MAUI Blazor Hybrid. Hệ thống giúp số hóa và tối ưu hóa quy trình quản lý tại các bệnh viện và trung tâm y tế, bao gồm:



\- 📝 Quản lý thông tin thi thể

\- 🗄️ Theo dõi hệ thống ngăn lưu trữ  

\- 📅 Lập lịch và quản lý ca trực

\- 📊 Báo cáo thống kê trực quan



---



\## ✨ Tính năng chính



\### 👤 Quản lý Người dùng

| Tính năng | Mô tả |

|-----------|-------|

| Đăng nhập/Đăng xuất | Xác thực an toàn với username/password |

| Quản lý tài khoản | Thêm, sửa, xóa, khóa tài khoản |

| Phân quyền | Hỗ trợ vai trò Admin và Staff |



\### 🏥 Quản lý Thi thể

| Tính năng | Mô tả |

|-----------|-------|

| Tiếp nhận | Nhập đầy đủ thông tin: họ tên, giới tính, tuổi, nguyên nhân tử vong |

| Gán ngăn | Tự động hoặc thủ công gán ngăn lưu trữ |

| Theo dõi trạng thái | Tiếp nhận → Lưu kho → Bàn giao |

| Quản lý thân nhân | Lưu thông tin liên lạc người thân |

| Quản lý tư trang | Ghi nhận tài sản cá nhân kèm theo |

| Tìm kiếm \& Lọc | Tìm theo mã, tên, trạng thái, ngày |



\### 🗄️ Quản lý Ngăn lưu trữ

| Tính năng | Mô tả |

|-----------|-------|

| Sơ đồ trực quan | Hiển thị sơ đồ ngăn theo khu A/B |

| Trạng thái | Trống, Đang sử dụng, Bảo trì, Chờ vệ sinh |

| Cảnh báo hết hạn | Thông báo thi thể quá hạn lưu trữ |

| Lịch sử bảo trì | Ghi nhận các lần bảo trì, vệ sinh |



\### 📅 Quản lý Ca trực

| Tính năng | Mô tả |

|-----------|-------|

| Tạo ca trực | 4 ca: Sáng, Chiều, Tối, Khuya |

| Phân lịch | Gán nhân viên vào ca theo ngày |

| Check-in/Check-out | Xác nhận vào/ra ca |

| Ghi hoạt động | Ghi nhận công việc trong ca |



\### 📊 Báo cáo \& Thống kê

| Tính năng | Mô tả |

|-----------|-------|

| Dashboard | Tổng quan số liệu realtime |

| Biểu đồ | Thống kê tiếp nhận, bàn giao theo thời gian |

| Xuất báo cáo | Hỗ trợ PDF và Excel |



---



\## 🛠 Công nghệ sử dụng



\### Framework \& Platform

| Công nghệ | Phiên bản | Mô tả |

|-----------|-----------|-------|

| .NET | 8.0 | Framework chính |

| MAUI Blazor Hybrid | 8.0 | Cross-platform UI |

| ASP.NET Core | 8.0 | Web API Backend |

| Entity Framework Core | 8.0 | ORM |



\### Thư viện

| Thư viện | Mô tả |

|----------|-------|

| FluentValidation | Validate dữ liệu |

| QRCoder | Tạo mã QR |

| ClosedXML | Xuất Excel |

| QuestPDF | Tạo PDF |

| Serilog | Logging |



\### Database

\- \*\*Development\*\*: SQLite

\- \*\*Production\*\*: SQL Server (có thể mở rộng)



---



\## 🏗 Kiến trúc hệ thống



Dự án được xây dựng theo mô hình \*\*Clean Architecture\*\* với 4 layer:



```

MorgueManager/

├── 📁 MorgueManager.Core/              # 🏛️ Domain Layer

│   ├── Common/                         # Base classes

│   ├── DTOs/                           # Data Transfer Objects

│   ├── Entities/                       # Entity classes

│   ├── Enums/                          # Enumerations

│   ├── Interfaces/                     # Service interfaces

│   └── Validators/                     # FluentValidation rules

│

├── 📁 MorgueManager.Infrastructure/    # 🔧 Infrastructure Layer

│   ├── Data/                           # DbContext

│   ├── Configurations/                 # Entity configurations

│   ├── Migrations/                     # EF Core migrations

│   ├── Repositories/                   # Generic repository

│   └── Services/                       # Business logic

│

├── 📁 MorgueManager.WebAPI/            # 🌐 API Layer

│   ├── Controllers/                    # API endpoints

│   └── Program.cs                      # Entry point

│

└── 📁 MorgueManager.MauiApp/           # 📱 Presentation Layer

&nbsp;   ├── Components/                     # Blazor components

&nbsp;   │   ├── Layout/                     # Layout components

&nbsp;   │   ├── Shared/                     # Shared components

&nbsp;   │   └── Pages/                      # Page components

&nbsp;   ├── Services/                       # Client-side services

&nbsp;   └── wwwroot/                        # Static files

```



\### Sơ đồ kiến trúc



```

┌─────────────────────────────────────────────────────────────────┐

│                     PRESENTATION LAYER                          │

│                   MorgueManager.MauiApp                         │

│              (Blazor Hybrid Components)                         │

└─────────────────────────────────────────────────────────────────┘

&nbsp;                             │ HTTP Requests

&nbsp;                             ▼

┌─────────────────────────────────────────────────────────────────┐

│                        API LAYER                                 │

│                   MorgueManager.WebAPI                          │

│                    (REST Controllers)                           │

└─────────────────────────────────────────────────────────────────┘

&nbsp;                             │ Dependency Injection

&nbsp;                             ▼

┌─────────────────────────────────────────────────────────────────┐

│                   INFRASTRUCTURE LAYER                           │

│               MorgueManager.Infrastructure                       │

│           (Services, Repositories, DbContext)                   │

└─────────────────────────────────────────────────────────────────┘

&nbsp;                             │ Implements Interfaces

&nbsp;                             ▼

┌─────────────────────────────────────────────────────────────────┐

│                       CORE LAYER                                 │

│                   MorgueManager.Core                            │

│           (Entities, DTOs, Interfaces, Validators)              │

└─────────────────────────────────────────────────────────────────┘

```



---



\## 📥 Cài đặt



\### Yêu cầu hệ thống



\- \*\*OS\*\*: Windows 10/11 (64-bit)

\- \*\*.NET SDK\*\*: 8.0 trở lên

\- \*\*Visual Studio 2022\*\* với các workload:

&nbsp; - ASP.NET and web development

&nbsp; - .NET Multi-platform App UI development



\### Hướng dẫn cài đặt



1\. \*\*Clone repository\*\*

```bash

git clone <repository-url>

cd MorgueManager

```



2\. \*\*Restore packages\*\*

```bash

dotnet restore

```



3\. \*\*Build solution\*\*

```bash

dotnet build

```



---



\## 🚀 Hướng dẫn sử dụng



\### Chạy Web API



```bash

cd MorgueManager.WebAPI

dotnet run

\# API chạy tại: https://localhost:7xxx

```



\### Chạy MAUI App



```bash

cd MorgueManager.MauiApp

dotnet run -f net8.0-windows10.0.19041.0

```



\### Chạy từ Visual Studio



1\. Mở `MorgueManager.slnx` trong Visual Studio 2022

2\. Set `MorgueManager.MauiApp` làm Startup Project

3\. Nhấn \*\*F5\*\* để chạy



\### Tài khoản mặc định



| Vai trò | Username | Password |

|---------|----------|----------|

| Admin | admin | admin123 |

| Staff | staff | staff123 |



---



\## 📦 Đóng gói \& Phân phối



\### MSIX Package (Khuyến nghị)



```bash

cd MorgueManager.MauiApp

dotnet publish -f net8.0-windows10.0.19041.0 -c Release

```



\### Self-Contained Executable



```bash

dotnet publish -f net8.0-windows10.0.19041.0 -c Release -r win-x64 --self-contained true

```



\### Single File Executable



```bash

dotnet publish -f net8.0-windows10.0.19041.0 -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true

```



---



\## 📁 Cấu trúc Database



\### Các Entity chính



| Entity | Mô tả |

|--------|-------|

| `AppUser` | Người dùng hệ thống |

| `Corpse` | Thi thể được quản lý |

| `Storage` | Ngăn lưu trữ |

| `Shift` | Ca trực |

| `Schedule` | Lịch phân ca |

| `ShiftActivity` | Hoạt động trong ca |

| `MaintenanceLog` | Lịch sử bảo trì ngăn |

| `PersonalBelonging` | Tư trang cá nhân |



\### Migration



```bash

\# Thêm migration mới

dotnet ef migrations add <MigrationName> -p MorgueManager.Infrastructure -s MorgueManager.WebAPI



\# Cập nhật database

dotnet ef database update -p MorgueManager.Infrastructure -s MorgueManager.WebAPI

```



---



\## 🐳 Docker



```bash

\# Build image

docker build -t morgue-manager .



\# Run container

docker run -p 8080:80 morgue-manager

```



---



\## 🤝 Đóng góp



Chúng tôi hoan nghênh mọi đóng góp! Vui lòng:



1\. Fork repository

2\. Tạo branch mới (`git checkout -b feature/AmazingFeature`)

3\. Commit changes (`git commit -m 'Add some AmazingFeature'`)

4\. Push to branch (`git push origin feature/AmazingFeature`)

5\. Mở Pull Request



---



\## 📄 License



Distributed under the MIT License. See `LICENSE` for more information.



---



\## 📞 Liên hệ



\- \*\*Email\*\*: contact@morguemanager.com

\- \*\*Website\*\*: https://morguemanager.com

\- \*\*Issues\*\*: \[GitHub Issues](https://github.com/your-repo/morgue-manager/issues)



---



<div align="center">



\*\*⭐ Nếu dự án hữu ích, hãy cho chúng tôi một star! ⭐\*\*



Made with ❤️ using .NET MAUI Blazor Hybrid



</div>




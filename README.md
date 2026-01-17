# 🎓 Student Management System

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-MVC-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![Entity Framework](https://img.shields.io/badge/Entity%20Framework-Core-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL%20Server-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)
![Bootstrap](https://img.shields.io/badge/Bootstrap-5.3-7952B3?style=for-the-badge&logo=bootstrap&logoColor=white)

Hệ thống quản lý sinh viên đầy đủ tính năng được xây dựng bằng **ASP.NET Core MVC**.

## ✨ Features

### 🔐 Authentication & Authorization
- Đăng ký, Đăng nhập, Đăng xuất
- Phân quyền theo Role (Admin, Teacher, Student)
- ASP.NET Core Identity

### 👨‍🎓 Student Management
- CRUD sinh viên
- Quản lý thông tin cá nhân
- Liên kết với khóa học

### 📚 Course & Subject Management
- Quản lý khóa học
- Quản lý môn học với mã môn, số tín chỉ
- Liên kết môn học với khóa học

### 📊 Grade Management
- Nhập điểm giữa kỳ, cuối kỳ
- Tự động tính điểm tổng kết (40% GK + 60% CK)
- Xếp loại A, B, C, D, F
- Trạng thái Đạt/Không đạt

### 📝 Exam Attempts
- Quản lý số lần thi (tối đa 3 lần/loại)
- Theo dõi lịch sử các lần thi
- Tự động lấy điểm cao nhất

## 🛠️ Tech Stack

| Layer | Technology |
|-------|------------|
| **Framework** | ASP.NET Core 8.0 MVC |
| **Language** | C# 12 |
| **Database** | SQL Server |
| **ORM** | Entity Framework Core 8 |
| **Authentication** | ASP.NET Core Identity |
| **Frontend** | Bootstrap 5, Bootstrap Icons |
| **Font** | Google Fonts (Inter) |

## 📁 Project Structure

```
StudentManagement/
├── Controllers/         # MVC Controllers
│   ├── AccountController.cs
│   ├── StudentsController.cs
│   ├── CoursesController.cs
│   ├── SubjectsController.cs
│   ├── GradesController.cs
│   └── ExamAttemptsController.cs
├── Models/              # Data Models
│   ├── ApplicationUser.cs
│   ├── Student.cs
│   ├── Course.cs
│   ├── Subject.cs
│   ├── Grade.cs
│   └── ExamAttempt.cs
├── Views/               # Razor Views
├── Data/                # DbContext
└── wwwroot/             # Static files
```

## 🚀 Getting Started

### Prerequisites
- .NET 8.0 SDK
- SQL Server

### Installation

1. Clone the repository
```bash
git clone https://github.com/mabu0410/StudentManagement.git
cd StudentManagement
```

2. Update connection string in `appsettings.json`

3. Run migrations
```bash
dotnet ef database update
```

4. Run the application
```bash
dotnet run
```

5. Open browser at `http://localhost:5050`

### Default Admin Account
- **Email:** admin@studentmanagement.com
- **Password:** Admin@123

## 📸 Screenshots

*Coming soon...*

## 📄 License

This project is open source and available under the MIT License.

---

⭐ **If you find this project helpful, please give it a star!**

using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using StudentManagement.Models;

namespace StudentManagement.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Subject> Subjects { get; set; }
        public DbSet<Grade> Grades { get; set; }
        public DbSet<ExamAttempt> ExamAttempts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Cấu hình index cho StudentCode (unique)
            modelBuilder.Entity<Student>()
                .HasIndex(s => s.StudentCode)
                .IsUnique();

            // Cấu hình index cho SubjectCode (unique)
            modelBuilder.Entity<Subject>()
                .HasIndex(s => s.SubjectCode)
                .IsUnique();

            // Cấu hình unique constraint cho Grade (1 sinh viên - 1 môn - 1 học kỳ)
            modelBuilder.Entity<Grade>()
                .HasIndex(g => new { g.StudentId, g.SubjectId, g.Semester })
                .IsUnique();

            // Seed Courses
            modelBuilder.Entity<Course>().HasData(
                new Course { Id = 1, CourseName = "Công nghệ thông tin", Description = "Ngành đào tạo về phần mềm và hệ thống", Credits = 4, CreatedAt = new DateTime(2024, 1, 1) },
                new Course { Id = 2, CourseName = "Khoa học máy tính", Description = "Nghiên cứu thuật toán và lý thuyết tính toán", Credits = 4, CreatedAt = new DateTime(2024, 1, 1) },
                new Course { Id = 3, CourseName = "Kỹ thuật phần mềm", Description = "Phát triển và quản lý dự án phần mềm", Credits = 3, CreatedAt = new DateTime(2024, 1, 1) },
                new Course { Id = 4, CourseName = "An toàn thông tin", Description = "Bảo mật hệ thống và dữ liệu", Credits = 3, CreatedAt = new DateTime(2024, 1, 1) }
            );

            // Seed Students
            modelBuilder.Entity<Student>().HasData(
                new Student
                {
                    Id = 1,
                    StudentCode = "SV001",
                    FullName = "Nguyễn Văn A",
                    DateOfBirth = new DateTime(2000, 1, 15),
                    Gender = "Nam",
                    Email = "nguyenvana@email.com",
                    PhoneNumber = "0901234567",
                    Address = "Hà Nội",
                    CourseId = 1,
                    CreatedAt = new DateTime(2024, 1, 1)
                },
                new Student
                {
                    Id = 2,
                    StudentCode = "SV002",
                    FullName = "Trần Thị B",
                    DateOfBirth = new DateTime(2001, 5, 20),
                    Gender = "Nữ",
                    Email = "tranthib@email.com",
                    PhoneNumber = "0909876543",
                    Address = "Hồ Chí Minh",
                    CourseId = 2,
                    CreatedAt = new DateTime(2024, 1, 1)
                },
                new Student
                {
                    Id = 3,
                    StudentCode = "SV003",
                    FullName = "Lê Văn C",
                    DateOfBirth = new DateTime(2000, 8, 10),
                    Gender = "Nam",
                    Email = "levanc@email.com",
                    PhoneNumber = "0912345678",
                    Address = "Đà Nẵng",
                    CourseId = 1,
                    CreatedAt = new DateTime(2024, 1, 1)
                }
            );

            // Seed Subjects
            modelBuilder.Entity<Subject>().HasData(
                new Subject { Id = 1, SubjectCode = "MATH101", SubjectName = "Toán cao cấp", Description = "Đại số tuyến tính và giải tích", Credits = 3, CourseId = 1, CreatedAt = new DateTime(2024, 1, 1) },
                new Subject { Id = 2, SubjectCode = "CS101", SubjectName = "Nhập môn lập trình", Description = "Cơ bản về lập trình với C/C++", Credits = 4, CourseId = 1, CreatedAt = new DateTime(2024, 1, 1) },
                new Subject { Id = 3, SubjectCode = "CS201", SubjectName = "Cấu trúc dữ liệu và giải thuật", Description = "Các cấu trúc dữ liệu và thuật toán cơ bản", Credits = 4, CourseId = 1, CreatedAt = new DateTime(2024, 1, 1) },
                new Subject { Id = 4, SubjectCode = "CS301", SubjectName = "Cơ sở dữ liệu", Description = "Thiết kế và quản lý cơ sở dữ liệu", Credits = 3, CourseId = 1, CreatedAt = new DateTime(2024, 1, 1) },
                new Subject { Id = 5, SubjectCode = "CS401", SubjectName = "Mạng máy tính", Description = "Kiến trúc và giao thức mạng", Credits = 3, CourseId = 4, CreatedAt = new DateTime(2024, 1, 1) }
            );
        }
    }
}

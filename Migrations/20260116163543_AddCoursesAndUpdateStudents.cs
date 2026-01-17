using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace StudentManagement.Migrations
{
    /// <inheritdoc />
    public partial class AddCoursesAndUpdateStudents : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 1. Tạo bảng Courses mới
            migrationBuilder.CreateTable(
                name: "Courses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CourseName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Credits = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Courses", x => x.Id);
                });

            // 2. Seed data cho Courses
            migrationBuilder.InsertData(
                table: "Courses",
                columns: new[] { "Id", "CourseName", "CreatedAt", "Credits", "Description" },
                values: new object[,]
                {
                    { 1, "Công nghệ thông tin", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, "Ngành đào tạo về phần mềm và hệ thống" },
                    { 2, "Khoa học máy tính", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, "Nghiên cứu thuật toán và lý thuyết tính toán" },
                    { 3, "Kỹ thuật phần mềm", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, "Phát triển và quản lý dự án phần mềm" },
                    { 4, "An toàn thông tin", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, "Bảo mật hệ thống và dữ liệu" }
                });

            // 3. Xóa cột ClassName cũ trong bảng Students (nếu có)
            migrationBuilder.Sql(@"
                IF EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'Students') AND name = 'ClassName')
                BEGIN
                    ALTER TABLE [Students] DROP COLUMN [ClassName];
                END
            ");

            // 4. Thêm cột CourseId vào bảng Students (nếu chưa có)
            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'Students') AND name = 'CourseId')
                BEGIN
                    ALTER TABLE [Students] ADD [CourseId] int NULL;
                END
            ");

            // 5. Thêm cột UpdatedAt vào bảng Students (nếu chưa có)
            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'Students') AND name = 'UpdatedAt')
                BEGIN
                    ALTER TABLE [Students] ADD [UpdatedAt] datetime2 NULL;
                END
            ");

            // 6. Tạo index cho CourseId (nếu chưa có)
            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Students_CourseId' AND object_id = OBJECT_ID('Students'))
                BEGIN
                    CREATE INDEX [IX_Students_CourseId] ON [Students] ([CourseId]);
                END
            ");

            // 7. Tạo index unique cho StudentCode (nếu chưa có)
            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Students_StudentCode' AND object_id = OBJECT_ID('Students'))
                BEGIN
                    CREATE UNIQUE INDEX [IX_Students_StudentCode] ON [Students] ([StudentCode]);
                END
            ");

            // 8. Thêm foreign key constraint (nếu chưa có)
            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_Students_Courses_CourseId')
                BEGIN
                    ALTER TABLE [Students] ADD CONSTRAINT [FK_Students_Courses_CourseId] 
                    FOREIGN KEY ([CourseId]) REFERENCES [Courses] ([Id]);
                END
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Xóa foreign key
            migrationBuilder.Sql(@"
                IF EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_Students_Courses_CourseId')
                BEGIN
                    ALTER TABLE [Students] DROP CONSTRAINT [FK_Students_Courses_CourseId];
                END
            ");

            // Xóa indexes
            migrationBuilder.Sql(@"
                IF EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Students_CourseId' AND object_id = OBJECT_ID('Students'))
                BEGIN
                    DROP INDEX [IX_Students_CourseId] ON [Students];
                END
            ");

            // Xóa cột CourseId
            migrationBuilder.Sql(@"
                IF EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'Students') AND name = 'CourseId')
                BEGIN
                    ALTER TABLE [Students] DROP COLUMN [CourseId];
                END
            ");

            // Xóa cột UpdatedAt
            migrationBuilder.Sql(@"
                IF EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'Students') AND name = 'UpdatedAt')
                BEGIN
                    ALTER TABLE [Students] DROP COLUMN [UpdatedAt];
                END
            ");

            // Xóa bảng Courses
            migrationBuilder.DropTable(
                name: "Courses");
        }
    }
}

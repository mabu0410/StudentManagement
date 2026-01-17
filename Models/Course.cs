using System.ComponentModel.DataAnnotations;

namespace StudentManagement.Models
{
    public class Course
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên khóa học là bắt buộc")]
        [StringLength(100)]
        [Display(Name = "Tên khóa học")]
        public string CourseName { get; set; } = string.Empty;

        [StringLength(500)]
        [Display(Name = "Mô tả")]
        public string? Description { get; set; }

        [Display(Name = "Số tín chỉ")]
        [Range(1, 10, ErrorMessage = "Số tín chỉ từ 1-10")]
        public int Credits { get; set; } = 3;

        [Display(Name = "Ngày tạo")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation property
        public virtual ICollection<Student>? Students { get; set; }
    }
}

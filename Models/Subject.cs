using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentManagement.Models
{
    public class Subject
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Mã môn học là bắt buộc")]
        [StringLength(20)]
        [Display(Name = "Mã môn học")]
        public string SubjectCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tên môn học là bắt buộc")]
        [StringLength(100)]
        [Display(Name = "Tên môn học")]
        public string SubjectName { get; set; } = string.Empty;

        [StringLength(500)]
        [Display(Name = "Mô tả")]
        public string? Description { get; set; }

        [Display(Name = "Số tín chỉ")]
        [Range(1, 10, ErrorMessage = "Số tín chỉ từ 1-10")]
        public int Credits { get; set; } = 3;

        [Display(Name = "Khóa học")]
        public int? CourseId { get; set; }

        [ForeignKey("CourseId")]
        public virtual Course? Course { get; set; }

        [Display(Name = "Ngày tạo")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation property
        public virtual ICollection<Grade>? Grades { get; set; }
    }
}

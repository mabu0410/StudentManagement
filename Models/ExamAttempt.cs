using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentManagement.Models
{
    public class ExamAttempt
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "Bảng điểm")]
        public int GradeId { get; set; }

        [Required]
        [Display(Name = "Lần thi thứ")]
        [Range(1, 5, ErrorMessage = "Số lần thi từ 1-5")]
        public int AttemptNumber { get; set; }

        [Required]
        [StringLength(20)]
        [Display(Name = "Loại thi")]
        public string ExamType { get; set; } = string.Empty; // "Midterm" / "Final"

        [Required]
        [Display(Name = "Điểm")]
        [Range(0, 10, ErrorMessage = "Điểm từ 0-10")]
        [Column(TypeName = "decimal(4,2)")]
        public decimal Score { get; set; }

        [Required]
        [Display(Name = "Ngày thi")]
        [DataType(DataType.Date)]
        public DateTime ExamDate { get; set; }

        [StringLength(500)]
        [Display(Name = "Ghi chú")]
        public string? Notes { get; set; }

        [Display(Name = "Ngày tạo")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation property
        [ForeignKey("GradeId")]
        public virtual Grade? Grade { get; set; }
    }
}

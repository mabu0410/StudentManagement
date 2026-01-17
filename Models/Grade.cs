using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentManagement.Models
{
    public class Grade
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "Sinh viên")]
        public int StudentId { get; set; }

        [Required]
        [Display(Name = "Môn học")]
        public int SubjectId { get; set; }

        [Display(Name = "Điểm giữa kỳ")]
        [Range(0, 10, ErrorMessage = "Điểm từ 0-10")]
        [Column(TypeName = "decimal(4,2)")]
        public decimal? MidtermScore { get; set; }

        [Display(Name = "Điểm cuối kỳ")]
        [Range(0, 10, ErrorMessage = "Điểm từ 0-10")]
        [Column(TypeName = "decimal(4,2)")]
        public decimal? FinalScore { get; set; }

        [Display(Name = "Điểm tổng kết")]
        [Column(TypeName = "decimal(4,2)")]
        public decimal? TotalScore { get; set; }

        [StringLength(2)]
        [Display(Name = "Điểm chữ")]
        public string? LetterGrade { get; set; }

        [StringLength(20)]
        [Display(Name = "Trạng thái")]
        public string? Status { get; set; }

        [Required(ErrorMessage = "Học kỳ là bắt buộc")]
        [StringLength(20)]
        [Display(Name = "Học kỳ")]
        public string Semester { get; set; } = string.Empty;

        [Display(Name = "Ngày cập nhật")]
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        // Navigation properties
        [ForeignKey("StudentId")]
        public virtual Student? Student { get; set; }

        [ForeignKey("SubjectId")]
        public virtual Subject? Subject { get; set; }

        public virtual ICollection<ExamAttempt>? ExamAttempts { get; set; }

        // Helper method to calculate total score
        public void CalculateTotalScore()
        {
            if (MidtermScore.HasValue && FinalScore.HasValue)
            {
                // 40% midterm + 60% final
                TotalScore = (MidtermScore.Value * 0.4m) + (FinalScore.Value * 0.6m);
                TotalScore = Math.Round(TotalScore.Value, 2);
                
                // Calculate letter grade
                LetterGrade = TotalScore switch
                {
                    >= 8.5m => "A",
                    >= 7.0m => "B",
                    >= 5.5m => "C",
                    >= 4.0m => "D",
                    _ => "F"
                };

                // Set status
                Status = TotalScore >= 4.0m ? "Đạt" : "Không đạt";
            }
        }
    }
}

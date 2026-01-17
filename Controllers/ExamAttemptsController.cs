using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagement.Data;
using StudentManagement.Models;

namespace StudentManagement.Controllers
{
    [Authorize(Roles = "Admin,Teacher")]
    public class ExamAttemptsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private const int MaxAttempts = 3; // Maximum attempts per exam type

        public ExamAttemptsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: ExamAttempts?gradeId=5
        [AllowAnonymous]
        public async Task<IActionResult> Index(int? gradeId)
        {
            if (gradeId == null)
            {
                return NotFound();
            }

            var grade = await _context.Grades
                .Include(g => g.Student)
                .Include(g => g.Subject)
                .Include(g => g.ExamAttempts)
                .FirstOrDefaultAsync(g => g.Id == gradeId);

            if (grade == null)
            {
                return NotFound();
            }

            ViewBag.Grade = grade;
            ViewBag.MaxAttempts = MaxAttempts;

            // Count attempts by type
            var midtermCount = grade.ExamAttempts?.Count(e => e.ExamType == "Midterm") ?? 0;
            var finalCount = grade.ExamAttempts?.Count(e => e.ExamType == "Final") ?? 0;
            ViewBag.MidtermCount = midtermCount;
            ViewBag.FinalCount = finalCount;
            ViewBag.CanAddMidterm = midtermCount < MaxAttempts;
            ViewBag.CanAddFinal = finalCount < MaxAttempts;

            var attempts = grade.ExamAttempts?.OrderBy(e => e.ExamType).ThenBy(e => e.AttemptNumber).ToList() 
                          ?? new List<ExamAttempt>();

            return View(attempts);
        }

        // GET: ExamAttempts/Create?gradeId=5
        public async Task<IActionResult> Create(int? gradeId, string? examType)
        {
            if (gradeId == null)
            {
                return NotFound();
            }

            var grade = await _context.Grades
                .Include(g => g.Student)
                .Include(g => g.Subject)
                .Include(g => g.ExamAttempts)
                .FirstOrDefaultAsync(g => g.Id == gradeId);

            if (grade == null)
            {
                return NotFound();
            }

            // Check attempt limit
            var currentCount = grade.ExamAttempts?.Count(e => e.ExamType == examType) ?? 0;
            if (currentCount >= MaxAttempts)
            {
                TempData["ErrorMessage"] = $"Đã đạt giới hạn {MaxAttempts} lần thi cho loại {examType}";
                return RedirectToAction(nameof(Index), new { gradeId });
            }

            ViewBag.Grade = grade;

            var attempt = new ExamAttempt
            {
                GradeId = gradeId.Value,
                ExamType = examType ?? "Midterm",
                AttemptNumber = currentCount + 1,
                ExamDate = DateTime.Today
            };

            return View(attempt);
        }

        // POST: ExamAttempts/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("GradeId,AttemptNumber,ExamType,Score,ExamDate,Notes")] ExamAttempt attempt)
        {
            var grade = await _context.Grades
                .Include(g => g.Student)
                .Include(g => g.Subject)
                .Include(g => g.ExamAttempts)
                .FirstOrDefaultAsync(g => g.Id == attempt.GradeId);

            if (grade == null)
            {
                return NotFound();
            }

            // Check attempt limit
            var currentCount = grade.ExamAttempts?.Count(e => e.ExamType == attempt.ExamType) ?? 0;
            if (currentCount >= MaxAttempts)
            {
                TempData["ErrorMessage"] = $"Đã đạt giới hạn {MaxAttempts} lần thi cho loại {attempt.ExamType}";
                return RedirectToAction(nameof(Index), new { gradeId = attempt.GradeId });
            }

            if (ModelState.IsValid)
            {
                attempt.AttemptNumber = currentCount + 1;
                attempt.CreatedAt = DateTime.Now;
                _context.Add(attempt);
                await _context.SaveChangesAsync();

                // Update grade with the latest attempt score
                await UpdateGradeScore(grade, attempt.ExamType);

                TempData["SuccessMessage"] = $"Thêm lần thi {attempt.ExamType} thứ {attempt.AttemptNumber} thành công!";
                return RedirectToAction(nameof(Index), new { gradeId = attempt.GradeId });
            }

            ViewBag.Grade = grade;
            return View(attempt);
        }

        // GET: ExamAttempts/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var attempt = await _context.ExamAttempts
                .Include(e => e.Grade)
                    .ThenInclude(g => g!.Student)
                .Include(e => e.Grade)
                    .ThenInclude(g => g!.Subject)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (attempt == null)
            {
                return NotFound();
            }

            ViewBag.Grade = attempt.Grade;
            return View(attempt);
        }

        // POST: ExamAttempts/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,GradeId,AttemptNumber,ExamType,Score,ExamDate,Notes,CreatedAt")] ExamAttempt attempt)
        {
            if (id != attempt.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(attempt);
                    await _context.SaveChangesAsync();

                    // Update grade with the latest attempt score
                    var grade = await _context.Grades
                        .Include(g => g.ExamAttempts)
                        .FirstOrDefaultAsync(g => g.Id == attempt.GradeId);
                    
                    if (grade != null)
                    {
                        await UpdateGradeScore(grade, attempt.ExamType);
                    }

                    TempData["SuccessMessage"] = "Cập nhật lần thi thành công!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ExamAttemptExists(attempt.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index), new { gradeId = attempt.GradeId });
            }

            var gradeForView = await _context.Grades
                .Include(g => g.Student)
                .Include(g => g.Subject)
                .FirstOrDefaultAsync(g => g.Id == attempt.GradeId);
            ViewBag.Grade = gradeForView;
            return View(attempt);
        }

        // GET: ExamAttempts/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var attempt = await _context.ExamAttempts
                .Include(e => e.Grade)
                    .ThenInclude(g => g!.Student)
                .Include(e => e.Grade)
                    .ThenInclude(g => g!.Subject)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (attempt == null)
            {
                return NotFound();
            }

            return View(attempt);
        }

        // POST: ExamAttempts/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var attempt = await _context.ExamAttempts.FindAsync(id);
            if (attempt != null)
            {
                var gradeId = attempt.GradeId;
                var examType = attempt.ExamType;
                
                _context.ExamAttempts.Remove(attempt);
                await _context.SaveChangesAsync();

                // Update grade score
                var grade = await _context.Grades
                    .Include(g => g.ExamAttempts)
                    .FirstOrDefaultAsync(g => g.Id == gradeId);
                
                if (grade != null)
                {
                    await UpdateGradeScore(grade, examType);
                }

                TempData["SuccessMessage"] = "Xóa lần thi thành công!";
                return RedirectToAction(nameof(Index), new { gradeId });
            }
            return RedirectToAction("Index", "Grades");
        }

        private async Task UpdateGradeScore(Grade grade, string examType)
        {
            // Get the highest score for the exam type
            var attempts = await _context.ExamAttempts
                .Where(e => e.GradeId == grade.Id && e.ExamType == examType)
                .ToListAsync();

            if (attempts.Any())
            {
                var highestScore = attempts.Max(a => a.Score);
                
                if (examType == "Midterm")
                {
                    grade.MidtermScore = highestScore;
                }
                else if (examType == "Final")
                {
                    grade.FinalScore = highestScore;
                }
            }
            else
            {
                // No attempts, clear the score
                if (examType == "Midterm")
                {
                    grade.MidtermScore = null;
                }
                else if (examType == "Final")
                {
                    grade.FinalScore = null;
                }
            }

            grade.CalculateTotalScore();
            grade.UpdatedAt = DateTime.Now;
            await _context.SaveChangesAsync();
        }

        private bool ExamAttemptExists(int id)
        {
            return _context.ExamAttempts.Any(e => e.Id == id);
        }
    }
}

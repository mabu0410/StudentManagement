using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StudentManagement.Data;
using StudentManagement.Models;

namespace StudentManagement.Controllers
{
    [Authorize(Roles = "Admin,Teacher")]
    public class GradesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public GradesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Grades
        [AllowAnonymous]
        public async Task<IActionResult> Index(int? studentId, int? subjectId, string? semester)
        {
            var grades = _context.Grades
                .Include(g => g.Student)
                .Include(g => g.Subject)
                .AsQueryable();

            if (studentId.HasValue)
            {
                grades = grades.Where(g => g.StudentId == studentId);
            }

            if (subjectId.HasValue)
            {
                grades = grades.Where(g => g.SubjectId == subjectId);
            }

            if (!string.IsNullOrEmpty(semester))
            {
                grades = grades.Where(g => g.Semester == semester);
            }

            ViewBag.Students = new SelectList(await _context.Students.ToListAsync(), "Id", "FullName", studentId);
            ViewBag.Subjects = new SelectList(await _context.Subjects.ToListAsync(), "Id", "SubjectName", subjectId);
            ViewBag.Semesters = await _context.Grades.Select(g => g.Semester).Distinct().ToListAsync();
            ViewBag.CurrentStudentId = studentId;
            ViewBag.CurrentSubjectId = subjectId;
            ViewBag.CurrentSemester = semester;

            return View(await grades.OrderByDescending(g => g.UpdatedAt).ToListAsync());
        }

        // GET: Grades/StudentGrades/5
        [AllowAnonymous]
        public async Task<IActionResult> StudentGrades(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var student = await _context.Students
                .Include(s => s.Course)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (student == null)
            {
                return NotFound();
            }

            var grades = await _context.Grades
                .Include(g => g.Subject)
                .Include(g => g.ExamAttempts)
                .Where(g => g.StudentId == id)
                .OrderBy(g => g.Semester)
                .ThenBy(g => g.Subject!.SubjectCode)
                .ToListAsync();

            ViewBag.Student = student;
            return View(grades);
        }

        // GET: Grades/Create
        public async Task<IActionResult> Create(int? studentId, int? subjectId)
        {
            ViewBag.Students = new SelectList(await _context.Students.ToListAsync(), "Id", "FullName", studentId);
            ViewBag.Subjects = new SelectList(await _context.Subjects.ToListAsync(), "Id", "SubjectName", subjectId);

            var grade = new Grade
            {
                StudentId = studentId ?? 0,
                SubjectId = subjectId ?? 0,
                Semester = DateTime.Now.Year + "-" + (DateTime.Now.Month <= 6 ? "1" : "2")
            };

            return View(grade);
        }

        // POST: Grades/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("StudentId,SubjectId,MidtermScore,FinalScore,Semester")] Grade grade)
        {
            if (ModelState.IsValid)
            {
                // Check if grade already exists
                if (await _context.Grades.AnyAsync(g => 
                    g.StudentId == grade.StudentId && 
                    g.SubjectId == grade.SubjectId && 
                    g.Semester == grade.Semester))
                {
                    ModelState.AddModelError("", "Điểm cho sinh viên - môn học - học kỳ này đã tồn tại");
                    ViewBag.Students = new SelectList(await _context.Students.ToListAsync(), "Id", "FullName", grade.StudentId);
                    ViewBag.Subjects = new SelectList(await _context.Subjects.ToListAsync(), "Id", "SubjectName", grade.SubjectId);
                    return View(grade);
                }

                grade.CalculateTotalScore();
                grade.UpdatedAt = DateTime.Now;
                _context.Add(grade);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Thêm điểm thành công!";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Students = new SelectList(await _context.Students.ToListAsync(), "Id", "FullName", grade.StudentId);
            ViewBag.Subjects = new SelectList(await _context.Subjects.ToListAsync(), "Id", "SubjectName", grade.SubjectId);
            return View(grade);
        }

        // GET: Grades/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var grade = await _context.Grades.FindAsync(id);
            if (grade == null)
            {
                return NotFound();
            }

            ViewBag.Students = new SelectList(await _context.Students.ToListAsync(), "Id", "FullName", grade.StudentId);
            ViewBag.Subjects = new SelectList(await _context.Subjects.ToListAsync(), "Id", "SubjectName", grade.SubjectId);
            return View(grade);
        }

        // POST: Grades/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,StudentId,SubjectId,MidtermScore,FinalScore,Semester")] Grade grade)
        {
            if (id != grade.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    grade.CalculateTotalScore();
                    grade.UpdatedAt = DateTime.Now;
                    _context.Update(grade);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Cập nhật điểm thành công!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!GradeExists(grade.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Students = new SelectList(await _context.Students.ToListAsync(), "Id", "FullName", grade.StudentId);
            ViewBag.Subjects = new SelectList(await _context.Subjects.ToListAsync(), "Id", "SubjectName", grade.SubjectId);
            return View(grade);
        }

        // GET: Grades/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var grade = await _context.Grades
                .Include(g => g.Student)
                .Include(g => g.Subject)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (grade == null)
            {
                return NotFound();
            }

            return View(grade);
        }

        // POST: Grades/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var grade = await _context.Grades.FindAsync(id);
            if (grade != null)
            {
                _context.Grades.Remove(grade);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Xóa điểm thành công!";
            }
            return RedirectToAction(nameof(Index));
        }

        private bool GradeExists(int id)
        {
            return _context.Grades.Any(e => e.Id == id);
        }
    }
}

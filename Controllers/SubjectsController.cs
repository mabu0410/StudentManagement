using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StudentManagement.Data;
using StudentManagement.Models;

namespace StudentManagement.Controllers
{
    [Authorize(Roles = "Admin,Teacher")]
    public class SubjectsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SubjectsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Subjects
        [AllowAnonymous]
        public async Task<IActionResult> Index(string searchString, int? courseId)
        {
            var subjects = _context.Subjects.Include(s => s.Course).AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                subjects = subjects.Where(s => 
                    s.SubjectName.Contains(searchString) || 
                    s.SubjectCode.Contains(searchString));
            }

            if (courseId.HasValue)
            {
                subjects = subjects.Where(s => s.CourseId == courseId);
            }

            ViewBag.Courses = new SelectList(await _context.Courses.ToListAsync(), "Id", "CourseName", courseId);
            ViewBag.CurrentFilter = searchString;
            ViewBag.CurrentCourse = courseId;

            return View(await subjects.OrderBy(s => s.SubjectCode).ToListAsync());
        }

        // GET: Subjects/Details/5
        [AllowAnonymous]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var subject = await _context.Subjects
                .Include(s => s.Course)
                .Include(s => s.Grades!)
                    .ThenInclude(g => g.Student)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (subject == null)
            {
                return NotFound();
            }

            return View(subject);
        }

        // GET: Subjects/Create
        public async Task<IActionResult> Create()
        {
            ViewBag.Courses = new SelectList(await _context.Courses.ToListAsync(), "Id", "CourseName");
            return View();
        }

        // POST: Subjects/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("SubjectCode,SubjectName,Description,Credits,CourseId")] Subject subject)
        {
            if (ModelState.IsValid)
            {
                // Check if subject code already exists
                if (await _context.Subjects.AnyAsync(s => s.SubjectCode == subject.SubjectCode))
                {
                    ModelState.AddModelError("SubjectCode", "Mã môn học đã tồn tại");
                    ViewBag.Courses = new SelectList(await _context.Courses.ToListAsync(), "Id", "CourseName", subject.CourseId);
                    return View(subject);
                }

                subject.CreatedAt = DateTime.Now;
                _context.Add(subject);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Thêm môn học thành công!";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Courses = new SelectList(await _context.Courses.ToListAsync(), "Id", "CourseName", subject.CourseId);
            return View(subject);
        }

        // GET: Subjects/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var subject = await _context.Subjects.FindAsync(id);
            if (subject == null)
            {
                return NotFound();
            }

            ViewBag.Courses = new SelectList(await _context.Courses.ToListAsync(), "Id", "CourseName", subject.CourseId);
            return View(subject);
        }

        // POST: Subjects/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,SubjectCode,SubjectName,Description,Credits,CourseId,CreatedAt")] Subject subject)
        {
            if (id != subject.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Check if subject code already exists for another subject
                    if (await _context.Subjects.AnyAsync(s => s.SubjectCode == subject.SubjectCode && s.Id != id))
                    {
                        ModelState.AddModelError("SubjectCode", "Mã môn học đã tồn tại");
                        ViewBag.Courses = new SelectList(await _context.Courses.ToListAsync(), "Id", "CourseName", subject.CourseId);
                        return View(subject);
                    }

                    _context.Update(subject);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Cập nhật môn học thành công!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SubjectExists(subject.Id))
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

            ViewBag.Courses = new SelectList(await _context.Courses.ToListAsync(), "Id", "CourseName", subject.CourseId);
            return View(subject);
        }

        // GET: Subjects/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var subject = await _context.Subjects
                .Include(s => s.Course)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (subject == null)
            {
                return NotFound();
            }

            return View(subject);
        }

        // POST: Subjects/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var subject = await _context.Subjects.FindAsync(id);
            if (subject != null)
            {
                _context.Subjects.Remove(subject);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Xóa môn học thành công!";
            }
            return RedirectToAction(nameof(Index));
        }

        private bool SubjectExists(int id)
        {
            return _context.Subjects.Any(e => e.Id == id);
        }
    }
}

using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagement.Data;
using StudentManagement.Models;

namespace StudentManagement.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly ApplicationDbContext _context;

    public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
    {
        _logger = logger;
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        // Get stats for dashboard
        ViewBag.TotalStudents = await _context.Students.CountAsync();
        ViewBag.TotalCourses = await _context.Courses.CountAsync();
        
        // New students this month
        var startOfMonth = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
        ViewBag.NewStudents = await _context.Students
            .Where(s => s.CreatedAt >= startOfMonth)
            .CountAsync();
        
        // Recent students
        ViewBag.RecentStudents = await _context.Students
            .Include(s => s.Course)
            .OrderByDescending(s => s.CreatedAt)
            .Take(5)
            .ToListAsync();
        
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}

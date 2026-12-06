using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentGradeTrackerMVCFinalExam.Data;
using StudentGradeTrackerMVCFinalExam.Filters;
using StudentGradeTrackerMVCFinalExam.Models;

namespace StudentGradeTrackerMVCFinalExam.Controllers
{
    // Dashboard: project summary and quick statistics
    [AuthFilter]
    public class HomeController : Controller
    {
        private readonly AppDbContext _db;

        public HomeController(AppDbContext db)
        {
            _db = db;
        }

        // GET: /Home/Index
        public async Task<IActionResult> Index()
        {
            var students = await _db.Students.Include(s => s.Grades).ToListAsync();

            ViewBag.StudentCount = students.Count;
            ViewBag.GradeCount   = students.Sum(s => s.Grades.Count);
            ViewBag.PassedCount  = students.Count(s => s.GetStatus() == "Passed");
            ViewBag.FailedCount  = students.Count(s => s.GetStatus() == "Failed");
            ViewBag.PendingCount = students.Count(s => s.Grades.Count == 0);
            ViewBag.Username     = HttpContext.Session.GetString("Username");

            // Class average across all students who have at least one mark
            var graded = students.Where(s => s.Grades.Count > 0).ToList();
            ViewBag.ClassAverage = graded.Count > 0 ? graded.Average(s => s.GetAverage()) : (double?)null;

            // Top five students by average, shown on the dashboard
            var topStudents = graded
                .OrderByDescending(s => s.GetAverage())
                .Take(5)
                .ToList();

            return View(topStudents);
        }

        // GET: /Home/Error  (used when an unexpected error happens in production)
        [AllowAnonymous]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}

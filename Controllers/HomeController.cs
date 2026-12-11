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

        // /Home/Error  (shown when an unexpected error happens, e.g. the database is not running)
        [AllowAnonymous]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }

        // /Home/HttpError?code=404  (shown for error status codes instead of a blank browser page)
        [AllowAnonymous]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult HttpError(int code)
        {
            (string title, string message) = code switch
            {
                404 => ("Page not found",
                        "The page you are looking for does not exist. Check the address or use the menu."),
                400 => ("The form could not be submitted",
                        "The form may have expired or been opened in another tab. Go back, refresh the page and try again."),
                405 => ("Action not allowed",
                        "That action cannot be opened directly. Please use the buttons in the application."),
                _   => ("Something went wrong",
                        "The system could not complete your request. Please try again.")
            };

            ViewBag.Code = code;
            ViewBag.ErrorTitle = title;
            ViewBag.ErrorMessage = message;
            Response.StatusCode = code is >= 400 and < 600 ? code : 500;
            return View();
        }
    }
}

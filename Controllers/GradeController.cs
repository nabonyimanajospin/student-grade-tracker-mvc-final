using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentGradeTrackerMVCFinalExam.Data;
using StudentGradeTrackerMVCFinalExam.Filters;
using StudentGradeTrackerMVCFinalExam.Helpers;
using StudentGradeTrackerMVCFinalExam.Models;

namespace StudentGradeTrackerMVCFinalExam.Controllers
{
    // FR3 - Grade Entry
    // FR4 - Average Calculation and Pass/Fail Status (shown on the same page)
    [AuthFilter]
    public class GradeController : Controller
    {
        private readonly AppDbContext _db;

        public GradeController(AppDbContext db)
        {
            _db = db;
        }

        // GET: /Grade/Enter/5
        public async Task<IActionResult> Enter(int id)
        {
            var student = await _db.Students
                .Include(s => s.Grades)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (student == null)
            {
                TempData["Error"] = "That student could not be found.";
                return RedirectToAction("Index", "Student");
            }

            ViewBag.Subjects = AppConstants.Subjects;
            return View(student);
        }

        // POST: /Grade/Enter
        // Adds a new mark, or replaces the existing mark for the same subject.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Enter(GradeEntryViewModel model)
        {
            bool studentExists = await _db.Students.AnyAsync(s => s.Id == model.StudentId);
            if (!studentExists)
            {
                TempData["Error"] = "That student could not be found.";
                return RedirectToAction("Index", "Student");
            }

            // Only subjects from the official list are accepted
            if (!string.IsNullOrEmpty(model.Subject) && !AppConstants.Subjects.Contains(model.Subject))
                ModelState.AddModelError("Subject", "Please select a valid subject from the list.");

            // Text such as "abc" or "45.5" cannot be read as a whole number
            string rawMark = Request.Form["Mark"].ToString().Trim();
            if (rawMark.Length > 0 && !int.TryParse(rawMark, out _))
            {
                ModelState.Remove("Mark");
                ModelState.AddModelError("Mark", "Mark must be a whole number between 0 and 100.");
            }

            if (!ModelState.IsValid)
            {
                // Show the first validation message (e.g. "Mark must be between 0 and 100.")
                TempData["Error"] = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .FirstOrDefault(m => !string.IsNullOrEmpty(m))
                    ?? "Please check the subject and mark, then try again.";
                return RedirectToAction("Enter", new { id = model.StudentId });
            }

            int mark = model.Mark!.Value;

            var existing = await _db.Grades.FirstOrDefaultAsync(g =>
                g.StudentId == model.StudentId && g.Subject == model.Subject);

            if (existing != null)
            {
                int oldMark = existing.Mark;
                existing.Mark = mark;
                TempData["Success"] = $"{model.Subject} mark updated from {oldMark} to {mark}.";
            }
            else
            {
                _db.Grades.Add(new Grade { StudentId = model.StudentId, Subject = model.Subject, Mark = mark });
                TempData["Success"] = $"{model.Subject} mark of {mark} saved.";
            }

            try
            {
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                // e.g. the same mark was submitted twice at the same moment (unique student + subject)
                TempData.Remove("Success");
                TempData["Error"] = "The mark could not be saved. Please refresh the page and try again.";
            }
            return RedirectToAction("Enter", new { id = model.StudentId });
        }

        // POST: /Grade/DeleteGrade
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteGrade(int gradeId, int studentId)
        {
            var grade = await _db.Grades.FirstOrDefaultAsync(g => g.Id == gradeId && g.StudentId == studentId);
            if (grade != null)
            {
                try
                {
                    _db.Grades.Remove(grade);
                    await _db.SaveChangesAsync();
                    TempData["Success"] = $"{grade.Subject} mark removed.";
                }
                catch (DbUpdateException)
                {
                    TempData["Error"] = "That mark could not be removed. Please refresh the page and try again.";
                }
            }
            else
            {
                TempData["Error"] = "That mark could not be found.";
            }
            return RedirectToAction("Enter", new { id = studentId });
        }
    }
}

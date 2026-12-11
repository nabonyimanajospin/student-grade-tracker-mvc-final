using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentGradeTrackerMVCFinalExam.Data;
using StudentGradeTrackerMVCFinalExam.Filters;
using StudentGradeTrackerMVCFinalExam.Models;

namespace StudentGradeTrackerMVCFinalExam.Controllers
{
    // FR2 - Student Registration
    // FR5 - Record Management (List, Search, Update, Delete)
    [AuthFilter]
    public class StudentController : Controller
    {
        private readonly AppDbContext _db;

        public StudentController(AppDbContext db)
        {
            _db = db;
        }

        // GET: /Student/Index  (FR5 - view all students, with optional search)
        public async Task<IActionResult> Index(string search = "")
        {
            var query = _db.Students.Include(s => s.Grades).AsQueryable();

            search = search?.Trim() ?? "";
            if (search.Length > 0)
            {
                // EF Core turns this into a parameterised SQL query (no string concatenation)
                string lower = search.ToLower();
                query = query.Where(s =>
                    s.FullName.ToLower().Contains(lower) ||
                    s.StudentCode.ToLower().Contains(lower));
            }

            var students = await query.OrderBy(s => s.FullName).ToListAsync();
            ViewBag.Search = search;
            return View(students);
        }

        // GET: /Student/Create  (FR2)
        public IActionResult Create() => View();

        // POST: /Student/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("StudentCode,FullName,Course")] Student model)
        {
            model.StudentCode = model.StudentCode?.Trim().ToUpper() ?? "";
            model.FullName    = model.FullName?.Trim() ?? "";
            model.Course      = model.Course?.Trim() ?? "";

            if (!ModelState.IsValid)
                return View(model);

            bool exists = await _db.Students.AnyAsync(s => s.StudentCode.ToUpper() == model.StudentCode);
            if (exists)
            {
                ModelState.AddModelError("StudentCode", $"A student with ID \"{model.StudentCode}\" already exists.");
                return View(model);
            }

            try
            {
                _db.Students.Add(model);
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError("", "The student could not be saved. Please check the details and try again.");
                return View(model);
            }

            TempData["Success"] = $"Student \"{model.FullName}\" ({model.StudentCode}) registered successfully.";
            return RedirectToAction("Index");
        }

        // GET: /Student/Edit/5  (FR5 - update name or course)
        public async Task<IActionResult> Edit(int id)
        {
            var student = await _db.Students.FindAsync(id);
            if (student == null)
            {
                TempData["Error"] = "That student could not be found.";
                return RedirectToAction("Index");
            }
            return View(student);
        }

        // POST: /Student/Edit/5
        // The Student ID is a permanent identifier, so only Name and Course can change (FR5).
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,FullName,Course")] Student model)
        {
            if (id != model.Id) return BadRequest();

            var student = await _db.Students.FindAsync(id);
            if (student == null)
            {
                TempData["Error"] = "That student could not be found.";
                return RedirectToAction("Index");
            }

            // Student ID is not posted by the form, so validate only the editable fields
            ModelState.Remove("StudentCode");
            model.StudentCode = student.StudentCode;
            model.FullName    = model.FullName?.Trim() ?? "";
            model.Course      = model.Course?.Trim() ?? "";

            if (!ModelState.IsValid)
                return View(model);

            student.FullName = model.FullName;
            student.Course   = model.Course;

            try
            {
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError("", "The changes could not be saved. Please try again.");
                return View(model);
            }

            TempData["Success"] = $"Student \"{student.FullName}\" updated successfully.";
            return RedirectToAction("Index");
        }

        // GET: /Student/Delete/5  (FR5 - confirmation page)
        public async Task<IActionResult> Delete(int id)
        {
            var student = await _db.Students
                .Include(s => s.Grades)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (student == null)
            {
                TempData["Error"] = "That student could not be found.";
                return RedirectToAction("Index");
            }
            return View(student);
        }

        // POST: /Student/Delete/5  (runs only after the user confirms)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var student = await _db.Students.FindAsync(id);
            if (student == null)
            {
                TempData["Error"] = "That student has already been deleted.";
                return RedirectToAction("Index");
            }

            // Grades are removed automatically (ON DELETE CASCADE)
            try
            {
                _db.Students.Remove(student);
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                TempData["Error"] = $"Student \"{student.FullName}\" could not be deleted. Please try again.";
                return RedirectToAction("Index");
            }

            TempData["Success"] = $"Student \"{student.FullName}\" and all their marks were deleted.";
            return RedirectToAction("Index");
        }
    }
}

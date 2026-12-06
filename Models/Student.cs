using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using StudentGradeTrackerMVCFinalExam.Helpers;

namespace StudentGradeTrackerMVCFinalExam.Models
{
    // Represents one student in the students table (FR2)
    [Table("students")]
    public class Student
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("student_code")]
        [Required(ErrorMessage = "Student ID is required.")]
        [StringLength(30, ErrorMessage = "Student ID cannot exceed 30 characters.")]
        [Display(Name = "Student ID")]
        public string StudentCode { get; set; } = "";

        [Column("full_name")]
        [Required(ErrorMessage = "Full name is required.")]
        [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters.")]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = "";

        [Column("course")]
        [Required(ErrorMessage = "Course / Class is required.")]
        [StringLength(100, ErrorMessage = "Course cannot exceed 100 characters.")]
        [Display(Name = "Course / Class")]
        public string Course { get; set; } = "";

        // Navigation property: one student has many grades
        public List<Grade> Grades { get; set; } = new List<Grade>();

        // ── Calculated helpers (FR4) ──────────────────────────────────────

        // Average of all marks; returns 0 when no grades exist
        public double GetAverage()
        {
            if (Grades == null || Grades.Count == 0) return 0;
            double total = 0;
            foreach (var g in Grades) total += g.Mark;
            return total / Grades.Count;
        }

        // "Passed", "Failed" or "No marks yet"
        public string GetStatus()
        {
            if (Grades == null || Grades.Count == 0) return "No marks yet";
            return GetAverage() >= AppConstants.PassMark ? "Passed" : "Failed";
        }
    }
}

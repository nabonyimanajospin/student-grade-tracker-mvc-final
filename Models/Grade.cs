using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentGradeTrackerMVCFinalExam.Models
{
    // Represents one subject mark for one student (FR3)
    [Table("grades")]
    public class Grade
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("student_id")]
        public int StudentId { get; set; }

        [Column("subject")]
        [Required(ErrorMessage = "Subject is required.")]
        [Display(Name = "Subject")]
        public string Subject { get; set; } = "";

        [Column("mark")]
        [Required(ErrorMessage = "Mark is required.")]
        [Range(0, 100, ErrorMessage = "Mark must be between 0 and 100.")]
        [Display(Name = "Mark (0-100)")]
        public int Mark { get; set; }

        // Navigation back to the student
        public Student? Student { get; set; }
    }
}

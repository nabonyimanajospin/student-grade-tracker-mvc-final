using System.ComponentModel.DataAnnotations;

namespace StudentGradeTrackerMVCFinalExam.Models
{
    // Data posted by the "Enter / Update Grade" form (FR3).
    // Mark is nullable so that an empty box is reported as "required"
    // instead of silently becoming 0.
    public class GradeEntryViewModel
    {
        [Required]
        public int StudentId { get; set; }

        [Required(ErrorMessage = "Please select a subject.")]
        public string Subject { get; set; } = "";

        [Required(ErrorMessage = "Please enter a mark.")]
        [Range(0, 100, ErrorMessage = "Mark must be between 0 and 100.")]
        public int? Mark { get; set; }
    }
}

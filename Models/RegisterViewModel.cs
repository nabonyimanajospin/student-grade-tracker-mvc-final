using System.ComponentModel.DataAnnotations;

namespace StudentGradeTrackerMVCFinalExam.Models
{
    // Used only for the Register form (FR1) - not stored in the database.
    // The confirm-password field makes sure the user typed the password correctly.
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Username is required.")]
        [StringLength(50, MinimumLength = 3,
            ErrorMessage = "Username must be between 3 and 50 characters.")]
        [RegularExpression(@"^[A-Za-z0-9_.]+$",
            ErrorMessage = "Username may only contain letters, numbers, dots and underscores.")]
        public string Username { get; set; } = "";

        [Required(ErrorMessage = "Password is required.")]
        [StringLength(100, MinimumLength = 6,
            ErrorMessage = "Password must be at least 6 characters.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = "";

        [Required(ErrorMessage = "Please confirm your password.")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "The two passwords do not match.")]
        [Display(Name = "Confirm Password")]
        public string ConfirmPassword { get; set; } = "";
    }
}

using System.ComponentModel.DataAnnotations;

namespace StudentGradeTrackerMVCFinalExam.Models
{
    // Used only for the Login form - not stored in the database
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Username is required.")]
        public string Username { get; set; } = "";

        [Required(ErrorMessage = "Password is required.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = "";
    }
}

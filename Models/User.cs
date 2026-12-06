using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentGradeTrackerMVCFinalExam.Models
{
    // Represents a login account (FR1)
    [Table("users")]
    public class User
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("username")]
        [Required(ErrorMessage = "Username is required.")]
        [StringLength(50, MinimumLength = 3,
            ErrorMessage = "Username must be between 3 and 50 characters.")]
        public string Username { get; set; } = "";

        [Column("password")]
        [Required(ErrorMessage = "Password is required.")]
        [StringLength(100, MinimumLength = 4,
            ErrorMessage = "Password must be at least 4 characters.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = "";
    }
}

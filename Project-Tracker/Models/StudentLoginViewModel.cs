using System;
using System.ComponentModel.DataAnnotations;

namespace Project_Tracker.Models
{
    public class StudentLoginViewModel
    {
        [Required(ErrorMessage = "Student Number is required")]
        [RegularExpression(@"^\d{4}-\d{5}-MN-\d$", ErrorMessage = "Invalid Student Number. (e.g., 2023-00123-MN-0)")]
        public string StudentNo { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "Password must be at least 8 characters.")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Birth month is required")]
        public int BirthMonth { get; set; }

        [Required(ErrorMessage = "Birth day is required")]
        public int BirthDay { get; set; }

        [Required(ErrorMessage = "Birth year is required")]
        public int BirthYear { get; set; }
    }
}

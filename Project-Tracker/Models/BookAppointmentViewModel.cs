using System.ComponentModel.DataAnnotations;

namespace Project_Tracker.Models
{
    public class BookAppointmentViewModel
    {
        [Required]
        public string ProfessorName { get; set; } = string.Empty;

        [Required]
        public string DepartmentTrack { get; set; } = string.Empty;

        [Required]
        public string TargetDay { get; set; } = string.Empty;

        [Required]
        public string TargetTimeRange { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please type a short description context for your professor.")]
        [MinLength(5, ErrorMessage = "Topic detail must contain more context description text.")]
        public string Topic { get; set; } = string.Empty;
    }
}

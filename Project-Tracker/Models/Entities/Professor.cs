using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Project_Tracker.Models.Entities
{
    public class Professor
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Course { get; set; } = string.Empty;

        [Required]
        public string OfficeRoom { get; set; } = string.Empty;

        public bool IsArchived { get; set; } = false;

        public virtual ICollection<ProfessorAvailability> Availabilities { get; set; } = new List<ProfessorAvailability>();
        public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}

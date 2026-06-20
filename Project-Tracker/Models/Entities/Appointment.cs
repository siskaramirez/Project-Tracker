using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Project_Tracker.Models.Entities
{
    public class Appointment
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int StudentId { get; set; }

        [ForeignKey("StudentId")]
        public virtual Student? Student { get; set; }

        [Required]
        public int ProfessorId { get; set; }

        [ForeignKey("ProfessorId")]
        public virtual Professor? Professor { get; set; }

        [Required]
        public string ProfessorName { get; set; } = string.Empty;

        [Required]
        public string Topic { get; set; } = string.Empty;

        [Required]
        public DateTime ScheduledDateTime { get; set; }

        [Required]
        public string Status { get; set; } = "Pending";

        public string? MeetingDetails { get; set; }

        public string? DeclineReason { get; set; }

        [Required]
        public bool IsArchived { get; set; } = false;
    }
}

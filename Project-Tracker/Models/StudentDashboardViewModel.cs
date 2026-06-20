using System.Collections.Generic;
using Project_Tracker.Models.Entities;

namespace Project_Tracker.Models
{
    public class StudentDashboardViewModel
    {
        public Student StudentProfile { get; set; } = null!;

        public List<Appointment> Appointments { get; set; } = new();
        public List<Professor> Professors { get; set; } = new();
    }
}

using System.Collections.Generic;
using Project_Tracker.Models.Entities;

namespace Project_Tracker.Models
{
    public class AdminDashboardViewModel
    {
        public Admin AdminProfile { get; set; } = null!;

        public List<Student> Students { get; set; } = new();
        public List<Appointment> Appointments { get; set; } = new();
        public List<Professor> Professors { get; set; } = new();
    }
}

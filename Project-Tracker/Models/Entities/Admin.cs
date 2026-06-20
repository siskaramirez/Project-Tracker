using System.ComponentModel.DataAnnotations;

namespace Project_Tracker.Models.Entities
{
    public class Admin
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Username { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }
}

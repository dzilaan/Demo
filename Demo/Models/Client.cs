using System.ComponentModel.DataAnnotations;

namespace Demo.Models
{
    public class Client
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        [EmailAddress]
        public string Email { get; set; } 

        public DateTime RDT { get; set; } = DateTime.UtcNow; //Registered Date Time

        // Navigation
        public ICollection<Project> Projects { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;

namespace Demo.Models
{
    public class Project
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        public string Status { get; set; }

        public DateTime StartDate { get; set; }

        // Foreign key
        public int ClientId { get; set; }

        // Navigation
        public Client Client { get; set; }
        public ICollection<ProjectTasks> Tasks { get; set; }
    }
}

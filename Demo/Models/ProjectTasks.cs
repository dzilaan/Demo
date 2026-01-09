using System.ComponentModel.DataAnnotations;

namespace Demo.Models
{
    public class ProjectTasks
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        public string Status { get; set; }

        public DateTime? DueDate { get; set; }

        public int ProjectId { get; set; }
        public Project Project { get; set; }
    }
}

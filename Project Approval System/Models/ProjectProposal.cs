using System.ComponentModel.DataAnnotations;

namespace Project_Approval_System.Models
{
    public class ProjectProposal
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        [Required]
        public string Abstract { get; set; }

        [Required]
        public string TechnicalStack { get; set; }

        [Required]
        public string ResearchArea { get; set; }

        public string Status { get; set; } = "Pending";

        public int StudentId { get; set; }
        public Student? Student { get; set; }

        public int? SupervisorId { get; set; }
        public Supervisor? Supervisor { get; set; }
    }
}
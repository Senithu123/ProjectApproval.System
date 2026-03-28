using System.ComponentModel.DataAnnotations;

namespace Project_Approval_System.Models
{
    public class Student
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string Email { get; set; }
    }
}
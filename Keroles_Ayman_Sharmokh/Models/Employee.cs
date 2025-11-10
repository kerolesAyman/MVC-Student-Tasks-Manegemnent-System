using System.ComponentModel.DataAnnotations;

namespace Keroles_Ayman_Sharmokh.Models
{
    public class Employee
    {
        [Key]
        public int Emp_id { get; set; }
        [Required]
        [MaxLength(100)]
        public string Emp_Name { get; set; }
        [Required]
        [MaxLength(100)]
        [EmailAddress]
        public string Emp_Email { get; set; }
        [Phone]
        public string? Emp_Phone { get; set; }
        [Required]
        public string Emp_Password { get; set; }

        public ICollection<Taask>? Tasks { get; set; }

    }
}

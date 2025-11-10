using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Keroles_Ayman_Sharmokh.Models
{
    public class Taask
    {
        [Key]
        public int Task_Id { get; set; }
        [Required]
        [MaxLength(100)]
        public string Task_Name { get; set; }
        [MaxLength(500)]
        public string? Task_Description { get; set; }
        public string Task_Status { get; set; }

        [ForeignKey("Employee")]
        public int Employee_Id { get; set; }
        public Employee? Employee { get; set; }
    }
}

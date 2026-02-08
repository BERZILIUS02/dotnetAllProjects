using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EfCdFApp.Models
{
    [Table("Employees")]
    public class Emp
    {
        [Key]
        public int EmpId { get; set; }
        public string? Ename { get; set; }
        public decimal Salary { get; set; } 
       
    }
}

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CodeFistApp.Models
{
    [Table("Employees")]
    public class Emp
    {
        [Key]
        public int Eid { get; set; }
        public string? Ename { get; set; }

        public decimal Salary { get; set; }

    }
}

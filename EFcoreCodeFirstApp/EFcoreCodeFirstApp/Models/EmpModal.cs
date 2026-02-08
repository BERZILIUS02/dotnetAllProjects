
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace EFcoreCodeFirstApp.Models
{
    [Table("Employees")]
    public class EmpModal
    {
        [Key]
        public int Eid { get; set; }
        public string? Ename { get; set; }

        public decimal Salary { get; set; }
    }
}

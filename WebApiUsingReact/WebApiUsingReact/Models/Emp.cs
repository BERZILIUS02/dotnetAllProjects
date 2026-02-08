using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApiUsingReact.Models
{
    [Table("Employee")]
    public class Emp
    {
        [Key]

        public int Eid { get; set; }
        public string? Name { get; set; }
        public string? Position { get; set; }
        public decimal Salary { get; set; }
    }
}

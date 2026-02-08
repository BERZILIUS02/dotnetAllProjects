using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DirectorListApp.Models
{
    [Table("Directors")]
    public class Director
    {
        [Key]
        public int DirectorId { get; set; }
        public string? DirectorName { get; set; }

        public List<Movie>? Movies { get; set; } = new();

    }
}

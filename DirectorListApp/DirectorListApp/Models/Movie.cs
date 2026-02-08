using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace DirectorListApp.Models
{
    public class Movie
    {

        public int MovieId { get; set; }
        public string? Title { get; set; }
        public string? HeroName { get; set; }
        public string? HeroineName { get; set; }

        public int DirectorId { get; set; }

        [JsonIgnore]   // IMPORTANT
        public Director? Director { get; set; }

    }
}

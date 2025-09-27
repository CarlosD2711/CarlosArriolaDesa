using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExamenFinalAPI.Models
{
    [Table("CarlosArrioa_5962")] // Vincula esta clase a tu tabla específica
    public class Pelicula
    {
        [Key]
        public string imdbID { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Year { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string? Poster { get; set; }
        public bool Estado { get; set; }
        public string? description { get; set; }
        public string? Ubication { get; set; }
    }
}
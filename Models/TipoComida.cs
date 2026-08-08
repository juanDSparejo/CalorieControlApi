using System.ComponentModel.DataAnnotations;

namespace CalorieControlApi.Models
{
    public class TipoComida
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Nombre { get; set; } = string.Empty;

        [MaxLength(200)]
        public string? Descripcion { get; set; }

        // Relación 1:N
        public ICollection<Comida> Comidas { get; set; } = new List<Comida>();
    }
}
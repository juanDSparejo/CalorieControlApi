using System.ComponentModel.DataAnnotations;

namespace CalorieControlApi.Models
{
    public class Objetivo
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Nombre { get; set; } = string.Empty;

        [MaxLength(200)]
        public string? Descripcion { get; set; }

        // Relación 1:N
        public ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
    }
}
using System.ComponentModel.DataAnnotations;

namespace CalorieControlApi.Models
{
    public class ActividadFisica
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        public decimal Factor { get; set; }

        // Relación 1:N
        public ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
    }
}
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CalorieControlApi.Models
{
    public class Usuario
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [MaxLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required]
        public DateTime FechaNacimiento { get; set; }

        [Required]
        public decimal Peso { get; set; }

        [Required]
        public decimal Estatura { get; set; }

        [Required]
        [MaxLength(20)]
        public string Sexo { get; set; } = string.Empty;

        [ForeignKey("Objetivo")]
        public int ObjetivoId { get; set; }

        public Objetivo? Objetivo { get; set; }

        [ForeignKey("ActividadFisica")]
        public int ActividadFisicaId { get; set; }

        public ActividadFisica? ActividadFisica { get; set; }

        // Relación 1:N
        public ICollection<Comida> Comidas { get; set; } = new List<Comida>();

    }
}
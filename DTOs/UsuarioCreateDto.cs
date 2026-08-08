using System.ComponentModel.DataAnnotations;

namespace CalorieControlApi.DTOs
{
    public class UsuarioCreateDto
    {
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
        [Range(1, 500)]
        public decimal Peso { get; set; }

        [Required]
        [Range(1, 250)]
        public decimal Estatura { get; set; }

        [Required]
        [MaxLength(20)]
        public string Sexo { get; set; } = string.Empty;

        [Required]
        public int ObjetivoId { get; set; }

        [Required]
        public int ActividadFisicaId { get; set; }
    }
}
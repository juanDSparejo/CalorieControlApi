using System.ComponentModel.DataAnnotations;

namespace CalorieControlApi.DTOs
{
    public class ComidaCreateDto
    {
        [Required]
        public int UsuarioId { get; set; }

        [Required]
        public int TipoComidaId { get; set; }

        [Required]
        [MaxLength(500)]
        public string Descripcion { get; set; } = string.Empty;

        [Required]
        [Range(0, 10000)]
        public int Calorias { get; set; }

        public DateTime FechaRegistro { get; set; } = DateTime.Now;
    }
}
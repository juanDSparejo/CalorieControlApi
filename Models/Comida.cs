using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CalorieControlApi.Models
{
    public class Comida
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [ForeignKey("Usuario")]
        public int UsuarioId { get; set; }

        public Usuario? Usuario { get; set; }

        [Required]
        [ForeignKey("TipoComida")]
        public int TipoComidaId { get; set; }

        public TipoComida? TipoComida { get; set; }

        [Required]
        [MaxLength(500)]
        public string Descripcion { get; set; } = string.Empty;

        [Required]
        public int Calorias { get; set; }

        [Required]
        public DateTime FechaRegistro { get; set; } = DateTime.Now;
    }
}
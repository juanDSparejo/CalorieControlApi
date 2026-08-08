namespace CalorieControlApi.DTOs
{
    public class UsuarioResponseDto
    {
        public int Id { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public DateTime FechaNacimiento { get; set; }

        public decimal Peso { get; set; }

        public decimal Estatura { get; set; }

        public string Sexo { get; set; } = string.Empty;

        public int ObjetivoId { get; set; }

        public string? Objetivo { get; set; }

        public int ActividadFisicaId { get; set; }

        public string? ActividadFisica { get; set; }
    }
}
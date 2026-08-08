namespace CalorieControlApi.DTOs
{
    public class ComidaResponseDto
    {
        public int Id { get; set; }

        public int UsuarioId { get; set; }

        public string? Usuario { get; set; }

        public int TipoComidaId { get; set; }

        public string? TipoComida { get; set; }

        public string Descripcion { get; set; } = string.Empty;

        public int Calorias { get; set; }

        public DateTime FechaRegistro { get; set; }
    }
}
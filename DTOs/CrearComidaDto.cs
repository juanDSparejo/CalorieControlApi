namespace CalorieControlApi.DTOs
{
    public class CrearComidaDto
    {
        public int UsuarioId { get; set; }

        public int TipoComidaId { get; set; }

        public string Descripcion { get; set; } = string.Empty;

        public int Calorias { get; set; }
    }
}
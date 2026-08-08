namespace CalorieControlApi.DTOs
{
    public class ComidaAnalizadaDto
    {
        public string Descripcion { get; set; } = string.Empty;

        public int CaloriasEstimadas { get; set; }

        public string Recomendacion { get; set; } = string.Empty;
    }
}
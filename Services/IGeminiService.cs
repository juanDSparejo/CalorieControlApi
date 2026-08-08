using CalorieControlApi.DTOs;

namespace CalorieControlApi.Services
{
    public interface IGeminiService
    {
        Task<ComidaAnalizadaDto> AnalizarComidaAsync(
            Stream imagen,
            string tipoContenido);
    }
}
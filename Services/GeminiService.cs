using CalorieControlApi.DTOs;
using Google.GenAI;
using Google.GenAI.Types;
using System.Text.Json;

namespace CalorieControlApi.Services
{
    public class GeminiService : IGeminiService
    {
        private readonly Client _client;

        public GeminiService(IConfiguration configuration)
        {
            var apiKey = configuration["GEMINI_API_KEY"];

            if (string.IsNullOrWhiteSpace(apiKey))
            {
                throw new InvalidOperationException(
                    "No se encontró la variable de entorno GEMINI_API_KEY.");
            }

            _client = new Client(apiKey: apiKey);
        }

        public async Task<ComidaAnalizadaDto> AnalizarComidaAsync(
            Stream imagen,
            string tipoContenido)
        {
            using var memoryStream = new MemoryStream();
            await imagen.CopyToAsync(memoryStream);

            var imageBytes = memoryStream.ToArray();

            var prompt = """
                Analiza la imagen de esta comida.

                Tu única función es estimar la información nutricional
                de la comida que aparece en la imagen.

                Identifica:
                1. Qué alimentos aparecen.
                2. Una estimación de las calorías totales.
                3. Si la comida es recomendable dentro de una alimentación
                   equilibrada.

                Devuelve ÚNICAMENTE un JSON con esta estructura:

                {
                    "descripcion": "Descripción de los alimentos",
                    "caloriasEstimadas": 500,
                    "recomendacion": "Recomendación breve"
                }

                Las calorías son una ESTIMACIÓN y debes indicarlo
                implícitamente mediante la recomendación.
                """;

            var response = await _client.Models.GenerateContentAsync(
                model: "gemini-3.6-flash",
                contents: new Content
                {
                    Parts =
                    [
                        new Part
                        {
                            Text = prompt
                        },
                        new Part
                        {
                            InlineData = new Blob
                            {
                                MimeType = tipoContenido,
                                Data = imageBytes
                            }
                        }
                    ]
                });

            var texto = response.Candidates?[0]
                .Content?.Parts?[0].Text;

            if (string.IsNullOrWhiteSpace(texto))
            {
                throw new Exception("Gemini no devolvió una respuesta.");
            }

            texto = texto
                .Replace("```json", "")
                .Replace("```", "")
                .Trim();

            var resultado = JsonSerializer.Deserialize<ComidaAnalizadaDto>(
                texto,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

            if (resultado == null)
            {
                throw new Exception(
                    "No fue posible interpretar la respuesta de Gemini.");
            }

            return resultado;
        }
    }
}
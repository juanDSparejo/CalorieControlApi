using CalorieControlApi.Data;
using CalorieControlApi.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CalorieControlApi.Services;
using CalorieControlApi.Models;

namespace CalorieControlApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ComidasController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IGeminiService _geminiService;

        public ComidasController(AppDbContext context, IGeminiService geminiService)
        {
            _context = context;
            _geminiService = geminiService;
        }


        [HttpGet]
        public async Task<ActionResult<IEnumerable<ComidaResponseDto>>> ObtenerComidas()
        {
            var comidas = await _context.Comidas
                .Include(c => c.Usuario)
                .Include(c => c.TipoComida)
                .Select(c => new ComidaResponseDto
                {
                    Id = c.Id,
                    UsuarioId = c.UsuarioId,
                    Usuario = c.Usuario != null
                        ? c.Usuario.Nombre
                        : null,

                    TipoComidaId = c.TipoComidaId,
                    TipoComida = c.TipoComida != null
                        ? c.TipoComida.Nombre
                        : null,

                    Descripcion = c.Descripcion,
                    Calorias = c.Calorias,
                    FechaRegistro = c.FechaRegistro
                })
                .ToListAsync();

            return Ok(comidas);
        }

        [HttpPost("analizar")]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult<ComidaAnalizadaDto>> AnalizarComida(
        IFormFile imagen)
        {
            if (imagen == null || imagen.Length == 0)
            {
                return BadRequest(new
                {
                    mensaje = "Debe proporcionar una imagen."
                });
            }

            var tiposPermitidos = new[]
            {
                "image/jpeg",
                "image/png",
                "image/webp"
            };

            if (!tiposPermitidos.Contains(imagen.ContentType))
            {
                return BadRequest(new
                {
                    mensaje = "Solo se permiten imágenes JPG, PNG o WEBP."
                });
            }

            try
            {
                await using var stream = imagen.OpenReadStream();

                var resultado = await _geminiService.AnalizarComidaAsync(
                    stream,
                    imagen.ContentType);

                return Ok(resultado);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    mensaje = "Ocurrió un error al analizar la comida.",
                    error = ex.Message
                });
            }
        }

        [HttpPost]
        public async Task<ActionResult<Comida>> CrearComida(
        CrearComidaDto dto)
        {
            var comida = new Comida
            {
                UsuarioId = dto.UsuarioId,
                TipoComidaId = dto.TipoComidaId,
                Descripcion = dto.Descripcion,
                Calorias = dto.Calorias,
                FechaRegistro = DateTime.Now
            };

            _context.Comidas.Add(comida);

            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(ObtenerComidas),
                new { id = comida.Id },
                comida);
        }


    }
}
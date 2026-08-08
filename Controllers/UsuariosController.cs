using CalorieControlApi.Data;
using CalorieControlApi.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CalorieControlApi.Models;
namespace CalorieControlApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsuariosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public UsuariosController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<UsuarioResponseDto>>> ObtenerUsuarios()
        {
            var usuarios = await _context.Usuarios
                .Include(u => u.Objetivo)
                .Include(u => u.ActividadFisica)
                .Select(u => new UsuarioResponseDto
                {
                    Id = u.Id,
                    Nombre = u.Nombre,
                    Email = u.Email,
                    FechaNacimiento = u.FechaNacimiento,
                    Peso = u.Peso,
                    Estatura = u.Estatura,
                    Sexo = u.Sexo,
                    ObjetivoId = u.ObjetivoId,
                    Objetivo = u.Objetivo != null ? u.Objetivo.Nombre : null,
                    ActividadFisicaId = u.ActividadFisicaId,
                    ActividadFisica = u.ActividadFisica != null
                        ? u.ActividadFisica.Nombre
                        : null
                })
                .ToListAsync();

            return Ok(usuarios);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<UsuarioResponseDto>> ObtenerUsuario(int id)
        {
            var usuario = await _context.Usuarios
                .Include(u => u.Objetivo)
                .Include(u => u.ActividadFisica)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (usuario == null)
            {
                return NotFound(new
                {
                    mensaje = "Usuario no encontrado."
                });
            }

            var respuesta = new UsuarioResponseDto
            {
                Id = usuario.Id,
                Nombre = usuario.Nombre,
                Email = usuario.Email,
                FechaNacimiento = usuario.FechaNacimiento,
                Peso = usuario.Peso,
                Estatura = usuario.Estatura,
                Sexo = usuario.Sexo,
                ObjetivoId = usuario.ObjetivoId,
                Objetivo = usuario.Objetivo?.Nombre,
                ActividadFisicaId = usuario.ActividadFisicaId,
                ActividadFisica = usuario.ActividadFisica?.Nombre
            };

            return Ok(respuesta);
        }

        [HttpPost]
        public async Task<ActionResult<UsuarioResponseDto>> CrearUsuario(
        UsuarioCreateDto usuarioDto)
        {
            var objetivo = await _context.Objetivos
                .FindAsync(usuarioDto.ObjetivoId);

            if (objetivo == null)
            {
                return BadRequest(new
                {
                    mensaje = "El objetivo especificado no existe."
                });
            }

            var actividadFisica = await _context.ActividadFisica
                .FindAsync(usuarioDto.ActividadFisicaId);

            if (actividadFisica == null)
            {
                return BadRequest(new
                {
                    mensaje = "El tipo de actividad física especificado no existe."
                });
            }

            var usuario = new Usuario
            {
                Nombre = usuarioDto.Nombre,
                Email = usuarioDto.Email,
                FechaNacimiento = usuarioDto.FechaNacimiento,
                Peso = usuarioDto.Peso,
                Estatura = usuarioDto.Estatura,
                Sexo = usuarioDto.Sexo,
                ObjetivoId = usuarioDto.ObjetivoId,
                ActividadFisicaId = usuarioDto.ActividadFisicaId
            };

            _context.Usuarios.Add(usuario);

            await _context.SaveChangesAsync();

            var respuesta = new UsuarioResponseDto
            {
                Id = usuario.Id,
                Nombre = usuario.Nombre,
                Email = usuario.Email,
                FechaNacimiento = usuario.FechaNacimiento,
                Peso = usuario.Peso,
                Estatura = usuario.Estatura,
                Sexo = usuario.Sexo,
                ObjetivoId = usuario.ObjetivoId,
                Objetivo = objetivo.Nombre,
                ActividadFisicaId = usuario.ActividadFisicaId,
                ActividadFisica = actividadFisica.Nombre
            };

            return CreatedAtAction(
                nameof(ObtenerUsuario),
                new { id = usuario.Id },
                respuesta);
        }

    }
}
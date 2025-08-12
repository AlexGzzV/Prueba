using Microsoft.AspNetCore.Mvc;
using Test1.Data.Entities;
using Test1.Data.Repositories;
using Test1.Models.ViewModels;

namespace Test1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuariosController : ControllerBase
    {
        private readonly UsuarioRepository _usuarioRepository;

        public UsuariosController(UsuarioRepository usuarioRepository)
        {
            _usuarioRepository = usuarioRepository;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Usuario>> GetUsuarioById(int id)
        {
            var usuario = await _usuarioRepository.GetUsuarioByIdAsync(id);
            if (usuario == null)
            {
                return NotFound();
            }

            return Ok(usuario);
        }

        [HttpGet]
        public async Task<ActionResult<List<Usuario>>> GetAllUsuarios()
        {
            var usuarios = await _usuarioRepository.GetAllUsuariosAsync();

            if (usuarios == null || !usuarios.Any())
            {
                return NotFound("No usuarios found");
            }

            return Ok(usuarios);
        }

        [HttpPost]
        public async Task<IActionResult> AddUsuario([FromBody] UsuarioViewModel viewModel)
        {
            if (viewModel == null)
            {
                return BadRequest("Usuario cannot be null");
            }

            Usuario usuario = new Usuario
            {
                UsuarioID = viewModel.UsuarioID,
                Nombre = viewModel.Nombre,
                Email = viewModel.Email,
                FechaRegistro = DateOnly.FromDateTime(DateTime.Now)
            };

            await _usuarioRepository.AddUsuarioAsync(usuario);
            return CreatedAtAction(nameof(GetUsuarioById), new { id = usuario.UsuarioID }, usuario);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateUsuario(UsuarioViewModel viewModel)
        {
            if (viewModel == null)
            {
                return BadRequest("Usuario data is invalid");
            }
            var existingUsuario = await _usuarioRepository.GetUsuarioByIdAsync(viewModel.UsuarioID);
            if (existingUsuario == null)
            {
                return NotFound();
            }

            Usuario usuario = new Usuario
            {
                UsuarioID = viewModel.UsuarioID,
                Nombre = viewModel.Nombre,
                Email = viewModel.Email,
                FechaRegistro = existingUsuario.FechaRegistro // Keep the original registration date
            };

            await _usuarioRepository.UpdateUsuarioAsync(usuario);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUsuario(int id)
        {
            var existingUsuario = await _usuarioRepository.GetUsuarioByIdAsync(id);
            if (existingUsuario == null)
            {
                return NotFound();
            }
            await _usuarioRepository.DeleteUsuarioAsync(id);
            return NoContent();
        }
    }
}

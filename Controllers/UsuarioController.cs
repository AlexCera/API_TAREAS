using API_TAREAS.Models;
using API_TAREAS.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API_TAREAS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuarioController(IGenericRepository<Usuario> repository) : ControllerBase
    {
        private readonly IGenericRepository<Usuario> _repository = repository;

        // GET
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Usuario>>> GetCategorias()
        {
            var usuarios = await _repository.GetAllAsync();
            return Ok(usuarios);
        }

        // GET
        [HttpGet("{id}")]
        public async Task<ActionResult<Usuario>> GetCategoria(int id)
        {
            var categoria = await _repository.GetByIdAsync(id);
            if (categoria == null)
            {
                return NotFound();
            }
            return Ok(categoria);
        }

        // POST
        [HttpPost]
        public async Task<ActionResult> AddUsuario([FromBody] Usuario nuevoUsuario)
        {
            if (nuevoUsuario == null)
            {
                return BadRequest();
            }
            await _repository.AddAsync(nuevoUsuario);
            return CreatedAtAction(nameof(nuevoUsuario), new { id = nuevoUsuario.Id }, nuevoUsuario);
        }

        // PUT
        [HttpPut("{id}")]
        public async Task<ActionResult> ActualizarUsuario(int id, [FromBody] Usuario UsuarioActualizado)
        {
            if (id != UsuarioActualizado.Id)
            {
                return BadRequest("El usuario no se encuentra registrado.");
            }
            try
            {
                await _repository.UpdateAsync(UsuarioActualizado);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        // DELETE
        [HttpDelete("{id}")]
        public async Task<ActionResult> EliminarUsuario(int id)
        {
            try
            {
                await _repository.DeleteAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }
    }
}

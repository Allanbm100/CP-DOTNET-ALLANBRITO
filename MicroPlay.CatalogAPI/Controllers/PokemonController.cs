using Microsoft.AspNetCore.Mvc;
using MicroPlay.Application.Interfaces;
using MicroPlay.Domain.Entities;

namespace MicroPlay.CatalogAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PokemonController : ControllerBase
    {
        private readonly IPokemonRepository _repository;

        public PokemonController(IPokemonRepository repository)
        {
            _repository = repository;
        }

        [HttpGet("treinador/{treinadorId}")]
        public async Task<IActionResult> GetByTreinador(int treinadorId)
        {
            var list = await _repository.GetByTreinadorAsync(treinadorId);
            return Ok(list);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var pokemon = await _repository.GetByIdAsync(id);
            if (pokemon == null) return NotFound();
            return Ok(pokemon);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Pokemon pokemon)
        {
            pokemon.DataCaptura = DateTime.UtcNow;
            var created = await _repository.AddAsync(pokemon);
            return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _repository.DeleteAsync(id);
            return NoContent();
        }
    }
}

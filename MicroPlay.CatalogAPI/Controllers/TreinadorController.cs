using Microsoft.AspNetCore.Mvc;
using MicroPlay.Infrastructure.Data;
using MicroPlay.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace MicroPlay.CatalogAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TreinadorController : ControllerBase
    {
        private readonly CatalogDbContext _context;

        public TreinadorController(CatalogDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _context.Treinadores.Include(t => t.Pokemons).ToListAsync());
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Treinador treinador)
        {
            _context.Treinadores.Add(treinador);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetAll), new { id = treinador.Id }, treinador);
        }
    }
}
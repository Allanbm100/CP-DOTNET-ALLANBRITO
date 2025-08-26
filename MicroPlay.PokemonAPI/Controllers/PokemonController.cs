using Microsoft.AspNetCore.Mvc;
using MicroPlay.PokemonAPI.Models;
using MicroPlay.PokemonAPI.Services;

namespace MicroPlay.PokemonAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PokemonController : ControllerBase
    {
        private readonly PokeApiService _pokeService;

        public PokemonController(PokeApiService pokeService)
        {
            _pokeService = pokeService;
        }

        [HttpGet("{nameOrId}")]
        public async Task<ActionResult<PokemonDto>> Get(string nameOrId)
        {
            try
            {
                var pokemon = await _pokeService.GetPokemonAsync(nameOrId);
                return Ok(pokemon);
            }
            catch (HttpRequestException e)
            {
                return StatusCode(503, $"Erro ao acessar PokeAPI: {e.Message}");
            }
        }

    }
}
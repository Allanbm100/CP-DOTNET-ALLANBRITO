using Microsoft.AspNetCore.Mvc;
using MicroPlay.WebApp.Models;
using MicroPlay.WebApp.Services;

namespace MicroPlay.WebApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApiService _apiService;

        public HomeController(ApiService apiService)
        {
            _apiService = apiService;
        }
        public async Task<IActionResult> Index()
        {
            var treinadores = await _apiService.GetTreinadoresAsync();
            return View(treinadores);
        }

        [HttpGet]
        public IActionResult AddTreinador()
        {
            return View(new TreinadorModel());
        }

        [HttpPost]
        public async Task<IActionResult> AddTreinador(TreinadorModel model)
        {
            if (!ModelState.IsValid) return View(model);

            await _apiService.AddTreinadorAsync(model);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Pokemons(int treinadorId)
        {
            var pokemons = await _apiService.GetPokemonsByTreinadorAsync(treinadorId);
            ViewBag.TreinadorId = treinadorId;
            return View(pokemons);
        }

        [HttpGet]
        public IActionResult AddPokemon(int treinadorId)
        {
            return View(new PokemonModel { TreinadorId = treinadorId });
        }

        [HttpPost]
        public async Task<IActionResult> AddPokemon(PokemonModel model, string pokemonName)
        {
            var poke = await _apiService.GetPokemonFromPokeAPIAsync(pokemonName);

            var pokemon = new PokemonModel
            {
                Name = poke.Name,
                BaseExperience = poke.BaseExperience,
                Abilities = poke.Abilities,
                Moves = poke.Moves,
                TreinadorId = model.TreinadorId
            };

            await _apiService.AddPokemonAsync(pokemon);

            return RedirectToAction("Pokemons", new { treinadorId = model.TreinadorId });
        }
    }
}

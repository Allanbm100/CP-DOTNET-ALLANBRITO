using System.Net.Http.Json;
using MicroPlay.PokemonAPI.Models;
using MicroPlay.WebApp.Models;

namespace MicroPlay.WebApp.Services
{
    public class ApiService
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public ApiService(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<List<TreinadorModel>> GetTreinadoresAsync()
        {
            var client = _httpClientFactory.CreateClient("CatalogApi");
            return await client.GetFromJsonAsync<List<TreinadorModel>>("api/treinador");
        }

        public async Task<List<PokemonModel>> GetPokemonsByTreinadorAsync(int treinadorId)
        {
            var client = _httpClientFactory.CreateClient("CatalogApi");
            return await client.GetFromJsonAsync<List<PokemonModel>>($"api/pokemon/treinador/{treinadorId}");
        }

        public async Task AddPokemonAsync(PokemonModel pokemon)
        {
            var client = _httpClientFactory.CreateClient("CatalogApi");
            await client.PostAsJsonAsync("api/pokemon", pokemon);
        }

        public async Task<PokemonModel> GetPokemonFromPokeAPIAsync(string nameOrId)
        {
            var client = _httpClientFactory.CreateClient("PokemonApi");
            var dto = await client.GetFromJsonAsync<PokemonDto>($"api/pokemon/{nameOrId}");

            return new PokemonModel
            {
                Name = dto.Name,
                BaseExperience = dto.BaseExperience,
                Abilities = dto.Abilities.Select(a => new PokemonAbilityModel { Name = a.Name }).ToList(),
                Moves = dto.Moves.Select(m => new PokemonMoveModel { Name = m.Name }).ToList(),
                TreinadorId = 0
            };
        }


        public async Task AddTreinadorAsync(TreinadorModel treinador)
        {
            var client = _httpClientFactory.CreateClient("CatalogApi");
            await client.PostAsJsonAsync("api/treinador", treinador);
        }

    }
}

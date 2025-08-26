using MicroPlay.Domain.Entities;
using MicroPlay.PokemonAPI.Models;
using Newtonsoft.Json;
using Polly;
using Polly.Retry;
using System.Net.Http.Json;

namespace MicroPlay.PokemonAPI.Services
{
    public class PokeApiService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<PokeApiService> _logger;
        private readonly AsyncRetryPolicy<HttpResponseMessage> _retryPolicy;

        public PokeApiService(HttpClient httpClient, ILogger<PokeApiService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;

            _retryPolicy = Policy.HandleResult<HttpResponseMessage>(r => !r.IsSuccessStatusCode)
                                 .WaitAndRetryAsync(3, retryAttempt => TimeSpan.FromSeconds(2),
                                    (outcome, timespan, retryAttempt, context) =>
                                    {
                                        _logger.LogWarning($"Retry {retryAttempt} after {timespan.TotalSeconds}s for {outcome.Result.RequestMessage.RequestUri}");
                                    });
        }

        public async Task<Pokemon> GetPokemonAsync(string nameOrId)
        {
            var url = $"https://pokeapi.co/api/v2/pokemon/{nameOrId}";

            var response = await _retryPolicy.ExecuteAsync(() => _httpClient.GetAsync(url));

            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();

            dynamic data = JsonConvert.DeserializeObject(json)!;

            var pokemon = new Pokemon
            {
                Name = data.name != null ? data.name.ToString() : string.Empty,
                BaseExperience = data.base_experience != null ? (int)data.base_experience : 0,
                Abilities = new List<PokemonAbility>(),
                Moves = new List<PokemonMove>()
            };

            if (data.abilities != null)
            {
                foreach (var a in data.abilities)
                {
                    string abilityName = a?.ability?.name != null ? a.ability.name.ToString() : string.Empty;
                    pokemon.Abilities.Add(new PokemonAbility { Name = abilityName });
                }
            }

            if (data.moves != null)
            {
                foreach (var m in data.moves)
                {
                    string moveName = m?.move?.name != null ? m.move.name.ToString() : string.Empty;
                    pokemon.Moves.Add(new PokemonMove { Name = moveName });
                }
            }

            return pokemon;
        }
    }
}

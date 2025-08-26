using Microsoft.AspNetCore.Mvc;

namespace MicroPlay.PokemonAPI.Models
{
    public class TreinadorDto
    {
        public int Id { get; set; }
        public string? Nome { get; set; }
        public List<PokemonDto> Pokemons { get; set; } = new();
    }
}

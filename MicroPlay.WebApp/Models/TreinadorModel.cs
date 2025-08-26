using Microsoft.AspNetCore.Mvc;

namespace MicroPlay.WebApp.Models
{
    public class TreinadorModel
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public List<PokemonModel> Pokemons { get; set; } = new();
    }
}

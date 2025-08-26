using Microsoft.AspNetCore.Mvc;

namespace MicroPlay.WebApp.Models
{
    public class PokemonModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int BaseExperience { get; set; }
        public DateTime DataCaptura { get; set; }
        public List<PokemonAbilityModel> Abilities { get; set; } = new();
        public List<PokemonMoveModel> Moves { get; set; } = new();
        public int TreinadorId { get; set; }
    }
}

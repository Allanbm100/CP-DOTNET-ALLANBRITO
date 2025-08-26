using MicroPlay.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace MicroPlay.PokemonAPI.Models
{
    public class PokemonDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public int BaseExperience { get; set; }
        public DateTime DataCaptura { get; set; }
        public List<PokemonAbility> Abilities { get; set; } = new();
        public List<PokemonMove> Moves { get; set; } = new();
        public int TreinadorId { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MicroPlay.Domain.Entities
{
    public class Pokemon
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int BaseExperience { get; set; }
        public DateTime DataCaptura { get; set; }
        public List<PokemonAbility> Abilities { get; set; } = new();
        public List<PokemonMove> Moves { get; set; } = new();

        public int TreinadorId { get; set; }
        public Treinador? Treinador { get; set; }
    }
}

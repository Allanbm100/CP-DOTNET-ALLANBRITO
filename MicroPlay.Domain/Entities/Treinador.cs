using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MicroPlay.Domain.Entities
{
    public class Treinador
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public List<Pokemon> Pokemons { get; set; } = new();
    }
}

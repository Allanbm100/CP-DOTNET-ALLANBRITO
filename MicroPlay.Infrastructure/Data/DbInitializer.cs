using MicroPlay.Domain.Entities;
using MicroPlay.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MicroPlay.Infrastructure.Data
{
    public static class DbInitializer
    {
        public static void Initialize(CatalogDbContext context)
        {
            context.Database.EnsureCreated();

            if (context.Treinadores.Count() > 0)
            {
                return;
            }

            var treinadores = new List<Treinador>
            {
                new Treinador { Nome = "Ash Ketchum" },
                new Treinador { Nome = "Misty" },
                new Treinador { Nome = "Brock" }
            };

            context.Treinadores.AddRange(treinadores);
            context.SaveChanges();

            var pokemons = new List<Pokemon>
            {
                new Pokemon
                {
                    Name = "Pikachu",
                    BaseExperience = 112,
                    DataCaptura = DateTime.UtcNow,
                    Abilities = new List<PokemonAbility> { new PokemonAbility { Name = "Static" } },
                    Moves = new List<PokemonMove> { new PokemonMove { Name = "Thunder Shock" }, new PokemonMove { Name = "Quick Attack" } },
                    TreinadorId = treinadores[0].Id
                },
                new Pokemon
                {
                    Name = "Bulbasaur",
                    BaseExperience = 64,
                    DataCaptura = DateTime.UtcNow,
                    Abilities = new List<PokemonAbility> { new PokemonAbility { Name = "Overgrow" } },
                    Moves = new List<PokemonMove> { new PokemonMove { Name = "Vine Whip" }, new PokemonMove { Name = "Tackle" } },
                    TreinadorId = treinadores[0].Id
                },
                new Pokemon
                {
                    Name = "Staryu",
                    BaseExperience = 68,
                    DataCaptura = DateTime.UtcNow,
                    Abilities = new List<PokemonAbility> { new PokemonAbility { Name = "Natural Cure" } },
                    Moves = new List<PokemonMove> { new PokemonMove { Name = "Water Gun" } },
                    TreinadorId = treinadores[1].Id
                },
                new Pokemon
                {
                    Name = "Onix",
                    BaseExperience = 77,
                    DataCaptura = DateTime.UtcNow,
                    Abilities = new List<PokemonAbility> { new PokemonAbility { Name = "Rock Head" } },
                    Moves = new List<PokemonMove> { new PokemonMove { Name = "Tackle" } },
                    TreinadorId = treinadores[2].Id
                },
                new Pokemon
                {
                    Name = "Geodude",
                    BaseExperience = 60,
                    DataCaptura = DateTime.UtcNow,
                    Abilities = new List<PokemonAbility> { new PokemonAbility { Name = "Sturdy" } },
                    Moves = new List<PokemonMove> { new PokemonMove { Name = "Rock Throw" } },
                    TreinadorId = treinadores[2].Id
                }
            };

            context.Pokemons.AddRange(pokemons);
            context.SaveChanges();
        }
    }
}

using MicroPlay.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace MicroPlay.Infrastructure.Data
{
    public class CatalogDbContext : DbContext
    {
        public CatalogDbContext(DbContextOptions<CatalogDbContext> options)
            : base(options) { }

        public DbSet<Treinador> Treinadores { get; set; }
        public DbSet<Pokemon> Pokemons { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Treinador>()
                .HasMany(t => t.Pokemons)
                .WithOne(p => p.Treinador)
                .HasForeignKey(p => p.TreinadorId);

            modelBuilder.Entity<Pokemon>()
                .Property(p => p.Abilities)
                .HasConversion(
                    v => JsonSerializer.Serialize(v, (JsonSerializerOptions)null),
                    v => JsonSerializer.Deserialize<List<PokemonAbility>>(v, (JsonSerializerOptions)null));

            modelBuilder.Entity<Pokemon>()
                .Property(p => p.Moves)
                .HasConversion(
                    v => JsonSerializer.Serialize(v, (JsonSerializerOptions)null),
                    v => JsonSerializer.Deserialize<List<PokemonMove>>(v, (JsonSerializerOptions)null));
        }
    }
}
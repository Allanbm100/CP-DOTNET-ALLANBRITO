using MicroPlay.Application.Interfaces;
using MicroPlay.Domain.Entities;
using MicroPlay.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MicroPlay.Infrastructure.Repositories
{
    public class PokemonRepository : IPokemonRepository
    {
        private readonly CatalogDbContext _context;

        public PokemonRepository(CatalogDbContext context)
        {
            _context = context;
        }

        public async Task<Pokemon> AddAsync(Pokemon pokemon)
        {
            _context.Pokemons.Add(pokemon);
            await _context.SaveChangesAsync();
            return pokemon;
        }

        public async Task<List<Pokemon>> GetByTreinadorAsync(int treinadorId)
        {
            return await _context.Pokemons
                .Where(p => p.TreinadorId == treinadorId)
                .ToListAsync();
        }

        public async Task<Pokemon> GetByIdAsync(int id)
        {
            return await _context.Pokemons.FindAsync(id);
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.Pokemons.FindAsync(id);
            if (entity != null)
            {
                _context.Pokemons.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}

using MicroPlay.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MicroPlay.Application.Interfaces
{
    public interface IPokemonRepository
    {
        Task<Pokemon> AddAsync(Pokemon pokemon);
        Task<List<Pokemon>> GetByTreinadorAsync(int treinadorId);
        Task<Pokemon> GetByIdAsync(int id);
        Task DeleteAsync(int id);
    }
}
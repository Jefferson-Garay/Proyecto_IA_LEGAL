using Proyecto_IA_LEGAL.CORE.Core.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Proyecto_IA_LEGAL.CORE.Core.Interfaces
{
    public interface IClausulaRepository
    {
        Task<IEnumerable<Clausula>> GetAllClausulaAsync();
        Task<Clausula?> GetClausulaByIdAsync(long id);
        Task<long> CreateClausulaAsync(Clausula clausula);
        Task<bool> UpdateClausulaAsync(Clausula clausula);
        Task DeleteClausulaAsync(long id);
    }
}

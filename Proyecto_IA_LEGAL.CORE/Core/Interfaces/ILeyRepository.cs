using Proyecto_IA_LEGAL.CORE.Core.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Proyecto_IA_LEGAL.CORE.Core.Interfaces
{
    public interface ILeyRepository
    {
        Task<IEnumerable<Ley>> GetAllLeyAsync();
        Task<Ley?> GetLeyByIdAsync(long id);
        Task<long> CreateLeyAsync(Ley ley);
        Task<bool> UpdateLeyAsync(Ley ley);
        Task DeleteLeyAsync(long id);
    }
}

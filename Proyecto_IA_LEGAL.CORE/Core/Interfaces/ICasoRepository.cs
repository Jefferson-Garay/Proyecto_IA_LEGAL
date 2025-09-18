using Proyecto_IA_LEGAL.CORE.Core.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Proyecto_IA_LEGAL.CORE.Core.Interfaces
{
    public interface ICasoRepository
    {
        Task<IEnumerable<Caso>> GetAllCasoAsync();
        Task<Caso?> GetCasoByIdAsync(long id);
        Task<long> CreateCasoAsync(Caso caso);
        Task<bool> UpdateCasoAsync(Caso caso);
        Task DeleteCasoAsync(long id);
    }
}

using Proyecto_IA_LEGAL.CORE.Core.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Proyecto_IA_LEGAL.CORE.Core.Interfaces
{
    public interface IJurisdiccionRepository
    {
        Task<IEnumerable<Jurisdiccion>> GetAllJurisdiccionAsync();
        Task<Jurisdiccion?> GetJurisdiccionByIdAsync(long id);
        Task<long> CreateJurisdiccionAsync(Jurisdiccion jurisdiccion);
        Task<bool> UpdateJurisdiccionAsync(Jurisdiccion jurisdiccion);
        Task DeleteJurisdiccionAsync(long id);
    }
}

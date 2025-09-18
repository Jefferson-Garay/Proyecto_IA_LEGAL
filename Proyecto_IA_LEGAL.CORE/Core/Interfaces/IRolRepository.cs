using Proyecto_IA_LEGAL.CORE.Core.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Proyecto_IA_LEGAL.CORE.Core.Interfaces
{
    public interface IRolRepository
    {
        Task<IEnumerable<Rol>> GetAllRolAsync();
        Task<Rol?> GetRolByIdAsync(long id);
        Task<long> CreateRolAsync(Rol rol);
        Task<bool> UpdateRolAsync(Rol rol);
        Task DeleteRolAsync(long id);
    }
}
